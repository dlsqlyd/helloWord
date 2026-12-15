using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulGearEquipPreviewUI : SoulGearEquipPreviewUIBase
	{
        public SoulGearEquipingObj GearEquipingObj;
        public override void Refresh()
        {
            base.Refresh();
            int cfgId = (int)this.uiParams[0];
            GearEquipingObj.SetData(cfgId);
        }
        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
