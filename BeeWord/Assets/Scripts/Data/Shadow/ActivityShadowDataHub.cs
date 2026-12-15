using System;
using System.Collections.Generic;
using Google.Protobuf;
using Slot.Config;
using Qd.Proto;
using SP.Base;
using SP.Framework;
using Google.Protobuf.Collections;

// ReSharper disable All

namespace Slot.Data
{
    public class ActivityShadowDataHub : BaseDynamicActivityDataHub
    {
        public override ActivityType ActType => ActivityType.Shadow;

        public List<NormalRankInfo> RankInfos { private set; get; } // 排行榜信息
        public RankSelfInfo RankSelfInfo { private set; get; } // 自己的排名信息
        public MapField<int, CampDigestDetail> RankRoleDetailList { get; private set; } //前3玩家详细信息

        public int m_energy; //精力
        public int m_floor; //层数
        private List<int> m_boxIdList; //宝箱id
        private int m_exploreCd; //探索倒计时
        private int m_killMonsterNum; //击杀的怪物数量
        private ShadowEvent m_CurShadowEvent; //当前触发的事件
        private bool m_allowExplore = true; //可以探索
        private int m_staminaCd; //体力恢复cd
        private Dictionary<int, int> m_eventGiftDic; //流浪商人礼包购买情况
        private Dictionary<int, int> m_giftDic; //礼包购买情况
        private int m_eventGiftCd; //流浪商人倒计时
        private Dictionary<int, long> totalAttr; //人物加上buff后的Attr
        private int m_selfRank; //自己的排名
        private long m_selfScore; //自己的分数
        private MarkEntity m_selfMark; //标记的玩家
        private int m_assistNum; //协助次数
        private Dictionary<int, int> m_helpCd; // 当前标记的helpCd
        private int timerId; // 计时器id

        public long Stamina //体力
        {
            get => DataCenter.BagData.GetItemNum(ItemConst.ShadowStaminaID);
        }
        public int Energy //精力
        {
            get => m_energy;
            set
            {
                // if (Floor == 3 && m_energy > value)
                // {
                //     if (value != 0 && m_energy != 0)
                // }

                m_energy = value;
            }
        }
        public int Floor
        {
            get => m_floor;
            private set => m_floor = value;
        }
        public List<int> BoxIdList
        {
            get => m_boxIdList;
            set => m_boxIdList = value;
        }
        public int ExploreCd
        {
            get => m_exploreCd;
            set => m_exploreCd = value;
        }
        public int KillMonsterNum
        {
            get => m_killMonsterNum;
            set => m_killMonsterNum = value;
        }
        public ShadowEvent CurShadowEvent
        {
            get => m_CurShadowEvent;
            set => m_CurShadowEvent = value;
        }
        public bool AllowExplore
        {
            get => m_allowExplore;
            set => m_allowExplore = value;
        }
        public int StaminaCd
        {
            get => m_staminaCd;
            set => m_staminaCd = value;
        }
        public Dictionary<int, int> EventGiftDic
        {
            get => m_eventGiftDic;
            set => m_eventGiftDic = value;
        }
        public Dictionary<int, int> GiftDic
        {
            get => m_giftDic;
            set => m_giftDic = value;
        }
        public int EventGiftCd
        {
            get => m_eventGiftCd;
            set => m_eventGiftCd = value;
        }
        public Dictionary<int, long> TotalAttr
        {
            get => totalAttr;
            set => totalAttr = value;
        }
        public int SelfRank
        {
            get => m_selfRank;
            set => m_selfRank = value;
        }
        public long SelfScore
        {
            get => m_selfScore;
            set => m_selfScore = value;
        }
        public MarkEntity SelfMark
        {
            set => m_selfMark = value;
            get => m_selfMark;
        }
        public int AssistNum
        {
            set => m_assistNum = value;
            get => m_assistNum;
        }
        public Dictionary<int, int> HelpCdDic
        {
            set => m_helpCd = value;
            get => m_helpCd;
        }

