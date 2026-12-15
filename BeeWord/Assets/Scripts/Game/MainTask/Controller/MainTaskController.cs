using SP.Framework;
using Qd.Proto;
using System.Collections.Generic;
using SP.Base;
using Slot.Data;
using Slot.Config;
using System;
using UnityEngine;
using Google.Protobuf;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class MainTaskController : BaseController<MainTaskController>
    {
        [Preserve]
        public MainTaskController() { }

        public void SendSyncMainTask()
        {
            var data = new ReqSyncMainTask();

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncMainTask, data);
        }

        public void SendDrawMainTask(int taskId)
        {
            var data = new ReqDrawMainTask();
            data.TaskId = taskId;
          
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawMainTask, data);
        }


        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncMainTask, HandleSyncMainTask);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawMainTask, HandleDrawMainTask);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncMainTask, HandleSyncMainTask);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawMainTask, HandleDrawMainTask);
        }

        private void HandleSyncMainTask(IMessage message)
        {
            var data = message as RspSyncMainTask;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDrawMainTask, data.Status);
            }
        }

        private void HandleDrawMainTask(IMessage message)
        {
            var data = message as RspDrawMainTask;
            if (data.Status == 0)
            {
                if (!DataUtils.IsNull(data.Rewards))
                {
                    GameUtils.ShowServerRewards(data.Rewards, ()=>
                    {
                        GuideController.Instance.CheckAllGroupsForTrigger(GuideTriggerType.CloseTaskRewardUI, data.TaskId.ToString());
                    });
                }
                // 向后台请求下一个任务数据
                SendSyncMainTask();
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDrawMainTask, data.Status);
            }
        }
    }
}