using System.Collections.Generic;
using BGame.Battle;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GemEquipPopUI : GemEquipPopUIBase
	{
		public TextMeshProUGUI attriTxtGo;
		public RectTransform attrRtf;

		private GemType gemType;
		private int slot;
		private List<GemDataEntity> gemDataList;
		private List<TextMeshProUGUI> attrGoList;

		public override void Init()
		{
			base.Init();

			gemDataList = new List<GemDataEntity>();
			e_gemScroll.baseUI = this;
			e_gemScroll.SetSelectedAction(OnCellSelect);
			attrGoList = new List<TextMeshProUGUI>();
		}

		public override void Refresh()
		{
			gemType = (GemType)uiParams[0];
			slot = (int)uiParams[1];

			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem8);
			// e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem9);
			// e_equipBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem10);

			gemDataList = DataCenter.GemData.GetGemListWithType(gemType);
			if (gemDataList == null)
				return;

			e_gemScroll.RefillCells(gemDataList.Count);
			e_gemScroll.SetSelected(0);
			RefreshAttr();

			e_equipBtn.gameObject.SetActive(gemDataList != null && e_gemScroll.selectedIndex >= 0);
		}

		public override void InitEventListener()
		{

		}

		public override void RemoveEventListener()
		{

		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}

		protected override void OnEquipBtn()
		{
			if (gemDataList == null)
				return;
			if (e_gemScroll.selectedIndex < 0 || e_gemScroll.selectedIndex >= gemDataList.Count)
				return;

			var gemData = gemDataList[e_gemScroll.selectedIndex];
			if (gemData == null)
				return;

			GemController.Instance.SendGemEquip(slot, gemData.Id);

			CloseUI();
		}

		private void OnCellSelect(bool selectFlag, BaseCell baseCell)
		{
			var mailCell = baseCell as GemItemCell;
			mailCell.SetSelectActive(selectFlag);
			RefreshAttr();

			e_equipBtn.gameObject.SetActive(gemDataList != null && e_gemScroll.selectedIndex >= 0);
		}

		protected override void OnGemScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as GemItemCell;
			cell.SetParentUI(this);
			cell.Init();
			cell.SetLongClickFlag(true);
			cell.SetClickAction((gemData) =>
			{
				e_gemScroll.SetSelected(cell.dataIndex);
			});
		}

		protected override void OnGemScrollRefresh(int idx, BaseCell baseCell)
		{
			var cell = baseCell as GemItemCell;
			if (idx >= gemDataList.Count)
			{
				baseCell.gameObject.SetActive(false);
				return;
			}
			baseCell.gameObject.SetActive(true);
			cell.Refresh(gemDataList[idx]);

			cell.SetSelectActive(e_gemScroll.selectedIndex == idx);
		}

		private void RefreshAttr()
		{
			GameUtils.ClearAllChild(attrRtf);

			var gemData = gemDataList[e_gemScroll.selectedIndex];
			if (gemData == null)
				return;

			attrGoList.Clear();
			var attrGo = Instantiate<TextMeshProUGUI>(attriTxtGo, attrRtf, false);
			attrGo.gameObject.SetActive(true);
			SetAttrTxt(attrGo, gemData.AttrId1, gemData.AttrValue1);
			attrGoList.Add(attrGo);

			attrGo = Instantiate<TextMeshProUGUI>(attriTxtGo, attrRtf, false);
			attrGo.gameObject.SetActive(true);
			SetAttrTxt(attrGo, gemData.AttrId2, gemData.AttrValue2);
			attrGoList.Add(attrGo);

			LayoutRebuilder.ForceRebuildLayoutImmediate(attrRtf);
		}

		private void SetAttrTxt(TextMeshProUGUI attrTxt, int attrId, int attrValue)
		{
			var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
			var attrLangCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
			if (attrCfg != null && attrLangCfg != null)
			{
				string attrStr = attrLangCfg.AttribName;
				if (attrCfg.AttribType == 1)
					attrStr = attrStr + $"<color=#49B777>+{attrValue}</color>";
				else
					attrStr = attrStr + $"<color=#49B777>+{(float)attrValue / 10}%</color>";

				attrTxt.text = attrStr;
			}
		}
	}
}