        private int exploreCdSid; //探索倒计时sid
        private int staminaCdSid; //体力恢复sid
        private int eventGiftCdSid; //流浪商人sid
        private bool exploreRP; //可以探索的红点是否已经触发过了

        //protected override void InitData()
        //{
        //    CurShadowEvent = null;
        //    if (RankInfos == null) RankInfos = new List<NormalRankInfo>();
        //    else RankInfos.Clear();

        //    if (GiftDic == null) GiftDic = new Dictionary<int, int>();
        //    else GiftDic.Clear();

        //    UnScheduleTimer();
        //}

        //protected override void ClearData()
        //{
        //    base.ClearData();
        //    GiftDic.Clear();
        //    UnScheduleTimer();
        //}

        protected override bool CheckOpen()
        {
            return true;//DataUtils.CheckModuleIsOpen((int)FunctionType.Shadow);
        }

        public override void HandleSync(RspSync syncData)
        {
            exploreRP = false;
            SetActivityData(syncData.ActivityMgr.All);
            //var data = syncData.ActShadowMgr;
            //SetShadowMgr(data, true);
        }

        public override void AfterSync()
        {
        }

        public void SetShadowMgr(ActShadowMgr data, bool firstLogin = false)
        {
            if (data == null)
            {
                return;
            }

            // if (Floor == 3 && data.Floor == 2) //精力用完了 踢回第二层
            //     {
            //         DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.ShadowEnergyOver);
            //     }

            try
            {
                Floor = data.Floor < 1 ? 1 : data.Floor;
                KillMonsterNum = data.KillBoss;
                AllowExplore = true;//data.CanExplore;
                Energy = data.SelfPower;
                AssistNum = data.CanHelpNum;
                SetExploreCd();
                SetShadowEvent(data.Event);
                SetBoxIds(data.BoxIds);
                SetStaminaCd(data.TPowerCd);
                SetEventGiftCd(data.EventGiftCd);
                SetEventGiftDic(data.EventGift);
                SetGiftDic(data.Gifts);
                SetStamina(data.TPower);
                SetBuff(data.BuffIds);
                SetSelf(data.RankSelfInfo);
                SetHelpCd(data.HelpCd);

                RefreshNextLevelRP();
                RefreshBoxRP();
                RefreshGiftRP();
                RefreshExploreRP();

                CreateScheduleTimer();

                DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.ShadowDataChange);

            }
            catch (Exception e)
            {
                RELog.LogError(e.ToString());
            }

            // if (!firstLogin && Floor == 3 && Energy <= 0)
            // {
            //     SendNextEventShadow(ActId);
            // }
        }

        public void SetExploreCd()
        {
            UnCreateExploreCd();

            ExploreCd = DataCenter.DayTimeData.crossDayRefreshCd;

            if (ExploreCd < 0)
            {
                return;
            }

            exploreCdSid = RETime.Instance.CreateSchedule(() =>
            {
                ExploreCd = DataCenter.DayTimeData.crossDayRefreshCd;
                if (ExploreCd <= 0)
                {
                    UnCreateExploreCd();
                    SendSyncShadow(ActId);
                }
            }, 1, true);

            void UnCreateExploreCd()
            {
                if (exploreCdSid != 0)
                {
                    RETime.Instance.UnSchedule(exploreCdSid);
                    exploreCdSid = 0;
                }
            }
        }

        public void SetStaminaCd(int cd)
        {
            // UnCreateStaminaCd();

            StaminaCd = cd;

            if (StaminaCd <= 0)
            {
                return;
            }

            // staminaCdSid = RETime.Instance.CreateSchedule(() =>
            // {
            //     StaminaCd--;
            //     if (StaminaCd <= 0)
            //     {
            //         SendRestoreTpower(ActId);
            //         UnCreateStaminaCd();
            //     }
            // }, 1, true);

            // void UnCreateStaminaCd()
            // {
            //     if (staminaCdSid != 0)
            //     {
            //         RETime.Instance.UnSchedule(staminaCdSid);
            //         staminaCdSid = 0;
            //     }
            // }
        }

