using Slot.Config;
using System.Collections.Generic;

public class ActivityAgencyOrderEntity
{
    public int CfgId { get; private set; }
    public ActAgencyRewardState state { get; private set; }
    public int level { get; private set; }
    public int conditionVal { get; private set; }
    public List<Reward> normalRewards { get; private set; }
    public List<Reward> vipRewards { get; private set; }

    public ActivityAgencyOrderEntity(ActivityAgencyBattlepassCfg cfg)
    {
        CfgId = cfg.Id;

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
