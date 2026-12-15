using Qd.Proto;
using Slot.Config;
using Google.Protobuf;
using System.Collections.Generic;
using System;
using System.Collections;
using UnityEngine;
using Google.Protobuf.Collections;

namespace Slot.Data
{
    public class AdventureDataHub : BaseData
    {
        public int ConstAdventureAutoCloseLevel = ConfigCenter.ConstCfgColl.GetDataById((int) ConstCfgId.adventureClose).Value; // 冒险X秒自动关闭结算界面,在通过冒险指定关卡后才会出现

        public int PassLevel { get; private set; } // 通关的最大关卡
        public int CurLevel => GetCurLevel(); // 当前正在挑战的关卡
        public int CurChapter => GetCurChapter(); // 当前所在章节，未通过
        public int BattleChapter => GetCurChapter(); // 当前所在章节，未通过
        public int BattleLevel => CurLevel; //
        public int MaxCfgChapter { get; private set; } // 配置最大章节
        public int MaxCfgLevel { get; private set; } // 配置的最大关卡
        public long LastSettleAt = 0;
        public int[] AtkHeroIds = new int[] { 0, 0, 0, 0, 0 };
        public long lastTickTime = 0;
        public List<RewardData> DropRewardDatas = new List<RewardData>();
        public List<int> AchieveRewardLevelIds = new List<int>(); // 已领取进度奖励的关卡ID列表
        public List<int> StageRewardLevelIds => AchieveRewardLevelIds;

        public long CurPower { get; private set; } // 当前主线体力
        public long PowerRestoreCd { get; private set; } // 下一次体力恢复的剩余秒数
        public int DailyBuyPowerCount { get; private set; } // 当日钻石购买体力次数
        public int MaxPower { get; private set; } // 自然恢复体力上限
        public int RecoverPowerTime { get; private set; } // 每次体力恢复间隔秒数
        public int RecoverPowerNum { get; private set; } // 每次自然恢复的体力数量
        public int MainChapterPowerBuyAdd { get; private set; } // 单次钻石购买增加体力
        public int MainChapterPowerItemAdd { get; private set; } // 单个体力道具增加体力
        public List<int> MainChapterPowerBuyCost { get; private set; } // 每次钻石购买体力消耗

        public Dictionary<int, List<Reward>> StageRewardDic = new();
        private Dictionary<int, List<MainChapterCfg>> cfgDic;
        public bool IsShowNewChapter = false;
        private long nextPowerRecoverAt; // 下一次体力恢复的客户端时间戳
        // 服务端确认的当前章节最近一次通关棋盘
        private readonly Dictionary<int, MatchCell> _board = new Dictionary<int, MatchCell>();
        // 当前棋盘所属章节
        private int _boardChapter;

        protected override void InitData()
        {
            var maxPowerCfg = ConfigCenter.ConstCfgColl?.GetDataById((int)ConstCfgId.MainChapterPowerMax);
            var recoverPowerCfg = ConfigCenter.ConstCfgColl?.GetDataById((int)ConstCfgId.MainChapterPowerAddTimes);
            var recoverPowerNumCfg = ConfigCenter.ConstCfgColl?.GetDataById((int)ConstCfgId.MainChapterPowerAddNum);
            var buyPowerCostCfg = ConfigCenter.ConstCfgColl?.GetDataById((int)ConstCfgId.MainChapterPowerBuyCost);
            var buyPowerCfg = ConfigCenter.ConstCfgColl?.GetDataById((int)ConstCfgId.MainChapterPowerBuy);
            var itemPowerCfg = ConfigCenter.ConstCfgColl?.GetDataById((int)ConstCfgId.MainChapterPowerItem);

            MaxPower = maxPowerCfg?.Value ?? 0;
            RecoverPowerTime = Math.Max(0, recoverPowerCfg?.Value ?? 0);
            RecoverPowerNum = Math.Max(0, recoverPowerNumCfg?.Value ?? 0);
            MainChapterPowerBuyCost = buyPowerCostCfg?.ValueList ?? new List<int>();
            MainChapterPowerBuyAdd = buyPowerCfg?.Value ?? 0;
            MainChapterPowerItemAdd = itemPowerCfg?.Value ?? 0;
            if (maxPowerCfg == null || recoverPowerCfg == null || recoverPowerNumCfg == null || buyPowerCostCfg == null
                || buyPowerCfg == null || itemPowerCfg == null)
            {
                Debug.LogError("主线体力Const配置缺失，相关功能已使用安全零值");
            }
            if (RecoverPowerTime <= 0 || RecoverPowerNum <= 0)
            {
                Debug.LogError($"主线体力自然恢复配置缺失或非法 MainChapterPowerAddTimes(10004)={RecoverPowerTime} MainChapterPowerAddNum(10249)={RecoverPowerNum}，已停用本地自然恢复");
            }
            var list = ConfigCenter.MainChapterCfgColl.DataItems;
            var maxCfg = list[list.Count - 1];
            MaxCfgLevel = maxCfg.Id;
            MaxCfgChapter = maxCfg.Chapter;
        }

