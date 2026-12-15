using Slot.Config;
using SP.Framework;
using UnityEngine;
using Slot.Data;
using System.Collections.Generic;
using TMPro;
using System;

namespace Slot.Game
{
    public class ActivitySecretProgressNodeCell : BaseCell
    {
        // public UIRewardObj rewardObj;
        public TextMeshProUGUI progressValueTxt;
        public GameObject redPoint;

        private ActivitySecretDataHub dataHub => DataCenter.ActivitySecretData;

        private TaskState state;
        private int taskId;

        public void Init()
        {
            // rewardObj.Init();
            // rewardObj.SetBaseUI(baseUI);
            // rewardObj.btn.AddClickListener(OnClickItem);
        }

        public void Refresh(int taskId, Reward reward, int progress)
        {
            this.taskId = taskId;
            bool bGot = dataHub.IsGotTaskReward(taskId);
            // if (bGot) state = TaskState.Got;
            // else
            // {
            //     state = dataHub.summonTimes >= progress ? TaskState.Complete : TaskState.NotComplete;
            // }

            // rewardObj.Refresh(reward, bGot, state == TaskState.Complete);
            // progressValueTxt.text = progress.ToString();
            // redPoint.SetActive(state == TaskState.Complete);
        }

        private void OnClickItem()
        {
            // if (state != TaskState.Complete)
            // {
            //     rewardObj.ShowTipsUI();
            //     return;
            // }

        }
    }
}