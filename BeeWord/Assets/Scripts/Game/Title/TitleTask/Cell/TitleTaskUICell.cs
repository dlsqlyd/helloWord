using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System;
using Slot.Config;
using System.Collections.Generic;

namespace Slot.Game
{
	public class TitleTaskUICell : TitleTaskUICellBase
	{
        public UIPreRewardsObj RewardsObj;
        private TitleTaskEntity taskEntity;
        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = baseUI;
            RewardsObj.Init();
        }

        public void Refresh(TitleTaskEntity task)
        {
            RefreshLanguage();
            taskEntity = task;
            e_taskNameTxt.text = GameUtils.GetTaskFullDesc(task);
            var state = task.TaskState;
            e_gotBgGo.SetActive(state == TaskState.Got);
            e_normalBgGo.SetActive(state != TaskState.Got);
            e_goBtn.gameObject.SetActive(state == TaskState.Undone);
            e_rewardBtn.gameObject.SetActive(state == TaskState.NoGet);
            e_gotGo.SetActive(state == TaskState.Got);

            List<RewardData> rewards = new List<RewardData>();
            var cfgRewards = task.TaskCfg.TaskReward;
            for (int i = 0; i < cfgRewards.Count; i++)
            {
                var r = cfgRewards[i];
                RewardData reward = new RewardData(r.Type, r.Id, r.Count);
                rewards.Add(reward);
            }

            RewardData expReward = new RewardData(RewardType.Item, ItemConst.TitleExp, task.TaskCfg.TaskPoint);
            rewards.Add(expReward);
            RewardsObj.RefreshRewards(rewards, state == TaskState.Got, false);
        }

        private void RefreshLanguage()
        {
            e_goBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText8);
            e_rewardBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken10);
            e_gotTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon28);
        }

        protected override void OnGoBtn()
        {
            SkipController.Instance.SkipByGetWayCfgId(taskEntity.TaskCfg.GetWays);
        }

        protected override void OnRewardBtn()
        {
            TitleController.Instance.SendTaskReward(taskEntity.Id);
        }
    }
}
