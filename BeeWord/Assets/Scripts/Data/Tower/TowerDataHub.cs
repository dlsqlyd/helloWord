using System;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using SP.Base;
using UnityEngine;

namespace Slot.Data
{
    public class TowerDataHub : BaseData
    {
        #region const

        public int TowerTimeLimit => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.TowerTimeLimit).Value; // 爬塔每日次数上限 10
        public int TowerADTimeLimit => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.TowerADTimeLimit).Value; // 爬塔每日广告次数上限 3
        public int TowerRefreshSkillADTimeLimit => ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.TowerPowerADRefresh).Value; // 爬塔每次挑战技能随机广告次数上限 3

        #endregion

        public int CurPassedFloorCfgId { get; private set; } // 当前最大挑战成功的层 TowerFloor配置表id
        public BattleInfo BattleInfo { get; private set; }
        public List<NormalRankInfo> RankList { get; private set; } // 排行榜
        public RankSelfInfo SelfRank { get; private set; } // 自己排名
        public int CurFightFloorId { get; private set; } // 当前挑战的floorId

        private int fightAdv; // 看广告获得额外挑战上限
        private int fightFreeUse; // 已经使用免费挑战次数
        public Dictionary<int, int> TotalFloorNumDic { get; private set; } 
         private int LimitFloorLevel; // 


        protected override void InitData()
        {
            base.InitData();
            if (RankList == null) RankList = new List<NormalRankInfo>();
            else RankList.Clear();
            if (TotalFloorNumDic == null) TotalFloorNumDic = new Dictionary<int, int>();
            else TotalFloorNumDic.Clear();
            fightAdv = 0;
            fightFreeUse = 0;
            LimitFloorLevel = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.TowerKeyFloor).Value;
        }

        public override void HandleSync(RspSync syncData)
        {
            var towerFloorMgr = syncData.TowerFloorMgr;
            SetTowerData(towerFloorMgr);
        }

        public override void AfterSync()
        {
            CheckCanChallengeRedPoint();
        }

        private void SetTowerData(TowerFloorMgr data)
        {
            CurPassedFloorCfgId = data.MaxPassFloor;
            // if (CurPassedFloorCfgId == 0)
            // {
            //     var list = ConfigCenter.TowerFloorCfgColl.DataItems;
            //     CurPassedFloorCfgId = list[0].Id;
            //     for (int i = 0; i < list.Count; i++)
            //     {
            //         if (list[i].Id < CurPassedFloorCfgId)
            //         {
            //             CurPassedFloorCfgId = list[i].Id;
            //         }
            //     }
            // }
            fightAdv = data.FightAdv;
            fightFreeUse = data.FightFreeUse;
            BattleInfo = data.BattleInfo;
            CheckCanChallengeRedPoint();
        }


        //小于30关都从第一关开始打，大于30关从第30关开始打
        public int GetCurCanFightId(out bool isRealMax)
        {
            isRealMax = false;
            var cfg = ConfigCenter.TowerFloorCfgColl.GetDataById(CurPassedFloorCfgId);
            if (cfg == null)
                return 1001;
            if (cfg.Floor < LimitFloorLevel)
                return cfg.Chapter * 1000 + 1;
            isRealMax = true;
            return CurPassedFloorCfgId;
        }

        // 获取当前通关的最大层配置,如果一关都未打过，返回空值
        public TowerFloorCfg GetPassedTowerMaxFloorCfg()
        {
            var cfg = ConfigCenter.TowerFloorCfgColl.GetDataById(CurPassedFloorCfgId);
            return cfg;
        }
        
        //获取当前难度的第一关
        public TowerFloorCfg GetFirstFloorInCurDiff()
        {
            var curPassedCfg = ConfigCenter.TowerFloorCfgColl.GetDataById(CurPassedFloorCfgId);
            int diff = 1; //普通难度
            if (curPassedCfg != null)
            {
                diff = curPassedCfg.LastFloor == 1 ? curPassedCfg.Chapter + 1 : curPassedCfg.Chapter;
            }
            var list = ConfigCenter.TowerFloorCfgColl.DataItems;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Chapter == diff && list[i].Floor == 1)
                {
                    return list[i];
                }
            }
            return null;
        }
        
        public int GetFloorCountByDiff(int diff)
        {
            if (TotalFloorNumDic.ContainsKey(diff))
                return TotalFloorNumDic[diff];
            var list = ConfigCenter.TowerFloorCfgColl.DataItems;
            int count = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Chapter == diff)
                {
                    count++;
                }
            }
            TotalFloorNumDic.Add(diff, count);
            return count;
        }

        // 获取当前可挑战的层, 如果通关到最后一个难度最后一层，则返回空值
        public TowerFloorCfg GetChallengeFloorCfg()
        {
            int difficult = 1;
            int nextFloor = 1;
            var curPassedCfg = ConfigCenter.TowerFloorCfgColl.GetDataById(CurPassedFloorCfgId);
            if (curPassedCfg != null)
            {
                difficult = curPassedCfg.Chapter;
                nextFloor = curPassedCfg.Floor + 1;
                if (curPassedCfg.LastFloor == 1) // 当前难度关卡最后一层
                {
                    difficult += 1;
                    nextFloor = 1;
                }
            }

            var cfg = ConfigCenter.TowerFloorCfgColl.GetData(c => c.Chapter == difficult && c.Floor == nextFloor);
            return cfg;
        }

        // 是否所有难度所有关卡都通关了
        public bool IsAllFloorPassed()
        {
            var cfgs = ConfigCenter.TowerFloorCfgColl.DataItems;
            var maxCfg = cfgs[cfgs.Count - 1];
            return maxCfg.Id == CurPassedFloorCfgId;
        }

        // 剩余挑战次数，包含了广告次数
        public int GetAllRemainChallengeTime()
        {
            int remainTime = TowerTimeLimit + fightAdv - fightFreeUse;
            if (remainTime < 0) remainTime = 0;
            return remainTime;
        }

        // 获取剩余可观看广告次数
        public int GetRemainLookAdTimes()
        {
            int remainTime = TowerADTimeLimit - fightAdv;
            if (remainTime < 0) remainTime = 0;
            return remainTime;
        }

        // 获取当前剩余免费次数
        public int GetRemainFreeChallengeTime()
        {
            int remainTime = TowerTimeLimit - TowerADTimeLimit - fightFreeUse;
            if (remainTime < 0) remainTime = 0;
            return remainTime;
        }

        // 获取当前获得的挑战总次数
        public int GetTotalTimes()
        {
            int time = TowerTimeLimit + fightAdv;
            return time;
        }

        // 获取刷新技能剩余广告次数
        public int GetRefershSkillRemainAdTimes()
        {
            int useAdTimes = BattleInfo?.AdRefreshSkillTimes ?? 0;
            int remainTime = TowerRefreshSkillADTimeLimit - useAdTimes;  // TODO
            if (remainTime < 0) remainTime = 0;
            return remainTime;
        }

        // 有免费次数红点
        private void CheckCanChallengeRedPoint()
        {
            var isUnLock = DataUtils.CheckModuleIsOpen((int)FunctionType.Tower);
            if (!isUnLock)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.TowerCanChallenge);
                return;
            }

            bool isAllPassed = IsAllFloorPassed();
            if (isAllPassed)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.TowerCanChallenge);
                return;
            }

            int remainTime = GetAllRemainChallengeTime();
            if (remainTime > 0)
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.TowerCanChallenge);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.TowerCanChallenge);
            }
        }

        protected override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.FunctionOpenContainer.AddListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspQuickFightTowerFloor, HandleRspQuickFightTowerFloor);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBeforeFightSyncTowerFloor, HandleRspBeforeFightSyncTowerFloor);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPassFightTowerFloor, HandleRspPassFightTowerFloor);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshSkillTowerFloor, HandleRspRefreshSkillTowerFloor);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRankTowerFloor, HandleRspRankTowerFloor);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAddFightTimesByAdvTowerFloor, HandleRspAddFightTimesByAdvTowerFloor);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectSkillTowerFloor, HandleRspSelectSkillTowerFloor);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.FunctionOpenContainer.RemoveListener<int>(FunctionOpenType.NewFunctionUnLock, HandleFunctionUnLock);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspQuickFightTowerFloor, HandleRspQuickFightTowerFloor);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBeforeFightSyncTowerFloor, HandleRspBeforeFightSyncTowerFloor);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPassFightTowerFloor, HandleRspPassFightTowerFloor);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshSkillTowerFloor, HandleRspRefreshSkillTowerFloor);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRankTowerFloor, HandleRspRankTowerFloor);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAddFightTimesByAdvTowerFloor, HandleRspAddFightTimesByAdvTowerFloor);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectSkillTowerFloor, HandleRspSelectSkillTowerFloor);
        }

        private void HandleCrossDay()
        {
            fightAdv = 0;
            fightFreeUse = 0;
            CheckCanChallengeRedPoint();
        }

        private void HandleFunctionUnLock(int functionId)
        {
            if (functionId != (int)FunctionType.Tower) return;
            CheckCanChallengeRedPoint();
        }

        private void HandleRspQuickFightTowerFloor(IMessage message)
        {
            RspQuickFightTowerFloor data = message as RspQuickFightTowerFloor;
            if (data.Status != 0) return;
            SetTowerData(data.Data);
            DataUtils.AddReward(data.Rewards);
            DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.DoTask,DailyTaskType.TowerChallengeTimesTask,1);
            // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.TowerChallengeTimesTask, 1);
            DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.TowerChallengeTimesTask, 1);
        }

        private void HandleRspBeforeFightSyncTowerFloor(IMessage message)
        {
            RspBeforeFightSyncTowerFloor data = message as RspBeforeFightSyncTowerFloor;
            if (data.Status != 0) return;
            CurFightFloorId = data.FloorId;
            SetTowerData(data.Data);
        }

        // 关卡结算
        private void HandleRspPassFightTowerFloor(IMessage message)
        {
            RspPassFightTowerFloor data = message as RspPassFightTowerFloor;
            if (data.Status != 0) return;
            DataCenter.TowerData.CurFightFloorId = data.FloorId;
            SetTowerData(data.Data);
            DataUtils.AddReward(data.Rewards);
            DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.DoTask,DailyTaskType.TowerChallengeTimesTask,1);
            // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.TowerChallengeTimesTask, 1);
            DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.TowerChallengeTimesTask, 1);
        }

        // 刷新技能
        private void HandleRspRefreshSkillTowerFloor(IMessage message)
        {
            RspRefreshSkillTowerFloor data = message as RspRefreshSkillTowerFloor;
            if (data.Status != 0) return;
            SetTowerData(data.Data);
        }

        private void HandleRspRankTowerFloor(IMessage message)
        {
            RspRankTowerFloor data = message as RspRankTowerFloor;
            if (data.Status != 0) return;
            SelfRank = data.RankSelfInfo;
            RankList.Clear();
            RankList.AddRange(data.RankList);
        }

        // 看广告增加挑战次数
        private void HandleRspAddFightTimesByAdvTowerFloor(IMessage message)
        {
            RspAddFightTimesByAdvTowerFloor data = message as RspAddFightTimesByAdvTowerFloor;
            if (data.Status != 0) return;
            SetTowerData(data.Data);
        }

        // 选择技能 
        private void HandleRspSelectSkillTowerFloor(IMessage message)
        {
            RspSelectSkillTowerFloor data = message as RspSelectSkillTowerFloor;
            if (data.Status != 0) return;
            SetTowerData(data.Data);
        }
    }
}