using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SP.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.U2D;
using Object = UnityEngine.Object;

namespace Slot.Game
{
    public class BeeGameManager
    {
        public static BeeGameManager Instance { get; } = new BeeGameManager();
        public BeeWordGameData levelData;
        private const int BarWidth = BeeRound.Width, WordGap = BeeRound.Gap;
        public BeeRound Round { get; private set; }
        private readonly Dictionary<string, GameObject> prefabs = new();
        private readonly Dictionary<char, Sprite> sprites = new();
        private readonly Dictionary<int, Transform> beeRoots = new();
        private SpriteAtlas atlas;
        private Dictionary<int, Hex> layout;
        private int version;
        public Task Ready { get; private set; }

        // 与 leveljson 中的数据结构对应，运行时实体在整个关卡校验成功后一次替换。
#pragma warning disable CS0649
        [Serializable] private class Level { public int levelId; public Target[] words; public Board board; public Supply tileSupply; }
        [Serializable] private class Target { public int id; public string text; public int[] hexIds; }
        [Serializable] private class Board { public Hex[] hexes; }
        [Serializable] private class Hex
        {
            public int id, layer;
            public float x, y;
            public string letter;
            public int[] blockedBy;
            public BeeColor letterColor;
            public BeeColor[] bgcolor;
        }
        [Serializable] private class Supply { public Column[] columns; }
        [Serializable] private class Column { public int column; public Tile[] tiles; }
        [Serializable] private class Tile { public int id, count; public BeeColor color; }
#pragma warning restore CS0649

        private static Task<T> Load<T>(string key) where T : Object
        {
            var result = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
            ManagerCenter.ResMgr.LoadAssetAsync<T>(key, asset =>
            {
                if (asset) result.TrySetResult(asset);
                else result.TrySetException(new InvalidOperationException($"无法加载 {key}"));
            });
            return result.Task;
        }

        public void ParseLevelJson(int levelId)
        {
            Ready = LoadLevel(levelId, ++version);
        }

