#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using SP.Framework;
using TMPro;
using UnityEngine;

namespace Slot.Game
{
    public class MainActivityShadowObj : UIObject
    {
        // 会投放装备
        public UIClickEvent btn;
        public TextMeshProUGUI title;
        public TextMeshProUGUI time;

        public override void Init()
        {
            base.Init();
            btn.AddClickListener(OnClickBtn);
        }

        private void OnClickBtn()
        {
            ActivityShadowController.Instance.SendSyncShadow(DataCenter.ActivityShadowData.ActId, true);
        }

        public override void Refresh()
        {
            // title.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips1);

            RefreshTime();
        }

        public void RefreshTime()
        {
            if (!gameObject.activeSelf)
                return;
            var data = DataCenter.ActivityShadowData;
            if (data.AllowExplore)
            {
                time.text = $"<color=green>{GameUtils.FormatTime(data.ExploreCd)}</color>";
            }
            else
            {
                time.text = $"<color=white>{GameUtils.FormatTime(data.ExploreCd)}</color>";
            }
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTime);
            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
            DataEvent.AllActivityContainer.AddListener(AllActivityEventType.Refresh, HandleRefresh);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncShadow, HandleSyncShadow);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTime);
            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
            DataEvent.AllActivityContainer.RemoveListener(AllActivityEventType.Refresh, HandleRefresh);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncShadow, HandleSyncShadow);
        }

        private void HandleActivityEnd(int actId)
        {
            if (actId == DataCenter.ActivityShadowData.ActId)
            {
                Refresh();
            }
        }

        private void HandleSyncShadow(IMessage message)
        {
            var data = message as RspSyncShadow;
            if (data.Status == 0)
            {
                Refresh();
            }
        }

        private void HandleRefresh()
        {
            Refresh();
        }
    }
}
#endif  // [disabled]
