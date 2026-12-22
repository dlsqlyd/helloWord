namespace Slot.Game
{
    // 蜜蜂状态：在池 -> 待发位 -> 盘旋（0.25s）-> 飞行（0.4s）-> 采集 -> 回收
    public enum BeeState
    {
        // 在池：待在颜色仓库里，未派发
        Pooled,

        // 待发位：已占住一个白色格子，排队等出发
        Queued,

        // 盘旋：在待发位上方盘旋 0.25s
        Spinning,

        // 飞行：0.4s 飞向目标小格
        Flying,

        // 采集：抵达目标格，采集中
        Harvesting,

        // 回收：采集完成或被回收，终态
        Done,
    }

    // 蜜蜂（Bee）：一只采集用的小蜂
    // 说明：按 v0.3 规则，派发前会先校验同色可采格，没有目标就不派，因此不存在“飞出去没目标”的状态
    public sealed class Bee
    {
        // 蜜蜂唯一 id
        public int beeId;

        // 颜色
        public BeeColor color;

        // 目标小格 id，-1 表示尚未指派
        public int targetCellId;

        // 所在待发位槽位下标，-1 表示不在待发位
        public int slotIndex;

        // 当前状态
        public BeeState state;

        public Bee(int beeId, BeeColor color)
        {
            this.beeId = beeId;
            this.color = color;
            targetCellId = -1;
            slotIndex = -1;
            state = BeeState.Pooled;
        }

        // 是否已完成回收
        public bool IsDone
        {
            get { return state == BeeState.Done; }
        }

        // 派发到待发位：pooled -> queued
        public bool Enqueue(int slotIndex)
        {
            if (state != BeeState.Pooled)
                return false;
            if (slotIndex < 0)
                return false;
            if (!ChangeState(BeeState.Queued))
                return false;
            this.slotIndex = slotIndex;
            return true;
        }

        // 开始盘旋：queued -> spinning（盘旋 0.25s）
        public bool BeginSpin()
        {
            if (state != BeeState.Queued)
                return false;
            return ChangeState(BeeState.Spinning);
        }

        // 锁定目标格起飞：spinning -> flying（飞行 0.4s），无目标不派发
        public bool Launch(int cellId)
        {
            if (state != BeeState.Spinning)
                return false;
            if (cellId < 0)
                return false;
            if (!ChangeState(BeeState.Flying))
                return false;
            targetCellId = cellId;
            return true;
        }

        // 抵达目标格开始采集：flying -> harvesting
        public bool BeginHarvest()
        {
            if (state != BeeState.Flying)
                return false;
            return ChangeState(BeeState.Harvesting);
        }

        // 采集完成回收：harvesting -> done
        public event System.Action HarvestFinished;

        public bool Finish()
        {
            if (state != BeeState.Harvesting)
                return false;
            if (!ChangeState(BeeState.Done))
                return false;
            slotIndex = -1;
            HarvestFinished?.Invoke();
            return true;
        }

        // 中途回收（重开、颜色已无小格、待发位清空等）：任意未结束状态 -> done
        public bool Recycle()
        {
            if (state == BeeState.Done)
                return false;
            if (!ChangeState(BeeState.Done))
                return false;
            slotIndex = -1;
            targetCellId = -1;
            return true;
        }

        // 合法状态迁移表
        public static bool CanTransit(BeeState from, BeeState to)
        {
            switch (from)
            {
                case BeeState.Pooled:
                    return to == BeeState.Queued;
                case BeeState.Queued:
                    return to == BeeState.Spinning || to == BeeState.Done;
                case BeeState.Spinning:
                    return to == BeeState.Flying || to == BeeState.Done;
                case BeeState.Flying:
                    return to == BeeState.Harvesting || to == BeeState.Done;
                case BeeState.Harvesting:
                    return to == BeeState.Done;
                default:
                    return false;
            }
        }

        // 切换状态，非法迁移直接拒绝
        private bool ChangeState(BeeState next)
        {
            if (state == next)
                return true;
            if (!CanTransit(state, next))
                return false;
            state = next;
            return true;
        }
    }
}