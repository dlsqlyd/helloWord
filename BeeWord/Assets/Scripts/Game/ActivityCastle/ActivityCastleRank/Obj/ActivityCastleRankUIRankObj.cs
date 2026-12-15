using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class ActivityCastleRankUIRankObj : ActivityCastleRankUIRankObjBase
    {
        public MainBossPlayerObj Player1;
        public MainBossPlayerObj Player2;
        public MainBossPlayerObj Player3;

        public RankCell SelfRankCell;
        private List<NormalRankInfo> rankInfos;

        public override void Init()
        {
            base.Init();
            SelfRankCell.Init();
            SelfRankCell.SetParentUI(baseUI);
            rankInfos = new List<NormalRankInfo>();
            Player1.Init();
            Player2.Init();
            Player3.Init();
        }

        public void RefreshContent(IList<NormalRankInfo> rankList, IDictionary<int, CampDigestDetail> roleDetailList, RankSelfInfo rankSelfInfo)
        {
            RefreshTexts();
            rankInfos.Clear();

            Player1.RefreshInvasion(null, null);
            Player2.RefreshInvasion(null, null);
            Player3.RefreshInvasion(null, null);

            for (int i = 0; i < rankList.Count; i++)
            {
                var rank = rankList[i];
                if (i < 3)
                {
                    int roleId = rank.RoleDigest.RoleId;
                    roleDetailList.TryGetValue(roleId, out var campDigestDetail);
                    RefreshTopPlayerRank(rank.Index, rank, campDigestDetail);
                }
                rankInfos.Add(rank);
            }

            e_rankScroll.RefillCells(rankInfos.Count);
            SelfRankCell.RefreshSelfActCastleRank(rankSelfInfo);
            SelfRankCell.SetImgBtnCallBack(() =>
            {
                RectTransform iconRtf = (RectTransform)SelfRankCell.ImgBtn.transform;
                CommonPopUIController.Instance.OpenIconTips(iconRtf.position, ItemConst.ActCastleScore);
            });
        }

        private void RefreshTexts()
        {
            // e_rankTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_Tips103);
            // e_selfRankTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMyRank1);
        }

        private void RefreshTopPlayerRank(int rank, NormalRankInfo info, CampDigestDetail campDetail)
        {
            if (rank == 1) Player1.RefreshInvasion(info, campDetail, 0, true);
            else if (rank == 2) Player2.RefreshInvasion(info, campDetail, 0, true);
            else if (rank == 3) Player3.RefreshInvasion(info, campDetail, 0,true);
        }

        protected override void OnRankScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as RankCell;
            cell.Init();
            cell.SetParentUI(baseUI);
        }

        protected override void OnRankScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as RankCell;
            var info = rankInfos[idx];
            cell.RefreshActCastle(info);
            cell.guildTxt.gameObject.SetActive(false);
            cell.SetImgBtnCallBack(() =>
            {
                RectTransform iconRtf = (RectTransform)cell.ImgBtn.transform;
                CommonPopUIController.Instance.OpenIconTips(iconRtf.position, ItemConst.ActCastleScore);
            });
        }
    }
}
