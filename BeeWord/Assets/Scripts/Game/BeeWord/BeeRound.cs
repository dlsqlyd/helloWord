using System;
using System.Collections.Generic;

namespace Slot.Game
{
    public enum TargetPhase { Waiting, Frozen, Collecting, Dissolving, Removed }

    // 只在确认、起飞、到达和动画完成时提交状态。预览不预扣数量、不锁格。
    public sealed class BeeRound
    {
        public const int Width = 15, Gap = 1;
        private readonly BeeWordGameData game;
        private readonly Random rng = new Random();
        private readonly Dictionary<int, List<Hive>> byWord = new Dictionary<int, List<Hive>>();
        private readonly Dictionary<int, List<Cell>[]> available = new Dictionary<int, List<Cell>[]>();
        private readonly List<BeeSlot> candidates = new List<BeeSlot>();
        private readonly int[] idleByColor = new int[BeeColorRgb.Count];
        public int IdleLimitPerColor => (Limit + game.slotQueue.slots.Length - 1) / game.slotQueue.slots.Length;
        private int nextId;
        private readonly List<int> activeWords = new List<int>();
        private readonly Queue<int> finishedWords = new Queue<int>();
        public int ReplacingWord => finishedWords.Count == 0 ? -1 : finishedWords.Peek();
        public bool HasSelection => activeWords.Count != 0 || Completed > 0;
        private readonly bool[] seenColors = new bool[BeeColorRgb.Count];

        // 仅在可用颜色、遮挡或激活词发生变化时通知表现层重新计算。
        public int TargetRevision { get; private set; }

        private void ActivateWord(int id)
        {
            activeWords.Add(id);
            TargetRevision++;
        }

        // 复用派蜂时的未认领列表。单词栏短暂刷新时仍保留原有提示。
        public void GetCollectibleColors(bool[] colors)
        {
            Array.Clear(colors, 0, colors.Length);
            foreach (int id in activeWords)
                foreach (var hive in byWord[id])
                {
                    if (!hive.CanBeHarvested) continue;
                    var lists = available[hive.id];
                    for (int i=0; i<lists.Length; i++)
                        if (lists[i] != null && lists[i].Count > 0) colors[i]=true;
                }
        }

        private void SelectFirst(int id)
        {
            ActivateWord(id);
            ExpandTargets();
        }

        public const int InitialHoverLimit = 40;
        public bool AnimateProgressUnlock { get; set; }
        public int PendingStarWord { get; private set; } = -1;

        public float CollectionProgress
        {
            get
            {
                if (Complete) return 1f;
                int total = 0, remaining = 0;
                foreach (int id in activeWords)
                {
                    if (game.GetWord(id).IsFull) continue;
                    foreach (var hive in byWord[id])
                    {
                        total += hive.cellIds.Length;
                        remaining += hive.remainingCellCount;
                    }
                }
                return total == 0 ? 0f : (float)(total - remaining) / total;
            }
        }

        public void LandUnlockStar(int id)
        {
            if (id < 0 || PendingStarWord != id) return;
            PendingStarWord = -1;
            if (Phase(id) == TargetPhase.Frozen) ActivateWord(id);
            ExpandTargets();
        }

        private bool NeedsMoreTargets(out bool reachedProgress)
        {
            Array.Clear(seenColors, 0, seenColors.Length);
            int letters = 0, colors = 0, total = 0, remaining = 0;
            foreach (int id in activeWords)
            {
                if (game.GetWord(id).IsFull) continue;
                foreach (var hive in byWord[id])
                {
                    total += hive.cellIds.Length;
                    remaining += hive.remainingCellCount;
                    if (!hive.CanBeHarvested) continue;
                    bool free = false;
                    var lists = available[hive.id];
                    for (int k = 0; k < lists.Length; k++)
                    {
                        if (lists[k] == null || lists[k].Count == 0) continue;
                        free = true;
                        if (seenColors[k]) continue;
                        seenColors[k] = true;
                        colors++;
                    }
                    if (free) letters++;
                }
            }
            reachedProgress = total > 0 && total - remaining >= total * BeeUnlockConfig.ProgressThreshold;
            return reachedProgress || total == 0 || letters < BeeUnlockConfig.MinAvailableLetters ||
                colors < BeeUnlockConfig.MinAvailableColors;
        }

        private void ExpandTargets()
        {
            if (PendingStarWord >= 0 || !HasSelection || !game.wordBar.CanAcceptPlacement) return;
            foreach (var slot in game.wordBar.slots)
            {
                if (slot.IsEmpty || activeWords.Contains(slot.wordId)) continue;
                if (!NeedsMoreTargets(out bool reachedProgress)) break;
                if (reachedProgress && AnimateProgressUnlock)
                {
                    PendingStarWord = slot.wordId;
                    break;
                }
                ActivateWord(slot.wordId);
            }
        }
        public int Completed { get; private set; }
        public const int MaxRewardUses = 3;
        public const int HoverIncrement = 10;
        public int HoverRewards { get; private set; }
        public int SlotRewards => game.slotQueue.slots.Length - BeeWordConst.SlotCapacity;
        public int BaseLimit { get; set; } = InitialHoverLimit;
        public int Limit => BaseLimit + HoverIncrement * HoverRewards;

