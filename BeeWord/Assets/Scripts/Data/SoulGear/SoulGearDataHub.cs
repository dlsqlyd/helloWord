using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;
using SP.Base;
using SP.Framework;
namespace Slot.Data
{
    //龙魂类型
    public enum SoulGearType
    { 
        Stegosaurus = 1,    //剑龙
        Tyrannosaurus = 2,  //暴龙
        Spinosaurus = 3,    //棘龙
        Ankylosaurus = 4,   //甲龙
        Ceratosaurus = 5,   //角龙
        Microraptor = 6,    //盗龙
        Iguanodon = 7,      //禽龙
        Lianglong = 8,      //梁龙
        Hadrosaur = 9       //鸭嘴龙
    }
    public class SoulGearDataHub : BaseData
    {
        public List<SoulGearEntity> SoulGears => soulGearBags;
        public Dictionary<SoulGearType, SoulGearEquipEntity> ComSoulGears => comSoulGears;
        public int AddCapTimes { get; private set; }
        private List<SoulGearEntity> soulGearBags = new List<SoulGearEntity>();    //所有的背包数据
        private Dictionary<long, SoulGearEntity> soulGears = new Dictionary<long, SoulGearEntity>();
        private Dictionary<SoulGearType, SoulGearEquipEntity> comSoulGears = new Dictionary<SoulGearType, SoulGearEquipEntity>();     //穿戴的部件
        private IDictionary<int,bool> firstBook = new Dictionary<int, bool>();  //图鉴 k-cfgid v-是否领取
        private Dictionary<int,int> cfgsNum = new Dictionary<int,int>();        //配置表id v-数量
        // private List<int> refineQlt = null;
        public override void HandleSync(RspSync syncData)
        {
            var dinoSoulMgr = syncData.DinoSoulMgr;
            if (dinoSoulMgr == null)
                return;
            SyncBag(dinoSoulMgr.All);
            SyncCom(dinoSoulMgr.Slots);
            firstBook = dinoSoulMgr.Book;
            // refineQlt = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.DinoSoulRefineQlt).ValueList;
            AddCapTimes = dinoSoulMgr.AddCapTimes; 
        }

        //同步装备的部位
        private void SyncCom(MapField<int, Qd.Proto.DinoSoulSlot> comDinoSoul)
        {
            comSoulGears.Clear();
            comSoulGears.Add(SoulGearType.Stegosaurus, new SoulGearEquipEntity((int)SoulGearType.Stegosaurus));
            comSoulGears.Add(SoulGearType.Stegosaurus + 1, new SoulGearEquipEntity((int)SoulGearType.Stegosaurus + 1));
            comSoulGears.Add(SoulGearType.Stegosaurus + 2, new SoulGearEquipEntity((int)SoulGearType.Stegosaurus + 2));
            comSoulGears.Add(SoulGearType.Stegosaurus + 3, new SoulGearEquipEntity((int)SoulGearType.Stegosaurus + 3));
            comSoulGears.Add(SoulGearType.Stegosaurus + 4, new SoulGearEquipEntity((int)SoulGearType.Stegosaurus + 4));
            comSoulGears.Add(SoulGearType.Stegosaurus + 5, new SoulGearEquipEntity((int)SoulGearType.Stegosaurus + 5));
            comSoulGears.Add(SoulGearType.Stegosaurus + 6, new SoulGearEquipEntity((int)SoulGearType.Stegosaurus + 6));
            comSoulGears.Add(SoulGearType.Stegosaurus + 7, new SoulGearEquipEntity((int)SoulGearType.Stegosaurus + 7));
            comSoulGears.Add(SoulGearType.Stegosaurus + 8, new SoulGearEquipEntity((int)SoulGearType.Stegosaurus + 8));
            foreach (int key in comDinoSoul.Keys)
            {
                SoulGearType gearType = (SoulGearType)key;
                SoulGearEquipEntity gearEntity = comSoulGears[gearType];
                gearEntity.SetData(comDinoSoul[key], key);
            }
        }

