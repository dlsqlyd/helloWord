namespace Slot.Game.BeeWord
{
    // 蜂巢拼词 30 种小格颜色（按色相顺序编号 01~30）
    // 选色原则：在 sRGB 池中按 CIELAB 最远点采样，30 色两两最小色差 ΔE >= 25.9，肉眼可明显区分
    public enum BeeColor
    {
        GrayBrown = 0,      // 01 灰棕   #8D6E63
        Caramel = 1,        // 02 焦糖棕 #974020
        Apricot = 2,        // 03 杏桃   #F4AB7B
        Orange = 3,         // 04 橙     #ED7626
        Golden = 4,         // 05 金黄   #EDC626
        Olive = 5,          // 06 橄榄   #978020
        Sprout = 6,         // 07 嫩芽黄 #DADF90
        Lime = 7,           // 08 青柠   #C6ED26
        Moss = 8,           // 09 苔绿   #4B8E29
        Leaf = 9,           // 10 嫩叶绿 #9BF47B
        BrightGreen = 10,   // 11 亮绿   #26ED26
        Mint = 11,          // 12 薄荷绿 #11D493
        DeepTeal = 12,      // 13 深青绿 #298E7A
        Cyan = 13,          // 14 湖青   #26EDED
        SkyBlue = 14,       // 15 浅天蓝 #82C9ED
        DeepSea = 15,       // 16 深海蓝 #29668E
        MistBlue = 16,      // 17 雾蓝   #7B9BF4
        Navy = 17,          // 18 藏青   #293E8E
        BrightBlue = 18,    // 19 亮蓝   #5066F1
        RoyalBlue = 19,     // 20 宝蓝   #1111D4
        Violet = 20,        // 21 紫罗兰 #802097
        BrightPurple = 21,  // 22 亮紫   #D326ED
        PinkPurple = 22,    // 23 粉紫   #F47BEC
        Plum = 23,          // 24 梅子红 #8E295F
        Rose = 24,          // 25 玫红   #ED2690
        LotusPink = 25,     // 26 藕粉   #DF90BA
        Coral = 26,         // 27 珊瑚红 #E75A6D
        Red = 27,           // 28 正红   #D4111E
        Indigo = 28,        // 29 靛紫   #823CDD
        LightMint = 29,     // 30 浅薄荷 #C7F0DB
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

    // 30 色 RGB 取值表：下标与 BeeColor 枚举值一一对应
    public static class BeeColorRgb
    {
        // 颜色总数
        public const int Count = 30;

        // RGB 表，顺序与 BeeColor 一致
        private static readonly BeeRgb[] Table = new BeeRgb[]
        {
            new BeeRgb(141, 110, 99),   // 01 灰棕   #8D6E63
            new BeeRgb(151, 64, 32),    // 02 焦糖棕 #974020
            new BeeRgb(244, 171, 123),  // 03 杏桃   #F4AB7B
            new BeeRgb(237, 118, 38),   // 04 橙     #ED7626
            new BeeRgb(237, 198, 38),   // 05 金黄   #EDC626
            new BeeRgb(151, 128, 32),   // 06 橄榄   #978020
            new BeeRgb(218, 223, 144),  // 07 嫩芽黄 #DADF90
            new BeeRgb(198, 237, 38),   // 08 青柠   #C6ED26
            new BeeRgb(75, 142, 41),    // 09 苔绿   #4B8E29
            new BeeRgb(155, 244, 123),  // 10 嫩叶绿 #9BF47B
            new BeeRgb(38, 237, 38),    // 11 亮绿   #26ED26
            new BeeRgb(17, 212, 147),   // 12 薄荷绿 #11D493
            new BeeRgb(41, 142, 122),   // 13 深青绿 #298E7A
            new BeeRgb(38, 237, 237),   // 14 湖青   #26EDED
            new BeeRgb(130, 201, 237),  // 15 浅天蓝 #82C9ED
            new BeeRgb(41, 102, 142),   // 16 深海蓝 #29668E
            new BeeRgb(123, 155, 244),  // 17 雾蓝   #7B9BF4
            new BeeRgb(41, 62, 142),    // 18 藏青   #293E8E
            new BeeRgb(80, 102, 241),   // 19 亮蓝   #5066F1
            new BeeRgb(17, 17, 212),    // 20 宝蓝   #1111D4
            new BeeRgb(128, 32, 151),   // 21 紫罗兰 #802097
            new BeeRgb(211, 38, 237),   // 22 亮紫   #D326ED
            new BeeRgb(244, 123, 236),  // 23 粉紫   #F47BEC
            new BeeRgb(142, 41, 95),    // 24 梅子红 #8E295F
            new BeeRgb(237, 38, 144),   // 25 玫红   #ED2690
            new BeeRgb(223, 144, 186),  // 26 藕粉   #DF90BA
            new BeeRgb(231, 90, 109),   // 27 珊瑚红 #E75A6D
            new BeeRgb(212, 17, 30),    // 28 正红   #D4111E
            new BeeRgb(130, 60, 221),   // 29 靛紫   #823CDD
            new BeeRgb(199, 240, 219),  // 30 浅薄荷 #C7F0DB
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

        // 仓格单批数量范围（1~5）
        public const int ColorBatchMinCount = 1;
        public const int ColorBatchMaxCount = 5;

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