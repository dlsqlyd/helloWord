using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Config;
using Qd.Proto;
using Google.Protobuf;
using Slot.Data;

namespace Slot.Game
{
	public class ActivityTurkeyRankUI : ActivityTurkeyRankUIBase
    {
        public override bool FullScreen => false;

        public enum TabType
        {
            Rank, Reward, None
        }

        public MainBossPlayerObj Player1;
        public MainBossPlayerObj Player2;
        public MainBossPlayerObj Player3;

        public RankCell SelfRankCell;

        private IReadOnlyList<ActivityTurkeyRankRewardCfg> rewards;
        private List<NormalRankInfo> rankInfos;
        private TabType curSubType;


        public override void Init()
        {
            base.Init();
            e_rankScroll.baseUI = this;
            e_rewardScroll.baseUI = this;
            SelfRankCell.SetParentUI(this);
            SelfRankCell.Init();
            Player1.Init();
            Player2.Init();
            Player3.Init();
            rewards = new List<ActivityTurkeyRankRewardCfg>();
            rankInfos = new List<NormalRankInfo>();
            //AdaptUI();
        }

        public override void Refresh()
        {
            RefreshTexts();
            curSubType = TabType.Rank;
            OnChange();
        }

        private void AdaptUI()
        {
            var rankScrollRect = e_rankScroll.GetComponent<ScrollRect>();
            var rankRectScroll = e_rankScroll.GetComponent<RectTransform>();
            var rankRectViewPort = rankScrollRect.viewport;
            rankRectScroll.sizeDelta = new Vector2(rankRectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rankRectScroll.sizeDelta.y));
            rankRectViewPort.sizeDelta = new Vector2(rankRectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rankRectViewPort.sizeDelta.y));

            var rewardScrollRect = e_rewardScroll.GetComponent<ScrollRect>();
            var rewardRectScroll = e_rewardScroll.GetComponent<RectTransform>();
            var rewardRectViewPort = rewardScrollRect.viewport;
            rewardRectScroll.sizeDelta = new Vector2(rewardRectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rewardRectScroll.sizeDelta.y));
            rewardRectViewPort.sizeDelta = new Vector2(rewardRectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rewardRectViewPort.sizeDelta.y));
        }


        private void RefreshTexts()
        {
            // e_rankTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_Tips103);
            // e_selfRankTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMyRank1);
            // e_rewardTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_Tips103);

            // e_rankBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter2);
            // e_rewardBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonReward);
        }

        private void ChangeTab(TabType subType)
        {
            if (curSubType == subType) return;
            curSubType = subType;
            OnChange();
        }

        private void OnChange()
        {
            e_rankGo.SetActive(false);
            e_rewardGo.SetActive(curSubType == TabType.Reward);
            e_rankLightBgGo.SetActive(curSubType == TabType.Rank);
            e_rewardLightBgGo.SetActive(curSubType == TabType.Reward);
            // e_titleTxt.text = ConfigCenter.GetGlobalString(curSubType == TabType.Rank ? GlobalLanguageId.ConfMainChapter2 : GlobalLanguageId.ConfCommonReward);
            if (curSubType == TabType.Rank)
            {
                RefreshRankPanel(DataCenter.ActivityTurkeyData.rankList, DataCenter.ActivityTurkeyData.rankSelfInfo);
            }
            else
            {
                rewards = ConfigCenter.ActivityTurkeyRankRewardCfgColl.DataItems;
                e_rewardScroll.RefillCells(rewards.Count);
            }
        }

        private void RefreshRankPanel(List<NormalRankInfo> rankList, RankSelfInfo rankSelfInfo)
        {
            int rankListCount = rankList.Count;
            e_rankGo.SetActive(true);
            rankInfos.Clear();
            rankInfos.AddRange(rankList);

            SelfRankCell.RefreshSelfActTurkeyRank(rankSelfInfo);

            e_rankScroll.RefillCells(rankInfos.Count);

            Player1.RefreshMainBossPlayer(null, null);
            Player2.RefreshMainBossPlayer(null, null);
            Player3.RefreshMainBossPlayer(null, null);

            for (int i = 0; i < rankList.Count; i++)
            {
                var rank = rankList[i];
                if (i < 3)
                {
                    int roleId = rank.RoleDigest.RoleId;
                    DataCenter.ActivityTurkeyData.RankTop3CampDigest.TryGetValue(roleId, out var campDigest);
                    RefreshTopPlayerRank(rank.Index, rank, campDigest);
                }
            }
        }

        private void RefreshTopPlayerRank(int rank, NormalRankInfo info, CampDigestDetail campDetail = null)
        {
            if (rank == 1) Player1.RefreshActTurkeyPlayer(info, campDetail);
            else if (rank == 2) Player2.RefreshActTurkeyPlayer(info, campDetail);
            else if (rank == 3) Player3.RefreshActTurkeyPlayer(info, campDetail);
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
            cell.RefreshActTurkey(info);
        }

        protected override void OnRewardScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as InvasionRankUIRewardCell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnRewardScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as InvasionRankUIRewardCell;
            var data = rewards[idx];
            cell.Refresh(data);
        }

        protected override void OnRankBtn()
        {
            ChangeTab(TabType.Rank);
        }

        protected override void OnRewardBtn()
        {
            ChangeTab(TabType.Reward);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

     /*   public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookRankActTurkey, HandleRspLookRankCastle);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookRankActTurkey, HandleRspLookRankCastle);
        }

        private void HandleRspLookRankCastle(IMessage message)
        {
            var data = message as RspLookRankActTurkey;
            if (data.Status == 0)
            {
                //RefreshRankPanel(data.RankList, data.RankSelfInfo);
            }
        }*/
    }
}
