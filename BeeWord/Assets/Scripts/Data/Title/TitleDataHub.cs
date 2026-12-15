using Qd.Proto;
using Slot.Config;
using Google.Protobuf;
using System.Collections.Generic;
using UnityEngine;
using SP.Framework;
using SP.Base;

namespace Slot.Data
{
    public enum TitleState
    {
        NotGet, // 未获得
        GotNoWear, // 已获得未穿戴
        GotWeared, // 已获得已穿戴
    }

    public class TitleEntity
    {
        public int Id { get; private set; }
        public TitleMainCfg TitleMainCfg { get; private set; }
        public long Cd { get; private set; }
        public TitleEntity(int id)
        {
            Id = id;
            TitleMainCfg = ConfigCenter.TitleMainCfgColl.GetDataById(id);
        }

        public void SetData(Title data)
        {
            Cd = data.Cd;
        }

        public void SetCd(int cd)
        {
            Cd = cd;
        }

        public void AddCd(long cd)
        {
            Cd += cd;
        }

        public void ReduceCd(int interval)
        {
            Cd -= interval;
            if (Cd <= 0) Cd = 0;
        }

    }

    public class TitleDataHub : BaseData
    {
        public int CurTitle { get; private set; }
        public int CurTitlePathLv { get; private set; }
        public int CurTitlePathExp { get; private set; }
        public Dictionary<int, TitleTaskEntity> TasksDic { get; private set; }

        public int CurNewTitleId; // 当前最新获得称号的id

        private Dictionary<int, TitleEntity> TitlesDic;// 称号Id => 称号数据

        private bool needSync;

        TitleMgr titleData;

        protected override void InitData()
        {
            base.InitData();
            if (TitlesDic == null) TitlesDic = new Dictionary<int, TitleEntity>();
            else TitlesDic.Clear();

            if (TasksDic == null) TasksDic = new Dictionary<int, TitleTaskEntity>();
            else TasksDic.Clear();

            needSync = false;
            CurNewTitleId = 0;
        }

        protected override void ClearData()
        {
            TitlesDic.Clear();
            TasksDic.Clear();
            needSync = false;
            CurNewTitleId = 0;
            titleData = null;
        }

        public override void HandleSync(RspSync syncData)
        {
            titleData = syncData.TitleMgr;
            SetTitleData(titleData);
        }

        public override void AfterSync()
        {
            if (titleData != null)
            {
                SetTaskData(titleData.Tasks);
            }
        }

        public void SetTitleData(TitleMgr titleData)
        {
            CurTitle = titleData.CurTitle;
            CurTitlePathLv = titleData.CurTitlePathLv;
            CurTitlePathExp = titleData.CurTitlePathExp;

            int oldTitleCount = TitlesDic.Count;
            TitlesDic.Clear();

            SetTaskData(titleData.Tasks);

            foreach (var data in titleData.Titles)
            {
                int titleId = data.Key;
                var titleInfo = data.Value;
                var titleEntity = new TitleEntity(titleId);
                titleEntity.SetData(titleInfo);
                TitlesDic.Add(titleId, titleEntity);
            }

            //haveNewTitle = oldTitleCount > 0 && oldTitleCount != TitlesDic.Count;
            CheckNewTitleRedPoint();
        }

        private void SetTaskData(IDictionary<int, TaskPer> taskDatas)
        {
            TasksDic.Clear();
            foreach (var task in taskDatas)
            {
                int taskId = task.Key;
                var taskInfo = task.Value;
                int progress = taskInfo.Nums;
                bool isDraw = taskInfo.IsDraw;
                TitleTaskEntity taskEntity = new TitleTaskEntity(taskId, progress, isDraw);
                TasksDic.Add(taskId, taskEntity);
            }
            CheckTaskRedPoint();
        }

        public void AddTitle(Title title)
        {
            int titleId = title.CfgId;
            long cd = title.Cd;
            if (TitlesDic.ContainsKey(titleId))
            {
                var titleEntity = TitlesDic[titleId];
                if (cd < 0)
                    titleEntity.SetCd(-1);//永久
                else
                    titleEntity.AddCd(cd);
            }
            else
            {
                var titleEntity = new TitleEntity(titleId);
                titleEntity.SetData(title);
                TitlesDic.Add(titleId, titleEntity);
                if (titleId > CurNewTitleId)
                {
                    CurNewTitleId = titleId;
                }
            }
            CheckNewTitleRedPoint();
            //DataEvent.TitleTaskContainer.TriggerEvent(TitleTaskEventType.AddNewTitle);
            //DataCenter.RedPointData.AddTriggerId(RPTrigerId.TitleNew);
        }

        public TitleTaskEntity GetTaskData(int taskId)
        {
            if (TasksDic.ContainsKey(taskId))
                return TasksDic[taskId];
            return null;
        }

        public TitleEntity GetTitle(int titleId)
        {
            if (TitlesDic.ContainsKey(titleId))
                return TitlesDic[titleId];
            return null;
        }

        public bool IsOwnTitle(int titleId)
        {
            if (TitlesDic.ContainsKey(titleId))
            {
                var title = TitlesDic[titleId];
                return title.Cd != 0;
            }
            return false;
        }

        public int GetNextTitleId()
        {
            int titleId = GetNowMaxTitle();
            if (titleId == 0)
            {
                var cfg = ConfigCenter.TitleMainCfgColl.GetData(c => c.TitleType == 1);
                titleId = cfg.Id;
            }
            else
            {
                var cfg = ConfigCenter.TitleMainCfgColl.GetData(c => c.TitleType == 1 && c.Id > titleId);
                titleId = cfg.Id;
            }

            return titleId;
        }

