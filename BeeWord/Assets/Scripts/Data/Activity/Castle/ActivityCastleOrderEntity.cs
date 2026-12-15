using Slot.Config;
using System.Collections.Generic;

public class ActivityCastleOrderEntity
{
    public BattlePassCfg battlepassCfg { get; private set; }

    public int CfgId { get; private set; }
    public ActAgencyRewardState state { get; private set; }
    public int level { get; private set; }
    public int conditionVal { get; private set; }

    public int orderType { get; private set; }

    public List<Reward> normalRewards { get; private set; }
    public List<Reward> vipRewards { get; private set; }


    public ActivityCastleOrderEntity(BattlePassCfg cfg)
    {
        battlepassCfg = cfg;

        CfgId = cfg.Id;
        orderType = cfg.Type;
        level = cfg.RewardLv;
        conditionVal = cfg.Level;
        normalRewards = cfg.NormalReward;
        vipRewards = cfg.BraveReward;
        state = ActAgencyRewardState.NotArrive;
    }

    public void SetState(ActAgencyRewardState state)
    {
        this.state = state;
    }

    public void Reset()
    {
        state = ActAgencyRewardState.NotArrive;
    }

}
