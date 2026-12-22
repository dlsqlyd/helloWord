#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class CommonAttrStrengthItemObj : CommonAttrStrengthItemObjBase
	{
        public UIEffect UpgradeEffect;

        private readonly string normalColor = "#cebc88";
        private readonly string lockColor = "#ac9552";

        public override void Init()
        {
            base.Init();
        }

        public void Refresh(int attrId, int attrValue, int strengthLv, int unLockStrengthLv)
        {
            bool isLock = strengthLv < unLockStrengthLv;
            var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            var attrLanguage = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
            string strAttr = GameUtils.FormatAttrValue(attrCfg.AttribType, attrValue, true);
            // e_titleTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquip1)}+{unLockStrengthLv}";
            e_attrValueTxt.text = $"{attrLanguage.AttribName} {strAttr}";
            e_lockBgGo.SetActive(isLock);
            ColorUtility.TryParseHtmlString(isLock ? lockColor : normalColor, out var color);
            e_titleTxt.color = color;
            e_attrValueTxt.color = color;
        }

        public void PlayEffect()
        {
            //UpgradeEffect.Play();
            UpgradeEffect.gameObject.SetActive(false);
            UpgradeEffect.gameObject.SetActive(true);
        }

        public void OnDisable()
        {
            UpgradeEffect.gameObject.SetActive(false);
        }

    }
}

#endif  // [disabled]
