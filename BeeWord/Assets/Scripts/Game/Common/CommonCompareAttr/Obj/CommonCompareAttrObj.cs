using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class CommonCompareAttrObj : CommonCompareAttrObjBase
	{
        public override void Init()
        {
            base.Init();
        }

        public void SetAttrData(int attrId, float num, bool isUp = false, bool isDown = false)
        {
            e_attrNameTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId).AttribName;
            var cfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            e_attrNumTxt.text = GameUtils.FormatAttrValue(cfg.AttribType, (long)num, false);
            e_upObjGo.SetActive(isUp);
            e_downObjGo.SetActive(isDown);
        }

        public void SetEmptyInfo()
        {
            e_attrNameTxt.text = null;
            e_attrNumTxt.text = null;
            e_upObjGo.SetActive(false);
            e_downObjGo.SetActive(false);
        }
    }
}
