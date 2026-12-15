using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TaskInfoUI : TaskInfoUIBase
	{
	/*	public override bool FullScreen => false;
		
		public Slider progressSlider;

		public CommonRes1Obj handOverRes;
		
		private TaskDataHub DataHub => DataCenter.MainTaskData;

		private int _taskId;
		
		private bool _hasTask;

		private TaskEntity _taskEntity;

		private TaskCfg _taskCfg;

		public override void Refresh()
		{
			base.Refresh();
			_taskId = (int)uiParams[0];
			_hasTask = DataHub.TryGetTaskEntity(_taskId, out _taskEntity);
			_taskCfg = _hasTask ? _taskEntity.TaskCfg : ConfigCenter.TaskCfgColl.GetDataById(_taskId);
			RefreshTask();
			RefreshBtn();
		}

		public override void LanguageChange()
		{
			e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask3);
			e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips11);
			e_abandonTaskTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask7);
			e_getRewardTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask9);
			e_getTaskTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask10);
			e_goTaskTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain18);
			e_handInTaskTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask8);
		}

		private void RefreshTask()
		{
			var taskLangCfg = ConfigCenter.TaskLanguageCfgColl.GetDataById(_taskCfg.Id);
			e_tasktitleTxt.text = _taskCfg.TaskNum <= 0
				? taskLangCfg.Name
				: string.Format(taskLangCfg.Name, _taskCfg.TaskNum, DataHub.GetPhasedTaskTotal(_taskCfg.TaskFirstId));
			e_taskDescTxt.text = GameUtils.GetTaskDesc(_taskCfg);
			e_rewardScroll.RefillCells(_taskCfg.Reward.Count);
			RefreshProgress();
		}

		private void RefreshProgress()
		{
			progressSlider.gameObject.SetActive(_hasTask);
			if (!_hasTask)
			{
				return;
			}
			var progress = _hasTask ? _taskEntity.GetProgress() : 0;
			e_progressTxt.text = $"{progress}/{_taskCfg.TaskLoad}";
			e_progressSlider.value = (float)progress / _taskCfg.TaskLoad;
		}

		private void RefreshBtn()
		{
			if (_hasTask)
			{
				e_btnLayoutRtf.SetActive(!_taskEntity.IsEnd);
				if (_taskEntity.IsEnd)
				{
					return;
				}
				var complete = _taskEntity.IsComplete();
				e_getTaskBtn.gameObject.SetActive(false);
				e_getRewardBtn.gameObject.SetActive(complete);
				e_abandonTaskBtn.gameObject.SetActive(_taskEntity.TaskForm != (int)TaskForm.Main && !complete);
				e_goTaskBtn.gameObject.SetActive(!complete && _taskEntity.TaskType != (int)TaskType.HandOver);
				e_handInTaskGo.gameObject.SetActive(!complete && _taskEntity.TaskType == (int)TaskType.HandOver);
				if (e_handInTaskGo.activeInHierarchy)
				{
					handOverRes.SetId(_taskCfg.TaskCondi[0][0]);
					handOverRes.LimitNum = _taskCfg.TaskLoad;
					handOverRes.RefreshData();
				}
			}
			else
			{
				e_getTaskBtn.gameObject.SetActive(true);
				e_getRewardBtn.gameObject.SetActive(false);
				e_abandonTaskBtn.gameObject.SetActive(false);
				e_goTaskBtn.gameObject.SetActive(false);
				e_handInTaskGo.gameObject.SetActive(false);
			}
		}

		protected override void OnRewardScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as RewardCell;
			cell.SetParentUI(this);
			cell.InitShowTipsClickListener();
		}

		protected override void OnRewardScrollRefresh(int idx, BaseCell baseCell)
		{
			var cell = baseCell as RewardCell;
			cell.Refresh(_taskCfg.Reward[idx]);
			cell.RefreshCellCenterPos(e_rewardScroll as REScrollRectCommon, _taskCfg.Reward.Count);
		}
		
		public override void InitEventListener()
		{
			DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
			DataEvent.MainTaskContainer.AddListener<int>(TaskEventType.TaskProgressChange, HandleProgressChange);
		}

		public override void RemoveEventListener()
		{
			DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
			DataEvent.MainTaskContainer.RemoveListener<int>(TaskEventType.TaskProgressChange, HandleProgressChange);
		}
		
		private void HandleItemNumChange(int itemId)
		{
			if (!_hasTask)
			{
				return;
			}
			if (_taskEntity.TaskType == (int)TaskType.HandOver)
			{
				RefreshProgress();
			}
		}

		private void HandleProgressChange(int taskId)
		{
			if (!_hasTask || _taskEntity.TaskId != taskId)
			{
				return;
			}
			RefreshTask();
			RefreshBtn();
		}

		protected override void OnGetTaskBtn()
		{
			if (DataHub.NormalTaskMap.Count >= 3)
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask19));
				return;
			}
			// TaskController.Instance.SendTaskReceiving(_taskCfg.TaskForm, _taskCfg.Id);
			CloseUI();
		}

		protected override void OnAbandonTaskBtn()
		{
			var tipsData = new CommonTipsPopUI.TipsData()
			{
				Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask13),
				Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask14),
				OkCall = () =>
				{
					// TaskController.Instance.SendTaskGiveUp(_taskCfg.TaskForm, _taskCfg.Id);
					TaskController.Instance.CloseTaskInfoUI();
				}
			};
			CommonPopUIController.Instance.OpenTips(tipsData);
		}

		protected override void OnGetRewardBtn()
		{
			if (GameUtils.CanGetReward(DataUtils.ConvertRewardData(_taskCfg.Reward)))
			{
				// TaskController.Instance.SendTaskAward(_taskCfg.TaskForm, _taskCfg.Id);
				CloseUI();
			}
		}

		protected override void OnGoTaskBtn()
		{
			// TaskController.Instance.CloseTaskMainUI();
			// CloseUI();
			GetWaysCfg getWaysCfg = ConfigCenter.GetWaysCfgColl.GetDataById(_taskCfg.TaskGo);
			SkipController.Instance.OpenUI((SkipUIType)getWaysCfg.FunctionID,getWaysCfg.FunctionParam,_taskCfg.TaskGo);
		}

		protected override void OnHandInTaskBtn()
		{
			var targetItemId = _taskCfg.TaskCondi[0][0];
			var ownCount = DataCenter.BagData.GetItemNum(targetItemId);
			if (ownCount < _taskCfg.TaskLoad)
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquip29));
				return;
			}
			var tipsData = new CommonTipsPopUI.TipsData()
			{
				Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask15),
				Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask16),
				OkCall = () =>
				{
					// TaskController.Instance.SendTaskAward(_taskCfg.TaskForm, _taskCfg.Id);
					TaskController.Instance.CloseTaskInfoUI();
				}
			};
			CommonPopUIController.Instance.OpenTips(tipsData);
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}*/
	}
}
