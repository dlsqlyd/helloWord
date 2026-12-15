using System.Collections.Generic;
using BGame.Battle;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Base;
using SP.Framework;
using UnityEngine.Scripting;
using UnityEngine;


namespace Slot.Game
{
    public class InvasionController : BaseController<InvasionController>
    {
        [Preserve]
        public InvasionController() { }
        public const string InvasionRankPath = "prefabs/ui/invasion/invasion_rank_ui.prefab";

        public bool IsInvasionBtnEnabled { get; private set; }
        private JLong totalDamage;
        private Dictionary<int, int> rewardDic = new Dictionary<int, int>();
        private bool isClickBattle = false;
        private bool isCrossDay;

        /// <summary>
        /// 打开排行榜弹窗
        /// </summary>
        /// <param name="subTyp">1：奖励页签</param>
        public void OpenInvasionRankUI(int subTyp = 0, RspActInvasionRank rankData = null)
        {
            ManagerCenter.UiMgr.OpenUI<InvasionRankUI>(InvasionRankPath, subTyp, rankData);
        }

        public void CloseAllUI()
        {
            ManagerCenter.UiMgr.CloseUI(InvasionRankPath);
        }

        public void SendInvasionSync()
        {
            var data = new ReqActInvasionSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqActInvasionSync, data);
        }

        // 恶魔入侵战斗
        public void SendInvasionBattle(bool isSweep, long bossDmg = 0)
        {
            //Debug.LogError("=======SendInvasionBattle bossDmg = " + bossDmg);
            if (bossDmg <= 0) bossDmg = 1; // 伤害值至少为1
            var data = new ReqActInvasionBattle();
            data.BossDmg = bossDmg;
            data.DailyRefreshAt = DataCenter.InvasionData.DailyRefreshAt;
            data.IsQuickBt = isSweep;
            data.Signature = ProgramHash.Hash($"bossDmg={bossDmg}&iswin={data.IsWin.ToString().ToLower()}");
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqActInvasionBattle, data);
        }

        public void SendInvasionBattle()
        {
            SendInvasionBattle(false, totalDamage);
        }


        public void SendInvasionRank()
        {
            var data = new ReqActInvasionRank();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqActInvasionRank, data);
        }

        // 恶魔入侵看广告
        public void SendLookAdvInvasion()
        {
            var data = new ReqLookAdvInvasion();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqLookAdvInvasion, data);
        }

        // 领取排名奖励
        public void SendDrawRankInvasion()
        {
            var data = new ReqDrawRankInvasion();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDrawRankInvasion, data);
        }

        public void EnableInvasionBtnChallenge()
        {
            IsInvasionBtnEnabled = true;
        }

        private void DisableInvasionBtnChallenge()
        {
            IsInvasionBtnEnabled = false;
            RETime.Instance.CreateSchedule(() =>
            {
                EnableInvasionBtnChallenge();
            }, 3);
        }

        //public override void InitEventListener()
        //{
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActInvasionBattle, HandleRspActInvasionBattle);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActInvasionRank, HandleRspActInvasionRank);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActInvasionSync, HandleRspActInvasionSync);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookAdvInvasion, HandleRspLookAdvInvasion);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawRankInvasion, HandleRspDrawRankInvasion);
        //    GameEvent.BattleContainer.AddListener<BattleMode, JInt>(BattleEventType.BattleEnd,OnBattleEnd);
        //    GameEvent.BattleContainer.AddListener<int, long, HURT_TYPE, int>(BattleEventType.DamageHurt,OnDamageHurt);
        //}

        //public override void RemoveEventListener()
        //{
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActInvasionBattle, HandleRspActInvasionBattle);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActInvasionRank, HandleRspActInvasionRank);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActInvasionSync, HandleRspActInvasionSync);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookAdvInvasion, HandleRspLookAdvInvasion);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawRankInvasion, HandleRspDrawRankInvasion);
        //    GameEvent.BattleContainer.RemoveListener<BattleMode, JInt>(BattleEventType.BattleEnd,OnBattleEnd);
        //    GameEvent.BattleContainer.RemoveListener<int, long, HURT_TYPE, int>(BattleEventType.DamageHurt,OnDamageHurt);
        //}

        
        private void OnDamageHurt(int entityId, long hp, HURT_TYPE hurtType, int extraNum)
        {
           
        }

        private void DropReward(int entityId, int num)
        {
            RewardData reward = new RewardData(RewardType.Item, ItemConst.InvasionBox, num);
            List<RewardData> list = new List<RewardData>();
            list.Add(reward);
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.MonsterDrop, list, entityId);
        }

        private void OnBattleEnd(BattleMode battleMode, JInt isWin)
        {
           

        }

        private void HandleCrossDay()
        {
            isCrossDay = true;
            SendInvasionSync();
        }

        private void HandleRspActInvasionBattle(IMessage message)
        {
         /*   var data = message as RspActInvasionBattle;
            if (data.Status != 0)
            {
                if (data.IsQuickBt)
                {
                     GameUtils.ShowServerCode(RspGameMsg.RspActInvasionBattle, data.Status);
                }
                else
                {
                    GameUtils.ShowServerCode(RspGameMsg.RspActInvasionBattle, data.Status, ()=> {
                        BattleController.Instance.GotoMainBattle(FunctionType.BossBattle);
                    }, ()=> {
                        BattleController.Instance.GotoMainBattle(FunctionType.BossBattle);
                    });
                }
                return;
            }

            if (data.IsQuickBt)
            {
                GameUtils.ShowServerRewards(data.Rewards);
            }
            else
            {
                DataCenter.InvasionData.SeCurDamage(totalDamage);
                GameUtils.ShowServerRewards(data.Rewards, () => {
                    DataCenter.InvasionData.SetHighDamage(totalDamage);
                    BattleController.Instance.GotoMainBattle(FunctionType.BossBattle);
                }, false, true);
            }

            // DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.InvasionChallengeTimesTask, 1);
            DataEvent.ActivityAgencyTaskContainer.TriggerEvent(ActivityAgencyEventType.DoTask, ActivityAgencyTaskType.InvasionChallengeTimesTask, 1);
            DataEvent.FossilTaskContainer.TriggerEvent(FossilEventType.DoTask, FossilTaskType.InvasionChallengeTask, 1);*/
        }

        private void HandleRspActInvasionRank(IMessage message)
        {
            var data = message as RspActInvasionRank;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspActInvasionRank, data.Status);
                return;
            }
        }

        private void HandleRspActInvasionSync(IMessage message)
        {
            var data = message as RspActInvasionSync;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspActInvasionSync, data.Status);
                return;
            }
        }

        private void HandleRspLookAdvInvasion(IMessage message)
        {
            var data = message as RspLookAdvInvasion;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspLookAdvInvasion, data.Status);
                return;
            }
        }


        private void HandleRspDrawRankInvasion(IMessage message)
        {
            var data = message as RspDrawRankInvasion;
            if (data.Status == 0)
            {
                GameUtils.ShowServerRewards(data.Rewards);
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDrawRankInvasion, data.Status);
            }
        }


        public void StartInvasionChallenge()
        {
            if (isClickBattle)
                return;
        }

    }
}