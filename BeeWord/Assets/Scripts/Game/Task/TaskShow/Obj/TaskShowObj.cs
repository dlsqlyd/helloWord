using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TaskShowObj : TaskShowObjBase
	{
	/*	public Slider progressSlider;

		public TaskForm targetTAskForm = TaskForm.Main;
		
		private TaskEntity _taskEntity;

		private TaskCfg _taskCfg;

		private bool _hasTask;

		public override void LanguageChange()
		{
			e_followTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask4);
			e_mainTaskDoneTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask12);
			e_getTaskTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask5);
		}

		public void Refresh(TaskEntity taskEntity)
		{
			_taskEntity = taskEntity;
			_hasTask = _taskEntity != null;
			if (_taskEntity != null)
			{
				_taskCfg = taskEntity.TaskCfg;
				if (_taskEntity.TaskForm == (int)TaskForm.Main)
				{
					e_taskInfoGo.SetActive(!_taskEntity.IsEnd);
					e_mainTaskDoneTxt.gameObject.SetActive(_taskEntity.IsEnd);
					e_effectNodeGo.SetActive(!_taskEntity.IsEnd && _taskEntity.IsComplete());
					e_emptyBgGo.SetActive(false);
				}
				else
				{
					e_taskInfoGo.SetActive(true);
					e_mainTaskDoneTxt.gameObject.SetActive(false);
					e_effectNodeGo.SetActive(_taskEntity.IsComplete());
					e_emptyBgGo.SetActive(false);
				}
				e_redPointGo.SetActive(!_taskEntity.IsEnd && _taskEntity.IsComplete());
				RefreshProgress();
			}
			else
			{
				e_taskInfoGo.SetActive(false);
				e_mainTaskDoneTxt.gameObject.SetActive(false);
				e_effectNodeGo.SetActive(false);
				e_emptyBgGo.SetActive(true);
			}
		}

		private void RefreshProgress()
		{
			e_tasktitleTxt.text = _taskCfg.TaskNum <= 0
				? _taskEntity.LanguageCfg.Name
				: string.Format(_taskEntity.LanguageCfg.Name, _taskCfg.TaskNum, DataCenter.MainTaskData.GetPhasedTaskTotal(_taskCfg.TaskFirstId));
			var progress = _taskEntity.GetProgress();
			e_progressTxt.text = $"{progress}/{_taskCfg.TaskLoad}";
			// progressSlider.value = (float)progress / _taskCfg.TaskLoad;
			e_progressSlider.value = (float)progress / _taskCfg.TaskLoad;
			e_followIconGo.SetActive(_taskEntity.IsCare);
			e_taskDescTxt.text = GameUtils.GetTaskDesc(_taskCfg);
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
			RefreshProgress();
		}

		protected override void OnTaskInfoBtn()
		{
			//判断空
			if (_taskEntity == null || _taskEntity.TaskForm == (int)TaskForm.Main && _taskEntity.IsEnd)
				return;
			//判断空
			if(_taskCfg == null)
				return;
			TaskController.Instance.OpenTaskInfoUI(_taskCfg.Id);
		}

		protected override void OnGetTaskBtn()
		{
			if (!FunctionOpenController.Instance.IsUnlock(FunctionType.BranchTask))
			{
				return;
			}
			TaskController.Instance.OpenTaskListUI();
		}

		protected override void OnFollowBtn()
		{
			if (!_hasTask || _taskEntity.IsCare)
			{
				return;
			}
			// TaskController.Instance.SendTaskCare(_taskEntity.TaskId);
		}*/
	}
}
