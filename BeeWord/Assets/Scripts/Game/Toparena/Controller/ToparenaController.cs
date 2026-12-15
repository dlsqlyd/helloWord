using System;
using SP.Framework;
using Qd.Proto;
using System.Collections.Generic;
using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine.Scripting;
using BGame.Battle;
using System.Drawing;


namespace Slot.Game
{
    public class ToparenaController : BaseController<ToparenaController>
    {
        [Preserve]
        public ToparenaController() { }

        public const string RecordUI = "prefabs/ui/toparena/toparena_record_ui.prefab";
        public const string RewardUI = "prefabs/ui/toparena/toparena_reward_ui.prefab";
        public const string WinFailUI = "prefabs/ui/toparena/toparena_win_fail_ui.prefab";
        public const string MainUI = "prefabs/ui/toparena/toparena_main_ui.prefab";
        public const string HallUI = "prefabs/ui/toparena/toparena_hall_ui.prefab";
        public const string RecommendUI = "prefabs/ui/toparena/toparena_recommend_ui.prefab";

        private bool forceOpenToparenaUI = false;
        private bool isClickBattle = false;
        private JInt IsWin = BattleUtils.GetBoolFalseValue();

        // 打开比赛主界面
        private void OpenTopArenaMainUI(TopArenaMainUITabType subType = TopArenaMainUITabType.Group)
        {
            ManagerCenter.UiMgr.OpenUI<ToparenaMainUI>(MainUI, subType);
        }

        // 打开奖励界面
        public void OpenTopArenaRewardUI(ToparenaRewadType uiType)
        {
            ManagerCenter.UiMgr.OpenUI<ToparenaRewardUI>(RewardUI, uiType);
        }

        // 打开日志界面
        public void OpenTopArenaRecordUI()
        {
            ManagerCenter.UiMgr.OpenUI<ToparenaRecordUI>(RecordUI);
        }

        // 打开结算界面
        public void OpenTopArenaWinfailUI(bool isWin, Qd.Proto.Rewards rewards, long atkScore, long defScore)
        {
            ManagerCenter.UiMgr.OpenUI<ToparenaWinFailUI>(WinFailUI, isWin, rewards, atkScore, defScore);
        }

        // 打开大厅界面
        public void OpenTopArenaHallUI()
        {
            ManagerCenter.UiMgr.OpenUI<ToparenaHallUI>(HallUI);
        }

        public void OpenTopArenaRecommendUI()
        {
            ManagerCenter.UiMgr.OpenUI<ToparenaRecommendUI>(RecommendUI);
        }


        public void CloseAllUI()
        {
            ManagerCenter.UiMgr.CloseUI(MainUI);
            ManagerCenter.UiMgr.CloseUI(RecommendUI);
            ManagerCenter.UiMgr.CloseUI(HallUI);
            ManagerCenter.UiMgr.CloseUI(RewardUI);
            ManagerCenter.UiMgr.CloseUI(RecordUI);
        }


        // 同步巅峰竞技场数据
        public void SendSyncTopArena(bool isOpenUI = false, bool showUnLockTips = true)
        {
            /*if (!GameUtils.CheckModuleIsOpen((int)FunctionType.TopArena, showUnLockTips))
            {
                return;
            }*/

            forceOpenToparenaUI = isOpenUI;

            var data = new ReqSyncTopArena();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncTopArena, data);
        }

