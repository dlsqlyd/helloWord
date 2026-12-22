#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using System.Collections.Generic;
using Google.Protobuf;
using SP.Framework;
using UnityEngine;
using TMPro;
using Slot.Config;
using Qd.Proto;
using UnityEngine.UI;

namespace Slot.Game
{
    public class GuildManagerTipUI : BaseTipsUI
    {
        public override bool FullScreen => false;

        public UIClickEvent closeBtn;
        public RectTransform obj;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI presidentText;
        public TextMeshProUGUI viceText;
        public TextMeshProUGUI memberText;
        public TextMeshProUGUI kickText;
        public UIClickEvent presidentBtn;
        public UIClickEvent viceBtn;
        public UIClickEvent memberBtn;
        public UIClickEvent kickBtn;

        private long id;

        public override void Init()
        {
            closeBtn.AddClickListener(CloseUI);
            presidentBtn.AddClickListener(OnPresidentBtn);
            viceBtn.AddClickListener(OnViceBtn);
            memberBtn.AddClickListener(OnMemberBtn);
            kickBtn.AddClickListener(OnKickBtn);
        }

        private void OnPresidentBtn()
        {
            //var param = new MessageBoxParam(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS163), MessageBoxType.OkCancel);
            //param.okAction = () => GuildController.Instance.SendGuildPos(id, (int)GuildPos.President);
            //ManagerCenter.UiMgr.ShowMessageBox(param);
        }

        private void OnViceBtn()
        {
            //GuildController.Instance.SendGuildPos(id, (int)GuildPos.VicePresident);
        }

        private void OnMemberBtn()
        {
            //GuildController.Instance.SendGuildPos(id, (int)GuildPos.Member);
        }

        private void OnKickBtn()
        {
            GuildController.Instance.SendGuildKick(id);
        }

        public override void Refresh()
        {
            if (!GameUtils.IsNull(this.uiParams))
            {
                id = (long)uiParams[2];
                presidentBtn.gameObject.SetActive((bool)uiParams[3]);
                viceBtn.gameObject.SetActive((bool)uiParams[4]);
                memberBtn.gameObject.SetActive((bool)uiParams[5]);
                kickBtn.gameObject.SetActive((bool)uiParams[6]);
                LayoutRebuilder.ForceRebuildLayoutImmediate(obj);
                var sizeDelta = obj.sizeDelta;
                Locate((RectTransform)uiParams[0], (TipsAlignType)uiParams[1], sizeDelta, obj);

                RefreshLanguage();
            }
        }

        public void RefreshLanguage()
        {
            // titleText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS153);
            // presidentText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS56);
            // viceText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS57);
            // memberText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS27);
            // kickText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS58);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildPos, HandleRspGuildPos);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildKick, HandleRspGuildKick);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildPos, HandleRspGuildPos);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildKick, HandleRspGuildKick);
        }

        private void HandleRspGuildPos(IMessage message)
        {
            var data = message as RspGuildPos;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildPos, data.Status);
                return;
            }

            CloseUI();
        }

        private void HandleRspGuildKick(IMessage message)
        {
            var data = message as RspGuildKick;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildKick, data.Status);
                return;
            }

            CloseUI();
        }
    }
}
#endif  // [disabled]
