using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;
using Slot.Config;

namespace Slot.Game
{
    public class ActivitySevenUI : ActivitySevenUIBase
    {
        public enum SubType
        {
            Task,
            Gift
        }
        public List<ActivitySevenProgressItemObj> ProgressObjs;

        private ActivitySevenDataHub dataHub => DataCenter.ActivitySevenData;

        private List<ActivitySevenTaskEntity> curTabDayTasks;
        private IReadOnlyList<ActivityActiveTaskProgressCfg> taskProgressCfgs;
        private ActivityActiveTaskProgressCfg maxProgressCfg;
        private List<PackageCfg> curDayPackages;
        private int curClickDayIndex;
        private int curClickDay;

        private SubType curSubType;

        public override void Init()
        {
            base.Init();
            for (int i = 0; i < ProgressObjs.Count; i++)
            {
                var obj = ProgressObjs[i];
                obj.SetBaseUI(this);
                obj.Init();
            }

            AdaptUI();
        }

        private void AdaptUI()
        {
            //float bgPaperSizeY = BgPaper.sizeDelta.y;
            //float y = GameUtils.GetAdaptHeight(bgPaperSizeY);
            //BgPaper.sizeDelta = new Vector2(BgPaper.sizeDelta.x, y);

            var scrollRect = e_goalScroll.GetComponent<ScrollRect>();
            var rectScroll = e_goalScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));

            scrollRect = e_giftScroll.GetComponent<ScrollRect>();
            rectScroll = e_giftScroll.GetComponent<RectTransform>();
            rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        public override void Refresh()
        {
            RefreshTexts();
            RefreshContent();
            //ActivityController.Instance.SendSyncActActiveTask();
        }

        private void RefreshContent()
        {
            taskProgressCfgs = ConfigCenter.ActivityActiveTaskProgressCfgColl.DataItems;
            maxProgressCfg = taskProgressCfgs[taskProgressCfgs.Count - 1];

            RefreshProgress();
            RefreshTabScroll();
        }


        private void RefreshTexts()
        {
            GameUtils.SetLanImage(this, e_titleImg, "activity_goal_title");
            // e_goalTabTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySevenDay1);
            // e_giftTabTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySevenDay2);
        }

        private void RefreshTime()
        {
            e_timeTxt.text = GameUtils.FormatTime(dataHub.Cd);
        }

        private void RefreshProgress()
        {
            e_startNodeValueTxt.text = dataHub.Score.ToString();
            int maxScore = maxProgressCfg.ActiveLevel;
            float r = (float)dataHub.Score / maxScore;
            r = Mathf.Clamp(r, 0, 1);
            e_progressImg.fillAmount = r;
            e_effectGo.SetActive(r > 0);
            RefreshProgressNodePosition();
        }

        private void RefreshProgressNodePosition()
        {
            float maxScore = maxProgressCfg.ActiveLevel;
            float totalSize = e_progressItemNodeRtf.sizeDelta.x;
            int taskCfgCount = taskProgressCfgs.Count;
            for (int i = 0; i < ProgressObjs.Count; i++)
            {
                var obj = ProgressObjs[i];
                if (i >= taskCfgCount)
                {
                    obj.gameObject.SetActive(false);
                    continue;
                }

                var cfg = taskProgressCfgs[i];
                if (cfg == null) continue;
                int goalScore = cfg.ActiveLevel;
                obj.gameObject.SetActive(true);
                obj.Refresh(cfg);

                RectTransform rectTransform = obj.transform as RectTransform;
                float x = totalSize * (goalScore / maxScore);
                rectTransform.anchoredPosition = new Vector3(x, rectTransform.anchoredPosition.y);
            }
        }

        private void RefreshTabScroll()
        {
            int idx = GetLocateTabScrollPos();
            curClickDayIndex = idx;
            e_dayTabScroll.RefillCells(dataHub.MaxDay, idx);
            int day = idx + 1;
            curClickDay = day;
            OnChangeSubTab(SubType.Task);
        }

        private void OnTabCellClick(int dataIndex)
        {
            curClickDayIndex = dataIndex;
            int day = dataIndex + 1;
            curClickDay = day;
            e_dayTabScroll.RefreshAll();
            OnChangeSubTab(SubType.Task);
        }


        private void OnChangeSubTab(SubType subType)
        {
            curSubType = subType;
            e_goalScroll.gameObject.SetActive(subType == SubType.Task);
            e_giftScroll.gameObject.SetActive(subType == SubType.Gift);
            e_giftTabLightGo.SetActive(subType == SubType.Gift);
            e_goalTabLightGo.SetActive(subType == SubType.Task);
            if (subType == SubType.Task)
            {
                curTabDayTasks = dataHub.GetDayTaskEntities(curClickDay);
                e_goalScroll.RefillCells(curTabDayTasks.Count);
            }
            else
            {
                curDayPackages = dataHub.GetDayGiftPackages(curClickDay);
                e_giftScroll.RefillCells(curDayPackages.Count);
            }
            CheckGiftRedPoint();
            CheckTaskRedPoint();
        }


        private void CheckTaskRedPoint()
        {
            bool haveTaskReward = dataHub.GetDayTaskRedPoint(curClickDay);
            e_taskRedPointGo.SetActive(haveTaskReward);
        }

        private void CheckGiftRedPoint()
        {
            bool haveGiftReward = dataHub.GetGiftRedPoint(curClickDay);
            e_giftRedPointGo.SetActive(haveGiftReward);
        }

