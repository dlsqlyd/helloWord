using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class TowerRankUI : TowerRankUIBase
	{
        public override bool FullScreen => false;
        public WorldBossRankListRewardObj SelfRankObj;
        public override void Init()
        {
            base.Init();
            SelfRankObj.SetBaseUI(this);
            SelfRankObj.Init();
        }

        public override void Refresh()
        {
            RefreshRanks();
            RefreshSelfRank();
        }

        public override void LanguageChange()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips6);
            e_myRankTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips12);
            e_tipsTxt.text = string.Empty;
        }

        private void RefreshRanks()
        {
            var ranks = DataCenter.TowerData.RankList;
            e_scroll.RefillCells(ranks.Count);
        }

        private void RefreshSelfRank()
        {
            SelfRankObj.RefreshTowerSelfRank(DataCenter.TowerData.SelfRank);
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as TowerRankUICell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as TowerRankUICell;
            var rankData = DataCenter.TowerData.RankList[idx];
            cell.Refresh(rankData);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