        private async Task LoadLevel(int levelId, int request)
        {
            var file = await Load<TextAsset>($"BeeWord_Level_{levelId:D3}.json");
            Level config;
            try { config = JsonUtility.FromJson<Level>(file.text); }
            finally { ManagerCenter.ResMgr.Release(file); }
            if (request != version) return;
            if (config == null || config.levelId != levelId)
                throw new FormatException($"关卡编号不匹配 {levelId}");

            // 复用同一套预制体和图集，避免给每一个格子单独发起加载。
            foreach (var name in new[] { "block", "letter", "slot", "tile", "bee" })
            {
                if (prefabs.ContainsKey(name)) continue;
                var prefab = await Load<GameObject>($"prefabs/ui/gamemain/gm_{name}_obj.prefab");
                if (request != version) { ManagerCenter.ResMgr.Release(prefab); return; }
                prefabs.Add(name, prefab);
            }
            if (!atlas)
            {
                var loaded = await Load<SpriteAtlas>("ui/img/word.spriteatlas");
                if (request != version) { ManagerCenter.ResMgr.Release(loaded); return; }
                atlas = loaded;
            }
            var grid = prefabs["block"].GetComponentInChildren<HiveGridGraphic>(true);
            var hexes = config.board.hexes.ToDictionary(h => h.id);
            var game = new BeeWordGameData { levelId = levelId };
            var balance = new int[BeeColorRgb.Count];
            foreach (var h in config.board.hexes)
            {
                if (h.letter == null || h.letter.Length != 1 || h.letter[0] < 'A' || h.letter[0] > 'Z' ||
                    h.layer < 0 || h.bgcolor == null || h.bgcolor.Length < 1 || h.bgcolor.Length > 6 ||
                    (uint)h.letterColor >= balance.Length || h.bgcolor.Any(c => (uint)c >= balance.Length || c == h.letterColor))
                    throw new FormatException($"蜂巢配置错误 {h.id}");
                char ch = h.letter[0];
                var ids = new int[grid.CellCount];
                for (int i = 0; i < ids.Length; i++)
                {
                    // 以预制体扇区和字形为准，固定分区顺序保证与色块总数一致。
                    var color = HiveGridGraphic.IsStroke(i, ch - 'A') ? h.letterColor :
                        h.bgcolor[grid.SectorOf(i) * h.bgcolor.Length / 6];
                    var p = grid.GetCellCenter(i);
                    ids[i] = game.cells.Count + 1;
                    game.cells.Add(new Cell(ids[i], color, h.id, h.x + p.x, h.y + p.y));
                    balance[(int)color]++;
                }
                var hive = new Hive(h.id, ch, h.layer, ids);
                hive.SetCoveredBy(h.blockedBy);
                foreach (int id in hive.coveredBy)
                    if (!hexes.TryGetValue(id, out var top) || top.layer >= h.layer)
                        throw new FormatException($"遮挡关系错误 {id} -> {h.id}");
                game.hives.Add(hive);
            }
            var children = game.hives.SelectMany(h => h.coveredBy.Select(id => (id, child: h.id)))
                .ToLookup(x => x.id, x => x.child);
            foreach (var hive in game.hives) hive.covers = children[hive.id].ToArray();

            var assigned = new HashSet<int>();
            var wordIds = new HashSet<int>();
            foreach (var w in config.words)
            {
                var word = new Word(w.id, w.text);
                if (!wordIds.Add(w.id) || w.id < 0 || word.Length == 0 || word.Length > BarWidth || word.Length != w.hexIds.Length)
                    throw new FormatException($"目标单词配置错误 {w.id}");
                game.words.Add(word);
                for (int i = 0; i < word.Length; i++)
                {
                    int id = w.hexIds[i];
                    if (!assigned.Add(id) || !hexes.TryGetValue(id, out var hex) || hex.letter[0] != word.letters[i])
                        throw new FormatException($"目标字母未匹配 {word.text}[{i}] -> {id}");
                    game.letters.Add(new Letter(id, word.letters[i], id) { targetWordId = w.id, targetIndex = i });
                }
            }
            if (assigned.Count != hexes.Count) throw new FormatException("存在未绑定单词的蜂巢");
            game.wordBar.Start();

            var batchIds = new HashSet<int>();
            var columns = new HashSet<int>();
            foreach (var col in config.tileSupply.columns)
            {
                if (col.column < 1 || col.column > 6 || !columns.Add(col.column))
                    throw new FormatException($"色块列号错误 {col.column}");
                for (int i = 0; i < col.tiles.Length; i++)
                {
                    var t = col.tiles[i];
                    if (!batchIds.Add(t.id) || t.count < BeeWordConst.ColorBatchMinCount || t.count > BeeWordConst.ColorBatchMaxCount || (uint)t.color >= balance.Length)
                        throw new FormatException($"色块配置错误 {t.id}");
                    game.colorBatches.Add(new ColorBatch(t.id, t.color, t.count, col.column) { inVisibleWindow = i == 0 });
                    balance[(int)t.color] -= t.count;
                }
            }
            for (int i = 0; i < balance.Length; i++)
                if (balance[i] != 0) throw new FormatException($"关卡 {levelId} 颜色 {(BeeColor)i} 供需差 {balance[i]}");
            game.RebuildIndex();
            Round = new BeeRound(game);
            layout = hexes;
            levelData = game;
        }

        internal T Spawn<T>(string name, Transform parent) where T : UIObject
        {
            var view = Object.Instantiate(prefabs[name], parent, false).GetComponent<T>();
            view.Init();
            return view;
        }

        internal Image RestoreFlyingLetter(Transform parent, Sprite sprite)
        {
            var template = prefabs["block"].GetComponent<GamemainHiveObj>().CenterLetter;
            var image = Object.Instantiate(template, parent, false);
            image.sprite = sprite;
            return image;
        }

        public void CreateHive(Transform parent)
        {
            // 层号越小越靠前，在 Canvas 中最后绘制。
            foreach (var h in levelData.hives.OrderByDescending(h => h.layer))
            {
                if (h.state == HiveState.Removed) continue;
                var def = layout[h.id];
                var view = Spawn<GamemainHiveObj>("block", parent);
                ((RectTransform)view.transform).anchoredPosition = new Vector2(def.x, def.y);
                var grid = view.GetComponentInChildren<HiveGridGraphic>(true);
                grid.BindCells(h, levelData, def.letterColor, def.bgcolor[0]);
                BindLetterImage(view.CenterLetter,h.id);
                view.CenterLetter.color = Color.white;
                view.HiveData = h;
            }
        }

        private void BindLetterImage(Image image, int hiveId)
        {
            char character = levelData.GetLetter(hiveId).character;
            if (!sprites.TryGetValue(character, out var sprite))
            {
                sprite = atlas.GetSprite(character.ToString());
                if (!sprite) throw new InvalidOperationException($"字母图集缺少 {character}");
                sprites.Add(character, sprite);
            }
            image.sprite = sprite;
            var rgb = BeeColorRgb.Get(layout[hiveId].letterColor);
            image.color = new Color32(rgb.r, rgb.g, rgb.b, 255);
        }

