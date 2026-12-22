#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonSellConfirmUI : CommonSellConfirmUIBase
	{
		public override bool FullScreen => false;

		public RewardCell rewardCell;

		private int _itemId;

		private long _sellNum;

		public override void Init()
		{
			base.Init();
			rewardCell.SetParentUI(this);
			rewardCell.InitShowTipsClickListener();
		}

		public override void Refresh()
		{
			base.Refresh();
			_itemId = (int)uiParams[0];
			_sellNum = (long)uiParams[1];
			RefreshReward();
		}
		
		public override void LanguageChange()
		{
			base.LanguageChange();
			e_confirmTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
			// e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquip20);
			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquip18);
		}

		private void RefreshReward()
		{
			var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(_itemId);
			rewardCell.Refresh(new RewardData((int)ItemShowType.NormalItem, ItemConst.GoldId, itemCfg.Recovery * _sellNum));
		}

		protected override void OnConfirmBtn()
		{
			InventoryController.Instance.SendRecoveryItem(_itemId, _sellNum);
			CloseUI();
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}
	}
}

#endif  // [disabled]
