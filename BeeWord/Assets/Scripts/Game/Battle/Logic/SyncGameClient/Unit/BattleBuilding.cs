namespace BGame.Battle.Client
{
    // 建筑类战斗表现
    public class BattleBuilding : BattleViewObject
    {
        public override bool Hurt(string hurtEff, float time = 0.3f, string bindPos = "mid")
        {            
            if (!string.IsNullOrEmpty(hurtEff))
                PlaySimpleEffect(hurtEff, time, bindPos);
            return base.Hurt(hurtEff, time, bindPos);
        }
    }
}
