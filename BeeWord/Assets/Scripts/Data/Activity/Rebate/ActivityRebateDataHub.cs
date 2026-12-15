/*
 * 超级返利活动数据模块
 */
using System;
using System.Collections.Generic;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Slot.Config;
using Qd.Proto;
using SP.Base;
using SP.Framework;


namespace Slot.Data
{
    public class ActivityRebateDataHub : BaseDynamicActivityDataHub
    {
        public override ActivityType ActType => ActivityType.Rebate;
        public int Rebate_Sign_Score => 100;//签获得多少积分
        public bool IsSign { get; private set; }//今日是否已经签到
        public long ShopScore { get; private set; } //商店解锁分数

        //登录成功后
        public override void HandleSync(RspSync syncData)
        {
            RemoveTimeSchedule();

            var activityData = syncData.ActivityMgr;
            if (activityData == null) return;

            SetActivityData(activityData.All);

            DataCenter.AllActivityData.RegisterBaseActivityData(this);
        }

        protected override void OnActivityEnd()
        {
            DataCenter.BagData.RemoveItem(ItemConst.ActRebateScore);
            CheckSignRedPoint();
        }

        private void SetMainData(ActSuperRetMgr data)
        {
            IsSign = data.IsCheck;
            ShopScore = data.MaxScore;
            CheckSignRedPoint();
        }

        private void CheckSignRedPoint()
        {
            if (!Open)
            {
                return;
            }
            if (!IsSign)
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

        //    DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActSuperRet, HandleRspSyncActSuperRet);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspCheckActSuperRet, HandleRspCheckActSuperRet);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleRspSettleMainLevel);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);

        //    DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActSuperRet, HandleRspSyncActSuperRet);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspCheckActSuperRet, HandleRspCheckActSuperRet);
        //}

        private void HandleCrossDay()
        {
            IsSign = false;
            CheckSignRedPoint();
        }
        private void HandleItemNumChange(int itemId)
        {
            if (itemId == ItemConst.ActRebateScore)
            {
                var data = new ReqSyncActSuperRet();
                data.ActId = DataCenter.ActivityRebateData.ActId;
                ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSyncActSuperRet, data);
            }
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
            CheckSignRedPoint();
        }

        private void HandleRspSyncActivity(IMessage message)
        {
            var data = message as RspSyncActivity;
            if (data.Status != 0)
            {
                return;
            }
            SetActivityData(data.All);
        }

        //活动同步
        private void HandleRspSyncActSuperRet(IMessage message)
        {
            var data = message as RspSyncActSuperRet;
            if (data.Status != 0)
            {
                return;
            }
            SetMainData(data.Data);
        }

        //签到
        private void HandleRspCheckActSuperRet(IMessage message)
        {
            var data = message as RspCheckActSuperRet;
            if (data.Status != 0)
            {
                return;
            }
            var rewards = new Rewards();
            rewards.Items.Add(ItemConst.ActRebateScore, Rebate_Sign_Score);
            DataUtils.AddReward(rewards);
            SetMainData(data.Data);
        }
    }
}