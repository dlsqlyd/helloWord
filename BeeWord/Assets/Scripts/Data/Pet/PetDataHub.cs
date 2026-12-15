using System;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;
using SP.Base;
using UnityEngine;

namespace Slot.Data
{ 
    //召唤
    public enum SummonGachaId
    { 
        Normal = 101, 
        Advance = 201,
    }

    public enum SummonGachaType
    { 
        Normal = 1,
        Advance = 2,
    }
    public class PetDataHub : BaseData
    {    
        private readonly Dictionary<int, PetEntity> _petMap = new();        /// key：随从配置id
        private readonly Dictionary<int, int> _petBattleMap = new();        /// key：槽位id    value：宠物id
        public int AdvanceGuaranteeTimes { get; private set; }              //刷新多少次之后必出
        private int _advanceFloors;             //保底次数
        public int AdvanceGachaMaxTimes { get; private set; }   //高级召唤最大次数 
        public int AdvanceGachaTimes { get; private set; }      //高级召唤次数
        public int FreeRefreshTimes { get; private set; }   //免费抽取次数
        public int MaxFreeRefreshTimes { get; private set; }    //最大免费抽取次数
        public IDictionary<int,RefreshPetPer> ReRefreshPets;
        public int MaxLv { get; private set; }                 //最大等级
        public Dictionary<int,int> PetAttrChange = new Dictionary<int, int>(); //缓存升星时候的天赋改变0,提升，1是新的
        private Dictionary<int, PetBookEntity> petBookEntityDic; // 随从图鉴
        private int freshCostId;
        private int freshCostNum;
        private bool seen;
        //protected override void InitData()
        //{
        //    base.InitData();
        //    freshCostId = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_refresh_cost).Value;
        //    freshCostNum = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_refresh_cost_num).Value;
        //    AdvanceGuaranteeTimes = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.Eternal_card_privilege4).Value;
        //    AdvanceGachaMaxTimes = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_refresh_limit).Value;
        //    MaxFreeRefreshTimes = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_refresh_ad_time).Value;
        //    var upgradeCfg = ConfigCenter.PartnerUpgradeCfgColl.DataItems[ConfigCenter.PartnerUpgradeCfgColl.DataItems.Count - 1];
        //    MaxLv = upgradeCfg.Id;
        //    PetAttrChange.Clear();

        //    if (petBookEntityDic == null) petBookEntityDic = new Dictionary<int, PetBookEntity>();
        //    else petBookEntityDic.Clear();
        //}

        //protected override void ClearData()
        //{
        //    base.ClearData();  
        //    AdvanceGachaTimes = 0;
        //    FreeRefreshTimes = 0;
        //    _advanceFloors = 0;
        //    _petMap.Clear();
        //    _petBattleMap.Clear();
        //}

        public override void HandleSync(RspSync syncData)
        {
            base.HandleSync(syncData);
            seen = false;
            SyncPetData(syncData.PetMgr);
        }

        private void SyncPetData(PetMgr petMgr)
        {
            //保底次数
            _advanceFloors = petMgr.RefreshFloors;
            AdvanceGachaTimes = petMgr.DailyRefreshTimes;
            FreeRefreshTimes = petMgr.FreeRefreshTimes;
            ReRefreshPets = petMgr.RefreshPet;
            _petMap.Clear();
            var partners = ConfigCenter.PartnerCfgColl.DataItems;
            foreach(PartnerCfg cfg in partners)
            {
                PetEntity petEntity = new PetEntity(cfg);
                _petMap.Add(petEntity.CfgId, petEntity);
            }
            foreach (var pair in petMgr.Pets)
            {
                if (!_petMap.TryGetValue(pair.Key, out var petEntity))
                {
                    petEntity = new PetEntity(pair.Value);
                    _petMap[pair.Key] = petEntity;
                    continue;
                }
                petEntity.RefreshData(pair.Value);
            }

            _petBattleMap.Clear();
            foreach (var pair in petMgr.BattlePet)
            {
                _petBattleMap[pair.Key] = pair.Value;
            }

            InitPetBook(petMgr.IsDrawBook);

            CheckRed();
            RefreshPetBookRedPoint();
        }

