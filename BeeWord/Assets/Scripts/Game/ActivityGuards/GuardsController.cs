using SP.Framework;
using Qd.Proto;
using Slot.Data;
using Google.Protobuf;
using System.Collections.Generic;
using Google.Protobuf.Collections;
using Slot.Config;
using UnityEngine;
using System;
using BGame.Battle;
using SP.Base;

namespace Slot.Game
{
    public class GuardsController : BaseController<GuardsController>
    {
        public static string GuardsBattleUIPath = "prefabs/ui/activity/guards_battle_ui.prefab";
        public static string GuardsActivityUIPath = "prefabs/ui/activity/activity_guards_ui.prefab";

        private bool openActUI; // 是否打开活动界面
        private bool isBattleActivityEnd;
        private JInt battleIsWin; // 战斗是否胜利
        private bool isClickBattle = false;

        public override void InitController()
        {
            openActUI = false;
        }

        /// <summary>
        /// 打开排行榜弹窗
        /// </summary>
        /// <param name="subTyp">1：奖励页签</param>
        public void OpenActivityGuardsUI()
        {
            if (!DataCenter.GuardData.Open) return;

            openActUI = true;
            SendReqSyncRankEnterPage();
        }

        public void SendReqDrawFirstPassReward(int levelId) //首通奖励
        {
            var data = new ReqDrawFirstPassReward();
            data.LevelId = levelId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawFirstPassReward, data);
        }

        public void SendReqDrawProcessReward(int levelId) //全服奖励
        {
            var data = new ReqDrawProcessReward();
            data.LevelId = levelId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawProcessReward, data);
        }

        public void SendReqSyncRankEnterPage() //同步信息
        {
            var data = new ReqSyncRankEnterPage();
            List<int> list = new List<int>();
            var startIdx = ConfigCenter.ActGruadsCfgColl.DataItems[0].Id;
            int endIdx = ConfigCenter.ActGruadsCfgColl.DataItems[ConfigCenter.ActGruadsCfgColl.Count - 1].Id;

            for (int i = startIdx; i <= endIdx; i++)
            {
                if (!DataCenter.GuardData.RankDic.TryGetValue(i, out List<NormalRankInfo> value)
                    || value.Count < 3)
                {
                    list.Add(i);
                }
            }
            data.LevelIds.Add(list);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncRankEnterPage, data);
        }

        public void SendReqSettleActGruads(int levelId, JInt isWin)
        {
            var data = new ReqSettleActGruads();
            data.LevelId = levelId;
            data.IsWin = isWin == BattleUtils.GetBoolTrueValue();
            data.Signature = ProgramHash.Hash($"levelId={levelId}&iswin={(isWin == BattleUtils.GetBoolTrueValue()).ToString().ToLower()}");
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSettleActGruads, data);
        }
        
        public void SendReqUseSkillActGruads(int skillId)
        {
            var data = new ReqUseSkillActGruads();
            data.SkillId = skillId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqUseSkillActGruads, data);
        }

        //public override void InitEventListener()
        //{
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFirstPassReward, HandleRspDrawFirstPassReward);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawProcessReward, HandleRspDrawProcessReward);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleActGruads, HandleRspSettleActGruads);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncRankEnterPage, HandleRspSyncRankEnterPage);
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        //    GameEvent.BattleContainer.AddListener<BattleMode, JInt>(BattleEventType.BattleEnd,OnBattleEnd);
        //    DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        //}

        //public override void RemoveEventListener()
        //{
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFirstPassReward, HandleRspDrawFirstPassReward);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawProcessReward, HandleRspDrawProcessReward);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleActGruads, HandleRspSettleActGruads);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncRankEnterPage, HandleRspSyncRankEnterPage);
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        //    GameEvent.BattleContainer.RemoveListener<BattleMode, JInt>(BattleEventType.BattleEnd,OnBattleEnd);
        //    DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        //}

        private void HandleRspDrawFirstPassReward(IMessage message)
        {
            var data = message as RspDrawFirstPassReward;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDrawFirstPassReward, data.Status);
                return;
            }
        }

        private void HandleRspDrawProcessReward(IMessage message)
        {
            var data = message as RspDrawProcessReward;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDrawProcessReward, data.Status);
                return;
            }
        }

        private void HandleRspSettleActGruads(IMessage message)
        {
           /* var data = message as RspSettleActGruads;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSettleActGruads, data.Status, ()=> {
                    BattleController.Instance.GotoMainBattle(FunctionType.Guards, false);
                }, ()=> {
                    BattleController.Instance.GotoMainBattle(FunctionType.Guards, false);
                });
                return;
            }

            if (battleIsWin == BattleUtils.GetBoolTrueValue())
            {
                GameUtils.ShowServerRewards(data.Rewards, () => {
                    BattleController.Instance.GotoMainBattle(FunctionType.Guards, false);
                }, strTitle: "win_img_title");
            }
            else
            {
                MainBossController.Instance.OpenBattleFailUI(false, FunctionType.Guards);
            }

            //SendReqSyncRankEnterPage();*/
        }

        private void HandleRspSyncRankEnterPage(IMessage message)
        {
            var data = message as RspSyncRankEnterPage;
            if (openActUI)
            {
                openActUI = false;

                if (data.Status != 0)
                {
                    GameUtils.ShowServerCode(RspGameMsg.RspSyncRankEnterPage, data.Status);
                    return;
                }

                ManagerCenter.UiMgr.OpenUI<ActivityGuardsUI>(GuardsActivityUIPath);
            }
        }

        private void HandleCrossDay()
        {
            if (DataCenter.GuardData.Open)
            {
                //DataCenter.GuardData.RevertChallengeTime();
                SendReqSyncRankEnterPage();
            }
        }


        public void StartGuardsChallenge()
        {
            if (isClickBattle)
                return;
        }

        private void OnBattleEnd(BattleMode battleMode, JInt isWin)
        {
          
        }

        private void HandleActivityEnd(int actId)
        {
            if (actId != DataCenter.GuardData.ActId) return;
            isBattleActivityEnd = true;
        }


    }
}