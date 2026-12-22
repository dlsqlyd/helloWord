#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class GuildNameUI : GuildNameUIBase
    {
        public override bool FullScreen => false;

        public CommonConsume2Obj CostObj;
        private GuildDataHub dataHub => DataCenter.GuildData;

        public override void Init()
        {
            base.Init();
            CostObj.SetBaseUI(this);
            CostObj.Init();
        }

        public override void Refresh()
        {
            RefreshTexts();
            e_freeBtn.SetActive(false);
            e_nameInput.SetTextWithoutNotify(dataHub.SelfGuild.Name);
            RefreshBtn();
        }

        private void RefreshTexts()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild6);
            e_nameInput.placeholder.GetComponent<TextMeshProUGUI>().text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild7);
            e_confirmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
            e_cancelBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCancel);
        }

        protected override void OnNameInput(string value)
        {
            // 联盟名称
            var limits = dataHub.GuildNameLimit;
            int lowLimit = limits[0];
            int maxLimit = limits[1];
            string str = GameUtils.CalStrLimit(value, maxLimit);
            e_nameInput.SetTextWithoutNotify(str);
        }

        private void RefreshBtn()
        {
            CostObj.Refresh(ItemConst.DiamondId, dataHub.GuildChangeNameCost, true, false);
        }

        protected override void OnConfirmBtn()
        {
            // 检测条件是否满足
            if (!CostObj.Enough)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon4));
                return;
            }

            int lowLimit = dataHub.GuildNameLimit[0];
            if (string.IsNullOrEmpty(e_nameInput.text))
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild41));
                return;
            }

            int strLen = GameUtils.GetStrLength(e_nameInput.text);
            if (strLen < lowLimit)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild7));
                return;
            }

            var guild = dataHub.SelfGuild;
            if (guild.Name != e_nameInput.text)
            {
                GuildController.Instance.SendGuildModify(e_nameInput.text, guild.Notice, guild.Logo, guild.JoinType, GuildModifyType.Name);
                return;
            }

            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips31));
        }

        protected override void OnCancelBtn()
        {
            CloseUI();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildModify, HandleRspGuildModify);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildModify, HandleRspGuildModify);
        }

        private void HandleRspGuildModify(IMessage message)
        {
            var data = message as RspGuildModify;
            if (data.Status != 0) return;
            CloseUI();
        }
    }
}

#endif  // [disabled]
