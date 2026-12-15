using SP.Framework;
using Qd.Proto;
using System.Collections.Generic;
using Slot.Data;
using Google.Protobuf;
using Slot.Config;
using System;
using BGame.Battle;
using SP.Base;

namespace Slot.Game
{
    public class ArenaController : BaseController<ArenaController>
    {
        //public const string InstanceUIPath = "prefabs/ui/instance/instance_ui.prefab"; // 副本界面，暂时放到这里

        public const string ArenaMainUIPath = "prefabs/ui/arena/arena_main_ui.prefab";
        public const string ArenaChallengeUIPath = "prefabs/ui/arena/arena_challenge_list_ui.prefab";
        public const string ArenaHistoryUIPath = "prefabs/ui/arena/arena_history_list_ui.prefab";
        public const string ArenaBuyTicketUIPath = "prefabs/ui/arena/arena_buy_ticket_ui.prefab";
        public const string ArenaRewardUIPath = "prefabs/ui/arena/arena_reward_list_ui.prefab";
        public const string ArenaFormationUIPath = "prefabs/ui/arena/arena_formation_ui.prefab";
        public const string ArenaWinFailUIPath = "prefabs/ui/arena/arena_battle_win_ui.prefab";

        public const string FIRST_SETTING_DEF_FORMATION = "solo_arena_first_setting_def_formation";
        public bool IsFirstSetDefFormation => DataUtils.GetLocalPrivateIntData(FIRST_SETTING_DEF_FORMATION, 0) == 0; // 是否自动设置过竞技场防守整容
        private bool isClickBattle = false;
        private bool openArenaUI;
        public PlayerInfoEntity leftPlayer;
        public PlayerInfoEntity rightPlayer;

        public override void InitController()
        {
            base.InitController();
            openArenaUI = false;
        }

        public void OpenArenaWinFailUI(bool isWin, List<RewardData> rewards, int ChangeScore)
        {
            ManagerCenter.UiMgr.OpenUI<ArenaBattleWinUI>(ArenaWinFailUIPath, isWin, rewards, ChangeScore);
        }

        //// 打开副本界面
        //public void OpenInstanceUI(InstacneType instanceType = InstacneType.Main)
        //{
        //    ManagerCenter.UiMgr.OpenUI<InstanceUI>(InstanceUIPath, instanceType);
        //}

        public void OpenArenaMainUI()
        {
            var defForm = DataCenter.ArenaData.GetArenaForm(1, ArenaFormModeType.DEF_Mode);
            if (defForm != null)
            {
                ManagerCenter.UiMgr.OpenUI<ArenaMainUI>(ArenaMainUIPath); // 打开竞技场主界面
                return;
            }

            // 没有设置过防守阵容，需要打开阵容设置界面
            FormationUIData uiData = new FormationUIData(FormationUIType.Arena, ArenaFormModeType.DEF_Mode);
            uiData.CloseCallback = () =>
            {
                defForm = DataCenter.ArenaData.GetArenaForm(1, ArenaFormModeType.DEF_Mode);
                if (defForm == null) return; // 如果玩家没有设置阵容，直接回到副本主界面
                ManagerCenter.UiMgr.OpenUI<ArenaMainUI>(ArenaMainUIPath); // 打开竞技场主界面
            };
            OpenArenaFormationUI(uiData);
        }

        // 打开布阵界面
        public void OpenArenaFormationUI(FormationUIData uiData)
        {
            ManagerCenter.UiMgr.OpenUI<ArenaFormationUI>(ArenaFormationUIPath, uiData); // 打开竞技场主界面
        }

        // 竞技场挑战列表界面
        public void OpenArenaChallengeUI()
        {
            ManagerCenter.UiMgr.OpenUI<ArenaChallengeListUI>(ArenaChallengeUIPath);
        }

        // 竞技场历史记录
        public void OpenArenaHistoryUI()
        {
            ManagerCenter.UiMgr.OpenUI<ArenaHistoryListUI>(ArenaHistoryUIPath);
        }

        // 打开购买竞技场门票界面
        public void OpenArenaBuyTicketUI()
        {
            ManagerCenter.UiMgr.OpenUI<ArenaBuyTicketUI>(ArenaBuyTicketUIPath);
        }

