using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using SP.Base;

namespace Slot.Data
{
    public class GiftDataHub : BaseData
    {
        #region 新人礼包
        /// <summary>
        /// 新人礼包cd
        /// </summary>
        public float NewPlayerGiftCd { get; private set; }
        /// <summary>
        /// 新人礼包购买次数
        /// key：packageId    value：购买次数
        /// </summary>
        private readonly Dictionary<int, int> _newPlayerGiftBuyTimesMap = new();

        private readonly List<PackageCfg> _newPlayerGiftCfgs = new();

        private int _newPlayerGiftSId;

        #endregion

        #region 每日、每周礼包

        private readonly Dictionary<int, int> _dailyGiftBuyTimesMap = new();// 日礼包 k-packageId v-已经购买次数
        
        private readonly List<PackageCfg> _dailyPackageCfgs = new();
        
        private readonly Dictionary<int, int> _weekGiftBuyTimesMap = new(); // 周礼包 k-packageId v-已经购买次数
        
        private readonly List<PackageCfg> _weekPackageCfgs = new();

        #endregion

        #region 钻石礼包

        private readonly Dictionary<int, long> _diamondGiftBuyMap = new(); // 已经充值的档位 k-id v—前端不用

        private List<RechargeCfg> _diamondGiftCfgList;

        #endregion

        #region 限时礼包
        public enum GiftLimitType
        {
            MountUP = 1,    //坐骑升级 坐骑等级达到X级触发
            EquipUP = 2,    //装备强化 装备强化等级达到X触发
            TotemUP = 3,    //图腾升级 宝石等级达到X触发
            GemUP = 4,      //宝石升级 图腾等级达到X触发
            PetUPStar = 5,  //宠物升星 随从星级达到X触发
            FossilUpStar = 6, // 化石升星 化石星级达到X触发
        }
        #endregion

        protected override void InitData()
        {
            base.InitData();
            _diamondGiftCfgList = ConfigCenter.RechargeCfgColl.GetDataByActType((int)RechargeActType.DiamondGift);
            _diamondGiftCfgList.Sort((a, b) => a.Diamonds - b.Diamonds);
        }

        protected override void ClearData()
        {
            base.ClearData();
            if (_newPlayerGiftSId > 0)
            {
                RETime.Instance.UnSchedule(_newPlayerGiftSId);
                _newPlayerGiftSId = 0;
            }
            _newPlayerGiftCfgs?.Clear();
            _dailyPackageCfgs?.Clear();
            _weekPackageCfgs?.Clear();
        }

        public override void HandleSync(RspSync syncData)
        {
            SyncNewPlayerGift(syncData.SevenDayMgr);
            SyncDailyGift(syncData.GiftMgr.GiftDaily);
            SyncWeekGift(syncData.GiftMgr.GiftWeek);
            SyncDiamondGift(syncData.GiftMgr.GiftDiamond);
        }

        #region 新人礼包

        private void SyncNewPlayerGift(SevenDayMgr giftNewPlayer)
        {
            _newPlayerGiftBuyTimesMap.Clear();
            foreach (var pair in giftNewPlayer.Package)
            {
                _newPlayerGiftBuyTimesMap.Add(pair.Key, pair.Value);
            }
            NewPlayerGiftCd = giftNewPlayer.EndAt;
            InitNewPlayerGiftData();
            CreateNewPlayerGiftSchedule();
        }

        private void InitNewPlayerGiftData()
        {
            _newPlayerGiftCfgs.Clear();
            var cfgList = ConfigCenter.PackageCfgColl.GetDataByRule((int)PackageRuleType.NewPlayerGift);
            for (int i = 0; i < cfgList.Count; i++)
            {
                var conditions = cfgList[i].Condition;
                if (conditions == null || conditions.Count == 0 || DataCenter.RoleData.RoleLv >= conditions[0])
                {
                    _newPlayerGiftCfgs.Add(cfgList[i]);
                }
            }
            //优先按是否购买排序，未购买的排前面；其次按礼包Num排序
            _newPlayerGiftCfgs.Sort((a,b) => 
            {
                int aBuyTimes = GetBuyTimes(PackageType.NewPlayer, a.Id);
                int bBuyTimes = GetBuyTimes(PackageType.NewPlayer, b.Id);
                
                // First, sort by purchase status: unpurchased (0) comes before purchased (> 0)
                if (aBuyTimes == 0 && bBuyTimes > 0) return -1;
                if (aBuyTimes > 0 && bBuyTimes == 0) return 1;
                
                // Then, sort by Num
                return a.Num.CompareTo(b.Num);
            });
            CheckNewPlayerGiftRedPoint();
        }
        
