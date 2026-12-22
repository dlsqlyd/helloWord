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
	public class GuildJoinUICreateObj : GuildJoinUICreateObjBase
	{
        public GuildFlagObj FlagObj;
        public CommonConsume2Obj ConsumeObj;
        private GuildDataHub dataHub => DataCenter.GuildData;

        private GuildJoinType guildJoinType;

        public override void Init()
        {
            base.Init();
            FlagObj.SetBaseUI(baseUI);
            FlagObj.Init();
            ConsumeObj.SetBaseUI(baseUI);
            ConsumeObj.Init();
        }

        public override void Refresh()
        {
            RefreshTexts();
        }

        public override void RefreshContent()
        {
            guildJoinType = GuildJoinType.Direct;
            e_nameInput.SetTextWithoutNotify(string.Empty);
            e_noticeInput.SetTextWithoutNotify(string.Empty);
            RefreshJoinType();
            FlagObj.Refresh(0, true, 0);
            RefreshCreateBtn();
        }

        private void RefreshTexts()
        {
            e_nameTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild6);
            e_noticeTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild8);
            e_joinTypeTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild10);
            e_createBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild13);
            e_nameInput.placeholder.GetComponent<TextMeshProUGUI>().text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild7);
            e_noticeInput.placeholder.GetComponent<TextMeshProUGUI>().text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild9);
        }

        private void RefreshCreateBtn()
        {
            int cost = dataHub.GuildCreateCost;
            ConsumeObj.Refresh(ItemConst.DiamondId, cost, true, false, false, false);
        }

        private void RefreshJoinType()
        {
            string str = GuildController.Instance.GetGuildJoinTypeName(guildJoinType);
            e_joinTypeTxt.text = str;
        }

        protected override void OnJoinTypeLeftBtn()
        {
            guildJoinType = guildJoinType == GuildJoinType.Direct ? GuildJoinType.Apply : GuildJoinType.Direct;
            RefreshJoinType();
        }

        protected override void OnJoinTypeRightBtn()
        {
            guildJoinType = guildJoinType == GuildJoinType.Direct ? GuildJoinType.Apply : GuildJoinType.Direct;
            RefreshJoinType();
        }

        protected override void OnNameInput(string value)
        {
            var limits = dataHub.GuildNameLimit;
            int lowLimit = limits[0];
            int maxLimit = limits[1];
            string str = GameUtils.CalStrLimit(value, maxLimit);
            e_nameInput.SetTextWithoutNotify(str);
        }

        protected override void OnNoticeInput(string value)
        {
            int limit = dataHub.GuildNoticeLimit;
            string str = GameUtils.CalStrLimit(value, limit);
            e_noticeInput.SetTextWithoutNotify(str);
        }

        protected override void OnCreateBtn()
        {
            // 检测条件是否满足
            if (!ConsumeObj.Enough)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon4));
                return;
            }

            if (string.IsNullOrEmpty(e_nameInput.text))
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild41));
                return;
            }

            int lowLimit = dataHub.GuildNameLimit[0];
            int strLen = GameUtils.GetStrLength(e_nameInput.text);

            if (strLen < lowLimit)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild7));
                return;
            }

            GuildController.Instance.SendGuildCreate(e_nameInput.text, e_noticeInput.text, FlagObj.LogoId, guildJoinType);

        }

        public override void InitEventListener()
        {
            GameEvent.GuildContainer.AddListener<int>(GuildEventType.ChangeLogo, HandleChangeLogo);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GuildContainer.RemoveListener<int>(GuildEventType.ChangeLogo, HandleChangeLogo);
        }

        private void HandleChangeLogo(int logoId)
        {
            FlagObj.Refresh(logoId, true, 0);
        }
    }
}

#endif  // [disabled]