        public void OpenArenaRewardUI()
        {
            ManagerCenter.UiMgr.OpenUI<ArenaRewardListUI>(ArenaRewardUIPath);
        }

        // 设置防守阵容
        public void SendReqSetDefForm(int curRoleId, IList<int> skillIds)
        {
            // var data = new ReqSetDefForm();
            // var form = new FormInfo();
            // form.LeaderId = curRoleId;
            // form.SkillIds.AddRange(skillIds);
            // data.Form.Add(form);
            // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSetDefForm, data);
        }

        public void SendBuyEntTicket(int nums)
        {
            // var data = new ReqBuyEntTicket();
            // data.Nums = nums;
            //
            // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqBuyEntTicket, data);
        }

        public void SendRecommendListSingleArena()
        {
            // var data = new ReqRecommendListSingleArena();
            // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRecommendListSingleArena, data);
        }


        public void SendRefreshRecommendListSingleArena()
        {
            // var data = new ReqRefreshRecommendListSingleArena();
            // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRefreshRecommendListSingleArena, data);
        }

        // 单人竞技场结算
        public void SendSettleSingleArena(bool isWin, BattleReq reqs = null)
        {
            // var data = new ReqSettleSingleArena();
            // //data.Reqs.Add(reqs);
            // data.IsWin = isWin;
            // data.Signature = ProgramHash.Hash($"iswin={isWin.ToString().ToLower()}");
            // data.VerifyData = BattleController.Instance.GetBattleVerifyData();
            // data.VerifyData.IsSettle = true;
            // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSettleSingleArena, data);
        }

        public void SendDrawTaskSingleArena(int id)
        {
            // var data = new ReqDrawTaskSingleArena();
            // data.Id = id;
            //
            // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawTaskSingleArena, data);
        }

        public void SendBattleLogSingArena()
        {
            // var data = new ReqBattleLogSingleArena();
            // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqBattleLogSingleArena, data);
        }

        // 竞技场挑战对手
        public void SendFightOneSingleArena(int fightRoleId, FormInfo atkForm)
        {
   //          var data = new ReqFightOneSingleArena();
   //          data.FightRoleId = fightRoleId;
			// if (atkForm.SkillIds.Count <= 0)
			// {
			// 	GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips2));
			// 	return;
			// }
   //
   //          FormInfo formInfo = new FormInfo();
   //          formInfo.LeaderId = atkForm.LeaderId;
   //          formInfo.SkillIds.AddRange(atkForm.SkillIds);
   //          data.AtkForm.Add(formInfo);
   //
   //          ManagerCenter.NetMgr.Send(ReqGameMsg.ReqFightOneSingleArena, data);
        }

        //同步信息
        public void SyncArenaData(bool openArenaUI = false)
        {
            // 竞技场未解锁不同步数据
            // if (!GameUtils.CheckModuleIsOpen((int)FunctionType.Arena, openArenaUI))
            // {
            //     return;
            // }
            // this.openArenaUI = openArenaUI;
            // ReqSyncSingleArena reqSync = new ReqSyncSingleArena();
            // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncSingleArena, reqSync);
        }


        public ArenaScoreCfg CalRank(long score)
        {
            var scoreCfg = ConfigCenter.ArenaScoreCfgColl.GetData((ArenaScoreCfg cfg) => { return (cfg.Score[0] <= score && cfg.Score[1] >= score); });
            if (scoreCfg == null)
                scoreCfg = ConfigCenter.ArenaScoreCfgColl.DataItems[ConfigCenter.ArenaScoreCfgColl.Count - 1];
            return scoreCfg;
        }

