using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Qd.Proto;
using System.Collections.Generic;
using Slot.Data;

namespace Slot.Game
{
	public class MainBossRankUI : MainBossRankUIBase
	{
        public override bool FullScreen => false;
        public MainBossPlayerObj Player1;
        public MainBossPlayerObj Player2;
        public MainBossPlayerObj Player3;

        public RankCell SelfRankCell;

        //private RspMainLevelRank rankData;

        private List<NormalRankInfo> rankInfos;

        public override void Init()
        {
            base.Init();
            SelfRankCell.Init();
            SelfRankCell.SetParentUI(this);
            rankInfos = new List<NormalRankInfo>();
        }

        public override void Refresh()
        {
            //RefreshTexts();
            //rankData = (RspMainLevelRank)uiParams[0];
            //rankInfos.Clear();
            //var rankList = rankData.RankList;
            //SelfRankCell.RefreshSelfMainBossRank(rankData.RankSelfInfo);
            //Player1.RefreshMainBossPlayer(null, null);
            //Player2.RefreshMainBossPlayer(null, null);
            //Player3.RefreshMainBossPlayer(null, null);

            //for (int i = 0; i < rankList.Count; i++)
            //{
            //    var rank = rankList[i];
            //    if (i < 3)
            //    {
            //        int roleId = rank.RoleDigest.RoleId;
            //        rankData.RoleDetailList.TryGetValue(roleId, out var campDigest);
            //        RefreshTopPlayerRank(rank.Index, rank, campDigest);
            //    }
            //    else
            //    {
            //        rankInfos.Add(rank);
            //    }
            //}

            //e_rankScroll.RefillCells(rankInfos.Count);
        }

        private void RefreshTexts()
        {
            // e_selfRankTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMyRank1);
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter2);
        }

        private void RefreshTopPlayerRank(int rank, NormalRankInfo info, CampDigestDetail campDetail = null)
        {
            if (rank == 1) Player1.RefreshMainBossPlayer(info, campDetail);
            else if (rank == 2) Player2.RefreshMainBossPlayer(info, campDetail);
            else if (rank == 3) Player3.RefreshMainBossPlayer(info, campDetail);
        }

        protected override void OnRankScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as RankCell;
            cell.Init();
            cell.SetParentUI(this);
        }

        protected override void OnRankScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as RankCell;
            var info = rankInfos[idx];
            cell.RefreshMainBossRank(info);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

    }
}
