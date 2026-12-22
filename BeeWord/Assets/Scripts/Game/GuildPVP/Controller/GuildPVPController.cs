#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using SP.Framework;
using Qd.Proto;
using System.Collections.Generic;
using SP.Base;
using Google.Protobuf;
using Slot.Data;
using BGame.Battle;
using System;
using Slot.Config;

namespace Slot.Game
{
    public class GuildPVPController : BaseController<GuildPVPController>
    {
        public string GuildPVPSearchingUI = "prefabs/ui/guildPVP/guildPVP_search_ui.prefab";
        public string GuildPVPMainUI = "prefabs/ui/guildPVP/guildPVP_fight_main_ui.prefab";
        public string GuildPVPFightResultUI = "prefabs/ui/guildPVP/guildPVP_fight_result_ui.prefab";
        public string GuildPVPLogUI = "prefabs/ui/guildPVP/guildPVP_log_ui.prefab";
        public string GuildPVPRewardUIPath = "prefabs/ui/guildPVP/guildPVP_reward_ui.prefab";
        public string GuildPVPShopsUIPath = "prefabs/ui/guildPVP/guildPVP_shop_ui.prefab";
        public string GuildPVPWinFailUIPath = "prefabs/ui/guildPVP/guildPVP_battle_win_fail_ui.prefab";
        public bool isLockFight = false;
        private int timeId;
        private bool isClickBattle = false;
        public int SKIP_SCORE_LIMIT;


        public void OpenGuildPVPSearchUI()
        {
            ManagerCenter.UiMgr.OpenUI<GuildPVPSearchUI>(GuildPVPSearchingUI);
        }

        public void OpenGuildPVPMainUI()
        {
            ManagerCenter.UiMgr.OpenUI<GuildPVPFightMainUI>(GuildPVPMainUI);
        }

        public void CloseGuildPVPMainUI()
        {
            ManagerCenter.UiMgr.CloseUI(GuildPVPMainUI);
        }

        public void OpenGuildPVPFightResultUI(bool isFail)
        {
            ManagerCenter.UiMgr.OpenUI<GuildPVPFightResultUI>(GuildPVPFightResultUI, isFail);
        }

        public void OpenGuildPVPLogUI()
        {
            GuildPVPController.Instance.SendGuildWarGetLogs();
        }

        public void OpenGuildRewardUI()
        {
            ManagerCenter.UiMgr.OpenUI<GuildPVPRewardUI>(GuildPVPRewardUIPath);
        }

        public void OpenGuildShopUI()
        {
            ManagerCenter.UiMgr.OpenUI<GuildPVPShopUI>(GuildPVPShopsUIPath);
        }

        // 打开战斗结算界面
        public void OpenBattleWinFailUI(List<RewardData> rewards, bool isWin, long changeScore, string fightStr, Action callback)
        {
            ManagerCenter.UiMgr.OpenUI<GuildPVPBattleWinFailUI>(GuildPVPWinFailUIPath, rewards, isWin, changeScore, fightStr, callback);
        }

        public void SendGuildWarAbandon()
        {
           /* var data = new ReqGuildWarAbandon();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildWarAbandon, data);*/
        }

        public void SendGuildWarSync()
        {
           /* var data = new ReqGuildWarSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildWarSync, data);*/
        }

        public void SendGuildWarMatch(int type)
        {
           /* var data = new ReqGuildWarMatch();
            data.Typ = type;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildWarMatch, data);*/
        }

        public void SendGuildWarApply()
        {
          /*  var data = new ReqGuildWarApply();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildWarApply, data);*/
        }

        public void SendGuildWarRank()
        {
          /*  var data = new ReqGuildWarRank();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildWarRank, data);*/
        }

        public void SendGuildWarChallenge(int fightRoleId)
        {
          /*  GuildPVPController.Instance.isLockFight = true;
            RemoveTimeSchedule();
            timeId = RETime.Instance.CreateSchedule(() =>
            {
                GuildPVPController.Instance.isLockFight = false;
                RemoveTimeSchedule();
            }, 1f);
            var data = new ReqGuildWarChallenge();
            data.FightRoleId = fightRoleId;

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildWarChallenge, data);*/
        }

        // 领取免费礼包
        public void SendReqGuildWarDrawPackage(int pkId)
        {
          /*  var data = new ReqGuildWarDrawPackage();
            data.PkId = pkId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildWarDrawPackage, data);*/
        }

        private void RemoveTimeSchedule()
        {
            if (timeId > 0)
            {
                RETime.Instance.UnSchedule(timeId);
                timeId = 0;
            }
        }

        public void SendGuildWarBattle(JInt isWin, int fightRoleId)
        {
         /*   var data = new ReqGuildWarBattle();
            data.IsWin = isWin == BattleUtils.GetBoolTrueValue();
            data.FightRoleId = fightRoleId;
            data.Signature = ProgramHash.Hash($"fightRoleId={fightRoleId}&iswin={(isWin == BattleUtils.GetBoolTrueValue()).ToString().ToLower()}");
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildWarBattle, data);*/
        }

        public void SendGuildWarGetLogs()
        {
          /*  var data = new ReqGuildWarLog();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGuildWarLog, data);*/
        }

