/*
 * 特惠自选礼包活动数据模块
 */
using System.Collections.Generic;
using Google.Protobuf;
using SP.Base;
using Slot.Config; 
using Google.Protobuf.Collections;
using Qd.Proto;

namespace Slot.Data
{
    public class ActivityOptionalDataHub : BaseDynamicActivityDataHub
    {
        public override ActivityType ActType => ActivityType.Optional;
        public List<PackageCfg> PackageCfgs { get; private set; } = new List<PackageCfg>();
        public Dictionary<int, int> GotShopDic { get; private set; } = new Dictionary<int, int>(); // 当前轮次已经购买过的商店列表
        public bool Seen { get; private set; } // 是否点开过活动任务界面
        private Dictionary<int, List<ActOptionalRewardEntity>> dicRewardEntities = new Dictionary<int, List<ActOptionalRewardEntity>>();

        protected override void ClearData()
        {
            base.ClearData();
            GotShopDic.Clear();
            PackageCfgs.Clear();
            dicRewardEntities.Clear();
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
            InitServerData(syncData.ActChoiceGiftMgr);
            DataCenter.AllActivityData.RegisterBaseActivityData(this);
        }

        protected override void OnDataChanged()
        {
            UpdateConfigs();
            if (actState != ActState.ActStarted)
                ResetData();
        }

        protected void UpdateConfigs()
        {
            if (PackageCfgs == null) 
                PackageCfgs = new List<PackageCfg>();
            else 
                PackageCfgs.Clear();

            var cfgList = ConfigCenter.PackageCfgColl.GetDataByRule((int)PackageRuleType.ActOptionalGift);
            if (cfgList == null)
            {
                RELog.LogError($"PackageCfg is null，rule = {(int)PackageRuleType.ActOptionalGift}");
                return;
            }
            for (int i = 0; i < cfgList.Count; i++)
            {
                var cfg = cfgList[i];
                if (cfg.ActivityId == ActId) 
                    PackageCfgs.Add(cfgList[i]);
            }
            PackageCfgs.Sort((a, b) => a.Id.CompareTo(b.Id));
        }

        protected override void OnActivityEnd()
        {
            ResetData();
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
            CheckRedPoint();
        }

        public ActOptionalRewardEntity GetEntity(int pkgId, int idx)
        {
            dicRewardEntities.TryGetValue(pkgId, out var list);
            if (list == null || idx >= list.Count) 
                return null;
            return list[idx];
        }

        public List<ActOptionalRewardEntity> GetEntities(int pkgId)
        {
            dicRewardEntities.TryGetValue(pkgId, out var list);
            return list ?? new List<ActOptionalRewardEntity>();
        }

        public List<ActOptionalRewardEntity> GetOptionalEntities(int pkgId)
        {
            dicRewardEntities.TryGetValue(pkgId, out var list);
            var tmpList = list ?? new List<ActOptionalRewardEntity>();
            var optionalList = tmpList.FindAll(e => e.IsOptional);
            return optionalList;
        }

        //private bool GetOpen()
        //{
        //    return CheckOpen();
        //}

        private void InitRewardEntities()
        {
            if (dicRewardEntities == null) 
                dicRewardEntities = new Dictionary<int, List<ActOptionalRewardEntity>>();
            else 
                dicRewardEntities.Clear();

            for (int i = 0; i < PackageCfgs.Count; i++)
            {
                var pkgCfg = PackageCfgs[i];
                var tmpList = new List<ActOptionalRewardEntity>();

                for (int j = 0; j < pkgCfg.Reward?.Count; j++)
                { 
                    var reward = pkgCfg.Reward[j];
                    var entity = new ActOptionalRewardEntity(pkgCfg, new List<Reward> { reward } , 0, false);
                    tmpList.Add(entity);
                }

                for (int j = 0; j < pkgCfg.OptionalReward?.Count; j++)
                {
                    var entity = new ActOptionalRewardEntity(pkgCfg, pkgCfg.OptionalReward[j], j, true);
                    tmpList.Add(entity);
                }

                dicRewardEntities.Add(pkgCfg.Id, tmpList);
            }
        }