        public int GetNowMaxTitle()
        {
            int titleId = 0;
            foreach (var item in TitlesDic)
            {
                int id = item.Key;
                var title = item.Value;
                if (title.TitleMainCfg.TitleType == 1)
                {
                    if (id > titleId) titleId = id;
                }
            }

            return titleId;
        }

        // 是否所有任务都完成了
        public bool IsAllTaskFinished()
        {
            var nextCfg = ConfigCenter.TitleMasterPathCfgColl.GetDataById(CurTitlePathLv + 1);
            return nextCfg == null;
        }

        // 获取普通称号已经解锁的最高品质称号id
        public int GetHighQltTitle()
        {
            int qlt = 0;
            foreach (var item in TitlesDic)
            {
                int id = item.Key;
                var title = item.Value;
                int typ = title.TitleMainCfg.TitleType;
                if (title.Cd != 0 && typ == 1)
                {
                    int titleQlt = title.TitleMainCfg.TitleQlt;
                    if (titleQlt > qlt) qlt = titleQlt;
                }
            }

            return qlt;
        }

        public void SeenNewTitle()
        {
            CurNewTitleId = 0;
            CheckNewTitleRedPoint();
        }

        // 新称号红点
        private void CheckNewTitleRedPoint()
        {
            bool isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Title);
            if (!isUnLock)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.TitleHaveNewTitle);
                return;
            }

            if (CurNewTitleId > 0)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.TitleHaveNewTitle);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.TitleHaveNewTitle);
            }
        }

        // 任务领奖红点检测
        private void CheckTaskRedPoint()
        {
            bool isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Title);
            if (!isUnLock)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.TitleTaskCanReward);
                return;
            }

            bool canReward = false;
            foreach (var item in TasksDic)
            {
                var task = item.Value;
                if (task.TaskState == TaskState.NoGet)
                {
                    canReward = true;
                    break;
                }
            }

            if (canReward)
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.TitleTaskCanReward);
            else
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.TitleTaskCanReward);
        }


        protected override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.FunctionOpenContainer.AddListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
            DataEvent.TitleTaskContainer.AddListener<TitleTaskType, int>(TitleTaskEventType.DoTask, HandleDoTask);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTitleSync, HandleTitleSync);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearTitle, HandleWearTitle);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTaskReward, HandleTaskReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUnlockPath, HandleUnlockPath);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.FunctionOpenContainer.RemoveListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
            DataEvent.TitleTaskContainer.RemoveListener<TitleTaskType, int>(TitleTaskEventType.DoTask, HandleDoTask);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTitleSync, HandleTitleSync);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearTitle, HandleWearTitle);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTaskReward, HandleTaskReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUnlockPath, HandleUnlockPath);
        }

        private void HandleTimeTick()
        {
            if (needSync)
            {
                needSync = false;
                var data = new ReqTitleSync();
                ManagerCenter.NetMgr.Send(ReqGameMsg.ReqTitleSync, data); // cd为0，同步一下数据
            }

            foreach (var item in TitlesDic)
            {
                var titleEntity = item.Value;
                long cd = titleEntity.Cd;
                if (cd <= 0) continue;

                cd--;
                titleEntity.ReduceCd(1);
                if (cd == 0)
                {
                    needSync = true;
                }
            }
        }


        private void HandleFunctionUnLock(int functionId)
        {
            if (functionId != (int)FunctionType.Title) return;
            CheckTaskRedPoint();
            CheckNewTitleRedPoint();
        }

        private void HandleDoTask(TitleTaskType taskType, int progress)
        {
            bool updateData = false;
            foreach (var item in TasksDic) 
            {
                var task = item.Value;
                if (task.TaskType == taskType && task.TaskState == TaskState.Undone)
                {
                    task.UpdataTaskNums(progress);
                    updateData = true;
                }
            }

            if (updateData)
            {
                // 任务数据更新
                DataEvent.TitleTaskContainer.TriggerEvent(TitleTaskEventType.TaskNumRefresh);
                CheckTaskRedPoint();
            }
        }

        private void HandleTitleSync(IMessage message)
        {
            var data = message as RspTitleSync;
            if (data.Status != 0) return;

            SetTitleData(data.TitleMgr);
        }

        private void HandleWearTitle(IMessage message)
        {
            var data = message as RspWearTitle;
            if (data.Status != 0) return;

            CurTitle = data.Id;
            DataCenter.RoleData.SendSyncCampDigest();
        }

        private void HandleTaskReward(IMessage message)
        {
            var data = message as RspTaskReward;
            if (data.Status != 0) return;

            int taskId = data.Id;
            DataUtils.AddReward(data.Rewards);
            var task = GetTaskData(taskId);
            CurTitlePathExp = CurTitlePathExp + task.TaskCfg.TaskPoint;
            task.SetState(TaskState.Got);
            CheckTaskRedPoint();
        }

        private void HandleUnlockPath(IMessage message)
        {
            var data = message as RspUnlockPath;
            if (data.Status != 0) return;

            DataUtils.AddReward(data.Rewards);
            CurTitlePathLv = data.CurTitlePathLv;
            CurTitlePathExp = data.CurTitlePathExp;
            SetTaskData(data.Tasks);
        }
    }
}