        //public override void InitEventListener()
        //{
        //    SKIP_SCORE_LIMIT = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.guild_fight_skip_battle).Value;
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarChallenge, HandleGuildWarChallenge);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarMatch, HandleGuildWarMatch);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarLog, HandleGuildWarLog);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarBattle, HandleGuildWarBattle);
        //    GameEvent.BattleContainer.AddListener<BattleMode, JInt>(BattleEventType.BattleEnd,OnBattleEnd);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarDrawPackage, HandleRspGuildWarDrawPackage);
        //}

        //public override void RemoveEventListener()
        //{
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarChallenge, HandleGuildWarChallenge);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarMatch, HandleGuildWarMatch);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarLog, HandleGuildWarLog);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarBattle, HandleGuildWarBattle);
        //    GameEvent.BattleContainer.RemoveListener<BattleMode, JInt>(BattleEventType.BattleEnd,OnBattleEnd);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarDrawPackage, HandleRspGuildWarDrawPackage);
        //}

        private void HandleGuildWarBattle(IMessage message)
        {
          /*  RemoveTimeSchedule();
            GuildPVPController.Instance.isLockFight = false;
            var data = message as RspGuildWarBattle;
            if (data.Status == 0)
            {
                var list = DataUtils.ServerRewardsConvertReward(data.Rewards);
                OpenBattleWinFailUI(list, data.IsWin, data.ChangeScore, string.Format("{0}/{1}", data.GwStreakWin, data.TarGuildMember), () =>
                {
                    if (!IsHaveSelect())
                    {
                        GuildController.Instance.GuildPVPBattleEndHoldCallBack = () =>
                        {
                            if (!DataCenter.GuildPVPData.IsWin)
                                OpenGuildPVPFightResultUI(true);
                            else if (DataCenter.GuildPVPData.IsWinAllPlayerInGuild())
                                OpenGuildPVPFightResultUI(false);
                            else
                                OpenGuildPVPMainUI();
                        };

                        BattleController.Instance.GotoMainBattle(FunctionType.Guild, false, null, (int)GuildMainTabType.PVP);
                    }
                    else
                    {
                        if (!DataCenter.GuildPVPData.IsWin)
                        {
                            CloseGuildPVPMainUI();
                            OpenGuildPVPFightResultUI(true);
                        }
                        else if (DataCenter.GuildPVPData.IsWinAllPlayerInGuild())
                        {
                            CloseGuildPVPMainUI();
                            OpenGuildPVPFightResultUI(false);
                        }
                        else
                            OpenGuildPVPMainUI();
                    }
                });
            }
            else
            {
                if (!IsHaveSelect())
                {
                    GameUtils.ShowServerCode(RspGameMsg.RspGuildWarBattle, data.Status, () =>
                    {
                        BattleController.Instance.GotoMainBattle(FunctionType.Guild, false, null, (int)GuildMainTabType.PVP);
                    }, () =>
                    {
                        BattleController.Instance.GotoMainBattle(FunctionType.Guild, false, null, (int)GuildMainTabType.PVP);
                    });
                }
                else
                    GameUtils.ShowServerCode(RspGameMsg.RspGuildWarBattle, data.Status);
            }
            DataEvent.FossilTaskContainer.TriggerEvent(FossilEventType.DoTask, FossilTaskType.GuildPVPChallengeTask, 1);*/
        }

        private void HandleGuildWarMatch(IMessage message)
        {
          /*  var data = message as RspGuildWarMatch;
            if (data.Status == 0)
            {
                GuildPVPController.Instance.OpenGuildPVPSearchUI();
            }*/
        }

        private void HandleGuildWarChallenge(IMessage message)
        {
            //var data = message as RspGuildWarChallenge;
            //if (data.Status == 0)
            //{
            //    DataCenter.ArenaData.defObj = data.DefCamp;
            //    DataCenter.ArenaData.atkObj = data.AtkCamp;
            //    if (IsHaveSelect())
            //    {
            //        EnterArenaQuickBattle();
            //    }
            //    else
            //    {
            //        EnterArenaBattle();
            //    }
            //}
            //else
            //{
            //    GameUtils.ShowServerCode(RspGameMsg.RspGuildWarChallenge, data.Status);
            //}
        }

    	public bool IsHaveSelect()
        {
			if (DataCenter.GuildPVPData.SelfScore < SKIP_SCORE_LIMIT)
			{
				DataUtils.SetLocalPrivateIntData("GUILD_PVP_SKIP_FIGHT", 0);
			}
            int num = DataUtils.GetLocalPrivateIntData("GUILD_PVP_SKIP_FIGHT", 0);
            return num == 1;
        }
        

        public void EnterArenaBattle()
        {
            if (isClickBattle)
                return;
            isClickBattle = true;
            RETime.Instance.CreateSchedule(() =>
            {
                isClickBattle = false;
            }, 1.5f);
        }


        //不切场景 瞬间执行完成
        public void EnterArenaQuickBattle()
        {
            if (isClickBattle)
                return;
        }

        private void HandleGuildWarLog(IMessage message)
        {
          /*  var msg = message as RspGuildWarLog;
            if (msg.Status != 0)
                return;
            var data = msg;
            ManagerCenter.UiMgr.OpenUI<GuildPVPLogUI>(GuildPVPLogUI, data);*/
        }
        
        private void OnBattleEnd(BattleMode battleMode, JInt isWin)
        {
           
        }

        private void HandleRspGuildWarDrawPackage(IMessage message)
        {
           /* var data = message as RspGuildWarDrawPackage;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildWarDrawPackage, data.Status);
            }*/
        }
    }
}

#endif  // [disabled]
