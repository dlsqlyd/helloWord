#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class GuildCreateUI : GuildCreateUIBase
    {
        public override bool FullScreen => false;

        public TMP_InputField inputField;

        private int guild_create_cost => (int)ConstCfgId.guild_create_cost;
        private int guild_letter => (int)ConstCfgId.guild_letter;
        private int letterLimit;
        private string previousInput = String.Empty;

        public override void Init()
        {
            base.Init();
            inputField.onValueChanged.AddListener(OnValueChanged);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnCancelBtn()
        {
            CloseUI();
        }

        protected override void OnConfirmBtn()
        {
            //if (DataCenter.BagData.GetItemNum(ItemConst.DiamondId) < ConfigCenter.ConstCfgColl.GetDataById(guild_create_cost).Value)
            //{
            //    GameUtils.ShowToast(ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfServerCode48).Name);
            //    return;
            //}
           
            //if (GameUtils.IsRichText(inputField.text))
            //{
            //    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfInputError));
            //    return;
            //}

            //GuildController.Instance.SendGuildCreate(inputField.text);
        }

        public override void Refresh()
        {
            letterLimit = ConfigCenter.ConstCfgColl.GetDataById(guild_letter).ValueList[0];
            RefreshLanguage();
            RefreshConsume();
        }

        public void RefreshLanguage()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS13);
            // e_placeholderTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS16);
            e_cancelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCancel);
            e_confirmTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
        }

        public void RefreshConsume()
        {
            var cost = ConfigCenter.ConstCfgColl.GetDataById(guild_create_cost).Value;
            e_consumeTxt.text = GameUtils.FormatItemConsumeWithoutCur(ItemConst.DiamondId, cost);
        }

        private void OnValueChanged(string str)
        {
            if (previousInput == str)
            {
                return;
            }

            previousInput = GameUtils.CalStrLimit(str, letterLimit);
            inputField.text = previousInput;
        }
    }
}
#endif  // [disabled]
