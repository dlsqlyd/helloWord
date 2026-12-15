/*
 * 随从召唤活动数据模块
 */

using System.Collections.Generic;
using Google.Protobuf;
using SP.Base;
using Slot.Config;
using Qd.Proto;
using SP.Framework;

namespace Slot.Data
{
    /*public class ActivityPetSummonDataHub : BaseDynamicActivityDataHub
    {
        public override ActivityType ActType => ActivityType.PetSummon;

        public List<PackageCfg> PackageCfgs { get; private set; }

        public int Times { get; private set; } // 召唤次数
        public int CurRound { get; private set; } // 当前领取任务轮数
        public List<int> GotTaskList { get; private set; } // 当前轮次已经领取过的活动任务id列表
        public Dictionary<int, int> GotShopDic { get; private set; } // 当前轮次已经购买过的商店列表

        /// <summary>最大任务轮数</summary>
        public int MaxTaskTurn => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_ActivityPartnerSummon_rounds).Value;

        public List<ActivityPartnerSummonCfg> masterTaskCfgs { get; private set; } // 当前活动任务配置表

        public bool Seen { get; private set; }

        protected override void InitData()
        {
            if (GotTaskList == null) GotTaskList = new List<int>();
            else GotTaskList.Clear();

            if (GotShopDic == null) GotShopDic = new Dictionary<int, int>();
            else GotShopDic.Clear();
        }

        public override void HandleSync(RspSync syncData)
        {
            RemoveTimeSchedule();

            var activityData = syncData.ActivityMgr;
            if (activityData == null)
            {
                return;
            }

            Seen = false;
            SetActivityData(activityData.All);
            SetMgrData(syncData.ActPartnerSummonMasterMgr);
            CheckTaskRedPoint();
            CheckGiftRedPoint();
            DataCenter.AllActivityData.RegisterBaseActivityData(this);
        }

        public int GetShopBuyTimes(int shopId)
        {
            if (GotShopDic.TryGetValue(shopId, out int times))
            {
                return times;
            }
            return 0;
        }

        public void SetSeen(bool seen)
        {
            Seen = seen;
            CheckTaskRedPoint();
        }

        private void CheckTaskRedPoint()
        {
            if (!Open)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActPetSummonCanReward);
                return;
            }

            bool haveReward = HaveTaskReward();

            bool bOneSeen = GotTaskList.Count < masterTaskCfgs.Count && !Seen;
            if (haveReward || bOneSeen)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.ActPetSummonCanReward);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActPetSummonCanReward);
            }
        }

        private void CheckGiftRedPoint()
        {
            if (!Open)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActPetSummonHaveFreeGift);
                return;
            }

            var freePackages = PackageCfgs.FindAll(p => p.RechargeId == 0);
            bool haveFreeReward = HaveGiftReward();

            if (haveFreeReward)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.ActPetSummonHaveFreeGift);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActPetSummonHaveFreeGift);
            }
        }

        public bool HaveGiftReward()
        {
            var freePackages = PackageCfgs.FindAll(p => p.RechargeId == 0);
            bool haveFreeReward = false;
            for (int i = 0; i < freePackages.Count; i++)
            {
                var packageCfg = freePackages[i];
                GotShopDic.TryGetValue(packageCfg.Id, out int buyTimes);
                if (buyTimes < packageCfg.BuyLimit) haveFreeReward = true;
                if (haveFreeReward) break;
            }

            return haveFreeReward;
        }


        public bool HaveTaskReward()
        {
            bool haveReward = false;
            for (int i = 0; i < masterTaskCfgs.Count; i++)
            {
                var taskCfg = masterTaskCfgs[i];
                haveReward = Times >= masterTaskCfgs[i].Times && !GotTaskList.Contains(taskCfg.Id);
                if (haveReward) break;
            }
            return haveReward;
        }

        private void ResetData()
        {
            Times = 0;
            CurRound = 1;
            GotTaskList.Clear();
            GotShopDic.Clear();
            CheckTaskRedPoint();
            CheckGiftRedPoint();
        }

        protected override void OnDataChanged()
        {
            if (actState != ActState.ActStarted)
            {
                ResetData();
            }

            if (masterTaskCfgs == null) masterTaskCfgs = new List<ActivityPartnerSummonCfg>();
            else masterTaskCfgs.Clear();

            if (PackageCfgs == null) PackageCfgs = new List<PackageCfg>();
            else PackageCfgs.Clear();

            var cfgs = ConfigCenter.ActivityPartnerSummonCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                masterTaskCfgs.Add(cfgs[i]);
            }

            var cfgList = ConfigCenter.PackageCfgColl.GetDataByRule((int)PackageRuleType.ActPetSummonGift);
            if (cfgList == null)
            {
                RELog.LogError($"礼包配置表数据为空，rule = {(int)PackageRuleType.ActPetSummonGift}");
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

        private void SetMgrData(ActPartnerSummonMasterMgr data)
        {
            GotTaskList.Clear();
            GotShopDic.Clear();
            if (data == null)
            {
                Times = 0;
                CurRound = 1;
                return;
            }
            Times = data.Times;
            CurRound = data.Round;
            for (int i = 0; i < data.Tasks.Count; i++)
            {
                GotTaskList.Add(data.Tasks[i]);
            }

            foreach (var item in data.Shop)
            {
                GotShopDic.Add(item.Key, item.Value);
            }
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
            CheckGiftRedPoint();
        }

        private void RecordGetTaskReward(int taskId)
        {
            GotTaskList.Add(taskId);
            CheckRound();
            CheckTaskRedPoint();
        }

        /// <summary>
        /// 记录分数
        /// </summary>
        private void RecordTimes(int time)
        {
            Times += time;
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.MasterScoreChanged);
            CheckTaskRedPoint();
        }

        private void CheckRound()
        {
            bool bAllComplete = false;
            for (int i = 0; i < masterTaskCfgs.Count; i++)
            {
                bAllComplete = GotTaskList.Contains(masterTaskCfgs[i].Id);
                if (!bAllComplete)
                {
                    break;
                }
            }

            if (bAllComplete)
            {
                AddRound();
            }
        }

        private void AddRound()
        {
            if (CurRound >= MaxTaskTurn) return;
            CurRound++;

            GotTaskList.Clear();

            int lastMaxTaskValue = masterTaskCfgs[masterTaskCfgs.Count - 1].Times;
            Times = Times - lastMaxTaskValue;
            if (Times < 0) Times = 0;
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.ActRoundChanged, ActType);
        }

        protected override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPartnerSummonMasterReward, HandleRspPartnerSummonMasterReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGaChaPet, HandleRspGaChaPet);
            DataEvent.ItemContainer.AddListener<int, long>(ItemEventType.ItemNumReduce, HandleItemChange);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPartnerSummonMasterReward, HandleRspPartnerSummonMasterReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGaChaPet, HandleRspGaChaPet);
            DataEvent.ItemContainer.RemoveListener<int, long>(ItemEventType.ItemNumReduce, HandleItemChange);
        }

        private void HandleCrossDay()
        {
            List<int> freePackageIds = new List<int>();
            foreach (var item in GotShopDic)
            {
                int packageCfgId = item.Key;
                var cfg = ConfigCenter.PackageCfgColl.GetDataById(packageCfgId);
                if (cfg.RechargeId <= 0)
                {
                    freePackageIds.Add(packageCfgId);
                }
            }

            for (int i = 0; i < freePackageIds.Count; i++)
            {
                GotShopDic[freePackageIds[i]] = 0;
            }

            CheckGiftRedPoint();
        }

        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }
            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActPetSummonGift)
            {
                DataUtils.AddReward(rewards);
                RecordShopBuyTime(packageCfg.Id);
            }
        }

        private void HandleRspSyncActivity(IMessage message)
        {
            var data = message as RspSyncActivity;
            if (data.Status != 0)
            {
                return;
            }
            SetActivityData(data.All);
            CheckGiftRedPoint();
        }

        private void HandleRspDrawFreePkgAct(IMessage message)
        {
            var data = message as RspDrawFreePkgAct;
            if (data.Status != 0 || data.ActType != (int)ActType)
            {
                return;
            }

            DataUtils.AddReward(data.Rewards);
            RecordShopBuyTime(data.PkgId);
        }


        private void HandleRspPartnerSummonMasterReward(IMessage message)
        {
            var data = message as RspPartnerSummonMasterReward;
            if (data.Status != 0)
            {
                return;
            }

            DataUtils.AddReward(data.Rewards);
            RecordGetTaskReward(data.LevelId);
        }


        private void HandleRspGaChaPet(IMessage message)
        {
            var data = message as RspGaChaPet;
            if (data.Status != 0)
            {
                return;
            }

            RecordTimes(1);
        }

        private void HandleItemChange(int itemId, long num)
        {
            if (itemId != ItemConst.AdvanceSummon) return;
            if (ActType != ActivityType.PetSummon) return;
            RecordTimes((int)num);
        }

    }*/
}