using Slot.Data;

namespace Slot.Game
{
    public class EquipInfoUIAffixCell : EquipInfoUIAffixCellBase
    {
        internal void Refresh(HeroEquipAffix affix, int quality, EquipSprites sprites)
        {
            bool locked = quality < affix.UnlockQuality;
            e_attriBgLockImg.gameObject.SetActive(locked);
            e_commonIconLockImg.gameObject.SetActive(locked);
            e_attriBgImg.gameObject.SetActive(!locked);
            e_attriTxt.text = GameUtils.FormatAttributeSpecial(affix.SpecialId, affix.Value);
            sprites.Set(e_pointQuality1Img, GameConst.ImageCommonQualityPath, "point_quality_" + affix.UnlockQuality / 10);

            int rank = affix.UnlockQuality % 10;
            e_rankTxt.gameObject.SetActive(rank > 0);
            e_rankTxt.text = $"+{GameUtils.Num2Str(rank)}";
        }
    }
}
