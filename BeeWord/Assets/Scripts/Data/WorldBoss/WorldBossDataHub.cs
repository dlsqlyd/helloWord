using System;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using SP.Base;
using UnityEngine;

namespace Slot.Data
{
    public class WorldBossDataHub : BaseData
    {
        #region const

        public int ConstWorldbossTime => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WorldbossTime).Value; //  世界boss初始战斗时间（X秒）	60	
        public int ConstWorldbossTimeAdd => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WorldbossTimeAdd).Value; //  每击杀一个boss，增加的战斗时间（X秒）	5	
        public int ConstWorldbossTimeLimit => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WorldbossTimeLimit).Value; //  世界boss战斗时间上限（X秒）
        public List<int> ConstWorldbossFeature => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WorldbossFeature).ValueList; //  世界boss每日词缀属性（skill表流水ID）		[10010,10020,10030]
        public int ConstWorldbossChallengeFreeTimes => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WorldbossChallengeFreeTimes).Value; //  世界boss每日免费挑战次数	3	
        public int ConstWorldbossChallengeAdTimes => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WorldbossChallengeAdTimes).Value; //  世界boss每日广告挑战次数	2	

        #endregion

        public int CurBossLayer { get; private set; } // 当前boss层级(从0开始)
        public int CurMaxKillLayer { get; private set;  } // 当日最高击杀层级(用于扫荡）
        public int HistoryMaxLayer { get; private set;  } // 历史最高击杀层级
        public bool IsNewMaxKillLayer { get; private set;  }
        public int TotalChallengeCount { get; private set; } // 当日挑战次数（用于判断是否可扫荡）
        public long MaxDmg { get; private set; } // 当日最高单次伤害(用于扫荡)
        public long HistoryMaxDmg { get; private set; } // 历史最高单次伤害
        public bool isNewMaxDmg { get; private set; } 
        public int AffixId { get; private set; } // 今日词缀id(Skill表的流水ID)
        
        public List<NormalRankInfo> RankList { get; private set; } // 排行榜
        public RankSelfInfo SelfRank { get; private set; } // 自己排名


        private int freeChallengeTimes; // 已用免费次数
        private int adChallengeTimes; // 已用广告次数

        private int dailyLookAdTimes; // 今日观看广告次数

        protected override void InitData()
        {
            base.InitData();
            if (RankList == null) RankList = new List<NormalRankInfo>();
            else RankList.Clear();
        }

        public override void HandleSync(RspSync syncData)
        {
        }

        private void SetData(WorldBossMgr data)
        {
            CurBossLayer = data.CurBossLayer;
            CurMaxKillLayer = data.MaxKillLayer;
            HistoryMaxLayer = data.HistoryMaxLv;
            TotalChallengeCount = data.ChallengeCount;
            MaxDmg = data.MaxDmg;
            HistoryMaxDmg = data.HistoryMaxDmg;
            freeChallengeTimes = data.FreeTimes;
            adChallengeTimes = data.AdTimes;
            dailyLookAdTimes = data.DailyLookAdvTimes;
            isNewMaxDmg = false;
            IsNewMaxKillLayer = false;
            CheckFreeChallengeRedPoint();
        }

        private void AddTotalChallengeTimes(int time)
        {
            int remainFreeTimes = GetRemainFreeChallengeTime();
            if (remainFreeTimes > 0) freeChallengeTimes += time;
            else adChallengeTimes += time;
            TotalChallengeCount += time;
        }

        // 剩余挑战次数，包含了广告次数
        public int GetAllRemainChallengeTime()
        {
            int remainTime = ConstWorldbossChallengeFreeTimes + dailyLookAdTimes - freeChallengeTimes - adChallengeTimes;
            if (remainTime < 0) remainTime = 0;
            return remainTime;
        }

        // 获取剩余可观看广告次数
        public int GetRemainLookAdTimes()
        {
            int remainTime = ConstWorldbossChallengeAdTimes - dailyLookAdTimes;
            if (remainTime < 0) remainTime = 0;
            return remainTime;
        }

        // 获取当前剩余免费次数
        public int GetRemainFreeChallengeTime()
        {
            int maxFreeTime = ConstWorldbossChallengeFreeTimes;
            int usedFreeTimes = freeChallengeTimes;
            int remainTime = maxFreeTime - usedFreeTimes;
            if (remainTime < 0) remainTime = 0;
            return remainTime;
        }

        // 获取当前获得的挑战总次数
        public int GetTotalTimes()
        {
            int time = ConstWorldbossChallengeFreeTimes + dailyLookAdTimes;
            return time;
        }

        public WorldBossCfg GetCurWorldBossCfg()
        { 
            int layer = CurBossLayer;
            if (layer <= 0) layer = 1;
            var cfg = ConfigCenter.WorldBossCfgColl.GetDataById(layer);
            if (cfg == null)
            {
                var cfgs = ConfigCenter.WorldBossCfgColl.DataItems;
                cfg = cfgs[0];
            }
            return cfg;
        }

        // 有免费次数红点
        private void CheckFreeChallengeRedPoint()
        {
            var isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.WorldBoss);
            if (!isUnLock) 
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.WorldBossCanFreeChallenge);
                return;
            }

            int remainTime = GetRemainFreeChallengeTime();
            if (remainTime > 0)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.WorldBossCanFreeChallenge);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.WorldBossCanFreeChallenge);
            }
        }


        protected override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.FunctionOpenContainer.AddListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossSync, HandleRspWorldBossSync);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossChallenge, HandleRspWorldBossChallenge);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossSettle, HandleRspWorldBossSettle);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossSweep, HandleRspWorldBossSweep);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossRank, HandleRspWorldBossRank);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossLookAdv, HandleRspWorldBossLookAdv);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.FunctionOpenContainer.RemoveListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossSync, HandleRspWorldBossSync);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossChallenge, HandleRspWorldBossChallenge);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossSettle, HandleRspWorldBossSettle);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossSweep, HandleRspWorldBossSweep);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossRank, HandleRspWorldBossRank);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossLookAdv, HandleRspWorldBossLookAdv);
        }

        private void HandleCrossDay()
        {
            freeChallengeTimes = 0;
            adChallengeTimes = 0;
            dailyLookAdTimes = 0;
            CheckFreeChallengeRedPoint();
        }

        private void HandleFunctionUnLock(int functionId)
        {
            if (functionId != (int)FunctionType.WorldBoss) return;
            CheckFreeChallengeRedPoint();
        }

        private void HandleRspWorldBossSync(IMessage message)
        {
            RspWorldBossSync data = message as RspWorldBossSync;
            if (data.Status != 0) return;
            SetData(data.WorldBossMgr);
            AffixId = data.AffixId;
        }

        private void HandleRspWorldBossChallenge(IMessage message)
        {
            RspWorldBossChallenge data = message as RspWorldBossChallenge;
            if (data.Status != 0) return;
            CurBossLayer = data.BossLayer;
        }

        private void HandleRspWorldBossSettle(IMessage message)
        {
            RspWorldBossSettle data = message as RspWorldBossSettle;
            if (data.Status != 0) return;
            IsNewMaxKillLayer = data.KillLayer > HistoryMaxLayer;
            if (data.MaxKillLayer > CurMaxKillLayer)
                CurMaxKillLayer = data.MaxKillLayer;
            if (data.KillLayer > HistoryMaxLayer)
                HistoryMaxLayer = data.KillLayer;
            CurBossLayer = data.KillLayer;
            isNewMaxDmg = data.BossDmg > HistoryMaxDmg;
            if (data.BossDmg > HistoryMaxDmg)
                HistoryMaxDmg = data.BossDmg;
            AddTotalChallengeTimes(1); // 需要增加一次挑战次数
            DataUtils.AddReward(data.Rewards);
            DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.WorldBossChallengeTimesTask, 1);
            DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.DoTask, DailyTaskType.WorldBossChallengeTimesTask, 1);
            // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.WorldBossChallengeTimesTask, 1);
            CheckFreeChallengeRedPoint();
        }

        private void HandleRspWorldBossSweep(IMessage message)
        {
            RspWorldBossSweep data = message as RspWorldBossSweep;
            if (data.Status != 0) return;
            AddTotalChallengeTimes(1);
            DataUtils.AddReward(data.Rewards);
            DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.WorldBossChallengeTimesTask, 1);
            DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.DoTask, DailyTaskType.WorldBossChallengeTimesTask, 1);
            // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.WorldBossChallengeTimesTask, 1);
            CheckFreeChallengeRedPoint();
        }

        // 世界boss排行榜
        private void HandleRspWorldBossRank(IMessage message)
        {
            RspWorldBossRank data = message as RspWorldBossRank;
            if (data.Status != 0) return;
            SelfRank = data.RankSelfInfo;
            RankList.Clear();
            RankList.AddRange(data.RankList);
        }

        private void HandleRspWorldBossLookAdv(IMessage message)
        {
            RspWorldBossLookAdv data = message as RspWorldBossLookAdv;
            if (data.Status != 0) return;
            dailyLookAdTimes = data.DailyLookAdvTimes;
            CheckFreeChallengeRedPoint();
        }
    }
}