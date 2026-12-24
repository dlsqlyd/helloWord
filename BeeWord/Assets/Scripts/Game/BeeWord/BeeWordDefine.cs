namespace Slot.Game
{
    // 关卡和预制体使用连续编号 0~19。
    public enum BeeColor
    {
        GrayBrown = 0, // #808697
        Caramel = 1, // #853D18
        Apricot = 2, // #FFB789
        Orange = 3, // #FF8100
        Golden = 4, // #FFDB00
        Plum = 5, // #94004E
        Rose = 6, // #FF2289
        Lime = 7, // #BAFA00
        Moss = 8, // #478818
        Red = 9, // #EC1C27
        BrightGreen = 10, // #18DC36
        LightMint = 11, // #78FFBA
        DeepTeal = 12, // #00605B
        Cyan = 13, // #00E8FF
        SkyBlue = 14, // #68ADFF
        BrightBlue = 15, // #224BFF
        PinkPurple = 16, // #FF90E8
        Navy = 17, // #20255D
        Violet = 18, // #7315AF
        BrightPurple = 19, // #C038FF
    }

    // 单个颜色的 RGB 值（纯 C#，不依赖 UnityEngine.Color32；表现层可用 new Color32(rgb.r, rgb.g, rgb.b, 255) 转换）
    public struct BeeRgb
    {
        // 红分量 0~255
        public byte r;

        // 绿分量 0~255
        public byte g;

        // 蓝分量 0~255
        public byte b;

        public BeeRgb(byte r, byte g, byte b)
        {
            this.r = r;
            this.g = g;
            this.b = b;
        }

        // 转成 "#RRGGBB"
        public string ToHex()
        {
            return string.Format("#{0:X2}{1:X2}{2:X2}", r, g, b);
        }
    }

    // 20 色 RGB 取值表：下标与 BeeColor 枚举值一一对应
    public static class BeeColorRgb
    {
        // 颜色总数
        public const int Count = 20;

        // RGB 表，顺序与 BeeColor 一致
        private static readonly BeeRgb[] Table = new BeeRgb[]
        {
            new BeeRgb(128, 134, 151), // GrayBrown
            new BeeRgb(133, 61, 24), // Caramel
            new BeeRgb(255, 183, 137), // Apricot
            new BeeRgb(255, 129, 0), // Orange
            new BeeRgb(255, 219, 0), // Golden
            new BeeRgb(148, 0, 78), // Plum
            new BeeRgb(255, 34, 137), // Rose
            new BeeRgb(186, 250, 0), // Lime
            new BeeRgb(71, 136, 24), // Moss
            new BeeRgb(236, 28, 39), // Red
            new BeeRgb(24, 220, 54), // BrightGreen
            new BeeRgb(120, 255, 186), // LightMint
            new BeeRgb(0, 96, 91), // DeepTeal
            new BeeRgb(0, 232, 255), // Cyan
            new BeeRgb(104, 173, 255), // SkyBlue
            new BeeRgb(34, 75, 255), // BrightBlue
            new BeeRgb(255, 144, 232), // PinkPurple
            new BeeRgb(32, 37, 93), // Navy
            new BeeRgb(115, 21, 175), // Violet
            new BeeRgb(192, 56, 255), // BrightPurple
        };

        // 取某个颜色的 RGB，越界时回落到第一个颜色
        public static BeeRgb Get(BeeColor color)
        {
            int index = (int)color;
            if (index < 0 || index >= Table.Length)
                return Table[0];
            return Table[index];
        }

        // 取某个颜色的 "#RRGGBB"
        public static string GetHex(BeeColor color)
        {
            return Get(color).ToHex();
        }
    }

    // 蜂巢拼词数据层常量：容量与各状态的停留时长（秒），与需求文档保持一致
    public static class BeeWordConst
    {
        // 单词栏槽位数
        public const int WordSlotCount = 3;

        // 待发位（白色格子）数量
        public const int SlotCapacity = 5;

        // 仓格单批数量范围（10~36）
        public const int ColorBatchMinCount = 10;
        public const int ColorBatchMaxCount = 36;

        // 单词拼满 -> 消除动画 -> 0.2s 后替换为下一词
        public const float WordReplaceDelay = 0.2f;

        // 字母释放：放大浮起 0.15s，再飞行 0.45s 落位
        public const float LetterRiseDuration = 0.15f;
        public const float LetterFlyDuration = 0.45f;

        // 字母无匹配空位：明暗呼吸 1.2s 一循环，等待 0.4s 后转花粉
        public const float LetterWaitBreathDuration = 1.2f;
        public const float LetterWaitToPollenDelay = 0.4f;

        // 大蜂巢清空淡出 0.35s
        public const float HiveClearDuration = 0.35f;

        // 蜜蜂：盘旋 0.25s，飞行 0.4s
        public const float BeeSpinDuration = 0.25f;
        public const float BeeFlyDuration = 0.4f;

        // 仓格按下 0.1s
        public const float ColorPressDuration = 0.1f;

        // 被遮挡压暗 30%（表现层用）
        public const float CoveredDimAlpha = 0.30f;

        // 已采小格残留 5% 透明印记（仅视觉，不参与判定）
        public const float CollectedMarkAlpha = 0.05f;
    }
}