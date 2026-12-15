using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class ActivityagencyclueMainUITaskObj : ActivityagencyclueMainUITaskObjBase
	{
        private ActivityAgencyClueDataHub dataHub => DataCenter.ActivityAgencyClueData;

        private List<ActivityAgencyTaskEntity> taskList;

        public override void Init()
        {
            base.Init();
            AdaptUI();
        }

        private void AdaptUI()
        {
            var scrollRect = e_taskScroll.GetComponent<ScrollRect>();
            var rectScroll = e_taskScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        public override void Refresh()
        {
            gameObject.GetComponent<UISortObjHelper>()?.SortObjList(baseUI.BaseCanvas.sortingOrder);
        }

        public override void RefreshContent()
        {
            taskList = dataHub.GetTaskEntities();
            RefreshTexts();
            RefreshRemainTime();
            RefreshClueNum();
            RefreshTotalTaskProgress();
            e_taskScroll.RefillCells(taskList.Count);
        }

        protected override void OnTaskScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityagencyclueMainUITaskCell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnTaskScrollRefresh(int idx, BaseCell baseCell)
        {
            if (idx == taskList.Count)
            {
                baseCell.gameObject.SetActive(false);
                return;
            }

            var taskCfg = taskList[idx];
            baseCell.gameObject.SetActive(true);
            var cell = baseCell as ActivityagencyclueMainUITaskCell;
            cell.Refresh(taskCfg);
        }

        private void RefreshTexts()
        {
            // e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_Tips113);
            GameUtils.SetLanImage(baseUI, e_languageImg, "activity_agencyclue_title2");
        }

        private void RefreshTotalTaskProgress()
        {
            int count = taskList.Count;
            int gotCount = 0;
            for (int i = 0; i < count; i++)
            {
                if (taskList[i].State == TaskState.Got) gotCount++;
            }
            string strProcess = $"{gotCount}/{count}";
            // e_progressTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_Tips114, strProcess);
        }

        private void RefreshClueNum()
        {
            long num = DataCenter.BagData.GetItemNum(ItemConst.ActClue);
            e_itemNumTxt.text = GameUtils.Num2Str(num);
        }

        private void RefreshRemainTime()
        {
            string formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
            e_timeTxt.text = time;
        }

        protected override void OnItemIconBtn()
        {
            RectTransform iconRtf = (RectTransform)e_itemIconBtn.transform;
            CommonPopUIController.Instance.OpenIconTips(iconRtf.position, ItemConst.ActClue);
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencySync, HandleAgencySync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencyTaskReward, HandleAgencyTaskReward);
            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.TaskProgressChanged, HandleTaskProgressChanged);
            DataEvent.ActivityAgencyTaskContainer.AddListener(ActivityAgencyEventType.TaskNumRefresh, HandleRefreshTask);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencySync, HandleAgencySync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencyTaskReward, HandleAgencyTaskReward);
            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.TaskProgressChanged, HandleTaskProgressChanged);
            DataEvent.ActivityAgencyTaskContainer.RemoveListener(ActivityAgencyEventType.TaskNumRefresh, HandleRefreshTask);
        }

        private void HandleTimeTick()
        {
            RefreshRemainTime();
        }

        private void HandleItemNumChange(int itemId)
        {
            if (itemId == ItemConst.ActClue)
            {
                RefreshClueNum();
            }
        }

        private void HandleAgencySync(IMessage message)
        {
            var data = message as RspAgencySync;
            if (data.Status != 0) return;

            RefreshClueNum();
            taskList.Sort((a, b) =>
            {
                if (a.Sort != b.Sort) return a.Sort.CompareTo(b.Sort);
                return a.Id.CompareTo(b.Id);
            });
            RefreshTotalTaskProgress();
            e_taskScroll.RefreshAll();
        }

        private void HandleAgencyTaskReward(IMessage message)
        {
            var data = message as RspAgencyTaskReward;
            if (data.Status == 0)
            {
                RefreshTotalTaskProgress();
                e_taskScroll.RefreshAll();
            }
        }

        private void HandleTaskProgressChanged(int actId)
        {
            if (actId != dataHub.ActId) return;

            e_taskScroll.RefreshAll();
        }

        private void HandleRefreshTask()
        {
            e_taskScroll.RefreshAll();
        }

    }
}
