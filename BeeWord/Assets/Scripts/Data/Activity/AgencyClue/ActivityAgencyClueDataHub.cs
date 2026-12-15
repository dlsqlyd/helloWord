/*
 * 调查协会活动数据模块（每周循环）
 */

using System;
using System.Collections.Generic;
using Google.Protobuf;
using Slot.Config;
using Qd.Proto;
using Google.Protobuf.Collections;

namespace Slot.Data
{
    public class ActivityAgencyClueDataHub : BaseCircleActivityDataHub
    {
        public override ActivityType ActType => ActivityType.AgencyClue;
        public bool isBuyVip { get; private set; } // 是否购买豪华版礼包
        public Dictionary<int, AlterGift> optionPkgDic; // 协会排队的礼包购买信息 k-packageId

        public int curGiftOptionIndex { get; private set; } // 自选礼包字段对应的index 1，2..

        public bool Seen { get; private set; } // 是否点开过活动任务界面

        public PackageCfg packageCfg { get; private set; } //派对活动礼包配置表

        private Dictionary<int, ActivityAgencyTaskEntity> dicTaskEntities;
        private Dictionary<int, ActivityAgencyOrderEntity> dicOrderEntities; // 调查令列表数据
        private IReadOnlyList<ActivityAgencyTaskCfg> taskCfgs;

        //protected override void InitData()
        //{
        //    if (optionPkgDic == null) optionPkgDic = new Dictionary<int, AlterGift>();
        //    else optionPkgDic.Clear();

        //    if (dicTaskEntities == null) dicTaskEntities = new Dictionary<int, ActivityAgencyTaskEntity>();
        //    else dicTaskEntities.Clear();

        //    if (dicOrderEntities == null) dicOrderEntities = new Dictionary<int, ActivityAgencyOrderEntity>();
        //    else dicOrderEntities.Clear();

        //    ActId = 9;
        //    ActivityCfg = ConfigCenter.ActivityCfgColl.GetDataById(ActId);
        //    Seen = false;
        //    packageCfg = ConfigCenter.PackageCfgColl.GetData(c => c.ActivityId == ActId);
        //}

        public override void HandleSync(RspSync syncData)
        {
            taskCfgs = ConfigCenter.ActivityAgencyTaskCfgColl.DataItems;
        }

        public void SetSeen(bool seen)
        {
            Seen = seen;
            CheckGiftRedPoint();
        }

        private void SetTaskDatas(MapField<int, int> tasks, RepeatedField<int> rewarded)
        {
            for (int i = 0; i < taskCfgs.Count; i++)
            {
                var cfg = taskCfgs[i];
                int taskId = cfg.Id;

                tasks.TryGetValue(taskId, out int progress);
                dicTaskEntities.TryGetValue(taskId, out var taskEntity);
                if (taskEntity == null)
                {
                    taskEntity = new ActivityAgencyTaskEntity(cfg);
                    dicTaskEntities.Add(taskId, taskEntity);
                }

                bool bGot = rewarded.Contains(taskId);
                if (bGot) progress = -1;
                taskEntity.UpdataTask(progress);
            }
        }

        private void RecordBuyGiftTimesByPackageId(int packageId)
        {
            if (optionPkgDic.TryGetValue(packageId, out var info))
            {
                info.BuyTimes++;
            }
            CheckGiftRedPoint();
        }

        /// <summary>获取派对礼包打开状态</summary>
        public bool GetGiftOpenState()
        {
            int crossWeekCd = DataCenter.DayTimeData.crossWeekRefreshCd;
            bool bShow = crossWeekCd > 0 && crossWeekCd <= DataCenter.DayTimeData.DayTotalSeconds;
            return bShow;
        }

        public List<ActivityAgencyTaskEntity> GetTaskEntities(bool sort = true)
        {
            List<ActivityAgencyTaskEntity> temp = new List<ActivityAgencyTaskEntity>();
            foreach (var item in dicTaskEntities)
            {
                temp.Add(item.Value);
            }

            if (sort)
            {
                temp.Sort((a, b) =>
                {
                    if (a.Sort != b.Sort) return a.Sort.CompareTo(b.Sort);
                    return a.Id.CompareTo(b.Id);
                });
            }
            return temp;
        }

