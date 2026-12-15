using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using SP.Base;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class ActivityTurkeyMainUI : ActivityTurkeyMainUIBase
	{
        public override bool NeedRelease => false; //是否需要被UIManager.CloseAllUI 释放掉

        private int timeId;

        public enum TabType
        {
            Boss,
            Gift,
            Shop
        }

        public ActivityTurkeyBossObj BossObj;
        public ActivityTurkeyGiftObj GiftObj;
        public ActivityTurkeyShopObj ShopObj;

        public CommonBtnObj BossTabBtn;
        public CommonBtnObj GiftTabBtn;
        public CommonBtnObj ShopTabBtn;

        private readonly float INTERVAL_SYNC_TIME = 10.0f;  // 更新数据频率

        private TabType curTab;

        public override void Init()
        {
            base.Init();
            BossObj.SetBaseUI(this);
            GiftObj.SetBaseUI(this);
            ShopObj.SetBaseUI(this);
            BossObj.Init();
            GiftObj.Init();
            ShopObj.Init();

            BossTabBtn.Init();
            GiftTabBtn.Init();
            ShopTabBtn.Init();
        }

        public override void Refresh()
        {
            curTab = TabType.Boss;
            OnChangeTab(curTab);
            InitTabs();
            LoopSyncData(false);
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
            }, INTERVAL_SYNC_TIME, true);
        }


        public void RemoveScheduleTime()
        {
            if (timeId > 0)
            {
                RETime.Instance.UnSchedule(timeId);
                timeId = 0;
            }
        }

        private void SyncDataMsg()
        {
            if (DataCenter.ActivityTurkeyData.Open)
            {
                ActivityController.Instance.SendSyncActTurkey();
            }
        }

        private void InitTabs()
        {
            // BossTabBtn.Refresh((int)TabType.Boss, GlobalLanguageId.ConfActivityTurkey, OnTabClick);
            // GiftTabBtn.Refresh((int)TabType.Gift, GlobalLanguageId.ConfActivityTurkeyText9, OnTabClick);
            // ShopTabBtn.Refresh((int)TabType.Shop, GlobalLanguageId.ConfActivityTurkeyText5, OnTabClick);
        }

        private void OnTabClick(int subTab)
        {
            if ((int)curTab == subTab) return;
            OnChangeTab((TabType)subTab);
        }

        private void OnChangeTab(TabType tabType)
        {
            curTab = tabType;

            BossTabBtn.Select(curTab == TabType.Boss, BossObj.gameObject);
            GiftTabBtn.Select(curTab == TabType.Gift, GiftObj.gameObject);
            ShopTabBtn.Select(curTab == TabType.Shop, ShopObj.gameObject);

            if (curTab == TabType.Boss)
            {
                BossObj.RefreshContent();
            }
            else if (curTab == TabType.Gift)
            {
                GiftObj.RefreshContent();
            }
            else if (curTab == TabType.Shop)
            {
                ShopObj.RefreshContent();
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
            BossObj.InitEventListener();
            GiftObj.InitEventListener();
            ShopObj.InitEventListener();
            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        }

        public override void RemoveEventListener()
        {
            BossObj.RemoveEventListener();
            GiftObj.RemoveEventListener();
            ShopObj.RemoveEventListener();
            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        }

        private void HandleActivityEnd(int actId)
        {
            if (actId == DataCenter.ActivityTurkeyData.ActId && !ManagerCenter.UiMgr.messageBoxUI.canvas.enabled)
            {
                GameUtils.ShowActivityEndTipUI(()=>
                {
                    ActivityController.Instance.CloseAllTurkeyUI();
                });
            }
        }

    }
}