        private void InitPetBook(MapField<int, long> isDrawBook)
        {
            var cfgs = ConfigCenter.PartnerBookCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            { 
                var cfg = cfgs[i];
                int cfgId = cfg.Id;
                bool isDraw = isDrawBook.ContainsKey(cfgId);
                petBookEntityDic.TryGetValue(cfgId, out var petBook);
                if (petBook == null)
                {
                    petBook = new PetBookEntity(cfg);
                    petBookEntityDic[cfgId] = petBook;
                }
                petBook.SetIsDraw(isDraw);
            }
        }

        public void Seen()
        {
            seen = true;
            CheckRed();
        }

        public PetBookEntity GetPetBookEntity(int id)
        {
            petBookEntityDic.TryGetValue (id, out var petBook);
            return petBook;
        }

        public List<PetBookEntity> GetBookEntities()
        {
            List<PetBookEntity> tmpList = new List<PetBookEntity>();
            foreach (var item in petBookEntityDic)
            {
                tmpList.Add(item.Value);
            }
            tmpList.Sort((a, b) => a.CfgId.CompareTo(b.CfgId));
            return tmpList;
        }

        public int GetAdvanceGachaRemainTimes()
        {
            return Mathf.Max(0, AdvanceGachaMaxTimes - AdvanceGachaTimes);
        }

        //广告刷新次数
        public int GetAdGachaRemainTimes()
        {
            return Mathf.Max(0, MaxFreeRefreshTimes - FreeRefreshTimes);
        }

        public List<PetEntity> GetPetFightList(bool filterBattle = false)
        {
            if (filterBattle)
            {
                var list = _petMap.Values.ToList();
                list.Sort((a, b) =>
                {
                    //出战
                    if (a.IsBattle || b.IsBattle)
                    {
                        if(a.IsBattle && b.IsBattle)
                        {
                            //同等品质高星级大于低星级
                            if(a.PartnerCfg.Qlt == b.PartnerCfg.Qlt) 
                            {
                                //同等星级，高等级大于低等级
                                if(a.StarLv == b.StarLv)
                                    return b.Lv - a.Lv;
                                return b.StarLv - a.StarLv;
                            }
                            return a.PartnerCfg.Id - b.PartnerCfg.Id;
                        }
                        //
                        return a.IsBattle ? -1 : 1;
                    }
                    //可解锁
                    // if(a.CanUnLock() || b.CanUnLock())
                    // {
                    //      if(a.StarLv > 0 && b.StarLv > 0)
                    //     {
                    //         //同等品质高星级大于低星级
                    //         if(a.PartnerCfg.Qlt == b.PartnerCfg.Qlt) 
                    //         {
                    //             //同等星级，高等级大于低等级
                    //             if(a.StarLv == b.StarLv)
                    //                 return b.Lv - a.Lv;
                    //             return b.StarLv - a.StarLv;
                    //         }
                    //         return b.PartnerCfg.Qlt - a.PartnerCfg.Qlt;
                    //     }
                    //     return a.CanUnLock() ? -1 : 1;
                    // }
                    //已解锁 
                    if (a.StarLv > 0 || b.StarLv > 0)
                    {
                        if(a.StarLv > 0 && b.StarLv > 0)
                        {
                            //同等品质高星级大于低星级
                            if(a.PartnerCfg.Qlt == b.PartnerCfg.Qlt) 
                            {
                                //同等星级，高等级大于低等级
                                if(a.StarLv == b.StarLv)
                                    return b.Lv - a.Lv;
                                return b.StarLv - a.StarLv;
                            }
                            return b.PartnerCfg.Qlt - a.PartnerCfg.Qlt;
                        }
                        return a.StarLv > 0 ? -1 : 1;
                    }
                    //未解锁对比品质
                    if (a.StarLv == 0 && b.StarLv == 0)
                    {
                        return b.PartnerCfg.Qlt - a.PartnerCfg.Qlt;
                    }
                    // 同品质对比星级别？
                    return a.PartnerCfg.Id - b.PartnerCfg.Id;
                });
                return list;
            }
            return _petMap.Values.ToList();
        } 


