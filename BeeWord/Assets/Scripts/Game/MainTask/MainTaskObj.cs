using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using UnityEngine;

namespace Slot.Game
{
    public class MainTaskObj : UIObject
    {
        public UIClickEvent guideBtn;
        public TextMeshProUGUI des;
        public RewardCell rewardCell;
        public UIClickEvent getRewardBtn;
        public GameObject effectObj;

        public override void Init()
        {
            guideBtn.AddClickListener(OnGuideBtn);
            rewardCell.SetParentUI(baseUI);
            getRewardBtn.AddClickListener(OnGetRewardBtn);
            // rewardCell.SetClickCall(OnClickBtn);
        }

        // private void OnClickBtn()
        // {
        //     if (DataCenter.MainTaskData.curTask.state == TaskState.NoGet)
        //     {
        //         MainTaskController.Instance.SendDrawMainTask(DataCenter.MainTaskData.curTask.id);
        //     }
        //     else
        //     {
        //         rewardCell.ShowTipsUI();
        //     }
        // }

        private void OnGetRewardBtn()
        {
            MainTaskController.Instance.SendDrawMainTask(DataCenter.MainTaskData.curTask.id);
        }

        private void OnGuideBtn()
        {
            DataEvent.GuideContainer.TriggerEvent(GuideEventType.NotForceGuide,
                DataCenter.MainTaskData.curTask.cfg.FunctionPath);
        }

        public override void Refresh()
        {
            if (DataCenter.MainTaskData.isFinishAllTask)
            {
                return;
            }
            
            var curNum = DataCenter.MainTaskData.curTask.GetCurTaskNums();
            var finishNum = DataCenter.MainTaskData.curTask.GetFinishNum();
            if (DataCenter.MainTaskData.curTask.state != TaskState.Got)
            {
                DataCenter.MainTaskData.curTask.state = curNum >= finishNum ? TaskState.NoGet : TaskState.Undone;   
            }

            guideBtn.enabled = DataCenter.MainTaskData.curTask.cfg.Guide == 1;
            getRewardBtn.gameObject.SetActive(DataCenter.MainTaskData.curTask.state == TaskState.NoGet);
            effectObj.SetActive(DataCenter.MainTaskData.curTask.state == TaskState.NoGet);

            var desStr = DataCenter.MainTaskData.curTask.GetTitleDes();
            var numStr = DataCenter.MainTaskData.curTask.GetNumsDes(GameConst.Red1Color);
            des.text = desStr + numStr;

            ShowReward();
        }

        private void ShowReward()
        {
            var reward = DataCenter.MainTaskData.curTask.cfg.RewardShow[0];
            rewardCell.Refresh(reward);
        }

        // public override void InitEventListener()
        // {
        //     DataEvent.MainTaskContainer.AddListener(MainTaskEventType.TaskNumRefresh,Refresh);
        //     DataEvent.MainTaskContainer.AddListener(MainTaskEventType.NewTask,Refresh);
        // }
        //
        // public override void RemoveEventListener()
        // {
        //     DataEvent.MainTaskContainer.RemoveListener(MainTaskEventType.TaskNumRefresh,Refresh);
        //     DataEvent.MainTaskContainer.RemoveListener(MainTaskEventType.NewTask,Refresh);
        // }
    }
}