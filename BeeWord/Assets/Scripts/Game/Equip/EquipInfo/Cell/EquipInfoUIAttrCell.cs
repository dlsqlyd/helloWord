using Slot.Config;

namespace Slot.Game
{
    public class EquipInfoUIAttrCell : EquipInfoUIAttrCellBase
    {
        internal void Refresh(int attributeId, long value, EquipSprites sprites)
        {
            var attr = ConfigCenter.AttributesCfgColl.GetDataById(attributeId);
            e_baseAttriTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attr.Id).AttribName;
            e_attriNumberTxt.text = GameUtils.FormatAttrValue(attr.AttribType, value);
            sprites.Set(e_attriIconImg, GameConst.IconAttributePath, attr.Icon);
        }
    }
}
