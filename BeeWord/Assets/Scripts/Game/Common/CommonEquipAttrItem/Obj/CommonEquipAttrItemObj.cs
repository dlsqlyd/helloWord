using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class CommonEquipAttrItemObj : CommonEquipAttrItemObjBase
	{
        public override void Init()
        {
            base.Init();
        }

        public void Refresh(int attrId, long attrValue, int extraValue = 0)
        {
            var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            var attrLanguage = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
            e_attrNameTxt.text = attrLanguage.AttribName;
            string strAttr = GameUtils.FormatAttrValue(attrCfg.AttribType, attrValue, false);
            if (extraValue > 0)
            {
                strAttr = $"{strAttr}<color={GameConst.Green2Golor}>(+{extraValue / 10.0f}%)</color>";
            }
            e_attrValueTxt.text = strAttr;
        }
    }
}
