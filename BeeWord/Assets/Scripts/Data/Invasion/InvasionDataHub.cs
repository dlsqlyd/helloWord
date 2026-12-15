using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using SP.Base;
using System.Collections.Generic;

namespace Slot.Data
{
    public class InvasionDataHub : BaseData
    {
        public int TotalChallenge { get; private set; } // 总挑战次数
        public long HighDmg { get; private set; } // 当前最高伤害
        public long CurDmg { get; private set; } // 当前最高伤害
        public int Rank { get; private set; } // 当前排名
        public int BossId { get; private set; } // 当前bossId
        public int LookAdTime { get; private set; } // 观看广告的次数
        public int UseFree { get; private set; } // 免费使用次数
        public bool CanRewardRankReward { get; private set; } // 是否可以领取奖励
        public long DailyRefreshAt { get; private set; }
        public List<NormalRankInfo> RankList { get; private set; }
        public RankSelfInfo RankSelfInfo { get; private set; }
        public RankSelfInfo LastDayRankInfo { get; private set; } // 昨日排名

        /// <summary>恶魔入侵活动每日挑战次数</summary>
        public int DailyChallengeTimes => 1;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.BossInvasion_challenge_times).Value;

        /// <summary>恶魔入侵活动每日可观看广告次数</summary>
        public int DailySeeAdTimes => 1;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.BossInvasion_challenge_ad_times).Value;

        public BossInvasionCfg BossInvasionCfg { get; private set; }

        public bool Seen { get; private set; } // 是否点开过活动任务界面

        //protected override void InitData()
        //{
        //    if (RankList == null) RankList = new List<NormalRankInfo>();
        //    else RankList.Clear();
        //}

        public override void HandleSync(RspSync syncData)
        {
            Seen = false;
            SetInvasionData(syncData.ActInvasionMgr);
        }

        public void SetSeen(bool seen)
        {
            Seen = seen;
            CheckChallengeRedPoint();
        }

        private void CheckChallengeRedPoint()
        {
            bool bOpen = false;//DataUtils.CheckModuleIsOpen((int)FunctionType.Invasion);
            if (!bOpen)
            {
                return;
            }

            if (Seen)
            {
                return;
            }

           
        }

        private void CheckRewardRedPoint()
        {
            bool bOpen = false;//DataUtils.CheckModuleIsOpen((int)FunctionType.Invasion);
            if (!bOpen)
            {
                return;
            }

        }

        public void SetHighDamage(long dmg)
        {
            if (dmg > HighDmg)
                HighDmg = dmg;
        }
        public void SeCurDamage(long dmg)
        {
            CurDmg = dmg;
        }

        private void SetInvasionData(ActInvasionMgr data)
        {
            if (data == null)
            {
                HighDmg = 0;
                TotalChallenge = 0;
                Rank = 0;
                LookAdTime = 0;
                SetBossId(1);
            }
            else
            {
                LookAdTime = data.LookAdv;
                RankSelfInfo = data.NowData;
                LastDayRankInfo = data.LastDay;
                CanRewardRankReward = data.CanDrawRank;
                Rank = data.NowData.Index;
                HighDmg = data.NowData.Score;
                UseFree = data.UseFree;
                TotalChallenge = data.BattleTodayNum;
                DailyRefreshAt = data.DailyRefreshAt;
                SetBossId(data.BossId);
            }
            CheckRewardRedPoint();
            CheckChallengeRedPoint();
        }

        private void SetBossId(int bossId)
        {
            BossId = bossId;
            BossInvasionCfg = ConfigCenter.BossInvasionCfgColl.GetDataById(bossId);
            if (BossInvasionCfg == null)
            {
                RELog.LogError($"BossInvasionCfg config is null, BossId = {bossId}");
            }
        }

        // 获取当前宝箱层数
        public int GetBoxFloor()
        {
            var cfg = ConfigCenter.BossInvasionDmgRewardCfgColl.GetDataById(BossId);
            return cfg?.ChestNum ?? 0;
        }

        public int GetRemainChallengeTimes()
        {
            int remainTimes = DailyChallengeTimes + LookAdTime - TotalChallenge;
            if (remainTimes < 0) remainTimes = 0;
            return remainTimes;
        }

        public int GetRemainAdCanChallengeTimes()
        {
            int remainTimes = DailySeeAdTimes - LookAdTime;
            if (remainTimes < 0) remainTimes = 0;
            return remainTimes;
        }

        //protected override void InitEventListener()
        //{
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, HandlePlayerUp);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActInvasionBattle, HandleRspActInvasionBattle);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActInvasionRank, HandleRspActInvasionRank);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActInvasionSync, HandleRspActInvasionSync);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookAdvInvasion, HandleRspLookAdvInvasion);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawRankInvasion, HandleRspDrawRankInvasion);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, HandlePlayerUp);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActInvasionBattle, HandleRspActInvasionBattle);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActInvasionRank, HandleRspActInvasionRank);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActInvasionSync, HandleRspActInvasionSync);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookAdvInvasion, HandleRspLookAdvInvasion);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawRankInvasion, HandleRspDrawRankInvasion);
        //}


        private void HandleRspActInvasionRank(IMessage message)
        {
            var data = message as RspActInvasionRank;
            if (data.Status != 0) return;
            RankList.Clear();
            RankSelfInfo = data.RankSelfInfo;
            Rank = data.RankSelfInfo.Index;
            HighDmg = data.RankSelfInfo.Score;
            for (int i = 0; i < data.RankList.Count; i++)
            {
                RankList.Add(data.RankList[i]);
            }
        }

        private void HandleRspActInvasionSync(IMessage message)
        {
            var data = message as RspActInvasionSync;
            if (data.Status != 0) return;
            SetInvasionData(data.Data);
            if (RankSelfInfo != null)
            {
                RankSelfInfo.Index = Rank;
                RankSelfInfo.Score = HighDmg;
            }
            CheckChallengeRedPoint();
        }

        private void HandleRspActInvasionBattle(IMessage message)
        {
            var data = message as RspActInvasionBattle;
            if (data.Status == 0)
            {
                TotalChallenge++;
                DailyRefreshAt = data.Data.DailyRefreshAt;
                DataUtils.AddReward(data.Rewards);
                CheckChallengeRedPoint();
            }
        }

        private void HandleRspLookAdvInvasion(IMessage message)
        {
            var data = message as RspLookAdvInvasion;
            if (data.Status == 0)
            {
                SetInvasionData(data.Data);
                CheckChallengeRedPoint();
            }
        }

        private void HandleRspDrawRankInvasion(IMessage message)
        {
            var data = message as RspDrawRankInvasion;
            if (data.Status == 0)
            {
                CanRewardRankReward = false;
                DataUtils.AddReward(data.Rewards);
                CheckRewardRedPoint();
            }
        }

        private void HandleCrossDay()
        {
            TotalChallenge = 0;
            LookAdTime = 0;
        }

        private void HandlePlayerUp(int oldLv)
        {
           /* if (DataUtils.CheckModuleIsOpen((int)FunctionType.Invasion))
            {
                CheckChallengeRedPoint();
            }*/
        }

    }
}