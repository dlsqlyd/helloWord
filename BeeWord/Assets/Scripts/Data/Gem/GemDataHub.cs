using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using UnityEngine;

namespace Slot.Data
{
    public class GemDataHub : BaseData
    {
        public List<GemDataEntity> GemDataList { get; private set; } // 宝石数据list

        public const int GEM_SLOT_INDEX = 3; //  宝石槽位总数

        public int HopeGemCfgId { get; private set; }              //心愿宝石ID
        public int MaxDailyTotalRefreshTimes { get; private set; }   //每日召唤最大次数 
        public int DailyTotalRefreshTimes { get; private set; }      //每日召唤次数
        public int DailyFreeRefreshTimes { get; private set; }   //免费抽取次数
        public int MaxFreeRefreshTimes { get; private set; }    //最大免费抽取次数
        public IDictionary<int, RefreshGemPer> ReRefreshGems;

        private int freshCostId;
        private int freshCostNum;

        private Dictionary<int, GemAmuletEntity> gemAmuletEntityDic;

        //protected override void InitData()
        //{
        //    base.InitData();
        //    GemDataList = new List<GemDataEntity>();

        //    freshCostId = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.gem_refresh_cost).Value;
        //    freshCostNum = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.gem_refresh_cost_num).Value;
        //    MaxDailyTotalRefreshTimes = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.gem_refresh_limit).Value;
        //    MaxFreeRefreshTimes = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.gem_refresh_ad_time).Value;

        //    if (gemAmuletEntityDic == null) gemAmuletEntityDic = new Dictionary<int, GemAmuletEntity>();
        //    else gemAmuletEntityDic.Clear();
        //}

        public override void HandleSync(RspSync syncData)
        {
            if (syncData.GemMgr == null)
                return;

            GemDataList.Clear();

            foreach (var gemItem in syncData.GemMgr.Gems.Values)
            {
                var gemData = new GemDataEntity(gemItem.Id, gemItem.Count, gemItem.Lv, gemItem.Slot);
                GemDataList.Add(gemData);
            }
            ReRefreshGems = syncData.GemMgr.RefreshGem;
            DailyFreeRefreshTimes = syncData.GemMgr.DailyFreeRefresh;
            DailyTotalRefreshTimes = syncData.GemMgr.DailyTotalRefresh;
            HopeGemCfgId = syncData.GemMgr.HopeGemCfgId;

            var gemAmulets = syncData.GemMgr.GemAmulet;
            InitGemAmuletDatas(gemAmulets);

            CheckRedPoint();
            CheckGemTabCanEquip();
        }

