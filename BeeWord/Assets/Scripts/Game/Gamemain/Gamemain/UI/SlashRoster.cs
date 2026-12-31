namespace Slot.Game
{
    // 顺序与 Types 相同。解锁只依赖闯关最高星，重玩不重复累计。
    internal enum FruitSkill { Heavy, Boost, Focus, Brake, Grip, Slippery, Crown, Bounce, Rescue, Shell }

    internal readonly struct FruitTrait
    {
        internal readonly int Stars;
        internal readonly string Caption;
        internal readonly FruitSkill Skill;
        internal FruitTrait(int stars,string caption,FruitSkill skill)
        {
            Stars=stars; Caption=caption; Skill=skill;
        }
    }

    internal static class SlashRoster
    {
        internal static readonly FruitTrait[] Traits={
            new(0,"碰撞重量 +40%",FruitSkill.Heavy),
            new(0,"受伤后加速 2 秒",FruitSkill.Boost),
            new(0,"擦边后加速 3 秒",FruitSkill.Focus),
            new(3,"反向急刹",FruitSkill.Brake),
            new(6,"抵消八成坡面滑力",FruitSkill.Grip),
            new(9,"拥挤时加速突围",FruitSkill.Slippery),
            new(12,"抵挡一次上方切角",FruitSkill.Crown),
            new(16,"强化弹跳",FruitSkill.Bounce),
            new(20,"抵挡一次致命斩击",FruitSkill.Rescue),
            new(25,"硬壳挡住第一刀",FruitSkill.Shell)
        };

        internal static int StarsForBest(int tenths)=>tenths<=0?0:tenths>=800?3:tenths>=500?2:1;

        internal static bool CanBlock(FruitSkill skill,bool used,bool top,float ratio,float limit)
        {
            if(used) return false;
            return skill==FruitSkill.Shell || (skill==FruitSkill.Crown && top) ||
                (skill==FruitSkill.Rescue && ratio<limit);
        }

        internal static int Rank(float ratio,float[] rivals,int count)
        {
            int place=1;
            for(int i=0;i<count;i++) if(rivals[i]>ratio) place++;
            return place;
        }
    }
}
