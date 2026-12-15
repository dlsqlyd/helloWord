using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using UnityEngine;
namespace Slot.Data
{
    public class HuntingDataHub : BaseData
    {
        //public HuntingEntity HandHunting { get; private set; }   //手动狩猎的数据
        public bool PayPriBuy { get; private set; }               //是否购买
        public long PriRewardAt { get; private set; }               //特权每日奖励领取时间
        public long LastRcvAt { get; private set; }                 //上次恢复时间(注意是时间搓)
        public int HuntStatus { get; private set; }                 //手动还是自动
        public long CurServerAt { get; private set; }                //服务器时间搓
        public bool AutoHunting { get; private set; }               //是否在自动狩猎
        private float clientTIme;                                   //本地时间
        private HuntMgr huntMgr;
        private IList<int> collectData = new List<int>();                           //已经获取的猎物和杂物
        private IList<int> activatedBooks = new List<int>();                        //已经激活的图鉴
        private IDictionary<int, int> bagData = new Dictionary<int, int>();           //背包数据
        private IDictionary<int, int> statueTasks = new Dictionary<int, int>();       //雕像任务进度
        // private int[] arrowRestore; //箭矢恢复,时间秒，个数
        public int MaxCount { get; private set; }       //箭矢最大数量
        private int MaxCfgCount { get;set; }
        private Dictionary<int,StatueEntity> StatueDatas = new Dictionary<int,StatueEntity>();              //雕像
        public override void HandleSync(RspSync syncData)
        {
            huntMgr = syncData.HuntMgr;
            if (huntMgr == null)
                return;
            MaxCfgCount = 1;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.hunt_max_item).Value;
            MaxCount = MaxCfgCount;
            // arrowRestore = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.hunt_restore_item).ValueList.ToArray();
            SyncData();
            CheckRed();
            //重启默认停止。
            SaveAutoHunting(0);
        }

        private void SyncData()
        {
            collectData = huntMgr.Collect;
            activatedBooks = huntMgr.ActivatedBooks;
            bagData = huntMgr.Bag;
            PayPriBuy = huntMgr.PriBuyAt != 0;    //0没有购买
            PriRewardAt = huntMgr.PriRewardAt;
            LastRcvAt = huntMgr.LastRcvAt;
            HuntStatus = huntMgr.HuntStatus;
            CurServerAt = huntMgr.CurServerAt;
            clientTIme = Time.realtimeSinceStartup; 
            AutoHunting = IsAutoHunting();
            //同步雕像
            StatueDatas.Clear();
            var huntStatues = ConfigCenter.HuntStatueCfgColl.DataItems;
            foreach (HuntStatueCfg cfg in huntStatues )
            {
                StatueEntity statueEntity = new StatueEntity(cfg);
                StatueDatas.Add(cfg.Id, statueEntity); 
            }
            
            foreach (int id in huntMgr.Statue.Keys)
            {
                StatuePer statuePer = huntMgr.Statue[id];
                if(StatueDatas.TryGetValue(id,out StatueEntity statueEntity))
                {
                    statueEntity.SetData(statuePer);
                }
            }

            //同步任务
            statueTasks = huntMgr.StatueTasks;
            //补充任务进度
            statueTasks.Add(1, DataCenter.RoleData.RoleLv);
            statueTasks.Add(6, GetStatueAllLv());
            //同步任务进度
            foreach (StatueEntity statueEntity in StatueDatas.Values)
            {
                foreach (int index in statueTasks.Keys)
                {
                    int val = statueTasks[index];
                    if ((int)statueEntity.UnlockType == index)
                        statueEntity.AddUnlockVal(val);
                } 
            }
            SyncArrow();
        }

