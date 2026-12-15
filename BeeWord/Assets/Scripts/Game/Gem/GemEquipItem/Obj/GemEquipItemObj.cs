using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GemEquipItemObj : GemEquipItemObjBase
	{
		public GemItemCell gemItemCell;
		public GameObject redpointGo;

		private GemDataEntity gemData;
		private GemType gemType;
		private int slot;

		public override void Init()
		{
			base.Init();
			
			gemItemCell.SetParentUI(baseUI);
			gemItemCell.Init();
			gemItemCell.SetClickAction((param) =>
			{
				GameEvent.GemContainer.TriggerEvent(GemGameEventType.EquipingGemEnd);
				GemController.Instance.OpenGemDetailPopUI(param.Id);
			});
		}

		public void Refresh(GemDataEntity gemData, GemType gemType, int slot)
		{
			this.gemData = gemData;
			this.gemType = gemType;
			this.slot = slot;

			// e_emptyTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem6);
			e_selectBtn.gameObject.SetActive(false);
			if (gemData == null)
			{
				gemItemCell.gameObject.SetActive(false);
				e_addBtn.SetActive(true);
			}
			else
			{
				gemItemCell.gameObject.SetActive(true);
				e_addBtn.SetActive(false);
				
				gemItemCell.Refresh(gemData);
			}

			var gemList = DataCenter.GemData.GetGemListWithType(gemType);
			redpointGo.SetActive(gemData == null && gemList.Count > 0);
		}
		
		protected override void OnAddBtn()
		{
			GameEvent.GemContainer.TriggerEvent(GemGameEventType.EquipingGemEnd);
			var gemDataList = DataCenter.GemData.GetGemListWithType(gemType);
			if (gemDataList == null || gemDataList.Count <= 0)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem12));
				return;
			}
			GemController.Instance.OpenGemEquipPopUI(gemType, slot);
		}

		private int selectModeGemId;
		public void SetGemEquipingMode(bool flag, int gemId)
		{
			selectModeGemId = gemId;
			e_selectBtn.gameObject.SetActive(flag);
		}
		
		protected override void OnSelectBtn()
		{
			if(selectModeGemId <= 0)
				return;
			
			GemController.Instance.SendGemEquip(slot, selectModeGemId);
			GameEvent.GemContainer.TriggerEvent(GemGameEventType.EquipingGemEnd);
		}
	}
}
