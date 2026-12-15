using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;
namespace Slot.Game
{
	public class RoleMainBottomObj : RoleMainBottomObjBase
	{
        public MainChatObj chatObj;
        public MainTaskObj taskObj;

        public override void Init()
        {
            base.Init();
            taskObj.SetBaseUI(baseUI);
            taskObj.Init();
            chatObj.SetBaseUI(baseUI);
            chatObj.Init();
        }

        public override void Refresh()
        {
            base.Refresh();
            RefreshTexts();
        }

        public override void RefreshContent()
        {
            chatObj.Refresh();
            RefreshTitleTaskBtn();
            RefreshMainTask();
            //首充领完不显示
            e_firstRechargeBtn.gameObject.SetActive(!DataCenter.FirstTopUpData.IsGotAll());
            e_activityBtn.gameObject.SetActive(CheckActivityShow());
        }

        private void RefreshTexts()
        {
            e_titleTaskBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle25);
            e_firstRechargeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTitle2);
            e_activityBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain2);
            e_taskBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTaskDaily1);
        }

        private void RefreshMainTask()
        {
            if (DataCenter.MainTaskData.isFinishAllTask)
            {
                taskObj.gameObject.SetActive(false);
                var rect = chatObj.transform.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(rect.sizeDelta.x + 494f, rect.sizeDelta.y);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = new Vector2(0, rect.anchoredPosition.y);
            }
            else
            {
                taskObj.Refresh();
            }
        }

        private void RefreshTitleTaskBtn()
        {
            bool isUnLock = GameUtils.CheckModuleIsOpen(FunctionType.Title, false);
            if (!isUnLock)
            {
                return;
            }

            bool allTaskFinished = DataCenter.TitleData.IsAllTaskFinished();
            e_titleTaskBtn.gameObject.SetActive(!allTaskFinished);
        }

        private bool CheckActivityShow()
        {
            // 判断七日登录奖励是否全部领取
            bool sevenLoginGetAll = DataCenter.SevenLoginDataHub.CheckSevenLoginGetAll();

            // 判断七日任务所有任务奖励是否全部领取
            bool sevenTaskAllGot = DataCenter.ActivitySevenData.CheckAllTaskRewardGotComplete();

            // 判断所有礼包是否全部买完
            bool allSevenTaskGiftSoldOut = DataCenter.ActivitySevenData.CheckAllGiftPackageSoldOut();

            // 判断所有积分礼物是否全部领完
            bool allSevenTaskScoreGot = DataCenter.ActivitySevenData.CheckAllScoreRewardGotComplete();

            //判断新人特惠礼包是否全部买完
            bool newPlayerGiftSoldOut = DataCenter.GiftData.CheckAllNewPlayerGiftSoldOut();

            //还要判断这些活动的开启时间，时间到了也不显示
            bool sevenTaskIsOpen =
                DataCenter.ActivitySevenData.Open; // Seven day task uses the Open property from BaseActivityDataHub
            bool newPlayerGiftIsOpen = DataCenter.GiftData.NewPlayerGiftCd > 0; // New player gift is open if CD > 0

            var isShowSevenLogin = !sevenLoginGetAll;
            var isShowSevenTask =
                sevenTaskIsOpen && (!sevenTaskAllGot || !allSevenTaskGiftSoldOut || !allSevenTaskScoreGot);
            var isShowNewPlayerGift = newPlayerGiftIsOpen && !newPlayerGiftSoldOut;
            return isShowSevenLogin || isShowSevenTask || isShowNewPlayerGift;
        }

        private void RefreshAllActivityBtn()
        {
            e_activityBtn.gameObject.SetActive(CheckActivityShow());
        }

        private void RefreshActivityBtn(int actId)
        {
            e_activityBtn.gameObject.SetActive(CheckActivityShow());
        }

        protected override void OnTaskBtn()
        {
            DailyTaskController.Instance.OpenDailyTaskUI();
        }

        protected override void OnTitleTaskBtn()
        {
            TitleController.Instance.OpenTitleTaskUI();
        }

        protected override void OnFirstRechargeBtn()
        {
            FirstTopUpController.Instance.OpenFirstTopUpUI();
        }

        protected override void OnActivityBtn()
        {
            ActivityController.Instance.SendSyncActActiveTask();
            ActivityController.Instance.OpenActivityMainUI();
        }

        public override void InitEventListener()
        {
            chatObj.InitEventListener();
            DataEvent.MainTaskContainer.AddListener(MainTaskEventType.TaskNumRefresh, RefreshMainTask);
            DataEvent.MainTaskContainer.AddListener(MainTaskEventType.NewTask, RefreshMainTask);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTitleSync, HandleTitleSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUnlockPath, HandleRspUnlockPath);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspInitialChargeDraw, HandleInitialChargeDraw);
            DataEvent.ActivityTaskContainer.AddListener<int>(ActivityEventType.DrawLoginGift, RefreshActivityBtn);
            DataEvent.ShopContainer.AddListener(ShopEventType.CloseGiftPackage, RefreshAllActivityBtn);
            DataEvent.AllActivityContainer.AddListener(AllActivityEventType.Refresh, RefreshAllActivityBtn);
            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, RefreshActivityBtn);
        }

        public override void RemoveEventListener()
        {
            chatObj.RemoveEventListener();
            DataEvent.MainTaskContainer.RemoveListener(MainTaskEventType.TaskNumRefresh, RefreshMainTask);
            DataEvent.MainTaskContainer.RemoveListener(MainTaskEventType.NewTask, RefreshMainTask);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTitleSync, HandleTitleSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUnlockPath, HandleRspUnlockPath);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspInitialChargeDraw, HandleInitialChargeDraw);
            DataEvent.ActivityTaskContainer.RemoveListener<int>(ActivityEventType.DrawLoginGift, RefreshActivityBtn);
            DataEvent.ShopContainer.RemoveListener(ShopEventType.CloseGiftPackage, RefreshAllActivityBtn);
            DataEvent.AllActivityContainer.RemoveListener(AllActivityEventType.Refresh, RefreshAllActivityBtn);
            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, RefreshActivityBtn);
        }

        private void HandleTitleSync(IMessage message)
        {
            var data = message as RspTitleSync;
            if (data.Status != 0) return;
            RefreshTitleTaskBtn();
        }

        private void HandleRspUnlockPath(IMessage message)
        {
            var data = message as RspUnlockPath;
            if (data.Status != 0) return;
            RefreshTitleTaskBtn();
        }

        private void HandleInitialChargeDraw(IMessage message)
        {
            var data = message as RspInitialChargeDraw;
            if (data.Status == 0)
            {
                RETime.Instance.CreateSchedule(() =>
                {
                    e_firstRechargeBtn.gameObject.SetActive(!DataCenter.FirstTopUpData.IsGotAll());
                }, 0.5f);
            }
        }

    }
}
