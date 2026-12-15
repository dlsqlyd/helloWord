using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TaskListUITaskCell : TaskListUITaskCellBase
	{
		private int _taskId;

		private TaskCfg _taskCfg;
		
		public void Refresh(int taskId)
		{
		/*	RefreshTxt();
			_taskId = taskId;
			_taskCfg = ConfigCenter.TaskCfgColl.GetDataById(_taskId);
			var taskLangCfg = ConfigCenter.TaskLanguageCfgColl.GetDataById(_taskId);
			e_tasktitleTxt.text = _taskCfg.TaskNum <= 0
				? taskLangCfg.Name
				: string.Format(taskLangCfg.Name, _taskCfg.TaskNum, DataCenter.MainTaskData.GetPhasedTaskTotal(_taskCfg.TaskFirstId));
			e_lvBgGo.SetActive(_taskCfg.TaskForm != (int)TaskForm.Offer);
			e_lvLimitTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, _taskCfg.TaskLevel);
			e_taskDescTxt.text = GameUtils.GetTaskDesc(_taskCfg);
			e_rewardScroll.RefillCells(_taskCfg.Reward.Count);*/
		}

		private void RefreshTxt()
		{
			e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips11);
			// e_receiveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask10);
		}

		protected override void OnRewardScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as RewardCell;
			cell.SetParentUI(baseUI);
			cell.InitShowTipsClickListener();
		}

		protected override void OnRewardScrollRefresh(int idx, BaseCell baseCell)
		{
			var cell = baseCell as RewardCell;
			cell.Refresh(_taskCfg.Reward[idx]);
			cell.RefreshCellCenterPos(e_rewardScroll as REScrollRectCommon, _taskCfg.Reward.Count);
		}

		protected override void OnTaskBtn()
		{
			/*// TaskController.Instance.OpenTaskInfoUI(_taskCfg.Id);
			if (DataCenter.MainTaskData.NormalTaskMap.Count >= 3)
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask19));
				return;
			}
			// TaskController.Instance.SendTaskReceiving(_taskCfg.TaskForm, _taskCfg.Id);*/
		}
	}
}
