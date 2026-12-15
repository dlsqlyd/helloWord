using Qd.Proto;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;
using SP.Framework;

namespace Slot.Data
{
    public class ArenaDataHub : BaseData
    {
        public int CurSeason { get; private set; }
        public long SeasonCd { get; private set; }
        public int FreeTimes { get; private set; }
        public int BuyTimes { get; private set; }

        public int FreeTicket { get; private set; }

        public long Ticket
        {
            get => DataCenter.BagData.GetItemNum(ItemConst.ArenaTicket);
        }

        public IDictionary<int, RecommendRankPer> RecommerRankDic { get; private set; }
        public List<RecommendRankPer> RecommerRankList { get; private set; }
        public int FreeRefreshTimes { get; private set; }

        public IList<NormalRankInfo> NormalRankInfos { get; private set; }
        public RankSelfInfo RankSelfInfo { get; private set; }
        public IList<CampDigestDetail> No123RoleWears { get; private set; }

        public IList<BtLogSingleArena> BattleLogs { get; private set; }

        public Dictionary<int, long> RewardTask { get; private set; }
        public int MaxFreeTimes { get; private set; }
        public int RefreshCostDiamonds { get; private set; }
        public ConstCfg TicketDimondsCfg { get; private set; }
        public int[] DefHeroIds = new int[] { 0, 0, 0, 0, 0 };

        public bool IsSetFormat { get; private set; }

        private Dictionary<int, FormInfo> AtkFormDic; // 进攻阵容  k:roleId
        private Dictionary<int, FormInfo> DefFormDic; // 防守阵容  k:roleId


