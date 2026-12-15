using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;

namespace Slot.Game
{
	public class InvasionRankUIRewardCell : InvasionRankUIRewardCellBase
	{
        public UIPreRewardsObj RewardsObj;
        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = baseUI;
            RewardsObj.Init();
        }

        public void Refresh(BossInvasionRankCfg cfg)
        {
            RefreshPanel(cfg.Num, cfg.Reward);
        }

        public void Refresh(GuildBossRankCfg cfg)
        {
            RefreshPanel(cfg.Num, cfg.Reward);
        }

        public void Refresh(ActivityCastleFightRankCfg cfg)
        {
            RefreshPanel(cfg.Num, cfg.Reward);
        }

        public void Refresh(ActivityTurkeyRankRewardCfg cfg)
        {
            RefreshPanel(cfg.Num, cfg.Reward);
        }

        private void RefreshPanel(List<int> nums, List<Reward> rewards)
        {
            int count = nums.Count;
            e_rankTxt.text = count == 1 ? nums[0].ToString() : $"{nums[0]} - {nums[1]}";
            RewardsObj.RefreshRewards(rewards);
        }

    }
}
