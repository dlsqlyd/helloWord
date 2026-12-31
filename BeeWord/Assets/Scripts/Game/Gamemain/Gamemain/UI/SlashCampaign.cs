namespace Slot.Game
{
    // 顺序对应招式表。组合按关卡距离循环，首领在 33% 和 70% 换阶段。
    internal enum CutStyle { Diagonal, Chain, Cross, Parallel, Draw, Fan, Barrage, Return, Gate, Echo, Scissors, Fork, Sweep, Needle, MirrorSweep, MirrorNeedle }

    internal sealed class SwordMove
    {
        internal readonly string Name;
        internal readonly int Count, Color, Blades;
        internal readonly float Charge, Gap, Flight;
        internal SwordMove(string name,int count,float charge,float gap,float flight,int color,int blades=1)
        {
            Name=name; Count=count; Blades=blades; Charge=charge; Gap=gap; Flight=flight; Color=color;
        }
    }

    [System.Flags]
    internal enum BeltFeature { None=0, Spring=1, Squeeze=2, Tilt=4 }

    internal sealed class SlashLevel
    {
        internal readonly string Name;
        internal readonly int Seconds, Rivals, DropEvery, Cap;
        internal readonly float Rest, Reaction;
        internal readonly CutStyle[] Moves;
        internal readonly bool Giant, Boss;
        internal readonly BeltFeature Features;
        internal bool Uses(BeltFeature feature)=>(Features & feature)!=0;
        internal SlashLevel(string name,int seconds,int rivals,int dropEvery,int cap,
            float rest,float reaction,CutStyle[] moves,bool giant=false,bool boss=false,BeltFeature features=BeltFeature.None)
        {
            Name=name; Seconds=seconds; Rivals=rivals; DropEvery=dropEvery; Cap=cap;
            Features=features; Rest=rest; Reaction=reaction; Moves=moves; Giant=giant; Boss=boss;
        }
    }

    internal readonly struct BladePath
    {
        internal readonly float X,Slope;
        internal BladePath(float x,float slope){ X=x; Slope=slope; }

        // X 是刀面在果心参考高度 0.4 处的位置。方向在蓄力时锁定。
        internal static BladePath Plan(CutStyle style,int i,float width,float target,int direction)
        {
            float sign=i==0?-1:1;
            float side=System.Math.Abs(target)>.12f?(target>0?1:-1):direction;
            // 以传送带中线为镜轴，同时反转刀面横坐标和斜率。
            if(style==CutStyle.MirrorSweep || style==CutStyle.MirrorNeedle) side=-side;
            switch(style)
            {
                case CutStyle.Scissors:
                    return new BladePath(target+sign*.19f,-sign*.49f);
                case CutStyle.Fork:
                    return new BladePath(sign*(.96f+.38f*(width-1.55f)),sign*.36f);
                case CutStyle.MirrorSweep:
                case CutStyle.Sweep:
                    return new BladePath(side*(.36f+(width-.69f)*i*.5f),-side*.32f);
                case CutStyle.MirrorNeedle:
                case CutStyle.Needle:
                    // 两刀压住指定半场，远端第三刀隔出内侧通道。
                    if(i==0) return new BladePath(-side*(width-.10f),-side*.23f);
                    if(i==1) return new BladePath(side*.35f,side*.30f);
                    return new BladePath(side*(width-.21f),-side*.37f);
                default: throw new System.ArgumentOutOfRangeException(nameof(style));
            }
        }
    }

    internal static class SlashCampaign
    {
        const CutStyle D=CutStyle.Diagonal, C=CutStyle.Chain, X=CutStyle.Cross,
            P=CutStyle.Parallel, I=CutStyle.Draw, F=CutStyle.Fan, B=CutStyle.Barrage,
            R=CutStyle.Return, G=CutStyle.Gate, E=CutStyle.Echo;
        const BeltFeature S=BeltFeature.Spring, Q=BeltFeature.Squeeze, T=BeltFeature.Tilt;

        // 名称、刀数、蓄力秒、连刀间隔倍率、飞行时间倍率、预警色
        internal static readonly SwordMove[] Sword={
            new("斜斩",1,.30f,1,1,0x62E5FF),
            new("追身连斩",2,.34f,1,1,0xFFAC45),
            new("十字斩",2,.53f,.80f,1.06f,0xFF5470),
            new("平行斩",3,.49f,.94f,1.08f,0x9F94FF),
            new("居合斩",1,.82f,1,.52f,0xFFE65A),
            new("双刀扇斩",4,.74f,.94f,.96f,0xFF763B),
            new("疾风五连",5,.88f,.84f,.92f,0xFF4268),
            new("回旋三斩",3,.65f,1.04f,1,0x4DFFE1),
            new("合门四斩",4,.79f,.99f,1.04f,0xC2ABFF),
            new("残影追击",3,.76f,1.07f,.93f,0xFF8FA0),
            // Count 是挥刀次数，Blades 是一次出手产生的独立刀面数量。
            new("剪影双刃",1,.85f,1,1.09f,0xFF7189,2),
            new("双翼封边",1,.82f,1,1.04f,0x50F1D1,2),
            new("三线横扫",1,1.04f,1,1.13f,0xFF993E,3),
            new("三刃穿针",1,1.12f,1,1.09f,0xD69AFF,3),
            new("反向横扫",1,1.04f,1,1.13f,0xFFCC52,3),
            new("镜像穿针",1,1.12f,1,1.09f,0x80BCFF,3)
        };

        // 名称、目标秒数、开场对手数、补投间隔秒（0关闭）、对手上限、休息倍率、AI反应秒、刀序、巨瓜、首领
        internal static readonly SlashLevel[] Levels={
            new("初见刀光",20,2,0,2,1.65f,.32f,new[]{D}),
            new("左右开弓",25,3,0,3,1.36f,.30f,new[]{D,D,D}),
            new("争夺落点",25,6,0,6,1.28f,.27f,new[]{D}),
            new("二连击",30,5,0,5,1.26f,.25f,new[]{C,D,D}),
            new("交叉锋线",35,6,0,6,1.14f,.22f,new[]{X,D,C,D}),
            new("水果雨",30,3,4,8,1.38f,.23f,new[]{D,C,D}),
            new("三道刀光",35,4,4,9,1.2f,.21f,new[]{P,D,C}),
            new("巨瓜来袭",35,4,4,9,1.18f,.19f,new[]{C,D,X,P},true),
            new("瞬息拔刀",40,5,4,10,1.04f,.16f,new[]{I,D,C,P,X},true),
            new("双刀首领",50,5,3,11,.98f,.13f,new[]{X,P,D,C},true,true),
            new("弹簧踏板",28,3,0,3,1.42f,.26f,new[]{D,C,D},features:BeltFeature.Spring),
            new("狭路争先",32,4,5,6,1.35f,.24f,new[]{D,X,C},features:BeltFeature.Squeeze),
            new("摇摆厨房",33,4,5,7,1.3f,.22f,new[]{D,C,P},features:BeltFeature.Tilt),
            new("弹跳突围",38,4,4,7,1.18f,.19f,new[]{C,P,X,D},features:BeltFeature.Spring|BeltFeature.Squeeze),
            new("刀尖平衡",45,5,5,8,1.12f,.16f,new[]{X,D,I,C,P},boss:true,
                features:BeltFeature.Spring|BeltFeature.Squeeze|BeltFeature.Tilt),
            new("折返练习",34,3,6,6,1.29f,.21f,new[]{CutStyle.Scissors,R,D,C},features:S),
            new("逆风回旋",37,4,5,7,1.21f,.19f,new[]{D,R,CutStyle.Scissors,C},features:T),
            new("巨瓜夹道",40,4,5,8,1.17f,.18f,new[]{P,R,D,I},true,false,Q),
            new("踏空折返",42,5,4,8,1.12f,.17f,new[]{R,X,F,D},features:S|T),
            new("碧风剑客",48,4,5,8,1.08f,.16f,new[]{R,C,D},false,true,S|T),
            new("合门试炼",36,3,6,6,1.27f,.20f,new[]{CutStyle.Fork,G,D,P},features:Q),
            new("倾斜双门",40,4,5,7,1.19f,.18f,new[]{G,C,CutStyle.Fork,R},features:T),
            new("果雨围城",42,5,4,9,1.15f,.17f,new[]{CutStyle.Sweep,F,D,G,I},true,false,S),
            new("窄桥突围",45,4,5,7,1.11f,.16f,new[]{P,R,CutStyle.MirrorSweep,X},features:T|Q),
            new("紫电守门人",52,4,5,8,1.06f,.15f,new[]{G,P,D},true,true,T|Q),
            new("残影初现",38,3,6,6,1.24f,.19f,new[]{E,D,C},features:T),
            new("弹道追踪",42,4,5,8,1.16f,.17f,new[]{CutStyle.Needle,E,R,P,I},features:S|Q),
            new("乱刃果园",45,5,4,9,1.12f,.16f,new[]{B,CutStyle.Sweep,E,CutStyle.MirrorNeedle,G},true,false,S|T),
            new("极限刀阵",48,5,5,8,1.09f,.15f,new[]{CutStyle.Needle,X,CutStyle.Fork,G,CutStyle.Sweep,I,CutStyle.MirrorNeedle,CutStyle.MirrorSweep},features:S|Q|T),
            new("赤月影主",60,5,5,9,1.04f,.14f,new[]{E,R,G},true,true,S|Q|T)
        };
        internal static CutStyle Move(int level,int wave,float progress)
        {
            var stage=Levels[level];
            if(stage.Boss) return SlashChallenges.BossMove(level,SlashChallenges.Phase(progress),wave);
            return stage.Moves[wave%stage.Moves.Length];
        }

        internal static int Stars(float ratio,bool won)=>!won?0:ratio>=.8f?3:ratio>=.5f?2:1;
    }
}