        private void CheckNewPlayerGiftRedPoint()
        {
            var isExitClaimableAdGoods = false;
            for (int i = 0; i < _newPlayerGiftCfgs.Count; i++)
            {
                var cfg = _newPlayerGiftCfgs[i];
                int limit = cfg.BuyLimit;
                if (cfg.RechargeId == (int)ShopGoodsGetType.WatchAds && GetBuyTimes(PackageType.NewPlayer, cfg.Id) < limit)
                {
                    isExitClaimableAdGoods = true;
                    break;
                }
            }
            if (isExitClaimableAdGoods)
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.NewPlayAdsReward);
            else
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.NewPlayAdsReward);
        }
        
        private void CreateNewPlayerGiftSchedule()
        {
            if (NewPlayerGiftCd <= 0)
            {
                return;
            }
            if (_newPlayerGiftSId > 0)
            {
                RETime.Instance.UnSchedule(_newPlayerGiftSId);
                _newPlayerGiftSId = 0;
            }
            _newPlayerGiftSId = RETime.Instance.CreateSchedule(() =>
            {
                NewPlayerGiftCd -= 1;
                DataEvent.ShopContainer.TriggerEvent(ShopEventType.RefreshGiftPackageCd);
                if (NewPlayerGiftCd <= 0)
                {
                    DataEvent.ShopContainer.TriggerEvent(ShopEventType.CloseGiftPackage);
                    RETime.Instance.UnSchedule(_newPlayerGiftSId);
                }
            }, 1, true);
        }

        public List<PackageCfg> GetNewPlayerGiftCfgs()
        {
            return _newPlayerGiftCfgs;
        }

        /// <summary>
        /// 判断所有新人礼包是否都已全部买完
        /// </summary>
        public bool CheckAllNewPlayerGiftSoldOut()
        {
            if (_newPlayerGiftCfgs == null || _newPlayerGiftCfgs.Count == 0)
            {
                return false;
            }

            foreach (var packageCfg in _newPlayerGiftCfgs)
            {
                int buyTimes = GetBuyTimes(PackageType.NewPlayer, packageCfg.Id);
                if (buyTimes < packageCfg.BuyLimit)
                {
                    return false;
                }
            }
            return true;
        }

        #endregion

        #region 每日、每周礼包

        private void SyncDailyGift(GiftDaily giftDaily)
        {
            _dailyGiftBuyTimesMap.Clear();
            foreach (var pair in giftDaily.Draw)
            {
                _dailyGiftBuyTimesMap.Add(pair.Key, pair.Value.BuyTimes);
            }
            InitDailyGiftsData();
        }
        
        private void SyncWeekGift(GiftWeek giftWeek)
        {
            _weekGiftBuyTimesMap.Clear();
            foreach (var pair in giftWeek.Draw)
            {
                _weekGiftBuyTimesMap.Add(pair.Key, pair.Value.BuyTimes);
            }
            InitWeekGiftData();
        }
        
        private void InitDailyGiftsData()
        {
            _dailyPackageCfgs.Clear();
            var cfgList = ConfigCenter.PackageCfgColl.GetDataByRule((int)PackageRuleType.DailyGift);
            for (var i = 0; i < cfgList.Count; i++)
            {
                var conditions = cfgList[i].Condition;
                if (conditions == null || conditions.Count == 0 || DataCenter.RoleData.RoleLv >= conditions[0])
                {
                    _dailyPackageCfgs.Add(cfgList[i]);
                }
            }

            _dailyPackageCfgs.Sort((a, b) => a.Num.CompareTo(b.Num));

            CheckAdsRedPoint();
        }

        private void InitWeekGiftData()
        {
            _weekPackageCfgs.Clear();
            var cfgList = ConfigCenter.PackageCfgColl.GetDataByRule((int)PackageRuleType.WeekGift);
            for (var i = 0; i < cfgList.Count; i++)
            {
                var conditions = cfgList[i].Condition;
                if (conditions == null || conditions.Count == 0 || DataCenter.RoleData.RoleLv >= conditions[0])
                {
                    _weekPackageCfgs.Add(cfgList[i]);
                }
            }
            _weekPackageCfgs.Sort((a, b) => a.Num.CompareTo(b.Num));
            CheckAdsRedPoint();
        }
        
        private void CheckAdsRedPoint()
        {
            if (IsExitDayAdGoods())
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.DayGiftAdsReward);
            else
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.DayGiftAdsReward);
            if (IsExitWeekAdGoods())
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.WeeklyGiftAdsReward);
            else
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.WeeklyGiftAdsReward);
        }

        private bool IsExitDayAdGoods()
        {
            for (int i = 0; i < _dailyPackageCfgs.Count; i++)
            {
                PackageCfg data = _dailyPackageCfgs[i];
                if (data.RechargeId == (int)ShopGoodsGetType.Free || data.RechargeId == (int)ShopGoodsGetType.WatchAds)
                {
                    if (GetBuyTimes(PackageType.Daily, data.Id) < data.BuyLimit)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private bool IsExitWeekAdGoods()
        {
            for (int i = 0; i < _weekPackageCfgs.Count; i++)
            {
                PackageCfg data = _weekPackageCfgs[i];
                if (data.RechargeId == (int)ShopGoodsGetType.Free || data.RechargeId == (int)ShopGoodsGetType.WatchAds)
                {
                    if (GetBuyTimes(PackageType.Week, data.Id) < data.BuyLimit)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        #endregion

        #region 钻石礼包

        private void SyncDiamondGift(GiftDiamond giftDiamond)
        {
            _diamondGiftBuyMap.Clear();
            foreach (var pair in giftDiamond.Draw)
            {
                _diamondGiftBuyMap.Add(pair.Key, pair.Value);
            }
        }
        
        public int GetDiamondGiftsNum()
        {
            // var cfgList = ConfigCenter.RechargeCfgColl.GetDataByActType((int)RechargeActType.DiamondGift);
            return _diamondGiftCfgList.Count;
        }

        public RechargeCfg GetRechargeCfg(int index)
        {
            if (index >= _diamondGiftCfgList.Count)
            {
                return null;
            }
            return _diamondGiftCfgList[index];
        }

        public bool GetIsFirstBuy(int index)
        {
            var cfg = GetRechargeCfg(index);
            if (DataUtils.IsNull(cfg))
            {
                return false;
            }
            return !_diamondGiftBuyMap.ContainsKey(cfg.Id);
        }

        #endregion
        
        private void AddGiftBuyTimes(PackageType packageType, int pkgId)
        {
            Dictionary<int, int> buyTimesMap = null;
            switch (packageType)
            {
                case PackageType.NewPlayer:
                    buyTimesMap = _newPlayerGiftBuyTimesMap;
                    break;
                case PackageType.Daily:
                    buyTimesMap = _dailyGiftBuyTimesMap;
                    break;
                case PackageType.Week:
                    buyTimesMap = _weekGiftBuyTimesMap;
                    break;
            }
            if (buyTimesMap == null)
            {
                return;
            }
            if (!buyTimesMap.ContainsKey(pkgId))
            {
                buyTimesMap.Add(pkgId, 1);
            }
            else
            {
                buyTimesMap[pkgId]++;
            }
        }
        
        public int GetGiftsNum(PackageType packageType)
        {
            switch (packageType)
            {
                case PackageType.NewPlayer:
                    return _newPlayerGiftCfgs == null ? 0 : _newPlayerGiftCfgs.Count;
                case PackageType.Daily:
                    return _dailyPackageCfgs == null ? 0 : _dailyPackageCfgs.Count;
                case PackageType.Week:
                    return _weekPackageCfgs == null ? 0 : _weekPackageCfgs.Count;
                default:
                    return 0;
            }
        }
        
        public PackageCfg GetGiftPackagesCfg(PackageType packageType, int index)
        {
            List<PackageCfg> cfgList = null;
            switch (packageType)
            {
                case PackageType.NewPlayer:
                    cfgList = _newPlayerGiftCfgs;
                    break;
                case PackageType.Daily:
                    cfgList = _dailyPackageCfgs;
                    break;
                case PackageType.Week:
                    cfgList = _weekPackageCfgs;
                    break;
            }
            if (cfgList == null || index >= cfgList.Count)
            {
                return null;
            }
            return cfgList[index];
        }

        public int GetBuyTimes(PackageType packageType, int pkgId)
        {
            Dictionary<int, int> buyTimesMap = null;
            switch (packageType)
            {
                case PackageType.NewPlayer:
                    buyTimesMap = _newPlayerGiftBuyTimesMap;
                    break;
                case PackageType.Daily:
                    buyTimesMap = _dailyGiftBuyTimesMap;
                    break;
                case PackageType.Week:
                    buyTimesMap = _weekGiftBuyTimesMap;
                    break;
            }
            if (buyTimesMap == null)
            {
                return 0;
            }
            return buyTimesMap.GetValueOrDefault(pkgId);
        }

        public GiftSyncType GetGiftSyncType(PackageType packageType)
        {
            switch (packageType)
            {
                case PackageType.NewPlayer:
                    return GiftSyncType.NewPlayer;
                case PackageType.Daily:
                    return GiftSyncType.Daily;
                case PackageType.Week:
                    return GiftSyncType.Week;
            }
            return GiftSyncType.None;
        }
        
        protected override void InitEventListener()
        {
            DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGiftSync, HandleGiftSync);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGiftFree, HandleGiftFree);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGiftSync, HandleGiftSync);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGiftFree, HandleGiftFree);
        }
        
        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(id);
            if (DataUtils.IsNull(rechargeCfg))
            {
                return;
            }
            if (rechargeCfg.ActType == (int)RechargeActType.DiamondGift)
            {
                DataUtils.AddReward(rewards);
                _diamondGiftBuyMap.TryAdd(id, 0);
            }
            else if (rechargeCfg.ActType is (int)RechargeActType.NewSignGift
                     or (int)RechargeActType.DailyGift
                     or (int)RechargeActType.WeekGift)
            {
                var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
                var packageCfg = packageCfgList[0];
                if (packageCfg.Rule == (int)PackageRuleType.NewPlayerGift)
                {
                    AddGiftBuyTimes(PackageType.NewPlayer, packageCfg.Id);
                    InitNewPlayerGiftData();
                    DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
                    DataUtils.AddReward(rewards);
                }
                else if (packageCfg.Rule == (int)PackageRuleType.DailyGift)
                {
                    AddGiftBuyTimes(PackageType.Daily, packageCfg.Id);
                    DataUtils.AddReward(rewards);
                }
                else if (packageCfg.Rule == (int)PackageRuleType.WeekGift)
                {
                    AddGiftBuyTimes(PackageType.Week, packageCfg.Id);
                    DataUtils.AddReward(rewards);
                }
            }
        }

        private void HandleGiftSync(IMessage message)
        {
            var data = message as RspGiftSync;
            if (data?.Status != 0)
            {
                return;
            }
            var giftMgr = data.GiftData;
            if (giftMgr.GiftNewPlayer != null)
            {
                // SyncNewPlayerGift(giftMgr.GiftNewPlayer);
            }
            if (giftMgr.GiftDaily != null)
            {
                SyncDailyGift(giftMgr.GiftDaily);
            }
            if (giftMgr.GiftWeek != null)
            {
                SyncWeekGift(giftMgr.GiftWeek);
            }
        }

        private void HandleGiftFree(IMessage message)
        {
            var data = message as RspGiftFree;
            if (data?.Status != 0)
            {
                return;
            }
            DataUtils.AddReward(data.Rewards);
            if (data.GiftType == (int)GiftSyncType.NewPlayer)
            {
                AddGiftBuyTimes(PackageType.NewPlayer, data.PkgId);
            }
            else if (data.GiftType == (int)GiftSyncType.Daily)
            {
                AddGiftBuyTimes(PackageType.Daily, data.PkgId);
            }
            else if (data.GiftType == (int)GiftSyncType.Week)
            {
                AddGiftBuyTimes(PackageType.Week, data.PkgId);
            }
            CheckAdsRedPoint();
            CheckNewPlayerGiftRedPoint();
        }
    }
}