using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using System;

namespace Slot.Game
{
	public class ActivityCastleMainUICastleObj : ActivityCastleMainUICastleObjBase
	{
        public List<ActivityCastleItemObj> castleObjs;
        public CommonResObj ticketRes;

        private ActivityCastleDataHub dataHub => DataCenter.ActivityCastleData;


        private bool isOpenRankUI;

        public override void Init()
        {
            base.Init();
            ticketRes.SetBaseUI(baseUI);
            ticketRes.Init();
            ticketRes.e_itemAddBtn.AddClickListener(OnClickTicket);
            for (int i = 0; i < castleObjs.Count; i++)
            {
                var obj = castleObjs[i];
                obj.SetBaseUI(baseUI);
                obj.Init();
            }
        }

        public override void Refresh()
        {
            ticketRes.Refresh();
            RefreshTexts();
        }

        public override void RefreshContent()
        {
            var sortHelper = gameObject.GetComponent<UISortObjHelper>();
            sortHelper?.SortObjList(baseUI.BaseCanvas.sortingOrder);

            for (int i = 0; i < castleObjs.Count; i++)
            {
                var obj = castleObjs[i];
                obj.Refresh();
            }

            isOpenRankUI = false;
        }

        private void RefreshTexts()
        {
            /* GameUtils.SetLanImage(baseUI, e_titleImg, "activity_castle1");*/
            e_rankBtnNameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter2);
        }

        private void OnClickTicket()
        {
            var ui = baseUI as ActivityCastleMainUI;
            if (ui) ui.SkipToTab(ActivityCastleMainUI.TabType.Gift);
        }

        protected override void OnRankBtn()
        {
            isOpenRankUI = true;
            ActivityController.Instance.SendLookRankCastle();
        }

        protected override void OnHelpBtn()
        {
        }

        public override void InitEventListener()
        {
            ticketRes.InitEventListener();
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshRemainTime);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActCastle, HandleRspSyncActCastle);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMatchPvpCastle, HandleRspMatchPvpCastle);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncScoreCastle, HandleRspSyncScoreCastle);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspJoinCastle, HandleRspJoinCastle);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookRankCastle, HandleRspLookRankCastle);
        }

        public override void RemoveEventListener()
        {
            ticketRes.RemoveEventListener();
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshRemainTime);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActCastle, HandleRspSyncActCastle);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMatchPvpCastle, HandleRspMatchPvpCastle);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncScoreCastle, HandleRspSyncScoreCastle);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspJoinCastle, HandleRspJoinCastle);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookRankCastle, HandleRspLookRankCastle);
        }

        private void RefreshRemainTime()
        {
            string formatTime = GameUtils.FormatTime(dataHub.Cd);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
            e_timeTxt.text = time;
        }

        private void HandleRspSyncActCastle(IMessage message)
        {
            var data = message as RspSyncActCastle;
            if (data.Status != 0) return;

            RefreshContent();
        }

        private void HandleRspMatchPvpCastle(IMessage message)
        {
            var data = message as RspMatchPvpCastle;
            if (data.Status != 0) return;
            RefreshContent();
        }

        private void HandleRspSyncScoreCastle(IMessage message)
        {
            var data = message as RspSyncScoreCastle;
            if (data.Status != 0) return;
            RefreshContent();
        }

        private void HandleRspJoinCastle(IMessage message)
        {
            var data = message as RspJoinCastle;

            if (data.Status == (int)ActCastleJoinServerCode.Guard)
            {
                // 挑战守卫
                ActivityController.Instance.OpenActCastleGuardUI(data.JoinCastleId, OnClickTicket);
                return;
            }

            if (data.Status == (int)ActCastleJoinServerCode.Match)
            {
                int joinCastleId = data.JoinCastleId;

                var cfg = ConfigCenter.ActivityCastleFightCfgColl.GetDataById(joinCastleId);
                string castleName = ConfigCenter.GetGlobalString(cfg?.CastleName);
                string content = "";//ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCastleFightText12, castleName);
                var tipsData = new CommonTipsPopUI.TipsData()
                {
                    Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
                    Content = content,
                    OkCall = () =>
                    {
                        // 匹配玩家
                        ActivityController.Instance.OpenActCastleMatchPVPUI(joinCastleId);
                    },
                };
                CommonPopUIController.Instance.OpenTips(tipsData);
                return;
            }

            if (data.Status != 0) return;
            RefreshContent();
        }

        private void HandleRspLookRankCastle(IMessage message)
        {
            var data = message as RspLookRankCastle;
            if (data.Status != 0) return;

            if (isOpenRankUI)
            {
                isOpenRankUI = false;
                ActivityController.Instance.OpenActCastleRankUI(0, data);
            }
        }

    }
}
