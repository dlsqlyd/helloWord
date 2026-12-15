using System.Collections.Generic;
using System.Linq;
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
	public class TaskMainUI : TaskMainUIBase
	{
	/*	public override bool FullScreen => false;

		public TaskShowObj mainTaskObj;

		public List<TaskShowObj> otherTaskObjs = new();

		private TaskDataHub DataHub => DataCenter.MainTaskData;

		public override void Refresh()
		{
			base.Refresh();
			// RefreshTask();
			// TaskController.Instance.SendTaskSync();
		}

		public override void LanguageChange()
		{
			e_titleTxt.text = ConfigCenter.GetGlobalString("ConfTips44");
			e_mainTasktitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask2);
			e_otherTasktitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask3);
			e_taskListTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask6);
		}

		private void RefreshTask()
		{
			mainTaskObj.Refresh(DataHub.MainTaskEntity);
			var tasks = DataHub.NormalTaskMap.Values.ToList();
			for (var i = 0; i < otherTaskObjs.Count; i++)
			{
				var obj = otherTaskObjs[i];
				obj.Refresh(i < tasks.Count ? tasks[i] : null);
			}
		}

		public override void InitEventListener()
		{
			// GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTaskSync, HandleTaskSync);
			// GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTaskReceiving, HandleTaskReceiving);
			// GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTaskGiveUp, HandleTaskGiveUp);
			// GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTaskAward, HandleTaskAward);
			// GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTaskCare, HandleTaskCare);
			DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
			DataEvent.MainTaskContainer.AddListener<int>(TaskEventType.TaskProgressChange, HandleProgressChange);
		}

		public override void RemoveEventListener()
		{
			// GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTaskSync, HandleTaskSync);
			// GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTaskReceiving, HandleTaskReceiving);
			// GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTaskGiveUp, HandleTaskGiveUp);
			// GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTaskAward, HandleTaskAward);
			// GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTaskCare, HandleTaskCare);
			DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
			DataEvent.MainTaskContainer.RemoveListener<int>(TaskEventType.TaskProgressChange, HandleProgressChange);
		}
		
		// private void HandleTaskSync(IMessage message)
        // {
        //     var data = message as RspTaskSync;
        //     if (data?.Status != 0)
        //     {
	    //         return;
        //     }
        //     RefreshTask();
        // }
        
        // private void HandleTaskReceiving(IMessage message)
        // {
        //     var data = message as RspTaskReceiving;
        //     if (data?.Status != 0)
        //     {
	    //         return;
        //     }
        //     RefreshTask();
        // }
        
        // private void HandleTaskGiveUp(IMessage message)
        // {
        //     var data = message as RspTaskGiveUp;
        //     if (data?.Status != 0)
        //     {
	    //         return;
        //     }
        //     RefreshTask();
        // }
        
        // private void HandleTaskAward(IMessage message)
        // {
        //     var data = message as RspTaskAward;
        //     if (data?.Status != 0)
        //     {
	    //         return;
        //     }
        //     RefreshTask();
        // }
        
        // private void HandleTaskCare(IMessage message)
        // {
        //     var data = message as RspTaskCare;
        //     if (data?.Status != 0)
        //     {
        //         return;
        //     }
        //     RefreshTask();
        // }
        
        private void HandleItemNumChange(int itemId)
        {
	        RefreshTask();
        }

        private void HandleProgressChange(int taskId)
        {
	        RefreshTask();
        }

		protected override void OnTaskListBtn()
		{
			if (!FunctionOpenController.Instance.IsUnlock(FunctionType.BranchTask))
			{
				return;
			}
			TaskController.Instance.OpenTaskListUI();
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}*/
	}
}
