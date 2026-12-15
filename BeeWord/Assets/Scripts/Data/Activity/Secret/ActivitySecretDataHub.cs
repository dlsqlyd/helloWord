/*
 * 秘石祈愿活动数据模块
 */

using System.Collections.Generic;
using Google.Protobuf;
using SP.Base;
using Slot.Config;
using Qd.Proto;
using Google.Protobuf.Collections;

namespace Slot.Data
{
    public class ActivitySecretDataHub : BaseDynamicActivityDataHub
    {
        public override ActivityType ActType => ActivityType.Secret;

        public readonly int summonOneCostTicket = 1;
        public readonly int summonTenCostTicket = 10;
        public int DefaultSlotKey = 1;

        private ActSecretOptionalRewardEntity optionalEntity;

        private Dictionary<int, int> shopGift; // 商店礼包购买

        public List<PackageCfg> PackageCfgs { get; private set; }

        public ActivitySecretStoneSummonCfg secretCfg { get; private set; }


        public int summonTimes { get; private set; }  // 抽奖次数 十连抽就是10次

        private List<int> rewardedTaskList; // 领取过的任务奖励索引


        //protected override void InitData()
        //{
        //    if (rewardedTaskList == null) rewardedTaskList = new List<int>();
        //    else rewardedTaskList.Clear();

        //    if (shopGift == null) shopGift = new Dictionary<int, int>();
        //    else shopGift.Clear();

        //    if (PackageCfgs == null) PackageCfgs = new List<PackageCfg>();
        //    else PackageCfgs.Clear();
        //}

        public override void HandleSync(RspSync syncData)
        {
            RemoveTimeSchedule();

            var activityData = syncData.ActivityMgr;
            var data = syncData.ActStoneGaChaMgr;
            if (activityData == null || data == null) return;

            var cfgs = ConfigCenter.ActivitySecretStoneSummonCfgColl.DataItems;
            secretCfg = cfgs[0];
            InitOptionalEntities();
            SetActivityData(activityData.All);
            InitServerData(data);
            DataCenter.AllActivityData.RegisterBaseActivityData(this);
        }

        protected override void OnDataChanged()
        {
            PackageCfgs.Clear();

            var cfgList = ConfigCenter.PackageCfgColl.GetDataByRule((int)PackageRuleType.ActSecretGift);
            if (cfgList == null)
            {
                RELog.LogError($"礼包配置表数据为空，rule = {(int)PackageRuleType.ActSecretGift}");
            }
            else
            {
                PackageCfgs.AddRange(cfgList.FindAll(c => c.ActivityId == ActId));
                PackageCfgs.Sort((a, b) => a.Id.CompareTo(b.Id));
            }
        }

        private void InitOptionalEntities()
        {
            var rewardsPool = secretCfg.OlRewards;
            optionalEntity = new ActSecretOptionalRewardEntity(0, true);
            optionalEntity.Init(rewardsPool);      
        }

        public ActSecretOptionalRewardEntity GetOptionalEntitiy()
        {
            return optionalEntity;
        }

        public bool IsOptionalRewardSelected(int pos)
        {
            return optionalEntity.bSelected;
        }

        public void ResetOptionalReward()
        {
            optionalEntity.Reset();
        }

        public bool IsGotTaskReward(int idx)
        {
            return rewardedTaskList.Contains(idx);
        }

        public int GetShopBuyTimes(int id)
        {
            if (shopGift.TryGetValue(id, out int times))
            {
                return times;
            }
            return 0;
        }

        private void InitServerData(ActStoneGaChaMgr data)
        {
            rewardedTaskList.Clear();
            shopGift.Clear();
            summonTimes = data.Times;
            for (int i = 0; i < data.Rewarded?.Count; i++)
            {
                rewardedTaskList.Add(data.Rewarded[i]);
            }

            optionalEntity.Reset();
            if (!DataUtils.IsNull(data.OptionIndex) && data.OptionIndex.ContainsKey(DefaultSlotKey))
            {
                optionalEntity.SetSelect(data.OptionIndex[DefaultSlotKey]);
            }

            foreach (var item in data.Shop)
            {
                shopGift.Add(item.Key, item.Value);
            }
            CheckAllRedPoint();
        }

