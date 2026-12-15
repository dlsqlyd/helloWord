using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using System;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;

namespace Slot.Game
{
	public class ActivityCastleMainUI : ActivityCastleMainUIBase
	{
        public override bool NeedRelease => false; //是否需要被UIManager.CloseAllUI 释放掉

        private int timeId;

        public enum TabType
        { 
            Castle,
            Gift,
            Order
        }

        public CommonBtnObj CastleTabBtn;
        public CommonBtnObj GiftTabBtn;
        public CommonBtnObj OrderTabBtn;

        private TabType curTab;

        private bool isMatching;

        public override void Init()
        {
            base.Init();
            e_orderObj.SetBaseUI(this);
            e_castleObj.SetBaseUI(this);
            e_giftObj.SetBaseUI(this);
            e_orderObj.Init();
            e_castleObj.Init();
            e_giftObj.Init();

            CastleTabBtn.Init();
            GiftTabBtn.Init();
            OrderTabBtn.Init();
        }

        public override void Refresh()
        {
            isMatching = false;
            curTab = (TabType)uiParams[0];
            OnChangeTab(curTab);
            InitTabs();
            LoopSyncData(true);
        }

        public override void OnClose()
        {
            RemoveScheduleTime();
        }

        /// <summary>
        /// 计时器, 专门执行隔一段时间需要同步数据的消息
        /// </summary>
        private void LoopSyncData(bool immediately)
        {
            RemoveScheduleTime();
            if (immediately)
            {
                // 活动开启才sync
                ActivityController.Instance.SendSyncScoreCastle();
            }

            timeId = RETime.Instance.CreateSchedule(() =>
            {
                SyncDataMsg();
            }, 300, true); // 每隔300秒sync一次
        }

        private void RemoveScheduleTime()
        {
            if (timeId > 0)
            {
                RETime.Instance.UnSchedule(timeId);
                timeId = 0;
            }
        }

        private void SyncDataMsg()
        {
            if (DataCenter.ActivityCastleData.Open)
            {
                ActivityController.Instance.SendSyncActCastle();
                ActivityController.Instance.SendSyncScoreCastle();
            }
        }

        private void InitTabs()
        {
            // CastleTabBtn.Refresh((int)TabType.Castle, GlobalLanguageId.ConfCastleFight, OnTabClick);
            // GiftTabBtn.Refresh((int)TabType.Gift, GlobalLanguageId.ConfCastleFight1, OnTabClick);
            // OrderTabBtn.Refresh((int)TabType.Order, GlobalLanguageId.ConfCastleFightText3, OnTabClick);
        }

        private void OnTabClick(int subTab)
        {
            if ((int)curTab == subTab) return;
            OnChangeTab((TabType)subTab);
        }

        private void OnChangeTab(TabType tabType)
        {
            curTab = tabType;

            CastleTabBtn.Select(curTab == TabType.Castle, e_castleObj.gameObject);
            OrderTabBtn.Select(curTab == TabType.Order, e_orderObj.gameObject);
            GiftTabBtn.Select(curTab == TabType.Gift, e_giftObj.gameObject);

            if (curTab == TabType.Castle)
            {
                e_castleObj.RefreshContent();
            }
            else if (curTab == TabType.Order)
            {
                e_orderObj.RefreshContent();
            }
            else if (curTab == TabType.Gift)
            {
                e_giftObj.RefreshContent();
            }
        }

        public void SkipToTab(TabType tab)
        {
            OnTabClick((int)tab);
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMatchPvpCastle, HandleRspMatchPvpCastle);
        }

        public override void RemoveEventListener()
        {
            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMatchPvpCastle, HandleRspMatchPvpCastle);
        }

        private void HandleActivityEnd(int actId)
        {
            // if (actId == DataCenter.ActivityCastleData.ActId && !ManagerCenter.UiMgr.messageBoxUI.canvas.enabled && !isMatching)
            // {
            //     string strContent = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityEnd);
            //     var boxParam = new MessageBoxParam(strContent, MessageBoxType.OkOnly, () =>
            //     {
            //         ActivityController.Instance.CloseAllCastleUI();
            //     });
            //     ManagerCenter.UiMgr.ShowMessageBox(boxParam);
            // }
        }

        private void HandleRspMatchPvpCastle(IMessage message)
        {
            var data = message as RspMatchPvpCastle;
            if (data.Status == 0)
            {
                isMatching = true;
            }
        }
    }
}
