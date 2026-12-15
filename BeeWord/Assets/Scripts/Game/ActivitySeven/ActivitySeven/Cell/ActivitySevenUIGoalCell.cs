using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;

namespace Slot.Game
{
	public class ActivitySevenUIGoalCell : ActivitySevenUIGoalCellBase
	{
        public UIPreRewardsObj RewardsObj;
        private ActivitySevenTaskEntity taskEntity;

        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = baseUI;
            RewardsObj.Init();
        }

        private void RefreshTexts()
        {
            // e_goBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain18);
            // e_rewardBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask9);
            // e_gotTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySevenDay4);
        }

        public void Refresh(ActivitySevenTaskEntity entity)
        {
            if (entity == null)
            {
                return;
            }

            taskEntity = entity;
            RefreshTexts();

            List<RewardData> rewards = new List<RewardData>();
            var cfgRewards = entity.Cfg.Reward;
            for (int i = 0; i < cfgRewards.Count; i++)
            {
                var cfgReward = cfgRewards[i];
                RewardData r = new RewardData();
                r.Type = (RewardType)cfgReward.Type;
                r.Id = cfgReward.Id;
                r.Count = cfgReward.Count;
                rewards.Add(r);
            }

            RewardData scoreReward = new RewardData();
            scoreReward.Type = RewardType.Item;
            scoreReward.Id = DataCenter.ActivitySevenData.ScoreId;
            scoreReward.Count = entity.Cfg.RewardPoint;
            rewards.Add(scoreReward);

            RewardsObj.RefreshRewards(rewards);
            // e_titleTxt.text = entity.GetDes();
            e_goBtn.gameObject.SetActive(entity.State == TaskState.Undone);
            e_rewardBtn.gameObject.SetActive(entity.State == TaskState.NoGet);
            e_gotTxt.gameObject.SetActive(entity.State == TaskState.Got);
        }

        protected override void OnGoBtn()
        {
            SkipController.Instance.SkipByGetWayCfgId(taskEntity.Cfg.TaskGo);
        }

        protected override void OnRewardBtn()
        {
            ActivityController.Instance.SendActActiveTaskReward(taskEntity.Id);
        }

    }
}
