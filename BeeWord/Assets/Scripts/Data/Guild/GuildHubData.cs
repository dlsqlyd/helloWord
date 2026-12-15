using System;
using Qd.Proto;
using Slot.Config;
using Google.Protobuf;
using System.Collections.Generic;
using SP.Base;
using UnityEngine;

namespace Slot.Data
{
    public class GuildDataHub : BaseData
    {
        #region const values
        public List<int> GuildNameLimit => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.GuildNameLimit).ValueList;  // 联盟名称字数上下限
        public int GuildNoticeLimit => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.GuildNoticeLimit).Value;  // 联盟公告字数上限
        public int GuildCreateCost => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.GuildCreateCost).Value;  // 创建联盟花费钻石数量
        public int GuildChangeNameCost => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.GuildChangeNameCost).Value;  // 联盟改名需要花费的钻石数量
        public List<List<int>> GuildChangeItemDonationReward => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.GuildChangeItemDonationReward).ValueList2;  // 联盟捐献-道具捐献：每捐献1个道具可获得的奖励和数量（itemid,数量）
        public List<List<int>> GuildChangeDiamondDonationReward => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.GuildChangeDiamondDonationReward).ValueList2;  //   联盟捐献-钻石捐献：每钻石捐献1次可获得的奖励和数量（itemid,数量）
        public List<int> GuildChangeDiamondDonationCost => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.GuildChangeDiamondDonationCost).ValueList;  //  联盟捐献-钻石捐献：每次钻石捐献消耗的钻石数量，随次数递增（从第一次开始配置，超过配置的次数就读取最后一项）
        public int GuildBossTimesFree => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.GuildBossTimesFree).Value;  // 联盟BOSS每日挑战次数
        public int GuildBossADTimesFree => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.GuildBossADTimesFree).Value;  // 联盟BOSS每日广告增加挑战次数
        public int GuildBossTimeLimit => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.GuildBossTimeLimit).Value;  // 联盟BOSS战斗时间上限（X秒）
        public int GuildChangeItemDonationProgress => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.GuildChangeItemDonationProgress).Value;  // 联盟捐献-道具捐献：每捐献1个道具可获得的捐献进度值
        public int GuildChangeDiamondDonationProgress => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.GuildChangeDiamondDonationProgress).Value; // 联盟捐献-钻石捐献：每钻石捐献1次可获得的捐献进度值
        public int GuildChangeDiamondDonationLimit => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.GuildChangeDiamondDonationLimit).Value; // 联盟捐献-钻石捐献：每日次数上限

        #endregion

        public GuildEntity SelfGuild { get; private set; } //玩家当前的公会
        public GuildPos SelfPos { get; private set; } //玩家的公会职位
        public bool HaveGuild => SelfGuild != null; //是否有公会
        public List<GuildEntity> RecommendGuilds { get; private set; } // 推荐公会列表
        public List<GuildEntity> SearchGuilds { get; private set; } // 搜索公会列表
        public RankSelfInfo GuildBossSelfRoleRankInfo; // boss战 公会内自己的排行榜
        public RankSelfInfo GuildBossSelfGuildRankInfo; // boss战 公会之间自己公会的排行榜
        public List<GuildBossRankRoleScore> GuildBossRoleRankList; //boss战 公会内排行榜
        public List<GuildBossRankGuildScore> GuildBossGuildRankList; // boss战 公会之间排行榜
        public List<GuildLog> GuildLogs { get; private set; } // 联盟日志
        public int DailyDiamondDonateTimes { get; private set; } // 每日钻石捐献次数
        public int WeeklyDonate { get; private set; } // 每周捐献进度值
        public List<int> DonateRewardedIds; // 每周已经领取的捐献奖励,存放的是DonateProgress配置表Id
        public int BossFreeChallenge { get; private set; } // 公会boss 已使用免费挑战次数
        public int BossAdChallenge { get; private set; } // 公会boss广告使用次数
        public int DailyBossAdTimes { get; private set;  } // 今日已看广告次数
        public long HistotyMaxDmg { get; private set; } // 历史单次最高伤害
        public bool IsNewHighDmg { get; private set;  } // 是否为单次历史最高伤害
        public bool IsBossSettementState => DataCenter.DayTimeData.crossDayRefreshCd <= 300; // 每日23:55-0点为结算时间，不可挑战

        public long CurBattelDmg; // 本场战斗伤害值

        protected override void InitData()
        {
            base.InitData();
            SelfGuild = null;
            BossAdChallenge = 0;
            BossFreeChallenge = 0;
            CurBattelDmg = 0;

            if (GuildBossRoleRankList == null) GuildBossRoleRankList = new List<GuildBossRankRoleScore>();
            else GuildBossRoleRankList.Clear();

            if (GuildBossGuildRankList == null) GuildBossGuildRankList = new List<GuildBossRankGuildScore>();
            else GuildBossGuildRankList.Clear();


            if (RecommendGuilds == null) RecommendGuilds = new List<GuildEntity>();
            else RecommendGuilds.Clear();

            if (SearchGuilds == null) SearchGuilds = new List<GuildEntity>();
            else SearchGuilds.Clear();

            if (DonateRewardedIds == null) DonateRewardedIds = new List<int>();
            else DonateRewardedIds.Clear();

            SelfGuild = null;
        }

        protected override void ClearData()
        {
            SelfGuild = null;
        }

        public override void HandleSync(RspSync syncData)
        {
        }

        private void SetGuildData(Guild guild)
        {
            if (guild == null || guild.Id == 0)
            {
                SelfGuild = null;
                CheckBossChallengeRedPoint();
                CheckCanDonateRedPoint();
                CheckCanRewardDonateRedPoint();
                CheckNewApplyRedPoint();
                return;
            }

            if (SelfGuild == null) SelfGuild = new GuildEntity();
            SelfGuild.SetData(guild);
            IsNewHighDmg = false;
            RefreshSelfPos();
        }


        private void RefreshSelfPos()
        {
            int selfRoleId = DataCenter.RoleData.CurRole.Id;
            if (SelfGuild.PresidentId == selfRoleId)
            {
                SelfPos = GuildPos.President;
            }
            else if (SelfGuild.VicePresidentId.Contains(selfRoleId))
            {
                SelfPos = GuildPos.VicePresident;
            }
            else
            {
                SelfPos = GuildPos.Member;
            }
        }

        public int GetDiamondDonateCost()
        {
            var costs = GuildChangeDiamondDonationCost;
            int costCount = costs.Count;
            int time = DailyDiamondDonateTimes;
            if (time >= costCount)
            {
                return costs[costCount - 1];
            }
            else
            {
                return costs[time];
            }
        }

        // 钻石捐献剩余次数
        public int GetDiamondDonateRemainTime()
        {
            int remainTimes = GuildChangeDiamondDonationLimit - DailyDiamondDonateTimes;
            if (remainTimes < 0) remainTimes = 0;
            return remainTimes;
        }

        // 获取剩余观看广告次数
        public int GetRemainLookAdTimes()
        {
            int remainTimes = GuildBossADTimesFree - DailyBossAdTimes;
            if (remainTimes < 0) remainTimes = 0;
            return remainTimes;
        }

        // 免费挑战剩余次数
        public int GetRemainFreeChallengeTimes()
        {
            int remainTimes = GuildBossTimesFree - BossFreeChallenge;
            if (remainTimes < 0) remainTimes = 0;
            return remainTimes;
        }

        // 获取广告剩余挑战次数
        public int GetRemainAdCanChallengeTimes()
        {
            int remainTimes = GuildBossADTimesFree - DailyBossAdTimes - BossAdChallenge;
            if (remainTimes < 0) remainTimes = 0;
            return remainTimes;
        }

        // 总挑战剩余次数
        public int GetAllRemainChallengeTimes()
        {
            int remainTimes = GuildBossTimesFree + DailyBossAdTimes - BossAdChallenge - BossFreeChallenge;
            if (remainTimes < 0) remainTimes = 0;
            return remainTimes;
        }

        // 获取当前获得的挑战总次数
        public int GetTotalTimes()
        {
            int time = GuildBossTimesFree + DailyBossAdTimes;
            return time;
        }

        public GuildRoleEntity GetMember(int roleId)
        {
            if (SelfGuild == null) return null;
            var members = SelfGuild.Members;
            var member = members.Find(m => m.RoleId == roleId);
            return member;
        }

        // 获取当前捐献可领奖的索引
        public List<int> GetDonationCanRewardCfgIds()
        {
            List<int> canRewardIds = new List<int>();
            var cfgs = ConfigCenter.GuildDonateProgressCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                int id = cfg.Id;
                int score = cfg.Progress;
                if (WeeklyDonate < score) break;

                bool isGot = DonateRewardedIds.Contains(id);
                if (isGot) continue;
                canRewardIds.Add(id);
            }
            return canRewardIds;
        }

        // 是否可捐献红点
        private void CheckCanDonateRedPoint()
        {
            bool isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Guild);
            if (!isUnLock)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GuildCanDonate);
                return;
            }

            if (!HaveGuild)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GuildCanDonate);
                return;
            }

            long ownItem = DataCenter.BagData.GetItemNum(ItemConst.GuildDonateId);
            if (ownItem > 0)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.GuildCanDonate);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GuildCanDonate);
            }
        }

        // 是否可领取捐献奖励红点
        private void CheckCanRewardDonateRedPoint()
        {
            bool isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Guild);
            if (!isUnLock)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GuildCanRewardDonate);
                return;
            }

            if (!HaveGuild)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GuildCanRewardDonate);
                return;
            }

            var ids = GetDonationCanRewardCfgIds();
            if (ids.Count > 0)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.GuildCanRewardDonate);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GuildCanRewardDonate);
            }
        }

        // Boss挑战红点
        private void CheckBossChallengeRedPoint()
        {
            bool isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Guild);
            if (!isUnLock)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GuildBossCanChallenge);
                return;
            }

            if (!HaveGuild)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GuildBossCanChallenge);
                return;
            }

            int remainFreeTimes = GetRemainFreeChallengeTimes();
            if (remainFreeTimes > 0)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.GuildBossCanChallenge);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GuildBossCanChallenge);
            }
        }

        private void CheckNewApplyRedPoint()
        {
            bool isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Guild);
            if (!isUnLock)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GuildHaveNewApplyCheck);
                return;
            }

            if (!HaveGuild)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GuildHaveNewApplyCheck);
                return;
            }

            if (SelfPos == GuildPos.Member)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GuildHaveNewApplyCheck);
                return;
            }

            bool haveNeedApply = SelfGuild.Applies.Count > 0;
            if (haveNeedApply)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.GuildHaveNewApplyCheck);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.GuildHaveNewApplyCheck);
            }
        }


        protected override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossWeek, HandleCrossWeek);
            DataEvent.FunctionOpenContainer.AddListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildSync, HandleGuildSync);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildCreate, HandleGuildCreate);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildApply, HandleGuildApply);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildApplyCheck, HandleGuildApplyCheck);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildKick, HandleGuildKick);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildQuit, HandleGuildQuit);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildModify, HandleGuildModify);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildPos, HandleGuildPos);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildRecommend, HandleGuildRecommend);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildSearch, HandleGuildSearch);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildLogs, HandleGuildLogs);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildJoin, HandleGuildJoin);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildBossBattle, HandleGuildBossBattle);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildBossRank, HandleGuildBossRank);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildPush, HandleGuildPush);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildDonate, HandleGuildDonate);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildDonateReward, HandleGuildDonateReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildBossLookAdv, HandleGuildBossLookAdv);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossWeek, HandleCrossWeek);
            DataEvent.FunctionOpenContainer.RemoveListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildSync, HandleGuildSync);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildCreate, HandleGuildCreate);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildApply, HandleGuildApply);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildApplyCheck, HandleGuildApplyCheck);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildKick, HandleGuildKick);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildQuit, HandleGuildQuit);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildModify, HandleGuildModify);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildPos, HandleGuildPos);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildRecommend, HandleGuildRecommend);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildSearch, HandleGuildSearch);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildLogs, HandleGuildLogs);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildJoin, HandleGuildJoin);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildBossBattle, HandleGuildBossBattle);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildBossRank, HandleGuildBossRank);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildPush, HandleGuildPush);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildDonate, HandleGuildDonate);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildDonateReward, HandleGuildDonateReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildBossLookAdv, HandleGuildBossLookAdv);
        }

        private void HandleCrossDay()
        {
            DailyDiamondDonateTimes = 0;
            BossFreeChallenge = 0;
            BossAdChallenge = 0;
            DailyBossAdTimes = 0;
        }

        private void HandleCrossWeek()
        {
            WeeklyDonate = 0;
            DataCenter.BagData.RemoveItem(ItemConst.GuildDonateId);
            DonateRewardedIds.Clear();
        }

        private void HandleFunctionUnLock(int functionId)
        {
            if (functionId != (int)FunctionType.Guild) return;
            CheckBossChallengeRedPoint();
            CheckCanDonateRedPoint();
            CheckCanRewardDonateRedPoint();
            CheckNewApplyRedPoint();
        }

        private void HandleItemNumChange(int itemId)
        {
            if (itemId == ItemConst.GuildDonateId)
            {
                CheckCanDonateRedPoint();
            }
        }

        private void HandleGuildSync(IMessage message)
        {
            var data = message as RspGuildSync;
            if (data.Status != 0) return;
            DonateRewardedIds.Clear();
            SetGuildData(data.Guild);
            DailyDiamondDonateTimes = data.DailyDonateTimes;
            WeeklyDonate = data.WeeklyDonate;
            DonateRewardedIds.AddRange(data.DonateReward);
            BossFreeChallenge = data.FreeChallenge;
            BossAdChallenge = data.AdChallenge;
            DailyBossAdTimes = data.DailyBossAdTimes;
            HistotyMaxDmg = data.HistoryMaxDmg;
            CheckBossChallengeRedPoint();
            CheckCanDonateRedPoint();
            CheckCanRewardDonateRedPoint();
            CheckNewApplyRedPoint();
        }

        private void HandleGuildCreate(IMessage message)
        {
            var data = message as RspGuildCreate;
            if (data.Status != 0) return;
            DataCenter.BagData.ReduceItem(ItemConst.DiamondId, GuildCreateCost);
        }

        private void HandleGuildApply(IMessage message)
        {
            var data = message as RspGuildApply;
            if (data.Status != 0) return;
            var recommendGuild = RecommendGuilds.Find(g => g.Id == data.GuildId);
            var searchGuild = SearchGuilds.Find(g => g.Id == data.GuildId);
            int selfRoleId = DataCenter.RoleData.CurRole.Id;
            if (data.Type == (int)GuildApplyType.Apply) // 申请
            {
                recommendGuild?.ApplyRoleIds.Add(selfRoleId);
                searchGuild?.ApplyRoleIds.Add(selfRoleId);
            }
            else if (data.Type == (int)GuildApplyType.Revoke) // 撤回
            {
                recommendGuild?.ApplyRoleIds.Remove(selfRoleId);
                searchGuild?.ApplyRoleIds.Remove(selfRoleId);
            }
        }

        // 处理申请
        private void HandleGuildApplyCheck(IMessage message)
        {
            var data = message as RspGuildApplyCheck;
            if (data.Status != 0) return;
        }

        // 踢人
        private void HandleGuildKick(IMessage message)
        {
            var data = message as RspGuildKick;
            if (data.Status != 0) return;
        }

        private void HandleGuildQuit(IMessage message)
        {
            var data = message as RspGuildQuit;
            if (data.Status != 0) return;

            SetGuildData(null);
        }

        private void HandleGuildModify(IMessage message)
        {
            var data = message as RspGuildModify;
            if (data.Status != 0) return;

            if (data.ModifyType == (int)GuildModifyType.Name)
            {
                DataCenter.BagData.ReduceItem(ItemConst.DiamondId, GuildChangeNameCost);
            }

            if (HaveGuild)
            {
                SelfGuild.SetName(data.Name);
                SelfGuild.SetNotice(data.Notice);
                SelfGuild.SetJoinType(data.Type);
                SelfGuild.SetIcon(data.IconId);
            }
        }

        // 修改职位
        private void HandleGuildPos(IMessage message)
        {
            var data = message as RspGuildPos;
            if (data.Status != 0) return;
        }

        private void HandleGuildRecommend(IMessage message)
        {
            var data = message as RspGuildRecommend;
            if (data.Status != 0) return;

            RecommendGuilds.Clear();
            var datas = data.List;
            for (int i = 0; i < datas.Count; i++)
            {
                var guildData = datas[i];
                //var oldGuild = RecommendGuilds.Find(g => g.Id == guildData.GuildId);
                //if (oldGuild != null) RecommendGuilds.Remove(oldGuild);
                var guild = new GuildEntity(guildData);
                RecommendGuilds.Add(guild);
            }
        }

        private void HandleGuildSearch(IMessage message)
        {
            var data = message as RspGuildSearch;
            if (data.Status != 0) return;
            SearchGuilds.Clear();
            var datas = data.Digest;
            for (int i = 0; i < datas.Count; i++)
            {
                var guild = new GuildEntity(datas[i]);
                SearchGuilds.Add(guild);
            }
        }

        // 日志
        private void HandleGuildLogs(IMessage message)
        {
            var data = message as RspGuildLogs;
            if (data.Status != 0) return;
            if (GuildLogs == null) GuildLogs = new List<GuildLog>();
            else GuildLogs.Clear();
            GuildLogs.AddRange(data.Logs);
        }

        // 加入公会
        private void HandleGuildJoin(IMessage message)
        {
            var data = message as RspGuildJoin;
            if (data.Status != 0) return;
        }

        private void HandleGuildBossBattle(IMessage message)
        {
            var data = message as RspGuildBossBattle;
            if (data.Status != 0) return;
            BossFreeChallenge = data.FreeChallenge;
            BossAdChallenge = data.AdChallenge;
            long dmg = data.DailyDmg;
            SelfGuild?.SetBossDailyDmg(dmg);
            IsNewHighDmg = CurBattelDmg > HistotyMaxDmg;
            if (IsNewHighDmg)
            {
                HistotyMaxDmg = CurBattelDmg;
            }

            //var curCfg = ConfigCenter.GuildBossCfgColl.GetDataById(SelfGuild.BossCfgId);
            //int contributeReward = curCfg?.ContributeReward ?? 0;
            //var selfRole = SelfGuild.SelfRoleEntity;
            //if (selfRole != null)
            //{
            //    selfRole.SetDailyContrib(selfRole.DailyContrib + contributeReward);
            //    selfRole.SetWeeklyContrib(selfRole.WeeklyContrib + contributeReward);
            //}

            DataUtils.AddReward(data.Rewards);
            DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.GuildBossChallengeTask, 1);
            // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.GuildBossChallengeTask, 1);
            CheckBossChallengeRedPoint();
        }

        private void HandleGuildBossRank(IMessage message)
        {
            var data = message as RspGuildBossRank;
            if (data.Status != 0) return;
            GuildBossRoleRankList.Clear();
            GuildBossGuildRankList.Clear();
            GuildBossSelfRoleRankInfo = data.RankSelfRoleInfo;
            GuildBossSelfGuildRankInfo = data.RankSelfGuildInfo;
            GuildBossRoleRankList.AddRange(data.RoleRankList);
            GuildBossGuildRankList.AddRange(data.GuildRankList);
        }

        private void HandleGuildPush(IMessage message)
        {
             var data = message as RspGuildPush;

            if (data.Type != GuildNotifyType.Sync && data.Type != GuildNotifyType.Refuse)
            {
                SetGuildData(data.Guild);
            }

            if (data.Type == GuildNotifyType.Refuse)
            {
                /*int roleId = DataCenter.RoleData.CurRole.Id;
                long guildId = data.Guild.Id;
                for (int i = 0; i < RecommendGuilds.Count; i++)
                {
                    var guild = RecommendGuilds[i];
                    if (guild.Id == guildId) guild.SetData(data.Guild);
                }
                for (int i = 0; i < SearchGuilds?.Count; i++)
                {
                    var guild = SearchGuilds[i];
                    if (guild.Id == guildId) guild.SetData(data.Guild);
                }*/
            }
        }

        private void HandleGuildDonate(IMessage message)
        {
            var data = message as RspGuildDonate;
            if (data.Status != 0) return;
            int typ = data.Typ;
            if (typ == (int)GuildDonationType.Item)
            {
                int num = GuildChangeItemDonationProgress * (int)data.Num;
                WeeklyDonate += num;
                DataCenter.BagData.ReduceItem(ItemConst.GuildDonateId, data.Num);
            }
            else
            {
                // 钻石消耗
                int num = GuildChangeDiamondDonationProgress;
                WeeklyDonate += num;
                int cost = GetDiamondDonateCost();
                DataCenter.BagData.ReduceItem(ItemConst.DiamondId, cost);
                DailyDiamondDonateTimes++;
            }
           
            DataUtils.AddReward(data.Rewards);
            DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.GuildDonateTask, 1);
            DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.DoTask, DailyTaskType.GuildDonateTask, 1);
            // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.GuildDonateTask, 1);
            CheckCanRewardDonateRedPoint();
        }

        private void HandleGuildDonateReward(IMessage message)
        {
            var data = message as RspGuildDonateReward;
            if (data.Status != 0) return;
            DonateRewardedIds.AddRange(data.Idx);
            DataUtils.AddReward(data.Rewards);
            CheckCanRewardDonateRedPoint();
        }

        private void HandleGuildBossLookAdv(IMessage message)
        {
            var data = message as RspGuildBossLookAdv;
            if (data.Status != 0) return;
            DailyBossAdTimes = data.DailyBossAdTimes;
            CheckBossChallengeRedPoint();
        }

    }
}