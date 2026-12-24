namespace Slot.Game
{
    // 当前可见单词按顺序提前解冻，以下任意一项满足即触发。
    public static class BeeUnlockConfig
    {
        // 每个大蜂巢对应一个字母。只统计已露出且还有未认领小格的蜂巢。
        public const int MinAvailableLetters = 3;
        // 所有激活单词可认领的颜色去重后计数。
        public const int MinAvailableColors = 5;
        // 已采集小格数 / 激活单词全部小格数，范围 0~1。
        public const float ProgressThreshold = 0.75f;
    }
}
