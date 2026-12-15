using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using UnityEngine;

namespace Slot.Data
{
    public class DailyTaskDataHub : BaseData
    {
        /// <summary>积分</summary>
        public int Score { get; private set; }

        public List<int> DrawProgress { get; private set; }
        public List<DailyTaskPer> Tasks { get; private set; }

        public List<DailyTaskEntity> TaskEntityList;
        private IReadOnlyList<TaskDailyCfg> taskCfgs;
        private IReadOnlyList<TaskDailyProgressCfg> scoreCfgs; // 积分配置表

        protected override void InitData()
        {
            if (DrawProgress == null) DrawProgress = new List<int>();
            else DrawProgress.Clear();
            if (Tasks == null) Tasks = new List<DailyTaskPer>();
            else Tasks.Clear();
            if (TaskEntityList == null) TaskEntityList = new List<DailyTaskEntity>();
            else TaskEntityList.Clear();
        }

        public override void HandleSync(RspSync syncData)
        {
            taskCfgs = ConfigCenter.TaskDailyCfgColl.DataItems;
            scoreCfgs = ConfigCenter.TaskDailyProgressCfgColl.DataItems;
            var dailyTaskData = syncData.DailyTaskMgr;
            Score = dailyTaskData.ActivePoint;
            DrawProgress.AddRange(dailyTaskData.DrawProgress);
            Tasks.AddRange(dailyTaskData.Tasks);
            SetTaskDatas(Tasks);
            CheckScoreRedPoint();
            CheckTaskRedPoint();
        }

        private void SetTaskDatas(List<DailyTaskPer> tasks)
        {
            // if (TaskEntityList == null) TaskEntityList = new List<DailyTaskEntity>();
            // else TaskEntityList.Clear();

            var taskCfgs = ConfigCenter.TaskDailyCfgColl.DataItems;
            if (TaskEntityList.Count != 0)
            {
                for (var i = 0; i < tasks.Count; i++)
                {
                    var task = tasks[i];
                    var taskEntity = TaskEntityList.Find(t => t.Id == task.Id);
                    taskEntity.UpdataTask(task.IsDraw ? -1 : task.Nums);
                }
            }
            else
            {
                for (var i = 0; i < tasks.Count; i++)
                {
                    for (var i1 = 0; i1 < taskCfgs.Count; i1++)
                    {
                        if (taskCfgs[i1].Id == tasks[i].Id)
                        {
                            var taskEntity = new DailyTaskEntity(taskCfgs[i1]);
                            taskEntity.UpdataTask(tasks[i].IsDraw ? -1 : tasks[i].Nums);
                            TaskEntityList.Add(taskEntity);
                            break;
                        }
                    }
                }
            }
            SortTaskList(TaskEntityList);
        }

        public bool IsGotScoreReward(int scoreId)
        {
            return DrawProgress.Contains(scoreId);
        }

        protected override void InitEventListener()
        {
            DataEvent.DailyTaskContainer.AddListener<DailyTaskType, int>(DailyTaskEventType.DoTask, HandleDoTask);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawDailyProgress, HandleDrawDailyProgress);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawDailyTask, HandleDrawDailyTask);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.DailyTaskContainer.RemoveListener<DailyTaskType, int>(DailyTaskEventType.DoTask, HandleDoTask);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawDailyProgress,
                HandleDrawDailyProgress);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawDailyTask, HandleDrawDailyTask);
        }
        private void SortTaskList(List<DailyTaskEntity> tasks)
        {
            tasks.Sort((a, b) =>
            {
                if (a.Sort != b.Sort) return a.Sort.CompareTo(b.Sort);
                return a.Cfg.Id.CompareTo(b.Cfg.Id);
            });
        }

        private void HandleDoTask(DailyTaskType type, int num)
        {
            bool updateData = false;
            foreach (var item in TaskEntityList)
            {
                if (item.TaskType == type)
                {
                    item.UpdataTaskNums(num);
                    updateData = true;
                }
            }

            if (updateData)
            {
                // 任务数据更新
                SortTaskList(TaskEntityList);
                DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.TaskNumRefresh);
                CheckTaskRedPoint();
            }
        }

        private void CheckTaskRedPoint()
        {
            bool haveReward = false;
            foreach (var item in TaskEntityList)
            {
                if (item.State == TaskState.NoGet)
                {
                    haveReward = true;
                    break;
                }
            }

            if (haveReward)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.DailyTaskCanReceive);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.DailyTaskCanReceive);
            }
        }

        private void CheckScoreRedPoint()
        {
            // if (isIOSExamine || !Open)
            // {
            //     DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActivitySevenTaskScoreCanReceive);
            //     return;
            // }

            bool haveReward = false;
            for (int i = 0; i < scoreCfgs.Count; i++)
            {
                var cfg = scoreCfgs[i];
                if (Score >= cfg.ActivePoint && !IsGotScoreReward(cfg.Id))
                {
                    haveReward = true;
                    break;
                }
            }

            if (haveReward)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.DailyTaskCanProgressReceive);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.DailyTaskCanProgressReceive);
            }
        }

        private void HandleDrawDailyProgress(IMessage msg)
        {
            var data = msg as RspDrawDailyProgress;
            if (data.Status == 0)
            {
                DataUtils.AddReward(data.Rewards);
                DrawProgress.Add(data.ProgressId);
                // DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
                // DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.ProgressRewardRefresh);
                DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.TaskNumRefresh);
                CheckScoreRedPoint();
            }
        }

        private void HandleDrawDailyTask(IMessage msg)
        {
            var data = msg as RspDrawDailyTask;
            if (data.Status == 0)
            {
                DataUtils.AddReward(data.Rewards);
                var taskEntity = TaskEntityList.Find(t => t.Id == data.TaskId);
                taskEntity?.UpdataTask(-1);

                var taskCfg = ConfigCenter.TaskDailyCfgColl.GetDataById(data.TaskId);
                if (taskCfg != null) Score += taskCfg.ActivePoint;

                SortTaskList(TaskEntityList);
                DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.TaskNumRefresh);
                CheckTaskRedPoint();
                CheckScoreRedPoint();
            }
        }
    }
}