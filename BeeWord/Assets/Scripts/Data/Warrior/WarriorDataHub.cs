using System.Collections.Generic;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;

public enum WarriorState
{
    State1 = 1, // 未符合条件(都不可领取)
    State2 = 2, // 普通已领取，vip未领取（vip已购买）
    State3 = 3, // 普通已领取，Vip未领取(vip未购买)
    State4 = 4, // 普通可领取，vip未领取(vip未购买)
    State5 = 5, // 普通可领取，vip未领取（vip已购买）
    State6 = 6, // 普通和vip都已领取
}

namespace Slot.Data
{
    public class WarriorEntity
    {
        public BattlePassType PassType { get; private set; }
        public RechargeActType RechargeType { get; private set; }
        public int PayId { get; private set; }
        public string PayStr { get; private set; }
        public bool IsBuy { get; private set; }
        public Dictionary<int, long> BaseGift { get; private set; }
        public Dictionary<int, long> VipGift { get; private set; }
        public Dictionary<int, BattlePassCfg> WarriorCfgDic { get; private set; }
        public bool IsGetAll { get; private set; }

        public WarriorEntity(BattlePassType passType, RechargeActType rechargeType)
        {
            PassType = passType;
            RechargeType = rechargeType;
            BaseGift = new Dictionary<int, long>();
            VipGift = new Dictionary<int, long>();
            WarriorCfgDic = new Dictionary<int, BattlePassCfg>();
        }

        public void InitCfgs()
        {
            WarriorCfgDic.Clear();
            List<BattlePassCfg> cfgs = new List<BattlePassCfg>();
            ConfigCenter.BattlePassCfgColl.GetDataItems(c => c.Type == (int)PassType, cfgs);
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                WarriorCfgDic.Add(cfg.Id, cfg);
            }

            var payList = ConfigCenter.RechargeCfgColl.DataItems;
            foreach (var item in payList)
            {
                if (item.ActType == (int)RechargeType)
                {
                    PayId = item.Id;
                    PayStr = item.PayId;
                    break;
                }
            }
        }

        public void SetData(bool isBuy, MapField<int, long> baseGift, MapField<int, long> vipGift)
        {
            IsBuy = isBuy;

            BaseGift.Clear();
            VipGift.Clear();
            foreach (var item in baseGift)
            {
                BaseGift.Add(item.Key, item.Value);
            }

            foreach (var item in vipGift)
            {
                VipGift.Add(item.Key, item.Value);
            }
        }

        public void CheckGetAll()
        {
            foreach (var item in WarriorCfgDic)
            {
                var state = GetState(item.Value.Id);
                if (state != WarriorState.State6)
                {
                    IsGetAll = false;
                    return;
                }
            }
            IsGetAll = true;
        }

        public void SetIsBuy(bool isBuy)
        {
            IsBuy = isBuy;
        }

        public void AddRewardedGift(MapField<int, int> giftDic)
        {
            foreach (var item in giftDic)
            {
                int key = item.Key;
                int value = item.Value;
                BaseGift.TryAdd(key, value);
                if (IsBuy)
                {
                    VipGift.TryAdd(key, value);
                }
            }
        }