        private void InitServerData(ActChoiceGiftMgr data)
        {
            GotShopDic.Clear();
            InitRewardEntities();
            if (data != null && data.Gifts != null)
            {
                foreach (var item in data.Gifts)
                {
                    int pkgId = item.Key;
                    int buyTimes = item.Value.BuyTimes;
                    GotShopDic.Add(pkgId, buyTimes);
                    SetEntityChoose(pkgId, item.Value.Choices);

                    var pkgCfg = ConfigCenter.PackageCfgColl.GetDataById(pkgId);
                    if (buyTimes >= pkgCfg.BuyLimit)
                    {
                        var entities = GetEntities(pkgId);
                        for (int i = 0; i < entities.Count; i++) entities[i].ChangeRewardType();
                    }
                }
            }
            CheckRedPoint();
        }

        private void SetEntityChoose(int pkgId, MapField<int, int> choices)
        {
            if (choices == null)
                return;
            dicRewardEntities.TryGetValue(pkgId, out var entities);
            if (entities == null) 
                return;
            foreach (var choice in choices)
            {
                int groupIdx = choice.Key;
                int chooseIdx = choice.Value;

                var entity = entities.Find(e => e.IsOptional && e.GroupIndex == groupIdx);
                if (entity != null) 
                    entity.SetChoosed(chooseIdx);
            }
        }

        private void CheckRedPoint()
        {
            if (!Open)
            {
                return;
            }

            if (Seen)
            {
                return;
            }

            bool canBuy = false;
            for (int i = 0; i < PackageCfgs.Count; i++)
            {
                var packageCfg = PackageCfgs[i];
                GotShopDic.TryGetValue(packageCfg.Id, out int buyTimes);
                if (buyTimes < packageCfg.BuyLimit)
                    canBuy = true;
                if (canBuy)
                    break;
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
            var pkgCfg = ConfigCenter.PackageCfgColl.GetDataById(packageCfgId);
            int buyTime = GotShopDic[packageCfgId];
            if (buyTime >= pkgCfg.BuyLimit)
            { 
                var entities = GetEntities(packageCfgId);
                for (int i = 0; i < entities.Count; i++) 
                    entities[i].ChangeRewardType();
            }

            CheckRedPoint();
        }

        private void ResetData()
        {
            GotShopDic.Clear();
            CheckRedPoint();
        }

        protected override void InitEventListener()
        {
            DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActChoiceGift, HandleRspSyncActChoiceGift);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectActChoiceGift, HandleRspSelectActChoiceGift);
            //DataEvent.CharacterEventContainer.AddListener(CharacterEventDataType.CharacterUpLevel, HandleCharacterUpLevel);
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActChoiceGift, HandleRspSyncActChoiceGift);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectActChoiceGift, HandleRspSelectActChoiceGift);
            //DataEvent.CharacterEventContainer.RemoveListener(CharacterEventDataType.CharacterUpLevel, HandleCharacterUpLevel);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        }

        private void HandleRspSyncActivity(IMessage message)
        {
            var data = message as RspSyncActivity;
            if (data.Status != 0)
            {
                return;
            }
            SetActivityData(data.All);
            CheckRedPoint();
        }

        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }
            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActOptionalGift)
            {
                DataUtils.AddReward(rewards);
                RecordShopBuyTime(packageCfg.Id);
            }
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

        private void HandleRspSyncActChoiceGift(IMessage message)
        {
            var data = message as RspSyncActChoiceGift;
            if (data.Status != 0)
            {
                return;
            }

            InitServerData(data.ActChoiceGiftMgr);
        }

        private void HandleRspSelectActChoiceGift(IMessage message)
        {
            var data = message as RspSelectActChoiceGift;
            if (data.Status != 0)
            {
                return;
            }

            SetEntityChoose(data.PkgId, data.Choices);
        }

        //private void HandleCharacterUpLevel()
        //{
        //    CharacterUpLevel();
        //}

        private void HandleCrossDay()
        {
            Seen = false;
            List<int> freePacageIds = new List<int>();
            foreach (var item in GotShopDic)
            {
                int packageCfgId = item.Key;
                var cfg = ConfigCenter.PackageCfgColl.GetDataById(packageCfgId);
                if (cfg.RechargeId == (int)ShopGoodsGetType.Free)
                {
                    freePacageIds.Add(packageCfgId);
                }
            }

            for (int i = 0; i < freePacageIds.Count; i++)
            {
                GotShopDic[freePacageIds[i]] = 0;
            }
        }
    }
}