        private int GetLocateTabScrollPos()
        {
            int doTaskIdx = -1;
            int freeGiftIdx = -1;
            int dayIdx = -1;


            for (int i = 0; i < dataHub.MaxDay; i++)
            {
                int day = i + 1;
                if (day > dataHub.CurDay) break;

                var entities = dataHub.GetDayTaskEntities(day);
                for (int j = 0; j < entities.Count; j++)
                {
                    var entity = entities[j];
                    if (entity.State == TaskState.NoGet && doTaskIdx < 0) doTaskIdx = i;
                }

                var packges = dataHub.GetDayGiftPackages(day);
                for (int j = 0; j < packges.Count; j++)
                {
                    var packageCfg = packges[j];
                    if (packageCfg.RechargeId != 0) continue;

                    int buyTimes = dataHub.GetShopBuyTimes(packageCfg.Id);
                    if (freeGiftIdx < 0 && buyTimes < packageCfg.BuyLimit)
                    {
                        freeGiftIdx = i;
                        break;
                    }
                }

                if (doTaskIdx >= 0 || freeGiftIdx >= 0)
                {
                    if (dayIdx < 0) dayIdx = i;
                }

            }

            //int conditionIdx = doTaskIdx < 0 ? freeGiftIdx : doTaskIdx;
            //int idx = getIdx >= 0 ? getIdx : conditionIdx;
            if (dayIdx < 0) dayIdx = dataHub.CurDay - 1; // ��λ��ǰ��
            return dayIdx;
        }

        protected override void OnDayTabScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivitySevenUIDayTabCell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnDayTabScrollRefresh(int idx, BaseCell baseCell)
        {
            baseCell.gameObject.SetActive(true);
            var cell = baseCell as ActivitySevenUIDayTabCell;
            bool haveRedPoint = false;
            cell.Refresh(idx, curClickDayIndex, OnTabCellClick);
        }

        protected override void OnGoalScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivitySevenUIGoalCell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnGoalScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ActivitySevenUIGoalCell;
            cell.Refresh(curTabDayTasks[idx]);
        }

        protected override void OnGiftScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivitySevenUIGiftCell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnGiftScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ActivitySevenUIGiftCell;
            var packageCfg = curDayPackages[idx];
            //baseCell.gameObject.SetActive(true);
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packageCfg.RechargeId);
            int buyTimes = dataHub.GetPackageBuyTimes(packageCfg.Id);
            cell.Refresh(rechargeCfg, packageCfg, dataHub.ActType, buyTimes);
        }

        protected override void OnHelpBtn()
        {
            
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        protected override void OnGiftTabBtn()
        {
            OnChangeSubTab(SubType.Gift);
        }

        protected override void OnGoalTabBtn()
        {
            OnChangeSubTab(SubType.Task);
        }


        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTick);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActActiveTaskReward, HandleRspActActiveTaskReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActActiveProgressReward, HandleRspActActiveProgressReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActActiveTask, HandleRspSyncActActiveTask);
            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreeActiveTask, HandleRspDrawFreeActiveTask);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);

            DataEvent.ActivityTaskContainer.AddListener(ActivityEventType.TaskNumRefresh, HandleRefreshTask);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTick);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActActiveTaskReward, HandleRspActActiveTaskReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActActiveProgressReward, HandleRspActActiveProgressReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActActiveTask, HandleRspSyncActActiveTask);
            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreeActiveTask, HandleRspDrawFreeActiveTask);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);

            DataEvent.ActivityTaskContainer.RemoveListener(ActivityEventType.TaskNumRefresh, HandleRefreshTask);
        }

        private void HandleTick()
        {
            RefreshTime();
        }

        private void HandleRspActActiveTaskReward(IMessage message)
        {
            var data = message as RspActActiveTaskReward;
            if (data.Status != 0) return;

            if (curSubType == SubType.Task)
            {
                curTabDayTasks = dataHub.GetDayTaskEntities(curClickDay);
                e_goalScroll.RefillCells(curTabDayTasks.Count);
            }
            RefreshProgress();
            CheckTaskRedPoint();
            e_dayTabScroll.RefreshAll();
        }

        private void HandleRspActActiveProgressReward(IMessage message)
        {
            var data = message as RspActActiveProgressReward;
            if (data.Status != 0) return;
            RefreshProgress();
        }

        private void HandleRspSyncActActiveTask(IMessage message)
        {
            var data = message as RspSyncActActiveTask;
            if (data.Status != 0) return;

            RefreshContent();
        }

        private void HandleActivityEnd(int actId)
        {
            if (actId != dataHub.ActId || ManagerCenter.UiMgr.messageBoxUI.canvas.enabled) return;

            CheckTaskRedPoint();
            CheckGiftRedPoint();
            e_dayTabScroll.RefreshAll();
            string strContent = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityEnd);
            var boxParam = new MessageBoxParam(strContent, MessageBoxType.OkOnly, () =>
            {
                CloseUI();
            });
            ManagerCenter.UiMgr.ShowMessageBox(boxParam);
        }

        private void HandlePayReward(int id, Rewards reward)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }

            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActSevenGift)
            {
                e_giftScroll.RefreshAll();
                GameUtils.ShowServerRewards(reward);
            }
        }

        private void HandleRspDrawFreeActiveTask(IMessage message)
        {
            var data = message as RspDrawFreeActiveTask;
            if (data.Status != 0) return;

            e_giftScroll.RefreshAll();
            CheckGiftRedPoint();
            e_dayTabScroll.RefreshAll();
        }

        private void HandleRefreshTask()
        {
            CheckTaskRedPoint();
            e_dayTabScroll.RefreshAll();
        }

    }
}
