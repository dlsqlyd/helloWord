namespace Slot.Game
{
    // 待发位（白色格子）槽状态：空 -> 占用 -> 就绪（盘旋完可出发）-> 释放
    public enum SlotState
    {
        // 空：空槽
        Empty,

        // 占用：刚被派发过来的蜜蜂占住
        Occupied,

        // 就绪：色块到位，可随时起飞
        Ready,

        // 释放：色块已耗尽，槽位回收中
        Releasing,
    }

    // 白色格子（待发位）的单个槽
    public sealed class BeeSlot
    {
        // 槽位下标从 0 开始
        public int slotIndex;

        // 占用该槽的色块 id，-1 表示空槽
        public int batchId;

        // 槽状态
        public SlotState state;

        public BeeSlot(int slotIndex)
        {
            this.slotIndex = slotIndex;
            batchId = -1;
            state = SlotState.Empty;
        }

        // 是否空槽
        public bool IsEmpty
        {
            get { return state == SlotState.Empty; }
        }

        // 占用：empty -> occupied
        public bool Occupy(int batchId)
        {
            if (state != SlotState.Empty)
                return false;
            if (batchId < 0)
                return false;
            if (!ChangeState(SlotState.Occupied))
                return false;
            this.batchId = batchId;
            return true;
        }

        // 色块到位就绪：occupied -> ready
        public bool MarkReady()
        {
            if (state != SlotState.Occupied)
                return false;
            return ChangeState(SlotState.Ready);
        }

        // 色块耗尽释放槽位：ready / occupied -> releasing
        public bool BeginRelease()
        {
            if (state != SlotState.Ready && state != SlotState.Occupied)
                return false;
            return ChangeState(SlotState.Releasing);
        }

        // 释放完成清槽：releasing -> empty
        public bool Clear()
        {
            if (state != SlotState.Releasing)
                return false;
            if (!ChangeState(SlotState.Empty))
                return false;
            batchId = -1;
            return true;
        }

        // 合法状态迁移表
        public static bool CanTransit(SlotState from, SlotState to)
        {
            switch (from)
            {
                case SlotState.Empty:
                    return to == SlotState.Occupied;
                case SlotState.Occupied:
                    return to == SlotState.Ready || to == SlotState.Releasing;
                case SlotState.Ready:
                    return to == SlotState.Releasing;
                case SlotState.Releasing:
                    return to == SlotState.Empty;
                default:
                    return false;
            }
        }

        // 切换状态，非法迁移直接拒绝
        private bool ChangeState(SlotState next)
        {
            if (state == next)
                return true;
            if (!CanTransit(state, next))
                return false;
            state = next;
            return true;
        }
    }

    // 白色格子 / 待发位队列：初始 5 个，扩容后按实际长度判断是否满员
    public sealed class SlotQueue
    {
        // 当前全部待发位
        public BeeSlot[] slots;

        // 队列长度：当前被占用的槽数（含占用 / 就绪 / 释放中）
        public int queueLength;

        // 是否锁输入：满员时为 true（表现层据此降透明仓库并拦截点击）
        public bool locksInput;

        public SlotQueue()
        {
            slots = new BeeSlot[BeeWordConst.SlotCapacity];
            for (int i = 0; i < slots.Length; i++)
                slots[i] = new BeeSlot(i);
            queueLength = 0;
            locksInput = false;
        }

        // 队列是否已满
        public bool IsFull
        {
            get { return queueLength >= slots.Length; }
        }

        // 查找第一个空槽下标，没有返回 -1
        public int FindEmptySlot()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].IsEmpty)
                    return i;
            }
            return -1;
        }

        // 入队一个色块：自动找空槽占用，满员或锁输入时拒绝
        public bool Enqueue(int batchId, out int slotIndex)
        {
            slotIndex = -1;
            if (locksInput)
                return false;
            int index = FindEmptySlot();
            if (index < 0)
                return false;
            if (!slots[index].Occupy(batchId))
                return false;
            slotIndex = index;
            RefreshQueueState();
            return true;
        }

        // 移动结束，该槽就绪
        public bool MarkReady(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= slots.Length)
                return false;
            return slots[slotIndex].MarkReady();
        }

        // 蜜蜂从该槽起飞：槽位进入 releasing
        public bool BeginRelease(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= slots.Length)
                return false;
            return slots[slotIndex].BeginRelease();
        }

        // 槽位回收完成：releasing -> empty，并重新计算队列长度与锁输入
        public bool Release(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= slots.Length)
                return false;
            if (!slots[slotIndex].Clear())
                return false;
            RefreshQueueState();
            return true;
        }

        internal void AppendSlot()
        {
            int index = slots.Length;
            System.Array.Resize(ref slots, index + 1);
            slots[index] = new BeeSlot(index);
            RefreshQueueState();
        }

        // 重开本局：全部清空
        public void Reset()
        {
            slots = new BeeSlot[BeeWordConst.SlotCapacity];
            for (int i = 0; i < slots.Length; i++)
                slots[i] = new BeeSlot(i);
            queueLength = 0;
            locksInput = false;
        }

        // 重新计算队列长度与锁输入
        private void RefreshQueueState()
        {
            int n = 0;
            for (int i = 0; i < slots.Length; i++)
            {
                if (!slots[i].IsEmpty)
                    n++;
            }
            queueLength = n;
            locksInput = queueLength >= slots.Length;
        }
    }
}