        private void SyncArrow()
        {
            int addArrow = 0;
            foreach (StatueEntity statueEntity in StatueDatas.Values)
            { 
                if (statueEntity.Cfg.StatueAddEffectId == 3 && statueEntity.IsUnlock())
                    addArrow = statueEntity.GetEffect(statueEntity.Cfg.StatueAttachmentLv, statueEntity.Cfg.StatueAddEffect);
            }
            MaxCount = MaxCfgCount + addArrow;
        }

        //protected override void InitEventListener()
        //{
        //    DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntPrey, HandleHuntPrey);                           //狩猎
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntRecovery, HandleHuntRecovery);                   //狩猎回收
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntOrderDailyReward, HandleHuntOrderDailyReward);   //狩猎特权每日奖励领取
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntStatueUnlock, HandleHuntStatueUnlock);           //狩猎雕像解锁
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntStatueLvUp, HandleHuntStatueLvUp);               //狩猎雕像升级
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntChangeStatus, HandleHuntChangeStatus);               //狩猎状态切换
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntActiveBook, HandleHuntActiveBook);               //狩猎激活图鉴
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntStatueLvUpReward, HandleHuntStatueLvUpReward);               //狩猎雕像升级奖励
        //    DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);                    //支付
        //    DataEvent.HuntContainer.AddListener<HuntStatueUnlockType,int>(HuntEventType.StatueTrigger, HandleStatueTrigger);
        //    //
        //    DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, HandleRoleLvUp);                             //等级提升
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleRspSettleMainLevel);   //通过关卡
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleSingleArena, HandleSettleSingleArena); //竞技场
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleTrialTower, HandleTowerSettle);    //试炼塔
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSweepTrialTower, HandleTowerSweep);  //试炼塔扫荡
        //    DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntSync, HandleHuntSync);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntPrey, HandleHuntPrey);                           //狩猎
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntRecovery, HandleHuntRecovery);                   //狩猎回收
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntOrderDailyReward, HandleHuntOrderDailyReward);   //狩猎特权每日奖励领取
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntStatueUnlock, HandleHuntStatueUnlock);           //狩猎雕像解锁
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntStatueLvUp, HandleHuntStatueLvUp);               //狩猎雕像升级
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntChangeStatus, HandleHuntChangeStatus);               //狩猎状态切换
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntActiveBook, HandleHuntActiveBook);               //狩猎激活图鉴
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntStatueLvUpReward, HandleHuntStatueLvUpReward);               //狩猎雕像升级奖励
        //    DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //    DataEvent.HuntContainer.RemoveListener<HuntStatueUnlockType, int>(HuntEventType.StatueTrigger, HandleStatueTrigger);
        //    //
        //    DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, HandleRoleLvUp);                             //等级提升
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleRspSettleMainLevel);   //通过关卡
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleSingleArena, HandleSettleSingleArena); //竞技场
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleTrialTower, HandleTowerSettle);    //试炼塔
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSweepTrialTower, HandleTowerSweep);  //试炼塔扫荡
        //    DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntSync, HandleHuntSync);
        //}

        private void HandleHuntSync(IMessage message)
        {
            RspHuntSync data = message as RspHuntSync;
            if (data.Status != 0)
            {
                return;
            }
            huntMgr = data.HuntMgr;
            if (huntMgr == null)
                return;
            SyncData();
            CheckRed();
        }

        void HandleHuntStatueLvUpReward(IMessage msg)
        {
            RspHuntStatueLvUpReward data = msg as RspHuntStatueLvUpReward;
            if (data?.Status != 0)
            {
                return;
            }
            DataUtils.AddReward(data.Rewards);
            StatueEntity entity = GetStatueEntity(data.StatueId);
            entity.SetRewardLv(data.Lv);
            CheckRed();
        }

        private void HandleItemNumChange(int itemId)
        {
            //AddStatueUnlockVal(HuntStatueUnlockType.StatueItem, itemId);
        }

        void HandleTowerSweep(IMessage msg)
        {
            RspSweepTrialTower rsp = msg as RspSweepTrialTower;
            if (rsp?.Status != 0)
            {
                return;
            }
            AddStatueUnlockVal(HuntStatueUnlockType.TowerFight, rsp.SweepNum);
        }

        void HandleTowerSettle(IMessage msg)
        {
            RspBattleTrialTower rsp = msg as RspBattleTrialTower;
            if (rsp?.Status != 0)
            { 
                return;
            } 
            AddStatueUnlockVal(HuntStatueUnlockType.TowerFight, 1);
        }

        private void HandleSettleSingleArena(IMessage message)
        {
            var data = message as RspSettleSingleArena;
            if (data.Status != 0)
            { 
                return;
            }
            AddStatueUnlockVal(HuntStatueUnlockType.ArenaFight, 1);
        }

        private void AddStatueUnlockVal(HuntStatueUnlockType unlockType,int val)
        {
            foreach (StatueEntity entity in StatueDatas.Values)
            {
                if (entity.IsUnlock())
                    continue;
                if (entity.UnlockType == unlockType)
                {
                    if (unlockType == HuntStatueUnlockType.StatueLv)
                    {
                        val = GetStatueAllLv();
                        entity.SetUnlockVal(val);
                    }
                    else
                    {
                        entity.AddUnlockVal(val);
                    } 
                }
            }
            RefreshStatueUnlock();
        }


        private void HandleRspSettleMainLevel(IMessage message)
        {
            var rsp = message as RspSettleMainLevel;
            if (!rsp.IsWin)
            { 
                return;
            }
            RefreshStatueUnlock();
        }

        private void RefreshStatueUnlock()
        {
            //解锁之后才会刷新
            bool isUnlock = true;//DataUtils.CheckModuleIsOpen((int)FunctionType.Hunting);
            if (!isUnlock)
                return;
            CheckRed();
        }

        private void HandleRoleLvUp(int lv)
        {
            RefreshStatueUnlock();
        }

        private void HandleStatueTrigger(HuntStatueUnlockType type,int val)
        {
            //解锁之后才会统计
            bool isUnlock = true;//DataUtils.CheckModuleIsOpen((int)FunctionType.Hunting);
            if (!isUnlock)
                return;
        }

        private void HandlePayReward(int pendingCfgId, bool isUseCard, Rewards rewards)
        {
            RechargeCfg cfg = ConfigCenter.RechargeCfgColl.GetDataById(pendingCfgId);
            if (cfg == null || cfg.ActType != (int)RechargeActType.Hunting)
                return;
            int rechargeId = cfg.Id;
            huntMgr.PriBuyAt = GetServerTime();
            PayPriBuy = true;
            DataUtils.AddReward(rewards);
            CheckRed();
        }

        private void HandleHuntActiveBook(IMessage message)
        {
            RspHuntActiveBook data = message as RspHuntActiveBook;
            if (data.Status != 0)
            {
                return;
            }
            this.activatedBooks.Add(data.BookId);
            CheckRed();
            DataCenter.RoleData.SendSyncCampDigest();
        }

        private void HandleHuntChangeStatus(IMessage message)
        {
            RspHuntChangeStatus data = message as RspHuntChangeStatus;
            if (data.Status != 0)
            {
                return;
            }
            HuntStatus = data.HuntStatus;
        }

        private void HandleHuntStatueLvUp(IMessage message)
        {
            RspHuntStatueLvUp data = message as RspHuntStatueLvUp;
            if (data.Status != 0)
            {
                return;
            }
            //更新雕像
            if(StatueDatas.TryGetValue(data.Statue.Id,out StatueEntity entity))
                entity.SetData(data.Statue);
            DataCenter.BagData.ReduceItem(ItemConst.Sacrifice, data.ItemNum);
            AddStatueUnlockVal(HuntStatueUnlockType.StatueLv, 1);
            CheckRed();
            DataCenter.RoleData.SendSyncCampDigest();
            SyncArrow();
        }

        private void HandleHuntStatueUnlock(IMessage message)
        {
            RspHuntStatueUnlock data = message as RspHuntStatueUnlock;
            if (data.Status != 0)
            {
                return;
            }
            StatueEntity entity = GetStatueEntity(data.Statue.Id);
            entity.SetData(data.Statue);
            SyncArrow();
            CheckRed();
            DataCenter.RoleData.SendSyncCampDigest();
        }

        private void HandleHuntOrderDailyReward(IMessage message)
        {
            RspHuntOrderDailyReward data = message as RspHuntOrderDailyReward;
            if (data.Status != 0)
            {
                return;
            }
            DataUtils.AddReward(data.Rewards);
            PriRewardAt = DataCenter.RoleData.TodayZeroAt;//GetServerTime();
            CheckRed();
        }

        private void HandleHuntRecovery(IMessage message)
        {
            RspHuntRecovery data = message as RspHuntRecovery;
            if (data.Status != 0)
            {
                return;
            }
            DataUtils.AddReward(data.Rewards);
            RemoveBagData(data.Product);
            CheckRed();
        }

        private void HandleHuntPrey(IMessage message)
        {
            RspHuntPrey data = message as RspHuntPrey;
            if (data.Status != 0)
            {
                return;
            }
            //分解的不进背包
            if (data.Rewards != null)
            {
                DataUtils.AddReward(data.Rewards);
            }
            else
            {
                //添加进背包
                if (data.RewardId != 1)
                    AddBagData(data.RewardId, 1);
            }
            DataCenter.BagData.RecoverItemNum(ItemConst.HuntingArrow, data.ArrowNum);
            this.LastRcvAt = data.LastRcvAt;
            AddStatueUnlockVal(HuntStatueUnlockType.Hunting, 1);
            CheckRed();
        }

        private int huntingTime = 2;
        private int huntingMaxTime = 2;
        private void HandleTimeTick()
        {
            //计算自动恢复
            long num = DataCenter.BagData.GetItemNum(ItemConst.HuntingArrow);
            if (num < MaxCount)
            {
                long serverTime = GetServerTime();
                long result = serverTime - LastRcvAt;
                // if (result >= arrowRestore[0])
                // {
                //     LastRcvAt = GetServerTime();
                //     DataCenter.BagData.AddItem(ItemConst.HuntingArrow, arrowRestore[1]);
                // }
            }
            //自动狩猎
            if (AutoHunting && HuntStatus == 1)
            {
                huntingTime += 1;
                if (num <= 0)
                {
                    SaveAutoHunting(0);
                    return;
                }
                if(huntingTime >= huntingMaxTime)
                {
                    SendReqHuntPrey(HuntStatus);
                    huntingTime = 0;
                }
            }
        }

        public void AddBagData(int id, int num)
        {
            if (!bagData.TryGetValue(id, out int numData))
            {
                bagData.Add(id, num);
                collectData.Add(id);
            }
            else
            {
                bagData[id] = numData + num;
            }
        }

        public void RemoveBagData(IDictionary<int, int> data)
        {
            foreach (int key in data.Keys)
            {
                int num = data[key];
                if (bagData.ContainsKey(key))
                {
                    bagData[key] = bagData[key] - num;
                }
            }
        }

        public long GetBagAllCount()
        {
            int maxNum = 0;
            foreach (int key in bagData.Keys)
            {
                maxNum += bagData[key];
            }
            return maxNum;
        }

        public List<int> GetBagItems()
        {
            List<int> items = new List<int>();
            foreach (int key in bagData.Keys)
            {
                int num = bagData[key];
                if (num > 0)
                    items.Add(key);
            }
            return items;
        }

        public int GetBagItemNum(int key)
        {
            return bagData[key];
        }

        //获取背包第一个物品
        public int GetBagFirstId()
        {
            foreach (int key in bagData.Keys)
            {
                int num = bagData[key];
                if (num > 0)
                    return key;
            }
            return 0;
        }

        //获取准确的服务器时间 + -0.5s
        public long GetServerTime()
        {
            float time = Time.realtimeSinceStartup - clientTIme;
            return CurServerAt + (int)(time + 0.5f);
        }

        //获取下次恢复的时间
        public int GetNextRestoreTime()
        {
            long serverTime = GetServerTime();
            long result = serverTime - LastRcvAt;
            // return (int)(arrowRestore[0] - result);
            return 1;
        }

        //猎物是否新的
        private string huntingNewKey = "hunting_key_id_";
        public bool IsHuntingNew(int id)
        {
            return DataUtils.GetLocalPrivateIntData(huntingNewKey + id, 0) == 0;
        }
        //保存本地
        public void SaveHunting(int id)
        {
            DataUtils.SetLocalPrivateIntData(huntingNewKey + id, 1);
        }

        private void SetAutoHunting(bool val)
        {
            AutoHunting = val;
        }

        //自动狩猎本地保存
        private string autoHuntingKey = "hunting_auto_key_1";
        public void SaveAutoHunting(int val)
        {
            DataUtils.SetLocalPrivateIntData(autoHuntingKey, val);
            SetAutoHunting(val == 1);
            CheckRed();
            DataEvent.HuntContainer.TriggerEvent(HuntEventType.HuntingAuto);
        }

        public bool IsAutoHunting()
        {
            return DataUtils.GetLocalPrivateIntData(autoHuntingKey, 0) == 1;
        }

        //自动狩猎
        public void SendReqHuntPrey(int huntStatus)
        {
            ReqHuntPrey reqHuntPrey = new ReqHuntPrey();
            reqHuntPrey.HuntStatus = huntStatus;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqHuntPrey, reqHuntPrey);
        }

        //判断今天是否领取
        public bool IsGetSvipDayReward()
        {
            if(!this.PayPriBuy)
                return false;
            long serverTime = GetServerTime();
            long resultTime = serverTime - PriRewardAt;
            int datSec = 60 * 60 * 24;
            return (resultTime > datSec);
            //DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(PriRewardAt);
            //DateTime date = dateTimeOffset.Date;
            //int getDay = date.Day;
            //dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(GetServerTime());
            //date = dateTimeOffset.Date;
            //int serverDay = date.Day;
            //return getDay != serverDay;
        }

        //获取雕像
        public StatueEntity GetStatueEntity(int id)
        {
            return StatueDatas[id];
        }

        //获取雕像总等级
        public int GetStatueAllLv()
        {
            int lv = 0;
            foreach(int id in  StatueDatas.Keys)
            {
                StatueEntity statue = StatueDatas[id];
                lv += statue.Lv;
            }
            return lv;
        }
        //获取雕像激活数量
        public int GetStatueEnableNum()
        {
            int index = 0;
            foreach (int id in StatueDatas.Keys)
            {
                StatueEntity statue = StatueDatas[id];
                if (statue.IsUnlock())
                    index++;
            }
            return index;
        }

        //获取雕像所有属性
        public Dictionary<int,int> GetStatueBaseAttri()
        {
            Dictionary<int,int> attri = new Dictionary<int,int>();
            foreach (int id in StatueDatas.Keys)
            {
                StatueEntity entity = StatueDatas[id];
                if(entity.IsUnlock())
                {
                    Dictionary<int, int> baseAttr = entity.GetBaseAttr();
                    foreach (int aKey in baseAttr.Keys)
                    {
                        int val = baseAttr[aKey];
                        if(!attri.TryGetValue(aKey,out int aVal))
                            attri.Add(aKey, val);
                        else
                            attri[aKey] = aVal+val;
                    } 
                }
            }
            return attri;
        }

        //当前图鉴是否获取
        public bool IsGetCollect(int id)
        {
            return collectData.Contains(id);
        }

        //当前图鉴是否激活
        public bool IsActivatedBooks(int id)
        {
            return activatedBooks.Contains(id);
        }

        //
        private List<StatueEntity> GetStatueEntitys()
        {
            return StatueDatas.Values.ToList();
        }

        //获取狩猎所有属性
        public Dictionary<int,int> GetAllAttri()
        {
            Dictionary<int, int> dic = new Dictionary<int, int>();
            List<StatueEntity> statues = GetStatueEntitys();

            //激活图鉴
            foreach (int id in this.activatedBooks)
            {
                HuntBookCfg huntBook = ConfigCenter.HuntBookCfgColl.GetDataById(id);
                foreach (Config.Attribute attribute in huntBook.Attributes)
                {
                    if (!dic.TryGetValue(attribute.Id, out int aVal))
                        dic.Add(attribute.Id, attribute.Count);
                    else
                        dic[attribute.Id] = attribute.Count + aVal;
                }
            }

            foreach (StatueEntity item in statues)
            {
                Dictionary<int, int> attri = item.GetBaseAttr();
                if (attri == null)
                    continue;
                //同步基础属性
                foreach (int aKey in attri.Keys)
                {
                    int val = attri[aKey];
                    if (!dic.TryGetValue(aKey,out int aVal))
                        dic.Add(aKey, val);
                    else
                        dic[aKey] = val + aVal;
                }
                //同步附加属性
                attri = item.GetAppedAttr();
                foreach (int aKey in attri.Keys)
                {
                    int val = attri[aKey];
                    if (!dic.TryGetValue(aKey, out int aVal))
                        dic.Add(aKey, val);
                    else
                        dic[aKey] = val + aVal;
                } 
                //附加效果
                if(item.Cfg.StatueAddEffectId == 6)
                {
                    // int attrId = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.hunt_effectId_6_id).Value;
                    // int effect = item.GetEffect(item.Cfg.StatueAttachmentLv, item.Cfg.StatueAddEffect);
                    // if (!dic.TryGetValue(attrId, out int aVal))
                    //     dic.Add(attrId, effect);
                    // else
                    //     dic[attrId] = effect + aVal;
                }
            }
            return dic;
        }

        //红点检查
        private void CheckRed()
        {
            bool isOpen = false;//DataUtils.CheckModuleIsOpen((int)FunctionType.Hunting);
            if (!isOpen)
                return;
            bool isBookActvate = false;
            //是否有激活的图鉴
            var bookCfgs = ConfigCenter.HuntBookCfgColl.DataItems;
            foreach(HuntBookCfg cfg in bookCfgs)
            {
                //如果没有激活检查激活
                if(!this.activatedBooks.Contains(cfg.Id))
                {
                    int haveNum = 0;
                    for (int i = 0; i < cfg.BookInclude.Count; i++)
                    {
                        int prodId = cfg.BookInclude[i];
                        bool isHave = this.IsGetCollect(prodId);
                        if (isHave)
                            haveNum++;
                    }
                    if(haveNum >= cfg.BookInclude.Count)
                    {
                        isBookActvate = true;
                        break;
                    }
                }
            }
            //特权卡每日领取
            bool svipDayReward = this.IsGetSvipDayReward();
            //猎物仓库红点提示
            bool isHuntingBag = false;
            if(this.HuntStatus == 1 && !this.AutoHunting)
            {
                long num = this.GetBagAllCount();
                isHuntingBag = num > 0;
            }

            //祭祀？
            bool isStatueUnlock = false;
            foreach(StatueEntity statue in this.StatueDatas.Values)
            {
                if (statue.IsUnlock())
                    continue;
                if (statue.IsCanUnlock())
                    isStatueUnlock = true;
            }
            bool isUPLvRed = false;
            foreach (StatueEntity statue in this.StatueDatas.Values)
            {
                if (!statue.IsUnlock())
                    continue;
                if (statue.IsCanLvReward())
                    isUPLvRed = true;
            }
        }
    }
}