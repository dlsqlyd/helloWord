using System;
using System.Collections.Generic;
using Slot.Config;
using UnityEngine;

namespace Slot.Data
{
    public class GuildTaskEntity
    {
        private Dictionary<int, TaskProcessEntity> taskProcessDic;

        public GuildTaskEntity()
        {
            taskProcessDic = new Dictionary<int, TaskProcessEntity>();
            // var taskCfgs = ConfigCenter.GuildLeagueTaskCfgColl.DataItems;
            // for (int i = 0; i < taskCfgs.Count; i++)
            // {
            //     var cfg = taskCfgs[i];
            //     TaskProcessEntity pData = new TaskProcessEntity(cfg);
            //     taskProcessDic.Add(cfg.Id, pData);
            // }
        }


        // 更新任务数据
        public void UpdateTaskNums(GuildTaskType type, int add)
        {
            foreach (var item in taskProcessDic)
            {
                var entity = item.Value;
                if(entity.TaskType == type)
                {
                    entity.UpdateTaskNums(add);
                }
            }
        }

        public void ResetTaskProcess(int taskId)
        {
            taskProcessDic.TryGetValue(taskId, out TaskProcessEntity taskProcess);
            taskProcess.ResetProcess();
        }

        public void ResetAllTaskProcess()
        {
            foreach (var item in taskProcessDic)
            {
                var entity = item.Value;
                entity.ResetProcess();
            }
        }

        public int GetTaskCurProcess(int taskId)
        {
            taskProcessDic.TryGetValue(taskId, out TaskProcessEntity taskProcess);
            return taskProcess.CurNum;
        }

        public int GetTaskTotalNum(int taskId)
        {
            taskProcessDic.TryGetValue(taskId, out TaskProcessEntity taskProcess);
            return taskProcess.TotalNum;
        }

        public GuildTaskState GetTaskState(int taskId)
        {
            taskProcessDic.TryGetValue(taskId, out TaskProcessEntity taskProcess);
            return taskProcess.State;
        }

        public void SetTaskState(int taskId, GuildTaskState state)
        {
            taskProcessDic.TryGetValue(taskId, out TaskProcessEntity taskProcess);
            taskProcess.State = state;
        }

        public class TaskProcessEntity
        {
            public GuildLeagueTaskCfg cfg;
            public GuildTaskType TaskType;
            public int TotalNum;
            public int TaskId;

            public GuildTaskState State;
            public int CurNum;

            public TaskProcessEntity(GuildLeagueTaskCfg cfg)
            {
                this.cfg = cfg;
                TaskId = cfg.Id;
                TaskType = (GuildTaskType)cfg.TaskList;
                TotalNum = cfg.TaskLoad;
                CurNum = 0;
                State = GuildTaskState.NotDone;
            }

            public void Init(int num)
            {
                CurNum = num;
                State = CurNum >= TotalNum ? GuildTaskState.CanGet : GuildTaskState.NotDone;
            }

            public void UpdateTaskNums(int add)
            {
                CurNum += add;
                if (State != GuildTaskState.Got)
                {
                    State = CurNum >= TotalNum ? GuildTaskState.CanGet : GuildTaskState.NotDone;
                }
            }

            public void ResetProcess()
            {
                CurNum = 0;
                State = GuildTaskState.NotDone;
            }
        }
    }

}