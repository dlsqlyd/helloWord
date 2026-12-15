using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class FunctionOpenUI : FunctionOpenUIBase
	{
        public override bool FullScreen => false;

        private int functionId;
        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            functionId = (int)this.uiParams[0];
            FunctionOpenCfg cfg = ConfigCenter.FunctionOpenCfgColl.GetDataById(functionId);
            var languageCfg = ConfigCenter.FunctionOpenLanguageCfgColl.GetDataById(functionId);
            e_functionNameTxt.text = languageCfg.Name;
            SetImageSprite(e_iconImg, GameConst.ImageCommonPath, cfg.Icon);
        }

        public override void LanguageChange()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFunction1);
            e_goTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText8);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnGoBtn()
        {
            SkipController.Instance.SkipByFunctionType((FunctionType)functionId, null, true);
            CloseUI();
        }
    }
}
