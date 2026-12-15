using System;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Slot.Game.Activity.ActivitySevenTask;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public enum SevenTaskTab
    {
        Normal = 0,
        Brave = 1,
    }

    public class ActivitySevenTaskObj : ActivitySevenTaskObjBase
    {
        private ActivitySevenDataHub DataHub => DataCenter.ActivitySevenData;
        public List<Transform> progressGiftList;
        public List<ActivitySevenTaskDayObj> DayTabObjs;
        public UIPreRewardsObj progressGiftPreObj;
        public RectTransform DayTabParentRtf;
        private int curTabDay = 1;
        private SevenTaskTab curTab;
        private Color color, selctColor;
        private Vector2 offsetMax;
        private Vector2 offsetMin;
        private List<UIClickEvent> tabBtns;

        public override void Init()
        {
            base.Init();
            e_taskScroll.baseUI = baseUI;
            progressGiftPreObj.baseUI = baseUI;
            progressGiftPreObj.Init();
            tabBtns = new List<UIClickEvent>();
            tabBtns.Add(e_normalBtn);
            tabBtns.Add(e_braveBtn);
            for (var i = 0; i < progressGiftList.Count; i++)
            {
                var index = i + 1;
                progressGiftList[i].GetComponent<UIClickEvent>().AddClickListener(() => OnClickProgressGift(index));
            }
            
            for (var i = 0; i < DayTabObjs.Count; i++)
            {
                var obj = DayTabObjs[i];
                obj.SetBaseUI(baseUI);
                obj.Init();
                obj.InitClickListenerEvent(OnClickDayTab);
            }

            var rect = e_showRewardsImg.GetComponent<RectTransform>();
            offsetMax = rect.offsetMax;
            offsetMin = rect.offsetMin;
            ColorUtility.TryParseHtmlString("#b5968b", out color);
            ColorUtility.TryParseHtmlString("#fff6d6", out selctColor);
        }

        public override void InitEventListener()
        {
            base.InitEventListener();
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTimeText);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActActiveProgressReward,
                HandleGetProgressReward);
            DataEvent.AllActivityContainer.AddListener(AllActivityEventType.Refresh, HandleAllActivityRefresh);
            DataEvent.ActivityTaskContainer.AddListener(ActivityEventType.TaskNumRefresh,HandleAllActivityRefresh);
            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        }

        public override void RemoveEventListener()
        {
            base.RemoveEventListener();
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTimeText);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActActiveProgressReward,
                HandleGetProgressReward);
            DataEvent.AllActivityContainer.RemoveListener(AllActivityEventType.Refresh, HandleAllActivityRefresh);
            DataEvent.ActivityTaskContainer.RemoveListener(ActivityEventType.TaskNumRefresh,HandleAllActivityRefresh);
            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        }

        public override void OnClose()
        {
            base.OnClose();
            e_showRewardsCloseBtn.gameObject.SetActive(false);
            e_showRewardsImg.gameObject.SetActive(false);
            ChangeTab(SevenTaskTab.Normal);
        }

        private void HandleAllActivityRefresh()
        {
            e_taskScroll.RefreshAll();
            RefreshRedPoint();
            RefreshProgress();
            // Refresh();
        }

        private void HandleActivityEnd(int actId)
        {
            if (actId != DataHub.ActId)
            {
                return;
            }
            
            var tipsData = new CommonTipsPopUI.TipsData()
            {
                ShowBtnState = 1,
                Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
                Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityEnd),
                OkCall = () =>
                { 
                    ActivityController.Instance.CloseActivityMainUI();
                }
            };
            CommonPopUIController.Instance.OpenTips(tipsData);
        }

        public override void Refresh()
        {
            base.Refresh();
            //添加:若有可领取任务奖励时,则优先定位至首个可领取奖励对应天数页签-该奖励栏处若无可领取奖励但存在可领取免费礼包时,默认定位至
            //个可领取免费礼包所在天数对应页签若无可领取奖励且无可领取免费礼包时,默认定位至当前天数对应页签
            
            AutoLocateTabDay();
            RefreshTabs();
            RefreshColor();
            if (curTabDay is 6 or 7)
            {
                DayTabParentRtf.anchoredPosition = new Vector2(-1000, DayTabParentRtf.anchoredPosition.y);
            }
            else
            {
                DayTabParentRtf.anchoredPosition = new Vector2(0, DayTabParentRtf.anchoredPosition.y);
            }
            e_taskScroll.ClearCells();
            if (curTab == SevenTaskTab.Normal)
            {
                e_taskScroll.RefillCells(DataHub.GetDayTaskEntities(curTabDay).Count);
            }
            else if (curTab == SevenTaskTab.Brave)
            {
                e_taskScroll.RefillCells(DataHub.GetDayGiftPackages(curTabDay).Count);
            }
            RefreshProgress();
            RefreshDayTabBtn();
            for (var i = 0; i < progressGiftList.Count; i++)
            {
                progressGiftList[i].GetChild(1).GetComponent<TextMeshProUGUI>().text =
                    ConfigCenter.ActivityActiveTaskProgressCfgColl.GetDataById(i + 1).ActiveLevel.ToString();
            }

            RefreshTimeText();
            RefreshRedPoint();
            LayoutRebuilder.ForceRebuildLayoutImmediate(DayTabParentRtf);
        }

        private void RefreshDayTabBtn()
        {
            for (var i = 0; i < DayTabObjs.Count; i++)
            {
                var obj = DayTabObjs[i];
                int day = i + 1;
                bool select = curTabDay == day;
                bool isLock = DataHub.CurDay < day;
                obj.Refresh(day, select, isLock);
            }
        }

        private void RefreshRedPoint()
        {
            var red1 = RefreshNormalBraveRedPoint();
            var red2 = RefreshDayRedPoint();
            if (red1 || red2)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.ActivitySevenTaskDayCanReceive);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActivitySevenTaskDayCanReceive);
            }
        }
        
        private bool RefreshNormalBraveRedPoint()
        {
            var taskRed = DataHub.GetDayTaskRedPoint(curTabDay);
            var giftRed = DataHub.GetGiftRedPoint(curTabDay);
            e_normalRedPointGo.SetActive(taskRed);
            e_braveRedPointGo.SetActive(giftRed);
            return taskRed || giftRed;
        }

        private bool RefreshDayRedPoint()
        {
            bool hasRedPoint = false;
            for (var i = 0; i < DayTabObjs.Count; i++)
            {
                var obj = DayTabObjs[i];
                int day = i + 1;
                bool showRedPoint = DataHub.GetDayTaskRedPoint(day) || DataHub.GetGiftRedPoint(day);
                obj.RefreshRedPoint(showRedPoint);
                if (showRedPoint)
                    hasRedPoint = true;
            }
            return hasRedPoint;
        }

        private void RefreshProgress()
        {
            var dataItems = ConfigCenter.ActivityActiveTaskProgressCfgColl.DataItems;
            if (dataItems == null || dataItems.Count == 0) return;

            float sc = DataHub.Score;
            float totalFillAmount = 0;
            float stepFillAmount = 1.0f / dataItems.Count;

            for (int i = 0; i < dataItems.Count; i++)
            {
                float prevLevel = i == 0 ? 0 : dataItems[i - 1].ActiveLevel;
                float curLevel = dataItems[i].ActiveLevel;

                if (sc >= curLevel)
                {
                    totalFillAmount += stepFillAmount;
                }
                else
                {
                    if (sc > prevLevel)
                    {
                        float ratio = (sc - prevLevel) / (curLevel - prevLevel);
                        totalFillAmount += ratio * stepFillAmount;
                    }

                    break;
                }
            }

            e_fillImg.fillAmount = totalFillAmount;
            e_curScoreTxt.text = sc.ToString();

            for (var i = 0; i < dataItems.Count; i++)
            {
                var got = DataHub.IsGotScoreReward(dataItems[i].Id);
                var canClaim = !got && sc >= dataItems[i].ActiveLevel;
                var animator = progressGiftList[i].GetComponent<Animator>();
                
                // 可领取时播放动画（重启动画），否则关闭
                if (canClaim)
                {
                    animator.enabled = false;
                    animator.enabled = true;
                }
                else
                {
                    animator.enabled = false;
                }
                
                progressGiftList[i].GetChild(0).gameObject.SetActive(got);
                GameUtils.SetGrey(progressGiftList[i].GetComponent<Image>(), got);
            }
        }
        
        private void OnClickDayTab(int day)
        {
            if (curTabDay == day)
                return;
            if (DataHub.CurDay<day)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySevenDay11));
            }
            else
            {
                curTabDay = day;
                RefreshDayTabBtn();
                RefreshNormalBraveRedPoint();
                if (curTab == SevenTaskTab.Normal)
                {
                    e_taskScroll.RefillCells(DataHub.GetDayTaskEntities(curTabDay).Count);
                }
                else if (curTab == SevenTaskTab.Brave)
                {
                    e_taskScroll.RefillCells(DataHub.GetDayGiftPackages(curTabDay).Count);
                }
            }
        }

        private void OnClickProgressGift(int idx)
        {
            if (DataHub.Score >= ConfigCenter.ActivityActiveTaskProgressCfgColl.GetDataById(idx).ActiveLevel &&
                !DataHub.IsGotScoreReward(idx))
            {
                ActivityController.Instance.SendActActiveProgressReward(ConfigCenter.ActivityActiveTaskProgressCfgColl
                    .GetDataById(idx).Id);
                progressGiftList[idx - 1].GetComponent<Animator>().enabled = false;
                progressGiftList[idx -1].Find("ui_gift_effect").gameObject.SetActive(false);
            }
            else
            {
                e_showRewardsImg.gameObject.SetActive(true);
                e_showRewardsCloseBtn.gameObject.SetActive(true);
                e_showRewardsImg.transform.position = progressGiftList[idx - 1].position + new Vector3(0, 0.5f, 0);
                var rewards = ConfigCenter.ActivityActiveTaskProgressCfgColl.GetDataById(idx).Reward;
                // switch (rewards.Count)
                // {
                //     case 1:
                //         e_showRewardsImg.GetComponent<RectTransform>().offsetMax = new Vector2(50, offsetMax.y);
                //         e_showRewardsImg.GetComponent<RectTransform>().offsetMin = new Vector2(-50, offsetMin.y);
                //         break;
                //     case 2:
                //         e_showRewardsImg.GetComponent<RectTransform>().offsetMax = new Vector2(100, offsetMax.y);
                //         e_showRewardsImg.GetComponent<RectTransform>().offsetMin = new Vector2(-100, offsetMin.y);
                //         break;
                //     case 3:
                //         e_showRewardsImg.GetComponent<RectTransform>().offsetMax = new Vector2(366, offsetMax.y);
                //         e_showRewardsImg.GetComponent<RectTransform>().offsetMin = new Vector2(-366, offsetMin.y);
                //         break;
                // }
                progressGiftPreObj.RefreshRewards(rewards, center: true);
            }
        }
        private void RefreshTabs()
        {
            for (int i = 0; i < tabBtns.Count; i++)
            {
                var tab = tabBtns[i];
                Transform obj = tab.transform.Find("select");
                if (obj)
                    obj.gameObject.SetActive((int)curTab == i);
                obj = tab.transform.Find("normal");
                if (obj)
                    obj.gameObject.SetActive((int)curTab != i);
                //obj = tab.transform.Find("icon");
                //if (obj)
                //	obj.localPosition = new Vector3(0, (int)curTab != i ? -8.5f : 0f, 0);
            }
        }

        private void RefreshColor()
        {
            e_normalTxt.color = color;
            e_braveTxt.color = color;
            switch (curTab)
            {
                case SevenTaskTab.Normal:
                    e_normalTxt.color = selctColor;
                    break;
                case SevenTaskTab.Brave:
                    e_braveTxt.color = selctColor;
                    break;
            }
        }

        /// <summary>
        /// 自动定位到合适的页签和天数
        /// 优先级：1.首个可领取任务奖励 2.首个可领取免费礼包 3.当前天数
        /// </summary>
        private void AutoLocateTabDay()
        {
            // 首先检查是否有可领取的任务奖励
            for (int day = 1; day <= DataHub.CurDay; day++)
            {
                var dayTasks = DataHub.GetDayTaskEntities(day);
                for (int i = 0; i < dayTasks.Count; i++)
                {
                    if (dayTasks[i].State == TaskState.NoGet)
                    {
                        curTabDay = day;
                        curTab = SevenTaskTab.Normal;
                        return;
                    }
                }
            }

            // 如果没有可领取的任务奖励，检查是否有可领取的免费礼包
            for (int day = 1; day <= DataHub.CurDay; day++)
            {
                var dayGifts = DataHub.GetDayGiftPackages(day);
                for (int i = 0; i < dayGifts.Count; i++)
                {
                    var packageCfg = dayGifts[i];
                    // 只检查免费礼包（RechargeId == 0）
                    if (packageCfg.RechargeId == 0)
                    {
                        int buyTimes = DataHub.GetShopBuyTimes(packageCfg.Id);
                        if (buyTimes < packageCfg.BuyLimit)
                        {
                            curTabDay = day;
                            curTab = SevenTaskTab.Brave;
                            return;
                        }
                    }
                }
            }

            // 如果都没有可领取的，默认定位至当前天数
            curTabDay = DataHub.CurDay;
            // 保持 curTab 不变（使用前面的设置，通常是 Normal）
        }

        public void SetTabType(int typ)
        {
            curTab = (SevenTaskTab)typ;
        }

        public override void LanguageChange()
        {
            base.LanguageChange();
            e_normalTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActActive3);
            e_braveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActActive4);
        }

        private void ChangeTab(SevenTaskTab tab)
        {
            if (curTab == tab)
                return;
            curTab = tab;
            RefreshColor();
            RefreshTabs();
            e_taskScroll.ClearCells();
            if (tab == SevenTaskTab.Normal)
            {
                e_taskScroll.RefillCells(DataHub.GetDayTaskEntities(curTabDay).Count);
            }
            else if (tab == SevenTaskTab.Brave)
            {
                e_taskScroll.RefillCells(DataHub.GetDayGiftPackages(curTabDay).Count);
            }
        }

        private void RefreshTimeText()
        {
            string formatTime = GameUtils.FormatTime(DataCenter.ActivitySevenData.Cd);
            string time = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEventEndTime), formatTime);
            e_timeTxt.text = time;
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_timeNodeRtf);
        }

        protected override void OnTipBtn()
        {
            InformController.Instance.OpenInformUI(HelpInfoType.SevenTask);
        }

        protected override void OnNormalBtn()
        {
            ChangeTab(SevenTaskTab.Normal);
        }

        protected override void OnBraveBtn()
        {
            ChangeTab(SevenTaskTab.Brave);
        }

        protected override void OnShowRewardsCloseBtn()
        {
            e_showRewardsImg.gameObject.SetActive(false);
            e_showRewardsCloseBtn.gameObject.SetActive(false);
        }

        protected override void OnTaskScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivitySevenTaskCell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnTaskScrollRefresh(int idx, BaseCell baseCell)
        {
            base.OnTaskScrollRefresh(idx, baseCell);
            var cell = baseCell as ActivitySevenTaskCell;
            switch (curTab)
            {
                case SevenTaskTab.Normal:
                    var dayTaskEntities = DataHub.GetDayTaskEntities(curTabDay);;
                    cell.RefreshTask(dayTaskEntities[idx]);
                    break;
                case SevenTaskTab.Brave:
                    var dayGiftPackages = DataHub.GetDayGiftPackages(curTabDay);
                    cell.RefreshGift(dayGiftPackages[idx]);
                    break;
            }
        }

        private void HandleGetProgressReward(IMessage msg)
        {
            RspActActiveProgressReward rspDraw = msg as RspActActiveProgressReward;
            if (rspDraw.Status != 0)
            {
                return;
            }

            for (var i = 0; i < progressGiftList.Count; i++)
            {
                if (rspDraw.LvId== i+1)
                {
                    progressGiftList[i].GetChild(0).gameObject.SetActive(true);
                    GameUtils.SetGrey(progressGiftList[i].GetComponent<Image>(), true);
                }
            }
        }
    }
}