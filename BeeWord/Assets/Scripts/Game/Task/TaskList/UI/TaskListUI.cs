using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TaskListUI : TaskListUIBase
	{
		/*public override bool FullScreen => false;
		
		private TaskDataHub DataHub => DataCenter.MainTaskData;

		private TaskForm _taskForm;
		
		private List<int> _taskList;

		public override void Refresh()
		{
			base.Refresh();
			OnNormalTaskBtn();
			int index = (int)this.uiParams[0];
			if(index == 3)
				OnOfferTaskBtn();
		}

		public override void LanguageChange()
		{
			e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask6);
			e_normalTaskTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask3);
			e_offerTaskTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask11);
			e_noTaskTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask12);
		}

		private void RefreshTaskList(TaskForm taskForm)
		{
			_taskForm = taskForm;
			_taskList = DataHub.GetTaskSheets(taskForm);
			e_noTaskGo.gameObject.SetActive(_taskList.Count <= 0);
			e_taskScroll.RefillCells(_taskList.Count);
		}

		protected override void OnTaskScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as TaskListUITaskCell;
			cell.SetParentUI(this);
			cell.Init();
		}

		protected override void OnTaskScrollRefresh(int idx, BaseCell baseCell)
		{
			var cell = baseCell as TaskListUITaskCell;
			cell.Refresh(_taskList[idx]);
		}

		public override void InitEventListener()
		{
			// GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTaskReceiving, HandleTaskReceiving);
			// GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTaskGiveUp, HandleTaskGiveUp);
		}

		public override void RemoveEventListener()
		{
			// GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTaskReceiving, HandleTaskReceiving);
			// GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTaskGiveUp, HandleTaskGiveUp);
		}
		
		private void HandleTaskReceiving(IMessage message)
		{
			// var data = message as RspTaskReceiving;
			// if (data?.Status != 0)
			// {
			// 	return;
			// }
			// RefreshTaskList(_taskForm);
		}
		
		private void HandleTaskGiveUp(IMessage message)
		{
			// var data = message as RspTaskGiveUp;
			// if (data?.Status != 0)
			// {
			// 	return;
			// }
			// RefreshTaskList(_taskForm);
		}

		protected override void OnOfferTaskBtn()
		{
			e_normalTaslLightGo.SetActive(false);
			e_offerTaslLightGo.SetActive(true);
			RefreshTaskList(TaskForm.Offer);
			DataCenter.MainTaskData.CheckedOfferTask();
		}

		protected override void OnNormalTaskBtn()
		{
			e_normalTaslLightGo.SetActive(true);
			e_offerTaslLightGo.SetActive(false);
			RefreshTaskList(TaskForm.Branch);
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}*/
	}
}
