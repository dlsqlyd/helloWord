/*
 * 累充活动数据模块
 */

using System.Collections.Generic;
using Google.Protobuf;
using SP.Base;
using Slot.Config;
using Qd.Proto;
using SP.Framework;

namespace Slot.Data
{
    public class ActivityLuckyEggDataHub : BaseDynamicActivityDataHub
    {
        public override ActivityType ActType => ActivityType.LuckyEgg;
        public int CanRewardTimes { get; private set; } // 可用抽奖次数
        public bool IsTodayCharge { get; private set; } // 今日是否充值
        private List<int> gachaEggIds; // 敲过哪些蛋
        private Dictionary<int, int> gachaRewardIndex; // 抽过哪些奖励  k: reward index  v: gachaId


        private bool seen;

        //protected override void InitData()
        //{
        //    if (gachaRewardIndex == null) gachaRewardIndex = new Dictionary<int, int>();
        //    else gachaRewardIndex.Clear();

        //    if (gachaEggIds == null) gachaEggIds = new List<int>();
        //    else gachaEggIds.Clear();

        //}

        public override void HandleSync(RspSync syncData)
        {
            RemoveTimeSchedule();

            var activityData = syncData.ActivityMgr;
            if (activityData == null) return;
            SetActivityData(activityData.All);
            seen = false;
            DataCenter.AllActivityData.RegisterBaseActivityData(this);
        }

        private void SetData(ActGachaCalRecharge data)
        {
            gachaEggIds.Clear();
            gachaRewardIndex.Clear();
            IsTodayCharge = data.IdChargeToday;
            CanRewardTimes = data.CalTimes;
            gachaEggIds.AddRange(data.GachaEggIds);
            var dic = data.GachaIndex;
            foreach (var item in dic)
            {
                gachaRewardIndex.Add(item.Key, item.Value);
            }
            CheckRewardRedPoint();
        }

        public void Seen()
        {
            seen = true;
            CheckRewardRedPoint();
        }

        public bool IsRewardDraw(int idx)
        { 
            return gachaRewardIndex.ContainsKey(idx);
        }

        public bool IsClickEgg(int eggId)
        {
            return gachaEggIds.Contains(eggId);
        }

        private void CheckRewardRedPoint()
        {
            if (!Open)
            {
                return;
            }

            bool canReward = CanRewardTimes > 0 || (!IsTodayCharge && !seen); // 当天有剩余次数 或者  当天未充值玩家并且没有查看过活动的需要红点提示
            if (canReward)
            {
            }
            else
            {
            }
        }

        //protected override void InitEventListener()
        //{
        //    DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleRspSettleMainLevel);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncCalRecharge, HandleRspSyncCalRecharge);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGachaCalRecharge, HandleRspGachaCalRecharge);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleRspSettleMainLevel);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncCalRecharge, HandleRspSyncCalRecharge);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGachaCalRecharge, HandleRspGachaCalRecharge);
        //}

        private void HandleCrossDay()
        {
            IsTodayCharge = false;
        }

        private void HandleRspSettleMainLevel(IMessage message)
        {
            var rsp = message as RspSettleMainLevel;
            if (!rsp.IsWin)
            {
                //什么都不处理 服务器打点试用
                return;
            }
            if (rsp?.Status != 0)
                return;

            CheckRewardRedPoint();
        }

        private void HandleRspSyncActivity(IMessage message)
        {
            var data = message as RspSyncActivity;
            if (data.Status != 0) return;
            SetActivityData(data.All);
        }

        private void HandleRspSyncCalRecharge(IMessage message)
        {
            var data = message as RspSyncCalRecharge;
            if (data.Status != 0) return;
            SetData(data.Data);
        }

        private void HandleRspGachaCalRecharge(IMessage message)
        {
            var data = message as RspGachaCalRecharge;
            if (data.Status != 0) return;
            DataUtils.AddReward(data.Rewards);
            SetData(data.Data);
        }
    }
}