        public List<PetEntity> GetPetList(bool filterBattle = false)
        {
            if (filterBattle)
            {
                var list = _petMap.Values.ToList();
                list.Sort((a, b) =>
                {
                    //出战
                    if (a.IsBattle || b.IsBattle)
                    {
                        if(a.IsBattle && b.IsBattle)
                        {
                            //同等品质高星级大于低星级
                            if(a.PartnerCfg.Qlt == b.PartnerCfg.Qlt) 
                            {
                                //同等星级，高等级大于低等级
                                if(a.StarLv == b.StarLv)
                                    return b.Lv - a.Lv;
                                return b.StarLv - a.StarLv;
                            }
                            return a.PartnerCfg.Id - b.PartnerCfg.Id;
                        }
                        //
                        return a.IsBattle ? -1 : 1;
                    }
                    //可解锁
                    if(a.CanUnLock() || b.CanUnLock())
                    {
                         if(a.StarLv > 0 && b.StarLv > 0)
                        {
                            //同等品质高星级大于低星级
                            if(a.PartnerCfg.Qlt == b.PartnerCfg.Qlt) 
                            {
                                //同等星级，高等级大于低等级
                                if(a.StarLv == b.StarLv)
                                    return b.Lv - a.Lv;
                                return b.StarLv - a.StarLv;
                            }
                            return b.PartnerCfg.Qlt - a.PartnerCfg.Qlt;
                        }
                        return a.CanUnLock() ? -1 : 1;
                    }
                    //已解锁 
                    if (a.StarLv > 0 || b.StarLv > 0)
                    {
                        if(a.StarLv > 0 && b.StarLv > 0)
                        {
                            //同等品质高星级大于低星级
                            if(a.PartnerCfg.Qlt == b.PartnerCfg.Qlt) 
                            {
                                //同等星级，高等级大于低等级
                                if(a.StarLv == b.StarLv)
                                    return b.Lv - a.Lv;
                                return b.StarLv - a.StarLv;
                            }
                            return b.PartnerCfg.Qlt - a.PartnerCfg.Qlt;
                        }
                        return a.StarLv > 0 ? -1 : 1;
                    }
                    //未解锁对比品质
                    if (a.StarLv == 0 && b.StarLv == 0)
                    {
                        return b.PartnerCfg.Qlt - a.PartnerCfg.Qlt;
                    }
                    // 同品质对比星级别？
                    return a.PartnerCfg.Id - b.PartnerCfg.Id;
                });
                return list;
            }
            return _petMap.Values.ToList();
        } 

        //获取宠物
        public PetEntity GetPet(int petCfgId)
        {
            return _petMap.GetValueOrDefault(petCfgId);
        } 

        //获取战斗的宠物
        public List<PetEntity> GetFightPets()
        {
            return _petMap.Values.Where(pet => pet.IsBattle).ToList();
        }

        public PetEntity GetCarryPetBySlot(int slotIndex)
        {
            if (!_petBattleMap.TryGetValue(slotIndex, out var petId))
            {
                return default;
            }
            return _petMap.GetValueOrDefault(petId);
        }

