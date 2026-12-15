using Slot.Config;
using Slot.Data;
using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;

namespace Slot.Game
{
    public class ActivityshadowRankUI : ActivityshadowRankUIBase
    {
        public override bool FullScreen => false;

        public MainBossPlayerObj Player1;
        public MainBossPlayerObj Player2;
        public MainBossPlayerObj Player3;

        public RankCell SelfRankCell;

        private List<NormalRankInfo> rankInfos;
        private RankSelfInfo rankSelfInfo;

        public override void Init()
        {
            base.Init();
            SelfRankCell.Init();
            SelfRankCell.SetParentUI(this);
            rankInfos = new List<NormalRankInfo>();
            Player1.Init();
            Player2.Init();
            Player3.Init();
        }

        public override void Refresh()
        {
            var ranks = DataCenter.ActivityShadowData.RankInfos;
            rankSelfInfo = DataCenter.ActivityShadowData.RankSelfInfo;
            rankInfos.Clear();
            RefreshTexts();

            Player1.RefreshInvasion(null, null);
            Player2.RefreshInvasion(null, null);
            Player3.RefreshInvasion(null, null);

            var roleDigestInfos = DataCenter.ActivityShadowData.RankRoleDetailList;

            for (int i = 0; i < ranks.Count; i++)
            {
                var rank = ranks[i];
                if (i < 3)
                {
                    int roleId = rank.RoleDigest.RoleId;
                    roleDigestInfos.TryGetValue(roleId, out var campDigestDetail);
                    RefreshTopPlayerRank(rank.Index, rank, campDigestDetail);
                }
                else
                {
                    rankInfos.Add(rank);
                }
            }

            e_rankScroll.RefillCells(rankInfos.Count);
            SelfRankCell.RefreshSelfShadowRank(rankSelfInfo);
        }

        private void RefreshTexts()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter2);
            // e_rankTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText10);
            // e_selfRankTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMyRank1);
        }

        private void RefreshTopPlayerRank(int rank, NormalRankInfo info, CampDigestDetail campDetail)
        {
            if (rank == 1) Player1.RefreshShadow(info, campDetail);
            else if (rank == 2) Player2.RefreshShadow(info, campDetail);
            else if (rank == 3) Player3.RefreshShadow(info, campDetail);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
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
            cell.RefreshShadow(info);
        }
    }
}