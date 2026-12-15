
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using SP.Base;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Slot.Data
{
    public class FossilDataHub : BaseData
    {
        public int SummonLimitTimes => 1;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.fossil_summon_limit_times).Value; // 每日召唤上限
        public int SummonFreeAdLimitTimes => 1;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.fossil_summon_ad_times).Value; // 每日广告召唤上限
        public int SummonGuaranteedTimes => 1;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.fossil_summon_guaranteed_times).Value; // 化石召唤X次必定获得保底
        public int SummonDailyFreeMaxTimes => 1;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.fossil_summon_free_times).Value; // 每日最大免费召唤次数
        public Dictionary<int, FossilEntity> FossilEntities => fossilEntities;
        public int GachaFloors { get; private set; } // 保底次数
        public int FreeGachaTimes { get; private set; } // 免费抽取次数
        public int DailyGachaTimes { get; private set; } // 每日抽卡的累计次数
        public int DailyFreeGachaTimes { get; private set; } // 每日免费抽卡次数

        private Dictionary<int, FossilEntity> fossilEntities; // k-化石id


        //protected override void InitData()
        //{
        //    if (fossilEntities == null) fossilEntities = new Dictionary<int, FossilEntity>();
        //    else fossilEntities.Clear();
        //}

        public override void HandleSync(RspSync syncData)
        {
            var data = syncData.FossilMgr;
            SetMgrData(data);
        }

        private void SetMgrData(FossilMgr data)
        {
            fossilEntities.Clear();
            InitFossils();
            if (DataUtils.IsNull(data)) return;

            GachaFloors = data.GachaFloors;
            FreeGachaTimes = data.FreeGachaTimes;
            DailyGachaTimes = data.DailyGachaTimes;
            DailyFreeGachaTimes = data.DailyFreeGachaTimes;

            var fossils = data.Fossils;
            foreach (var item in fossils)
            {
                int fossilId = item.Key;
                fossilEntities.TryGetValue(fossilId, out var entity);
                entity.SetData(item.Value);
            }

            CheckCultivateRedPoint();
            CheckSummonFreeRedPoint();
            CheckSummonTenRedPoint();
        }

        private void InitFossils()
        {
            var cfgs = ConfigCenter.FossilCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                int fossilId = cfg.Id;
                fossilEntities.TryGetValue(fossilId, out var entity);
                if (entity == null)
                {
                    entity = new FossilEntity(cfg);
                } 
                fossilEntities.Add(fossilId, entity);
            }
        }

        public int GetMaxStar()
        {
            int maxStar = 0;
            foreach (var item in fossilEntities)
            {
                var fossil = item.Value;
                if (!fossil.IsUnLock) continue;
                int star = fossil.Star;
                if(star > maxStar) maxStar = star;
            }
            return maxStar;
        }

        public FossilEntity GetFossil(int fossilId)
        {
            fossilEntities.TryGetValue(fossilId, out FossilEntity entity);
            return entity;
        }

        public List<FossilEntity> GetFossilsByQlt(int qlt)
        {
            List<FossilEntity> tmps = new List<FossilEntity>();
            foreach (var item in fossilEntities)
            {
                var entity = item.Value;
                if (entity.FossilCfg.Qlt == qlt)
                {
                    tmps.Add(entity);
                }
            }

            return tmps;
        }

        public void AddFossil(FossilPer info)
        {
            int fossilId = info.Id;
            var fossil = GetFossil(fossilId);
            fossil?.SetData(info);
        }

        public Dictionary<int, List<FossilEntity>> GetFossilBooks()
        {
            var datas = new Dictionary<int, List<FossilEntity>>();
            return datas;
        }

        public int GetRemainAdTime()
        {
            int time = SummonFreeAdLimitTimes - FreeGachaTimes;
            if(time < 0) time = 0;
            return time;
        }

        public int GetDailyRemainTime()
        {
            int time = SummonLimitTimes - DailyGachaTimes;
            if (time < 0) time = 0;
            return time;
        }

        public int GetDailyRemainFreeGachaTimes()
        {
            int time = SummonDailyFreeMaxTimes - DailyFreeGachaTimes;
            if (time < 0) time = 0;
            return time;
        }

        public int GetDailyFreeGachaTimes()
        {
            return DailyFreeGachaTimes;
        }

        public Dictionary<int, long> GetAddAttrs()
        {
            Dictionary<int, long> dic = new Dictionary<int, long>();

            foreach (var item in fossilEntities)
            {
                var entity = item.Value;
                if (!entity.IsUnLock) continue;
                int star = entity.Star;
                int level = entity.Level;

                var cfg = entity.FossilCfg;
                var baseAttr1 = cfg.BaseAtt1[star - 1];
                var baseAttr2 = cfg.BaseAtt2[star - 1];

                AddAttr(baseAttr1.Id, baseAttr1.Count, dic);
                AddAttr(baseAttr2.Id, baseAttr2.Count, dic);
                var extraAttrDic = entity.GetExtraAttr();
                foreach (var attr in extraAttrDic)
                {
                    int id = attr.Key;
                    long value = attr.Value;
                    AddAttr(id, value, dic);
                }
            }

            AddBookAttrs(dic);

            return dic;
        }


        public void AddBookAttrs(Dictionary<int, long> dic)
        {
            var cfgs = ConfigCenter.FossilBookCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            { 
                var cfg = cfgs[i];
                var fossilIds = cfg.FossilId;

                bool isActive = true;
                int minStar = 0;
                for (int j = 0; j < fossilIds.Count; j++)
                { 
                    int fossilId = fossilIds[j];
                    var entity = GetFossil(fossilId);
                    if (entity.IsUnLock)
                    {
                        int star = entity.Star;
                        if (minStar == 0 || star < minStar) minStar = star;
                    }
                    else
                    {
                        isActive = false;
                        break;
                    }
                }

                int attrId = cfg.AttributeValue[0];
                int totalAttrValue = 0;

                if (!isActive) minStar = 0;
                for (int j = 0; j < cfg.EqualLevel.Count; j++)
                {
                    int star = cfg.EqualLevel[j];
                    if (minStar >= star)
                    { 
                        int attrValue = cfg.Attributes[0][j];
                        totalAttrValue += attrValue;
                    }
                }

                if (totalAttrValue > 0)
                {
                    AddAttr(attrId, totalAttrValue, dic);
                }
            }
        }


        private void AddAttr(int attrId, long attrValue, Dictionary<int, long> originDic)
        {
            if (originDic.ContainsKey(attrId))
            {
                originDic[attrId] += attrValue;
            }
            else
            {
                originDic.Add(attrId, attrValue);
            }
        }


        public void CheckCultivateRedPoint()
        {
            bool isOpen = true;//DataUtils.CheckModuleIsOpen((int)FunctionType.Fossil);
            if (!isOpen)
            {
                return;
            }

            bool canCultivate = false;
            foreach (var item in fossilEntities)
            {
                var fossil = item.Value;
                long ownShadow = DataCenter.BagData.GetItemNum(fossil.FossilCfg.ItemId);
                if (fossil.IsUnLock)
                {
                    if (!fossil.IsMaxLevel)
                    {
                        int level = fossil.Level;
                        int levelUpNeedCost = fossil.GetUpLevelCost(level);
                        long ownItem = DataCenter.BagData.GetItemNum(ItemConst.FossilLevelUpID);
                        if (ownItem >= levelUpNeedCost)
                        {
                            canCultivate = true;
                            break;
                        }
                    }

                    if (!fossil.IsMaxStar)
                    {
                        int star = fossil.Star;
                        int levelStarNeedCost = fossil.GetUpStarCostShadow(star);
                        if (ownShadow >= levelStarNeedCost)
                        {
                            canCultivate = true;
                            break;
                        }
                    }
                }
                else
                {
                    int combineNeedShadow = fossil.GetCombineCostShadow();
                    if (ownShadow >= combineNeedShadow)
                    {
                        canCultivate = true;
                        break;
                    }
                }
            }
        }

        public void CheckSummonFreeRedPoint()
        {
            bool isOpen = true;//DataUtils.CheckModuleIsOpen((int)FunctionType.Fossil);
            if (!isOpen)
            {
                return;
            }
        }

        public void CheckSummonTenRedPoint()
        {
            bool isOpen = true;//DataUtils.CheckModuleIsOpen((int)FunctionType.Fossil);
            if (!isOpen)
            {
                return;
            }
        }


        //protected override void InitEventListener()
        //{
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossyDay);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUnlock, HandleRspFossilUnlock);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUpLv, HandleRspFossilUpLv);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilUpStar, HandleRspFossilUpStar);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilGaCha, HandleRspFossilGaCha);
        //    DataEvent.FossilTaskContainer.AddListener<FossilTaskType, int>(FossilEventType.DoTask, HandleDoTask);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossyDay);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUnlock, HandleRspFossilUnlock);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUpLv, HandleRspFossilUpLv);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilUpStar, HandleRspFossilUpStar);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilGaCha, HandleRspFossilGaCha);
        //    DataEvent.FossilTaskContainer.RemoveListener<FossilTaskType, int>(FossilEventType.DoTask, HandleDoTask);
        //}

        private void HandleCrossyDay()
        {
            DailyGachaTimes = 0;
            FreeGachaTimes = 0;
            DailyFreeGachaTimes = 0;
            CheckSummonFreeRedPoint();
            CheckSummonTenRedPoint();
        }

        private void HandleRspFossilUnlock(IMessage message)
        {
            var data = message as RspFossilUnlock;
            if (data.Status != 0) return;
            int fossilId = data.Id;
            AddFossil(data.Fossil);

            var fossil = GetFossil(fossilId);
            int costShadow = fossil.GetCombineCostShadow();
            DataCenter.BagData.ReduceItem(fossilId, costShadow);
            CheckCultivateRedPoint();
            DataCenter.RoleData.SendSyncCampDigest();
            DataEvent.BattleContainer.TriggerEvent(BattleHubEventType.SyncCollecAttr);
            DataEvent.GiftLimitContainer.TriggerEvent(GiftEventType.GiftLimit, GiftDataHub.GiftLimitType.FossilUpStar, fossil.Star);
        }

        private void HandleRspFossilUpLv(IMessage message)
        {
            var data = message as RspFossilUpLv;
            if (data.Status != 0) return;

            int fossilId = data.Id;
            var fossil = GetFossil(fossilId);
            fossil?.SetLevel(data.NowLv);

            int cost = fossil.GetUpLevelCost(data.NowLv - 1);
            DataCenter.BagData.ReduceItem(ItemConst.FossilLevelUpID, cost);
            CheckCultivateRedPoint();
            DataCenter.RoleData.SendSyncCampDigest();
            DataEvent.BattleContainer.TriggerEvent(BattleHubEventType.SyncCollecAttr);
        }

        private void HandleRspFossilUpStar(IMessage message)
        {
            var data = message as RspFossilUpStar;
            if (data.Status != 0) return;

            int fossilId = data.Id;
            var fossil = GetFossil(fossilId);
            if (fossil == null)
            {
                RELog.LogError($"升星(RspFossilUpStar)收到的化石数据为空, fossilId = {data.Id}");
            }

            fossil?.SetStar(data.NowStar);
            int cost = fossil.GetUpStarCostShadow(data.NowStar - 1);
            DataCenter.BagData.ReduceItem(fossilId, cost);
            CheckCultivateRedPoint();
            DataCenter.RoleData.SendSyncCampDigest();
            DataEvent.BattleContainer.TriggerEvent(BattleHubEventType.SyncCollecAttr);
            DataEvent.GiftLimitContainer.TriggerEvent(GiftEventType.GiftLimit, GiftDataHub.GiftLimitType.FossilUpStar, data.NowStar);
        }

        private void HandleRspFossilGaCha(IMessage message)
        {
            var data = message as RspFossilGaCha;
            if (data.Status != 0) return;

            DataUtils.AddReward(data.Rewards);
            GachaFloors = data.GachaFloors;
            FreeGachaTimes = data.FreeGachaTimes;
            DailyGachaTimes = data.DailyGachaTimes;
            DailyFreeGachaTimes = data.DailyFreeGachaTimes;

            if (data.Typ == (int)SummonType.SummonOne)
            {
                DataCenter.BagData.ReduceItem(ItemConst.FossilSummonID, 1);
            }
            else if (data.Typ == (int)SummonType.SummonTen)
            {
                DataCenter.BagData.ReduceItem(ItemConst.FossilSummonID, 10);
            }

            CheckCultivateRedPoint();
            CheckSummonFreeRedPoint();
            CheckSummonTenRedPoint();
        }

        private void HandleDoTask(FossilTaskType type, int num)
        {
            bool updateData = false;

            foreach (var item in fossilEntities)
            {
                var fossil = item.Value;
                if (fossil.IsUnLock)
                { 
                    bool update = fossil.UpadateTask(type, num);
                    if (!updateData)
                    {
                        updateData = update;
                    }
                }
            }

            if (updateData)
            {
                // 任务数据更新
                DataEvent.FossilTaskContainer.TriggerEvent(FossilEventType.TaskNumRefresh);
            }
        }

    }
}