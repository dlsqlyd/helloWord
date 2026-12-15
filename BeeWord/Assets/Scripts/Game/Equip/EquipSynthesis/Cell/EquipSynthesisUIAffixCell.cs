using Slot.Data;
using UnityEngine;

namespace Slot.Game
{
    /// <summary>
    /// 合成预览中本次升品新解锁的词条
    /// </summary>
    public class EquipSynthesisUIAffixCell : EquipSynthesisUIAffixCellBase
    {
        internal void Refresh(HeroEquipAffix affix, Sprite qualityIcon, int rank)
        {
            e_attriTxt.text = GameUtils.FormatAttributeSpecial(affix.SpecialId, affix.Value);
            e_pointQuality2Img.sprite = qualityIcon;
            e_rankTxt.gameObject.SetActive(rank > 0);
            e_rankTxt.text = $"+{GameUtils.Num2Str(rank)}";
        }
    }
}
