using System;

namespace Slot.Game.BeeWord
{
    // 单词状态：待拼 -> 拼写中 -> 完成中（消除动画）-> 已替换
    public enum WordState
    {
        // 待拼：还没有任何一位落位
        Unstarted,

        // 拼写中：至少一位已落位，还没填满
        Partial,

        // 完成中：所有位置已填满，正在播放消除动画
        Completing,

        // 已替换：消除完成，由下一词顶替
        Replaced,
    }

    // 单词（Word）：本关要拼出的一个目标词，记录逐位落位进度
    public sealed class Word
    {
        // 单词唯一 id
        public int id;

        // 完整单词文本（大写），如 HONEY
        public string text;

        // 逐位字母，与 text 等长
        public char[] letters;

        // 每位是否已落位
        public bool[] placed;

        // 卡位索引：下一处等待落位的空位下标，-1 表示已填满
        public int cursorIndex;

        // 是否本关剩余：仍计入本关单词目标（被替换后置 false）
        public bool isLevelRemaining;

        // 当前状态
        public WordState state;

        public Word(int id, string text, bool isLevelRemaining = true)
        {
            this.id = id;
            this.text = (text ?? string.Empty).ToUpperInvariant();
            letters = this.text.ToCharArray();
            placed = new bool[letters.Length];
            cursorIndex = letters.Length > 0 ? 0 : -1;
            this.isLevelRemaining = isLevelRemaining;
            state = WordState.Unstarted;
        }

        // 词长
        public int Length
        {
            get { return letters.Length; }
        }

        // 已落位数
        public int PlacedCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < placed.Length; i++)
                {
                    if (placed[i]) n++;
                }
                return n;
            }
        }

        // 是否所有位置都已填满
        public bool IsFull
        {
            get { return letters.Length > 0 && cursorIndex < 0; }
        }

        // 查找这个字母还能落到的槽位下标，找不到返回 -1
        public int FindSlot(char ch)
        {
            if (state == WordState.Completing || state == WordState.Replaced)
                return -1;
            char upper = char.ToUpperInvariant(ch);
            for (int i = 0; i < letters.Length; i++)
            {
                if (!placed[i] && letters[i] == upper)
                    return i;
            }
            return -1;
        }

        // 某一位字母落位：任一匹配字母落位即 partial；所有位置填满即 completing
        public bool Place(int index, char ch)
        {
            if (index < 0 || index >= letters.Length)
                return false;
            if (placed[index])
                return false;
            if (letters[index] != char.ToUpperInvariant(ch))
                return false;
            if (state == WordState.Completing || state == WordState.Replaced)
                return false;

            placed[index] = true;
            RefreshCursor();

            WordState next = IsFull ? WordState.Completing : WordState.Partial;
            return ChangeState(next);
        }

        // 消除动画播完（0.2s）后调用：completing -> replaced，不再计入本关剩余
        public bool MarkReplaced()
        {
            if (state != WordState.Completing)
                return false;
            isLevelRemaining = false;
            return ChangeState(WordState.Replaced);
        }

        // 刷新卡位索引：指向第一个尚未落位的空位
        private void RefreshCursor()
        {
            cursorIndex = -1;
            for (int i = 0; i < placed.Length; i++)
            {
                if (!placed[i])
                {
                    cursorIndex = i;
                    break;
                }
            }
        }

        // 合法状态迁移表
        public static bool CanTransit(WordState from, WordState to)
        {
            switch (from)
            {
                case WordState.Unstarted:
                    return to == WordState.Partial || to == WordState.Completing;
                case WordState.Partial:
                    return to == WordState.Completing;
                case WordState.Completing:
                    return to == WordState.Replaced;
                default:
                    return false;
            }
        }

        // 切换状态，非法迁移直接拒绝
        private bool ChangeState(WordState next)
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