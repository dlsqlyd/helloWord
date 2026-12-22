#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class CommonNormalAttrItemObj : CommonNormalAttrItemObjBase
	{
        private bool canClick;
        private AttributesLanguageCfg languageCfg;
        public override void Init()
        {
            base.Init();
        }

        public void Refresh(int attrId, long attrValue, bool canClick = true)
        {
            this.canClick = canClick;
            var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
            e_attrNameTxt.text = languageCfg.AttribName;
            string strAttr = GameUtils.FormatAttrValue(attrCfg.AttribType, attrValue, false);
            e_attrValueTxt.text = strAttr;
            if (canClick)
            {
                e_detailBtn.AddClickListener(OnDetailBtn);
            }
        }

        public void Refresh(string name, long value, bool canClick = true)
        {
            this.canClick = canClick;
            e_attrNameTxt.text = name;
            e_attrValueTxt.text = GameUtils.Num2Str(value);
        }

        public void Refresh(string name, string value, bool canClick = true)
        {
            this.canClick = canClick;
            e_attrNameTxt.text = name;
            e_attrValueTxt.text = value;
        }

        public void AppendText(string appendStr)
        {
            string str = e_attrValueTxt.text;
            e_attrValueTxt.text = $"{str}/{appendStr}";
        }

        protected override void OnDetailBtn()
        {
            if (!canClick) return;

            CommonPopUIController.Instance.OpenCommonDescribeTips(transform as RectTransform, languageCfg.AttribName, languageCfg.AttribDescribe);
        }
    }
}

#endif  // [disabled]
