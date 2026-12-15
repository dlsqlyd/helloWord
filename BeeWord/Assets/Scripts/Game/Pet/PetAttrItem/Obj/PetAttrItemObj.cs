using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
namespace Slot.Game
{
	public class PetAttrItemObj : PetAttrItemObjBase
	{
        private RectTransform rtf;
        public override void Init()
        {
            base.Init();
            rtf = this.GetComponent<RectTransform>();
        }
        public void SetData(int id,long val,BaseUI baseUI = null)
		{
            if(baseUI != null)
                this.baseUI = baseUI;
            AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(id);
            e_nameTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName;
            baseUI.SetImageSprite(e_iconImg, GameConst.IconAttributePath, attributesCfg.Icon);
            e_valTxt.text = attributesCfg.AttribType == 1 ? GameUtils.Num2Str(val) : $"{val / 10f}%";
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_nameTxt.rectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_valTxt.rectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(rtf);
        }
	}
}
