using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;

namespace Slot.Data
{
    public class ActivitySevenLoginDataHub : BaseData
    {
        private LoginGiftMgr loginGiftMgr; 
        public int DayNow => loginGiftMgr.DayNow;
        private MapField<int, long> DrawGift;
        public override void HandleSync(RspSync syncData)
        {
            loginGiftMgr = syncData.LoginGiftMgr;
            DrawGift = loginGiftMgr.DrawGift;
            CheckRed();
        }

        protected override void InitEventListener()
        { 
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawLoginGift, HandleDrawLoginGift);
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
        }

        protected override void RemoveEventListener()
        { 
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawLoginGift, HandleDrawLoginGift);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
        }

        private void HandleCrossDay()
        {
            loginGiftMgr.DayNow += 1;
            CheckRed();
        }

        private void HandleDrawLoginGift(IMessage message)
        {
            RspDrawLoginGift rspDraw = message as RspDrawLoginGift;
            if (rspDraw.Status != 0)
            {
                return;
            }
            long time = DataUtils.GetClientUTCTime();
            loginGiftMgr.DrawGift.Add(rspDraw.GiftId, time);
            DataUtils.AddReward(rspDraw.Rewards);
            CheckRed();
            DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DrawLoginGift, rspDraw.GiftId);
        }

        public bool CheckSevenLoginGetAll()
        {
            int maxDay = ConfigCenter.ActNoviceLoginCfgColl.DataItems[ConfigCenter.ActNoviceLoginCfgColl.DataItems.Count - 1].Id;
            //最后一天已经领取
            if (loginGiftMgr.DrawGift.ContainsKey(maxDay))
                return true;
            return false;
        }

        private void CheckRed()
        {
            bool getAll = CheckSevenLoginGetAll();
            if (getAll)
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActivitySevenLoginCanReceive);
                return;
            }

            var isRed = false;
            for (int i = loginGiftMgr.DayNow; i > 0; i--)
            {
                bool isGet = IsGetReward(i);
                if (!isGet)
                {
                    isRed = true;
                    break;
                }
            }
            if(isRed)
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.ActivitySevenLoginCanReceive);
            else
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.ActivitySevenLoginCanReceive);
        }

        //已经领取的
        public bool IsGetReward(int day)
        {
            return loginGiftMgr.DrawGift.ContainsKey(day);
        }

        //能领取的
        public bool CanGetReward(int day)
        {
            return day <= loginGiftMgr.DayNow;
        }
    }
}