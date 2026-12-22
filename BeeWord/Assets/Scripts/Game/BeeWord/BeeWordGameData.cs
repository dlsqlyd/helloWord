using System.Collections.Generic;

namespace Slot.Game
{
    // 一局蜂巢拼词的运行时数据根：把 8 类实体收在一处，供逻辑层与表现层共享
    // 实体关系：
    //   Hive 1:N Cell；Hive 1:1 Letter；WordBar 1:3 Word；
    //   Bee 指向一个 Cell（targetCellId）；SlotQueue 5 个槽各放一块 ColorBatch；ColorBatch 派发出 Bee
    public sealed class BeeWordGameData
    {
        // 关卡 id
        public int levelId;

        // 本关单词：单词栏 3 个 + 等待补位的新词队列
        public List<Word> words;

        // 单词栏（3 个槽位）
        public WordBar wordBar;

        // 大六边形（蜂巢）
        public List<Hive> hives;

        // 小六边形格
        public List<Cell> cells;

        // 字母实例（每个蜂巢一枚）
        public List<Letter> letters;

        // 蜜蜂
        public List<Bee> bees;

        // 颜色格 / 颜色批次
        public List<ColorBatch> colorBatches;

        // 白色格子（待发位队列）
        public SlotQueue slotQueue;

        // id -> 实体 的查表字典，装配完成后调用 RebuildIndex 生成
        private readonly Dictionary<int, Word> _wordMap = new Dictionary<int, Word>();
        private readonly Dictionary<int, Hive> _hiveMap = new Dictionary<int, Hive>();
        private readonly Dictionary<int, Cell> _cellMap = new Dictionary<int, Cell>();
        private readonly Dictionary<int, Letter> _letterMap = new Dictionary<int, Letter>();
        private readonly Dictionary<int, Bee> _beeMap = new Dictionary<int, Bee>();
        private readonly Dictionary<int, ColorBatch> _batchMap = new Dictionary<int, ColorBatch>();

        public BeeWordGameData()
        {
            words = new List<Word>();
            wordBar = new WordBar();
            hives = new List<Hive>();
            cells = new List<Cell>();
            letters = new List<Letter>();
            bees = new List<Bee>();
            colorBatches = new List<ColorBatch>();
            slotQueue = new SlotQueue();
        }

        // 重建 id 查表（装配 / 读档后调用一次）
        public void RebuildIndex()
        {
            _wordMap.Clear();
            _hiveMap.Clear();
            _cellMap.Clear();
            _letterMap.Clear();
            _beeMap.Clear();
            _batchMap.Clear();

            for (int i = 0; i < words.Count; i++)
                _wordMap[words[i].id] = words[i];
            for (int i = 0; i < hives.Count; i++)
                _hiveMap[hives[i].id] = hives[i];
            for (int i = 0; i < cells.Count; i++)
                _cellMap[cells[i].id] = cells[i];
            for (int i = 0; i < letters.Count; i++)
                _letterMap[letters[i].id] = letters[i];
            for (int i = 0; i < bees.Count; i++)
                _beeMap[bees[i].beeId] = bees[i];
            for (int i = 0; i < colorBatches.Count; i++)
                _batchMap[colorBatches[i].batchId] = colorBatches[i];
        }

        public Word GetWord(int id)
        {
            Word v;
            return _wordMap.TryGetValue(id, out v) ? v : null;
        }

        public Hive GetHive(int id)
        {
            Hive v;
            return _hiveMap.TryGetValue(id, out v) ? v : null;
        }

        public Cell GetCell(int id)
        {
            Cell v;
            return _cellMap.TryGetValue(id, out v) ? v : null;
        }

        public Letter GetLetter(int id)
        {
            Letter v;
            return _letterMap.TryGetValue(id, out v) ? v : null;
        }

        internal void Track(Bee bee)
        {
            bees.Add(bee);
            _beeMap.Add(bee.beeId, bee);
        }

        internal void Retire(Bee bee)
        {
            bees.Remove(bee);
            _beeMap.Remove(bee.beeId);
        }

        public Bee GetBee(int id)
        {
            Bee v;
            return _beeMap.TryGetValue(id, out v) ? v : null;
        }

        public ColorBatch GetColorBatch(int batchId)
        {
            ColorBatch v;
            return _batchMap.TryGetValue(batchId, out v) ? v : null;
        }
    }
}