        protected override void InitData()
        {
            base.InitData();
            IsSetFormat = false;
            if (RecommerRankDic == null) RecommerRankDic = new Dictionary<int, RecommendRankPer>();
            else RecommerRankDic.Clear();
            if (NormalRankInfos == null) NormalRankInfos = new List<NormalRankInfo>();
            else NormalRankInfos.Clear();

            if (RecommerRankList == null) RecommerRankList = new List<RecommendRankPer>();
            else RecommerRankList.Clear();


            if (AtkFormDic == null) AtkFormDic = new Dictionary<int, FormInfo>();
            else AtkFormDic.Clear();
            if (DefFormDic == null) DefFormDic = new Dictionary<int, FormInfo>();
            else DefFormDic.Clear();

            TicketDimondsCfg = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.solo_arena_ticket_diamonds);
            MaxFreeTimes = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.solo_arena_free_refresh).Value;
            RefreshCostDiamonds = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.solo_arena_refresh_diamonds).Value;
        }

        public long TotalChallenges { get; private set; }
        public override void HandleSync(RspSync syncData)
        {
             if (syncData.SingleArenaSyncMgr != null)
             {
                 CurSeason = syncData.SingleArenaSyncMgr.Season;
                 SeasonCd = syncData.SingleArenaSyncMgr.SeasonCd;
                 FreeTimes = syncData.SingleArenaSyncMgr.EnterTicket.FreeTimes;
                 BuyTimes = syncData.SingleArenaSyncMgr.EnterTicket.BuyTimes;
                 TotalChallenges = syncData.SingleArenaSyncMgr.TotalChallenges;
                 FreeTicket = MaxFreeTimes - FreeTimes;

                 if (RewardTask == null)
                     RewardTask = new Dictionary<int, long>();
                 else
                     RewardTask.Clear();
                 if (syncData.SingleArenaSyncMgr.ArenaTask.Draw != null)
                 {
                     foreach (var item in syncData.SingleArenaSyncMgr.ArenaTask.Draw)
                     {
                         RewardTask.Add(item.Key, item.Value);
                     }
                 }
             }
        }

        private void SetArenaData(SingleArenaMgr singleArenaMgr)
        {
            CurSeason = singleArenaMgr.Season;
            SeasonCd = singleArenaMgr.SeasonCd;
            FreeTimes = singleArenaMgr.EnterTicket.FreeTimes;
            BuyTimes = singleArenaMgr.EnterTicket.BuyTimes;
            NormalRankInfos = singleArenaMgr.RankList;
            RankSelfInfo = singleArenaMgr.RankSelfInfo;
            No123RoleWears = singleArenaMgr.No123RoleWear;

            FreeTicket = MaxFreeTimes - FreeTimes;

            if (RewardTask == null)
                RewardTask = new Dictionary<int, long>();
            else
                RewardTask.Clear();
            if (singleArenaMgr.ArenaTask.Draw != null)
            {
                foreach (var item in singleArenaMgr.ArenaTask.Draw)
                {
                    RewardTask.Add(item.Key, item.Value);
                }
            }

            var atkForms = singleArenaMgr.AtkForm;
            var defForms = singleArenaMgr.DefForm;

            for (int i = 0; i < atkForms.Count; i++)
            {
                var form = atkForms[i];
                SetArenaForm(ArenaFormModeType.ATK_Mode, form);
                IsSetFormat = true;
            }

            for (int i = 0; i < defForms.Count; i++)
            {
                var form = defForms[i];
                SetArenaForm(ArenaFormModeType.DEF_Mode, form);
                IsSetFormat = true;
            }

            CheckCanGetAchiveRankRewardRedPoint();
            RefreshChallengeRedPoint();
        }


        // 获取阵容
        public FormInfo GetArenaForm(int roleId, ArenaFormModeType formType)
        {
            if (formType == ArenaFormModeType.DEF_Mode)
            {
                DefFormDic.TryGetValue(roleId, out var form);
                return form;
            }

            if (formType == ArenaFormModeType.ATK_Mode)
            {
                if (AtkFormDic.ContainsKey(roleId)) return AtkFormDic[roleId];
                else return DefFormDic[roleId];
            }

            return null;
        }

        // 设置竞技场阵容
        public void SetArenaForm(ArenaFormModeType formType, FormInfo form)
        {
            if (form == null) return;
            int roleId = form.LeaderId;
            if (formType == ArenaFormModeType.DEF_Mode)
            {
                FormInfo tmpForm;
                if (DefFormDic.TryGetValue(roleId, out tmpForm))
                {
                    tmpForm.SkillIds.Clear();
                    tmpForm.SkillIds.AddRange(form.SkillIds);
                }
                else
                {
                    tmpForm = new FormInfo();
                    tmpForm.LeaderId = form.LeaderId;
                    tmpForm.SkillIds.AddRange(form.SkillIds);
                    DefFormDic.Add(roleId, tmpForm);
                }
            }
            else if (formType == ArenaFormModeType.ATK_Mode)
            {
                FormInfo tmpForm;
                if (AtkFormDic.TryGetValue(roleId, out tmpForm))
                {
                    tmpForm.SkillIds.Clear();
                    tmpForm.SkillIds.AddRange(form.SkillIds);
                }
                else
                {
                    tmpForm = new FormInfo();
                    tmpForm.LeaderId = form.LeaderId;
                    tmpForm.SkillIds.AddRange(form.SkillIds);
                    AtkFormDic.Add(roleId, tmpForm);
                }
            }
        }

        public ArenaScoreCfg GetArenaScoreCfgByScore(long score)
        {
            var cfgs = ConfigCenter.ArenaScoreCfgColl.DataItems;
            int left = 0, right = cfgs.Count - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                var cfg = cfgs[mid];

                if (score >= cfg.Score[0] && score <= cfg.Score[1])
                    return cfg;
                else if (score < cfg.Score[0])
                    right = mid - 1;
                else
                    left = mid + 1;
            }
            return cfgs[cfgs.Count - 1];
        }

        // 可挑战红点
        private void RefreshChallengeRedPoint()
        {
            if (!DataUtils.CheckModuleIsOpen((int)FunctionType.Arena))
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ArenaCanChallenge);
                return;
            }

            if (Ticket > 0 || FreeTicket > 0)
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.ArenaCanChallenge);
            else
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ArenaCanChallenge);
        }

        // 成就排行榜红点
        private void CheckCanGetAchiveRankRewardRedPoint()
        {
            bool isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Arena);
            if (!isUnLock)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ArenaCanReceiveReward);
                return;
            }

            bool showRedPoint = false;
            var cfgs = ConfigCenter.ArenaRewardAchievementCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                if (RewardTask.TryGetValue(cfg.Id, out long state))
                {
                    if (state == 0)
                    {
                        showRedPoint = true;
                        break;
                    }
                }
            }

            if (showRedPoint)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.ArenaCanReceiveReward);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ArenaCanReceiveReward);
            }
        }


        protected override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.FunctionOpenContainer.AddListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncSingleArena, HandleSyncSingleArena);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBuyEntTicket, HandleBuyEntTicket);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleSingleArena, HandleSettleSingleArena);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRecommendListSingleArena, HandleRecommendListSingleArena);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshRecommendListSingleArena, HandleRefreshRecommendListSingleArena);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawTaskSingleArena, HandleDrawTaskSingleArena);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFightOneSingleArena, HandleFightOneSingleArena);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleLogSingleArena, HandleBattleLogSingleArena);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSingleArenaOtherDigest, HandleSingleArenaOtherDigest);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSetDefForm, HandleSetDefForm);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.FunctionOpenContainer.RemoveListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncSingleArena, HandleSyncSingleArena);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBuyEntTicket, HandleBuyEntTicket);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleSingleArena, HandleSettleSingleArena);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRecommendListSingleArena, HandleRecommendListSingleArena);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshRecommendListSingleArena, HandleRefreshRecommendListSingleArena);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawTaskSingleArena, HandleDrawTaskSingleArena);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFightOneSingleArena, HandleFightOneSingleArena);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleLogSingleArena, HandleBattleLogSingleArena);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSingleArenaOtherDigest, HandleSingleArenaOtherDigest);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSetDefForm, HandleSetDefForm);
        }

        private void HandleTimeTick()
        {
            if (SeasonCd > 0)
            {
                SeasonCd--;
            }
            else
            {
                SeasonCd = 0;
            }
        }

        private void HandleCrossDay()
        {

        }

        private void HandleFunctionUnLock(int functionId)
        {
            if (functionId != (int)FunctionType.Arena) return;
            CheckCanGetAchiveRankRewardRedPoint();
            RefreshChallengeRedPoint();
        }

        //竞技场数据
        private void HandleSyncSingleArena(IMessage message)
        {
            var data = message as RspSyncSingleArena;
            if (data.Status != 0) return;
            SetArenaData(data.SingleArenaMgr);
        }

        //购买门票
        private void HandleBuyEntTicket(IMessage message)
        {
            var data = message as RspBuyEntTicket;
            if (data.Status == 0)
            {
                BuyTimes += data.Nums;
                Rewards rewards = new Rewards();
                rewards.Items.Add(ItemConst.ArenaTicket, data.Nums);
                DataUtils.AddReward(rewards);
                DataCenter.BagData.ReduceItem(ItemConst.DiamondId, data.WasteUg);
            }
        }

        //单人竞技结算
        private void HandleSettleSingleArena(IMessage message)
        {
            var data = message as RspSettleSingleArena;
            if (data.Status == 0)
            {
                if (FreeTimes >= MaxFreeTimes)
                {
                    DataCenter.BagData.ReduceItem(ItemConst.ArenaTicket, 1);
                }
                else
                    FreeTimes++;

                RankSelfInfo.Score += data.ChangeScore;
                TotalChallenges++;
                DataUtils.AddReward(data.Rewards);
                DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.ArenaChallengeTimesTask, 1);
                DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.DoTask, DailyTaskType.ArenaChallengeTimesTask, 1);
                // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.ArenaChallengeTimesTask, 1);
            }
        }

        private void SetRecommendRankList(IDictionary<int, RecommendRankPer> ranks)
        {
            RecommerRankList.Clear();
            foreach (var item in ranks)
            {
                RecommerRankList.Add(item.Value);
                var playerEntity = DataCenter.PlayerInfoData.Get(item.Value.RoleDigest.RoleId);
                if (playerEntity == null)
                {
                    playerEntity = new PlayerInfoEntity(item.Value.RoleDigest, item.Value.CampDigest);
                    DataCenter.PlayerInfoData.Add(playerEntity);
                }
                else
                {
                    playerEntity.SetRoleInfo(item.Value.RoleDigest);
                    playerEntity.SetDetailInfo(item.Value.CampDigest);
                }
                playerEntity.SetIsRobot(item.Value.IsRobot);
            }
            RecommerRankList.Sort((a, b) =>
            {
                long aPower = a.CampDigest?.SoloForm?.Power ?? 0;
                long bPower = b.CampDigest?.SoloForm?.Power ?? 0;
                if (aPower != bPower) return aPower.CompareTo(bPower);
                long aScore = a.Score;
                long bScore = b.Score;
                if (aScore != bScore) return bScore.CompareTo(aScore);
                return 0;
            });
        }

        //获取推荐列表
        private void HandleRecommendListSingleArena(IMessage message)
        {
            var data = message as RspRecommendListSingleArena;
            if (data.Status == 0)
            {
                RecommerRankList = new List<RecommendRankPer>();
                RecommerRankDic = data.RecommendRank.List;
                SetRecommendRankList(RecommerRankDic);
                FreeRefreshTimes = data.RecommendRank.FreeRefresh;
                //DataEvent.ArenaContriner.TriggerEvent(ArenaEventDataType.RecommendRankListChange);
            }
        }

        //刷新匹配推荐对手列表
        private void HandleRefreshRecommendListSingleArena(IMessage message)
        {
            var data = message as RspRefreshRecommendListSingleArena;
            if (data.Status != 0) return;
            RecommerRankList = new List<RecommendRankPer>();
            RecommerRankDic = data.RecommendRank.List;
            SetRecommendRankList(RecommerRankDic);

            if (FreeRefreshTimes >= MaxFreeTimes)
            {
                DataCenter.BagData.ReduceItem(ItemConst.DiamondId, RefreshCostDiamonds);
            }

            FreeRefreshTimes = data.RecommendRank.FreeRefresh;

            //DataEvent.ArenaContriner.TriggerEvent(ArenaEventDataType.RecommendRankListChange);
        }

        //任务奖励数据
        private void HandleDrawTaskSingleArena(IMessage message)
        {
            var data = message as RspDrawTaskSingleArena;
            if (data.Status != 0) return;
            DataUtils.AddReward(data.Rewards);

            if (RewardTask == null)
                RewardTask = new Dictionary<int, long>();
            else
                RewardTask.Clear();
            if (data.ArenaTask.Draw != null)
            {
                foreach (var item in data.ArenaTask.Draw)
                {
                    RewardTask.Add(item.Key, item.Value);
                }
            }

            CheckCanGetAchiveRankRewardRedPoint();
        }

        //开始竞技场战斗
        private void HandleFightOneSingleArena(IMessage message)
        {
            var data = message as RspFightOneSingleArena;
            if (data.Status != 0) return;

            var atkInfo = data.AtkCamp;
            var atkForms = data.AtkCamp.SoloForm.Form;
            for (int i = 0; i < atkForms.Count; i++)
            {
                var form = atkForms[i];
                SetArenaForm(ArenaFormModeType.ATK_Mode, form);
            }
        }

        //竞技场战斗记录
        private void HandleBattleLogSingleArena(IMessage message)
        {
            var data = message as RspBattleLogSingleArena;
            if (data.Status != 0) return;
            BattleLogs = data.Lists;
            //DataEvent.ArenaContriner.TriggerEvent(ArenaEventDataType.BattleLogListChange);
        }

        //获取排行榜，战斗记录的玩家信息详情
        private void HandleSingleArenaOtherDigest(IMessage message)
        {
            var data = message as RspSingleArenaOtherDigest;
            if (data.Status != 0) return;
        }

        // 设置竞技场防守阵容
        private void HandleSetDefForm(IMessage message)
        {
            var data = message as RspSetDefForm;
            if (data.Status != 0) return;
            var forms = data.Form;
            for (int i = 0; i < forms.Count; i++)
            {
                SetArenaForm(ArenaFormModeType.DEF_Mode, forms[i]);
            }
        }

    }
}