        public bool TryGrantExpansion(bool hover)
        {
            if (Complete || (hover ? HoverRewards : SlotRewards) >= MaxRewardUses) return false;
            if (hover) HoverRewards++;
            else game.slotQueue.AppendSlot();
            return true;
        }
        public bool Complete => Completed == game.words.Count;
        public int Airborne => game.bees.Count;

        public BeeRound(BeeWordGameData data)
        {
            game = data;
            foreach (var w in game.words) byWord.Add(w.id, new List<Hive>());
            foreach (var h in game.hives)
            {
                byWord[game.GetLetter(h.id).targetWordId].Add(h);
                var lists = new List<Cell>[BeeColorRgb.Count];
                available.Add(h.id, lists);
                foreach (int id in h.cellIds)
                {
                    var cell = game.GetCell(id);
                    int k = (int)cell.color;
                    if (lists[k] == null) lists[k] = new List<Cell>();
                    lists[k].Add(cell);
                }
            }
            FillBar();
        }

        private void FillBar()
        {
            int width = 0, index = 0;
            var used = new HashSet<char>();
            var slots = game.wordBar.slots;
            foreach (var slot in slots) slot.Clear();
            foreach (var w in game.words)
            {
                if (!w.isLevelRemaining) continue;
                if (index == slots.Length || width + w.Length > Width || used.Overlaps(w.letters)) break;
                used.UnionWith(w.letters);
                slots[index++].Bind(w);
                width += w.Length + Gap;
            }
        }

        public TargetPhase Phase(int wordId)
        {
            var w = game.GetWord(wordId);
            if (!w.isLevelRemaining) return TargetPhase.Removed;
            if (w.IsFull) return TargetPhase.Dissolving;
            if (game.wordBar.FindSlotByWordId(wordId) < 0) return TargetPhase.Waiting;
            return activeWords.Contains(wordId) ? TargetPhase.Collecting : TargetPhase.Frozen;
        }

        public bool Accepts(Hive h, BeeColor color)
        {
            if (!h.CanBeHarvested || !game.wordBar.CanAcceptPlacement) return false;
            int word = game.GetLetter(h.id).targetWordId;
            var phase = Phase(word);
            if (phase != TargetPhase.Collecting && !(!HasSelection && phase == TargetPhase.Frozen)) return false;
            // 避免提前锁定一个必须先消除其他词才能完成的目标。
            if (!HasSelection)
                foreach (var sibling in byWord[word])
                    foreach (int blocker in sibling.coveredBy)
                        if (game.GetLetter(blocker).targetWordId != word && game.GetHive(blocker).state != HiveState.Removed)
                            return false;
            var cells = available[h.id][(int)color];
            return cells != null && cells.Count > 0;
        }

        public void Choices(BeeColor color, List<int> result)
        {
            result.Clear();
            foreach (var slot in game.wordBar.slots)
            {
                if (slot.IsEmpty) continue;
                foreach (var h in byWord[slot.wordId])
                    if (Accepts(h, color)) { result.Add(slot.wordId); break; }
            }
        }

        public bool Commit(ColorBatch batch, int previewWord)
        {
            if (Complete || !batch.CanPress || game.slotQueue.IsFull || !game.wordBar.CanAcceptPlacement) return false;
            if (previewWord >= 0)
            {
                if (!byWord.TryGetValue(previewWord, out var hives) || !hives.Exists(h => Accepts(h, batch.color))) return false;
            }
            if (!game.slotQueue.Enqueue(batch.batchId, out int index)) return false;
            batch.slotIndex = index;
            batch.inVisibleWindow = false;
            foreach (var next in game.colorBatches)
                if (next.column == batch.column && next.slotIndex < 0 && next.count > 0)
                {
                    next.inVisibleWindow = true;
                    break;
                }
            if (!HasSelection && previewWord >= 0) SelectFirst(previewWord);
            return true;
        }

        private int Match(BeeColor color)
        {
            // 多个词共用颜色时，先满足玩家首选和较早解冻的词。
            if (HasSelection)
            {
                foreach (int id in activeWords)
                    foreach (var hive in byWord[id])
                        if (Accepts(hive, color)) return id;
                return -1;
            }
            foreach (var slot in game.wordBar.slots)
            {
                if (slot.IsEmpty) continue;
                foreach (var h in byWord[slot.wordId])
                    if (Accepts(h, color)) return slot.wordId;
            }
            return -1;
        }

