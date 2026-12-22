#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System;

namespace Slot.Game
{
    public class GuildBossDailyRewardUICell : GuildBossDailyRewardUICellBase
    {
        public UIPreRewardsObj RewardsObj;
        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = baseUI;
            RewardsObj.Init();
        }

        public void Refresh(GuildBossCfg cfg)
        {
            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, cfg.Id);
            RewardsObj.RefreshRewards(cfg.Reward);
        }
    }
}

#endif  // [disabled]
