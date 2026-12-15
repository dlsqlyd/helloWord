using System;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine;
using BGame.Battle;
using BGame.Battle.Client;
using System.Collections.Generic;
using SP.Base;

namespace Slot.Game
{
    public class MainBossController : BaseController<MainBossController>
    {
        public string MainBossBattleUIPath => "prefabs/ui/main_boss/mainBoss_battle_ui.prefab";
        public string MainBossFailUIPath => "prefabs/ui/main_boss/mainBoss_fail_ui.prefab";
        public string MainBossChallengeUIPath => "prefabs/ui/main_boss/mainBoss_challenge_ui.prefab";
        public string MainBossRankUIPath => "prefabs/ui/main_boss/mainBoss_rank_ui.prefab";
        
        public bool IsTriggerBossWin;
        public bool IsTriggerBossFail;
        private bool isClickBattle = false;

        public override void InitController()
        {
            base.InitController();
            IsTriggerBossFail = false;
        }

        public void OpenBattleUI(Action<MainBossBattleUI> call)
        {
            ManagerCenter.UiMgr.OpenUI<MainBossBattleUI>(MainBossBattleUIPath, call);
        }

        public void OpenBattleFailUI(bool isWin, FunctionType functionType = FunctionType.None)
        {
            ManagerCenter.UiMgr.OpenUI<MainBossFailUI>(MainBossFailUIPath, isWin, functionType);
        }

        public void OpenChallengeUI(int chapterId)
        {
            ManagerCenter.UiMgr.OpenUI<MainBossChallengeUI>(MainBossChallengeUIPath, chapterId);
        }

        //public void OpenRankUI(RspMainLevelRank msg)
        //{
        //    ManagerCenter.UiMgr.OpenUI<MainBossRankUI>(MainBossRankUIPath, msg);
        //}

        public void StartMainBossChallenge(int chapterId)
        { 
           if (isClickBattle)
                return;
        }

        public void SendSettleMainLevel(int chapterId, JInt isWin)
        { 
            ReqSettleMainLevel req = new ReqSettleMainLevel();
            req.LevelId = chapterId;
            req.IsWin = isWin == BattleUtils.GetBoolTrueValue();
            req.Signature = ProgramHash.Hash($"levelId={chapterId}&iswin={(isWin == BattleUtils.GetBoolTrueValue()).ToString().ToLower()}");
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSettleMainLevel, req);
        }


        public void SendReqMainLevelRank()
        {
            //var data = new ReqMainLevelRank();
            //ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMainLevelRank, data);
        }


        public override void InitEventListener()
        {
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMainLevelRank, HandleRspMainLevelRank);
            GameEvent.BattleContainer.AddListener<BattleMode, JInt>(BattleEventType.BattleEnd,OnBattleEnd);
             GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleSettleMainLevel);
        }

        public override void RemoveEventListener()
        {
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMainLevelRank, HandleRspMainLevelRank);
            GameEvent.BattleContainer.RemoveListener<BattleMode, JInt>(BattleEventType.BattleEnd,OnBattleEnd);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleSettleMainLevel);

        }

        private void OnBattleEnd(BattleMode battleMode, JInt isWin)
        {
           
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

         private void HandleSettleMainLevel(IMessage message)
        {
            var data = message as RspSettleMainLevel;
            if (!data.IsWin)
            {
                //什么都不处理 服务器打点试用
                DataEvent.FossilTaskContainer.TriggerEvent(FossilEventType.DoTask, FossilTaskType.MainChapterBossChallengeTask, 1);
                return;
            }
        
            DataEvent.FossilTaskContainer.TriggerEvent(FossilEventType.DoTask, FossilTaskType.MainChapterBossChallengeTask, 1);
        }
    } 
}