        //同步背包数据
        private void SyncBag(MapField<long, global::Qd.Proto.dinoSoulOne> dinoSouls)
        {
            soulGearBags.Clear();
            soulGears.Clear();
            cfgsNum.Clear();
            foreach (long time in dinoSouls.Keys)
            {
                var dinoSoul = dinoSouls[time];
                AddSoulGear(dinoSoul, time,false);
            }
        }


        //protected override void InitEventListener()
        //{
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvDinoSoul, HandleUpLvDinoSoul);           //强化
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDismissDinoSoul, HandleDismissDinoSoul);     //分解
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearDinoSoul, HandleWearDinoSoul);           //穿戴
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLockDinoSoul, HandleLockDinoSoul);           //锁定
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAddCapDinoSoul, HandleAddCapDinoSoul);       //扩展背包
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawBookDinoSoul, HandleDrawBookDinoSoul);   //首次领取奖励
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMoniWearDinoSoul, HandleMoniWearDinoSoul);   //请求战力
        //    DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        //    //洗练
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefineDinoSoul, HandleRefineDinoSoul);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUseRefineAttrDinoSoul, HandleUseRefineAttrDinoSoul);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvDinoSoul, HandleUpLvDinoSoul);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDismissDinoSoul, HandleDismissDinoSoul);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearDinoSoul, HandleWearDinoSoul);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLockDinoSoul, HandleLockDinoSoul);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAddCapDinoSoul, HandleAddCapDinoSoul);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawBookDinoSoul, HandleDrawBookDinoSoul);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMoniWearDinoSoul, HandleMoniWearDinoSoul);
        //    DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        //    //洗练
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefineDinoSoul, HandleRefineDinoSoul);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUseRefineAttrDinoSoul, HandleUseRefineAttrDinoSoul);
        //}

        private void HandleRefineDinoSoul(IMessage message)
        {
            RspRefineDinoSoul data = message as RspRefineDinoSoul;
            if (data.Status != 0)
            {
                return;
            }

            DataCenter.BagData.ReduceItem(ItemConst.SoulRefine, data.WasteNum);

            long pkId = data.PkId;
            var soulEntity = GetSoulGearEntity(pkId);
            if (soulEntity == null) return;
            soulEntity.SetRefineAttrs(data.AttrIndex, data.Attrs);
        }

        private void HandleUseRefineAttrDinoSoul(IMessage message)
        {
            RspUseRefineAttrDinoSoul data = message as RspUseRefineAttrDinoSoul;
            if (data.Status != 0)
            {
                return;
            }

            long pkId = data.PkId;
            var soulEntity = GetSoulGearEntity(pkId);
            if (soulEntity == null) return;

            soulEntity.SetData(data.One);
            DataEvent.BattleContainer.TriggerEvent(BattleHubEventType.SyncCollecAttr);

            DataCenter.RoleData.SendSyncCampDigest();
        }

        private void HandleItemNumChange(int itemId)
        {
            if (itemId == ItemConst.SoulGearUP)
                CheckRed();
        }

        private void HandleMoniWearDinoSoul(IMessage message)
        {
            var data = message as RspMoniWearDinoSoul;
            if (data.Status != 0)
            {
                return;
            }
            //更新战力
            //for(int i=0;i< data.PkIds.Count;i++)
            //{
            //    long pkId = data.PkIds[i];
            //    long power = data.AfterPowers[i];
            //    if (soulGears.TryGetValue(pkId, out SoulGearEntity soulGear))
            //    {
            //        long addPower = power - DataCenter.RoleData.Power;
            //        soulGear.SetPower(addPower);
            //    }
            //}
            CheckRed();
        }

        private void HandleDrawBookDinoSoul(IMessage message)
        {
            var data = message as RspDrawBookDinoSoul;
            if (data.Status != 0)
            { 
                return;
            }
            foreach(int id in  data.CfgId)
                firstBook[id] = true;
            DataUtils.AddReward(data.RewardRes);
            CheckRed();
        }

        private void HandleAddCapDinoSoul(IMessage message)
        {
            var data = message as RspAddCapDinoSoul;
            if (data.Status != 0)
            {
                return;
            }
            // var buyCost = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.DinoSoulBagBuyCost).ValueList;
            // int count = buyCost[AddCapTimes];
            // DataCenter.BagData.ReduceItem(ItemConst.DiamondId, count);  //扣除
            // AddCapTimes = data.AddCapTimes;
            CheckRed();
        }

        private void HandleLockDinoSoul(IMessage message)
        {
            var data = message as RspLockDinoSoul;
            if (data.Status != 0)
            { 
                return;
            }
            SoulGearEntity gearEntity = GetSoulGearEntity(data.PkId);
            gearEntity.SetLock(data.IsLock); 
        }

        private void HandleWearDinoSoul(IMessage message)
        {
            var data = message as RspWearDinoSoul;
            if (data.Status != 0)
            {
                return;
            }
            SoulGearEntity gearEntity = GetSoulGearEntity(data.PkId);
            if(comSoulGears.TryGetValue((SoulGearType)gearEntity.Cfg.Type,out SoulGearEquipEntity equipEntity))
            {
                equipEntity.SetEquipPId(data.PkId);
            }
            DataCenter.RoleData.SendSyncCampDigest();
            CheckRed();
        }

        private void HandleDismissDinoSoul(IMessage message)
        {
            RspDismissDinoSoul data = message as RspDismissDinoSoul;
            if (data.Status != 0)
            {
                return;
            }
            //移除分解
            foreach(int pId in data.PkIds)
            {
                soulGearBags.RemoveAll(p => p.PId == pId);
                soulGears.Remove(pId);
            }
            DataUtils.AddReward(data.RewardRes);
            CheckRed();
        }

        private void HandleUpLvDinoSoul(IMessage message)
        {
            var data = message as RspUpLvDinoSoul;
            if (data.Status != 0)
            {
                return;
            }
            //扣除资源
            foreach(int key in data.PartMLv.Keys)
            {
                int mastLv = data.PartMLv[key];
                if (mastLv == 0)
                    continue;
                var dinoSoulEnhan = ConfigCenter.DinoSoulEnhancementCfgColl.GetDataById(key);
                if (comSoulGears.TryGetValue((SoulGearType)key, out SoulGearEquipEntity soulGearEquip))
                {
                    int startLv = soulGearEquip.StrengLv;
                    int count = dinoSoulEnhan.Reinforce[mastLv - 1];
                    int reCount = 0;
                    if(startLv > 0)
                        reCount = dinoSoulEnhan.Reinforce[startLv - 1];
                    DataCenter.BagData.ReduceItem(ItemConst.SoulGearUP, count - reCount);
                }
            }
            List<long> upLv = new List<long>();
            //设置强化数据
            foreach (int key in data.Slots.Keys)
            {
                Qd.Proto.DinoSoulSlot dinoSoul = data.Slots[key];
                if (comSoulGears.TryGetValue((SoulGearType)key,out SoulGearEquipEntity soulGearEquip))
                {
                    soulGearEquip.SetData(data.Slots[key], key);
                    upLv.Add(dinoSoul.PkId);
                }
            }
            SendReqMoniWearDinoSoul(upLv);
            DataCenter.RoleData.SendSyncCampDigest();
        }

        public void AddSoulGear(Qd.Proto.dinoSoulOne dinoSoul,long time,bool isSyncPower = true)
        {
            SoulGearEntity soulGear = new SoulGearEntity(dinoSoul, time);
            soulGearBags.Add(soulGear);
            soulGears.Add(dinoSoul.PkId, soulGear);
            if (!cfgsNum.ContainsKey(dinoSoul.CfgId))
                cfgsNum.Add(dinoSoul.CfgId, 1);
            else
                cfgsNum[dinoSoul.CfgId] = cfgsNum[dinoSoul.CfgId] + 1;
            if (!firstBook.ContainsKey(dinoSoul.CfgId))
                firstBook.Add(dinoSoul.CfgId, false);
            //更新战力
            if(isSyncPower)
                SendReqMoniWearDinoSoul(new List<long>() { dinoSoul.PkId });
        }

        public SoulGearEntity GetSoulGearEntity(long pkId)
        {
            if(soulGears.ContainsKey(pkId))
                return soulGears[pkId];
            return null;
        }

        //判断是否装备
        public bool IsEquip(long pId)
        {
            SoulGearEntity gearEntity = GetSoulGearEntity(pId);
            if (comSoulGears.TryGetValue((SoulGearType)gearEntity.Cfg.Type, out SoulGearEquipEntity equipEntity) && equipEntity.EquipPId != 0)
            {
                return equipEntity.EquipPId == pId;
            }
            return false;
        }

        //获取排序之后的龙魂
        private List<SoulGearEntity> GetSortSoulGears()
        { 
            soulGearBags.Sort((a, b) =>
            {
                if (a.Cfg.Qlt == b.Cfg.Qlt)
                {
                    if(a.Lv == b.Lv)
                        return a.Cfg.Id - b.Cfg.Id;
                    return b.Lv - a.Lv;
                }
                return b.Cfg.Qlt - a.Cfg.Qlt;
            });
            return soulGearBags;
        }

        //获取排序之后没有装备的数据 
        public List<SoulGearEntity> GetSortNoEquip()
        {
            List<SoulGearEntity> soulGears = GetSortSoulGears().ToList();
            foreach(var equip in comSoulGears.Values)
            {
                if (equip.EquipPId == 0)
                    continue;
                soulGears.RemoveAll(a => a.PId == equip.EquipPId);
            }
            return soulGears;
        }

        //获取龙魂部位
        public SoulGearEquipEntity GetSoulPart(SoulGearType type)
        {
            if(comSoulGears.TryGetValue(type,out SoulGearEquipEntity entity))
                return entity;
            return null;
        }

        //获取背包数量
        public int GetBagCount()
        {
            // int count = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.DinoSoulBagLimit).Value;
            // var buyNum = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.DinoSoulBagBuyNum).ValueList;
            // for (int i = 0;i< AddCapTimes;i++)
            //     count += buyNum[i];
            // return count;
            return 0;
        }

        //是否有图鉴
        public bool IsHaveBook(int cfgId)
        {
            DinoSoulCfg soulCfg = ConfigCenter.DinoSoulCfgColl.GetDataById(cfgId);
            bool isHave = false;
            if (firstBook.ContainsKey(cfgId))
            {
                isHave = !firstBook[cfgId];
            }
            return isHave && cfgsNum.ContainsKey(cfgId) && soulCfg.FistReward != null;
        }

        //判断获得没有
        public bool IsHaveSouGeal(int cfgId)
        {
            return firstBook.ContainsKey(cfgId);
        }

        //是否有这个配置id
        public bool IsHaveIds(List<int>ids)
        {
            foreach(SoulGearEquipEntity soulGearEquip in ComSoulGears.Values)
            {
                if (soulGearEquip.EquipPId == 0)
                    continue;
                SoulGearEntity soulGear = GetSoulGearEntity(soulGearEquip.EquipPId);
                if (ids.Contains(soulGear.Cfg.Id))
                    return true;
            }
            return false;
        }

        //判断当前部件已经到了最大等级。
        public bool IsPartLimitLv(int coopId,out int lLv)
        {
            DinoSoulEnhancementCfg enhancementCfg = ConfigCenter.DinoSoulEnhancementCfgColl.GetDataById(coopId);
            SoulGearEquipEntity soulGear = this.comSoulGears[(SoulGearType)coopId];
            lLv = 0;
            foreach (int limitLv in enhancementCfg.Limit)
            {
                //达到限制等级
                if(limitLv == soulGear.StrengLv)
                {
                    foreach (SoulGearEquipEntity soulGearEquip in ComSoulGears.Values)
                    {
                        int lv = soulGearEquip.StrengLv;
                        if (lv < limitLv)
                        {
                            lLv = limitLv;
                            return true;
                        }
                    }
                    break;
                }
            } 
            return false;
        }

        public bool IsPartLimitLv(SoulGearEquipEntity soulGear,List<SoulGearEquipEntity> comSoulGears, out int lLv)
        {
            DinoSoulEnhancementCfg enhancementCfg = ConfigCenter.DinoSoulEnhancementCfgColl.GetDataById(soulGear.Type);
            lLv = 0;
            foreach (int limitLv in enhancementCfg.Limit)
            {
                //达到限制等级
                if (limitLv == soulGear.StrengLv)
                {
                    foreach (SoulGearEquipEntity soulGearEquip in comSoulGears)
                    { 
                        int lv = soulGearEquip.StrengLv;
                        if (lv < limitLv)
                        {
                            lLv = limitLv;
                            return true;
                        }
                    }
                    break;
                }
            }
            return false;
        }

        //请求战力
        public void SendReqMoniWearDinoSoul(List<long> pkIds)
        {
            RELog.LogWarning("==SendReqMoniWearDinoSoul");
            ReqMoniWearDinoSoul wearDinoSoul = new ReqMoniWearDinoSoul();
            wearDinoSoul.PkIds.Add(pkIds);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMoniWearDinoSoul, wearDinoSoul);
        }

        public bool SoulGearIsUPCom(SoulGearEntity gearEntity)
        {
            if(comSoulGears.TryGetValue((SoulGearType)gearEntity.Cfg.Type,out SoulGearEquipEntity equipEntity) && equipEntity.EquipPId != 0)
            {
                SoulGearEntity soulGear = GetSoulGearEntity(equipEntity.EquipPId);
                return (gearEntity.AddPower > soulGear.AddPower);
            }
            return true;
        }

        //获取部件的战力
        public long GetComPower(int type)
        {
            if (comSoulGears.TryGetValue((SoulGearType)type, out SoulGearEquipEntity equipEntity) && equipEntity.EquipPId != 0)
            {
                SoulGearEntity soulGear = GetSoulGearEntity(equipEntity.EquipPId);
                return soulGear.AddPower;
            }
            return 0;
        }

        public bool IsCom(int type)
        {
            return (comSoulGears.TryGetValue((SoulGearType)type, out SoulGearEquipEntity equipEntity) && equipEntity.EquipPId != 0);
        }

        public Dictionary<int, int> CheckOneStreng()
        {
            //对升级进行排序
            var tempData = DataCenter.SoulGearData.ComSoulGears.Values.AsEnumerable();
            List<SoulGearEquipEntity> soulGears = new List<SoulGearEquipEntity>();
            foreach (SoulGearEquipEntity equipEntity in tempData)
                soulGears.Add(new SoulGearEquipEntity(equipEntity.Type, equipEntity.EquipPId, equipEntity.StrengLv));
            soulGears.Sort((a, b) =>
            {
                if (b.StrengLv == a.StrengLv)
                {
                    return a.Type - b.Type;
                }
                return a.StrengLv - b.StrengLv;
            });
            Dictionary<int, int> upLv = new Dictionary<int, int>();
            int allNeedNum = 0;
            CheckOneStreng(soulGears, upLv, ref allNeedNum);
            return upLv;
        }

        private Dictionary<int, int> CheckOneStreng(List<SoulGearEquipEntity> comSoulGears, Dictionary<int, int> upLv, ref int allNeedNum)
        {
            long num = DataCenter.BagData.GetItemNum(ItemConst.SoulGearUP);
            //一键强化 
            int strengIndex = int.MaxValue;
            while(strengIndex != 0)
            {
                strengIndex = 0;
                foreach (SoulGearEquipEntity gearEquip in comSoulGears)
                { 
                    if (gearEquip.EquipPId == 0)
                        continue;
                    if (gearEquip.IsMaxLv())
                        continue;
                    var dinoSoulEnhancement = ConfigCenter.DinoSoulEnhancementCfgColl.GetDataById(gearEquip.Type);
                    int reCount = 0;                //是否进行升级扣除
                    if (gearEquip.StrengLv > 0)
                        reCount = dinoSoulEnhancement.Reinforce[gearEquip.StrengLv - 1];
                    int lv = gearEquip.StrengLv;
                    int getLimitLv = gearEquip.GetLimitLv();
                    //如果到了限制等级就不在继续
                    if (DataCenter.SoulGearData.IsPartLimitLv(gearEquip, comSoulGears, out int lLv))
                        break;
                    int needNum = dinoSoulEnhancement.Reinforce[gearEquip.StrengLv] - reCount + allNeedNum;
                    if (needNum > num)
                        return upLv;    //终止
                    lv += 1;
                    if (!upLv.ContainsKey(gearEquip.Type))
                        upLv.Add(gearEquip.Type, lv);
                    else
                        upLv[gearEquip.Type] = lv;
                    gearEquip.SetStrengLv(lv);
                    allNeedNum = needNum;
                    strengIndex++;
                }
            }
            return upLv;
        }

        //检测红点
        public void CheckRed()
        { 
         /*   if (DataUtils.CheckModuleIsOpen((int)FunctionType.SoulGear))
            {
                bool isEquipRed = false;
                bool isStrengUPRed = false;
                bool isMaxCountRed = false;
                //可以装备红点
                foreach (SoulGearEntity soulGear in soulGearBags)
                {
                    bool isUP = SoulGearIsUPCom(soulGear);
                    if(isUP)
                        isEquipRed = true;
                }
                //强化红点
                //深度拷贝
                var tempData = DataCenter.SoulGearData.ComSoulGears.Values.AsEnumerable();
                List<SoulGearEquipEntity> soulGears = new List<SoulGearEquipEntity>();
                foreach (SoulGearEquipEntity equipEntity in tempData)
                    soulGears.Add(new SoulGearEquipEntity(equipEntity.Type, equipEntity.EquipPId, equipEntity.StrengLv));
                soulGears.Sort((a, b) =>
                {
                    if (b.StrengLv == a.StrengLv)
                    {
                        return a.Type - b.Type;
                    }
                    return a.StrengLv - b.StrengLv;
                });
                Dictionary<int, int> upLv = new Dictionary<int, int>();
                int allNeedNum = 0;
                upLv = DataCenter.SoulGearData.CheckOneStreng(soulGears, upLv, ref allNeedNum);
                isStrengUPRed = (upLv.Count > 0);
                isMaxCountRed = GetSortNoEquip().Count >= GetBagCount();
              
            }*/
        }

        //获取龙魂背包空闲数量
        public int GetBagEmptyCount()
        {
            return GetBagCount() - GetSortNoEquip().Count;
        }

        //获取可以洗练的龙魂
        public List<SoulGearEntity> GetRefineSoul()
        {
            List<SoulGearEntity> soulGears = GetSortSoulGears().ToList();
            // for(int i = soulGears.Count - 1; i >= 0;i--)
            // {
            //     SoulGearEntity soulGear = soulGears[i];
            //     if(!refineQlt.Contains(soulGear.Cfg.Qlt))
            //         soulGears.RemoveAt(i);
            // }
            return soulGears;
        }

        // 获取洗练之后未保存的龙魂
        public SoulGearEntity GetRefineNotUseDealSoul()
        {
            SoulGearEntity soulGearEntity = null;

            // for (int i = 0; i < soulGearBags.Count; i++)
            // {
            //     SoulGearEntity soulGear = soulGearBags[i];
            //     bool canSave = soulGear.CanRefineSave();
            //     if (refineQlt.Contains(soulGear.Cfg.Qlt) && canSave)
            //     {
            //         soulGearEntity = soulGear;
            //         break;
            //     }
            // }
            return soulGearEntity;
        }

    }
}