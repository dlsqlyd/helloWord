using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using Qd.Proto;
using SP.Framework;
using System;
using System.Collections.Generic;
using BGame.Battle;

namespace Slot.Game
{
    // 古堡争夺战
    public partial class ActivityController : BaseController<ActivityController>
    {
        public const string ActCastleMainUI = "prefabs/ui/activity/activity_castle/activityCastle_main_ui.prefab";
        public const string ActCastleGuardUI = "prefabs/ui/activity/activity_castle/activityCastle_guard_ui.prefab";
        public const string ActCastleSearchUI = "prefabs/ui/activity/activity_castle/activityCastle_search_ui.prefab";
        public const string ActCastleRankUI = "prefabs/ui/activity/activity_castle/activityCastle_rank_ui.prefab";
        public const string ActCastleBattleWinFailUI = "prefabs/ui/activity/activity_castle/activityCastle_battle_win_fail_ui.prefab";

        private ActivityCastleMainUI.TabType curOpenCaslteType;

        private JInt pvpBattleWin;
        private JInt pveBattleWin;

        public void OpenActCastleMainUI(ActivityCastleMainUI.TabType tabType = ActivityCastleMainUI.TabType.Castle)
        {
            curOpenCaslteType = tabType;
            SendFirstJoinCastle(); // 打开主界面之前先给服务器发消息进入古堡了
        }

        public void OpenActCastleGuardUI(int joinCastleId, Action ticketBtnCallBack = null)
        {
            ManagerCenter.UiMgr.OpenUI<ActivityCastleGuardUI>(ActCastleGuardUI, joinCastleId, ticketBtnCallBack);
        }

        public void OpenActCastleMatchPVPUI(int wantJoinCastleId)
        {
            ManagerCenter.UiMgr.OpenUI<ActivityCastleSearchUI>(ActCastleSearchUI, wantJoinCastleId);
        }

        /// <summary>
        /// 打开排行榜弹窗
        /// </summary>
        /// <param name="subTyp">1：奖励页签</param>
        public void OpenActCastleRankUI(int subTyp = 0, RspLookRankCastle rankData = null)
        {
            ManagerCenter.UiMgr.OpenUI<ActivityCastleRankUI>(ActCastleRankUI, subTyp, rankData);
        }

        // 打开战斗结算界面
        public void OpenBattleWinFailUI(Rewards rewards, bool isWin, Action callback)
        {
            ManagerCenter.UiMgr.OpenUI<ActivityCastleBattleWinFailUI>(ActCastleBattleWinFailUI, rewards, isWin, callback);
        }

        public void CloseAllCastleUI()
        {
            ManagerCenter.UiMgr.CloseUI(ActCastleRankUI);
            ManagerCenter.UiMgr.CloseUI(ActCastleSearchUI);
            ManagerCenter.UiMgr.CloseUI(ActCastleGuardUI);
            ManagerCenter.UiMgr.CloseUI(ActCastleMainUI);
        }

        public bool CheckCastleCanHaveTicket(bool bTip = false)
        {
            int remainFreeTime = DataCenter.ActivityCastleData.GetRemainFreeTime();
            bool bTicketEnough = DataCenter.BagData.GetItemNum(ItemConst.ActCastleTicket) >= DataCenter.ActivityCastleData.needCostTicket;
            if (remainFreeTime <= 0 && !bTicketEnough)
            {
                if (bTip) GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return false;
            }
            return remainFreeTime > 0 || bTicketEnough;
        }

        public void SendSyncActCastle()
        {
            var data = new ReqSyncActCastle();
            data.ActId = DataCenter.ActivityCastleData.ActId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncActCastle, data);
        }