        public void CreateLetter(Transform parent)
        {

            var words = levelData.wordBar.slots.Where(s => !s.IsEmpty).ToArray();
            if (words.Length == 0) return;
            int width = words.Sum(s => s.wordLength) + (words.Length - 1) * WordGap;
            float available = ((RectTransform)parent).rect.width;
            float step = available > 0 ? Mathf.Min(64f, available / width) : 64f;
            float x = (1 - width) * step / 2;
            foreach (var slot in words)
            {
                foreach (var letter in levelData.letters.Where(l => l.targetWordId == slot.wordId).OrderBy(l => l.targetIndex))
                {
                    var view = Spawn<GamemainLetterObj>("letter", parent);
                    var rect = (RectTransform)view.transform;
                    rect.anchoredPosition = new Vector2(x, 0);
                    rect.localScale = Vector3.one * (step / 64f);
                    view.LetterData = letter;
                    if (!view.letter) view.letter = rect.Find("e_letter_img").GetComponent<Image>();
                    BindLetterImage(view.letter,letter.hiveId);
                    view.Refresh();
                    x += step;
                }
                x += WordGap * step;
            }
        }

        internal GamemainSlotObj AddSlotView(Transform parent, BeeSlot slot)
        {
            var view = Spawn<GamemainSlotObj>("slot", parent);
            view.BeeSlotData = slot;
            beeRoots[slot.slotIndex] = view.beeRoot;
            view.Refresh();
            return view;
        }

        public void CreateSlot(Transform parent)
        {
            beeRoots.Clear();
            foreach (var slot in levelData.slotQueue.slots)
            {
                var view = AddSlotView(parent, slot);
                if (!slot.IsEmpty)
                {
                    var batch = levelData.GetColorBatch(slot.batchId);
                    var tile = CreateTile(view.gridRoot, batch);
                    tile.transform.localScale = Vector3.one * .76f;
                    tile.transform.localPosition = Vector3.zero;
                    if (slot.state == SlotState.Occupied) levelData.slotQueue.MarkReady(slot.slotIndex);
                }
            }
        }

        public void CreateBee(Transform parent)
        {
            // 开局没有已派发的蜜蜂，按运行时列表恢复已有实例。
            foreach (var bee in levelData.bees)
            {
                if (bee.state == BeeState.Pooled) continue;
                bool waiting = bee.state == BeeState.Queued;
                var root = waiting && beeRoots.TryGetValue(bee.slotIndex, out var slot) && slot ? slot : parent;
                var view = Spawn<GamemainBeeObj>("bee", root);
                ((RectTransform)view.transform).anchoredPosition = Vector2.zero;
                view.BeeData = bee;
                var target = levelData.GetCell(bee.targetCellId);
                if (!waiting && target != null)
                    ((RectTransform)view.transform).anchoredPosition = new Vector2(target.posX, target.posY);
                view.Refresh();
            }
        }

        public void CreateGrid(Transform parent, int column)
        {
            // 列节点以队列顶部中央为锚点，按色块实际宽度居中排列。
            if (parent is RectTransform rect)
            {
                float pitch = ((RectTransform)prefabs["tile"].transform).rect.width;
                rect.anchoredPosition = new Vector2((column - (levelData.colorBatches.Max(b => b.column) + 1) * .5f) * pitch, rect.anchoredPosition.y);
            }
            bool first = true;
            foreach (var batch in levelData.colorBatches.Where(b => b.column == column && b.slotIndex < 0 && b.count > 0))
            {
                batch.inVisibleWindow = first;
                CreateTile(parent, batch);
                first = false;
            }
        }

        private GamemainGridObj CreateTile(Transform parent, ColorBatch batch)
        {
            var view = Spawn<GamemainGridObj>("tile", parent);
            view.ColorBatchData = batch;
            var rgb = BeeColorRgb.Get(batch.color);
            view.e_bgImg.color = new Color32(rgb.r, rgb.g, rgb.b, 255);
            view.e_numberTxt.text = batch.count.ToString();
            view.eBtn.enabled = batch.CanPress;
            view.e_bgImg.raycastTarget = batch.CanPress;
            view.Refresh();
            return view;
        }
    }
}
