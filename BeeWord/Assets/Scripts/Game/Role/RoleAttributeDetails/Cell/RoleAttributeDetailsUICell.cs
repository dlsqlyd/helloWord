using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class RoleAttributeDetailsUICell : RoleAttributeDetailsUICellBase
	{
        public override void Init()
        {
            base.Init();
        }

        public void Refresh(int attrId, long value, bool showIcon = false, bool showBg = true)
        {
            e_nameTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId).AttribName;
            var cfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            e_numTxt.text = GameUtils.FormatAttrValue(cfg.AttribType, value, false);
            e_bgGo.SetActive(showBg && dataIndex % 2 != 0);
            if (showIcon)
            {
                baseUI.SetImageSprite(e_iconImg, GameConst.IconAttributePath, cfg.Icon);
            }
        }
    }
}
