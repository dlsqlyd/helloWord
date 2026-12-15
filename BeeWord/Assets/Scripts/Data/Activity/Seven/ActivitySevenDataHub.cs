/*
 * 七日任务活动数据模块
 */
using System.Collections.Generic;
using Google.Protobuf;
using SP.Base;
using Slot.Config;
using Qd.Proto;
using Google.Protobuf.Collections;

namespace Slot.Data
{
    public class ActivitySevenDataHub : BaseLimitedActivityDataHub
    {
        public override ActivityType ActType => ActivityType.Seven;

        public int CurDay { get; private set; } // 当前是第几天的活动任务

        public int MaxDay { get; private set; }

        public bool Seen { get; private set; } // 是否点开过活动任务界面

        private readonly int totalSeconds = 86400;

        /// <summary>积分</summary>
        public int Score { get; private set; }

        public List<PackageCfg> PackageCfgs { get; private set; }
        public Dictionary<int, int> GotShopDic { get; private set; } // 当前轮次已经购买过的商店列表

        private readonly int actId = 2; // 固定活动ID
        public readonly int ScoreId = 21;  // 道具固定ID
        public readonly int ReallyMaxDay = 7; // 最大的活动天数

        private Dictionary<int, ActivitySevenTaskEntity> dicTaskEntity;
        private List<int> rewardedScoreIds;
        private IReadOnlyList<ActivityActiveTaskCfg> taskCfgs;
        private IReadOnlyList<ActivityActiveTaskProgressCfg> scoreCfgs; // 积分配置表

        private bool isIOSExamine; // 当前是否为iOS审核模式

        public bool isShowGiftRedPoint = true; // 是否显示礼包红点，默认显示，点进该功能后消失

        protected override void InitData()
        {
            if (dicTaskEntity == null) dicTaskEntity = new Dictionary<int, ActivitySevenTaskEntity>();
            else dicTaskEntity.Clear();

            if (rewardedScoreIds == null) rewardedScoreIds = new List<int>();
            else rewardedScoreIds.Clear();

            if (GotShopDic == null) GotShopDic = new Dictionary<int, int>();
            else GotShopDic.Clear();

            isIOSExamine = false;
        }

        public override void HandleSync(RspSync syncData)
        {
            RemoveTimeSchedule();

            var activityData = syncData.ActActiveTaskMgr;
            if (activityData == null)
            {
                return;
            }

            taskCfgs = ConfigCenter.ActivityActiveTaskCfgColl.DataItems;
            scoreCfgs = ConfigCenter.ActivityActiveTaskProgressCfgColl.DataItems;
            ActId = actId;
            Seen = false;
            SetDataMgr(activityData);
            DataCenter.AllActivityData.RegisterBaseActivityData(this);
        }


        protected override void OnDataChanged()
        {
            if (actState != ActState.ActStarted)
            {
                ResetData();
            }

            if (PackageCfgs == null) PackageCfgs = new List<PackageCfg>();
            else PackageCfgs.Clear();

            var cfgList = ConfigCenter.PackageCfgColl.GetDataByRule((int)PackageRuleType.ActSevenGift);
            if (cfgList == null)
            {
                RELog.LogError($"礼包配置表数据为空，rule = {(int)PackageRuleType.ActSevenGift}");
            }
            else
            {
                PackageCfgs.AddRange(cfgList.FindAll(c => c.ActivityId == ActId));
                PackageCfgs.Sort((a, b) => a.Id.CompareTo(b.Id));
            }
        }

        protected override void OnActivityEnd()
        {
            ResetData();
        }

        public bool IsGotScoreReward(int scoreId)
        {
            int idx = rewardedScoreIds.IndexOf(scoreId);
            return idx != -1;
        }

        public void SetIsIOSExamine(bool iOSExamine)
        {
            isIOSExamine = iOSExamine;
            CheckTaskRedPoint();
            CheckScoreRedPoint();
            CheckNewPlayerGiftRedPoint();
            CheckGiftRedPoint();
        }

        public ActivitySevenTaskEntity GetTaskEntity(int taskId)
        {
            dicTaskEntity.TryGetValue(taskId, out ActivitySevenTaskEntity entity);
            return entity;
        }