        // 获取选拔赛推荐列表
        public void SendRecommendListTopArena()
        {
            var data = new ReqRecommendListTopArena();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRecommendListTopArena, data);
        }

        // 刷新选拔赛推荐列表
        public void SendRefreshRecommendListTopArena()
        {
            var data = new ReqRefreshRecommendListTopArena();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRefreshRecommendListTopArena, data);
        }

        // 选拔赛挑战玩家
        public void SendFightOneTopArena(int fightRoleId)
        {
            var data = new ReqFightOneTopArena();
            data.FightRoleId = fightRoleId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqFightOneTopArena, data);
        }

        // 获取挑战列表玩家信息(不走查看玩家面板通用接口，可能有机器人)
        public void SendDefRoleCampTopArena(int fightRoleId)
        {
            var data = new ReqDefRoleCampTopArena();
            data.FightRoleId = fightRoleId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDefRoleCampTopArena, data);
        }

        // 查看历史战绩
        public void SendBattleLogTopArena()
        {
            var data = new ReqBattleLogTopArena();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqBattleLogTopArena, data);
        }

        // 获取巅峰竞技场排行榜玩家信息(不走查看玩家面板通用接口，可能有机器人)
        public void SendTopArenaOtherDigest(int fightRoleId, bool isRobot)
        {
            var data = new ReqTopArenaOtherDigest();
            data.FightRoleId = fightRoleId;
            data.IsBot = isRobot;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqTopArenaOtherDigest, data);
        }

        // 小组赛、冠军赛挑战玩家
        public void SendFightOneGroupCampTopArena(int fightRoleId)
        {
            var data = new ReqFightOneGroupCampTopArena();
            data.FightRoleId = fightRoleId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqFightOneGroupCampTopArena, data);
        }

        // 选拔赛战斗结算
        public void SendSettleTrialTopArena(JInt isWin)
        {
            IsWin = isWin;
            var data = new ReqSettleTrialTopArena();
            data.IsWin = isWin == BattleUtils.GetBoolTrueValue();
            data.Sign = ProgramHash.Hash($"iswin={(isWin == BattleUtils.GetBoolTrueValue()).ToString().ToLower()}");
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSettleTrialTopArena, data);
        }

        // 小组赛、冠军赛战斗结算
        public void SendSettleTopArena(JInt isWin)
        {
            IsWin = isWin;
            var data = new ReqSettleTopArena();
            data.IsWin = isWin == BattleUtils.GetBoolTrueValue();
            data.Sign = ProgramHash.Hash($"iswin={(isWin == BattleUtils.GetBoolTrueValue()).ToString().ToLower()}");
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSettleTopArena, data);
        }

        // 获取排名名称  冠军、亚军、季军、4强、8强、16强...
        public string GetRankName(int rank)
        {
            // if (rank <= 0) return ConfigCenter.GetGlobalString(GlobalLanguageId.TopArena_Tips_4);
            // if (rank == 1) return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanSeasonRank1);
            // if (rank == 2) return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanSeasonRank2);
            // if (rank <= 4) return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanSeasonRank4);
            // if (rank <= 8) return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanSeasonRank5);
            // if (rank <= 16) return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanSeasonRank6);
            // if (rank <= 32) return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanSeasonRank7);
            // if (rank <= 64) return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanSeasonRank8);
            // return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanSeasonRank9);
            return rank +"";
        }

        public string GetRankIcon(int rank)
        {
            if (rank <= 0) return "arena_rank_join";
            if (rank == 1) return "arena_rank_1";
            if (rank == 2) return "arena_rank_2";
            if (rank == 3) return "arena_rank_4";
            if (rank == 4) return "arena_rank_4";
            if (rank <= 8) return "arena_rank_8";
            if (rank <= 16) return "arena_rank_16";
            if (rank <= 32) return "arena_rank_32";
            if (rank <= 64) return "arena_rank_64";
            return "arena_rank_join";
        }


        //public override void InitEventListener()
        //{
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncTopArena, HandleSyncTopArena);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleTrialTopArena, HandleSettleTrialTopArena);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRecommendListTopArena, HandleRecommendListTopArena);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshRecommendListTopArena, HandleRefreshRecommendListTopArena);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFightOneTopArena, HandleFightOneTopArena);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDefRoleCampTopArena, HandleDefRoleCampTopArena);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleLogTopArena, HandleBattleLogTopArena);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTopArenaOtherDigest, HandleTopArenaOtherDigest);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleTopArena, HandleRspSettleTopArena);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFightOneGroupCampTopArena, HandleRspFightOneGroupCampTopArena);
        //    GameEvent.BattleContainer.AddListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
        //}

        //public override void RemoveEventListener()
        //{
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncTopArena, HandleSyncTopArena);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleTrialTopArena, HandleSettleTrialTopArena);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRecommendListTopArena, HandleRecommendListTopArena);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshRecommendListTopArena, HandleRefreshRecommendListTopArena);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFightOneTopArena, HandleFightOneTopArena);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDefRoleCampTopArena, HandleDefRoleCampTopArena);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleLogTopArena, HandleBattleLogTopArena);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTopArenaOtherDigest, HandleTopArenaOtherDigest);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleTopArena, HandleRspSettleTopArena);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFightOneGroupCampTopArena, HandleRspFightOneGroupCampTopArena);
        //    GameEvent.BattleContainer.RemoveListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
        //}

        private void HandleCrossDay()
        {
            SendSyncTopArena(false, false);
        }


        private void OnBattleEnd(BattleMode battleMode, JInt isWin)
        {
           
        }

        private void HandleSyncTopArena(IMessage message)
        {
            var data = message as RspSyncTopArena;
            if (data.Status != 0)
            {
                if (data.Status == 53)
                {
                    if (forceOpenToparenaUI) // 巅峰竞技场没有数据的时候，一般出现在更到外网第一周出现
                    {
                        string time = GameUtils.FormatTime(data.TopArenaMgr.SeasonCd);
                        // GameUtils.ShowToast($"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanText18)} {time}");
                        return;
                    }
                }
                return;
            }

            if (forceOpenToparenaUI)
            {
                forceOpenToparenaUI = false;
                TopArenaState curType = DataCenter.ToparenaData.CurState;
                if (curType == TopArenaState.Tastrials || curType == TopArenaState.TastrialsWait || curType == TopArenaState.Tasclose) //选拔赛、选拔赛休赛期
                {
                    OpenTopArenaHallUI();
                }
                else if (curType == TopArenaState.Tasgroup) //小组赛
                {
                    OpenTopArenaMainUI(TopArenaMainUITabType.Group);
                }
                else if (curType == TopArenaState.Taschampion) //冠军赛
                {
                    OpenTopArenaMainUI(TopArenaMainUITabType.Champion);
                }
                else if (curType == TopArenaState.TasseasonWait) // 赛季休赛期
                {
                    OpenTopArenaMainUI(TopArenaMainUITabType.Honor);
                }
                else
                {
                    // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanText11));
                }
            }
        }

        private void HandleRecommendListTopArena(IMessage message)
        {
            var data = message as RspRecommendListTopArena;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspRecommendListTopArena, data.Status);
                return;
            }

            var ranks = data.RecommendRank.List;
            foreach (var rank in ranks) 
            {
                var info = rank.Value;
                var entity = new PlayerInfoEntity(info.RoleDigest);
                entity.SetTopArenaScore(info.Score);
                DataCenter.PlayerInfoData.Add(entity);
            }
        }

        private void HandleRefreshRecommendListTopArena(IMessage message)
        {
            var data = message as RspRefreshRecommendListTopArena;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspRefreshRecommendListTopArena, data.Status);
                return;
            }

            var ranks = data.RecommendRank.List;
            foreach (var rank in ranks)
            {
                var info = rank.Value;
                var entity = new PlayerInfoEntity(info.RoleDigest);
                entity.SetTopArenaScore(info.Score);
                DataCenter.PlayerInfoData.Add(entity);
            }
        }


        private void HandleDefRoleCampTopArena(IMessage message)
        {
            var data = message as RspDefRoleCampTopArena;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDefRoleCampTopArena, data.Status);
                return;
            }

            var entity = new PlayerInfoEntity(data.RoleDigest, data.Digest);
            entity.SetTopArenaScore(data.Score);
            DataCenter.PlayerInfoData.Add(entity);
            RoleInfoController.Instance.OpenPlayerInfoUI(entity);
        }

        private void HandleBattleLogTopArena(IMessage message)
        {
            var data = message as RspBattleLogTopArena;
            if (data.Status != 0)
            {
                // 只有在赛季开启的情况下才给提示
                if (DataCenter.ToparenaData.CurState == TopArenaState.Tasclose) return;

                GameUtils.ShowServerCode(RspGameMsg.RspBattleLogTopArena, data.Status);
                return;
            }
        }

        private void HandleTopArenaOtherDigest(IMessage message)
        {
            var data = message as RspTopArenaOtherDigest;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspTopArenaOtherDigest, data.Status);
                return;
            }

            var entity = new PlayerInfoEntity();
            entity.SetDetailInfo(data.Digest);
            entity.SetTopArenaScore(data.Score);
            entity.SetServerId(data.Sid);
            DataCenter.PlayerInfoData.Add(entity);

            RoleInfoController.Instance.OpenPlayerInfoUI(entity);
        }

        private void HandleFightOneTopArena(IMessage message)
        {
            //var data = message as RspFightOneTopArena;
            //if (data.Status != 0)
            //{
            //    GameUtils.ShowServerCode(RspGameMsg.RspFightOneSingleArena, data.Status);
            //    return;
            //}

            //DataCenter.ArenaData.atkObj = data.AtkCamp;
            //DataCenter.ArenaData.defObj = data.DefCamp;
            //EnterTopArenaBattle();
        }

        private void HandleRspFightOneGroupCampTopArena(IMessage message)
        {
            //var data = message as RspFightOneGroupCampTopArena;
            //if (data.Status != 0)
            //{
            //    GameUtils.ShowServerCode(RspGameMsg.RspFightOneGroupCampTopArena, data.Status);
            //    return;
            //}

            //DataCenter.ArenaData.atkObj = data.AtkCamp;
            //DataCenter.ArenaData.defObj = data.DefCamp;
            //EnterTopArenaBattle();
        }

        // 选拔赛 结算
        private void HandleSettleTrialTopArena(IMessage message)
        {
            var data = message as RspSettleTrialTopArena;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSettleTrialTopArena, data.Status);
                return;
            }
            //todo 弹结算界面
            OpenTopArenaWinfailUI(IsWin == BattleUtils.GetBoolTrueValue(), data.Rewards, data.ScoreCaAtk, data.ScoreCaDef);
        }

        // 小组，冠军战斗结算
        private void HandleRspSettleTopArena(IMessage message)
        {
            var data = message as RspSettleTopArena;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSettleTopArena, data.Status);
                return;
            }

            //todo 弹结算界面
            OpenTopArenaWinfailUI(IsWin == BattleUtils.GetBoolTrueValue(), data.Rewards, data.ScoreCaAtk, data.ScoreCaDef);
        }

        public void EnterTopArenaBattle()
        {
            if (isClickBattle)
                return;
        }
    }
}