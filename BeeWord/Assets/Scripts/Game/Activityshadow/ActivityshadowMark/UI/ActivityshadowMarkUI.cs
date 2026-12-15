using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ActivityshadowMarkUI : ActivityshadowMarkUIBase
    {
        public override bool FullScreen => false;

        public ActivityshadowMarkObj upObj;
        public ActivityshadowMarkObj downObj;

        private MarkEntity newMarkEntity;
        private ActivityShadowDataHub data => DataCenter.ActivityShadowData;

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnMarkBtn()
        {
            ActivityShadowController.Instance.SendFlagShadow(DataCenter.ActivityShadowData.ActId);
        }

        public override void Refresh()
        {
            newMarkEntity = uiParams[0] as MarkEntity;
            RefreshLanguage();
            RefreshObjs();
        }

        private void RefreshLanguage()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips60);
            // e_markTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips60);
            // e_desTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips62);
        }

        private void RefreshObjs()
        {
            upObj.RefreshContent(data.SelfMark, true);
            downObj.RefreshContent(newMarkEntity, false);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFlagShadow, HandleLookOneFlagInfoShadow);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFlagShadow, HandleLookOneFlagInfoShadow);
        }

        private void HandleLookOneFlagInfoShadow(IMessage message)
        {
            var data = message as RspFlagShadow;
            if (data.Status == 0)
            {
                CloseUI();
            }
        }
    }
}