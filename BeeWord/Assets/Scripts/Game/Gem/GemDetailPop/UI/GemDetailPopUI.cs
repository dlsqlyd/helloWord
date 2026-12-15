using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GemDetailPopUI : GemDetailPopUIBase
	{
		public GemItemCell gemItemCell;
		public TextMeshProUGUI attriTxtGo;
		public RectTransform attrRtf;
		public CommonRes2Obj costObj;
		public CommonRes2Obj itemCostObj;

		private GemDataEntity gemData;
		private List<TextMeshProUGUI> attrGoList;

		public Image upgradeGrayImg;

		public override void Init()
		{
			base.Init();
			gemItemCell.Init();
			gemItemCell.SetParentUI(this);
			gemItemCell.SetClickAction((param) => { });
			attrGoList = new List<TextMeshProUGUI>();

			GameUtils.SetGrey(upgradeGrayImg, true);
		}

		public override void LanguageChange()
		{
			base.LanguageChange();
			// e_equipingTxt.SetText(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem7));
		}

		public override void Refresh()
		{
			int gemId = (int)uiParams[0];
			gemData = DataCenter.GemData.GetGemDataWithId(gemId);
			if (gemData == null)
				return;

			var itemLangCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(gemData.Id);
			if (itemLangCfg != null)
				e_titleTxt.text = itemLangCfg.Name;
			// e_upgradeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill12);
			// if (gemData.Slot != -1)
			// 	e_equipBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill9);
			// else
			// 	e_equipBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGem10);

			RefreshCost();
			gemItemCell.Refresh(gemData);
			RefreshAttr();
		}

		private void RefreshCost()
		{
			if (gemData == null)
				return;
			costObj.SetData(gemData.ItemConfig.Id, gemData.Count, gemData.CostNum);
			//var costItemCfg = ConfigCenter.ItemCfgColl.GetDataById(gemData.ItemCost.Id);
			//var ownNum = DataCenter.BagData.GetItemNum(gemData.ItemCost.Id);
			//itemCostObj.SetData(gemData.ItemCost.Id, ownNum, gemData.ItemCost.Count);
			e_upgradeBtn.gameObject.SetActive(gemData.Count >= gemData.CostNum  && gemData.Level < gemData.MaxLevel);
			e_upgradeGrayBtn.gameObject.SetActive(gemData.Count < gemData.CostNum || gemData.Level >= gemData.MaxLevel);
			// if (gemData.Level >= gemData.MaxLevel)
			// 	e_upgradeGrayBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill13);
			// else
			// 	e_upgradeGrayBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill12);
			costObj.gameObject.SetActive(gemData.Level < gemData.MaxLevel);
			//itemCostObj.gameObject.SetActive(gemData.Level < gemData.MaxLevel);
		}

		private void RefreshAttr()
		{
			GameUtils.ClearAllChild(attrRtf);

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

		public override void InitEventListener()
		{
			DataEvent.GemContainer.AddListener<int>(GemEventType.GemLevelUp, HandleGemLevelUp);
		}

		public override void RemoveEventListener()
		{
			DataEvent.GemContainer.RemoveListener<int>(GemEventType.GemLevelUp, HandleGemLevelUp);
		}

		private void HandleGemLevelUp(int gemId)
		{
			if (gemData == null || gemData.Id != gemId)
				return;

			RefreshCost();
			gemItemCell.Refresh(gemData);
			RefreshAttr();

			for (int i = 0; i < attrGoList.Count; i++)
			{
				var tempGo = attrGoList[i].transform.Find("ui_upgrade_effect1");
				var effectGo = tempGo.GetComponent<UIEffect>();
				effectGo.SetEffectSortingOrder(BaseCanvas.sortingOrder);
				effectGo.gameObject.SetActive(true);
				effectGo.Play();
			}
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}

		protected override void OnUpgradeBtn()
		{
			if (gemData == null)
				return;

			//var ownNum = DataCenter.BagData.GetItemNum(gemData.ItemCost.Id);
			//if (gemData.Count < gemData.CostNum || ownNum < gemData.ItemCost.Count)
			//{
			//	GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill20));
			//	return;
			//}

			if (gemData.Level >= gemData.MaxLevel)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill13));
				return;
			}

			GemController.Instance.SendGemLevelUp(gemData.Id);
		}

		protected override void OnUpgradeGrayBtn()
		{
			if (gemData.Level >= gemData.MaxLevel)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill13));
				return;
			}

			//var ownNum = DataCenter.BagData.GetItemNum(gemData.ItemCost.Id);
			//if (gemData.Count < gemData.CostNum || ownNum < gemData.ItemCost.Count)
			//{
			//	GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkill20));
			//	return;
			//}
		}

		protected override void OnEquipBtn()
		{
			if (gemData == null)
				return;

			if (gemData.Slot == -1)
			{
				GameEvent.GemContainer.TriggerEvent(GemGameEventType.EquipingGem, gemData.Id);
			}
			else
			{
				GemController.Instance.SendGemTakeOff(gemData.Id);
			}

			CloseUI();
		}
	}
}
