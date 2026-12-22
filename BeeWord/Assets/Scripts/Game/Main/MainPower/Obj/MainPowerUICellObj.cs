#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class MainPowerUICellObj : MainPowerUICellObjBase
	{
		public BuyPowerType BuyType;
		public RewardCell rewardCell;

		public override void Init()
		{
			base.Init();
			rewardCell.SetParentUI(baseUI);
			rewardCell.InitShowTipsClickListener();
		}

		public override void Refresh()
		{
			if (BuyType == BuyPowerType.GoShop)
			{
				e_itemGo.SetActive(false);
				e_confitmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText8);
				e_nameTxt.text = "";
				e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText5);
				e_finishTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText9);
				e_finishFlagGo.SetActive(false);
				e_functionFlagGo.SetActive(true);
			}
			else if (BuyType == BuyPowerType.ByItem)
			{
				e_itemGo.SetActive(true);
				e_confitmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText6);
				rewardCell.Refresh((int)RewardType.Item, ItemConst.BuyPowerItemId, DataCenter.BagData.GetItemNum(ItemConst.BuyPowerItemId));
				var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(ItemConst.BuyPowerItemId);
				e_nameTxt.text = GameUtils.GetQualityColorTxt(ConfigCenter.ItemLanguageCfgColl.GetDataById(itemCfg.Id).Name, itemCfg.Qlt);
				
				e_descTxt.text = string.Format( ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText3), DataCenter.AdventureData.MainChapterPowerItemAdd);

				baseUI.SetImageSprite(e_itemIconImg, GameConst.IconItemPath, itemCfg.Icon);
				if (DataCenter.BagData.GetItemNum(ItemConst.BuyPowerItemId) < 1)
					e_itemNumTxt.text = string.Format("<color=" + GameConst.Red1Color + ">{0}</color>", 1);
				else
					e_itemNumTxt.text = "1";
				e_itemGo.SetActive(true);
				e_functionFlagGo.SetActive(false);
				e_confirmBtn.gameObject.SetActive(true);
				e_finishFlagGo.SetActive(false);
			}
			else if (BuyType == BuyPowerType.ByDiamond)
			{
				rewardCell.Refresh((int)RewardType.Item, ItemConst.BattlePowerItemId, 0);
				var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(ItemConst.BattlePowerItemId);
				e_confitmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText7);
				e_nameTxt.text = GameUtils.GetQualityColorTxt(ConfigCenter.ItemLanguageCfgColl.GetDataById(itemCfg.Id).Name, itemCfg.Qlt);
				e_descTxt.text = string.Format( ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText4), DataCenter.AdventureData.MainChapterPowerBuyAdd);
				var itemCfg2 = ConfigCenter.ItemCfgColl.GetDataById(ItemConst.DiamondId);
				baseUI.SetImageSprite(e_itemIconImg, GameConst.IconItemPath, itemCfg2.Icon);
				e_itemNumTxt.text = DataCenter.AdventureData.GetDiamondBuyPowerCost().ToString();
				e_itemGo.SetActive(true);
				e_functionFlagGo.SetActive(false);
				e_finishTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText9);
				bool canBuy = DataCenter.AdventureData.CanBuyPowerByDiamond();
				e_finishFlagGo.SetActive(!canBuy);
				e_confirmBtn.gameObject.SetActive(canBuy);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(btnRft);
		}

		protected override void OnConfirmBtn()
		{
			if (BuyType == BuyPowerType.GoShop)
			{
				// GameUtils.ShowToast("跳转到商店");
				MainController.Instance.ClosePowerUI();
                GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Shop, (int)SubShopTabType.GuildShop, 0);
            }
			else if (BuyType == BuyPowerType.ByItem)
			{
				long num = DataCenter.BagData.GetItemNum(ItemConst.BuyPowerItemId);
				if (num < 1)
				{
					GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
					return;
				}
				AdventureController.Instance.SendReqExchangePowerMainLevel(1);
			}
			else if (BuyType == BuyPowerType.ByDiamond)
			{
				if (!DataCenter.AdventureData.CanBuyPowerByDiamond())
				{
					GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText9));
					return;
				}
				int cost = DataCenter.AdventureData.GetDiamondBuyPowerCost();
				long num = DataCenter.BagData.GetItemNum(ItemConst.DiamondId);
				if (cost > num)
				{
					GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon4));
					return;
				}
				AdventureController.Instance.SendReqBuyPowerMainLevel();
			}
		}
		
	}
}

#endif  // [disabled]