        internal bool Claim(Bee bee)
        {
            if (bee.state != BeeState.Spinning || Complete || !game.wordBar.CanAcceptPlacement) return false;
            int word = Match(bee.color);
            if (word < 0) return false;
            Hive selected = null;
            int count = 0;
            foreach (var h in byWord[word])
                if (Accepts(h, bee.color) && rng.Next(++count) == 0) selected = h;
            var cells = available[selected.id][(int)bee.color];
            int i = rng.Next(cells.Count);
            var target = cells[i];
            if (!target.Lock(bee.beeId)) throw new InvalidOperationException("重复认领蜂巢小格");
            cells[i] = cells[cells.Count - 1];
            cells.RemoveAt(cells.Count - 1);
            if (cells.Count == 0) TargetRevision++;
            if (!HasSelection) SelectFirst(word);
            else if (cells.Count == 0) ExpandTargets();
            return bee.Launch(target.id);
        }

        // 先让已在空中的同色蜂转向目标，再从可用槽里随机派发。
        public Bee Dispatch(bool allowIdle = true)
        {
            if (Complete || !game.wordBar.CanAcceptPlacement) return null;
            // 同色的多个插槽共用配额，采集和归巢中的蜜蜂仅计入总上限。
            Array.Clear(idleByColor, 0, idleByColor.Length);
            int idle = 0;
            foreach (var bee in game.bees)
            {
                if (bee.state != BeeState.Spinning) continue;
                if (Claim(bee)) return bee;
                idleByColor[(int)bee.color]++;
                idle++;
            }
            if (Airborne >= Limit) return null;
            candidates.Clear();
            bool matched = false;
            foreach (var slot in game.slotQueue.slots)
            {
                if (slot.state != SlotState.Ready) continue;
                var batch = game.GetColorBatch(slot.batchId);
                bool canCollect = Match(batch.color) >= 0;
                if (!canCollect && idleByColor[(int)batch.color] >= IdleLimitPerColor) continue;
                if (canCollect && !matched) { candidates.Clear(); matched = true; }
                if (canCollect == matched) candidates.Add(slot);
            }
            // 无目标蜂不能占尽全部名额，否则新颜色永远无法启动。
            if (candidates.Count == 0 || (!matched && (!allowIdle || idle >= Limit - 1))) return null;
            var chosen = candidates[rng.Next(candidates.Count)];
            var source = game.GetColorBatch(chosen.batchId);
            if (!source.LaunchOne()) return null;
            var created = new Bee(++nextId, source.color);
            created.Enqueue(chosen.slotIndex);
            created.BeginSpin();
            game.Track(created);
            if (matched) Claim(created);
            if (source.count == 0)
            {
                game.slotQueue.BeginRelease(chosen.slotIndex);
                game.slotQueue.Release(chosen.slotIndex);
                source.slotIndex = -1;
            }
            return created;
        }

        public bool Arrive(Bee bee)
        {
            var c = game.GetCell(bee.targetCellId);
            return c != null && c.lockOwner == bee.beeId && bee.state == BeeState.Flying &&
                c.BeginHarvest() && bee.BeginHarvest();
        }

        public bool Collect(Bee bee)
        {
            var cell = game.GetCell(bee.targetCellId);
            if (cell == null || bee.state != BeeState.Harvesting || cell.lockOwner != bee.beeId ||
                cell.state != CellState.Harvesting) return false;
            var hive = game.GetHive(cell.hiveId);
            if (!hive.CanBeHarvested || !cell.Collect()) return false;
            hive.OnCellCollected();
            bee.Finish();
            ExpandTargets();
            return true;
        }

        public void Entered(Bee bee)
        {
            if (bee.IsDone) game.Retire(bee);
        }

        public bool RemoveHive(Hive hive)
        {
            if (!hive.MarkRemoved()) return false;
            TargetRevision++;
            foreach (int id in hive.covers)
            {
                var child = game.GetHive(id);
                if (child.AreCoverersGone(i => game.GetHive(i).state == HiveState.Removed))
                    child.Unlock();
            }
            var l = game.GetLetter(hive.id);
            return l.Release() && l.BeginFlyOrWait(l.targetWordId, l.targetIndex);
        }

        public bool Place(Letter l)
        {
            if (!activeWords.Contains(l.targetWordId) || !l.Arrive()) return false;
            var word = game.GetWord(l.targetWordId);
            if (!word.Place(l.targetIndex, l.character)) return false;
            game.wordBar.SyncWord(word);
            if (!word.IsFull) return false;
            // 多个单词可能同时完成。仅第一个启动刷新协程，其余按落位顺序处理。
            finishedWords.Enqueue(word.id);
            return game.wordBar.BeginRefresh();
        }

        public bool Replace()
        {
            int id = ReplacingWord;
            if (id < 0 || !game.GetWord(id).MarkReplaced()) return false;
            finishedWords.Dequeue();
            activeWords.Remove(id);
            TargetRevision++;
            Completed++;
            FillBar();
            if (finishedWords.Count == 0)
            {
                game.wordBar.EndRefresh(!Complete);
                ExpandTargets();
            }
            return true;
        }
    }
}