        public ArenaRewardSeasonCfg CalRewardSeason(int rank)
        {
            for (var i = 0; i < ConfigCenter.ArenaRewardSeasonCfgColl.Count; i++)
            {
                if (ConfigCenter.ArenaRewardSeasonCfgColl.GetDataById(i + 1).Rank.Count == 1)
                {
                    if (rank == ConfigCenter.ArenaRewardSeasonCfgColl.GetDataById(i + 1).Rank[0])
                    {
                        return ConfigCenter.ArenaRewardSeasonCfgColl.GetDataById(i + 1);
                    }
                }
                else
                {
                    if (rank >= ConfigCenter.ArenaRewardSeasonCfgColl.GetDataById(i + 1).Rank[0] && 
                        rank <= ConfigCenter.ArenaRewardSeasonCfgColl.GetDataById(i + 1).Rank[1])
                    {
                        return ConfigCenter.ArenaRewardSeasonCfgColl.GetDataById(i + 1);
                    }
                }
            }
            return null;
        }


        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncSingleArena, HandleSyncSingleArena);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBuyEntTicket, HandleBuyEntTicket);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleSingleArena, HandleSettleSingleArena);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRecommendListSingleArena, HandleRecommendListSingleArena);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshRecommendListSingleArena, HandleRefreshRecommendListSingleArena);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawTaskSingleArena, HandleDrawTaskSingleArena);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFightOneSingleArena, HandleFightOneSingleArena);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleLogSingleArena, HandleBattleLogSingleArena);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSingleArenaOtherDigest, HandleSingleArenaOtherDigest);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSetDefForm, HandleSetDefForm);
            GameEvent.BattleContainer.AddListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncSingleArena, HandleSyncSingleArena);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBuyEntTicket, HandleBuyEntTicket);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleSingleArena, HandleSettleSingleArena);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRecommendListSingleArena, HandleRecommendListSingleArena);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshRecommendListSingleArena, HandleRefreshRecommendListSingleArena);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawTaskSingleArena, HandleDrawTaskSingleArena);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFightOneSingleArena, HandleFightOneSingleArena);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleLogSingleArena, HandleBattleLogSingleArena);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSingleArenaOtherDigest, HandleSingleArenaOtherDigest);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSetDefForm, HandleSetDefForm);
            GameEvent.BattleContainer.RemoveListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
        }

           //战斗结束
        private void OnBattleEnd(BattleMode battleMode, JInt isWin)
        {
            if (battleMode != BattleMode.ArenaSingle)
                return;
            MonsterGenerateSingletonComponent generate = BattleDataManager.Instance.GetWorld()
                .GetSingletonComp<MonsterGenerateSingletonComponent>();
            BattleStatComponent battleStatComponent = BattleDataManager.Instance.GetWorld().HeroEntity.BattleStatComponent;
            BattleController.Instance.AddStatisticsToBattleVerifyData(BattleDataManager.Instance.GetWorld(), battleStatComponent);
            SendSettleSingleArena(isWin == BattleUtils.GetBoolTrueValue());
        }

        private void HandleCrossDay()
        {
            SyncArenaData();
        }

        private void HandleSyncSingleArena(IMessage message)
        {
            var data = message as RspSyncSingleArena;
            if (data.Status != 0)
            {
                //GameUtils.ShowServerCode(RspGameMsg.RspSyncSingleArena, data.Status);
                RELog.LogError($"RspGameMsg.RspSyncSingleArena    data.Status = {data.Status}");
                return;
            }

            if (openArenaUI)
            {
                openArenaUI = false;
                ArenaController.Instance.OpenArenaMainUI();
            }
        }

        //竞技场数据
        private void HandleSetDefForm(IMessage message)
        {
            var data = message as RspSetDefForm;
            if (data.Status != 0)
            {
             	GameUtils.ShowServerCode(RspGameMsg.RspSetDefForm, data.Status);
                return;
            }

            // 设置完阵容，需要同步一下竞技场数据
            SyncArenaData();
        }


        //购买门票
        private void HandleBuyEntTicket(IMessage message)
        {
            var data = message as RspBuyEntTicket;
            if (data.Status != 0)
            {
             	GameUtils.ShowServerCode(RspGameMsg.RspBuyEntTicket, data.Status);
                return;
            }
        }

        //单人竞技结算
        private void HandleSettleSingleArena(IMessage message)
        {
            var data = message as RspSettleSingleArena;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSettleSingleArena, data.Status, () =>
                {
                    BattleController.Instance.BackMainScene();
                },
                ()=>
                {
                    BattleController.Instance.BackMainScene(); 
                });
               
                return;
            }
            //弹出结算界面
            List<RewardData> list = DataUtils.ServerRewardsConvertReward( data.Rewards);
            ArenaController.Instance.OpenArenaWinFailUI(data.IsWin, list, (int)data.ChangeScore);
            SyncArenaData(); // 竞技场结算完成需要同步竞技场数据
        }

        //刷新推荐列表
        private void HandleRecommendListSingleArena(IMessage message)
        {
            var data = message as RspRecommendListSingleArena;
            if (data.Status != 0)
            {
             	GameUtils.ShowServerCode(RspGameMsg.RspRecommendListSingleArena, data.Status);
                return;
            }
        }

        //刷新匹配推荐对手列表
        private void HandleRefreshRecommendListSingleArena(IMessage message)
        {
            var data = message as RspRefreshRecommendListSingleArena;
            if (data.Status != 0)
            {
             	GameUtils.ShowServerCode(RspGameMsg.RspRefreshRecommendListSingleArena, data.Status);
                return;
            }
        }

        //任务奖励数据
        private void HandleDrawTaskSingleArena(IMessage message)
        {
            var data = message as RspDrawTaskSingleArena;
            if (data.Status != 0)
            {
             	GameUtils.ShowServerCode(RspGameMsg.RspDrawTaskSingleArena, data.Status);
                return;
            }

            GameUtils.ShowServerRewards(data.Rewards);
        }

        //开始竞技场战斗
        private void HandleFightOneSingleArena(IMessage message)
        {
            var data = message as RspFightOneSingleArena;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspFightOneSingleArena, data.Status);
                return;
            }
            PlayerInfoEntity atkinfo = DataCenter.PlayerInfoData.Get(data.AtkCamp.RoleId);
            atkinfo.SetDetailInfo(data.AtkCamp);
            PlayerInfoEntity definfo = DataCenter.PlayerInfoData.Get(data.DefCamp.RoleId);
            definfo.SetDetailInfo(data.DefCamp);
            leftPlayer = atkinfo;
            rightPlayer = definfo;
            GoSingleArenaBattle(atkinfo, definfo);
        }

        public void GoSingleArenaBattle(PlayerInfoEntity atkinfo, PlayerInfoEntity definfo)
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
            BattleDataManager.Instance.BattleMode = BattleMode.ArenaSingle;
            BattleController.Instance.InitBattleSkill(1);
            DataCenter.AdventureData.DropRewardDatas.Clear();
            bool isAuto = AdventureController.Instance.MainBossAutoUseSkill;
            BattleController.Instance.CreateBattleVerifyData(isAuto, BattleDataManager.Instance.BattleMode, 0);
            RETime.Instance.CreateSchedule(() =>
            {
                ManagerCenter.SceneMgr.ChangeScene<BattleScene>("battle_scene.unity", (scene) =>
                {
                    ManagerCenter.UiMgr.CloseAllUI();
                    EntityWorld world = BattleDataManager.Instance.GetWorld();
                    Simulation Sim = world.Sim;
                    world.HeroEntity = BattleController.Instance.CreateHero(Sim, atkinfo, CAMP_TYPE.CampAttack, 1);
                    world.DefHeroEntity = BattleController.Instance.CreateHero(Sim, definfo, CAMP_TYPE.CampDef, 1);
                    BattleUIController.Instance.OpenBattleUI();
                    world.IsStart = true;
                });
            }, 0.32f);
        }

        //竞技场战斗记录
        private void HandleBattleLogSingleArena(IMessage message)
        {
            var data = message as RspBattleLogSingleArena;
            if (data.Status != 0)
            {
             	GameUtils.ShowServerCode(RspGameMsg.RspBattleLogSingleArena, data.Status);
                return;
            }
        }

        //获取排行榜，战斗记录的玩家信息详情
        private void HandleSingleArenaOtherDigest(IMessage message)
        {
            var data = message as RspSingleArenaOtherDigest;
            if (data.Status != 0)
            {
             	GameUtils.ShowServerCode(RspGameMsg.RspSingleArenaOtherDigest, data.Status);
                return;
            }
        }
    }
}
