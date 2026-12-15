using Slot.Config;

namespace Slot.Game
{
    public class EquipStrengthenUIAttrCell : EquipStrengthenUIAttrCellBase
    {
        internal void Refresh(int attributeId, long value, long? nextValue, EquipSprites sprites)
        {
            var attr = ConfigCenter.AttributesCfgColl.GetDataById(attributeId);
            sprites.Set(e_attriIconImg, GameConst.IconAttributePath, attr.Icon);
            e_attriTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attributeId).AttribName;
            e_attriNumber1Txt.text = GameUtils.FormatAttrValue(attr.AttribType, value);
            e_arrowImg.gameObject.SetActive(nextValue.HasValue);
            e_attriNumber2Txt.gameObject.SetActive(nextValue.HasValue);
            if (nextValue.HasValue)
                e_attriNumber2Txt.text = GameUtils.FormatAttrValue(attr.AttribType, nextValue.Value);
        }
    }
}
