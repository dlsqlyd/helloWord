using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;

namespace Slot.Game
{
	public class ActivityCastleRankUIRewardObj : ActivityCastleRankUIRewardObjBase
	{
        private IReadOnlyList<ActivityCastleFightRankCfg> rewards;

        public override void Init()
        {
            base.Init();
            rewards = new List<ActivityCastleFightRankCfg>();
        }

        public override void RefreshContent()
        {
            rewards = ConfigCenter.ActivityCastleFightRankCfgColl.DataItems;
            e_scroll.RefillCells(rewards.Count);
            // e_rankTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_Tips103);
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as InvasionRankUIRewardCell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as InvasionRankUIRewardCell;
            cell.Refresh(rewards[idx]);
        }
    }
}
