using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using SP.Base;
using UnityEngine;

namespace Slot.Data
{
    public class HangUpDataHub : BaseData
    {
        /// <summary>
        /// 最大挂机时常（秒）
        /// </summary>
        public int MaxHangUpTime
        {
            get
            {
                // int maxTime = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WaveRewardTime).Value;
                // if (DataCenter.MonthCardData.AdNormalCardIsBuy)
                // {
                //     maxTime += ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.month_contract_privilege1).Value;
                // }
                // return maxTime;
                return 0;
            }
        }

        /// <summary>
        /// 挂机结算间隔（秒）
        /// </summary>
        public int HangUpSettleTime = 1;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WaveRewardTime4).Value;

        /// <summary>
        /// 挂机奖励结算道具[17]
        /// </summary>
        public List<int> HangUpRewardId = null;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.hang_up_reward_item).ValueList;

        /// <summary>
        /// 挂机奖励结算道具数量[1]
        /// </summary>
        public List<int> HangUpRewardNum = null;//ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.hang_up_reward_num).ValueList;


        public long StartRestAt { get; private set; } // 开始休息时间
        public long StopRestAt { get; private set; } // 结束休息时间
        public long RewardTotalTime { get; private set; } // 可以领取奖励时间
        public int CurTurnTime { get; private set; } // 当前轮次计时
        private bool canHangUp; // 是否处于挂机

        private long lastClientTime; // 上一次客户端时间戳

        protected override void InitData()
        {
            canHangUp = false;
        }

        public override void HandleSync(RspSync syncData)
        {
            base.HandleSync(syncData);
            var mainLevelMgr = syncData.MainLevelMgr;
            //StartRestAt = mainLevelMgr.StartRestAt;
            //StopRestAt = mainLevelMgr.StopRestAt;
            //RewardTotalTime = mainLevelMgr.RewardTotalAt;
            canHangUp = false;
            lastClientTime = DataUtils.GetClientUTCTime();
            //RELog.LogWarning($"【挂机】HandleSync ===>>>>  可领奖时间时长:{RewardTotalTime}  StartRestAt: {StartRestAt}  StopRestAt: {StopRestAt}  BattleState:{mainLevelMgr.BattleState}");
        }

        // 是否达到挂机上限
        public bool IsArrivedLimitTime()
        {
            return RewardTotalTime >= MaxHangUpTime;
        }

        // 可获得奖励数量
        public int GetCanRewardNum()
        {
            long num = RewardTotalTime / HangUpSettleTime;
            bool activeDoubleBenifit = DataCenter.MonthCardData.AdNormalCardIsBuy;
            if (activeDoubleBenifit) num *= 2;
            return (int)num;
        }

        public int GetTurnRemainTime()
        {
            long time = RewardTotalTime % HangUpSettleTime;
            return (int)time;
        }

        public bool IsShowHangUp()
        {
            return canHangUp;
        }

        protected override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTick);
            // DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPreviewRewardMainLevel,
            //     HandleRspPreviewRewardMainLevel);
            // DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawRewardMainLevel,
            //     HandleRspDrawRewardMainLevel);
            //DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMainLevelSwitchState, HandleRspMainLevelSwitchState);
            //DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMainLevelHangUpReward, HandleRspMainLevelHangUpReward);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTick);
            // DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPreviewRewardMainLevel,
            //     HandleRspPreviewRewardMainLevel);
            // DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawRewardMainLevel,
            //     HandleRspDrawRewardMainLevel);
            //DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMainLevelSwitchState, HandleRspMainLevelSwitchState);
            //DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMainLevelHangUpReward, HandleRspMainLevelHangUpReward);
        }

        private void HandleRspPreviewRewardMainLevel(IMessage message)
        {
            // var data = message as RspPreviewRewardMainLevel;
            // if (data.Status != 0) return;
            // if (data.PreReward.Count > 0)
            // {
            //     DataCenter.RedPointData.AddTriggerId(RPTrigerId.HangupCanReceive);
            // }
            // else
            // {
            //     DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.HangupCanReceive);
            // }
        }
        private void HandleRspDrawRewardMainLevel(IMessage message)
        {
            // var data = message as RspDrawRewardMainLevel;
            // if (data.Status != 0) return;
            // DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.HangupCanReceive);
        }

        public long GetHangupTime()
        {
            long lastSettleAt = DataCenter.AdventureData.LastSettleAt;
            long clientTime = DataUtils.GetClientUTCTime();

            clientTime -= 1; // 延迟1秒同步,防止拉不下来数据
            long curRewardTime = clientTime - lastSettleAt / 1000;
            if (curRewardTime < 0) curRewardTime = 0;
            if (lastSettleAt <= 0) curRewardTime = 0;
            return curRewardTime;
        }

        private void HandleTick()
        {
            // if (!canHangUp) return;
            //
            // if (RewardTotalTime >= MaxHangUpTime) return; // 已经达到时间上限
            //
            // if (CurTurnTime >= HangUpSettleTime)
            // {
            //     CurTurnTime = 0;
            // }
            //
            // long curClientTime = DataUtils.GetClientUTCTime();
            // int offset = (int)(curClientTime - lastClientTime);
            // lastClientTime = curClientTime;
            // if (offset > 0)
            // {
            //     CurTurnTime += offset;
            //     RewardTotalTime += offset;
            // }
            
        }

        //private void HandleRspMainLevelSwitchState(IMessage message)
        //{
        //    var data = message as RspMainLevelSwitchState;
        //    if (data.Status != 0) return;
        //    canHangUp = data.State == 0;

        //    if (data.State == 0)
        //    {
        //        CurTurnTime = 0;
        //        lastClientTime = DataUtils.GetClientUTCTime();
        //    }
        //    StartRestAt = data.StartRestAt;
        //    StopRestAt = data.StopRestAt;
        //    RewardTotalTime = data.RewardTotalAt;
        //    RELog.LogWarning($"【挂机】RspMainLevelSwitchState ===>>>>  可领奖时间时长:{RewardTotalTime}  StartRestAt: {StartRestAt}  StopRestAt: {StopRestAt}  BattleState:{data.BattleState}");
        //}

        //private void HandleRspMainLevelHangUpReward(IMessage message)
        //{
        //    var data = message as RspMainLevelHangUpReward;
        //    if (data.Status != 0) return;
        //    DataUtils.AddReward(data.Rewards);
        //    StartRestAt = data.StartRestAt;
        //    StopRestAt = data.StopRestAt;
        //    RewardTotalTime = data.RewardTotalAt;
        //    CurTurnTime = 0;
        //    lastClientTime = DataUtils.GetClientUTCTime();
        //    RELog.LogWarning($"【挂机】RspMainLevelHangUpReward ===>>>>  可领奖时间时长:{RewardTotalTime}  StartRestAt: {StartRestAt}  StopRestAt: {StopRestAt}    BattleState:{data.BattleState}");
        //}
    }
}