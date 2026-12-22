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
        public int Active { get; private set; } = -1;
        public int Completed { get; private set; }
        public const int MaxRewardUses = 3;
        public const int HoverIncrement = 10;
        public int HoverRewards { get; private set; }
        public int SlotRewards => game.slotQueue.slots.Length - BeeWordConst.SlotCapacity;
        public int BaseLimit { get; set; } = 30;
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
            return Active == wordId ? TargetPhase.Collecting : TargetPhase.Frozen;
        }

        public bool Accepts(Hive h, BeeColor color)
        {
            if (!h.CanBeHarvested || !game.wordBar.CanAcceptPlacement) return false;
            int word = game.GetLetter(h.id).targetWordId;
            var phase = Phase(word);
            if (phase != TargetPhase.Collecting && !(Active < 0 && phase == TargetPhase.Frozen)) return false;
            // 避免提前锁定一个必须先消除其他词才能完成的目标。
            if (Active < 0)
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
            if (Active < 0 && previewWord >= 0) Active = previewWord;
            return true;
        }

        private int Match(BeeColor color)
        {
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
            Active = word;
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
            return true;
        }

        public void Entered(Bee bee)
        {
            if (bee.IsDone) game.Retire(bee);
        }

        public bool RemoveHive(Hive hive)
        {
            if (!hive.MarkRemoved()) return false;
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
            if (l.targetWordId != Active || !l.Arrive()) return false;
            var word = game.GetWord(Active);
            if (!word.Place(l.targetIndex, l.character)) return false;
            game.wordBar.SyncWord(word);
            if (!word.IsFull) return false;
            game.wordBar.BeginRefresh();
            return true;
        }

        public bool Replace()
        {
            if (Active < 0 || !game.GetWord(Active).MarkReplaced()) return false;
            Active = -1;
            Completed++;
            FillBar();
            game.wordBar.EndRefresh(!Complete);
            return true;
        }
    }
}