        public void SetEventGiftCd(int cd)
        {
            UnCreateGiftCd();

            EventGiftCd = cd;

            if (EventGiftCd <= 0)
            {
                return;
            }

            eventGiftCdSid = RETime.Instance.CreateSchedule(() =>
            {
                EventGiftCd--;
                if (EventGiftCd <= 0)
                {
                    UnCreateGiftCd();
                }
            }, 1, true);

            void UnCreateGiftCd()
            {
                if (eventGiftCdSid != 0)
                {
                    RETime.Instance.UnSchedule(eventGiftCdSid);
                    eventGiftCdSid = 0;
                }
            }
        }

        public void SetBoxIds(IList<int> data)
        {
            BoxIdList ??= new List<int>();
            BoxIdList.Clear();
            foreach (var item in data)
            {
                BoxIdList.Add(item);
            }
        }

        public void SetShadowEvent(shadowEvent data)
        {
            if (data == null || data.EventId == 0)
            {
                CurShadowEvent = null;
                return;
            }

            var cfg = ConfigCenter.ActivityShadowEventCfgColl.GetDataById(data.EventId);
            switch (cfg.Type)
            {
                case (int)ShadowEvent.EventEnum.Monster:
                    CurShadowEvent = new MonsterShadowEvent(data);
                    break;
                case (int)ShadowEvent.EventEnum.Hole:
                    CurShadowEvent = new HoleShadowEvent(data);
                    break;
                case (int)ShadowEvent.EventEnum.Box:
                    CurShadowEvent = new BoxShadowEvent(data);
                    break;
                case (int)ShadowEvent.EventEnum.Shop:
                    CurShadowEvent = new ShopShadowEvent(data);
                    break;
                case (int)ShadowEvent.EventEnum.Pvp:
                    CurShadowEvent = new PvpShadowEvent(data);
                    break;
            }
        }

        public void SetEventGiftDic(IDictionary<int, int> data)
        {
            EventGiftDic ??= new Dictionary<int, int>();
            EventGiftDic.Clear();
            foreach (var item in data)
            {
                EventGiftDic.Add(item.Key, item.Value);
            }

            EventGiftSoldOut();
        }

        public void SetGiftDic(IDictionary<int, int> data)
        {
            GiftDic ??= new Dictionary<int, int>();
            GiftDic.Clear();
            foreach (var item in data)
            {
                GiftDic.Add(item.Key, item.Value);
            }
        }

        public void SetStamina(int totalStamina)
        {
            long old = DataCenter.BagData.GetItemNum(ItemConst.ShadowStaminaID);
            DataCenter.BagData.RecoverItemNum(ItemConst.ShadowStaminaID, totalStamina);
            long reduceNum = old - totalStamina;
            if (reduceNum > 0)
            {
                DataEvent.ActivityAgencyTaskContainer.TriggerEvent(ActivityAgencyEventType.DoTask, ActivityAgencyTaskType.ActShadowCostPower, (int)reduceNum);
            }

            // var num = DataCenter.BagData.GetItemNum(ItemConst.ShadowStaminaID);
            // if (totalStamina == num)
            //     return;
            // if (totalStamina > num)
            //     DataCenter.BagData.AddItem(ItemConst.ShadowStaminaID, totalStamina - num);
            // else
            //     DataCenter.BagData.ReduceItem(ItemConst.ShadowStaminaID, num - totalStamina);
        }

        public void SetBuff(IDictionary<int, int> data)
        {
            data ??= new Dictionary<int, int>();
            List<ItemCfg> list = new List<ItemCfg>();
            ConfigCenter.ItemCfgColl.GetDataItems(item => item.ShowType == (int)ItemShowType.Amulet, list);
            foreach (var item in list)
            {
                data.TryGetValue(item.Id, out var value);
                DataCenter.BagData.RecoverItemNum(item.Id, value);
            }
        }

        public void SetSelf(RankSelfInfo data)
        {
            if (data == null)
                return;
            SelfScore = data.Score;
            SelfRank = data.Index;
        }