        public WarriorState GetState(int cfgId)
        {
            bool gotNormalReward = BaseGift.ContainsKey(cfgId);
            bool gotVipReward = VipGift.ContainsKey(cfgId);

            if (gotNormalReward && gotVipReward) return WarriorState.State6;

            int conditionValue = WarriorCfgDic[cfgId].Level;
            if (PassType == BattlePassType.Level)
            {
                if (DataCenter.RoleData.RoleLv < conditionValue) return WarriorState.State1;
            }

            if (PassType == BattlePassType.Chapter)
            {
                if (DataCenter.AdventureData.PassLevel < conditionValue) return WarriorState.State1;
            }

            if (PassType == BattlePassType.Machine)
            {
                // int totalPassFloor = DataCenter.DungeonData.GetAllTowerTotalPassLayer();
                if (DataCenter.RoleData.SlotLv < conditionValue) return WarriorState.State1;
            }

            if (PassType == BattlePassType.Arena)
            {
                long totalChallengeCount = DataCenter.ArenaData.TotalChallenges;
                if (totalChallengeCount < conditionValue) return WarriorState.State1;
            }

            if (PassType == BattlePassType.Altar)
            {
                /*long curAltarLevel = DataCenter.NewEquipData.SubmarineLv;
                if (curAltarLevel < conditionValue) return WarriorState.State1;*/
            }

            if (PassType == BattlePassType.Shadow)
            {
                // long curAltarLevel = DataCenter.ActivityShadowData.Floor;
                // if (curAltarLevel <= conditionValue) return WarriorState.State1;
            }

            if (IsBuy)
            {
                if (gotNormalReward) return WarriorState.State2;
                return WarriorState.State5;
            }
            else
            {
                if (gotNormalReward) return WarriorState.State3;
                return WarriorState.State4;
            }
        }

    }

    public class WarriorDataHub : BaseData
    {
        private Dictionary<int, WarriorEntity> warriorEntityDic;
        public Dictionary<int, bool> warriorAllGet;

        protected override void InitData()
        {
            if (warriorEntityDic == null) warriorEntityDic = new Dictionary<int, WarriorEntity>();
            else warriorEntityDic.Clear();
            if (warriorAllGet == null) warriorAllGet = new Dictionary<int, bool>();
            else warriorAllGet.Clear();
        }

        protected override void ClearData()
        {
            base.ClearData();
            warriorEntityDic.Clear();
            warriorAllGet.Clear();
        }

        public override void HandleSync(RspSync syncData)
        {
            base.HandleSync(syncData);
            SetData(syncData.BattlePassMgr);
        }

        public override void AfterSync()
        {
            base.AfterSync();

            foreach (var item in warriorEntityDic)
            {
                item.Value.InitCfgs();
            }
            CheckWarriorGetAll();
            CheckRedPoint();
        }

        private void SetData(BattlePassMgr data)
        {
            var passPlayerLevelData = data.PassPlayerLevel;
            var passMainLevelData = data.PassMainLevel;
            var passForgingLevelData = data.PassForging;
            var passArenaData = data.PassSingleArenaLevel;
            // var passAltarData = data.PassForging;
            // var passShadowData = data.BattlePassShadow;

            if (passPlayerLevelData != null)
            {
                SetWarriorData(BattlePassType.Level, RechargeActType.LevelPass, passPlayerLevelData.IsBuy, passPlayerLevelData.BaseGift, passPlayerLevelData.VipGift);
            }

            if (passMainLevelData != null)
            {
                SetWarriorData(BattlePassType.Chapter, RechargeActType.ChapterPass, passMainLevelData.IsBuy, passMainLevelData.BaseGift, passMainLevelData.VipGift);
            }

            if (passForgingLevelData != null)
            {
                SetWarriorData(BattlePassType.Machine, RechargeActType.MachinePass, passForgingLevelData.IsBuy, passForgingLevelData.BaseGift, passForgingLevelData.VipGift);
            }

            if (passArenaData != null)
            {
                SetWarriorData(BattlePassType.Arena, RechargeActType.ArenaPass, passArenaData.IsBuy, passArenaData.BaseGift, passArenaData.VipGift);
            }

            // if (passAltarData != null)
            // {
            //     SetWarriorData(BattlePassType.Altar, RechargeActType.AltarPass, passAltarData.IsBuy, passAltarData.BaseGift, passAltarData.VipGift);
            // }
            //
            // if (passShadowData != null)
            // {
            //     SetWarriorData(BattlePassType.Shadow, RechargeActType.ShadowPass, passShadowData.IsBuy, passShadowData.BaseGift, passShadowData.VipGift);
            // }

        }

        private void SetWarriorData(BattlePassType typ, RechargeActType rechargeType, bool isBuy, MapField<int, long> baseGift, MapField<int, long> vipGift)
        {
            int k = (int)typ;
            bool haveData = warriorEntityDic.TryGetValue(k, out var entity);
            if (!haveData)
            {
                entity = new WarriorEntity(typ, rechargeType);
                warriorEntityDic.Add(k, entity);
            }
            entity.SetData(isBuy, baseGift, vipGift);
        }

        public WarriorEntity GetWarriorEntity(BattlePassType typ)
        {
            warriorEntityDic.TryGetValue((int)typ, out var entity);
            return entity;
        }

        public WarriorEntity GetWarriorEntity(RechargeActType typ)
        {
            foreach (var item in warriorEntityDic)
            {
                var entity = item.Value;
                if (item.Value.RechargeType == typ)
                {
                    return entity;
                }
            }
            return null;
        }

        //public void SetWarriorGetAll()
        //{
        //    warriorAllGet.Clear();
        //    foreach (var item in warriorEntityDic)
        //    {
        //        warriorAllGet.Add(item.Key, true);
        //    }
        //}

        private void CheckWarriorGetAll()
        {
            warriorAllGet.Clear();
            foreach (var item in warriorEntityDic)
            {
                item.Value.CheckGetAll();
                warriorAllGet.Add(item.Key, item.Value.IsGetAll);
            }
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.WarriorCheckRewardGet);
        }

        //是否所有通行证的奖励已领完
        public bool IsAllWarriorGetAll()
        {
            foreach (var item in warriorAllGet)
            {
                if (!item.Value)
                {
                    return false;
                }
            }
            return true;
        }

        private void CheckRedPoint()
        {
            CheckLevelPassRedPoint();
            CheckChapterPassRedPoint();
            CheckMachinePassRedPoint();
            CheckArenaPassRedPoint();
            // CheckAltarPassRedPoint();
            // CheckShadowPassRedPoint();
        }

        public BattlePassType GetFirstRedPointPassType()
        {
            if (IsHaveRedPoint(BattlePassType.Level)) return BattlePassType.Level;
            if (IsHaveRedPoint(BattlePassType.Chapter)) return BattlePassType.Chapter;
            if (IsHaveRedPoint(BattlePassType.Machine)) return BattlePassType.Machine;
            if (IsHaveRedPoint(BattlePassType.Arena)) return BattlePassType.Arena;

            return BattlePassType.None;
        }

        private bool IsHaveRedPoint(BattlePassType passType)
        {
            var warriorEntity = GetWarriorEntity(passType);
            if (warriorEntity != null)
            {
                foreach (var item in warriorEntity.WarriorCfgDic)
                {
                    var state = warriorEntity.GetState(item.Value.Id);
                    if (state == WarriorState.State2 || state == WarriorState.State4 || state == WarriorState.State5)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private void CheckLevelPassRedPoint()
        {
            bool haveRedPoint = IsHaveRedPoint(BattlePassType.Level);

            if (haveRedPoint)
            {
                // 添加主页、页签、按钮的红点
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.ShopPassLevelReward);
            }
            else
            {
                // 移除按钮红点
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ShopPassLevelReward);
            }
        }

        private void CheckChapterPassRedPoint()
        {
            bool haveRedPoint = IsHaveRedPoint(BattlePassType.Chapter);

            if (haveRedPoint)
            {
                // 添加主页、页签、按钮的红点
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.ShopPassChapterReward);
            }
            else
            {
                // 移除按钮红点
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ShopPassChapterReward);
            }
        }

        private void CheckMachinePassRedPoint()
        {
            bool haveRedPoint = IsHaveRedPoint(BattlePassType.Machine);

            if (haveRedPoint)
            {
                // 添加主页、页签、按钮的红点
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.ShopPassMachineReward);
            }
            else
            {
                // 移除按钮红点
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ShopPassMachineReward);
            }
        }

        private void CheckArenaPassRedPoint()
        {
            bool haveRedPoint = IsHaveRedPoint(BattlePassType.Arena);

            if (haveRedPoint)
            {
                // 添加主页、页签、按钮的红点
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.ShopPassArenaReward);
            }
            else
            {
                // 移除按钮红点
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ShopPassArenaReward);
            }
        }

        // private void CheckAltarPassRedPoint()
        // {
        //     bool haveRedPoint = false;
        //     var warriorEntity = GetWarriorEntity(BattlePassType.Altar);
        //     if (warriorEntity != null)
        //     {
        //         foreach (var item in warriorEntity.WarriorCfgDic)
        //         {
        //             var state = warriorEntity.GetState(item.Value.Id);
        //             if (state == WarriorState.State2 || state == WarriorState.State4 || state == WarriorState.State5)
        //             {
        //                 haveRedPoint = true;
        //                 break;
        //             }
        //         }
        //     }
        // }
        //
        // private void CheckShadowPassRedPoint()
        // {
        //     bool haveRedPoint = false;
        //     var warriorEntity = GetWarriorEntity(BattlePassType.Shadow);
        //     if (warriorEntity != null)
        //     {
        //         foreach (var item in warriorEntity.WarriorCfgDic)
        //         {
        //             var state = warriorEntity.GetState(item.Value.Id);
        //             if (state == WarriorState.State2 || state == WarriorState.State4 || state == WarriorState.State5)
        //             {
        //                 haveRedPoint = true;
        //                 break;
        //             }
        //         }
        //     }
        // }

        public void GetMainLevelRed()
        { 
            
        }

        protected override void InitEventListener()
        {
            DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattlePassSync, HandleBattlePassSync);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawBattlePassReward, HandleDrawBattlePassReward);
            // DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspKillRewardMainLevel, HandleRspKillRewardMainLevel);
            DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, HandlePlayerUp);
            DataEvent.EquipContainer.AddListener(EquipEventType.SlotUpgrade, HandleMachineUpgrade);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleSingleArena, HandleSettleSingleArena);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleSettleMainLevel);
            

        }

        protected override void RemoveEventListener()
        {
            DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattlePassSync, HandleBattlePassSync);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawBattlePassReward, HandleDrawBattlePassReward);
            // DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspKillRewardMainLevel, HandleRspKillRewardMainLevel);
            DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, HandlePlayerUp);
            DataEvent.EquipContainer.RemoveListener(EquipEventType.SlotUpgrade, HandleMachineUpgrade);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleSingleArena, HandleSettleSingleArena);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleSettleMainLevel);
            // DataEvent.AllActivityContainer.RemoveListener(AllActivityEventType.ShadowDataChange, HandleShadowFloorChange);

        }

        // private void HandleAltarUpgrade()
        // {
        //     CheckAltarPassRedPoint();
        // }
        //
        // private void HandleShadowFloorChange()
        // {
        //     CheckShadowPassRedPoint();
        // }
        

        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(id);
            if (DataUtils.IsNull(rechargeCfg))
            {
                return;
            }

            var actType = (RechargeActType)rechargeCfg.ActType;
            var warriorEntity = GetWarriorEntity(actType);
            if (warriorEntity != null)
            {
                warriorEntity.SetIsBuy(true);
                DataUtils.AddReward(rewards);
            }
            CheckRedPoint();
        }

        private void HandleBattlePassSync(IMessage message)
        {
            var data = message as RspBattlePassSync;
            if (data?.Status != 0)
            {
                return;
            }

            SetData(data.Data);
            CheckWarriorGetAll();
        }

        private void HandleDrawBattlePassReward(IMessage message)
        {
            var data = message as RspDrawBattlePassReward;
            if (data?.Status != 0)
            {
                return;
            }
            DataUtils.AddReward(data.Rewards);
            var passType = (BattlePassType)data.PassType;
            var warriorEntity = GetWarriorEntity(passType);
            warriorEntity?.AddRewardedGift(data.LvIds);
            CheckWarriorGetAll();
            CheckRedPoint();
        }

        private void HandlePlayerUp(int oldLv)
        {
            CheckLevelPassRedPoint();
        }
        private void HandleMachineUpgrade()
        {
            CheckMachinePassRedPoint();
        }

        private void HandleSettleSingleArena(IMessage message)
        {
            var data = message as RspSettleSingleArena;
            if (data.Status == 0)
            {
                CheckArenaPassRedPoint();
            }
        }
        private void HandleSettleMainLevel(IMessage message)
        {
            var data = message as RspSettleMainLevel;
            if (data.Status == 0)
            {
                CheckChapterPassRedPoint();
            }
        }
    }
}