        //protected override void InitEventListener()
        //{
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvPet, HandleUpLvPet);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpStarLvPet, HandleUpLvStarPet);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspCarryPet, HandleCarryPet);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRemovePet, HandleRemovePet);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspResetPet, HandleResetPet);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGachaShop, HandleGachaShop);  
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpBuffLvPet, HandleUpBuffLvPet);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLockPetTalent, HandleLockPetTalent);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWashPetTalent, HandleWashPetTalent);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSaveWashPetTalent, HandleSaveWashPetTalent);
        //    DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange,HandleItemNumChange);

        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshPet, HandleRspRefreshPet);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGaChaPet, HandleRspGaChaPet);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawBookPet, HandleRspDrawBookPet);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvPet, HandleUpLvPet);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpStarLvPet, HandleUpLvStarPet);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspCarryPet, HandleCarryPet);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRemovePet, HandleRemovePet);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspResetPet, HandleResetPet);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGachaShop, HandleGachaShop);  
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpBuffLvPet, HandleUpBuffLvPet);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLockPetTalent, HandleLockPetTalent);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWashPetTalent, HandleWashPetTalent);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSaveWashPetTalent, HandleSaveWashPetTalent);
        //    DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange,HandleItemNumChange);

        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshPet, HandleRspRefreshPet);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGaChaPet, HandleRspGaChaPet);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawBookPet, HandleRspDrawBookPet);
        //}

        private void HandleRspDrawBookPet(IMessage message)
        {
            var data = message as RspDrawBookPet;
            if (data.Status != 0) return;

            DataUtils.AddReward(data.Rewards);

            var petBookEntity = GetPetBookEntity(data.Id);
            petBookEntity.SetIsDraw(true);
            RefreshPetBookRedPoint();
        }

        private void HandleRspGaChaPet(IMessage message)
        {
            RspGaChaPet data = message as RspGaChaPet;
            if (data.Status != 0)
            {
                return;
            }
            DataUtils.AddReward(data.Rewards);
            this.ReRefreshPets = data.RefreshPet;
            PartnerSummonCfg summonCfg = ConfigCenter.PartnerSummonCfgColl.GetDataById(data.GachaId);
            Consume consume = summonCfg.Cost[0];
            DataCenter.BagData.ReduceItem(consume.Id, consume.Count);
            CheckRed();
            RefreshPetBookRedPoint();
            // DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.SummonPetTimesTask, 1);
            DataEvent.ActivityAgencyTaskContainer.TriggerEvent(ActivityAgencyEventType.DoTask, ActivityAgencyTaskType.SummonPetTimesTask, 1);
        }

        private void HandleRspRefreshPet(IMessage message)
        {
            RspRefreshPet data = message as RspRefreshPet;
            if (data.Status != 0)
            {
                return;
            }
            //扣除道具
            if(data.Typ == 2)
                DataCenter.BagData.ReduceItem(freshCostId, freshCostNum);
            _advanceFloors = data.RefreshFloors;
            AdvanceGachaTimes = data.DailyRefreshTimes;
            FreeRefreshTimes = data.FreeRefreshTimes;
            ReRefreshPets = data.RefreshPet;
            CheckRed();
        }

        private void HandleItemNumChange(int itemId)
        {
            if(itemId == ItemConst.TrainPoint || itemId == ItemConst.AdvanceSummon || itemId == ItemConst.Pession || itemId == ItemConst.ReFine)
            {
                CheckRed();
            }
            else
            {
                PartnerCfg partnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(itemId);
                if(partnerCfg != null)
                    CheckRed();
            }
        }

        private void HandleSaveWashPetTalent(IMessage message)
        {
            var data = message as RspSaveWashPetTalent;
            if (data.Status != 0)
            { 
                return;
            }
            PetEntity petEntity = GetPet(data.PetId);
            petEntity.SetTalent(data.Talent);
            DataCenter.RoleData.SendSyncCampDigest();
        }

        private void HandleWashPetTalent(IMessage message)
        {
            var data = message as RspWashPetTalent;
            if (data.Status != 0)
            { 
                return;
            }
            // List<int> signalCount = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_talent_Refine_cost).ValueList;
            // int count = signalCount[data.SlotIds.Count - 1];
            // DataCenter.BagData.ReduceItem(ItemConst.ReFine,count);
            // PetEntity petEntity = GetPet(data.PetId);
            // petEntity.SetTalent(data.Talent);
            CheckRed();
        }

        private void HandleLockPetTalent(IMessage message)
        {
            var data = message as RspLockPetTalent;
            if (data.Status != 0)
            { 
                return;
            }
            PetEntity petEntity = GetPet(data.PetId);
            petEntity.SetTalent(data.Talent);
        }

        private void HandleUpBuffLvPet(IMessage message)
        {
            RspUpBuffLvPet buffLvPet = message as RspUpBuffLvPet;
            if (buffLvPet?.Status != 0)
            {
                return;
            } 
            if (_petMap.TryGetValue(buffLvPet.PetPer.Id, out var petEntity))
            {
                petEntity.RefreshData(buffLvPet.PetPer);
                if (TryGetBuffLvConsume(petEntity, out var consume))
                {
                    DataCenter.BagData.ReduceItem(consume.Id, consume.Count);
                }
            }
            DataCenter.RoleData.SendSyncCampDigest();
        }

        public int GetRemainFloors(SummonGachaType summonGachaType)
        {
            return AdvanceGuaranteeTimes - _advanceFloors;
        }

        private void HandleUpLvPet(IMessage message)
        {
            var data = message as RspUpLvPet;
            if (data?.Status != 0)
            {
                return;
            } 
            if (_petMap.TryGetValue(data.PetPer.Id, out var petEntity))
            {
                petEntity.RefreshData(data.PetPer);
                if (TryGetUpLvConsume(petEntity.Lv, out var consume))
                {
                    DataCenter.BagData.ReduceItem(consume.Id, consume.Count);
                }
            }
            CheckRed();
            DataCenter.RoleData.SendSyncCampDigest();
            // DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.PetUpgradeTimesTask, 1);
            DataEvent.ActivityAgencyTaskContainer.TriggerEvent(ActivityAgencyEventType.DoTask, ActivityAgencyTaskType.PetUpgradeTimesTask, 1);
        } 

        private void PetAttrChangeData(MapField<int,TalentSlotPer>  oldTalent,MapField<int,TalentSlotPer> newTalent)
        {
            PetAttrChange.Clear(); 
            //不是空
            if(oldTalent != null)
            {
                foreach(var talentKey in newTalent.Keys)
                {
                    var newTalenData = newTalent[talentKey];
                    if(oldTalent.TryGetValue(talentKey,out var oldData) && oldData.Id != newTalenData.Id && newTalenData.Id != 0)
                    {
                        PetAttrChange.Add(talentKey,1);
                    }
                    else
                    {
                        var oldTalentData = oldTalent[talentKey];
                        if(newTalenData.SlotLv != oldTalentData.SlotLv)
                        {
                            PetAttrChange.Add(talentKey,0);
                        }
                    }
                }
            }
            else
            {
                foreach(var talentKey in newTalent.Keys)
                {
                    var newTalenData = newTalent[talentKey];
                    if(newTalenData.Id != 0)
                        PetAttrChange.Add(talentKey,1);
                }
            }
        }

        private void HandleUpLvStarPet(IMessage message)
        {
            var data = message as RspUpStarLvPet;
            if (data?.Status != 0)
            {
                return;
            } 
            if (_petMap.TryGetValue(data.PetPer.Id, out var petEntity))
            {  
                var oldTalent = petEntity.Talent;
                if (TryGetUpStarLvConsume(petEntity.CfgId, petEntity.StarLv, out var consume))
                {
                    DataCenter.BagData.ReduceItem(consume.Id, consume.Count);
                }
                petEntity.RefreshData(data.PetPer);
                var newTalent = petEntity.Talent;
                PetAttrChangeData(oldTalent,newTalent);
            }
            DataCenter.RoleData.SendSyncCampDigest();
            DataEvent.PetContainer.TriggerEvent(PetEventType.PetUpStar);
            // DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.OwnQualityPetNumTask, 1);
            // DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.OwnStarPetNumTask, 1);
            DataEvent.ActivityAgencyTaskContainer.TriggerEvent(ActivityAgencyEventType.DoTask, ActivityAgencyTaskType.PetUpStarTimesTask, 1);
            CheckRed();
            RefreshPetBookRedPoint();
            DataEvent.GiftLimitContainer.TriggerEvent(GiftEventType.GiftLimit, GiftDataHub.GiftLimitType.PetUPStar, petEntity.StarLv);
        }

        public bool TryGetBuffLvConsume(PetEntity petEntity, out Consume consume)
        {
            int id = petEntity.GetPossionId();
            PartnerTranscendCfg transcendCfg = ConfigCenter.PartnerTranscendCfgColl.GetDataById(id);
            consume = new Consume(1,ItemConst.Pession,transcendCfg.Cost);
            return true;
        }

        public bool TryGetUpLvConsume(int lv, out Consume consume)
        {
            PartnerUpgradeCfg upgradeCfg = ConfigCenter.PartnerUpgradeCfgColl.GetDataById(lv);
            consume = new Consume(1,ItemConst.TrainPoint,(int)upgradeCfg.PartnerLvupCost);
            return true;
        }

        public bool TryGetUpStarLvConsume(int cfgId, int starLv, out Consume consume)
        { 
            var petEntity = GetPet(cfgId);
            if (petEntity == null)
            {
                consume = default;
                return false;
            }
            long count = petEntity.UnLockFragNum;
            consume = new Consume(1,cfgId,(int)count);
            return true;
        }

        private void HandleCarryPet(IMessage message)
        {
            var data = message as RspCarryPet;
            if (data?.Status != 0)
            {
                return;
            }
            _petBattleMap[data.Slot] = data.PetId;
            if (_petMap.TryGetValue(data.PetId, out var carryPet))
            {
                carryPet.SetBattle(true);
            }
            if (_petMap.TryGetValue(data.OldPetId, out var removePet))
            {
                removePet.SetBattle(false);
            }
            DataCenter.RoleData.SendSyncCampDigest();
            CheckRed();
        } 

        private void HandleRemovePet(IMessage message)
        {
            var data = message as RspRemovePet;
            if (data?.Status != 0)
            {
                return;
            } 
        }

        private void HandleResetPet(IMessage message)
        {
            var data = message as RspResetPet;
            if (data?.Status != 0)
            {
                return;
            }
            //减少数值
            // int count = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_reset_cost).Value;
            // DataCenter.BagData.ReduceItem(ItemConst.DiamondId,count);
            // if (_petMap.TryGetValue(data.PetPer.Id, out var petEntity))
            //     petEntity.RefreshData(data.PetPer);
            // DataUtils.AddReward(data.Rewards);
            // DataCenter.RoleData.SendSyncCampDigest();
        }

        private void HandleGachaShop(IMessage message)
        {
            var data = message as RspGachaShop;
            if (data?.Status != 0)
            {
                return;
            }  
            DataUtils.AddReward(data.Rewards);
            if (data.GachaId == (int)SummonGachaId.Advance)
            {
                AdvanceGachaTimes += data.Nums;
                _advanceFloors = data.Floors;
            }
            var gachaCfg = ConfigCenter.SummonGachaCfgColl.GetDataById(data.GachaId);
            // DataCenter.BagData.ReduceItem(gachaCfg.ItemCost[0].Id, gachaCfg.ItemCost[0].Count * data.Nums); 
            CheckRed();
        } 

        public bool IsUpLv(PetEntity petEntity)
        {
            if(petEntity == null || !petEntity.IsUnlock() || petEntity.IsLimitMaxLv())
                return false;
            int nextLv = petEntity.Lv + 1;
			PartnerUpgradeCfg upgrade = ConfigCenter.PartnerUpgradeCfgColl.GetDataById(nextLv);
			long num = DataCenter.BagData.GetItemNum(ItemConst.TrainPoint);
            if(upgrade == null)
                return false;
			if(num < upgrade.PartnerLvupCost)
			{ 
				return false;
			}
            return true;
        }

        public bool IsMaxStar(PetEntity entity)
        {
            if(entity.IsMaxStarLv())
			{
				if(!entity.IsMaxStar())
				{
					if(entity.IsNowMaxStar())
					{ 
						return true;
					} 
				}
			} 
            return false;
        }

        public bool IsUPStar(PetEntity petEntity)
        {
            int nextStarId = petEntity.GetStarId(1);
			var nextStarInfoObj = ConfigCenter.PartnerStarRaiseCfgColl.GetDataById(nextStarId);
            if(nextStarInfoObj == null)
                return false;
            long num = DataCenter.BagData.GetItemNum(nextStarInfoObj.SpritId);
			if(num < nextStarInfoObj.StarRaiseCost1)
			{ 
				return false;
			}
            return true;
        }

        //附灵    
        public bool IsUPPossion(PetEntity petEntity)
        {
            int id = petEntity.GetPossionId(1);
			var transcendCfg = ConfigCenter.PartnerTranscendCfgColl.GetDataById(id);
            if(transcendCfg == null)
                return false;
   //          int qlt = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_transcend_condi).Value;
   //          if (petEntity.PartnerCfg.Qlt < qlt)
   //              return false;
			// long num = DataCenter.BagData.GetItemNum(ItemConst.Pession);
			// if(num < transcendCfg.Cost)
			// { 
			// 	return false;
			// }
            return true;
        }

        //洗练
        public bool IsRefine(PetEntity petEntity)
        {
            if(petEntity.StarLv < 5)
                return false;
            if (petEntity.Talent == null)
                return false;
            // List<int> signalCount = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_talent_Refine_cost).ValueList;
            // int lockNum = 0;
            // foreach (var talentData in petEntity.Talent.Values)
            // {
            //     if (!talentData.IsLock && talentData.Id != 0)
            //         lockNum += 1;
            // }
            // if (lockNum == 0)
            //     lockNum = 1;
            // int cost = signalCount[lockNum - 1];
            // long count = DataCenter.BagData.GetItemNum(ItemConst.ReFine);
            // if (cost > count)
            //     return false;
            return true;
        }

        public void CheckRed()
        {
            bool isModeUnlock = false;//DataUtils.CheckModuleIsOpen((int)FunctionType.Partner);
            if(!isModeUnlock)
                return;

            bool isUnlock = false;
            var pets = GetPetList(false);
            foreach(PetEntity entity in pets)
            {
                if(entity.CanUnLock())
                {
                    isUnlock = true;
                    break;
                }
                if(IsUpLv(entity))
                {
                    isUnlock = true;
                    break;
                }
                if(entity.IsUpStarRed())
                {
                    isUnlock = true;
                    break;
                }
                if(IsUPPossion(entity) && entity.IsBattle)
                {
                    isUnlock = true;
                    break;
                }
                if(IsRefine(entity) && entity.IsBattle)
                {
                    isUnlock = true;
                    break;
                }
            }
        
        }

        private void RefreshPetBookRedPoint()
        {
            bool isModeUnlock = false;//DataUtils.CheckModuleIsOpen((int)FunctionType.Partner);
            if (!isModeUnlock)
            {
                return;
            }

            bool canReward = false;
            foreach (var item in petBookEntityDic)
            {
                var book = item.Value;
                bool reward = book.IsCanReward();
                if (reward)
                {
                    canReward = true;
                    break;
                }
            }

        }

        private void HandleCrossDay()
        { 
            AdvanceGachaTimes = 0;
            FreeRefreshTimes = 0;
        }

        public int GetPetMaxStarLv()
        {
            int starLv = 0;
            foreach (PetEntity petEntity in _petMap.Values)
            { 
                if(petEntity.StarLv > starLv)
                    starLv = petEntity.StarLv;
            }
            return starLv;
        }

        //判断这个宠物是否召唤
        public bool IsSummonPet(int index)
        {
            if(ReRefreshPets == null || ReRefreshPets.Count == 0)
                return false;
            RefreshPetPer refreshPet = ReRefreshPets[index];
            return refreshPet.GachaAt > 0;
        }
    }
}