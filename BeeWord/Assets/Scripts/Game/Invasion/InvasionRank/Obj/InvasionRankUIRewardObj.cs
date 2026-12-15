using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Slot.Data;

namespace Slot.Game
{
	public class InvasionRankUIRewardObj : InvasionRankUIRewardObjBase
	{
        private List<BossInvasionRankCfg> rewards;

        public override void Init()
        {
            base.Init();
            rewards = new List<BossInvasionRankCfg>();
        }

        public override void RefreshContent()
        {
            int lastDayRank = DataCenter.InvasionData.LastDayRankInfo?.Index ?? 0;
            if (lastDayRank > 0)
            {
                // e_rewardRankTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText11, lastDayRank);
            }
            else
            {
                // string noneRank = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter4);
                // e_rewardRankTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText11, noneRank);
            }

            int bossId = DataCenter.InvasionData.BossId;
            rewards.Clear();
            ConfigCenter.BossInvasionRankCfgColl.GetDataItems(c => c.BossID == bossId, rewards);
            e_scroll.RefillCells(rewards.Count);
            RefereshTime();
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

        private void RefereshTime()
        {
            // e_rewardTimeTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText12, GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd));
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleOnTick);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleOnTick);
        }

        private void HandleOnTick()
        {
            RefereshTime();
        }

    }
}
