using Qd.Proto;
using Google.Protobuf;
using UnityEngine;
using SP.Base;
using SP.Framework;

namespace Slot.Data
{
    public class DayTimeDataHub : BaseData
    {
        public const int HourSeconds = 3600;
        public readonly int DayTotalSeconds = 86400;
        public int crossDayRefreshCd { get; private set; }
        public int crossWeekRefreshCd { get; private set; }
        public int nextMonthCdBySelf { get; private set; } // 相对创建账号的下个月cd

        private int sId;
        private bool isSync;

        protected override void InitData()
        {
        }

        protected override void ClearData()
        {
            if (sId > 0)
            {
                RETime.Instance.UnSchedule(sId);
                sId = 0;
            }
        }

        public override void HandleSync(RspSync sync)
        {
            HangleSyncTime(sync.RoleMgr.ExtStatus);
        }

        private void SendSyncTime()
        {
            if (isSync)
                return;
            isSync = true;
            var data = new ReqExtStatus();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqExtStatus, data);
        }

        public void HangleSyncTime(ExtStatus extStatus)
        {
            isSync = false;
            crossDayRefreshCd = Mathf.FloorToInt((float)extStatus.NextDayCd / 1000) + 5; //前端都延时5秒 
            crossWeekRefreshCd = Mathf.FloorToInt((float)extStatus.NextWeekCd / 1000) + 5;
            nextMonthCdBySelf = Mathf.FloorToInt((float)extStatus.NextMonthCdBySelf / 1000) + 5;
            CreateCdSchedule();
        }

        private void CreateCdSchedule()
        {
            if (sId > 0)
            {
                RETime.Instance.UnSchedule(sId);
                sId = 0;
            }

            sId = RETime.Instance.CreateSchedule(() =>
            {
                crossDayRefreshCd -= 1;
                crossWeekRefreshCd -= 1;
                nextMonthCdBySelf -= 1;

                crossDayRefreshCd = Mathf.Clamp(crossDayRefreshCd, 0, crossDayRefreshCd);
                crossWeekRefreshCd = Mathf.Clamp(crossWeekRefreshCd, 0, crossWeekRefreshCd);
                nextMonthCdBySelf = Mathf.Clamp(nextMonthCdBySelf, 0, nextMonthCdBySelf);

                DataEvent.TimeContainer.TriggerEvent(TimeEventType.Tick);
                if (crossDayRefreshCd == 0)
                {
                    SendSyncTime();
                    DataEvent.TimeContainer.TriggerEvent(TimeEventType.CrossDay);
                }

                if (crossWeekRefreshCd == 0 && crossDayRefreshCd == 0)
                {
                    SendSyncTime();
                    DataEvent.TimeContainer.TriggerEvent(TimeEventType.CrossWeek);
                }

                if (nextMonthCdBySelf == 0 && crossWeekRefreshCd == 0 && crossDayRefreshCd == 0)
                {
                    SendSyncTime();
                    DataEvent.TimeContainer.TriggerEvent(TimeEventType.CrossMonth);
                }
            }, 1f, true);
        }

        protected override void InitEventListener()
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspExtStatus, HandleRspExtStatus);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspExtStatus, HandleRspExtStatus);
        }

        private void HandleRspExtStatus(IMessage message)
        {
            var data = message as RspExtStatus;
            if (data.Status != 0)
            {
                return;
            }

            HangleSyncTime(data.ExtStatus);
        }
    }
}