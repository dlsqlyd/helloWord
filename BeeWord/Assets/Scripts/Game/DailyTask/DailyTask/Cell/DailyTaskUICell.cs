using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class DailyTaskUICell : DailyTaskUICellBase
    {
        public UIPreRewardsObj UIPreRewardsObj;

        private int buyTimes;
        private TaskState taskState;
        private DailyTaskEntity task;
        private List<Reward> rewardCache;

        public void Init()
        {
            UIPreRewardsObj.baseUI = baseUI;
            UIPreRewardsObj.Init();
            e_goBtn.AddClickListener(OnGoBtn);
            rewardCache = new List<Reward>();
        }

        public void RefreshTask(DailyTaskEntity task)
        {
            this.task = task;
            e_completeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon28);
            e_desTxt.text = task.GetDes(GameConst.Red1Color);
            taskState = task.State;
            rewardCache.Clear();
            rewardCache.AddRange(task.Cfg.Reward);
            rewardCache.Add(new Reward((int)RewardType.Item,ItemConst.ActivePointId,task.Cfg.ActivePoint));
            switch (task.State)
            {
                case TaskState.Undone:
                    e_completeGo.SetActive(false);
                    e_goBtn.gameObject.SetActive(true);
                    e_normalBgGo.SetActive(true);
                    e_gotBgGo.SetActive(false);
                    e_goTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText8);
                    UIPreRewardsObj.SetShowCellEffect(false);
                    UIPreRewardsObj.RefreshRewards(rewardCache, center: false);
                    baseUI.SetImageSprite(e_goBtn.GetComponent<Image>(), GameConst.ImageCommonPath, "common_btn_7");
                    break;
                case TaskState.NoGet:
                    e_completeGo.SetActive(false);
                    e_goBtn.gameObject.SetActive(true);
                    e_normalBgGo.SetActive(true);
                    e_gotBgGo.SetActive(false);
                    e_goTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken10);
                    UIPreRewardsObj.SetShowCellEffect(true);
                    UIPreRewardsObj.RefreshRewards(rewardCache, center: false);
                    baseUI.SetImageSprite(e_goBtn.GetComponent<Image>(), GameConst.ImageCommonPath, "common_btn_6");
                    break;
                case TaskState.Got:
                    e_completeGo.SetActive(true);
                    e_goBtn.gameObject.SetActive(false);
                    e_normalBgGo.SetActive(false);
                    e_gotBgGo.SetActive(true);
                    UIPreRewardsObj.SetShowCellEffect(false);
                    UIPreRewardsObj.RefreshRewards(rewardCache, select: true, center: false);
                    break;
            }
        }

        private void OnGoBtn()
        {
            switch (taskState)
            {
                case TaskState.Undone:
                    //TODO 跳转到对应界面
                    SkipController.Instance.SkipByGetWayCfgId(task.Cfg.TaskGo);
                    break;
                case TaskState.NoGet:
                    //领取奖励
                    DailyTaskController.Instance.SendDrawDailyTask(task.Id);
                    break;
            }
        }
    }
}