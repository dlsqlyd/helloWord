using System.Collections.Generic;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using Slot.Data;

namespace Slot.Game
{
    public class ActivityshadowEventBoxUI : ActivityshadowEventBoxUIBase
    {
        public override bool FullScreen => false;

        public List<ActivityshadowEventBoxObj> boxObjs;

        private IReadOnlyList<ActivityShadowEventBoxCfg> cfgs;

        private ActivityShadowDataHub dataHub => DataCenter.ActivityShadowData;

        public override void Init()
        {
            base.Init();
            cfgs = ConfigCenter.ActivityShadowEventBoxCfgColl.DataItems;
            int boxCount = boxObjs.Count;
            for (int i = 0; i < cfgs.Count; i++)
            {
                if (i < boxCount)
                {
                    boxObjs[i].SetBaseUI(this);
                    boxObjs[i].InitData(cfgs[i], i);
                }
            }
        }

        public override void Refresh()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips17);
            // e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips20);
        }

        private void RefreshBoxObjs()
        {
            for (int i = 0; i < boxObjs.Count; i++)
            {
                var obj = boxObjs[i];
                obj.RefreshContent();
            }
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncShadow, HandleSyncShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspOpenFolderBoxShadow, HandleOpenFolderBox);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncShadow, HandleSyncShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspOpenFolderBoxShadow, HandleOpenFolderBox);
        }

        private void HandleSyncShadow(IMessage message)
        {
            var data = message as RspSyncShadow;
            if (data.Status == 0 && dataHub.Open)
            {
                RefreshBoxObjs();
            }
        }

        private void HandleOpenFolderBox(IMessage message)
        {
            var data = message as RspOpenFolderBoxShadow;
            if (data.Status == 0)
            {
                GameUtils.ShowServerRewards(data.Rewards);
                RefreshBoxObjs();
            }
        }

    }
}