        protected override void ClearData()
        {
            if (cfgDic != null)
                cfgDic.Clear();
            lastTickTime = 0;
            CurPower = 0;
            PowerRestoreCd = 0;
            DailyBuyPowerCount = 0;
            nextPowerRecoverAt = 0;
            DropRewardDatas.Clear();
            AchieveRewardLevelIds.Clear();
            IsShowNewChapter = false;
            ClearBoard();
        }

        public override void HandleSync(RspSync syncData)
        {
            var data = syncData?.MainLevelMgr;
            if (data == null)
            {
                Debug.LogError("登录同步缺少MainLevelMgr");
                return;
            }
            // LastSettleAt = data.SettleAt;
            PassLevel = data.SettleLevelId;
            DailyBuyPowerCount = data.PowerBuyTimes;
            SetPowerState(data.Power, data.PowerRestoreCd, false);
            AchieveRewardLevelIds.Clear();
            AchieveRewardLevelIds.AddRange(data.AchieveRewardLevelIds);
            ReplaceBoard(data.CurLevelId, data.Board);
        }

        public override void AfterSync()
        {
            if (cfgDic == null)
                cfgDic = new Dictionary<int, List<MainChapterCfg>>();
            else
                cfgDic.Clear();

            var list = ConfigCenter.MainChapterCfgColl.DataItems;
            var count = ConfigCenter.MainChapterCfgColl.Count;
            var maxCfg = list[list.Count - 1];
            MaxCfgLevel = maxCfg.Id;
            MaxCfgChapter = maxCfg.Chapter;
            for (int i = 0; i < count; i++)
            {
                var cfg = list[i];
                int levelId = cfg.Id;
                int chapterId = GetChapterIdByLevelId(levelId); // PS:所属章节是通过关卡id除以100来确定的，这点是策划确定的
                if (!cfgDic.ContainsKey(chapterId))
                {
                    var cfgList = new List<MainChapterCfg>();
                    cfgList.Add(cfg);
                    cfgDic.Add(chapterId, cfgList);
                }
                else
                {
                    cfgDic[chapterId].Add(cfg);
                }


                if (chapterId > MaxCfgChapter) MaxCfgChapter = chapterId;
                if (levelId > MaxCfgLevel) MaxCfgLevel = levelId;
            }

            if (StageRewardDic == null)
            {
                StageRewardDic = new Dictionary<int, List<Reward>>();
            }
            else
            {
                StageRewardDic.Clear();
            }
            // for (int i = 0; i < count; i++)
            // {
            //     var cfg = list[i];
            //     if (cfg.StageReward != null)
            //     {
            //         StageRewardDic.Add(cfg.Id, cfg.StageReward);
            //     }
            // }
        }

        private int GetCurLevel()
        {
            var cfg = ConfigCenter.MainChapterCfgColl.GetDataById(PassLevel);
            if (cfg == null)
            {
                cfg = ConfigCenter.MainChapterCfgColl.DataItems[0];
                return cfg.Id;
            }

            int nextId = cfg.NextId;
            
            if (nextId == 0) 
                nextId = PassLevel + 1;
            if (nextId > MaxCfgLevel)
                nextId = MaxCfgLevel;
            return nextId;
        }