        private void RecordShopBuyTime(int packageCfgId)
        {
            if (shopGift.ContainsKey(packageCfgId))
            {
                shopGift[packageCfgId]++;
                
            }
            else
            {
                shopGift.Add(packageCfgId, 1);
            }
            CheckGiftRedPoint();
        }

        private void CheckAllRedPoint()
        {
            CheckNotChoosedRedPoint();
            CheckSummonRedPoint();
            CheckGiftRedPoint();
        }

        private void CheckNotChoosedRedPoint()
        {
            if (!Open)
            {
                return;
            }

          
        }

        private void CheckSummonRedPoint()
        {
           
        }

        private void CheckGiftRedPoint()
        {
           
        }

        protected override void OnActivityEnd()
        {
            summonTimes = 0;
            rewardedTaskList.Clear();
            shopGift.Clear();
            ResetOptionalReward();
            CheckAllRedPoint();
        }

        //protected override void InitEventListener()
        //{
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);
        //    DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspStoneGaCha, HandleRspStoneGaCha);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspStoneGaChaChoiceGift, HandleRspStoneGaChaChoiceGift);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
        //    DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);
        //    DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspStoneGaCha, HandleRspStoneGaCha);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspStoneGaChaChoiceGift, HandleRspStoneGaChaChoiceGift);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
        //    DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //}

        private void HandleCrossDay()
        {
            List<int> freePackageIds = new List<int>();
            foreach (var item in shopGift)
            {
                int packageCfgId = item.Key;
                var cfg = ConfigCenter.PackageCfgColl.GetDataById(packageCfgId);
                if (cfg.RechargeId == (int)ShopGoodsGetType.Free || cfg.RechargeId == (int)ShopGoodsGetType.WatchAds)
                {
                    freePackageIds.Add(packageCfgId);
                }
            }

            for (int i = 0; i < freePackageIds.Count; i++)
            {
                shopGift[freePackageIds[i]] = 0;
            }

            CheckGiftRedPoint();
        }

        private void HandleRspSyncActivity(IMessage message)
        {
            var data = message as RspSyncActivity;
            if (data.Status != 0)
            {
                return;
            }
            SetActivityData(data.All);
            CheckAllRedPoint();
        }

        private void HandleItemNumChange(int itemId)
        {
            if (itemId == ItemConst.ActSecretSummonTicket)
            {
                CheckSummonRedPoint();
            }
        }


        private void HandleRspStoneGaCha(IMessage message)
        {
            var data = message as RspStoneGaCha;
            if (data.Status != 0) return;
            if (data.Typ == 0)
            {
                DataCenter.BagData.ReduceItem(ItemConst.ActSecretSummonTicket, summonOneCostTicket);
            }
            else if (data.Typ == 1)
            {
                DataCenter.BagData.ReduceItem(ItemConst.ActSecretSummonTicket, summonTenCostTicket);
            }
            summonTimes = data.Times;
            DataUtils.AddReward(data.Rewards);
            CheckSummonRedPoint();
        }

        private void HandleRspStoneGaChaChoiceGift(IMessage message)
        {
            var data = message as RspStoneGaChaChoiceGift;
            if (data.Status != 0) return;


            if (!DataUtils.IsNull(data.OptionIndex) && data.OptionIndex.ContainsKey(DefaultSlotKey))
            {
                optionalEntity.Reset();
                optionalEntity.SetSelect(data.OptionIndex[DefaultSlotKey]);
            }
            CheckNotChoosedRedPoint();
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
            CheckSummonRedPoint();
        }

        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }
            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActSecretGift)
            {
                DataUtils.AddReward(rewards);
                RecordShopBuyTime(packageCfg.Id);
                CheckSummonRedPoint();
            }
        }
    }
}