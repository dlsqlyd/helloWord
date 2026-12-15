using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;

namespace Slot.Game
{
    public class InvasionRankUI : InvasionRankUIBase
    {
        public enum TabType
        { 
            Rank, Reward, None
        }

        public override bool FullScreen => false;
        private InvasionDataHub dataHub => DataCenter.InvasionData;

        private TabType curSubType;

        private RspActInvasionRank rankData;

        public override void Init()
        {
            base.Init();
            e_rankObj.SetBaseUI(this);
            e_rewardObj.SetBaseUI(this);
            e_rankObj.Init();
            e_rewardObj.Init();
        }

        public override void Refresh()
        {
            curSubType = TabType.None;
            int subType = (int)uiParams[0];
            rankData = (RspActInvasionRank)uiParams[1];
            // e_rankBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter2);
            // e_rewardBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonReward);
            ChangeTab((TabType)subType);
        }

        private void ChangeTab(TabType subType)
        {
            if (curSubType == subType) return;
            curSubType = subType;
            OnChange();
        }

        private void OnChange()
        {
            e_rankObj.gameObject.SetActive(curSubType == TabType.Rank);
            e_rewardObj.gameObject.SetActive(curSubType == TabType.Reward);
            e_rankLightBgGo.SetActive(curSubType == TabType.Rank);
            e_rewardLightBgGo.SetActive(curSubType == TabType.Reward);
            // if (curSubType == TabType.Rank)
            // {
            //     e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter2);
            //     var rankObj = e_rankObj as InvasionRankUIRankObj;
            //     rankObj.RefreshContent(rankData.RankList, rankData.RoleDetailList, rankData.RankSelfInfo);
            // }
            // else
            // {
            //     e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonReward);
            //     e_rewardObj.RefreshContent();
            // }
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

        public override void InitEventListener()
        {
            e_rewardObj.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActInvasionSync, HandleRspActInvasionSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActInvasionRank, HandleRspActInvasionRank);
        }

        public override void RemoveEventListener()
        {
            e_rewardObj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActInvasionSync, HandleRspActInvasionSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActInvasionRank, HandleRspActInvasionRank);
        }

        private void HandleRspActInvasionSync(IMessage message)
        {
            var data = message as RspActInvasionSync;
            if (data.Status != 0) return;

            OnChange();
        }

        private void HandleRspActInvasionRank(IMessage message)
        {
            var data = message as RspActInvasionRank;
            if (data.Status != 0) return;

            var rankObj = e_rankObj as InvasionRankUIRankObj;
            rankObj.RefreshContent(data.RankList, data.RoleDetailList, data.RankSelfInfo);
        }
    }
}
