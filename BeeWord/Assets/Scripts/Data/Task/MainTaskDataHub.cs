using Qd.Proto;
using Slot.Config;
using Google.Protobuf;
using System.Collections.Generic;
using UnityEngine;
using SP.Base;
using System;

namespace Slot.Data
{
    public class MainTaskDataHub : BaseData
    {
        public MainTaskEntity curTask;

        public bool isFinishAllTask;

        private MainTaskMgr mainTaskMgr;
        public int TaskComplete { get; private set; }

        public override void HandleSync(RspSync syncData)
        {
            mainTaskMgr = syncData.MainTaskMgr;
        }

        public override void AfterSync()
        {
            curTask = new MainTaskEntity(mainTaskMgr.Tasks);
            IsFinishAllTask();
            TaskComplete = curTask.id - 1;
        }

        private void IsFinishAllTask()
        {
            if (curTask.cfg.NextId == 0 && curTask.state == TaskState.Got)
            {
                isFinishAllTask = true;
            }
            else
            {
                isFinishAllTask = false;
            }
        }

        protected override void InitEventListener()
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncMainTask, HandleSyncMainTask);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawMainTask, HandleDrawMainTask);
            DataEvent.MainTaskContainer.AddListener<MainTaskType, int>(MainTaskEventType.DoTask, HandleDoTask);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncMainTask, HandleSyncMainTask);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawMainTask, HandleDrawMainTask);
            DataEvent.MainTaskContainer.RemoveListener<MainTaskType, int>(MainTaskEventType.DoTask, HandleDoTask);
        }

        private void HandleSyncMainTask(IMessage message)
        {
            var data = message as RspSyncMainTask;
            if (data.Status == 0)
            {
                curTask.UpdataTask(data.Tasks);
                TaskComplete = data.Tasks.Id - 1;

                IsFinishAllTask();

                // 更新为新任务 NewTask
                DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.NewTask);
            }
        }

        private void HandleDrawMainTask(IMessage message)
        {
            var data = message as RspDrawMainTask;
            if (data.Status == 0)
            {
                if (!DataUtils.IsNull(data.Rewards))
                {
                    DataUtils.AddReward(data.Rewards);
                }
            }
        }

        private void HandleDoTask(MainTaskType type, int num)
        {
            if (isFinishAllTask)
            {
                return;
            }

            if (curTask == null) return;

            if (curTask.type == type)
            {
                curTask.UpdataTaskNums(num);

                // 任务数据更新
                DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.TaskNumRefresh);
            }
        }
    }
}