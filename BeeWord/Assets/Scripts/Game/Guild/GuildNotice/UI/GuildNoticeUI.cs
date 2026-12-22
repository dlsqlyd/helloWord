#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class GuildNoticeUI : GuildNoticeUIBase
	{
        public override bool FullScreen => false;

        public TMP_InputField InputField;
        public TextMeshProUGUI PlaceholderTxt;

        private int letterLimit;
        private string previousInput = string.Empty;

        public override void Init()
        {
            base.Init();
            InputField.onValueChanged.AddListener(OnValueChanged);
        }

        private void OnValueChanged(string str)
        {
            if (previousInput == str)
            {
                return;
            }

            previousInput = GameUtils.CalStrLimit(str, letterLimit);
            InputField.text = previousInput;
            int curLen = GameUtils.GetStrLength(previousInput);
            e_tipsTxt.text = $"{curLen}/{letterLimit}";
        }

        public override void Refresh()
        {
            RefreshLanguageTxt();
            letterLimit = DataCenter.GuildData.GuildNoticeLimit;
            InputField.text = DataCenter.GuildData.SelfGuild.Notice;
            RefreshContent();
        }

        private void RefreshLanguageTxt()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild8);
            e_cancelBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCancel);
            e_confirmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
            e_confirmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk); 
            PlaceholderTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips32);
        }

        private void RefreshContent()
        {
            e_cancelBtn.gameObject.SetActive(false);
            e_confirmBtn.gameObject.SetActive(false);
            e_noneBtn.gameObject.SetActive(false);
            if (DataCenter.GuildData.SelfPos == GuildPos.Member)
            {
                e_noneBtn.gameObject.SetActive(true);
                InputField.readOnly = true;
            }
            else
            {
                e_cancelBtn.gameObject.SetActive(true);
                e_confirmBtn.gameObject.SetActive(true);
                InputField.readOnly = false;
            }
        }

        protected override void OnConfirmBtn()
        {
            var guild = DataCenter.GuildData.SelfGuild;
            if (GameUtils.IsRichText(InputField.text))
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChat22));
                return;
            }

            if (guild.Notice != InputField.text)
            {
                GuildController.Instance.SendGuildModify(guild.Name, InputField.text, guild.Logo, guild.JoinType, GuildModifyType.Notice);
                return;
            }
        }

        protected override void OnNoneBtn()
        {
            CloseUI();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnCancelBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildModify, HandleGuildModify);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildModify, HandleGuildModify);
        }

        private void HandleGuildModify(IMessage message)
        {
            var data = message as RspGuildModify;
            if (data.Status != 0) return;
            CloseUI();
        }

    }
}

#endif  // [disabled]