        public List<ActivitySevenTaskEntity> GetDayTaskEntities(int day, bool sort = true)
        {
            List<ActivitySevenTaskEntity> temp = new List<ActivitySevenTaskEntity>();
            foreach (var item in dicTaskEntity)
            {
                if (item.Value.Cfg.Day == day)
                {
                    temp.Add(item.Value);
                }
            }

            if (sort) SortTaskList(temp);
            return temp;
        }

        public List<PackageCfg> GetDayGiftPackages(int day)
        {
            var list = PackageCfgs.FindAll(p => p.RuleLevel == day);
            // list.Sort((a, b) =>
            // {
            //     int buyTimesA = GetPackageBuyTimes(a.Id);
            //     int buyTimesB = GetPackageBuyTimes(b.Id);
            //     bool isSoldOutA = buyTimesA >= a.BuyLimit;
            //     bool isSoldOutB = buyTimesB >= b.BuyLimit;
            //
            //     if (isSoldOutA != isSoldOutB)
            //     {
            //         return isSoldOutA.CompareTo(isSoldOutB);
            //     }
            //
            //     return a.Id.CompareTo(b.Id);
            // });
            return list;
        }

        public int GetShopBuyTimes(int shopId)
        {
            if (GotShopDic.TryGetValue(shopId, out int times))
            {
                return times;
            }
            return 0;
        }

        public bool HaveCanGetDayReward(int day)
        {
            if (day > CurDay) return false;
            var entities = GetDayTaskEntities(day);

            bool haveReward = false;
            for (int i = 0; i < entities.Count; i++)
            {
                if (entities[i].State == TaskState.NoGet)
                {
                    haveReward = true;
                    break;
                }
            }
            return haveReward;
        }

        public bool HaveGotAllDayReward(int day)
        {
            if (day > CurDay) return false;
            var entities = GetDayTaskEntities(day);

            bool bGotAll = true;
            for (int i = 0; i < entities.Count; i++)
            {
                if (entities[i].State != TaskState.Got)
                {
                    bGotAll = false;
                    break;
                }
            }
            return bGotAll;
        }

        public int GetPackageBuyTimes(int pkgId)
        {
            GotShopDic.TryGetValue(pkgId, out int buyTimes);
            return buyTimes;
        }

        /// <summary>
        /// 判断所有任务奖励是否都已领取完成
        /// </summary>
        public bool CheckAllTaskRewardGotComplete()
        {
            foreach (var item in dicTaskEntity)
            {
                if (item.Value.State != TaskState.Got)
                {
                    return false;
                }
            }
            return dicTaskEntity.Count > 0;
        }

