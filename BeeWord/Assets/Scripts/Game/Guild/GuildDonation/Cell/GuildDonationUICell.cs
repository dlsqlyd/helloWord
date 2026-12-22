#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System;
using Slot.Data;

namespace Slot.Game
{
	public class GuildDonationUICell : GuildDonationUICellBase
	{
        public UIPreRewardsObj RewardsObj;
        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = baseUI;
            RewardsObj.Init();
        }

        public void Refresh(GuildDonateProgressCfg cfg)
        {
            int id = cfg.Id;
            bool got = DataCenter.GuildData.DonateRewardedIds.Contains(id);
            e_normalBgGo.SetActive(!got);
            e_gotBgGo.SetActive(got);
            e_valueTxt.text = GameUtils.Num2Str(cfg.Progress);
            RewardsObj.RefreshRewards(cfg.Reward, got, false);
        }
    }
}

#endif  // [disabled]
