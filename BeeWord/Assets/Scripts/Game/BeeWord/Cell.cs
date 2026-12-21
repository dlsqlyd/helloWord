namespace Slot.Game.BeeWord
{
    // 小六边形格状态：未采 -> 已锁定（有蜂认领）-> 采集中 -> 已采
    public enum CellState
    {
        // 未采：空闲，可被认领
        Idle,

        // 已锁定：有蜜蜂认领，lockOwner 记录认领者
        Locked,

        // 采集中：蜜蜂已抵达正在采集
        Harvesting,

        // 已采：只剩 5% 透明印记，不可再采
        Collected,
    }

    // 小六边形格（Cell）：大蜂巢里的一格彩色小六边形
    // 说明：“可采 / 被遮挡”不做独立状态，由所属 Hive 的遮挡与存活情况即时算出（见 IsHarvestable）
    public sealed class Cell
    {
        // 小格唯一 id
        public int id;

        // 颜色
        public BeeColor color;

        // 所属大蜂巢 id
        public int hiveId;

        // 坐标（布局坐标系，原点由表现层决定）
        public float posX;
        public float posY;

        // 认领它的蜜蜂 beeId，-1 表示无人认领
        public int lockOwner;

        // 当前状态
        public CellState state;

        public Cell(int id, BeeColor color, int hiveId, float posX, float posY)
        {
            this.id = id;
            this.color = color;
            this.hiveId = hiveId;
            this.posX = posX;
            this.posY = posY;
            lockOwner = -1;
            state = CellState.Idle;
        }

        // 是否可采（派生值）：自身空闲且所属蜂巢处于可采状态
        public bool IsHarvestable(Hive hive)
        {
            if (state != CellState.Idle)
                return false;
            if (hive == null)
                return false;
            return hive.state == HiveState.Normal || hive.state == HiveState.Active;
        }

        // 蜜蜂认领：idle -> locked
        public bool Lock(int beeId)
        {
            if (state != CellState.Idle)
                return false;
            if (beeId < 0)
                return false;
            if (!ChangeState(CellState.Locked))
                return false;
            lockOwner = beeId;
            return true;
        }

        // 释放认领（蜜蜂中途被回收等）：locked -> idle
        public bool ReleaseLock()
        {
            if (state != CellState.Locked)
                return false;
            if (!ChangeState(CellState.Idle))
                return false;
            lockOwner = -1;
            return true;
        }

        // 蜜蜂抵达开始采集：locked -> harvesting
        public bool BeginHarvest()
        {
            if (state != CellState.Locked)
                return false;
            return ChangeState(CellState.Harvesting);
        }

        // 采集完成：locked / harvesting -> collected，不可再采
        public bool Collect()
        {
            if (state != CellState.Locked && state != CellState.Harvesting)
                return false;
            if (!ChangeState(CellState.Collected))
                return false;
            lockOwner = -1;
            return true;
        }

        // 合法状态迁移表
        public static bool CanTransit(CellState from, CellState to)
        {
            switch (from)
            {
                case CellState.Idle:
                    return to == CellState.Locked;
                case CellState.Locked:
                    return to == CellState.Harvesting || to == CellState.Collected || to == CellState.Idle;
                case CellState.Harvesting:
                    return to == CellState.Collected;
                default:
                    return false;
            }
        }

        // 切换状态，非法迁移直接拒绝
        private bool ChangeState(CellState next)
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