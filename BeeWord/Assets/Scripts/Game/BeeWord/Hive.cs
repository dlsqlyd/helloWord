using System;

namespace Slot.Game
{
    // 大六边形状态：正常 -> 被遮挡（压暗 30% + 锁描边，不可采）-> 采集中 -> 清空中（0.35s 淡出）-> 已消失
    public enum HiveState
    {
        // 正常：无上层遮挡，可被蜜蜂进入
        Normal,

        // 被遮挡：压暗 30% 并锁描边，不可采
        Covered,

        // 采集中：已有蜜蜂在采它的小格
        Active,

        // 清空中：小格采完，0.35s 淡出中
        Clearing,

        // 已消失：字母已释放，不再参与游戏
        Removed,
    }

    // 大六边形（Hive）：承载一枚字母与若干同色小格，可被上层蜂巢压住
    public sealed class Hive
    {
        // 大蜂巢唯一 id
        public int id;

        // 承载的字母（大写）
        public char letter;

        // 层号 z，越大越靠上层（压在别人上面）
        public int layer;

        // 压住谁：被本蜂巢遮挡的下层蜂巢 id 列表
        public int[] covers;

        // 被谁压：压住本蜂巢的上层蜂巢 id 列表
        public int[] coveredBy;

        // 小格集合：所属 Cell 的 id 列表
        public int[] cellIds;

        // 剩余未采小格数
        public int remainingCellCount;

        // 字母是否已释放
        public bool letterReleased;

        // 当前状态
        public HiveState state;
        public event Action<bool> CoveredChanged;

        public Hive(int id, char letter, int layer, int[] cellIds)
        {
            this.id = id;
            this.letter = char.ToUpperInvariant(letter);
            this.layer = layer;
            this.cellIds = cellIds ?? new int[0];
            covers = new int[0];
            coveredBy = new int[0];
            remainingCellCount = this.cellIds.Length;
            letterReleased = false;
            state = HiveState.Normal;
        }

        // 是否还有剩余小格
        public bool HasRemainingCells
        {
            get { return remainingCellCount > 0; }
        }

        // 是否可被蜜蜂采集
        public bool CanBeHarvested
        {
            get { return state == HiveState.Normal || state == HiveState.Active; }
        }

        // 设置遮挡关系：coveredBy 非空则进入 Covered，否则保持/回到 Normal
        // 注意：只在 Normal / Covered 状态下调用（开局或上层消失后重算）
        public void SetCoveredBy(int[] coveredByIds)
        {
            coveredBy = coveredByIds ?? new int[0];
            if (state != HiveState.Normal && state != HiveState.Covered)
                return;
            if (coveredBy.Length > 0)
                ChangeState(HiveState.Covered);
            else
                ChangeState(HiveState.Normal);
        }

        // 上层是否全部消失（传入判断某蜂巢是否已消失的回调）
        public bool AreCoverersGone(Func<int, bool> isHiveRemoved)
        {
            if (coveredBy == null || coveredBy.Length == 0)
                return true;
            if (isHiveRemoved == null)
                return false;
            for (int i = 0; i < coveredBy.Length; i++)
            {
                if (!isHiveRemoved(coveredBy[i]))
                    return false;
            }
            return true;
        }

        // 上层全部消失：解锁变亮，允许蜜蜂进入（covered -> normal）
        public bool Unlock()
        {
            if (state != HiveState.Covered)
                return false;
            return ChangeState(HiveState.Normal);
        }

        // 蜂巢第一次被蜜蜂进入：normal -> active
        public bool Activate()
        {
            if (state != HiveState.Normal)
                return false;
            return ChangeState(HiveState.Active);
        }

        // 被采掉一小格：剩余小格归零则进入 clearing
        public bool OnCellCollected()
        {
            // 只有未被遮挡（正常 / 采集中）的蜂巢才能被采
            if (state != HiveState.Normal && state != HiveState.Active)
                return false;
            if (remainingCellCount <= 0)
                return false;

            remainingCellCount--;
            if (remainingCellCount == 0)
                return ChangeState(HiveState.Clearing);
            if (state == HiveState.Normal)
                return ChangeState(HiveState.Active);
            return true;
        }

        // 淡出动画（0.35s）结束：clearing -> removed，并释放字母
        public bool MarkRemoved()
        {
            if (state != HiveState.Clearing)
                return false;
            if (!ChangeState(HiveState.Removed))
                return false;
            letterReleased = true;
            return true;
        }

        // 合法状态迁移表
        public static bool CanTransit(HiveState from, HiveState to)
        {
            switch (from)
            {
                case HiveState.Normal:
                    return to == HiveState.Covered || to == HiveState.Active || to == HiveState.Clearing;
                case HiveState.Covered:
                    return to == HiveState.Normal;
                case HiveState.Active:
                    return to == HiveState.Clearing;
                case HiveState.Clearing:
                    return to == HiveState.Removed;
                default:
                    return false;
            }
        }

        // 切换状态，非法迁移直接拒绝
        private bool ChangeState(HiveState next)
        {
            if (state == next)
                return true;
            if (!CanTransit(state, next))
                return false;
            bool wasCovered = state == HiveState.Covered;
            state = next;
            if (wasCovered != (next == HiveState.Covered))
                CoveredChanged?.Invoke(next == HiveState.Covered);
            return true;
        }
    }
}