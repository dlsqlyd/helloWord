using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using SP.Base;
using SP.Framework;
using UnityEngine;

namespace Slot.Game
{
    public class ActivityshadowMainUIExploreObj : ActivityshadowMainUIExploreObjBase
    {
        private ActivityShadowDataHub data => DataCenter.ActivityShadowData;

        protected override void OnExploreBtn()
        {
            if (DataCenter.BagData.GetItemNum(ItemConst.ShadowStaminaID) < ConfigCenter.ActivityShadowMapCfgColl.GetDataById(data.Floor).ExploreCost)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips70 ));
                return;
            }
            ActivityShadowController.Instance.SendNextEventShadow(data.ActId);
        }

        public void RefreshContent(bool playAnim)
        {
            if (data.Floor <= 0)
                return;
            e_exploreBottomGo.SetActive(true);
            var cfg = ConfigCenter.ActivityShadowMapCfgColl.GetDataById(data.Floor);
            if (cfg == null)
                Debug.LogWarning("== RefreshContent ActivityShadowMapCfg is null  floor = " + data.Floor);
            // e_exploreBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips7);
            e_exploreNumTxt.text = cfg.ExploreCost.ToString();
        }



        public override void InitEventListener()
        {
            // DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTime);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspNextEventShadow, HandleNextEventShadow);
        }

        public override void RemoveEventListener()
        {
            // DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTime);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspNextEventShadow, HandleNextEventShadow);
        }

        private void HandleNextEventShadow(IMessage iMessage)
        {
            var data = iMessage as RspNextEventShadow;
            if (data.Status == 0)
            {
                e_exploreBottomGo.SetActive(false);
            }
        }
    }
}