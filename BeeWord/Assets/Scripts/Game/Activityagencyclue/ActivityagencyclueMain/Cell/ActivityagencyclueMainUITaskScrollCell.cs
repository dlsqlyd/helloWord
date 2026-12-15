using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using SP.Base;
using Slot.Config;

namespace Slot.Game
{
	/*public class ActivityagencyclueMainUITaskScrollCell : ActivityagencyclueMainUITaskScrollCellBase
	{
        public UIPreRewardsObj rewardsObj;
        private ActivityTaskEntity taskEntity;
        private ActivityAgencyTaskCfg taskCfg;

        public override void Init()
        {
            base.Init();
            rewardsObj.Init();
            rewardsObj.baseUI = baseUI;
        }

        public void Refresh(ActivityTaskEntity entity)
        {
            taskEntity = entity;
            taskCfg = ConfigCenter.ActivityAgencyTaskCfgColl.GetDataById(entity.TaskId);
            rewardsObj.RefreshRewards(taskCfg.Reward, entity.State == TaskState.Get, false);
            RefreshBG();
            RefreshTexts();
            RefreshBtn();
            RefreshTaskName();
        }

        private void RefreshTexts()
        {
            e_gotTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMercenaryBtn5);
            e_getBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMercenaryBtn1);
            e_skipBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon11);
        }

        private void RefreshBG()
        {
            e_bgGotGo.gameObject.SetActive(taskEntity.State == TaskState.Get);
            e_bgNormalGo.gameObject.SetActive(taskEntity.State != TaskState.Get);
        }

        private void RefreshBtn()
        {
            e_gotGo.gameObject.SetActive(taskEntity.State == TaskState.Get);
            e_getBtn.gameObject.SetActive(taskEntity.State == TaskState.NoGet);
            e_skipBtn.gameObject.SetActive(taskEntity.State == TaskState.Undone);
        }

        private void RefreshTaskName()
        {
            string strContent = string.Empty;
            int curNum = Mathf.Clamp(taskEntity.CurNum, 0, taskEntity.TotalNum);
            if (taskEntity.State == TaskState.NoGet)
            {
                strContent = $"<color={GameConst.Red4Color}>{curNum}/{taskEntity.TotalNum}</color>";
            }
            else
            {
                strContent = $"<color={GameConst.Green4Color}>{curNum}/{taskEntity.TotalNum}</color>";
            }
            e_taskTitleTxt.text = ConfigCenter.GetGlobalString(taskCfg.TaskLanguage, taskEntity.TotalNum, strContent);
        }

        protected override void OnGetBtn()
        {
            if (taskEntity.State != TaskState.Complete) return;
            ActivityController.Instance.SendAgencyTaskReward(taskEntity.TaskId);
        }

        protected override void OnSkipBtn()
        {
            if (taskCfg.TaskGo == (int)SkipUIType.Main) baseUI.CloseUI();
            else SkipController.Instance.OpenUI((SkipUIType)taskCfg.TaskGo);
        }
    }*/
}