        /// <summary>
        /// 判断所有礼包是否都已全部买完
        /// </summary>
        public bool CheckAllGiftPackageSoldOut()
        {
            if (PackageCfgs == null || PackageCfgs.Count == 0)
            {
                return false;
            }

            foreach (var packageCfg in PackageCfgs)
            {
                int buyTimes = GetPackageBuyTimes(packageCfg.Id);
                if (buyTimes < packageCfg.BuyLimit)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 判断所有积分礼物是否都已全部领完
        /// </summary>
        public bool CheckAllScoreRewardGotComplete()
        {
            if (scoreCfgs == null || scoreCfgs.Count == 0)
            {
                return false;
            }

            foreach (var cfg in scoreCfgs)
            {
                if (!IsGotScoreReward(cfg.Id))
                {
                    return false;
                }
            }
            return true;
        }

        private void RecordShopBuyTime(int packageCfgId)
        {
            if (GotShopDic.ContainsKey(packageCfgId))
            {
                GotShopDic[packageCfgId]++;
            }
            else
            {
                GotShopDic.Add(packageCfgId, 1);
            }
            CheckNewPlayerGiftRedPoint();
        }

        private void SetDataMgr(ActActiveTaskMgr data)
        {
            rewardedScoreIds.Clear();
            GotShopDic.Clear();
            Score = 0;
            InitActivityData(data.Cd);
            if (data == null || data.Cd <= 0)
            {
                CheckTaskRedPoint();
                CheckScoreRedPoint();
                CheckNewPlayerGiftRedPoint();
                CheckGiftRedPoint();
                return;
            }

            MaxDay = ActivityCfg != null ? ActivityCfg.LastDays / DataCenter.DayTimeData.DayTotalSeconds : ReallyMaxDay;

            if(MaxDay > ReallyMaxDay) MaxDay = ReallyMaxDay;

            Score = data.Score;
            rewardedScoreIds.AddRange(data.Schedule);

            foreach (var gift in data.Shop)
            {
                GotShopDic.Add(gift.Key, gift.Value);
            }

            SetCurDay();

            SetTaskDatas(data.Tasks);

            CheckTaskRedPoint();
            CheckScoreRedPoint();
            CheckNewPlayerGiftRedPoint();
            CheckGiftRedPoint();
        }

        private void SetTaskDatas(MapField<int, int> tasks)
        {
            for (int i = 0; i < taskCfgs.Count; i++)
            {
                var cfg = taskCfgs[i];
                int taskId = cfg.Id;

                tasks.TryGetValue(taskId, out int progress);
                dicTaskEntity.TryGetValue(taskId, out var taskEntity);
                if (taskEntity == null)
                {
                    taskEntity = new ActivitySevenTaskEntity(cfg);
                    dicTaskEntity.Add(taskId, taskEntity);
                }

                taskEntity.UpdataTask(progress);
            }
        }

        private void SetCurDay()
        {
            if (ActivityCfg == null)
            {
                CurDay = 1;
                return;
            }

            int passSecond = ActivityCfg.LastDays - (int)Cd;
            int passDay = passSecond / totalSeconds;
            if (passDay <= 0) CurDay = 1;
            else CurDay = passDay + 1;
            if (CurDay > MaxDay) CurDay = MaxDay;
        }


        private void ClearTaskData()
        {
            foreach (var task in dicTaskEntity)
            {
                task.Value.Clear();
            }
        }

        private void ResetData()
        {
            ClearTaskData();
            Score = 0;
            CurDay = 1;
            CheckTaskRedPoint();
            CheckScoreRedPoint();
            CheckNewPlayerGiftRedPoint();
            CheckGiftRedPoint();
        }


        private void SortTaskList(List<ActivitySevenTaskEntity> tasks)
        {
            tasks.Sort((a, b) =>
            {
                if (a.Sort != b.Sort) return a.Sort.CompareTo(b.Sort);
                return a.Cfg.Id.CompareTo(b.Cfg.Id);
            });
        }

        public bool GetDayTaskRedPoint(int day)
        {
            bool isOpen = DataCenter.ActivitySevenData.Open;
            if (!isOpen)
            {
                return false;
            }

            if (day > CurDay) return false;

            bool haveRedPoint = false;
            var entities = GetDayTaskEntities(day);
            for (int j = 0; j < entities.Count; j++)
            {
                var entity = entities[j];
                if (entity.State == TaskState.NoGet)
                {
                    haveRedPoint = true;
                    break;
                }
            }
            return haveRedPoint;
        }

        public bool GetGiftRedPoint(int day)
        {
            bool isOpen = DataCenter.ActivitySevenData.Open;
            if (!isOpen)
            {
                return false;
            }

            if (day > CurDay) return false;

            bool haveRedPoint = false;
            var packges = GetDayGiftPackages(day);
            for (int j = 0; j < packges.Count; j++)
            {
                var packageCfg = packges[j];
                if (packageCfg.RechargeId != 0) continue;

                int buyTimes = GetShopBuyTimes(packageCfg.Id);
                if (buyTimes < packageCfg.BuyLimit)
                {
                    haveRedPoint = true;
                    break;
                }
            }
            return haveRedPoint;
        }


        private void CheckTaskRedPoint()
        {
            if (isIOSExamine || !Open)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActivitySevenTaskCanReceive);
                return;
            }

            bool haveReward = false;
            foreach (var item in dicTaskEntity)
            {
                if (item.Value.Cfg.Day <= CurDay && item.Value.State == TaskState.NoGet)
                {
                    haveReward = true;
                    break;
                }
            }

            if (haveReward)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.ActivitySevenTaskCanReceive);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActivitySevenTaskCanReceive);
            }
  
        }

        private void CheckScoreRedPoint()
        {
            if (isIOSExamine || !Open)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActivitySevenTaskScoreCanReceive);
                return;
            }

            bool haveReward = false;
            for (int i = 0; i < scoreCfgs.Count; i++)
            {
                var cfg = scoreCfgs[i];
                if (Score >= cfg.ActiveLevel && !IsGotScoreReward(cfg.Id))
                {
                    haveReward = true;
                    break;
                }
            }

            if (haveReward)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.ActivitySevenTaskScoreCanReceive);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActivitySevenTaskScoreCanReceive);
            }
         
        }


        public void CheckNewPlayerGiftRedPoint()
        {
            bool newPlayerGiftIsOpen = DataCenter.GiftData.NewPlayerGiftCd > 0; // New player gift is open if CD > 0
            if (isIOSExamine || !Open)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActivityNewPlayerGift);
                return;
            }

            if (!newPlayerGiftIsOpen)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActivityNewPlayerGift);
            }

            if (isShowGiftRedPoint)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.ActivityNewPlayerGift);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActivityNewPlayerGift);
            }
         
        }

        private void CheckGiftRedPoint()
        {
            if (isIOSExamine || !Open)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActivitySevenTaskGiftCanReceive);
                return;
            }

            var freePackages = PackageCfgs.FindAll(p => p.RechargeId == 0);
            bool haveFreeReward = false;
            for (int i = 0; i < freePackages.Count; i++)
            {
                var packageCfg = freePackages[i];
                GotShopDic.TryGetValue(packageCfg.Id, out int buyTimes);
                if (packageCfg.RuleLevel <= CurDay && buyTimes < packageCfg.BuyLimit) haveFreeReward = true;
                if (haveFreeReward) break;
            }

            if (haveFreeReward)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.ActivitySevenTaskGiftCanReceive);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActivitySevenTaskGiftCanReceive);
            }
        }


        protected override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.ActivityTaskContainer.AddListener<ActivityTaskType, int>(ActivityEventType.DoTask, HandleDoTask);
            DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActActiveTaskReward, HandleActActiveTaskReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActActiveProgressReward, HandleActActiveProgressReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreeActiveTask, HandleRspDrawFreeActiveTask);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActActiveTask, HandleRspSyncActActiveTask);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.ActivityTaskContainer.RemoveListener<ActivityTaskType, int>(ActivityEventType.DoTask, HandleDoTask);
            DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActActiveTaskReward, HandleActActiveTaskReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActActiveProgressReward, HandleActActiveProgressReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreeActiveTask, HandleRspDrawFreeActiveTask);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActActiveTask, HandleRspSyncActActiveTask);
        }

        private void HandleCrossDay()
        {
            if (CurDay < MaxDay) CurDay++;
          /*  CheckGiftRedPoint();
            CheckTaskRedPoint();*/
        }


        private void HandleDoTask(ActivityTaskType type, int num)
        {
            // 如果活动已经关闭，则不再触发
            if (!Open) return;

            bool updateData = false;
            foreach (var item in dicTaskEntity) 
            {
                var task = item.Value;
                if (task.TaskType == type)
                {
                    task.UpdataTaskNums(num);
                    updateData = true;
                }
            }

            if (updateData)
            {
                // 任务数据更新
                DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.TaskNumRefresh);
                CheckTaskRedPoint();
            }
        }

        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }
            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActSevenGift)
            {
                DataUtils.AddReward(rewards);
                RecordShopBuyTime(packageCfg.Id);
                DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
            }
        }


        private void HandleActActiveTaskReward(IMessage message)
        {
            var data = message as RspActActiveTaskReward;
            if (data.Status == 0)
            {
                DataUtils.AddReward(data.Rewards);
                var taskEnitity = GetTaskEntity(data.TaskId);
                taskEnitity?.UpdataTask(-1);

                var taskCfg = ConfigCenter.ActivityActiveTaskCfgColl.GetDataById(data.TaskId);
                if (taskCfg != null) Score += taskCfg.RewardPoint;

                CheckTaskRedPoint();
                CheckScoreRedPoint();
                DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
            }
        }

        private void HandleActActiveProgressReward(IMessage message)
        {
            var data = message as RspActActiveProgressReward;
            if (data.Status == 0)
            {
                DataUtils.AddReward(data.Rewards);
                rewardedScoreIds.Add(data.LvId);
                DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
                CheckScoreRedPoint();
            }
        }

        private void HandleRspDrawFreeActiveTask(IMessage message)
        {
            var data = message as RspDrawFreeActiveTask;
            if (data.Status != 0)
            {
                return;
            }

            DataUtils.AddReward(data.Rewards);
            RecordShopBuyTime(data.PkId);
            CheckGiftRedPoint();
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
        }


        private void HandleRspSyncActActiveTask(IMessage message)
        {
            var data = message as RspSyncActActiveTask;
            if (data.Status != 0)
            {
                return;
            }

            SetDataMgr(data.Data);
        }
    }
}