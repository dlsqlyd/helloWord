using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
namespace Slot.Game
{
	public class SoulGearSuitObj : SoulGearSuitObjBase
	{
		public int SuitId;
        private int index;
        public override void Refresh()
        {
            base.Refresh();
            DinoSoulSuitCfg dinoSoulSuit = ConfigCenter.DinoSoulSuitCfgColl.GetDataById(SuitId);
            Dictionary<SoulGearType, SoulGearEquipEntity> comSoulGears = DataCenter.SoulGearData.ComSoulGears;
            index = 0;
            foreach (SoulGearEquipEntity equipEntity in comSoulGears.Values)
            {
                SoulGearEntity gearEntity = DataCenter.SoulGearData.GetSoulGearEntity(equipEntity.EquipPId);
                if (gearEntity!= null && gearEntity.Cfg.Suit == SuitId)
                    index++;
            }
            baseUI.SetImageSprite(e_iconImg, GameConst.ImageSoulGearPath, dinoSoulSuit.Icon);
            e_suitNumTxt.text = $"{index}/6";
        }

        protected override void OnClickBtn()
        {
            SoulGearUI soulGearUI = baseUI as SoulGearUI;
            soulGearUI.ShowGearSuitPopObj(SuitId);
        }
    }
}
