#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class CommonAttrItem4Obj : CommonAttrItem4ObjBase
	{
        public override void Init()
        {
            base.Init();
        }

        public void Refresh(int attrId, long attrValue, bool showBg = false, bool showAdd = true, int extraValue = 0)
        {
            e_bgGo.SetActive(showBg);
            var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            var attrLanguage = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
            e_attrNameTxt.text = attrLanguage.AttribName;
            string strAttr = GameUtils.FormatAttrValue(attrCfg.AttribType, attrValue, showAdd);
            if (extraValue > 0)
            {
                strAttr = $"{strAttr}<color={GameConst.Green2Golor}>(+{(float)extraValue / 10}%)</color>";
            }
            e_attrValueTxt.text = strAttr;
        }
    }
}

#endif  // [disabled]
