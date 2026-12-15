using SP.Framework;
using Qd.Proto;
using System.Collections.Generic;
using Slot.Data;
using UnityEngine;
using Google.Protobuf;
using SP.Base;
using System;
using Slot.Config;
using BGame.Battle;
using BGame.Battle.Client;
using Slot.Game.Match3;

namespace Slot.Game
{
    public sealed class AdventureFormationHeroData
    {
        // 城墙站位索引
        public int PositionIndex { get; }
        // HeroMerge配置ID
        public int HeroMergeId { get; }
        // 三消附加星级
        public int Star { get; }

        // 创建不可变的战前布阵数据
        public AdventureFormationHeroData(int positionIndex, int heroMergeId, int star)
        {
            PositionIndex = positionIndex;
            HeroMergeId = heroMergeId;
            Star = star;
        }
    }

    public class AdventureController : BaseController<AdventureController>
    {
        public const string AdventureHangUpUIPath = "prefabs/ui/adventure/adventure_hangup_ui.prefab";
        public const string AdventureLevelDetailUIPath = "prefabs/ui/adventure/adventure_level_detail_ui.prefab";
        public const string MAIN_BOSS_AUTO_USE_SKILL_KEY = "main_boss_auto_skill";
        public const string MAIN_BOSS_BATTLE_SPEED_KEY = "main_boss_battle_speed";
        public const string AUTO_BATTLE_NEXT_LEVEL = "auto_battle_next_level";
        public const string ADVENTURE_ATK_FORMATION = "adventure_atk_formation_";
        public bool MainBossAutoUseSkill => DataUtils.GetLocalPrivateIntData(MAIN_BOSS_AUTO_USE_SKILL_KEY, 1) == 1; // 是否启动自动释放技能 本地存储1自动0手动 缺省值1即默认自动战斗
        public int MainBossBattleSpeed => DataUtils.GetLocalPrivateIntData(MAIN_BOSS_BATTLE_SPEED_KEY, 1); // 战斗倍速  1倍速/2倍速/3倍速
        public bool AutoBattleNextLevel => DataUtils.GetLocalPrivateIntData(AUTO_BATTLE_NEXT_LEVEL, 0) == 1; // 是否自动挑战下一关
        
        private List<int> stageRewardMainLevelStageId; // 领取关卡奖励的关卡id
        // 等待挑战响应期间持有的三消布阵快照
        private IReadOnlyList<AdventureFormationHeroData> pendingMatchFormation = Array.Empty<AdventureFormationHeroData>();
        // 当前是否已有主线挑战请求等待响应
        private bool challengeMainLevelPending;
        // 当前挑战响应是否需要先进入三消布阵
        private bool _openMatchAfterChallenge;
        // 三消确认前持有的主线敌方阵容
        private CampDigestDetail _preparedMatchAtkCamp;
        // 三消确认前持有的主线关卡ID
        private int _preparedMatchLevelId;
        // 当前主线战斗胜利时需要上传的三消棋盘快照
        private Dictionary<int, MatchCell> _currentBattleBoard;
        // 当前三消棋盘快照对应的主线关卡
        private int _currentBattleBoardLevelId;
        // 正在等待领取响应的进度宝箱关卡ID
        private readonly HashSet<int> WaitingGetLevelRewardIds = new HashSet<int>();
        public bool selectLock;
        private Action onStageRewardCompleted; // 领取关卡奖励完成后的回调 
        public void OpenAdventureHangUpUI()
        {
            ManagerCenter.UiMgr.OpenUI<AdventureHangupUI>(AdventureHangUpUIPath);
        }

        // 按指定关卡打开详情界面
        public void OpenAdventureLevelDetailUI(int levelId)
        {
            if (levelId <= 0)
            {
                Debug.LogError($"打开冒险关卡详情失败 LevelId={levelId}");
                return;
            }

            ManagerCenter.UiMgr.OpenUI<AdventureLevelDetailUI>(AdventureLevelDetailUIPath, levelId);
        }

        public void OpenStageRewardUI(List<RewardData> rewardDatas)
        {
        }

        // 预留未满足领取条件或已领取宝箱的奖励预览弹窗接口
        public void OpenAchieveRewardPreviewUI(int levelId)
        {
        }
        
