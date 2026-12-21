using System;

namespace Slot.Game.BeeWord
{
    // 单词栏状态：空 -> 部分填充 -> 刷新中（0.2s）-> 全部完成
    public enum WordBarState
    {
        // 空：本局尚未放置任何单词
        Idle,

        // 部分填充：正常接收字母落位
        Filling,

        // 刷新中：有单词完成并消失，0.2s 内刷新下一词，期间不接受落位
        Refreshing,

        // 全部完成：本关单词目标全部拼完
        Cleared,
    }

    // 单词栏里的一个槽位
    public sealed class WordBarSlot
    {
        // 槽位下标 0~2
        public int slotIndex;

        // 当前展示的单词 id，-1 表示空槽
        public int wordId;

        // 词长
        public int wordLength;

        // 每个位置是否已填充（与 Word.placed 同步）
        public bool[] filled;

        // 是否处于高亮状态（如可落位提示、完成闪光）
        public bool highlighted;

        public WordBarSlot(int slotIndex)
        {
            this.slotIndex = slotIndex;
            wordId = -1;
            wordLength = 0;
            filled = new bool[0];
            highlighted = false;
        }

        // 槽位是否为空
        public bool IsEmpty
        {
            get { return wordId < 0; }
        }

        // 是否整词已填满
        public bool IsFull
        {
            get
            {
                if (filled.Length == 0)
                    return false;
                for (int i = 0; i < filled.Length; i++)
                {
                    if (!filled[i])
                        return false;
                }
                return true;
            }
        }

        // 绑定一个单词到该槽位，并同步其填充状态
        public void Bind(Word word)
        {
            if (word == null)
            {
                Clear();
                return;
            }
            wordId = word.id;
            wordLength = word.Length;
            filled = new bool[word.Length];
            for (int i = 0; i < word.Length; i++)
                filled[i] = word.placed[i];
            highlighted = false;
        }

        // 清空槽位
        public void Clear()
        {
            wordId = -1;
            wordLength = 0;
            filled = new bool[0];
            highlighted = false;
        }
    }

    // 单词栏（WordBar）：管 3 个槽位与刷新节奏
    public sealed class WordBar
    {
        // 3 个槽位
        public WordBarSlot[] slots;

        // 当前状态
        public WordBarState state;

        public WordBar()
        {
            slots = new WordBarSlot[BeeWordConst.WordSlotCount];
            for (int i = 0; i < slots.Length; i++)
                slots[i] = new WordBarSlot(i);
            state = WordBarState.Idle;
        }

        // 是否刷新中：刷新中不接受落位，新字母要进等待队列（由 Letter.waiting 承接）
        public bool isRefreshing
        {
            get { return state == WordBarState.Refreshing; }
        }

        // 是否允许落位
        public bool CanAcceptPlacement
        {
            get { return state == WordBarState.Filling; }
        }

        // 开局：Idle -> Filling
        public bool Start()
        {
            if (state != WordBarState.Idle)
                return false;
            return ChangeState(WordBarState.Filling);
        }

        // 有单词拼满并开始消除：Filling -> Refreshing（0.2s 刷新窗口）
        public bool BeginRefresh()
        {
            if (state != WordBarState.Filling)
                return false;
            return ChangeState(WordBarState.Refreshing);
        }

        // 刷新窗口结束：有新词补上就回到 Filling，没有新词就进入 Cleared
        public bool EndRefresh(bool hasNextWord)
        {
            if (state != WordBarState.Refreshing)
                return false;
            return ChangeState(hasNextWord ? WordBarState.Filling : WordBarState.Cleared);
        }

        // 本关全部单词拼完：Filling / Refreshing -> Cleared
        public bool MarkCleared()
        {
            if (state != WordBarState.Filling && state != WordBarState.Refreshing)
                return false;
            return ChangeState(WordBarState.Cleared);
        }

        // 把单词当前落位进度同步到对应槽位
        public bool SyncWord(Word word)
        {
            if (word == null)
                return false;
            int index = FindSlotByWordId(word.id);
            if (index < 0)
                return false;
            WordBarSlot slot = slots[index];
            if (slot.filled.Length != word.Length)
                slot.filled = new bool[word.Length];
            for (int i = 0; i < word.Length; i++)
                slot.filled[i] = word.placed[i];
            return true;
        }

        // 按单词 id 找槽位，找不到返回 -1
        public int FindSlotByWordId(int wordId)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].wordId == wordId)
                    return i;
            }
            return -1;
        }

        // 重开本局：全部槽位清空并回到 Idle
        public void Reset()
        {
            for (int i = 0; i < slots.Length; i++)
                slots[i].Clear();
            state = WordBarState.Idle;
        }

        // 合法状态迁移表
        public static bool CanTransit(WordBarState from, WordBarState to)
        {
            switch (from)
            {
                case WordBarState.Idle:
                    return to == WordBarState.Filling;
                case WordBarState.Filling:
                    return to == WordBarState.Refreshing || to == WordBarState.Cleared;
                case WordBarState.Refreshing:
                    return to == WordBarState.Filling || to == WordBarState.Cleared;
                default:
                    return false;
            }
        }

        // 切换状态，非法迁移直接拒绝
        private bool ChangeState(WordBarState next)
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