        protected override void InitEventListener()
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspChallengeMainLevel, HandleChallengeMainLevel);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBuyPowerMainLevel, HandleBuyPowerMainLevel);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspExchangePowerMainLevel, HandleExchangePowerMainLevel);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleSettleMainLevel);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawAchieveRewardMainLevel, HandleDrawAchieveRewardMainLevel);
            // DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspKillRewardMainLevel, HandleKillRewardMainLevel);
            // DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawRewardMainLevel, HandleRspDrawRewardMainLevel);
            //DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMainLevelRank, HandleRspMainLevelRank);
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);

        }

        protected override void RemoveEventListener()
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspChallengeMainLevel, HandleChallengeMainLevel);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBuyPowerMainLevel, HandleBuyPowerMainLevel);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspExchangePowerMainLevel, HandleExchangePowerMainLevel);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleSettleMainLevel);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawAchieveRewardMainLevel, HandleDrawAchieveRewardMainLevel);
            // DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspKillRewardMainLevel, HandleKillRewardMainLevel);
            // DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawRewardMainLevel, HandleRspDrawRewardMainLevel);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);

        }

        private void HandleTimeTick()
        {
            long time = DataUtils.GetClientUTCTime() - DataCenter.AdventureData.LastSettleAt / 1000;
            if (DataCenter.AdventureData.LastSettleAt <= 0)
                time = 0;
            long maxTime = DataCenter.HangUpData.MaxHangUpTime;
            if (lastTickTime <= maxTime && time >= maxTime)
            {
                //DataCenter.RedPointData.AddTriggerId(RPTrigerId.AdventureHangUpFull);
            }
            lastTickTime = time;

            if (CurPower >= MaxPower || nextPowerRecoverAt <= 0 || RecoverPowerTime <= 0 || RecoverPowerNum <= 0)
                return;

            long curTime = DataUtils.GetClientUTCTime();
            PowerRestoreCd = Math.Max(0, nextPowerRecoverAt - curTime);
            if (PowerRestoreCd > 0)
                return;

            long recoverCount = 1 + (curTime - nextPowerRecoverAt) / RecoverPowerTime;
            long missingPower = MaxPower - CurPower;
            // 恢复次数用于推进时间 恢复点数用于增加体力 补算仅需覆盖到满体力的次数
            recoverCount = Math.Min(recoverCount, (missingPower + RecoverPowerNum - 1) / RecoverPowerNum);
            CurPower += Math.Min(recoverCount * RecoverPowerNum, missingPower);
            if (CurPower >= MaxPower)
            {
                PowerRestoreCd = 0;
                nextPowerRecoverAt = 0;
            }
            else
            {
                nextPowerRecoverAt += recoverCount * RecoverPowerTime;
                PowerRestoreCd = Math.Max(0, nextPowerRecoverAt - curTime);
            }
            NotifyPowerChanged();
        }

        public void AddPower(long addNum)
        {
            if (addNum <= 0)
                return;

            CurPower += addNum;
            if (CurPower >= MaxPower)
            {
                PowerRestoreCd = 0;
                nextPowerRecoverAt = 0;
            }
            NotifyPowerChanged();
        }

        public void DelPower(long delNum)
        {
            if (delNum <= 0)
                return;

            long lastPower = CurPower;
            CurPower = Math.Max(0, CurPower - delNum);
            if (lastPower >= MaxPower && CurPower < MaxPower && RecoverPowerTime > 0 && RecoverPowerNum > 0)
            {
                PowerRestoreCd = RecoverPowerTime;
                nextPowerRecoverAt = DataUtils.GetClientUTCTime() + RecoverPowerTime;
            }
            NotifyPowerChanged();
        }

        private void HandleChallengeMainLevel(IMessage message)
        {
            var data = message as RspChallengeMainLevel;
            if (data == null || data.Status != 0)
            {
                return;
            }
            Debug.Log($"RspChallengeMainLevel Power={data.Power} PowerRestoreCd={data.PowerRestoreCd}");
            SetPowerState(data.Power, data.PowerRestoreCd);
            ReplaceBoard(data.LevelId, data.Board);
        }

        private void HandleBuyPowerMainLevel(IMessage message)
        {
            var data = message as RspBuyPowerMainLevel;
            if (data == null || data.Status != 0)
                return;

            DailyBuyPowerCount = data.PowerBuyTimes;
            SetPowerState(data.Power, data.PowerRestoreCd, false);
            if (data.Cost > 0)
                DataCenter.BagData.ReduceItem(ItemConst.DiamondId, data.Cost);
            NotifyPowerChanged();
        }

        private void HandleExchangePowerMainLevel(IMessage message)
        {
            var data = message as RspExchangePowerMainLevel;
            if (data == null || data.Status != 0)
                return;

            SetPowerState(data.Power, data.PowerRestoreCd, false);
            if (data.Num > 0)
                DataCenter.BagData.ReduceItem(ItemConst.BuyPowerItemId, data.Num);
            NotifyPowerChanged();
        }

        private void SetPowerState(long power, long powerRestoreCd, bool notify = true)
        {
            CurPower = Math.Max(0, power);
            PowerRestoreCd = CurPower >= MaxPower ? 0 : Math.Max(0, powerRestoreCd);
            nextPowerRecoverAt = PowerRestoreCd > 0 ? DataUtils.GetClientUTCTime() + PowerRestoreCd : 0;
            if (notify)
                NotifyPowerChanged();
        }

        private void NotifyPowerChanged()
        {
            DataEvent.ItemContainer.TriggerEvent(ItemEventType.ItemNumChange, ItemConst.BattlePowerItemId);
        }

        private void HandleKillRewardMainLevel(IMessage message)
        {
            // var data = message as RspKillRewardMainLevel;
            // if (data.Status != 0)
            // {
            //     return;
            // }
            // DataUtils.AddReward(data.Rewards);
            // if (!DataUtils.IsNull(data.Rewards))
            // {
            //     DropRewardDatas.AddRange(DataUtils.ServerRewardsConvertReward(data.Rewards));
            // }
        }


        private void HandleRspDrawRewardMainLevel(IMessage message)
        {
            /*var data = message as RspDrawRewardMainLevel;
            if (data.Status != 0)
            {
                return;
            }
            if (!DataUtils.IsNull(data.Rewards))
            {
                DataUtils.AddReward(data.Rewards);
            }
            LastSettleAt = data.SettleAt;
            DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.GetHangUpRewardTask, 1);
            DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.DoTask, DailyTaskType.GetHangUpRewardTask, 1);
            // DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.GetHangUpRewardTask, 1);

            //DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.AdventureHangUpFull);
            //DataEvent.TaskContainer.TriggerEvent(TaskEventType.DoTask, TaskType.TaskTypCollectIdleIncome, 1);*/
        }

        // 处理主线进度宝箱领取结果
        private void HandleDrawAchieveRewardMainLevel(IMessage message)
        {
            if (message is RspDrawAchieveRewardMainLevel data)
            {
                if (data.Status != 0 || data.LevelId <= 0)
                    return;

                if (AchieveRewardLevelIds.Contains(data.LevelId))
                    return;

                AchieveRewardLevelIds.Add(data.LevelId);
                if (!DataUtils.IsNull(data.Rewards))
                    DataUtils.AddReward(data.Rewards);
            }
        }

        // 主线关卡结算
        private void HandleSettleMainLevel(IMessage message)
        {
            var data = message as RspSettleMainLevel;
            if (data == null || data.Status != 0)
                return;

            IsShowNewChapter = false;
            List<RewardData> rewardDatas = new List<RewardData>();
            if (data.IsWin)
            {
                PassLevel = data.LevelId;
                DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.PassChapterTask, 1);
                bool isLast = IsCurChapterLastLevel(PassLevel);
                IsShowNewChapter = isLast;
                if (data.NextLevelId <= 0|| GetChapterIdByLevelId(data.NextLevelId) != GetChapterIdByLevelId(data.LevelId))
                    ClearBoard();
            }
            if (!DataUtils.IsNull(data.Rewards))
            {
                DropRewardDatas.AddRange(DataUtils.ServerRewardsConvertReward(data.Rewards));
                DataUtils.AddReward(data.Rewards);
            }
            DataEvent.TitleTaskContainer.TriggerEvent(TitleTaskEventType.DoTask, TitleTaskType.PassChapterTask, 1);
            DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.PassChapterTask, 1);
            DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, MainTaskType.KillMonsterTask, data.KillCount);
            //DataEvent.TaskContainer.TriggerEvent(TaskEventType.DoTask, TaskType.TaskTypPassLevel, 1);
        }

        // 将当前章节棋盘深拷贝到调用方容器
        public bool TryCopyBoard(int levelId, IDictionary<int, MatchCell> target)
        {
            if (target == null)
            {
                Debug.LogError("主线棋盘目标容器为空");
                return false;
            }

            target.Clear();
            int chapter = GetChapterIdByLevelId(levelId);
            if (_board.Count == 0 || _boardChapter != chapter)
                return false;

            foreach (KeyValuePair<int, MatchCell> pair in _board)
            {
                if (pair.Value != null)
                    target.Add(pair.Key, pair.Value.Clone());
            }

            return target.Count > 0;
        }

        // 使用服务端或成功结算确认的快照替换当前章节棋盘
        public void ReplaceBoard(int levelId, IEnumerable<KeyValuePair<int, MatchCell>> source)
        {
            _board.Clear();
            _boardChapter = GetChapterIdByLevelId(levelId);
            if (source == null)
                return;

            foreach (KeyValuePair<int, MatchCell> pair in source)
            {
                if (pair.Value != null)
                    _board[pair.Key] = pair.Value.Clone();
            }
        }

        // 清空跨章节不可复用的棋盘
        public void ClearBoard()
        {
            _board.Clear();
            _boardChapter = 0;
        }

        // 领取关卡达标奖励
        private void HandleReqDrawTargetReward(IMessage message)
        {
            // var data = message as RspDrawTargetReward;
            // if (data.Status == 0)
            // {
            //     DrawMaxLevelId = data.DrawMaxLevelId;
            //     List<RewardData> rewardDatas = new List<RewardData>();
            //     if (!DataUtils.IsNull(data.Rewards))
            //     {
            //         rewardDatas = DataUtils.ServerRewardsConvertReward(data.Rewards);
            //         DataUtils.AddReward(data.Rewards);
            //     }

            //     // DataEvent.AdvebtureContainer.TriggerEvent<List<RewardData>>(AdventureEventDataType.DrawTargetReward, rewardDatas);
            // }
        }

        public bool IsFinishAllLevel()
        {
            return PassLevel >= MaxCfgLevel;
        }

        // 获取章节所有关卡配置
        public List<MainChapterCfg> GetChapterConfigs(int chapterId)
        {
            if (cfgDic.TryGetValue(chapterId, out var list))
            {
                return list;
            }

            return null;
        }

        public MainChapterCfg GetCurLevelCfg()
        {
            return ConfigCenter.MainChapterCfgColl.GetDataById(CurLevel);
        }

        // 获取章节最后一关
        public int GetChapterLastLevel(int chapter)
        {
            var list = GetChapterConfigs(chapter);
            if (list == null || list.Count == 0) return 0;
            return list[list.Count - 1].Id;
        }

        public bool IsCurChapterLastLevel(int level)
        {
            int chapter = level / 100; 
            var lastLevel = GetChapterLastLevel(chapter);
            return level == lastLevel;
        }

        public int GetChapterIdByLevelId(int levelId)
        {
            return levelId / 100;
        }

        public int GetCurChapter()
        {
            int chapter = CurLevel / 100;
            if (chapter > MaxCfgChapter) chapter = MaxCfgChapter;
            return chapter;
        }

        public List<MainChapterCfg> GetStageRewardLevelByChapterId(int chapterId)
        {
            List<MainChapterCfg> list = new List<MainChapterCfg>();
            ConfigCenter.MainChapterCfgColl.GetDataItems(a => GetChapterIdByLevelId(a.Id) == chapterId && a.Reward != null, list);
            return list;
        }

        // 获取章节内配置了进度宝箱的关卡
        public List<MainChapterCfg> GetAchieveRewardLevelsByChapterId(int chapterId)
        {
            var result = new List<MainChapterCfg>();
            var chapterConfigs = ConfigCenter.MainChapterCfgColl.GetDataByChapter(chapterId);
            if (chapterConfigs == null)
                return result;

            for (int i = 0; i < chapterConfigs.Count; i++)
            {
                MainChapterCfg chapterCfg = chapterConfigs[i];
                if (chapterCfg?.AchieveReward != null && chapterCfg.AchieveReward.Count > 0)
                    result.Add(chapterCfg);
            }
            result.Sort((left, right) => left.Stage.CompareTo(right.Stage));
            return result;
        }

        // 判断指定进度宝箱是否已经领取
        public bool IsAchieveRewardClaimed(int levelId)
        {
            return AchieveRewardLevelIds.Contains(levelId);
        }

        // 获取当前应展示进度宝箱的章节
        public int GetAchieveRewardDisplayChapter()
        {
            int currentChapter = CurChapter;
            int earliestUnclaimedChapter = 0;
            IReadOnlyList<MainChapterCfg> allConfigs = ConfigCenter.MainChapterCfgColl.DataItems;
            for (int i = 0; i < allConfigs.Count; i++)
            {
                MainChapterCfg levelCfg = allConfigs[i];
                if (levelCfg.Id > PassLevel
                    || levelCfg.AchieveReward == null
                    || levelCfg.AchieveReward.Count == 0
                    || IsAchieveRewardClaimed(levelCfg.Id))
                    continue;

                int rewardChapter = GetChapterIdByLevelId(levelCfg.Id);
                if (rewardChapter >= currentChapter)
                    continue;

                // 历史章节未领完时优先显示最早未领取的一章
                if (earliestUnclaimedChapter == 0 || rewardChapter < earliestUnclaimedChapter)
                    earliestUnclaimedChapter = rewardChapter;
            }

            return earliestUnclaimedChapter > 0 ? earliestUnclaimedChapter : currentChapter;
        }

        public int GetDiamondBuyPowerCost()
        {
            if (MainChapterPowerBuyCost == null || MainChapterPowerBuyCost.Count == 0)
                return 0;

            int index = Math.Min(DailyBuyPowerCount, MainChapterPowerBuyCost.Count - 1);
            return MainChapterPowerBuyCost[index];
        }

        public bool CanBuyPowerByDiamond()
        {
            return MainChapterPowerBuyCost != null
                   && MainChapterPowerBuyCost.Count > 0
                   && DailyBuyPowerCount < MainChapterPowerBuyCost.Count;
        }

        public bool IsMaxPower()
        {
            return CurPower >= MaxPower;
        }

        public Dictionary<int, long> GetMonsterAttr(int levelId)
        {
            // var levelCfgs = ConfigCenter.MainChapterCfgColl.GetDataById(levelId);
            // var cfgWave = ConfigCenter.MainWaveCfgColl.GetDataById(levelCfgs.WaveId);
            // var cfg = ConfigCenter.MainWaveMonsterCfgColl.GetDataById(cfgWave.MonsterId[0]);
            // var dict = GetMonsterOriginAttr(cfg.MonsterId);
            // attrColl.Reset();
            // foreach (var item in dict)
            // {         
            //     attrColl.AddAttr(item.Key, item.Value);
            // }
            // attrColl.AddAttr(cfg);

            // Dictionary<int, AttributeCalculate> tempDic = attrColl.GetAllCalcAttr();
            // foreach(var item in tempDic)
            // {
            //     dict.Add(item.Key, item.Value.GetValue());
            // }

            // Dictionary<int, AttributeBase> tempDic2 = attrColl.GetAllAttr();
            // foreach(var item in tempDic2)
            // {
            //     if (!dict.ContainsKey(item.Key))
            //         dict.Add(item.Key, item.Value.GetValue());
            // }
            return null;
        }


        public Dictionary<int, long> GetMonsterOriginAttr(int monsterId)
        {
            var dict = new Dictionary<int, long>();
            // if (monsterId > 0)
            // {
            //     MonsterCfg monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
            //     TemplateCfg baseTemp = ConfigCenter.TemplateCfgColl.GetDataById(monsterCfg.AttrbTemp[0]);

            //     var tempDict = AttributeCollection.GetAttr(baseTemp);
            //     dict = AttributeCollection.MergeAttrDict(dict, tempDict);
            // }
            return dict;
        }

        public List<RewardData> GetSortDropRewards()
        {
            List<RewardData> retlist = new List<RewardData>();
            var list = DataCenter.AdventureData.DropRewardDatas;

            for (int i = 0; i < list.Count; i++)
            {
                RewardData haveReward = null;
                for (int j = 0; j < retlist.Count; j++)
                {
                    if (retlist[j].Id == list[i].Id)
                    {
                        haveReward = retlist[j];
                        break;
                    }
                }
                if (haveReward == null)
                    retlist.Add(new RewardData { Type = list[i].Type, Id = list[i].Id, Count = list[i].Count });
                else
                {
                    haveReward.Count += list[i].Count;
                }

            }
            retlist.Sort((a, b) =>
            {
                if (a.Quality == b.Quality)
                {
                    return a.Id - b.Id;
                }
                return b.Quality - a.Quality;
            });
            return retlist;
        }
    }
}
