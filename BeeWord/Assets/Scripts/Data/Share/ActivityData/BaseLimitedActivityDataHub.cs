using Google.Protobuf.Collections;
using Slot.Config;
using Qd.Proto;
using SP.Base;

namespace Slot.Data
{
    public class BaseLimitedActivityDataHub : BaseActivityDataHub
    {
        public override ActivityType ActType => ActivityType.None;

        protected int timeId;

        /// <summary>
        /// 初始化活动数据，只有在进游戏sync消息里面执行
        /// </summary>
        /// <param name="infoMap"></param>
        protected void InitActivityData(int cd)
        {
            if (cd <= 0)
            {
                ResetData();
            }
            else
            {
                Cd = cd;
                actState = ActState.ActStarted;
                ActivityCfg = ConfigCenter.ActivityCfgColl.GetDataById(ActId);
                Cd += cdOffset;
                ReduceTime();
            }
            OnDataChanged();
            OnActivityStateChanged();
        }

        protected virtual void OnActivityStateChanged()
        {
        }

        protected void RemoveTimeSchedule()
        {
            if (timeId > 0)
            {
                RETime.Instance.UnSchedule(timeId);
                timeId = 0;
            }
        }

        protected void ForceCloseActivity()
        {
            RemoveTimeSchedule();
            ResetData();
            OnActivityEnd();
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.ActivityEnd, ActId);
        }

        private void ReduceTime()
        {
            RemoveTimeSchedule();

            timeId = RETime.Instance.CreateSchedule(() =>
            {
                Cd--;
                if (Cd < 0)
                {
                    RETime.Instance.UnSchedule(timeId);
                    ResetData();
                    OnActivityEnd();
                    DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
                    DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.ActivityEnd, ActId);
                }
            }, 1, true);
        }

        private void ResetData()
        {
            Cd = 0;
            actState = ActState.ActClosed;
        }
    }
}