        //protected override void InitEventListener()
        //{
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossyDay);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemLevelUp, HandleGemLevelUp);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemWear, HandleGemEquip);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemRemove, HandleGemTakeOff);
        //    DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemChange); 
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemChoice, HandleGemChoice);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemRefresh, HandleGemRefresh);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemGaCha, HandleGemGacha);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletUnlock, HandleRspGemAmuletUnlock);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletLvUp, HandleRspGemAmuletLvUp);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletStageUp, HandleRspGemAmuletStageUp);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGemAmuletWear, HandleRspGemAmuletWear);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossyDay);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemLevelUp, HandleGemLevelUp);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemWear, HandleGemEquip);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemRemove, HandleGemTakeOff);
        //    DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemChange);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemChoice, HandleGemChoice);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemRefresh, HandleGemRefresh);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemGaCha, HandleGemGacha);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletUnlock, HandleRspGemAmuletUnlock);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletLvUp, HandleRspGemAmuletLvUp);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletStageUp, HandleRspGemAmuletStageUp);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGemAmuletWear, HandleRspGemAmuletWear);
        //}

        private void HandleCrossyDay()
        {
            DailyTotalRefreshTimes = 0;
            DailyFreeRefreshTimes = 0;
            CheckSummonRedPoint();
        }

        private void HandleGemGacha(IMessage message)
        {
            var data = message as RspGemGaCha;
            if (data?.Status != 0)
                return;
            ReRefreshGems = data.RefreshGem;

            DataUtils.AddReward(data.Rewards);

            var summonCfg = ConfigCenter.GemSummonCfgColl.GetDataById(data.SummonId);
            Consume consume = summonCfg.Cost[0];
            DataCenter.BagData.ReduceItem(consume.Id, consume.Count);

            CheckSummonRedPoint();

            //DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.SummonPetTimesTask, 1);
            //DataEvent.ActivityAgencyTaskContainer.TriggerEvent(ActivityAgencyEventType.DoTask, ActivityAgencyTaskType.SummonPetTimesTask, 1);
        }

        private void HandleGemRefresh(IMessage message)
        {
            var data = message as RspGemRefresh;
            if (data?.Status != 0)
                return;
            //扣除道具
            if (data.Typ == 2)
                DataCenter.BagData.ReduceItem(freshCostId, freshCostNum);

            ReRefreshGems = data.RefreshGem;
            DailyFreeRefreshTimes = data.DailyFreeRefresh;
            DailyTotalRefreshTimes = data.DailyTotalRefresh;

            CheckSummonRedPoint();
        }

        private void HandleGemChoice(IMessage message)
        {
            var data = message as RspGemChoice;
            if (data?.Status != 0)
                return;
            HopeGemCfgId = data.GemCfgId;
        }

        private void HandleGemLevelUp(IMessage message)
        {
            var data = message as RspGemLevelUp;
            if (data?.Status != 0)
                return;
            DataCenter.RoleData.SendSyncCampDigest();
            var gemData = GetGemDataWithId(data.Gem.Id);
            if (gemData != null)
            {
                //DataCenter.BagData.ReduceItem(gemData.ItemCost.Id, gemData.ItemCost.Count);
                gemData.SetCount(data.Gem.Count);
                gemData.SetLevel(data.Gem.Lv);

                CheckLevelUpRedPoint();
                DataEvent.GemContainer.TriggerEvent(GemEventType.GemLevelUp, gemData.Id);
            }
            RefreshAmuletRedPoint();
            DataEvent.BattleContainer.TriggerEvent(BattleHubEventType.SyncCollecAttr);
            DataEvent.GiftLimitContainer.TriggerEvent(GiftEventType.GiftLimit, GiftDataHub.GiftLimitType.GemUP, data.Gem.Lv);
        }

        private void HandleGemEquip(IMessage message)
        {
            var data = message as RspGemWear;
            if (data?.Status != 0)
                return;
            DataCenter.RoleData.SendSyncCampDigest();
            var oldGemData = GetGemDataWithId(data.OldGemId);
            if (oldGemData != null)
            {
                oldGemData.SetSlot(-1);
                DataEvent.GemContainer.TriggerEvent(GemEventType.GemTakeOff, oldGemData.Id);
            }

            var gemData = GetGemDataWithId(data.GemId);
            if (gemData != null)
            {
                gemData.SetSlot(data.Slot);
                DataEvent.GemContainer.TriggerEvent(GemEventType.GemEquip, gemData.Id);
            }

            CheckLevelUpRedPoint();
            CheckGemTabCanEquip();
            DataEvent.BattleContainer.TriggerEvent(BattleHubEventType.SyncCollecAttr);
        }

        private void HandleGemTakeOff(IMessage message)
        {
            var data = message as RspGemRemove;
            if (data?.Status != 0)
                return;
            DataCenter.RoleData.SendSyncCampDigest();
            var gemData = GetGemDataWithId(data.GemId);
            if (gemData != null)
            {
                gemData.SetSlot(-1);
                DataEvent.GemContainer.TriggerEvent(GemEventType.GemTakeOff, gemData.Id);
            }

            CheckLevelUpRedPoint();
            CheckGemTabCanEquip();
            DataEvent.BattleContainer.TriggerEvent(BattleHubEventType.SyncCollecAttr);
        }

        private void HandleItemChange(int itemId)
        {
            if (itemId == ItemConst.GemAmuletUpLevelID || itemId == ItemConst.GemAmuletUpStageID)
            {
                RefreshAmuletRedPoint();
            }
        }

        private void HandleRspGemAmuletUnlock(IMessage message)
        {
            var data = message as RspGemAmuletUnlock;
            if (data.Status != 0) return;
            RefreshGemAmuletData(data.AmuletInfo);
            DataCenter.RoleData.SendSyncCampDigest();
        }

        private void HandleRspGemAmuletLvUp(IMessage message)
        {
            var data = message as RspGemAmuletLvUp;
            if (data.Status != 0) return;

            var entity = GetAmuletEntity(data.AmuletInfo.Id);
            if (entity != null)
            {
                int cost = entity.GetUpLevelCost();
                DataCenter.BagData.ReduceItem(ItemConst.GemAmuletUpLevelID, cost);
                entity.SetData(data.AmuletInfo);
                RefreshAmuletRedPoint();
                DataCenter.RoleData.SendSyncCampDigest();
            }
        }

        private void HandleRspGemAmuletStageUp(IMessage message)
        {
            var data = message as RspGemAmuletStageUp;
            if (data.Status != 0) return;

            var entity = GetAmuletEntity(data.AmuletInfo.Id);
            if (entity != null)
            {
                int cost = entity.GetTireUpCost();
                DataCenter.BagData.ReduceItem(ItemConst.GemAmuletUpStageID, cost);
                entity.SetData(data.AmuletInfo);
                RefreshAmuletRedPoint();
                DataCenter.RoleData.SendSyncCampDigest();
            }
        }

        private void HandleRspGemAmuletWear(IMessage message)
        {
            var data = message as RspGemAmuletWear;
            if (data.Status != 0) return;

            var entity = GetAmuletEntity(data.AmuletInfo.Id);
            if (entity == null) return;

            var otherWears = GetWearedAmulet(entity.GemType);
            if (otherWears != null)
            {
                otherWears.ResetWear();
            }

            entity.SetData(data.AmuletInfo);
            RefreshAmuletRedPoint();
            DataCenter.RoleData.SendSyncCampDigest();
        }

        public void AddEntity(int id, int count)
        {
            var gemData = GetGemDataWithId(id);
            if (gemData == null)
            {
                //如果是新的需要减少一个。
                int realCount = Mathf.Max(0, count - 1);
                gemData = new GemDataEntity(id, realCount, 1, -1);
                GemDataList.Add(gemData);
            }
            else
            {
                gemData.SetCount(gemData.Count + count);
            }

            CheckLevelUpRedPoint();
            CheckGemTabCanEquip();
            DataEvent.GemContainer.TriggerEvent(GemEventType.GemCountChange, gemData.Id);
        }

        public GemDataEntity GetGemDataWithId(int id)
        {
            if (GemDataList == null)
                return null;

            for (int i = 0; i < GemDataList.Count; i++)
            {
                if (GemDataList[i].Id == id)
                    return GemDataList[i];
            }

            return null;
        }

        public GemDataEntity GetGemDataWithSlot(GemType gemType, int slot)
        {
            if (GemDataList == null)
                return null;
            if (slot == -1)
                return null;

            for (int i = 0; i < GemDataList.Count; i++)
            {
                if (GemDataList[i].GType == gemType && GemDataList[i].Slot == slot)
                    return GemDataList[i];
            }

            return null;
        }

        public List<GemDataEntity> GetGemListWithType(GemType gemType)
        {
            if (GemDataList == null)
                return null;

            var tempList = new List<GemDataEntity>();
            for (int i = 0; i < GemDataList.Count; i++)
            {
                if (GemDataList[i].GType == gemType && GemDataList[i].Slot == -1)
                    tempList.Add(GemDataList[i]);
            }

            return tempList;
        }

        public List<GemDataEntity> GetEquipGemList(GemType gemType)
        {
            if (GemDataList == null)
                return null;

            var tempList = new List<GemDataEntity>();
            for (int i = 0; i < GemDataList.Count; i++)
            {
                if (GemDataList[i].GType == gemType && GemDataList[i].Slot > 0)
                {
                    tempList.Add(GemDataList[i]);
                }
            }

            return tempList;
        }

        public List<GemDataEntity> GetAllEquipGem()
        {
            if (GemDataList == null)
                return null;

            var tempList = new List<GemDataEntity>();
            for (int i = 0; i < GemDataList.Count; i++)
            {
                if (GemDataList[i].Slot > 0)
                    tempList.Add(GemDataList[i]);
            }

            return tempList;
        }

        public int GetDailyGachaRemainTimes()
        {
            return Mathf.Max(0, MaxDailyTotalRefreshTimes - DailyTotalRefreshTimes);
        }

        //广告刷新次数
        public int GetAdGachaRemainTimes()
        {
            return Mathf.Max(0, MaxFreeRefreshTimes - DailyFreeRefreshTimes);
        }

        public void CheckRedPoint()
        {
            CheckLevelUpRedPoint();
            CheckSummonRedPoint();
        }

        public void CheckSummonRedPoint()
        {
            if (GemDataList == null)
                return;
            bool isUnlock = true;//DataUtils.CheckModuleIsOpen((int)FunctionType.Gemstone);
            if (!isUnlock)
                return;
        }

        public Dictionary<int, long> GetBattleAttrs()
        {
            Dictionary<int, long> tmpAttrs = new Dictionary<int, long>();

            var gems = GetAllEquipGem();

            for (int i = 0; i < gems.Count; i++)
            {
                GemDataEntity dataEntity = gems[i];

                int attrId1 = dataEntity.AttrId1;
                int attrId2 = dataEntity.AttrId2;
                long attrValue1 = dataEntity.AttrValue1;
                long attrValue2 = dataEntity.AttrValue2;

                if (tmpAttrs.ContainsKey(attrId1))
                {
                    tmpAttrs[attrId1] += attrValue1;
                }
                else
                {
                    tmpAttrs[attrId1] = attrValue1;
                }

                if (tmpAttrs.ContainsKey(attrId2))
                {
                    tmpAttrs[attrId2] += attrValue2;
                }
                else
                {
                    tmpAttrs[attrId2] = attrValue2;
                }
            }


            foreach (var amuletItem in gemAmuletEntityDic)
            {
                var amulet = amuletItem.Value;
                if (amulet.IsUnLock)
                {
                    int attrId = amulet.Cfg.Attribute;
                    long attrValue = amulet.GetAttrvalue(amulet.Level);

                    if (tmpAttrs.ContainsKey(attrId))
                    {
                        tmpAttrs[attrId] += attrValue;
                    }
                    else
                    {
                        tmpAttrs[attrId] = attrValue;
                    }
                }
            }

            return tmpAttrs;
        }

        public void CheckLevelUpRedPoint()
        {

        /*    if (GemDataList == null)
                return;
            FunctionOpenCfg cfg = ConfigCenter.FunctionOpenCfgColl.GetDataById((int)FunctionType.Gemstone);
            if (DataCenter.RoleData.RoleLv < cfg.Level)
                return;

            bool findFlag = false;
            HashSet<GemType> gemTypeDic = new HashSet<GemType>();
            for (int i = 0; i < GemDataList.Count; i++)
            {
                //var ownNum = DataCenter.BagData.GetItemNum(GemDataList[i].ItemCost.Id);
                if (GemDataList[i].Count >= GemDataList[i].CostNum && GemDataList[i].Level < GemDataList[i].MaxLevel)
                {
                    findFlag = true;
                    if (GemDataList[i].Slot == -1 && !gemTypeDic.Contains(GemDataList[i].GType))
                        gemTypeDic.Add(GemDataList[i].GType);
                }
            }*/

        }

        public void CheckGemTabCanEquip()
        {
         /*   if (GemDataList == null)
                return;
            FunctionOpenCfg cfg = ConfigCenter.FunctionOpenCfgColl.GetDataById((int)FunctionType.Gemstone); 
            if(DataCenter.RoleData.RoleLv < cfg.Level)
                return;

            bool isUnlock = DataUtils.CheckModuleIsOpen((int)FunctionType.Gemstone);*/
        }

        //获取宝石最大等级
        public int GetGemMaxLv()
        {
            int lv = 0;
            foreach(GemDataEntity gemData in GemDataList)
            {
                if(gemData.Level > lv)
                    lv = gemData.Level;
            }
            return lv;
        }

        //判断这个宝物是否召唤
        public bool IsSummonGem(int index)
        {
            if (ReRefreshGems == null || ReRefreshGems.Count == 0)
                return false;
            RefreshGemPer refreshGem = ReRefreshGems[index];
            return refreshGem.GachaAt > 0;
        }

        public int GetTotalLevel(GemType gemType)
        {
            int totalLevel = 0;
            foreach (GemDataEntity gemData in GemDataList)
            {
                if (gemData.GType == gemType)
                {
                    totalLevel += gemData.Level;
                }
            }
            return totalLevel;
        }

        private void InitGemAmuletDatas(Google.Protobuf.Collections.MapField<int, GemAmulet> datas)
        {
            gemAmuletEntityDic.Clear();
            var cfgs = ConfigCenter.GemAmuletCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                var entity = new GemAmuletEntity(cfg);
                int id = cfg.Id;
                datas.TryGetValue(id, out var data);
                entity.SetData(data);
                gemAmuletEntityDic.Add(id, entity);
            }

            RefreshAmuletRedPoint();
        }

        public GemAmuletEntity GetAmuletEntity(int id)
        {
            gemAmuletEntityDic.TryGetValue(id, out var amuletEntity);
            return amuletEntity;
        }

        public Dictionary<int, GemAmuletEntity> GetGemAmuletDic()
        {
            return gemAmuletEntityDic;
        }

        public List<GemAmuletEntity> GetAllWearedAmulet()
        {
            List<GemAmuletEntity> tmpList = new List<GemAmuletEntity>();
            foreach (var item in gemAmuletEntityDic)
            {
                if (item.Value.IsWear)
                {
                    tmpList.Add(item.Value);
                }
            }
            return tmpList;
        }

        // 宝石类型是否已经装备上护符
        public GemAmuletEntity GetWearedAmulet(GemType gemType)
        {
            GemAmuletEntity wearEntity = null;
            foreach (var item in gemAmuletEntityDic)
            {
                if (item.Value.IsWear && item.Value.GemType == gemType)
                {
                    wearEntity = item.Value;
                    break;
                }
            }

            return wearEntity;
        }


        // 设置护符数据
        private void RefreshGemAmuletData(GemAmulet data)
        {
            if (data == null) return;

            var entity = GetAmuletEntity(data.Id);
            entity?.SetData(data);

            RefreshAmuletRedPoint();
        }

        private void RefreshAmuletRedPoint()
        {
          /*  bool isOpen = DataUtils.CheckModuleIsOpen((int)FunctionType.Gemstone);
            if (!isOpen)
            {
                return;
            }

            bool showRedPoint = false;
            long ownStageNum = DataCenter.BagData.GetItemNum(ItemConst.GemAmuletUpStageID);
            long ownLevelNum = DataCenter.BagData.GetItemNum(ItemConst.GemAmuletUpLevelID);

            foreach (var item in gemAmuletEntityDic)
            {
                var entity = item.Value;

                bool haveRedPoint = GetGemAmuletHaveRedPoint(entity, ownStageNum, ownLevelNum);
                if (haveRedPoint)
                {
                    showRedPoint = true;
                    break;
                }
            }*/
        }

        public bool GetGemAmuletHaveRedPoint(GemAmuletEntity entity, long ownStageNum, long ownLevelNum)
        {
            bool isUnLock = entity.IsUnLock;
            if (!isUnLock)
            {
                bool isCanUnLock = entity.CheckCanUnLock();
                return isCanUnLock;
            }

            bool isCanStage = entity.IsCanStage();
            if (isCanStage)
            {
                if (entity.IsMaxStage) return false;

                int cost = entity.GetTireUpCost();
                return ownStageNum >= cost;
            }
            else
            {
                if (entity.IsMaxLevel) return false;
                int cost = entity.GetUpLevelCost();
                return ownLevelNum >= cost;
            }
        }
    }
}