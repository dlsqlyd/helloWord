namespace Slot.Game.BeeWord
{
    // 字母实例状态：在蜂巢 -> 释放 -> 飞行 -> 落位；无匹配空位时：释放 -> 等待 -> 转花粉
    public enum LetterState
    {
        // 在蜂巢：仍归属蜂巢，蜂巢清空才会释放
        Attached,

        // 释放：放大浮起 0.15s
        Releasing,

        // 飞行：0.45s 飞向目标空位
        Flying,

        // 落位：已填进单词槽，终态不可再变
        Placed,

        // 等待：暂无匹配空位，明暗呼吸 1.2s 等候（新词滑入有空位时仍可补飞）
        Waiting,

        // 转花粉：超时未等到空位，转为花粉奖励
        Converted,
    }

    // 字母（Letter）：字母实例，与“字母字符”不同，每个蜂巢释放一枚
    public sealed class Letter
    {
        // 字母实例 id
        public int id;

        // 字母字符（大写）
        public char character;

        // 所属蜂巢 id
        public int hiveId;

        // 目标单词 id，-1 表示还没有目标
        public int targetWordId;

        // 目标空位下标（单词内第几位），-1 表示还没有目标
        public int targetIndex;

        // 是否已消耗：落位或转花粉后为 true
        public bool consumed;

        // 当前状态
        public LetterState state;

        public Letter(int id, char character, int hiveId)
        {
            this.id = id;
            this.character = char.ToUpperInvariant(character);
            this.hiveId = hiveId;
            targetWordId = -1;
            targetIndex = -1;
            consumed = false;
            state = LetterState.Attached;
        }

        // 是否已有明确的目标空位
        public bool HasTarget
        {
            get { return targetWordId >= 0 && targetIndex >= 0; }
        }

        // 蜂巢清空释放字母：attached -> releasing
        public bool Release()
        {
            if (state != LetterState.Attached)
                return false;
            return ChangeState(LetterState.Releasing);
        }

        // 浮起动画结束：有匹配空位就飞过去，没有就原地等待
        public bool BeginFlyOrWait(int wordId, int index)
        {
            if (state != LetterState.Releasing)
                return false;

            if (wordId >= 0 && index >= 0)
            {
                targetWordId = wordId;
                targetIndex = index;
                return ChangeState(LetterState.Flying);
            }
            return ChangeState(LetterState.Waiting);
        }

        // 等待期间出现匹配空位（如新词滑入）：waiting -> flying，补飞
        public bool BeginFly(int wordId, int index)
        {
            if (state != LetterState.Waiting)
                return false;
            if (wordId < 0 || index < 0)
                return false;

            targetWordId = wordId;
            targetIndex = index;
            return ChangeState(LetterState.Flying);
        }

        // 飞抵目标空位：flying -> placed，落位后不可再变
        public bool Arrive()
        {
            if (state != LetterState.Flying)
                return false;
            if (!ChangeState(LetterState.Placed))
                return false;
            consumed = true;
            return true;
        }

        // 等待超时转花粉：waiting -> converted
        public bool ConvertToPollen()
        {
            if (state != LetterState.Waiting)
                return false;
            if (!ChangeState(LetterState.Converted))
                return false;
            consumed = true;
            return true;
        }

        // 合法状态迁移表
        public static bool CanTransit(LetterState from, LetterState to)
        {
            switch (from)
            {
                case LetterState.Attached:
                    return to == LetterState.Releasing;
                case LetterState.Releasing:
                    return to == LetterState.Flying || to == LetterState.Waiting;
                case LetterState.Flying:
                    return to == LetterState.Placed;
                case LetterState.Waiting:
                    return to == LetterState.Flying || to == LetterState.Converted;
                default:
                    return false;
            }
        }

        // 切换状态，非法迁移直接拒绝
        private bool ChangeState(LetterState next)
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