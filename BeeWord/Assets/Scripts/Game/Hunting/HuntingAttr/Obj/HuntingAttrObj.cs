using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
namespace Slot.Game
{
	public class HuntingAttrObj : HuntingAttrObjBase
	{
		public void SetData(Slot.Config.Attribute attribute)
		{
            SetData(attribute.Id, attribute.Count);
        }

		public void SetData(int id,int val)
		{
            AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(id);
            e_nameTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName;
            baseUI.SetImageSprite(e_iconImg, GameConst.IconAttributePath, attributesCfg.Icon);
            e_valTxt.text = attributesCfg.AttribType == 1 ? GameUtils.Num2Str(val) : $"{val / 10f}%";
        }
	}
}
