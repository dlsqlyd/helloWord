using System;
using System.Collections.Generic;
using Google.Protobuf;
using Slot.Config;
using Qd.Proto;
using SP.Base;
using Google.Protobuf.Collections;
using SP.Framework;
using UnityEditor;

namespace Slot.Data
{
    public class ToparenaDataHub : BaseData
    {
        public int CurZoneId => DataCenter.RoleData.ZoneId; //战区Id
        public int MaxFreeTime => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.TopArenaBattleTimes).Value; // 选拔赛每天最多挑战次数
        public int RefreshCostNum => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.TopArenaRefreshCost).Value; // 选拔赛推荐列表刷新消耗钻石数量
        public TopArenaState CurState { get; private set; } // 当前赛季阶段
        public int Season { get; private set; } // 当前赛季
        public long SeasonCd { get; private set; } // 距离下一阶段Cd
        public bool IsTrialDailySettle { get; private set; } // 是否是选拔赛每日结算期
        public int GroupId { get; private set; } // 当前所在组
        public List<NormalRankInfo> TrialRankList { get; private set; } // 选拔赛排行榜数据
        public RankSelfInfo TrialRankSelf { get; private set; } // 选拔赛个人排行榜
        public List<NormalRankInfo> HonorRankList { get; private set; } // 荣誉榜
        public List<NormalRankInfo> GroupRankList { get; private set; } // 小组赛排行榜 包含8个小组64人
        public List<NormalRankInfo> ChampionRankList { get; private set; } // 冠军赛排行榜
        public Dictionary<int, CampDigestDetail> ChampionRankCampDetailDic { get; private set; } // 冠军赛排行榜玩家详细数据
        public Dictionary<int, CampDigestDetail> GroupRankCampDetailDic { get; private set; } // 小组赛排行榜玩家详细数据
        public Dictionary<long, bool> FightPeopleDic { get; private set; } // 小组赛，冠军赛，当日已经挑战的人 k-roleid
        public RecommendRank RecommendRank { get; private set; } // 推荐列表
        public int RecommendFreeRefreshTime { get; private set; } // 免费推荐列表使用次数
        public List<BtLogSingleArena> RecordList { get; private set; } //战斗记录
        public int CurFightRoleId { get; private set; } // 当前挑战的对手Id

        private readonly int group_player_num = 8; // 每组最大人数

        private int challengedNum; // 选拔赛已经挑战次数
        private int timeSid;
        private bool seen;


        //protected override void InitData()
        //{
        //    if (TrialRankList == null) TrialRankList = new List<NormalRankInfo>();
        //    else TrialRankList.Clear();

        //    if (HonorRankList == null) HonorRankList = new List<NormalRankInfo>();
        //    else HonorRankList.Clear();

        //    if (GroupRankList == null) GroupRankList = new List<NormalRankInfo>();
        //    else GroupRankList.Clear();

        //    if (ChampionRankList == null) ChampionRankList = new List<NormalRankInfo>();
        //    else ChampionRankList.Clear();

        //    if (ChampionRankCampDetailDic == null) ChampionRankCampDetailDic = new Dictionary<int, CampDigestDetail>();
        //    else ChampionRankCampDetailDic.Clear();

        //    if (GroupRankCampDetailDic == null) GroupRankCampDetailDic = new Dictionary<int, CampDigestDetail>();
        //    else GroupRankCampDetailDic.Clear();

        //    if (FightPeopleDic == null) FightPeopleDic = new Dictionary<long, bool>();
        //    else FightPeopleDic.Clear();

        //    if (RecordList == null) RecordList = new List<BtLogSingleArena>();
        //    else RecordList.Clear();

        //    CurFightRoleId = 0;
        //}

        //protected override void ClearData()
        //{
        //    base.ClearData();
        //    RemoveTimeSchedule();
        //}

        public override void HandleSync(RspSync syncData)
        {
            seen = false;
        }

        private void SetDataMgr(TopArenaMgr data)
        {
            Season = data.Season;
            CurState = data.State;
            challengedNum = data.EnterTicket?.FreeTimes ?? 0;
            IsTrialDailySettle = data.IsTrialDailySettle;
            GroupId = data.GroupId;
            SetTrialRankData(data.RankList, data.RankSelfInfo);
            SetHonorRankData(data.HonorRank);
            SetGroupRankData(data.GroupRank, data.GroupRankCampDetail);
            SetChampionRankData(data.ChampionRank, data.ChampionRankCampDetail);
            SetFightPeople(data.FightPeople);
            StartCdTimeSchedule(data.SeasonCd);

            RefreshChallengeRedPoint();
        }

        public void SetSeen(bool seen)
        { 
            this.seen = seen;
            RefreshChallengeRedPoint();
        }

        // 选拔赛剩余挑战次数
        public int GetRemainFreeTime()
        {
            int maxTimes = MaxFreeTime;
            int remainTimes = maxTimes - challengedNum;
            if (remainTimes < 0) remainTimes = 0;
            return remainTimes;
        }

        // 冠军赛榜单玩家详情数据
        public CampDigestDetail GetChampionRankCampDetail(int roleId)
        { 
            ChampionRankCampDetailDic.TryGetValue(roleId, out var championRankDic);
            return championRankDic;
        }

        // 小组赛榜单玩家详情数据
        public CampDigestDetail GetGroupRankCampDetail(int roleId)
        {
            GroupRankCampDetailDic.TryGetValue(roleId, out var groupRankDic);
            return groupRankDic;
        }

        // 获取小组赛榜单数据
        public List<NormalRankInfo> GetGroupRank(int group)
        {
            int start = group * group_player_num - group_player_num; // 每组8个人
            int count = group_player_num;
            var list = GroupRankList.GetRange(start, count);
            return list;
        }

        // 判断当前玩家今日是否已经挑战过
        public bool IsRoleChallenged(int roleId)
        {
            return FightPeopleDic.ContainsKey(roleId);
        }

        // 判断是否进入冠军赛
        public bool IsInChampion()
        {
            int roleId = DataCenter.RoleData.CurRole.Id;
            var rank = ChampionRankList.Find(r => r.RoleDigest.RoleId == roleId);
            return rank != null;
        }

        // 获取冠军赛个人最好排名
        public int GetSelfBestRank()
        {
            int roleId = DataCenter.RoleData.CurRole.Id;
            var rankIdx = ChampionRankList.FindIndex(r => r.RoleDigest.RoleId == roleId);
            if (rankIdx < 0)
            {
                List<NormalRankInfo> tmps = new List<NormalRankInfo>();
                tmps.AddRange(GroupRankList);
                tmps.Sort((a, b) => b.Score.CompareTo(a.Score));
                rankIdx = tmps.FindIndex(r => r.RoleDigest.RoleId == roleId);
            }
            int rank = rankIdx + 1;
            return rank;
        }

        public int GetTrialRankSelfIndex()
        {
            if (TrialRankSelf == null)
                return 0;
            return TrialRankSelf.Index;
        }


        private void SetTrialRankData(RepeatedField<NormalRankInfo> ranks, RankSelfInfo rankSelf)
        {
            TrialRankList.Clear();
            TrialRankList.AddRange(ranks);
            TrialRankSelf = rankSelf;
        }

        private void SetHonorRankData(RepeatedField<NormalRankInfo> ranks)
        {
            HonorRankList.Clear();
            HonorRankList.AddRange(ranks);
        }

        private void SetGroupRankData(RepeatedField<NormalRankInfo> ranks, MapField<int, CampDigestDetail> campDetails)
        {
            GroupRankCampDetailDic.Clear();
            GroupRankList.Clear();
            GroupRankList.AddRange(ranks);
            foreach (var item in campDetails)
            {
                GroupRankCampDetailDic.Add(item.Key, item.Value);
            }
        }

        private void SetChampionRankData(RepeatedField<NormalRankInfo> ranks, MapField<int, CampDigestDetail> campDetails)
        {
            ChampionRankCampDetailDic.Clear();
            ChampionRankList.Clear();
            ChampionRankList.AddRange(ranks);
            foreach (var item in campDetails)
            {
                ChampionRankCampDetailDic.Add(item.Key, item.Value);
            }
        }

        private void SetFightPeople(MapField<long, bool> fightPeoples)
        {
            FightPeopleDic.Clear();
            foreach (var item in fightPeoples)
            {
                FightPeopleDic.Add(item.Key, item.Value);
            }
        }


        private void StartCdTimeSchedule(long cd)
        {
            RemoveTimeSchedule();
            SeasonCd = cd;
            timeSid = RETime.Instance.CreateSchedule(() =>
            {
                // send sync msg
                SeasonCd--;
                if (SeasonCd <= 0)
                {
                    SendSyncTopArena();
                    SeasonCd = 0;
                    RemoveTimeSchedule();
                }
            }, 1, true);
        }

        private void RemoveTimeSchedule()
        {
            if (timeSid > 0)
            {
                RETime.Instance.UnSchedule(timeSid);
                timeSid = 0;
            }
        }

        private void SetRecommendRank(RecommendRank recommend)
        {
            RecommendRank = recommend;
            RecommendFreeRefreshTime = recommend?.FreeRefresh ?? 0;
        }

        private void SetRecordList(RepeatedField<BtLogSingleArena> data)
        {
            RecordList.Clear();
            RecordList.AddRange(data);
        }

        private void RefreshChallengeRedPoint()
        {
          /*  if (!DataUtils.CheckModuleIsOpen((int)FunctionType.TopArena))
            {
                return;
            }*/

            if (seen)
            {
                return;
            }

            bool needShowRedPoint = false;
            int remainTime = GetRemainFreeTime();
            if (CurState == TopArenaState.Tastrials && remainTime > 0)
            {
                needShowRedPoint = true;
            }
        }

        private void SendSyncTopArena()
        {
            var data = new ReqSyncTopArena();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncTopArena, data);
        }

        //protected override void InitEventListener()
        //{
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncTopArena, HandleSyncTopArena);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleTrialTopArena, HandleSettleTrialTopArena);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRecommendListTopArena, HandleRecommendListTopArena);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshRecommendListTopArena, HandleRefreshRecommendListTopArena);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFightOneTopArena, HandleFightOneTopArena);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDefRoleCampTopArena, HandleDefRoleCampTopArena);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleLogTopArena, HandleBattleLogTopArena);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTopArenaOtherDigest, HandleTopArenaOtherDigest);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleTopArena, HandleRspSettleTopArena);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFightOneGroupCampTopArena, HandleRspFightOneGroupCampTopArena);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncTopArena, HandleSyncTopArena);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleTrialTopArena, HandleSettleTrialTopArena);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRecommendListTopArena, HandleRecommendListTopArena);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshRecommendListTopArena, HandleRefreshRecommendListTopArena);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFightOneTopArena, HandleFightOneTopArena);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDefRoleCampTopArena, HandleDefRoleCampTopArena);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleLogTopArena, HandleBattleLogTopArena);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTopArenaOtherDigest, HandleTopArenaOtherDigest);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleTopArena, HandleRspSettleTopArena);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFightOneGroupCampTopArena, HandleRspFightOneGroupCampTopArena);

        //}

        private void HandleCrossDay()
        {
            FightPeopleDic.Clear();
        }

        private void HandleSyncTopArena(IMessage message)
        {
            var data = message as RspSyncTopArena;
            if (data.Status != 0) return;
            SetDataMgr(data.TopArenaMgr);
        }

        private void HandleSettleTrialTopArena(IMessage message)
        {
            var data = message as RspSettleTrialTopArena;
            if (data.Status == 0)
            {
                DataUtils.AddReward(data.Rewards);
            }
        }

        private void HandleRecommendListTopArena(IMessage message)
        {
            var data = message as RspRecommendListTopArena;
            if (data.Status != 0) return;
            SetRecommendRank(data.RecommendRank);
        }

        private void HandleRefreshRecommendListTopArena(IMessage message)
        {
            var data = message as RspRefreshRecommendListTopArena;
            if (data.Status != 0) return;
            SetRecommendRank(data.RecommendRank);
            DataCenter.BagData.ReduceItem(ItemConst.DiamondId, RefreshCostNum);
        }

        private void HandleFightOneTopArena(IMessage message)
        {
            var data = message as RspFightOneTopArena;
            if (data.Status != 0) return;

            CurFightRoleId = data.FightRoleId;
        }

        private void HandleDefRoleCampTopArena(IMessage message)
        {
            var data = message as RspDefRoleCampTopArena;
            if (data.Status != 0) return;
        }

        private void HandleBattleLogTopArena(IMessage message)
        {
            var data = message as RspBattleLogTopArena;
            if (data.Status != 0) return;
            SetRecordList(data.Lists);
        }

        private void HandleTopArenaOtherDigest(IMessage message)
        {
            var data = message as RspTopArenaOtherDigest;
            if (data.Status != 0) return;
        }

        // 小组，冠军战斗结算
        private void HandleRspSettleTopArena(IMessage message)
        {
            var data = message as RspSettleTopArena;
            if (data.Status != 0) return;
            DataUtils.AddReward(data.Rewards);
            //GroupId = data.GroupId;
        }

        private void HandleRspFightOneGroupCampTopArena(IMessage message)
        {
            var data = message as RspFightOneGroupCampTopArena;
            if (data.Status != 0) return;

            CurFightRoleId = data.FightRoleId;
        }
    }
}