        public void SendSyncScoreCastle()
        {
            var data = new ReqSyncScoreCastle();
            data.ActId = DataCenter.ActivityCastleData.ActId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncScoreCastle, data);
        }

        public void SendMatchPvpCastle(int actId, int wantMatchCastleId)
        {
            var data = new ReqMatchPvpCastle();
            data.ActId = actId;
            data.MatchCastleId = wantMatchCastleId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMatchPvpCastle, data);
        }

        // pve 结算
        public void SendBtSettlePveCastle(int actId, JInt isWin, int wantJoinCastleId)
        {
            pveBattleWin = isWin;
            var data = new ReqBtSettlePveCastle();
            data.ActId = actId;
            data.IsWin = isWin == BattleUtils.GetBoolTrueValue();
            data.JoinCastleId = wantJoinCastleId;
            data.Signature = ProgramHash.Hash($"actId={actId}&iswin={(isWin == BattleUtils.GetBoolTrueValue()).ToString().ToLower()}");
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqBtSettlePveCastle, data);
        }

        // pvp 结算
        public void SendBtSettlePvpCastle(int actId, JInt isWin)
        {
            pvpBattleWin = isWin;
            var data = new ReqBtSettlePvpCastle();
            data.ActId = actId;
            data.IsWin = isWin == BattleUtils.GetBoolTrueValue();
            data.Signature = ProgramHash.Hash($"actId={actId}&iswin={(isWin == BattleUtils.GetBoolTrueValue()).ToString().ToLower()}");
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqBtSettlePvpCastle, data);
        }

        public void SendLookRankCastle()
        {
            var data = new ReqLookRankCastle();
            data.ActId = DataCenter.ActivityCastleData.ActId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqLookRankCastle, data);
        }

        public void SendJoinCastle(int actId, int joinCastleId)
        {
            var data = new ReqJoinCastle();
            data.ActId = actId;
            data.JoinCastleId = joinCastleId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqJoinCastle, data);
        }

        public void SendSyncWarriorOrder(int type)
        {
            var data = new ReqSyncWarriorOrder();
            data.WarriorTyp = type;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncWarriorOrder, data);
        }

        public void SendInitMonsterCastle(int actId, int wantJoinCastleId)
        {
            var data = new ReqInitMonsterCastle();
            data.ActId = actId;
            data.JoinCastleId = wantJoinCastleId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqInitMonsterCastle, data);
        }

        public void SendFirstJoinCastle()
        {
            var data = new ReqFirstJoinCastle();
            data.ActId = DataCenter.ActivityCastleData.ActId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqFirstJoinCastle, data);
        }

        /// <summary>
        /// 令牌领奖
        /// </summary>
        /// <param name="actId">调查令ID</param>
        /// <param name="typ">1普通奖励 2付费奖励</param>
        public void SendCastlePassReward(int lvId, int typ, int cfgId)
        {
            var data = new ReqCastlePassReward();
            data.LvId = lvId;
            data.Type = typ;
            data.CfgId = cfgId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqCastlePassReward, data);
        }

        // 古堡PVE战斗
        public void StartCastlePVEBattle(int joinCastleId)
        { 
           
        }

        // 古堡PVP战斗
        public void StartCastlePVPBattle(Qd.Proto.RoleDigest roleDigest, CampDigestDetail campDigest, int wantJoinCastleId)
        {
            
        }


        private void OnPveBattleEnd(JInt isWin)
        {
            SendBtSettlePveCastle(DataCenter.ActivityCastleData.ActId, isWin, DataCenter.ActivityCastleData.curFightCastleId);
        }

        private void OnPVPBattleEnd(JInt isWin)
        {
            SendBtSettlePvpCastle(DataCenter.ActivityCastleData.ActId, isWin);
        }


        // 古堡争夺战
        private void HandleRspSyncActCastle(IMessage message)
        {
            var data = message as RspSyncActCastle;
            if (data.Status != 0)
            {
            }
        }

        private void HandleRspMatchPvpCastle(IMessage message)
        {
            var data = message as RspMatchPvpCastle;
            if (data.Status != 0 && data.Status != (int)ActCastleJoinServerCode.Guard)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspMatchPvpCastle, data.Status);
                return;
            }
            ////todo 古堡战斗pvp
            //DataCenter.PlayerInfoData.Add(new PlayerInfoEntity(data.RoleDigest, data.Score));
            //DataCenter.ArenaData.defObj = data.CampDigest;
            //DataCenter.ArenaData.atkObj = data.SelfCampDigest;
        }

        // pve服务器结算消息
        private void HandleBtSettlePveCastle(IMessage message)
        {
            var data = message as RspBtSettlePveCastle;
            if (data.Status != 0)
            {

                GameUtils.ShowServerCode(RspGameMsg.RspBtSettlePveCastle, data.Status, ()=> {
                    GotoCastleMainUI();
                }, ()=> {
                    GotoCastleMainUI();
                });      
                return;
            }

            OpenBattleWinFailUI(data.Rewards, pveBattleWin == BattleUtils.GetBoolTrueValue(), ()=>
            {
                BattleController.Instance.GotoMainBattle(FunctionType.None, false, ()=>
                {
                    if (!DataCenter.ActivityCastleData.Open)
                    {
                        GameUtils.ShowActivityEndTipUI();
                        return;
                    }

                    ActivityController.Instance.OpenActCastleMainUI();
                    if (pveBattleWin == BattleUtils.GetBoolFalseValue()) return;

                    int curChallengeJoinCastleId = DataCenter.ActivityCastleData.curChallengeJoinCastleId;
                    bool isFull = DataCenter.ActivityCastleData.CheckCastleIsFull(curChallengeJoinCastleId);
                    if (isFull)
                    {
                        var cfg = ConfigCenter.ActivityCastleFightCfgColl.GetDataById(curChallengeJoinCastleId);
                        string castleName = ConfigCenter.GetGlobalString(cfg?.CastleName);
                        string content = "";//ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCastleFightText12, castleName);
                        var tipsData = new CommonTipsPopUI.TipsData()
                        {
                            Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
                            Content = content,
                            OkCall = () =>
                            {
                                if (ActivityController.Instance.CheckCastleCanHaveTicket(true))
                                {
                                    ActivityController.Instance.OpenActCastleMatchPVPUI(curChallengeJoinCastleId);
                                }
                            },
                        };
                        CommonPopUIController.Instance.OpenTips(tipsData);
                    }
                    else
                    {
                        ActivityController.Instance.SendJoinCastle(DataCenter.ActivityCastleData.ActId, curChallengeJoinCastleId);
                    }
                });
            });
        }

        private void GotoCastleMainUI()
        { 
            BattleController.Instance.GotoMainBattle(FunctionType.None, false, () =>
            {
                if (!DataCenter.ActivityCastleData.Open)
                {
                    GameUtils.ShowActivityEndTipUI();
                    return;
                }

                ActivityController.Instance.OpenActCastleMainUI();
            });
        }
        
        // pvp服务器结算消息
        private void HandleRspBtSettlePvpCastle(IMessage message)
        {
            var data = message as RspBtSettlePvpCastle;
            if (data.Status != 0 && data.Status != (int)ActCastleJoinServerCode.Guard)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspBtSettlePvpCastle, data.Status, () =>
                {
                    GotoCastleMainUI();
                }, () =>
                {
                    GotoCastleMainUI();
                });
                return;
            }

            OpenBattleWinFailUI(data.Rewards, pvpBattleWin == BattleUtils.GetBoolTrueValue(), () =>
            {
                BattleController.Instance.GotoMainBattle(FunctionType.None, false, () =>
                {
                    if (!DataCenter.ActivityCastleData.Open)
                    {
                        GameUtils.ShowActivityEndTipUI();
                        return;
                    }

                    // 打开古堡主界面
                    ActivityController.Instance.OpenActCastleMainUI();
                    if (pvpBattleWin == BattleUtils.GetBoolFalseValue()) return;

                    int curChallengeJoinCastleId = DataCenter.ActivityCastleData.curChallengeJoinCastleId;
                    if (data.Status == (int)ActCastleJoinServerCode.Guard)
                    {
                        var cfg = ConfigCenter.ActivityCastleFightCfgColl.GetDataById(curChallengeJoinCastleId);
                        string castleName = ConfigCenter.GetGlobalString(cfg?.CastleName);
                        string content = "";//ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCastleFightText12, castleName);
                        var tipsData = new CommonTipsPopUI.TipsData()
                        {
                            Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
                            Content = content,
                            OkCall = () =>
                            {
                                if (ActivityController.Instance.CheckCastleCanHaveTicket(true))
                                {
                                    ActivityController.Instance.OpenActCastleMatchPVPUI(curChallengeJoinCastleId);
                                }
                            },
                        };
                        CommonPopUIController.Instance.OpenTips(tipsData);
                    }
                });
            });
        }

        private void HandleRspSyncScoreCastle(IMessage message)
        {
            var data = message as RspSyncScoreCastle;
            if (data.Status != 0)
            {
                //GameUtils.ShowServerCode(RspGameMsg.RspSyncScoreCastle, data.Status);
                //return;
            }
        }

        private void HandleRspLookRankCastle(IMessage message)
        {
            var data = message as RspLookRankCastle;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspLookRankCastle, data.Status);
                return;
            }
        }

        private void HandleRspJoinCastle(IMessage message)
        {
            var data = message as RspJoinCastle;
            if (data.Status != 0)
            {
                if (data.Status != (int)ActCastleJoinServerCode.Guard && data.Status != (int)ActCastleJoinServerCode.Match)
                    GameUtils.ShowServerCode(RspGameMsg.RspJoinCastle, data.Status);
                return;
            }
        }

        private void HandleRspInitMonsterCastle(IMessage message)
        {
            var data = message as RspInitMonsterCastle;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspInitMonsterCastle, data.Status);
                return;
            }
            //todo 古堡守卫战斗（pve）
        }

        private void HandleRspFirstJoinCastle(IMessage message)
        {
            var data = message as RspFirstJoinCastle;
            if (data.Status == 0)
            {
                ManagerCenter.UiMgr.OpenUI<ActivityCastleMainUI>(ActCastleMainUI, curOpenCaslteType);
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspFirstJoinCastle, data.Status);
            }
        }

        private void HandleRspCastlePassReward(IMessage message)
        {
            var data = message as RspCastlePassReward;
            if (data.Status == 0)
            {
                GameUtils.ShowServerRewards(data.Rewards);
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspCastlePassReward, data.Status);
            }
        }
    }
}