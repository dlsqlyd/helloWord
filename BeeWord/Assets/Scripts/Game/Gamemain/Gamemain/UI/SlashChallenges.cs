using System;

namespace Slot.Game
{
    internal enum SlashMode { Story, Royale, Endless, Daily }

    internal readonly struct DailyCourse
    {
        internal readonly int Day, Fruit, Level;
        internal readonly string Label;
        internal static int DateId(DateTime localDate)=>(int)(localDate.Date-new DateTime(2000,1,1)).TotalDays;
        internal DailyCourse(DateTime localDate)
        {
            var date=localDate.Date;
            Day=DateId(date);
            Label=date.ToString("MM/dd",System.Globalization.CultureInfo.InvariantCulture);
            // 相邻日期轮换水果，固定当天赛道，不改动全局 Unity 随机状态。
            Fruit=(Day*7+3)%SlashRoster.Traits.Length;
            Level=3+new Random(Day).Next(SlashCampaign.Levels.Length-3);
        }
    }

    internal struct DodgeChain
    {
        internal const float Window=4f;
        internal int Count,Peak,Points;
        internal float Until;
        internal int Multiplier=>Math.Min(5,Math.Max(1,Count));
        internal void Break() { Count=0; Until=0; }
        internal int Add(float now)
        {
            Count=now<Until?Count+1:1;
            Peak=Math.Max(Peak,Count);
            Until=now+Window;
            int reward=100*Multiplier;
            Points+=reward;
            return reward;
        }
    }

    internal static class SlashChallenges
    {
        const CutStyle D=CutStyle.Diagonal,C=CutStyle.Chain,X=CutStyle.Cross,
            P=CutStyle.Parallel,I=CutStyle.Draw,F=CutStyle.Fan,B=CutStyle.Barrage,
            R=CutStyle.Return,G=CutStyle.Gate,E=CutStyle.Echo;
        internal static readonly SlashLevel Survival=new SlashLevel("无尽生存",30,3,5,8,1,.19f,
            new[]{D,D,C,D,C,X,P,C,I,D,P,X},true,false,BeltFeature.Squeeze|BeltFeature.Tilt);

        internal static int Tier(float seconds)=>1+(int)(seconds/30f);
        // 有限模式按目标时长推进，无尽模式逐渐逼近上限，不受碰撞后退影响。
        internal static float Pressure(float seconds,int duration,bool endless)=>
            endless?seconds/(seconds+90f):Math.Min(1f,seconds/duration);

        // 在原有各关卡 CD 的基础上提速，最后 20% 保持两倍节奏。
        internal static float CooldownScale(float pressure)=>
            1f/(1.2f+.8f*Math.Min(1f,Math.Max(0f,pressure)/.8f));

        internal static float ComplexChance(float p,int level,bool boss,bool survival)
        {
            if(boss) return .45f+.50f*p;
            if(survival) return .18f+.76f*p;
            float difficulty=Math.Min(1f,level/26f);
            return .06f+.25f*difficulty+(.50f+.12f*difficulty)*p;
        }

        static readonly CutStyle[] EndlessPool={
            C,X,P,I,CutStyle.Scissors,CutStyle.Fork,F,CutStyle.Sweep,CutStyle.MirrorSweep,
            B,CutStyle.Needle,CutStyle.MirrorNeedle
        };

        static float Weight(CutStyle candidate,CutStyle previous,float p)
        {
            if(candidate==D) return 0;
            var attack=SlashCampaign.Sword[(int)candidate];
            int rank=Math.Max(attack.Count-2,attack.Blades-1);
            float weight=rank>0?.45f+1.55f*p:1;
            return candidate==previous?weight*.25f:weight;
        }

        // 每局只抽一次，零基轮次 2~4。前两轮练习移动，最迟第五轮必出。
        internal const int IntroLevels=3;
        internal static int IntroWave(int level,bool endless,bool royale,Random random)=>
            !endless && !royale && level<IntroLevels ? random.Next(2,5) : -1;

        internal static CutStyle PickMove(SlashLevel stage,int level,bool endless,bool royale,
            int tier,int bossPhase,int wave,float p,CutStyle previous,Random random,int introWave)
        {
            if(introWave>=0)
            {
                if(wave!=introWave) return D;
            }
            else if(random.NextDouble()>=ComplexChance(p,level,stage.Boss,endless||royale)) return D;
            var pool=endless?EndlessPool:stage.Boss?BossPool(level,bossPhase):stage.Moves;
            int count=endless?(tier==1?1:tier==2?3:tier==3?4:tier==4?6:tier==5?7:
                tier==6?9:tier==7?10:pool.Length):pool.Length;
            float total=0;
            for(int i=0;i<count;i++) total+=Weight(pool[i],previous,p);
            double roll=random.NextDouble()*total;
            for(int i=0;i<count;i++)
            {
                roll-=Weight(pool[i],previous,p);
                if(roll<0) return pool[i];
            }
            return C;
        }

        internal static int Phase(float progress)=>progress<.33f?1:progress<.70f?2:3;
        static readonly CutStyle[][] Twins={
            new[]{X,P,D,C}, new[]{F,C,X,P,I}, new[]{B,X,F,I,C}
        };
        static readonly CutStyle[][] Storm={
            new[]{P,X,I,C}, new[]{B,P,C,I}, new[]{F,I,B,X,P}
        };
        static readonly CutStyle[][] Wind={
            new[]{R,C,D}, new[]{CutStyle.Scissors,R,X,F,C}, new[]{R,I,F,R,B}
        };
        static readonly CutStyle[][] Gatekeeper={
            new[]{G,P,D}, new[]{CutStyle.Fork,G,R,X,P}, new[]{CutStyle.Sweep,B,CutStyle.MirrorSweep,I,G,F}
        };
        static readonly CutStyle[][] Eclipse={
            new[]{CutStyle.Scissors,E,R,G}, new[]{CutStyle.Sweep,E,X,CutStyle.Fork,I}, new[]{CutStyle.Needle,B,CutStyle.MirrorNeedle,G,CutStyle.Sweep,F,CutStyle.MirrorSweep,I}
        };
        static CutStyle[] BossPool(int level,int phase)=>
            (level==9?Twins:level==14?Storm:level==19?Wind:level==24?Gatekeeper:Eclipse)[phase-1];
    }
}
