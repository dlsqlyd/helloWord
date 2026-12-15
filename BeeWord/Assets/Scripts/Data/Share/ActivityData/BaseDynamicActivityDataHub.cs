using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;
using SP.Base;

namespace Slot.Data
{
    public class BaseDynamicActivityDataHub : BaseActivityDataHub
    {
        public override ActivityType ActType => ActivityType.None;

        protected int timeId;

        /// <summary>
        /// 更新活动数据，非本活动类型数据不处理
        /// </summary>
        protected void SetActivityData(MapField<int, ActInfo> infoMap)
        {
            if (!infoMap.TryGetValue((int)ActType, out var info))
            {
                return;
            }
            SetActivtyInfo(info);
        }

        protected void RemoveTimeSchedule()
        {
            if (timeId > 0)
            {
                RETime.Instance.UnSchedule(timeId);
                timeId = 0;
            }
        }

        private void ReduceTime()
        {
            RemoveTimeSchedule();

            timeId = RETime.Instance.CreateSchedule(() =>
            {
                Cd--;
                if (Cd < 0)
                {
                    Cd = 0;
                    RETime.Instance.UnSchedule(timeId);
                    OnActivityEnd();
                    DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
                    DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.ActivityEnd, ActId); // 活动结束
                }
            }, 1, true);
        }

        private void SetActivtyInfo(ActInfo info)
        {
            if (info == null)
            {
                Cd = 0;
                actState = ActState.ActClosed;
                //RELog.LogWarning("服务器活动数据为空，actType = " + ActType);
            }
            else
            {
                Cd = info.Cd;
                actState = info.ActState;
                int severActId = info.ActId;
                if (severActId > 0)
                {
                    ActId = severActId;
                    ActivityCfg = ConfigCenter.ActivityCfgColl.GetDataById(ActId);
                }

                if (Cd > 0)
                {
                    Cd += cdOffset;
                    ReduceTime();
                }
            }
            OnDataChanged();
        }
    }
}