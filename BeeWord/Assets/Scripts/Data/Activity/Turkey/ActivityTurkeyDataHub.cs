/*
 * 感恩节活动数据模块
 */

using System;
using System.Collections.Generic;
using Google.Protobuf;
using Slot.Config;
using Qd.Proto;
using SP.Base;

namespace Slot.Data
{
    public class ActivityTurkeyDataHub : BaseDynamicActivityDataHub
    {
        public override ActivityType ActType => ActivityType.Turkey;

        public Dictionary<int, int> giftBuyDic; // 礼包购买信息 k-packageId

        /// <summary>每日可观看广告激活buff次数</summary>
        public int TurkeyBuffAdFree => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.turkey_buff_ad_free).Value;

        /// <summary>每日可消耗钻石激活buff次数</summary>
        public int TurkeyBuffDiamond => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.turkey_buff_diamond).Value;

        /// <summary>每次激活buff消耗钻石数量</summary>
        public int TurkeyBuffDiamondPrice => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.turkey_buff_diamond_price).Value;

        /// <summary>每日免费挑战次数</summary>
        public int TurkeyFreeChallengeTimes => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.turkey_challenge_times).Value;

        /// <summary>激活buff id</summary>
        public int TurkeyBuffId => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.turkey_buff).ValueList[0];

        public List<PackageCfg> giftPackageCfgs { get; private set; } // 礼包配置表

        public List<NormalRankInfo> rankList { get; private set; } // 榜单

        public RankSelfInfo rankSelfInfo { get; private set; } // 个人排名
        public Dictionary<int, CampDigestDetail> RankTop3CampDigest { get; private set; } // 前3玩家个人详情数据

        public int needCostChallenegTicket => 1; // 挑战需要消耗的南瓜派数量

        public int score { get; private set; } // 活动积分

        public Dictionary<int, long> totalAttr { get; private set; } // 玩家最新属性

        public ActTurkeyDbBoss bossInfo { get; private set; } // boss信息

        public int useBuffDiamondTimes { get; private set; } // 钻石激活次数

        public int buffUseAdTimes { get; private set; } // 广告激活次数

        public List<int> buffIds { get; private set; } // 每日激活的buffId列表

        public ActivityTurkeyCfg turkeyCfg { get; private set; } // 当前等级对应的怪物配置表

        private int usedFreeTime; // 使用过的免费挑战次数

        //protected override void InitData()
        //{
        //    if (giftBuyDic == null) giftBuyDic = new Dictionary<int, int>();
        //    else giftBuyDic.Clear();

        //    if (giftPackageCfgs == null) giftPackageCfgs = new List<PackageCfg>();
        //    else giftPackageCfgs.Clear();

        //    if (rankList == null) rankList = new List<NormalRankInfo>();
        //    else rankList.Clear();

        //    if (buffIds == null) buffIds = new List<int>();
        //    else buffIds.Clear();

        //    if(totalAttr == null) totalAttr = new Dictionary<int, long>();
        //    else totalAttr.Clear();

        //    if (RankTop3CampDigest == null) RankTop3CampDigest = new Dictionary<int, CampDigestDetail>(0);
        //    else RankTop3CampDigest.Clear();
        //}

        public override void HandleSync(RspSync syncData)
        {
            RemoveTimeSchedule();

            var activityData = syncData.ActivityMgr;
            if (activityData == null) return;
            SetActivityData(activityData.All);
            CheckChallengeRedPoint();
            CheckBuffRedPoint();
            DataCenter.AllActivityData.RegisterBaseActivityData(this);
        }

        protected override void OnDataChanged()
        {
            giftPackageCfgs.Clear();
            ConfigCenter.PackageCfgColl.GetDataItems(p => p.ActivityId == ActId, giftPackageCfgs);
            giftPackageCfgs.Sort((a, b) => a.RuleLevel.CompareTo(b.RuleLevel));
        }

        protected override void OnActivityEnd()
        {
            DataCenter.BagData.RemoveItem(ItemConst.ActTurkeyScore); // 活动结束积分清零
            CheckChallengeRedPoint();
            CheckBuffRedPoint();
        }

        public int GetRemainFreeTime()
        {
            int time = TurkeyFreeChallengeTimes - usedFreeTime;
            if (time < 0) time = 0;
            return time;
        }

        public bool CanFreeActive()
        {
            return buffUseAdTimes < TurkeyBuffAdFree;
        }

        private void SetTurkeyMgrData(ActTurkeyMgr data)
        {
            giftBuyDic.Clear();
            buffIds.Clear();
            usedFreeTime = data.FreeFightUse;
            bossInfo = data.BossInfo;
            useBuffDiamondTimes = data.UgDailyLimit;
            buffUseAdTimes = data.AdvDailyLimit;
            score = data.MaxScore;

            int levelId = bossInfo?.LevelId ?? 1;
            turkeyCfg = ConfigCenter.ActivityTurkeyCfgColl.GetDataById(levelId);
            if (turkeyCfg == null)
            {
                var cfgs = ConfigCenter.ActivityTurkeyCfgColl.DataItems;
                turkeyCfg = cfgs[cfgs.Count - 1];
            }

            if (!DataUtils.IsNull(data.BuffIds))
            {
                buffIds.AddRange(data.BuffIds);
            }

            if (data.Shop != null) // 此处为礼包购买信息并非商店商品购买信息
            {
                foreach (var item in data.Shop) giftBuyDic.Add(item.Key, item.Value);
            }

            CheckBuffRedPoint();
            CheckChallengeRedPoint();
        }

        private void RecordBuyGiftTimesByPackageId(int packageId)
        {
            if (giftBuyDic.ContainsKey(packageId))
            {
                giftBuyDic[packageId]++;
            }
            else giftBuyDic.Add(packageId, 1);
        }


        public int GetPackageBuyTimes(int pkgId)
        {
            giftBuyDic.TryGetValue(pkgId, out int buyTimes);
            return buyTimes;
        }

        /// <summary>所有的buff是否都已激活</summary>
        public bool IsAllBuffActived()
        { 
            return buffUseAdTimes >= TurkeyBuffAdFree && useBuffDiamondTimes >= TurkeyBuffDiamond;
        }

        // buff 红点
        private void CheckBuffRedPoint()
        {
            if (!Open)
            {
                return;
            }

          
        }

        // 挑战次数红点
        private void CheckChallengeRedPoint()
        {
            if (!Open)
            {
                return;
            }

           
        }

        #region 获取战斗boss数据

        public List<BattleObject> GetDefObjs()
        {
            var battleHeros = new List<BattleObject>();
            var bHero = new BattleObject();
            var turkeyMonsterCfg = ConfigCenter.ActivityTurkeyMonsterCfgColl.GetDataById(turkeyCfg.TurkeyMonsterId);
            int monsterId = turkeyMonsterCfg?.MonsterId ?? 0;
            bHero.Id = monsterId; // 怪物id
            bHero.Lv = 0; // 怪物等级
            bHero.Pos = 0; // 英雄站位
            bHero.Type = BattleTargetType.BttMonster;
            bHero.Hp = bossInfo?.BossHp ?? 0;
            var attrs = new List<BattleAttribute>();
            Dictionary<int, long> tempAttr = GetMonsterOriginAttr(monsterId);
            foreach (var attr in tempAttr)
            {
                var battleAttr = new BattleAttribute();
                battleAttr.Id = attr.Key;
                battleAttr.Val = attr.Value;
                attrs.Add((battleAttr));
            }

            bHero.Attr.AddRange(attrs);
            battleHeros.Add(bHero);
            bHero.Skills.AddRange(GetBattleSkill(monsterId));
            return battleHeros;
        }

        private Dictionary<int, long> GetMonsterOriginAttr(int monsterId)
        {
            var dict = new Dictionary<int, long>();
            /*if (monsterId > 0)
            {
                MonsterCfg monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
                TemplateCfg baseTemp = ConfigCenter.TemplateCfgColl.GetDataById(monsterCfg.AttrbTemp[0]);

                var tempDict = AttributeCollection.GetAttr(baseTemp);
                dict = AttributeCollection.MergeAttrDict(dict, tempDict);
            }*/

            return dict;
        }

        private List<BattleSkill> GetBattleSkill(int monsterId)
        {
            List<BattleSkill> list = new List<BattleSkill>();
            MonsterCfg monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
            foreach (var skillId in monsterCfg.SkillGroup)
            {
                var skill = new BattleSkill();
                skill.Id = skillId;
                skill.Lv = 1;
                list.Add(skill);
            }

            return list;
        }

        #endregion

        //protected override void InitEventListener()
        //{
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
        //    DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, HandleRoleLvUp);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleRspSettleMainLevel);
        //    DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActTurkey, HandleRspSyncActTurkey);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleActTurkey, HandleRspSettleActTurkey);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActiveBuffActTurkey, HandleRspActiveBuffActTurkey);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncFightActTurkey, HandleRspSyncFightActTurkey);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookRankActTurkey, HandleRspLookRankActTurkey);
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
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActTurkey, HandleRspSyncActTurkey);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleActTurkey, HandleRspSettleActTurkey);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActiveBuffActTurkey, HandleRspActiveBuffActTurkey);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncFightActTurkey, HandleRspSyncFightActTurkey);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookRankActTurkey, HandleRspLookRankActTurkey);
        //}

        private void HandleCrossDay()
        {
            usedFreeTime = 0;
            buffUseAdTimes = 0;
            useBuffDiamondTimes = 0;
            giftBuyDic.Clear();
            buffIds.Clear();
        }

        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }

            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActTurkeyGift)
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
            CheckBuffRedPoint();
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

            CheckBuffRedPoint();
            CheckChallengeRedPoint();
        }


        private void HandleItemNumChange(int itemId)
        {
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

        private void HandleRspSyncActTurkey(IMessage message)
        {
            var data = message as RspSyncActTurkey;
            if (data.Status != 0) return;
            SetTurkeyMgrData(data.ActTurkeyMgr);
        }

        private void HandleRspSettleActTurkey(IMessage message)
        {
            var data = message as RspSettleActTurkey;
            if (data.Status != 0) return;

            DataUtils.AddReward(data.Rewards);

            int remainFreeTimes = GetRemainFreeTime();
            if (remainFreeTimes == 0) DataCenter.BagData.ReduceItem(ItemConst.ActTurkeyTicket, needCostChallenegTicket);

            SetTurkeyMgrData(data.ActTurkeyMgr);
        }

        private void HandleRspActiveBuffActTurkey(IMessage message)
        {
            var data = message as RspActiveBuffActTurkey;
            if (data.Status != 0) return;

            if (!data.UseAdv)
            {
                DataCenter.BagData.ReduceItem(ItemConst.DiamondId, TurkeyBuffDiamondPrice);
            }

            buffIds.Add(TurkeyBuffId);
            SetTurkeyMgrData(data.ActTurkeyMgr);
        }

        private void HandleRspSyncFightActTurkey(IMessage message)
        {
            var data = message as RspSyncFightActTurkey;
            if (data.Status != 0) return;
            totalAttr.Clear();

            var digest = data.SelfCamp;
            if (digest != null && digest.Leader != null && digest.Leader.Attrs != null)
            {
                foreach (var item in digest.Leader.Attrs)
                    totalAttr.Add(item.Key, item.Value);
            }

            SetTurkeyMgrData(data.ActTurkeyMgr);
        }

        private void HandleRspLookRankActTurkey(IMessage message)
        {
            var data = message as RspLookRankActTurkey;
            if (data.Status != 0) return;
            rankList?.Clear();
            RankTop3CampDigest.Clear();
            for (int i = 0; i < data.RankList?.Count; i++)
            {
                rankList.Add(data.RankList[i]);
            }
            rankSelfInfo = data.RankSelfInfo;

            foreach (var item in data.RoleDetailList)
            {
                RankTop3CampDigest.Add(item.Key, item.Value);
            }
        }
    }
}