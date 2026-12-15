using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Qd.Proto;
using Slot.Config;
using Google.Protobuf;

namespace Slot.Game
{
	public class ActivityCastleRankUI : ActivityCastleRankUIBase
	{
        public enum TabType
        {
            Rank, Reward, None
        }

        public override bool FullScreen => false;
        private ActivityCastleDataHub dataHub => DataCenter.ActivityCastleData;

        private TabType curSubType;

        private RspLookRankCastle rankData;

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
            rankData = (RspLookRankCastle)uiParams[1];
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
            if (curSubType == TabType.Rank)
            {
                e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter2);
                var rankObj = e_rankObj as ActivityCastleRankUIRankObj;
                rankObj.RefreshContent(rankData.RankList, rankData.RoleDetailList, rankData.RankSelfInfo);
            }
            else
            {
                // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonReward);
                e_rewardObj.RefreshContent();
            }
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
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncScoreCastle, HandleRspSyncScoreCastle);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookRankCastle, HandleRspLookRankCastle);
        }

        public override void RemoveEventListener()
        {
            e_rewardObj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncScoreCastle, HandleRspSyncScoreCastle);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookRankCastle, HandleRspLookRankCastle);
        }

        private void HandleRspSyncScoreCastle(IMessage message)
        {
            var data = message as RspSyncScoreCastle;
            if (data.Status != 0) return;

            OnChange();
        }

        private void HandleRspLookRankCastle(IMessage message)
        {
            var data = message as RspLookRankCastle;
            if (data.Status != 0) return;

            var rankObj = e_rankObj as ActivityCastleRankUIRankObj;
            rankObj.RefreshContent(data.RankList, data.RoleDetailList, data.RankSelfInfo);
        }

    }
}
