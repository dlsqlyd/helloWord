#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class CommonAttrItem2Obj : CommonAttrItem2ObjBase
	{
        public override void Init()
        {
            base.Init();
        }

        public void Refresh(int attrId, long attrValue, bool showBg = false, bool showAdd = true, int extraValue = 0)
        {
            e_attrBgGo.SetActive(showBg);
            var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            var attrLanguage = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
            string strAttr = GameUtils.FormatAttrValue(attrCfg.AttribType, attrValue, showAdd);
            if (extraValue > 0)
            {
                strAttr = $"{strAttr}<color={GameConst.Green2Golor}>(+{(float)extraValue / 10}%)</color>";
            }
            e_attrNameTxt.text = attrLanguage.AttribName;
            e_attrValueTxt.text = strAttr;
            baseUI.SetImageSprite(e_attrImg, GameConst.IconAttributePath, attrCfg.Icon);
        }
    }
}

#endif  // [disabled]