        private void InitOrderData()
        {
            long clueNum = DataCenter.BagData.GetItemNum(ItemConst.ActClue);
            var cfgs = ConfigCenter.ActivityAgencyBattlepassCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                if (dicOrderEntities.TryGetValue(cfg.Id, out var orderEntity))
                {
                    orderEntity.Reset();
                }
                else
                {
                    orderEntity = new ActivityAgencyOrderEntity(cfg);
                    dicOrderEntities.Add(cfg.Id, orderEntity);
                }

                if (clueNum >= orderEntity.conditionVal) orderEntity.SetState(ActAgencyRewardState.CanGet);
            }
        }

        public List<ActivityAgencyOrderEntity> GetOrderEntities(bool sort = true) 
        {
            List<ActivityAgencyOrderEntity> temp = new List<ActivityAgencyOrderEntity>();
            foreach (var item in dicOrderEntities)
            {
                temp.Add(item.Value);
            }

            if (sort) temp.Sort((a, b) => a.level.CompareTo(b.level));
            return temp;
        }

        private void ClearTaskData()
        {
            foreach (var task in dicTaskEntities)
            {
                task.Value.Clear();
            }
        }

        // 获取调查派对礼包购买次数
        public int GetPackageBuyTimes(int pkgId)
        {
            optionPkgDic.TryGetValue(pkgId, out var info);
            return info?.BuyTimes ?? 0;
        }

        public ActivityAgencyTaskEntity GetTaskEntity(int taskId)
        {
            dicTaskEntities.TryGetValue(taskId, out ActivityAgencyTaskEntity entity);
            return entity;
        }

        // 调查令红点
        private void CheckOrderRedPoint()
        {
            if (!Open)
            {
                return;
            }

            bool bShowRedPoint = false;
            foreach (var item in dicOrderEntities)
            {
                var entity = item.Value;
                if (entity.state == ActAgencyRewardState.CanGet || (entity.state == ActAgencyRewardState.GotNormal && isBuyVip))
                {
                    bShowRedPoint = true;
                    break;
                }
            }
        }

        // 任务红点
        private void CheckTaskRedPoint()
        {
            if (!Open)
            {
                return;
            }

            bool bShowRedPoint = false;
            foreach (var item in dicTaskEntities) 
            {
                var entity = item.Value;
                if (entity.State == TaskState.NoGet)
                {
                    bShowRedPoint = true;
                    break;
                }
            }

        }

        // 派对礼包红点
        private void CheckGiftRedPoint()
        {
            if (!Open)
            {
                return;
            }

            int buyTimes = GetPackageBuyTimes(packageCfg.Id);
            if (buyTimes >= packageCfg.BuyLimit)
            {
                return;
            }

            bool bGiftOpen = GetGiftOpenState();
            if (bGiftOpen && !Seen)
            {
            }
            else
            {
            }
        }

