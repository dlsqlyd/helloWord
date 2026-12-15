using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;

namespace Slot.Game
{
	public class ActivityTurkeyRewardUI : ActivityTurkeyRewardUIBase
	{
        public override bool FullScreen => false;

        public UIPreRewardsObj rewardObj;

        private ActivityTurkeyDataHub dataHub => DataCenter.ActivityTurkeyData;

        private IReadOnlyList<ActivityTurkeyCfg> cfgs;

        public override void Init()
        {
            base.Init();
            rewardObj.baseUI = this;
            rewardObj.Init();
        }

        public override void Refresh()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonReward);
            // e_lineTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText17);
            // e_noRankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter4);
            // e_tipTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText11);

            cfgs = ConfigCenter.ActivityTurkeyCfgColl.DataItems;

            ActivityTurkeyCfg selfCfg = ConfigCenter.ActivityTurkeyCfgColl.GetData(c => c.Id == dataHub.bossInfo?.LevelId);
            if (selfCfg == null) selfCfg = cfgs[cfgs.Count - 1];

            e_noRankTxt.gameObject.SetActive(false);
            e_onRankGo.gameObject.SetActive(true);
            e_rankNumTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, selfCfg.MonsterLevel);
            rewardObj.RefreshRewards(selfCfg.RewardKill);

            e_rewardScroll.RefillCells(cfgs.Count);
        }

        protected override void OnRewardScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as RankRewardCell;
            cell.Init();
            cell.SetParentUI(this);
        }

        protected override void OnRewardScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as RankRewardCell;
            var cfg = cfgs[idx];
            cell.Refresh(cfg);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