        public void SetMark(ActShadowDefFlag data)
        {
            if (data == null)
                return;
            SelfMark = new MarkEntity(data);
        }

        public void SetHelpCd(IDictionary<int, int> data)
        {
            HelpCdDic ??= new Dictionary<int, int>();
            HelpCdDic.Clear();

            if (DataUtils.IsNull(data)) return;

            foreach (var item in data)
            {
                HelpCdDic.Add(item.Key, item.Value);
            }
        }

        public void EventGiftSoldOut()
        {
            if (EventGiftCd > 0)
            {
                var packageCfgs = ConfigCenter.PackageCfgColl.GetDataByRule((int)PackageRuleType.ActShadowEventGift);
                if (packageCfgs != null)
                {
                    foreach (var item in packageCfgs)
                    {
                        EventGiftDic.TryGetValue(item.Id, out int buyTimes);
                        if (buyTimes < item.BuyLimit)
                        {
                            return;
                        }
                    }
                }
            }

            EventGiftCd = 0; //礼包售罄
        }

        public void RefreshExploreRP()
        {
           
        }

        public void RefreshNextLevelRP()
        {
           
        }

        public void RefreshBoxRP()
        {
            

        }

        private void RefreshGiftRP()
        {
           

        }

        private void CreateScheduleTimer()
        {
            UnScheduleTimer();
            timerId = RETime.Instance.CreateSchedule(() =>
            {
                int roleId = DataCenter.RoleData.CurRole.Id;
                if (HelpCdDic != null && HelpCdDic.ContainsKey(roleId))
                {
                    int cd = HelpCdDic[roleId];
                    cd--;
                    if (cd < 0) cd = 0;
                    HelpCdDic[roleId] = cd;
                }
            }, 1, true);
        }

        private void UnScheduleTimer()
        {
            if (timerId != 0)
            {
                RETime.Instance.UnSchedule(timerId);
                timerId = 0;
            }
        }