        //protected override void InitEventListener()
        //{
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossWeek, HandleCrossWeek);
        //    DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //    DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencySync, HandleAgencySync);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencyClueReward, HandleAgencyClueReward);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencyTaskReward, HandleAgencyTaskReward);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencyChoiceGift, HandleAgencyChoiceGift);
        //    DataEvent.ActivityAgencyTaskContainer.AddListener<ActivityAgencyTaskType, int>(ActivityAgencyEventType.DoTask, HandleDoTask);
        //    DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, HandleRoleLvUp);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleRspSettleMainLevel);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossWeek, HandleCrossWeek);
        //    DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //    DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencySync, HandleAgencySync);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencyClueReward, HandleAgencyClueReward);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencyTaskReward, HandleAgencyTaskReward);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencyChoiceGift, HandleAgencyChoiceGift);
        //    DataEvent.ActivityAgencyTaskContainer.RemoveListener<ActivityAgencyTaskType, int>(ActivityAgencyEventType.DoTask, HandleDoTask);
        //    DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, HandleRoleLvUp);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleRspSettleMainLevel);
        //}

        private void HandleCrossDay()
        {
            ClearTaskData();
        }

        private void HandleCrossWeek()
        {
            DataCenter.BagData.RemoveItem(ItemConst.ActClue);
        }

        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(id);
            if (rechargeCfg != null && rechargeCfg.ActType == (int)RechargeActType.ActAgencyOrder) // 购买调查令VIP
            {
                isBuyVip = true;
                DataUtils.AddReward(rewards);
                CheckOrderRedPoint();
                return;
            }

            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }

            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActAgencyGift)
            {
                DataUtils.AddReward(rewards);
                RecordBuyGiftTimesByPackageId(packageCfg.Id);
            }
        }


        private void HandleItemNumChange(int itemId)
        {
            if (itemId == ItemConst.ActClue)
            {
                long num = DataCenter.BagData.GetItemNum(itemId);
                foreach (var item in dicOrderEntities)
                {
                    var entity = item.Value;
                    if (num >= entity.conditionVal && entity.state == ActAgencyRewardState.NotArrive) entity.SetState(ActAgencyRewardState.CanGet);
                }
            }
        }

        private void HandleAgencySync(IMessage message)
        {
            InitOrderData();
            ClearTaskData();
            curGiftOptionIndex = 0;
            var data = message as RspAgencySync;
            if (data.Status != 0) return;

            isBuyVip = data.IsBuy;

            SetTaskDatas(data.Schedule, data.Rewarded);

            foreach (var item in dicOrderEntities)
            {
                int id = item.Key;
                var entity = item.Value;

                if (data.BaseGift != null && data.BaseGift.ContainsKey(id))
                {
                    entity.SetState(ActAgencyRewardState.GotNormal);
                }
                if (data.VipGift != null && data.VipGift.ContainsKey(id))
                {
                    entity.SetState(ActAgencyRewardState.GotVip);
                }
            }

            if (data.Package != null && data.Package.TryGetValue(packageCfg.Id, out var info))
            {
                curGiftOptionIndex = info.OptionalRewardIndex;
                optionPkgDic.Add(packageCfg.Id, info);
            }

            CheckOrderRedPoint();
            CheckTaskRedPoint();
            CheckGiftRedPoint();
        }

        private void HandleAgencyClueReward(IMessage message)
        {
            var data = message as RspAgencyClueReward;
            if (data.Status != 0)
            {
                return;
            }

            DataUtils.AddReward(data.Rewards);
            if (dicOrderEntities.TryGetValue(data.LvId, out var entity))
            {
                if (data.Type == 1) // 普通奖励领奖
                {
                    entity.SetState(ActAgencyRewardState.GotNormal);
                }
                else if (data.Type == 2) // 付费奖励领奖
                {
                    entity.SetState(ActAgencyRewardState.GotVip);
                }

                CheckOrderRedPoint();
            }
        }

        private void HandleAgencyTaskReward(IMessage message)
        {
            var data = message as RspAgencyTaskReward;
            if (data.Status != 0)
            {
                return;
            }

            DataUtils.AddReward(data.Rewards);
            var taskEnitity = GetTaskEntity(data.TaskId);
            taskEnitity?.UpdataTask(-1);
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
            CheckTaskRedPoint();
            CheckOrderRedPoint();
        }

        private void HandleAgencyChoiceGift(IMessage message)
        {
            var data = message as RspAgencyChoiceGift;
            if (data.Status != 0)
            {
                return;
            }
            curGiftOptionIndex = data.OptionRewardIndex;
            if (optionPkgDic.TryGetValue(data.PkgId, out var info))
            {
                info.OptionalRewardIndex = curGiftOptionIndex;
            }
            else
            { 
                AlterGift gift = new AlterGift();
                gift.BuyTimes = 0;
                gift.OptionalRewardIndex = curGiftOptionIndex;
                optionPkgDic.Add(data.PkgId, gift);
            }
        }

        private void HandleDoTask(ActivityAgencyTaskType type, int num)
        {
            // 如果活动已经关闭，则不再触发
            if (!Open) return;

            bool updateData = false;
            foreach (var item in dicTaskEntities)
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
                DataEvent.ActivityAgencyTaskContainer.TriggerEvent(ActivityAgencyEventType.TaskNumRefresh);
                CheckTaskRedPoint();
            }
        }

        private void HandleRoleLvUp(int lv)
        {
            CheckOrderRedPoint();
            CheckTaskRedPoint();
            CheckGiftRedPoint();
        }

        private void HandleRspSettleMainLevel(IMessage message)
        {
            var rsp = message as RspSettleMainLevel;
             if (!rsp.IsWin)
            {
                //什么都不处理 服务器打点试用
                return;
            }
            if (rsp?.Status != 0)
                return;
            CheckOrderRedPoint();
            CheckTaskRedPoint();
            CheckGiftRedPoint();
        }
    }
}