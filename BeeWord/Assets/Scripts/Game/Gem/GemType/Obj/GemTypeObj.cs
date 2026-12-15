using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using UnityEngine.Serialization;

namespace Slot.Game
{
	public class GemTypeObj : GemTypeObjBase
	{
		public List<GemEquipItemObj> equipItemList;

		private GemType gemType;

		public override void Init()
		{
			base.Init();
		}

		public void Refresh(GemType param)
		{
			gemType = param;

			baseUI.SetImageSprite(e_typeIconImg, GameConst.ImageGemPath, "gem_type_" + (int)gemType);
			e_gemTypeTxt.text = GameUtils.GetGemTypeName(gemType);

			for (int i = 1; i <= GemDataHub.GEM_SLOT_INDEX; i++)
			{
				var gemData = DataCenter.GemData.GetGemDataWithSlot(gemType, i);

				var gemItem = equipItemList[i - 1];
				if (gemItem != null)
					gemItem.Refresh(gemData, gemType, i);
			}
		}

		public void SetGemEquipingMode(bool flag, int gemId)
		{
			for (int i = 0; i < equipItemList.Count; i++)
			{
				equipItemList[i].SetGemEquipingMode(flag, gemId);
			}
		}
	}
}
