using System;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using SP.Framework;
using BGame.Battle;
using Google.Protobuf.Collections;
using Slot.Data;
using Slot.Game;
using SP.Base;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class WorldBossController : BaseController<WorldBossController>
    {
        [Preserve]
        public WorldBossController() { }

        private const string WorldBossMainUIPath = "prefabs/ui/world_boss/world_boss_main_ui.prefab";
        private const string WorldBossRankUIPath = "prefabs/ui/world_boss/world_boss_rank_ui.prefab";
        private const string WorldBossBattleSettleUIPath = "prefabs/ui/world_boss/world_boss_battle_settle_ui.prefab";

        public const string WORLD_BOSS_ATK_FORMATION = "world_boss_atk_formation_";
        private bool openUI;
        private bool isClickBattle = false;

        public override void InitController()
        {
            base.InitController();
            openUI = false;
        }

        public void OpenWorldBossMainUI()
        {
            ManagerCenter.UiMgr.OpenUI<WorldBossMainUI>(WorldBossMainUIPath);
        }

        // 打开排行榜界面
        public void OpenWorldBossRankUI()
        {
            ManagerCenter.UiMgr.OpenUI<WorldBossRankUI>(WorldBossRankUIPath);
        }

        // 打开战斗结算界面
        public void OpenWorldBossBattleSettleUI(bool isWin, List<RewardData> list, int curKillLayer, long dmg)
        {
            ManagerCenter.UiMgr.OpenUI<WorldBossBattleSettleUI>(WorldBossBattleSettleUIPath, isWin, list, curKillLayer, dmg);
        }

        // 设置世界boss进攻阵容
        public void SetWorldBossAtkForm(int heroId, List<int> skillIds)
        {
            if (skillIds == null || skillIds.Count == 0) return;
            string key = $"{WORLD_BOSS_ATK_FORMATION}{heroId}";
            string skillIdsString = string.Join(",", skillIds);
            DataUtils.SetLocalPrivateStrData(key, skillIdsString);
        }

        // 获取世界boss进攻阵容
        public FormInfo GetWorldBossAtkForm(int heroId)
        {
            string key = $"{WORLD_BOSS_ATK_FORMATION}{heroId}";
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

        // 同步世界boss数据
        public void SendWorldBossSync(bool openUI = false)
        {
            this.openUI = openUI;
            if (openUI)
            {
                bool isUnLock = GameUtils.CheckModuleIsOpen((int)FunctionType.WorldBoss, true);
                if (!isUnLock) return;
            }

            var data = new ReqWorldBossSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWorldBossSync, data);
        }

        /// <summary>
        /// 世界boss开始挑战 
        /// </summary>
        /// <param name="typ">typ: 1=免费 2=广告</param>
        public void SendWorldBossChallenge(int typ, FormInfo atkForm)
        {
            if (atkForm.SkillIds.Count <= 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips2));
                return;
            }

            var data = new ReqWorldBossChallenge();
            data.Typ = typ;
            data.AtkForm.Add(atkForm);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWorldBossChallenge, data);
        }

        /// <summary>
        /// 世界Boss战斗结算
        /// </summary>
        /// <param name="bossDmg">本次造成伤害</param>
        /// <param name="killLayer">本次击杀到的最高层级</param>
        /// <param name="signature">签名</param>
        /// <param name="startTime">开始挑战的时间戳(秒)</param>
        /// <param name="isWin">是否胜利</param>
        public void SendWorldBossSettle(bool isWin, EntityWorld entityWorld)
        { 
            MonsterGenerateSingletonComponent monsterGenerateComp = entityWorld.GetSingletonComp<MonsterGenerateSingletonComponent>();
            int killLayer = monsterGenerateComp.DataLevelId + monsterGenerateComp.DefGenerate.TotallKillNum;
            var data = new ReqWorldBossSettle();
            long bossDmg = entityWorld.HeroEntity.BattleStatComponent.TotalDamageDealt;
            data.BossDmg = bossDmg;
            data.KillLayer = isWin ? killLayer : killLayer - 1;
            data.StartTime = GameUtils.GetClientUTCTime();
            data.Signature = ProgramHash.Hash($"bossDmg={bossDmg}&killLayer={data.KillLayer}&startTime={data.StartTime}&isWin={isWin.ToString().ToLower()}");

            data.IsWin = isWin;
            data.VerifyData = BattleController.Instance.GetBattleVerifyData();
            data.VerifyData.IsSettle = true;
            UnityEngine.Debug.Log(" IsWin = " + isWin + " / StartTime="+data.StartTime + " / KillLayer="+data.KillLayer + " / bossDmg="+bossDmg);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWorldBossSettle, data);
        }

        // 世界boss扫荡 1=免费 2=广告
        public void SendWorldBossSweep(int typ)
        {
            var data = new ReqWorldBossSweep();
            data.Typ = typ;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWorldBossSweep, data);
        }

        // 世界Boss排行榜
        public void SendWorldBossRank()
        {
            var data = new ReqWorldBossRank();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWorldBossRank, data);
        }

        // 世界Boss看广告获得次数
        public void SendWorldBossLookAdv()
        {
            var data = new ReqWorldBossLookAdv();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWorldBossLookAdv, data);
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossSync, HandleRspWorldBossSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossChallenge, HandleRspWorldBossChallenge);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossSettle, HandleRspWorldBossSettle);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossSweep, HandleRspWorldBossSweep);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossRank, HandleRspWorldBossRank);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossLookAdv, HandleRspWorldBossLookAdv);
            GameEvent.BattleContainer.AddListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossSync, HandleRspWorldBossSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossChallenge, HandleRspWorldBossChallenge);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossSettle, HandleRspWorldBossSettle);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossSweep, HandleRspWorldBossSweep);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossRank, HandleRspWorldBossRank);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossLookAdv, HandleRspWorldBossLookAdv);
            GameEvent.BattleContainer.RemoveListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
        }
        
        private void OnBattleEnd(BattleMode battleMode, JInt isWin)
        {
            if (battleMode != BattleMode.WorldBoss)
                return;
            BattleStatComponent battleStatComponent = BattleDataManager.Instance.GetWorld().HeroEntity.BattleStatComponent;
            BattleController.Instance.AddStatisticsToBattleVerifyData(BattleDataManager.Instance.GetWorld(), battleStatComponent);
            SendWorldBossSettle(isWin == BattleUtils.GetBoolTrueValue(), BattleDataManager.Instance.GetWorld());
        }

        private void HandleCrossDay()
        {
            SendWorldBossSync();
            SendWorldBossRank();
        }

        private void HandleRspWorldBossSync(IMessage message)
        {
            RspWorldBossSync data = message as RspWorldBossSync;
            if (data.Status != 0) return;
            if (openUI)
            {
                openUI = false;
                OpenWorldBossMainUI();
            }
        }

        private void HandleRspWorldBossChallenge(IMessage message)
        {
            RspWorldBossChallenge data = message as RspWorldBossChallenge;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspWorldBossChallenge, data.Status);
                return;
            }

            GoWorldBossBattle(data.BossLayer, data.AtkCamp);
        }

        private void GoWorldBossBattle(int layerId, CampDigestDetail digest)
        {
            if (isClickBattle)
                return;
            isClickBattle = true;
            RETime.Instance.CreateSchedule(() =>
            {
                isClickBattle = false;
            }, 2.55f);
            BattleController.Instance.OpenSceneTransUI();
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if (world != null)
            {
                world.IsStart = false;
                world.CurTime = 0;
            }
            BattleDataManager.Instance.BattleMode = BattleMode.WorldBoss;
            BattleController.Instance.InitBattleSkill(1);
            DataCenter.AdventureData.DropRewardDatas.Clear();
            PlayerInfoEntity atkinfo = new PlayerInfoEntity(digest.RoleId);
            atkinfo.SetDetailInfo(digest);
            bool isAuto = AdventureController.Instance.MainBossAutoUseSkill;
            BattleController.Instance.CreateBattleVerifyData(isAuto, BattleDataManager.Instance.BattleMode, layerId);
            RETime.Instance.CreateSchedule(() =>
            {
                ManagerCenter.SceneMgr.ChangeScene<BattleScene>("battle_scene.unity", (scene) =>
                {
                    ManagerCenter.UiMgr.CloseAllUI();
                    EntityWorld entityWorld = BattleDataManager.Instance.GetWorld();
                    Simulation Sim = entityWorld.Sim;
                    MonsterGenerateSingletonComponent monsterGenerateComp = entityWorld.GetSingletonComp<MonsterGenerateSingletonComponent>();
                    monsterGenerateComp.DataLevelId = layerId;
                    // BattleController.Instance.CreateMainHero(Sim, skills);
                    entityWorld.HeroEntity = BattleController.Instance.CreateHero(Sim, atkinfo, CAMP_TYPE.CampAttack, 1);
                    BattleUIController.Instance.OpenBattleUI();
                    entityWorld.IsStart = true;
                });
            }, 0.32f);
        }


        private void HandleRspWorldBossSettle(IMessage message)
        {
            RspWorldBossSettle data = message as RspWorldBossSettle;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspWorldBossSettle, data.Status, () =>
                {
                    BattleController.Instance.BackMainScene(()=>
                    {
                        WorldBossController.Instance.OpenWorldBossMainUI();
                    });
                }, () =>
                {
                    BattleController.Instance.BackMainScene(()=>
                    {
                        WorldBossController.Instance.OpenWorldBossMainUI();
                    });
                });
                return;
            }
            List<RewardData> list = DataUtils.ServerRewardsConvertReward( data.Rewards);
            OpenWorldBossBattleSettleUI(false, list, data.KillLayer, data.BossDmg);
        }

        private void HandleRspWorldBossSweep(IMessage message)
        {
            RspWorldBossSweep data = message as RspWorldBossSweep;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspWorldBossSweep, data.Status);
                return;
            }

            GameUtils.ShowServerRewards(data.Rewards);

        }

        // 世界boss排行榜
        private void HandleRspWorldBossRank(IMessage message)
        {
            RspWorldBossRank data = message as RspWorldBossRank;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspWorldBossRank, data.Status);
                return;
            }
        }

        private void HandleRspWorldBossLookAdv(IMessage message)
        {
            RspWorldBossLookAdv data = message as RspWorldBossLookAdv;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspWorldBossLookAdv, data.Status);
                return;
            }
        }

    }
}
