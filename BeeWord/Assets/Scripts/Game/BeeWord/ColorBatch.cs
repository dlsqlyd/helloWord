namespace Slot.Game
{
    // 颜色格（仓格 / 颜色批次）状态：可用 -> 按下（0.1s）-> 派发（数字 -1）-> 空 -> 补位
    public enum ColorBatchState
    {
        // 可用：可点击派发一只同色蜜蜂
        Usable,

        // 按下：已按下 0.1s 反馈中
        Pressed,

        // 派发：本批数字已 -1
        Dispatched,

        // 空：count 归零
        Empty,

        // 补位：后续批次正在上顶接替
        Refilling,
    }

    // 颜色格（ColorBatch）：一列同色仓格里的一个批次
    public sealed class ColorBatch
    {
        // 批次唯一 id
        public int batchId;

        // 颜色
        public BeeColor color;

        // 剩余可派发数量
        public int count;

        // 列号（5 列仓库中的第几列）
        public int column;
        public int slotIndex = -1;

        // 是否在当前可见窗口内（仓库可上下滚动，只派发可见的）
        public bool inVisibleWindow;

        // 派生禁用态：同色场上无可采小格时为 true —— 置灰、点不动、不扣数，上层清掉后自动恢复
        public bool noTarget;

        // 当前状态
        public ColorBatchState state;

        public ColorBatch(int batchId, BeeColor color, int count, int column)
        {
            this.batchId = batchId;
            this.color = color;
            this.count = count;
            this.column = column;
            inVisibleWindow = true;
            noTarget = false;
            state = ColorBatchState.Usable;
        }

        // 是否可以按下派发
        public bool CanPress
        {
            get
            {
                if (state != ColorBatchState.Usable)
                    return false;
                if (count <= 0)
                    return false;
                if (!inVisibleWindow)
                    return false;
                if (slotIndex >= 0)
                    return false;
                return true;
            }
        }

        internal bool LaunchOne()
        {
            if (slotIndex < 0 || state != ColorBatchState.Usable || count <= 0) return false;
            return ChangeState(ColorBatchState.Pressed) && Dispatch() && SettleDispatch();
        }

        // 按下：usable -> pressed（0.1s）
        public bool Press()
        {
            if (!CanPress)
                return false;
            return ChangeState(ColorBatchState.Pressed);
        }

        // 取消按下：pressed -> usable
        public bool CancelPress()
        {
            if (state != ColorBatchState.Pressed)
                return false;
            return ChangeState(ColorBatchState.Usable);
        }

        // 正式派发：pressed -> dispatched，数字 -1
        public bool Dispatch()
        {
            if (state != ColorBatchState.Pressed)
                return false;
            if (count <= 0)
                return false;
            if (!ChangeState(ColorBatchState.Dispatched))
                return false;
            count--;
            return true;
        }

        // 派发落定：dispatched -> usable（还有余量）或 empty（count 归零）
        public bool SettleDispatch()
        {
            if (state != ColorBatchState.Dispatched)
                return false;
            return ChangeState(count > 0 ? ColorBatchState.Usable : ColorBatchState.Empty);
        }

        // 开始补位：empty -> refilling（后续批次上顶）
        public bool BeginRefill()
        {
            if (state != ColorBatchState.Empty)
                return false;
            return ChangeState(ColorBatchState.Refilling);
        }

        // 补位完成：refilling -> usable，换上新批次数据
        public bool CompleteRefill(int newBatchId, int newCount)
        {
            if (state != ColorBatchState.Refilling)
                return false;
            if (newCount <= 0)
                return false;
            if (!ChangeState(ColorBatchState.Usable))
                return false;
            batchId = newBatchId;
            count = newCount;
            return true;
        }

        // 刷新派生禁用态：传入“场上是否还有同色可采小格”，自动更新 noTarget 与置灰
        public void UpdateNoTarget(bool hasSameColorHarvestable)
        {
            noTarget = !hasSameColorHarvestable;
        }

        // 合法状态迁移表
        public static bool CanTransit(ColorBatchState from, ColorBatchState to)
        {
            switch (from)
            {
                case ColorBatchState.Usable:
                    return to == ColorBatchState.Pressed;
                case ColorBatchState.Pressed:
                    return to == ColorBatchState.Dispatched || to == ColorBatchState.Usable;
                case ColorBatchState.Dispatched:
                    return to == ColorBatchState.Usable || to == ColorBatchState.Empty;
                case ColorBatchState.Empty:
                    return to == ColorBatchState.Refilling;
                case ColorBatchState.Refilling:
                    return to == ColorBatchState.Usable;
                default:
                    return false;
            }
        }

        // 切换状态，非法迁移直接拒绝
        private bool ChangeState(ColorBatchState next)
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