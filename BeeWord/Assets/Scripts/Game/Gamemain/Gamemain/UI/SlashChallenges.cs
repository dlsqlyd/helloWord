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
        internal static CutStyle EndlessMove(int tier,int wave)
        {
            if(tier>=4 && wave%6==2)
            {
                if(tier>=8 && wave%12==8) return wave%24==8?CutStyle.Needle:CutStyle.MirrorNeedle;
                if(tier>=6 && wave%12==2) return wave%24==2?CutStyle.Sweep:CutStyle.MirrorSweep;
                return wave%12==2?CutStyle.Scissors:CutStyle.Fork;
            }
            if(tier>=5 && wave%5==4) return tier>=7 && wave%10==9 ? B : F;
            return Survival.Moves[wave%(tier==1?4:tier==2?8:Survival.Moves.Length)];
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
        internal static CutStyle BossMove(int level,int phase,int wave)
        {
            var pattern=(level==9?Twins:level==14?Storm:level==19?Wind:level==24?Gatekeeper:Eclipse)[phase-1];
            return pattern[wave%pattern.Length];
        }
    }
}