        //protected override void InitEventListener()
        //{
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncShadow, HandleSyncShadow);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspNextEventShadow, HandleNextEventShadow);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDoEventShadow, HandleDoEventShadow);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRankShadow, HandleRankShadow);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspNextFloorShadow, HandleNextFloorShadow);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleLogShadow, HandleBattleLog);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspOpenFolderBoxShadow, HandleOpenFolderBox);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRestoreTpowerShadow, HandleRestoreTpower);
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        //    // DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);
        //    // DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        //    DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreeShadow, HandleRspDrawFreeShadow);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleShadow, HandleSettleShadow);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUseItem, HandleUseItem);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncCampDigestBuffShadow, HandleSyncCampDigestBuffShadow);
        //    DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemChanged);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFlagShadow, HandleFlagShadow);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleSettleFlagShadow, HandleBattleSettleFlagShadow);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncFlagCampShadow, HandleSyncFlagCampShadow);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookOneFlagInfoShadow, HandleLookOneFlagInfoShadow);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncShadow, HandleSyncShadow);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspNextEventShadow, HandleNextEventShadow);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDoEventShadow, HandleDoEventShadow);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRankShadow, HandleRankShadow);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspNextFloorShadow, HandleNextFloorShadow);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleLogShadow, HandleBattleLog);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspOpenFolderBoxShadow, HandleOpenFolderBox);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRestoreTpowerShadow, HandleRestoreTpower);
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        //    // DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);
        //    // DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        //    DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreeShadow, HandleRspDrawFreeShadow);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleShadow, HandleSettleShadow);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUseItem, HandleUseItem);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncCampDigestBuffShadow, HandleSyncCampDigestBuffShadow);
        //    DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemChanged);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFlagShadow, HandleFlagShadow);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleSettleFlagShadow, HandleBattleSettleFlagShadow);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncFlagCampShadow, HandleSyncFlagCampShadow);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookOneFlagInfoShadow, HandleLookOneFlagInfoShadow);
        //}

        private void HandleSyncShadow(IMessage message)
        {
            var data = message as RspSyncShadow;
            if (data.Status == 0)
            {
                SetShadowMgr(data.Data);
            }
        }

        private void HandleNextEventShadow(IMessage message)
        {
            var data = message as RspNextEventShadow;
            if (data.Status == 0)
            {
                SetShadowMgr(data.Data);
            }
        }

        private void HandleDoEventShadow(IMessage message)
        {
            var data = message as RspDoEventShadow;
            if (data.Status == 0)
            {
                SetShadowMgr(data.Data);
                DataUtils.AddReward(data.Rewards);
            }
        }

        private void HandleRankShadow(IMessage message)
        {
            var data = message as RspRankShadow;
            if (data.Status == 0)
            {
                RankInfos.Clear();
                RankInfos.AddRange(data.RankList);
                RankSelfInfo = data.RankSelfInfo;
                RankRoleDetailList = data.RoleDetailList;
            }
        }

        private void HandleNextFloorShadow(IMessage message)
        {
            var data = message as RspNextFloorShadow;
            if (data.Status == 0)
            {
                if (data.IsUsePassItem)
                {
                    var cfg = ConfigCenter.ActivityShadowMapCfgColl.GetDataById(Floor);
                    DataCenter.BagData.ReduceItem(ItemConst.ShadowScrollID, cfg.ExploreCost);
                }

                SetShadowMgr(data.Data);
            }
        }

        private void HandleBattleLog(IMessage message)
        {
            var data = message as RspBattleLogShadow;
            if (data.Status == 0)
            {
            }
        }

        private void HandleOpenFolderBox(IMessage message)
        {
            var data = message as RspOpenFolderBoxShadow;
            if (data.Status == 0)
            {
                var cfg = ConfigCenter.ActivityShadowEventBoxCfgColl.GetDataById(BoxIdList[data.BoxIndex]);
                DataCenter.BagData.ReduceItem(cfg.Item, 1);
                DataUtils.AddReward(data.Rewards);
                SetShadowMgr(data.Data);
                BoxIdList[data.BoxIndex] = 0;

                RefreshBoxRP();
            }
        }

        private void HandleRestoreTpower(IMessage message)
        {
            var data = message as RspRestoreTpowerShadow;
            if (data.Status == 0)
            {
                SetStaminaCd(data.TPowerCd);
                SetStamina(data.TPower);
            }
        }

        public void HandleCrossDay()
        {
            GiftDic.Clear();
            RefreshGiftRP();
            exploreRP = false;

            int maxValue = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_shadow_power_max).Value;
            if (Stamina < maxValue)
            {
                DataCenter.BagData.RemoveItem(ItemConst.ShadowStaminaID);
                DataCenter.BagData.AddItem(ItemConst.ShadowStaminaID, maxValue);
            }
        }

        // private void HandleRspSyncActivity(IMessage message)
        // {
        //     var data = message as RspSyncActivity;
        //     if (data.Status != 0)
        //     {
        //         return;
        //     }

        //     UpdateActivityData(data.All);
        //     SendSyncShadow(ActId);
        // }

        // private void HandleActivityEnd(int actId)
        // {
        //     if (ActId == actId)
        //     {
        //         SendSyncShadow(ActId);
        //     }
        // }

        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }

            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActShadowGift || packageCfg.Rule == (int)PackageRuleType.ActShadowEventGift)
            {
                DataUtils.AddReward(rewards);
                RecordShopBuyTime(packageCfg.Id);
            }
        }

        private void HandleRspDrawFreeShadow(IMessage message)
        {
            var data = message as RspDrawFreeShadow;
            if (data.Status != 0 )
            {
                return;
            }

            DataUtils.AddReward(data.Rewards);
            RecordShopBuyTime(data.PkId);
            RefreshGiftRP();
        }

        private void RecordShopBuyTime(int packageCfgId)
        {
            var package = ConfigCenter.PackageCfgColl.GetDataById(packageCfgId);
            if (package.Rule == (int)PackageRuleType.ActShadowGift)
            {
                if (GiftDic.ContainsKey(packageCfgId))
                {
                    GiftDic[packageCfgId]++;
                }
                else
                {
                    GiftDic.Add(packageCfgId, 1);
                }
            }
            else if (package.Rule == (int)PackageRuleType.ActShadowEventGift)
            {
                if (EventGiftDic.ContainsKey(packageCfgId))
                {
                    EventGiftDic[packageCfgId]++;
                }
                else
                {
                    EventGiftDic.Add(packageCfgId, 1);
                }

                EventGiftSoldOut();
            }
        }

        private void HandleSettleShadow(IMessage message)
        {
            var data = message as RspSettleShadow;
            if (data.Status == 0)
            {
                DataUtils.AddReward(data.Rewards);
                SetStaminaCd(data.TPowerCd);
                SetStamina(data.TPower);
            }
        }

        private void HandleUseItem(IMessage message)
        {
            var data = message as RspUseItem;
            if (data.Status == 0)
            {
                if (data.ItemId == ItemConst.ShadowSpinachID)
                {
                    SendRestoreTpower(ActId);
                }
            }
        }

        private void HandleSyncCampDigestBuffShadow(IMessage message)
        {
            var data = message as RspSyncCampDigestBuffShadow;
            if (data.Status == 0)
            {
                TotalAttr ??= new Dictionary<int, long>();
                totalAttr.Clear();
                if (data.Digest == null || data.Digest.Leader == null || data.Digest.Leader.Attrs == null)
                    return;
                foreach (var item in data.Digest.Leader.Attrs)
                    TotalAttr.Add(item.Key, item.Value);

                return;
            }
        }


        private void HandleItemChanged(int id)
        {
            if (id == ItemConst.ShadowChestID || id == ItemConst.ShadowBoxID)
                RefreshBoxRP();
        }

        // private void HandleNewTask()
        // {
        //     if (Open)
        //     {
        //         exploreRP = false;
        //         SendSyncShadow(ActId);
        //     }
        // }

        private void HandleFlagShadow(IMessage message)
        {
            var data = message as RspFlagShadow;
            if (data.Status == 0)
            {
                SetShadowMgr(data.Data);
                SetMark(data.New);
            }
        }

        private void HandleBattleSettleFlagShadow(IMessage message)
        {
            var data = message as RspBattleSettleFlagShadow;
            if (data.Status == 0)
            {
                DataUtils.AddReward(data.Rewards);
                SetStaminaCd(data.TPowerCd);
                SetStamina(data.TPower);
            }
        }

        private void HandleSyncFlagCampShadow(IMessage message)
        {
            var data = message as RspSyncFlagCampShadow;
            if (data.Status == 0)
            {
                TotalAttr ??= new Dictionary<int, long>();
                totalAttr.Clear();
                if (data.Digest == null || data.Digest.Leader == null || data.Digest.Leader.Attrs == null)
                    return;
                foreach (var item in data.Digest.Leader.Attrs)
                    TotalAttr.Add(item.Key, item.Value);

                return;
            }
        }

        private void HandleLookOneFlagInfoShadow(IMessage message)
        {
            var data = message as RspLookOneFlagInfoShadow;
            if (data.Status == 0)
            {
                if (data.One != null)
                {
                    SetMark(data.One);
                    SelfMark?.SetRoleInfo(data.AllDigest);
                }
            }
        }

        public void SendRestoreTpower(int actId)
        {
            var data = new ReqRestoreTpowerShadow();

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRestoreTpowerShadow, data);
        }

        public void SendSyncShadow(int actId)
        {
            if (!Open)
                return;

            var data = new ReqSyncShadow();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncShadow, data);
        }

        public void SendNextEventShadow(int actId)
        {
            var data = new ReqNextEventShadow();

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqNextEventShadow, data);
        }

        public Dictionary<int, long> GetMonsterAttr(int monsterId)
        {
            var dict = GetMonsterOriginAttr(monsterId);
            
            return dict;
        }

        public Dictionary<int, long> GetMonsterOriginAttr(int monsterId)
        {
            var dict = new Dictionary<int, long>();
           
            return dict;
        }
    }
}