        //结算
        public void SendSettleMainLevel(int levelId, bool isWin, bool isContinueNextLv)
        {
            Debug.Log("SendSettleMainLevel levelId = " + levelId + " IsSettle " + !isContinueNextLv);
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.StopGame);
            var data = new ReqSettleMainLevel();
            data.LevelId = levelId;
            data.IsWin = isWin;
            MonsterGenerateSingletonComponent generate = BattleDataManager.Instance.GetWorld().GetSingletonComp<MonsterGenerateSingletonComponent>();
            data.KillCount = generate.DefGenerate.TotallKillNum;
            data.Signature = ProgramHash.Hash($"levelId={levelId}&iswin={isWin.ToString().ToLower()}");
            data.VerifyData = BattleController.Instance.GetBattleVerifyData();
            data.VerifyData.IsSettle = !isContinueNextLv;
            if (isWin && _currentBattleBoard != null && _currentBattleBoardLevelId == levelId)
            {
                foreach (KeyValuePair<int, MatchCell> pair in _currentBattleBoard)
                    data.Board.Add(pair.Key, pair.Value.Clone());
            }
            else if (isWin)
            {
                Debug.LogError($"主线胜利结算缺少对应三消棋盘 LevelId={levelId} BoardLevelId={_currentBattleBoardLevelId}");
            }
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSettleMainLevel, data);
// #if UNITY_EDITOR
//             if (!isContinueNextLv)
//             {
//                 BGame.Battle.BattleLog.Log("===================== line ======================");
//                 BGame.Battle.BattleLog.Log("===================== line ======================");
//                 BGame.Battle.BattleLog.Log("===================== line ======================");
//                 BGame.Battle.BattleLog.Log("===================== line ======================");
//                 int clock1 = (int)System.DateTime.Now.Ticks;
//                 BattleController.Instance.ReBattleVerify(data.VerifyData, null, null);
//                 int clock2 = (int)System.DateTime.Now.Ticks;
//                 Debug.Log("=====================耗时：" + (clock2 - clock1));
//             //     Debug.Log("=====================第三场：");
//             //     RETime.Instance.CreateSchedule(() =>
//             //     {
//             //         BattleController.Instance.ReBattleVerify(data.VerifyData, null, null);
//             //     }, 5f);
//             //     Debug.Log("=====================第四场：");
//             //     RETime.Instance.CreateSchedule(() =>
//             //     {
//             //         BattleController.Instance.ReBattleVerify(data.VerifyData, null, null);
//             //     }, 10f);
//             }
// #endif
        }

        //开始时的快照技能
        public bool SendReqChallengeMainLevel(int levelId, FormInfo atkForm)
        {
            if (challengeMainLevelPending)
                return false;
            pendingMatchFormation = Array.Empty<AdventureFormationHeroData>();
            _openMatchAfterChallenge = false;
            ClearPreparedMatchChallenge();
            ClearCurrentBattleBoard();
            return SendReqChallengeMainLevel(levelId);
        }

        // 先获取服务端棋盘和敌方阵容再进入三消布阵
        public bool SendReqChallengeMainLevelForMatch(int levelId)
        {
            if (challengeMainLevelPending)
                return false;
            // 挑战请求先于三消界面 确保控制器已经监听引导动作
            _ = MatchController.Instance;
            pendingMatchFormation = Array.Empty<AdventureFormationHeroData>();
            _openMatchAfterChallenge = true;
            ClearPreparedMatchChallenge();
            ClearCurrentBattleBoard();
            GameEvent.AdventruenContainer.TriggerEvent(AdventureEventType.StartBattle, true, false);
            return SendReqChallengeMainLevel(levelId);
        }

        // 战前详情与战力使用本次挑战的基础属性和当前穿戴，按战斗规则合并属性分项
        public bool TryBuildMatchHeroPreviewAttributes(HeroCfg heroCfg, AttrComponent attributes)
        {
            BattleCfgManager.InitConfigs();
            var leader = _preparedMatchAtkCamp?.Leader;
            var baseAttrs = leader == null ? DataCenter.RoleData.PbAttrs : leader.Attrs;
            if (baseAttrs != null && baseAttrs.Count > 0)
                AttrManager.Instance.AddBaseAttr(baseAttrs, attributes);
            else
            {
                int level = leader?.LeaderLv ?? DataCenter.RoleData.RoleLv;
                var template = BattleCfgManager.TemplateColl.GetDataById(heroCfg.AttrbTemp + level);
                if (template == null)
                {
                    Debug.LogError($"三消英雄缺少属性模板 HeroId={heroCfg.Id} TemplateId={heroCfg.AttrbTemp + level}");
                    return false;
                }
                AttrManager.Instance.AddBaseAttr(template, attributes);
            }
            AttrManager.Instance.AddBaseAttr(DataCenter.EquipData.BuildHeroEquipAttributes(heroCfg.Id), attributes);
            return true;
        }

        // 使用挑战响应和三消结果开始主线战斗
        public bool StartPreparedMainLevelBattle(IReadOnlyList<AdventureFormationHeroData> matchFormation, IReadOnlyDictionary<int, MatchCell> matchBoard)
        {
            if (_preparedMatchAtkCamp == null
                || _preparedMatchLevelId <= 0
                || matchFormation == null
                || matchFormation.Count == 0)
                return false;

            Dictionary<int, MatchCell> board = CloneBoard(matchBoard);
            if (board == null)
                return false;

            CampDigestDetail atkCamp = _preparedMatchAtkCamp;
            int levelId = _preparedMatchLevelId;
            ClearPreparedMatchChallenge();
            _currentBattleBoard = board;
            _currentBattleBoardLevelId = levelId;
            MatchController.Instance.CloseMatchMainUI(false);
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.ClearBattleScene);
            GameEvent.AdventruenContainer.TriggerEvent(AdventureEventType.StartBattle, true, true);
            BattleController.Instance.GoPVEBattle(atkCamp, levelId, matchFormation);
            return true;
        }

        // 构造并发送不扩展协议的主线挑战请求
        private bool SendReqChallengeMainLevel(int levelId)
        {
            if (challengeMainLevelPending)
                return false;

            var data = new ReqChallengeMainLevel();
            data.LevelId = levelId;
            if (DataCenter.AdventureData.IsFinishAllLevel())
            {
                data.LevelId = DataCenter.AdventureData.MaxCfgLevel;
            }
            Debug.Log("=======SendChallengeMainLevel levelId = " + levelId );
            challengeMainLevelPending = true;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqChallengeMainLevel, data);
            return true;
        }

        // 发送钻石购买主线体力请求
        public void SendReqBuyPowerMainLevel()
        {
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqBuyPowerMainLevel, new ReqBuyPowerMainLevel());
        }

        // 发送体力道具兑换主线体力请求
        public void SendReqExchangePowerMainLevel(int num)
        {
            if (num <= 0)
            {
                Debug.LogError($"主线体力兑换数量非法 Num={num}");
                return;
            }

            var data = new ReqExchangePowerMainLevel
            {
                Num = num
            };
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqExchangePowerMainLevel, data);
        }

        // 发送主线进度宝箱领取请求
        public bool SendReqDrawAchieveRewardMainLevel(int levelId)
        {
            MainChapterCfg levelCfg = ConfigCenter.MainChapterCfgColl.GetDataById(levelId);
            if (levelCfg?.AchieveReward == null || levelCfg.AchieveReward.Count == 0)
            {
                Debug.LogError($"主线进度宝箱配置不存在 LevelId={levelId}");
                return false;
            }

            AdventureDataHub adventureData = DataCenter.AdventureData;
            if (adventureData.PassLevel < levelId || adventureData.IsAchieveRewardClaimed(levelId) || WaitingGetLevelRewardIds.Contains(levelId))
                return false;

            var data = new ReqDrawAchieveRewardMainLevel
            {
                LevelId = levelId
            };
            WaitingGetLevelRewardIds.Add(levelId);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawAchieveRewardMainLevel, data);
            return true;
        }
        

        // 领取离线奖励 
         public void SendSelectSkillMainLevel(int skillId, int replaceSkillId, int pos)
         {
             if (BattleDataManager.Instance.BattleMode == BattleMode.PVELineMain)
             {
                 // var data = new ReqSelectSkillMainLevel();
                 // data.Position = pos;
                 // data.SkillId = skillId;
                 // data.ReplSkillId = replaceSkillId;
                 // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSelectSkillMainLevel, data);
             }
             else if (BattleDataManager.Instance.BattleMode == BattleMode.TowerBattle)
             {
                 TowerController.Instance.SendSelectSkillTowerFloor(pos, skillId, replaceSkillId);
             }
         }

      

        //预览离线奖励 
        public void SendReqPreviewRewardMainLevel()
        {
            // var data = new ReqPreviewRewardMainLevel();
            // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqPreviewRewardMainLevel, data);
        }

        //领取离线奖励 
        public void SendRReqDrawRewardMainLevel()
        {
            // var data = new ReqDrawRewardMainLevel();
            // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawRewardMainLevel, data);
        }
        
        // public void SendRefreshSkillMainLevel(BattleSkillRefreshTyp typ, List<int> skillIds = null)
        // {
        //     var data = new ReqRefreshSkillMainLevel();
        //     data.Typ = (int)typ;
        //     if (skillIds != null)
        //     {
        //         data.SkillIds.AddRange(skillIds);
        //     }
        //     ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRefreshSkillMainLevel, data);
        // }
        
        public void SendStageRewardMainLevel(List<int> id, Action onCompleted = null)
        {
            // var data = new ReqStageRewardMainLevel();
            // data.StageIds.AddRange(id);
            // // stageRewardMainLevelStageId = new List<int>();
            // stageRewardMainLevelStageId = id;
            // onStageRewardCompleted = onCompleted;
            // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqStageRewardMainLevel, data);
        }
        
        // 设置阵容
        public void SetAtkForm(int heroId, List<int> skillIds)
        {
            if (skillIds == null || skillIds.Count == 0) return;
            string key = $"{ADVENTURE_ATK_FORMATION}{heroId}";
            string skillIdsString = string.Join(",", skillIds);
            DataUtils.SetLocalPrivateStrData(key, skillIdsString);
        }

        // 获取阵容
        public FormInfo GetAtkForm(int heroId)
        {
            string key = $"{ADVENTURE_ATK_FORMATION}{heroId}";
            string skillIdsString = DataUtils.GetLocalPrivateStrData(key, "");
            if (string.IsNullOrEmpty(skillIdsString)) return null;

            List<int> skillIds = new List<int>();
            string[] idArray = skillIdsString.Split(',');
            foreach (string idStr in idArray)
            {
                if (int.TryParse(idStr, out int skillId))  // 安全转换
                {
                    skillIds.Add(skillId);
                }
            }

            FormInfo formInfo = new FormInfo();
            formInfo.LeaderId = heroId;
            formInfo.SkillIds.AddRange(skillIds);
            return formInfo;
        }



        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleSettleMainLevel);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspChallengeMainLevel, HandleRspChallengeMainLevel);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBuyPowerMainLevel, HandleRspBuyPowerMainLevel);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspExchangePowerMainLevel, HandleRspExchangePowerMainLevel);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawAchieveRewardMainLevel, HandleRspDrawAchieveRewardMainLevel);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawRewardMainLevel, HandleRspDrawRewardMainLevel);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshSkillMainLevel, HandleRefreshSkillMainLevel);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectSkillMainLevel, HandleSelectSkillMainLevel);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPreviewRewardMainLevel, HandleRspPreviewRewardMainLevel);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleSettleMainLevel);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspChallengeMainLevel, HandleRspChallengeMainLevel);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBuyPowerMainLevel, HandleRspBuyPowerMainLevel);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspExchangePowerMainLevel, HandleRspExchangePowerMainLevel);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawAchieveRewardMainLevel, HandleRspDrawAchieveRewardMainLevel);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawRewardMainLevel, HandleRspDrawRewardMainLevel);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshSkillMainLevel, HandleRefreshSkillMainLevel);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectSkillMainLevel, HandleSelectSkillMainLevel);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPreviewRewardMainLevel, HandleRspPreviewRewardMainLevel);
        }

        private void HandleSelectSkillMainLevel(IMessage message)
        {
            // var data = message as RspSelectSkillMainLevel;
            // if (data.Status != 0)
            // {
            //     GameUtils.ShowServerCode(RspGameMsg.RspSelectSkillMainLevel, data.Status);
            //     return;
            // }
            // MonsterGenerateSingletonComponent generate = BattleDataManager.Instance.GetWorld().GetSingletonComp<MonsterGenerateSingletonComponent>();
            // SendReqChallengeMainLevel(generate.DefGenerate.ChapterId * 100 + generate.DefGenerate.LevelId, 2);
            //
            // ReFreshBattleSkill(data.SkillId, data.BattleInfo);
        }

        public void ReFreshBattleSkill(int selectSkillId, BattleInfo battleInfo)
        {
              
            var list = BattleController.Instance.AllBattleSkills;
            BattleSkillInfo bingoSkillInfo = null;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Id == selectSkillId)
                {
                    bingoSkillInfo = list[i];
                    break;
                }
            }
            BattleController.Instance.RefreshBattleInfo(battleInfo);
            list = BattleController.Instance.AllBattleSkills;
            BattleSkillInfo bingoSkillInfo2 = null;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Id == selectSkillId)
                {
                    bingoSkillInfo2 = list[i];
                    break;
                }
            }
            bool isNewSkill = bingoSkillInfo == null;
            bool dirty = false;
            dirty = isNewSkill ? true : dirty;
            SkillEntity skillEntity = DataCenter.SkillData.GetSkillEntity(bingoSkillInfo2.Id);
            if (bingoSkillInfo != null && bingoSkillInfo2 != null && bingoSkillInfo2.Star > bingoSkillInfo.Star)
            {
                dirty = true;
                // GameUtils.ShowToast("升星成功 星级：" + bingoSkillInfo2.Star);
                GameEvent.BattleContainer.TriggerEvent<int>(BattleEventType.SkillUpGradeStar, bingoSkillInfo2.Id);
            }

            if (isNewSkill)
            {
                var count = BattleController.Instance.GetSkillsByFactionType((SkillFactionType)skillEntity.skillGrowCfg.Group).Count;
                if (count == 2 || count == 4 || count == 6)
                {
                    GameEvent.BattleContainer.TriggerEvent<SkillFactionType, int>(BattleEventType.SkillActiveRelation, (SkillFactionType)skillEntity.skillGrowCfg.Group, count);
                }
            }

            List<InputSkillData> tempList = new List<InputSkillData>();
            list = BattleController.Instance.AllBattleSkills;
            for (int i = 1; i < list.Count; i++)
            {
                tempList.Add(new InputSkillData(list[i].Id, list[i].Star, list[i].Lv));
            }
            
            var bookList = DataCenter.SkillData.GetAllSkillBooks();
            List<InputBookData> tempList2 = new List<InputBookData>();
            for (int i = 0; i < bookList.Count; i++)
            {
                tempList2.Add(new InputBookData(bookList[i].BookId, bookList[i].GetBookLv()));
            }
            ReFreshBattleSkill(BattleDataManager.Instance.GetWorld().HeroEntity, tempList.ToArray(), tempList2.ToArray());
        }

        public void ReFreshBattleSkill(EntityBase entity, InputSkillData[] list, InputBookData[] list2)
        {
            	
            EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
            Simulation sim = BattleDataManager.Instance.GetWorld().Sim;
            MsgCommandBehaviour behaviour = sim.GetBehaviour<MsgCommandBehaviour>();
            InputData data = new InputData(INPUT_TYPE.ADDSKILL, heroEntity.ID, sim.GetEntityWorld().FrameCount, behaviour.GetAutoIdx());
            data.selectSkills = list;
            data.selectBooks = list2;
            behaviour.AddMsgCommand(data);
        }
        
        // private void HandleRefreshSkillMainLevel(IMessage message)
        // {
        //     var data = message as RspRefreshSkillMainLevel;
        //     if (data.Status != 0)
        //     {
        //         GameUtils.ShowServerCode(RspGameMsg.RspRefreshSkillMainLevel, data.Status);
        //         return;
        //     }
        //
        //     BattleController.Instance.RefreshBattleInfo(data.BattleInfo);
		      //
        //     if (data.Typ == (int)BattleSkillRefreshTyp.Item)
        //     {
        //         DataCenter.BagData.ReduceItem(ItemConst.BattleSkillRefreshItemId, 1);
        //     }
        // }
        
        private void HandleDrawTargetReward(List<RewardData> rewardDatas)
        {
            OpenStageRewardUI(rewardDatas);
        }

        private void HandleSettleMainLevel(IMessage message)
        {
            RspSettleMainLevel msg = message as RspSettleMainLevel;
            if (msg == null || msg.Status != 0)
            {
                return;
            }
            if (msg.IsWin)
            {
                bool keepsBoard = msg.NextLevelId > 0
                                  && DataCenter.AdventureData.GetChapterIdByLevelId(msg.NextLevelId)
                                  == DataCenter.AdventureData.GetChapterIdByLevelId(msg.LevelId);
                if (keepsBoard && _currentBattleBoard != null && _currentBattleBoardLevelId == msg.LevelId)
                    DataCenter.AdventureData.ReplaceBoard(msg.NextLevelId, _currentBattleBoard);
                else if (keepsBoard)
                    Debug.LogError($"主线胜利响应缺少对应三消棋盘 LevelId={msg.LevelId} BoardLevelId={_currentBattleBoardLevelId}");
                else
                    DataCenter.AdventureData.ClearBoard();
            }
            _currentBattleBoard = null;
            _currentBattleBoardLevelId = 0;
            EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
            PrefabComponent prefabComp = heroEntity.PrefabComponent;
            if (prefabComp != null)
            {
                ViewBornManager.Instance.MainHeroObj = prefabComp.BattleObj;
                if (msg.IsWin)
                    (prefabComp.BattleObj as BattleHero).SetAimaBoolean("idle", 0, true);
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.EntityRemoveObj, heroEntity.ID);
            }
            BattleUIController.Instance.OpenBattleWinfailUI(msg.IsWin, msg.LevelId, msg.Rewards);
        }
        
        private void DeadAllDefEntity(WorldBase world)
        {
            //清理屏幕 所有敌方单位
            for (int i = 0; i < world.EntityList.Count; i++)
            {
                EntityBase entityBase = world.EntityList[i];
                if (entityBase.PrefabComponent != null && entityBase.PrefabComponent.BattleObj != null)
                {
                    ViewBornManager.Instance._ReleaseBattleEntity(entityBase.PrefabComponent);
                }
            }
        }

        private void HandleRspChallengeMainLevel(IMessage message)
        {
            var data = message as RspChallengeMainLevel;
            challengeMainLevelPending = false;
            bool shouldOpenMatch = _openMatchAfterChallenge;
            _openMatchAfterChallenge = false;
            if (data == null)
            {
                pendingMatchFormation = Array.Empty<AdventureFormationHeroData>();
                ClearPreparedMatchChallenge();
                Debug.LogError("RspChallengeMainLevel消息类型错误");
                return;
            }
            BGame.Battle.BattleLog.LogWarning("========RspChallengeMainLevel status =" + data.Status);
            if (data.Status != 0)
            {
               pendingMatchFormation = Array.Empty<AdventureFormationHeroData>();
               ClearPreparedMatchChallenge();
               GameUtils.ShowServerCode(RspGameMsg.RspChallengeMainLevel, data.Status);
               return;
            }
            if (shouldOpenMatch)
            {
                if (data.AtkCamp == null || data.LevelId <= 0)
                {
                    ClearPreparedMatchChallenge();
                    Debug.LogError($"主线挑战响应缺少三消开战数据 LevelId={data.LevelId}");
                    return;
                }

                _preparedMatchAtkCamp = data.AtkCamp.Clone();
                _preparedMatchLevelId = data.LevelId;
                MatchController.Instance.OpenMatchMainUI();
                return;
            }

            IReadOnlyList<AdventureFormationHeroData> matchFormation = pendingMatchFormation;
            pendingMatchFormation = Array.Empty<AdventureFormationHeroData>();
            Debug.LogWarning("========LEVEID =" + data.LevelId);
            if (matchFormation.Count > 0)
                MatchController.Instance.CloseMatchMainUI(false);
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.ClearBattleScene);       
            BattleController.Instance.GoPVEBattle(data.AtkCamp, data.LevelId, matchFormation);

            // RETime.Instance.CreateSchedule(() =>
            // {
            //     BattleController.Instance.GoQuickPVEBattle();
            // }, 10);
        }

        private void HandleRspBuyPowerMainLevel(IMessage message)
        {
            var data = message as RspBuyPowerMainLevel;
            if (data == null)
            {
                Debug.LogError("RspBuyPowerMainLevel消息类型错误");
                return;
            }
            if (data.Status != 0)
                GameUtils.ShowServerCode(RspGameMsg.RspBuyPowerMainLevel, data.Status);
        }

        private void HandleRspExchangePowerMainLevel(IMessage message)
        {
            var data = message as RspExchangePowerMainLevel;
            if (data == null)
            {
                Debug.LogError("RspExchangePowerMainLevel消息类型错误");
                return;
            }
            if (data.Status != 0)
                GameUtils.ShowServerCode(RspGameMsg.RspExchangePowerMainLevel, data.Status);
        }

        // 处理主线进度宝箱领取表现
        private void HandleRspDrawAchieveRewardMainLevel(IMessage message)
        {
            var data = message as RspDrawAchieveRewardMainLevel;
            if (data == null)
            {
                WaitingGetLevelRewardIds.Clear();
                Debug.LogError("RspDrawAchieveRewardMainLevel消息类型错误");
                return;
            }
            WaitingGetLevelRewardIds.Remove(data.LevelId);
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDrawAchieveRewardMainLevel, data.Status);
                return;
            }

            GameUtils.ShowServerRewards(data.Rewards);
        }

        private void HandleRspDrawRewardMainLevel(IMessage message)
        {
            /*var data = message as RspDrawRewardMainLevel;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDrawRewardMainLevel, data.Status);
                return;
            }
            //不需要展开奖励展示界面
            // GameUtils.ShowServerRewards(data.Rewards);*/
        }

        //private void HandleRspMainLevelRank(IMessage message)
        //{
        //    var data = message as RspMainLevelRank;
        //    if (data.Status != 0)
        //    {
        //        GameUtils.ShowServerCode(RspGameMsg.RspMainLevelRank, data.Status);
        //        return;
        //    }
        //}

        private void HandleRspPreviewRewardMainLevel(IMessage message)
        {
            /*var data = message as RspPreviewRewardMainLevel;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspPreviewRewardMainLevel, data.Status);
                return;
            }

            //Debug.LogError($"---->>>>data.PreviewAt:{data.PreviewAt}    data.SettleAt:{data.SettleAt}");*/
        }

        // 清理尚未完成的本地挑战快照
        public override void ClearController()
        {
            challengeMainLevelPending = false;
            _openMatchAfterChallenge = false;
            pendingMatchFormation = Array.Empty<AdventureFormationHeroData>();
            WaitingGetLevelRewardIds.Clear();
            ClearPreparedMatchChallenge();
            ClearCurrentBattleBoard();
        }

        // 清理未进入战斗的主线挑战响应快照
        private void ClearPreparedMatchChallenge()
        {
            _preparedMatchAtkCamp = null;
            _preparedMatchLevelId = 0;
        }

        // 清理不再对应当前战斗的三消棋盘快照
        private void ClearCurrentBattleBoard()
        {
            _currentBattleBoard = null;
            _currentBattleBoardLevelId = 0;
        }

        // 深拷贝三消棋盘防止请求期间被界面继续修改
        private Dictionary<int, MatchCell> CloneBoard(IReadOnlyDictionary<int, MatchCell> source)
        {
            if (source == null || source.Count == 0)
                return null;

            Dictionary<int, MatchCell> result = new Dictionary<int, MatchCell>(source.Count);
            foreach (KeyValuePair<int, MatchCell> pair in source)
            {
                if (pair.Value != null)
                    result[pair.Key] = pair.Value.Clone();
            }

            return result.Count > 0 ? result : null;
        }
    }
}
