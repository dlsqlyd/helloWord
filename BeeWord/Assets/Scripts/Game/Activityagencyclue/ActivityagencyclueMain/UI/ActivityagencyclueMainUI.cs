using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class ActivityagencyclueMainUI : ActivityagencyclueMainUIBase
	{
        // 页签类型
        public enum TabType
        {
            Task,
            Order,
            Gift, 
            None
        }

        public CommonBtnObj OrderTabBtn;
        public CommonBtnObj TaskTabBtn;
        public CommonBtnObj GiftTabBtn;

        private ActivityAgencyClueDataHub dataHub => DataCenter.ActivityAgencyClueData;

        private TabType curTab;

        public override void Init()
        {
            base.Init();
            e_orderObj.SetBaseUI(this);
            e_taskObj.SetBaseUI(this);
            e_giftObj.SetBaseUI(this);
            e_orderObj.Init();
            e_taskObj.Init();
            e_giftObj.Init();
        }

        public override void Refresh()
        {
            base.Refresh();
            curTab = TabType.Task;
            RefreshTabGiftState();
            OnChangeTab(curTab);
            InitTabs();
        }

        private void InitTabs()
        {
            // OrderTabBtn.Refresh((int)TabType.Order, GlobalLanguageId.ConfActivity_Tips110, OnTabClick);
            // TaskTabBtn.Refresh((int)TabType.Task, GlobalLanguageId.ConfActivity_Tips112, OnTabClick);
            // GiftTabBtn.Refresh((int)TabType.Gift, GlobalLanguageId.ConfActivity_Tips115, OnTabClick);
        }

        private void OnTabClick(int subTab)
        {
            if ((int)curTab == subTab) return;
            OnChangeTab((TabType)subTab);
        }


        private void OnChangeTab(TabType tabType)
        {
            curTab = tabType;

            TaskTabBtn.Select(curTab == TabType.Task);
            OrderTabBtn.Select(curTab == TabType.Order);
            GiftTabBtn.Select(curTab == TabType.Gift);

            if (curTab == TabType.Order)
            {
                e_orderObj.RefreshContent();
            }
            else if (curTab == TabType.Task)
            {
                e_taskObj.RefreshContent();
            }
            else if (curTab == TabType.Gift)
            {
                e_giftObj.RefreshContent();
            }

            e_orderObj.gameObject.SetActive(curTab == TabType.Order);
            e_taskObj.gameObject.SetActive(curTab == TabType.Task);
            e_giftObj.gameObject.SetActive(curTab == TabType.Gift);
        }


        private void RefreshTabGiftState()
        {
            bool bShowGift = dataHub.GetGiftOpenState();
            GiftTabBtn.gameObject.SetActive(bShowGift);
            if (curTab == TabType.Gift && !bShowGift) curTab = TabType.Task;
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            e_orderObj.InitEventListener();
            e_taskObj.InitEventListener();
            e_giftObj.InitEventListener();
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossWeek, HandleWeekDay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencySync, HandleAgencySync);
        }

        public override void RemoveEventListener()
        {
            e_orderObj.RemoveEventListener();
            e_taskObj.RemoveEventListener();
            e_giftObj.RemoveEventListener();
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossWeek, HandleWeekDay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencySync, HandleAgencySync);
        }

        private void HandleCrossDay()
        {
            RefreshTabGiftState();
            OnChangeTab(curTab);
        }

        private void HandleWeekDay()
        {
            // 二次弹窗
            var tipsData = new CommonTipsPopUI.TipsData()
            {
                ShowBtnState = 2,
                Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
                Content = "",//ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText18),
                OkCall = () =>
                {
                    InvasionController.Instance.CloseAllUI();
                    CloseUI();
                },
                CancelCall = () =>
                {
                    InvasionController.Instance.CloseAllUI();
                    CloseUI();
                },
            };
            CommonPopUIController.Instance.OpenTips(tipsData);
        }


        private void HandleAgencySync(IMessage message)
        {
            var data = message as RspAgencySync;
            if (data.Status != 0) return;
            RefreshTabGiftState();
            OnChangeTab(curTab);
        }

    }
}
