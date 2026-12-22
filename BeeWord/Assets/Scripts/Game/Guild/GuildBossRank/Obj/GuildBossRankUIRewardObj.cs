#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;

namespace Slot.Game
{
	public class GuildBossRankUIRewardObj// : GuildBossRankUIRewardObjBase
	{
        // private List<GuildBossRankCfg> rewards;
        //
        // public override void Init()
        // {
        //     base.Init();
        //     rewards = new List<GuildBossRankCfg>();
        // }
        //
        // public override void RefreshContent()
        // {
        //     e_rewardRankTipsTxt.text = null;
        //     rewards.Clear();
        //     var cfgs = ConfigCenter.GuildBossRankCfgColl.DataItems;
        //     for (int i = 0; i < cfgs.Count; i++)
        //     {
        //         rewards.Add(cfgs[i]);
        //     }
        //     e_scroll.RefillCells(rewards.Count);
        //     RefereshTime();
        // }
        //
        // protected override void OnScrollInit(BaseCell baseCell)
        // {
        //     var cell = baseCell as InvasionRankUIRewardCell;
        //     cell.SetParentUI(baseUI);
        //     cell.Init();
        // }
        //
        // protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        // {
        //     var cell = baseCell as InvasionRankUIRewardCell;
        //     cell.Refresh(rewards[idx]);
        // }
        //
        // private void RefereshTime()
        // {
        //     e_rewardTimeTipsTxt.text = null;//ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText12, GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd));
        // }
    }
}

#endif  // [disabled]
