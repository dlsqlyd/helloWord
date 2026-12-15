/*
 * 古堡争夺战活动数据模块
 */

using System;
using System.Collections.Generic;
using Google.Protobuf;
using Slot.Config;
using Qd.Proto;

namespace Slot.Data
{
    public class ActivityCastleDataHub : BaseDynamicActivityDataHub
    {
        public override ActivityType ActType => ActivityType.Castle;

        public bool isBuyVip { get; private set; } // 是否购买豪华版礼包

        public Dictionary<int, int> shopBuyDic; // 礼包购买信息 k-packageId

        /// <summary>古堡争夺战每日免费挑战次数</summary>
        public int DayFreeChallengeTimes => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_castle_fight_num).Value;

        /// <summary>古堡争夺战收益结算时间（多长时间结算一次收益，单位：秒）</summary>
        public int InComeSecond => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_castle_fight_income).Value;

        private Dictionary<int, ActivityCastleOrderEntity> dicOrderEntities; // 古堡令列表数据

        public RechargeCfg orderVipRechargeCfg { get; private set; } // 购买古堡令VIP充值配置表

        public List<PackageCfg> giftPackageCfgs { get; private set; } // 礼包配置表

        public List<NormalRankInfo> rankList { get; private set; } // 榜单
        public RankSelfInfo rankSelfInfo { get; private set; } // 个人排名

        public int curCastleId { get; private set; } // 当前所在古堡Id
        public int curFightCastleId { get; set; } // 当前挑战古堡Id

        public int needCostTicket => 1; // 加入古堡消耗门票数量

        public int curChallengeJoinCastleId { get; private set; } // 当前开始挑战的古堡

        private Dictionary<int, int> dicCastleNum; // 古堡当前人数

        private int usedFreeTime; // 使用过的免费挑战次数

        private List<BattlePassCfg> battlepassCfgs;

        private CampDigestDetail curPVPCharacterDetail;

        //protected override void InitData()
        //{
        //    if (shopBuyDic == null) shopBuyDic = new Dictionary<int, int>();
        //    else shopBuyDic.Clear();

        //    if (dicOrderEntities == null) dicOrderEntities = new Dictionary<int, ActivityCastleOrderEntity>();
        //    else dicOrderEntities.Clear();

        //    if (giftPackageCfgs == null) giftPackageCfgs = new List<PackageCfg>();
        //    else giftPackageCfgs.Clear();

        //    if (dicCastleNum == null) dicCastleNum = new Dictionary<int, int>();
        //    else dicCastleNum.Clear();

        //    if (battlepassCfgs == null) battlepassCfgs = new List<BattlePassCfg>();
        //    else battlepassCfgs.Clear();

        //    if (rankList == null) rankList = new List<NormalRankInfo>();
        //    else rankList.Clear();
        //}

        public override void HandleSync(RspSync syncData)
        {
            RemoveTimeSchedule();

            var activityData = syncData.ActivityMgr;
            if (activityData == null) return;

            SetActivityData(activityData.All);
            DataCenter.AllActivityData.RegisterBaseActivityData(this);
        }

        protected override void OnDataChanged()
        {
            giftPackageCfgs.Clear();
            ConfigCenter.PackageCfgColl.GetDataItems(p => p.ActivityId == ActId, giftPackageCfgs);
            giftPackageCfgs.Sort((a, b) => a.RuleLevel.CompareTo(b.RuleLevel));

            var orderRechageList = ConfigCenter.RechargeCfgColl.GetDataByActType((int)RechargeActType.ActCastleOrder);
            if (orderRechageList?.Count > 0) orderVipRechargeCfg = orderRechageList[orderRechageList.Count - 1];
        }

        protected override void OnActivityEnd()
        {
            DataCenter.BagData.RemoveItem(ItemConst.ActCastleScore); // 活动结束积分清零
            CheckChallengeRedPoint();
            CheckOrderRedPoint();
        }

        public int GetRemainFreeTime()
        {
            int time = DayFreeChallengeTimes - usedFreeTime;
            if (time < 0) time = 0;
            return time;
        }

        private void InitServerData(ActCastleMgr data)
        {
            shopBuyDic.Clear();
            dicCastleNum.Clear();

            curCastleId = data.CastleId;
            usedFreeTime = data.FreeFight;
            isBuyVip = data.IsBuy;

            if (data.Shop != null)
            {
                foreach (var item in data.Shop) shopBuyDic.Add(item.Key, item.Value);
            }

            if (data.PeopleIn != null)
            {
                foreach (var person in data.PeopleIn) dicCastleNum.Add(person.Key, person.Value);
            }

            InitOrderData();
            foreach (var item in dicOrderEntities)
            {
                int id = item.Key;
                var entity = item.Value;

                if (data.BaseGift != null && data.BaseGift.ContainsKey(id))
                {
                    entity.SetState(ActAgencyRewardState.GotNormal);
                }
                if (data.VipGift != null && data.VipGift.ContainsKey(id))
                {
                    entity.SetState(ActAgencyRewardState.GotVip);
                }
            }
            CheckOrderRedPoint();
            CheckChallengeRedPoint();
        }

        public int GetCastleNum(int id)
        {
            dicCastleNum.TryGetValue(id, out var num);
            return num;
        }

        private void RecordBuyGiftTimesByPackageId(int packageId)
        {
            if (shopBuyDic.ContainsKey(packageId))
            {
                shopBuyDic[packageId]++;
            }
            else shopBuyDic.Add(packageId, 1);
        }

        private void InitOrderData()
        {
            battlepassCfgs.Clear();
            long scoreNum = DataCenter.BagData.GetItemNum(ItemConst.ActCastleScore);
            ConfigCenter.BattlePassCfgColl.GetDataItems(c => c.Type == (int)BattlePassType.ActCastle, battlepassCfgs);
            for (int i = 0; i < battlepassCfgs.Count; i++)
            {
                var cfg = battlepassCfgs[i];
                int key = cfg.RewardLv;
                if (dicOrderEntities.TryGetValue(key, out var orderEntity))
                {
                    orderEntity.Reset();
                }
                else
                {
                    orderEntity = new ActivityCastleOrderEntity(cfg);
                    dicOrderEntities.Add(key, orderEntity);
                }

                if (scoreNum >= orderEntity.conditionVal) orderEntity.SetState(ActAgencyRewardState.CanGet);
            }
        }

        public List<ActivityCastleOrderEntity> GetOrderEntities(bool sort = true)
        {
            List<ActivityCastleOrderEntity> temp = new List<ActivityCastleOrderEntity>();
            foreach (var item in dicOrderEntities)
            {
                temp.Add(item.Value);
            }

            if (sort) temp.Sort((a, b) => a.level.CompareTo(b.level));
            return temp;
        }

        public bool CheckCastleIsFull(int castleId)
        {
            int nowNum = GetCastleNum(castleId);
            var cfg = ConfigCenter.ActivityCastleFightCfgColl.GetDataById(castleId);
            if (cfg != null) return nowNum >= cfg.NumLimit;
            return true;
        }

        public int GetPackageBuyTimes(int pkgId)
        {
            shopBuyDic.TryGetValue(pkgId, out int buyTimes);
            return buyTimes;
        }

        // 调查令红点
        private void CheckOrderRedPoint()
        {
            if (!Open)
            {
                return;
            }

            bool bShowRedPoint = false;
            foreach (var item in dicOrderEntities)
            {
                var entity = item.Value;
                if (entity.state == ActAgencyRewardState.CanGet || (entity.state == ActAgencyRewardState.GotNormal && isBuyVip))
                {
                    bShowRedPoint = true;
                    break;
                }
            }

        }

        // 挑战次数红点
        private void CheckChallengeRedPoint()
        {
            if (!Open)
            {
                return;
            }

            int remainFreeTime = GetRemainFreeTime();
            long ticketNum = DataCenter.BagData.GetItemNum(ItemConst.ActCastleTicket);
            bool bShowRedPoint = remainFreeTime > 0 || ticketNum >= needCostTicket;
        }

        //protected override void InitEventListener()
        //{
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
        //    DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, HandleRoleLvUp);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleRspSettleMainLevel);
        //    DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);

        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActCastle, HandleRspSyncActCastle);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMatchPvpCastle, HandleRspMatchPvpCastle);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBtSettlePveCastle, HandleRspBtSettlePveCastle);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBtSettlePvpCastle, HandleRspBtSettlePvpCastle);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncScoreCastle, HandleRspSyncScoreCastle);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookRankCastle, HandleRspLookRankCastle);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspJoinCastle, HandleRspJoinCastle);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspInitMonsterCastle, HandleRspInitMonsterCastle);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFirstJoinCastle, HandleRspFirstJoinCastle);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspCastlePassReward, HandleRspCastlePassReward);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
        //    DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, HandleRoleLvUp);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleRspSettleMainLevel);
        //    DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);

        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActCastle, HandleRspSyncActCastle);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMatchPvpCastle, HandleRspMatchPvpCastle);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBtSettlePveCastle, HandleRspBtSettlePveCastle);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBtSettlePvpCastle, HandleRspBtSettlePvpCastle);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncScoreCastle, HandleRspSyncScoreCastle);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookRankCastle, HandleRspLookRankCastle);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspJoinCastle, HandleRspJoinCastle);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspInitMonsterCastle, HandleRspInitMonsterCastle);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFirstJoinCastle, HandleRspFirstJoinCastle);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspCastlePassReward, HandleRspCastlePassReward);
        //}

        private void HandleCrossDay()
        {
            usedFreeTime = 0;
            shopBuyDic.Clear();
        }

        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(id);
            if (rechargeCfg != null && rechargeCfg.ActType == (int)RechargeActType.ActCastleOrder) // 购买古堡令VIP
            {
                isBuyVip = true;
                DataUtils.AddReward(rewards);
                CheckOrderRedPoint();
                return;
            }

            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }

            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActCastleGift)
            {
                DataUtils.AddReward(rewards);
                RecordBuyGiftTimesByPackageId(packageCfg.Id);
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
            RecordBuyGiftTimesByPackageId(data.PkgId);
        }

        private void HandleRoleLvUp(int level)
        {
            CheckOrderRedPoint();
            CheckChallengeRedPoint();
        }

        private void HandleRspSettleMainLevel(IMessage message)
        {
            var rsp = message as RspSettleMainLevel;
            if (!rsp.IsWin)
            {
                //什么都不处理 服务器打点试用
                return;
            }
            if (rsp?.Status != 0)
                return;

            CheckOrderRedPoint();
            CheckChallengeRedPoint();
        }

        private void HandleItemNumChange(int itemId)
        {
            if (itemId == ItemConst.ActCastleScore)
            {
                long num = DataCenter.BagData.GetItemNum(itemId);
                foreach (var item in dicOrderEntities)
                {
                    var entity = item.Value;
                    if (num >= entity.conditionVal && entity.state == ActAgencyRewardState.NotArrive) entity.SetState(ActAgencyRewardState.CanGet);
                }

                CheckOrderRedPoint();
                CheckChallengeRedPoint();
            }
        }

        private void HandleRspSyncActivity(IMessage message)
        {
            var data = message as RspSyncActivity;
            if (data.Status != 0)
            {
                return;
            }
            SetActivityData(data.All);
        }

        private void HandleRspSyncActCastle(IMessage message)
        {
            var data = message as RspSyncActCastle;
            if (data.Status != 0) return;

            InitServerData(data.Info);
        }

        private void HandleRspMatchPvpCastle(IMessage message)
        {
            var data = message as RspMatchPvpCastle;
            if (data.Status != 0) return;
            curPVPCharacterDetail = data.CampDigest;
        }

        private void HandleRspBtSettlePveCastle(IMessage message)
        {
            var data = message as RspBtSettlePveCastle;
            if (data.Status != 0) return;

            DataUtils.AddReward(data.Rewards);

            int remainFreeTimes = GetRemainFreeTime();
            if (remainFreeTimes == 0) DataCenter.BagData.ReduceItem(ItemConst.ActCastleTicket, needCostTicket);

            InitServerData(data.Info);
        }

        private void HandleRspBtSettlePvpCastle(IMessage message)
        {
            var data = message as RspBtSettlePvpCastle;
            if (data.Status == 0 || data.Status == 4)
            {
                DataUtils.AddReward(data.Rewards);

                int remainFreeTimes = GetRemainFreeTime();
                if (remainFreeTimes == 0) DataCenter.BagData.ReduceItem(ItemConst.ActCastleTicket, needCostTicket);

                InitServerData(data.Info);
            }
        }

        private void HandleRspSyncScoreCastle(IMessage message)
        {
            var data = message as RspSyncScoreCastle;
            if (data.Status != 0) return;

            DataCenter.BagData.RemoveItem(ItemConst.ActCastleScore);
            DataCenter.BagData.AddItem(ItemConst.ActCastleScore, data.Score);

            foreach (var item in dicOrderEntities)
            {
                int id = item.Key;
                var entity = item.Value;

                bool bArrive = data.Score >= entity.conditionVal;
                if (bArrive && entity.state == ActAgencyRewardState.NotArrive) entity.SetState(ActAgencyRewardState.CanGet);
            }


            CheckOrderRedPoint();
            CheckChallengeRedPoint();
        }

        private void HandleRspLookRankCastle(IMessage message)
        {
            var data = message as RspLookRankCastle;
            if (data.Status != 0) return;

            rankList?.Clear();
            for (int i = 0; i < data.RankList?.Count; i++)
            {
                rankList.Add(data.RankList[i]);
            }
            rankSelfInfo = data.RankSelfInfo;
        }

        private void HandleRspJoinCastle(IMessage message)
        {
            var data = message as RspJoinCastle;
            if (data.Status != 0) return;

            InitServerData(data.Info);
        }

        private void HandleRspInitMonsterCastle(IMessage message)
        {
            var data = message as RspInitMonsterCastle;
            if (data.Status == 0) curChallengeJoinCastleId = data.JoinCastleId;
        }

        private void HandleRspFirstJoinCastle(IMessage message)
        {
            var data = message as RspFirstJoinCastle;
            if (data.Status != 0) return;

            InitServerData(data.Info);
        }

        private void HandleRspCastlePassReward(IMessage message)
        {
            var data = message as RspCastlePassReward;
            if (data.Status != 0) return;

            DataUtils.AddReward(data.Rewards);
            if (dicOrderEntities.TryGetValue(data.LvId, out var entity))
            {
                if (data.Type == 1) // 普通奖励领奖
                {
                    entity.SetState(ActAgencyRewardState.GotNormal);
                }
                else if (data.Type == 2) // 付费奖励领奖
                {
                    entity.SetState(ActAgencyRewardState.GotVip);
                }

                CheckOrderRedPoint();
            }
        }

    }
}