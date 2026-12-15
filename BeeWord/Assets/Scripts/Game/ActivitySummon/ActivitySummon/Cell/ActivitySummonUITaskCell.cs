using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Config;
using System.Collections.Generic;
using System;
using Slot.Data;

namespace Slot.Game
{
	public class ActivitySummonUITaskCell : ActivitySummonUITaskCellBase
	{
        public UIPreRewardsObj RewardsObj;

        private ActSummonSubType actSubType;
        private int taskId;

        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = baseUI;
            RewardsObj.Init();
        }

        public void Refresh(ActSummonSubType actType, ActivityGlyphsSummonCfg cfg)
        {
            this.actSubType = actType; 
            taskId = cfg.Id;
            RefreshPanel(cfg.Id, cfg.Times, cfg.Rewards);
        }

        public void Refresh(ActSummonSubType actType, ActivityPartnerSummonCfg cfg)
        {
            this.actSubType = actType;
            taskId = cfg.Id;
            RefreshPanel(cfg.Id, cfg.Times, cfg.Rewards);
        }

        public void Refresh(ActSummonSubType actType, ActivityFossilSummonCfg cfg)
        {
            this.actSubType = actType;
            taskId = cfg.Id;
            RefreshPanel(cfg.Id, cfg.Times, cfg.Rewards);
        }

        private void RefreshTexts()
        {
        //     e_goBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain18);
        //     e_rewardBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask9);
        //     e_gotTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySevenDay4);
        }

        private void RefreshPanel(int taskId, int times, List<Reward> rewards)
        {
            RefreshTexts();
            RewardsObj.RefreshRewards(rewards);
            bool canGet = false;
            bool got = false;
            TaskState taskState = TaskState.Undone;
            got = DataCenter.ActivitySummonStandardData.GotTaskList.Contains(taskId);
            int nowTimes = DataCenter.ActivitySummonStandardData.Times;
            canGet = nowTimes >= times;
            string color = nowTimes >= times ? GameConst.Green2Golor : GameConst.Red1Color;
            // if (actSubType == ActSummonSubType.Glyphs)
            // {
            //     e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips27, times, $"<color={color}>{nowTimes}/{times}</color>");
            // }
            // else if (actSubType == ActSummonSubType.Pet)
            // {
            //     e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips28, times, $"<color={color}>{nowTimes}/{times}</color>");
            // }
            // else if (actSubType == ActSummonSubType.Fossil)
            // {
            //     e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips36, times, $"<color={color}>{nowTimes}/{times}</color>");
            // }
            if (got) taskState = TaskState.Got;
            if(!got && canGet) taskState = TaskState.NoGet;

            e_rewardBtn.gameObject.SetActive(taskState == TaskState.NoGet);
            e_goBtn.gameObject.SetActive(taskState == TaskState.Undone);
            e_gotTxt.gameObject.SetActive(taskState == TaskState.Got);
        }

        protected override void OnGoBtn()
        {
         /*   if (actSubType == ActSummonSubType.Glyphs)
            {
                if (GameUtils.CheckModuleIsOpen((int)FunctionType.Totem, true))
                {
                    SkipController.Instance.SkipByGetWayCfgId(62); // 跳转到图腾召唤界面
                    GlyphsController.Instance.OpenGlyphsSummonUI();
                }
            }
            else if(actSubType == ActSummonSubType.Pet) 
            {
                if (GameUtils.CheckModuleIsOpen((int)FunctionType.Partner, true))
                {
                    SkipController.Instance.SkipByGetWayCfgId(58); // 跳转到随从召唤界面
                    PetController.Instance.OpenPetMainUI(PetTagType.Summon);
                }
            }
            else if (actSubType == ActSummonSubType.Fossil)
            {
                if (GameUtils.CheckModuleIsOpen((int)FunctionType.Fossil, true))
                {
                    SkipController.Instance.SkipByGetWayCfgId(71); // 跳转到随从召唤界面
                }
            }*/
        }

        protected override void OnRewardBtn()
        {
            ActivityController.Instance.SendReqSummonStandardReward(DataCenter.ActivitySummonStandardData.ActId, taskId);
        }
    }
}
