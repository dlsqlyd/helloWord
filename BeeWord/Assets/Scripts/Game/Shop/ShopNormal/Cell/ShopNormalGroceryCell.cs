using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ShopNormalGroceryCell : BaseCell
	{
		public Image e_qualityBg;
		public UIClickEvent e_icon;
		public TextMeshProUGUI e_nameTxt;
		public TextMeshProUGUI e_limitTxt;
		public TextMeshProUGUI e_soldOutTxt;
		public UIClickEvent e_buyBtn;
		public Image e_priceIconImg;
		public TextMeshProUGUI e_priceTxt;
		public GameObject e_adsIconGo;
		public TextMeshProUGUI e_receiveTxt;
		public TextMeshProUGUI e_numTxt;
		public TextMeshProUGUI e_saleTxt;
		
		private ShopCfg shopCfg;
		private int buyTimes;
		private ShopType shopType;
		private UIEffect effect;
		private string curEffectName;
		private int goodsIndex;
		
		public void Init()
		{
		}
		
		public void Refresh(ShopCfg shopCfg, int buyTimes, int goodsIndex, ShopType shopType)
		{
			this.shopCfg = shopCfg;
			this.buyTimes = buyTimes;
			this.goodsIndex = goodsIndex;
			this.shopType = shopType;
			if (shopCfg.Discount==0)
			{
				e_saleTxt.transform.parent.gameObject.SetActive(false);
			}
			else
			{
				e_saleTxt.transform.parent.gameObject.SetActive(true);
				e_saleTxt.text = $"-{shopCfg.Discount}%";
			}
			e_icon.AddClickListener(OnClickIcon);
			RefreshLang();
			RefreshCellData();
			RefreshBtn();
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_buyBtn.transform as RectTransform);
			var itemIcon = ConfigCenter.ItemCfgColl.GetDataById(shopCfg.Item[0].Id).Icon;
			baseUI.SetImageSprite(e_icon.GetComponent<Image>(), GameConst.IconItemPath, itemIcon);
		}

		private void RefreshLang()
		{
			e_receiveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon3);
			e_soldOutTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon4);
		}
		
		private void RefreshCellData()
		{
			var str = shopType switch
			{
				ShopType.Grocery => ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon2),
				ShopType.Guild => ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips34),
				ShopType.Arena => ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips34),
				_ => ""
			};
			var limit = shopType switch
			{
				ShopType.Grocery => shopCfg.Limit,
				ShopType.Guild => shopCfg.LimitWeek,
				ShopType.Arena => shopCfg.LimitWeek,
				_ => 0
			};
			string color = limit - buyTimes > 0 ? GameConst.Green3Golor : GameConst.Red1Color;
			e_limitTxt.text = string.Format(str, $"<color={color}>{limit - buyTimes}</color>", limit);
			
			var goodsType = shopCfg.Item[0].Type;
			var goodsId = shopCfg.Item[0].Id;
			var goodsNum = shopCfg.Item[0].Count;
			e_numTxt.text = $"{GameUtils.Num2Str(goodsNum)}";
			var qlt = ConfigCenter.ItemCfgColl.GetDataById(goodsId).Qlt;
			e_nameTxt.text = GameUtils.GetQualityColorTxt(GameUtils.GetRewardName(goodsId, goodsType), qlt);
			baseUI.SetImageSprite(e_qualityBg, GameConst.ImageShopPath, $"shop_quality_{qlt}");
		}
		
		private void OnClickIcon()
		{
			RectTransform iconRtf = (RectTransform)e_icon.transform;
			CommonPopUIController.Instance.OpenIconTips(iconRtf.position, shopCfg.Item[0].Id);
		}
		
		private void RefreshBtn()
		{
			var roleLv = DataCenter.RoleData.RoleLv;
			var isUnlock = roleLv >= shopCfg.FunctionOpen;
			var limit = shopType switch
			{
				ShopType.Grocery => shopCfg.Limit,
				ShopType.Guild => shopCfg.LimitWeek,
				ShopType.Arena => shopCfg.LimitWeek,
				_ => 0
			};
			var hasBuyTimes = buyTimes < limit;
			e_buyBtn.gameObject.SetActive(isUnlock && hasBuyTimes);
			e_buyBtn.AddClickListener(OnBuyBtn);
			
			// e_unlockTxt.gameObject.SetActive(!isUnlock);
			e_soldOutTxt.gameObject.SetActive(isUnlock && !hasBuyTimes);
			// if (!isUnlock)
			// {
			// 	e_unlockTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon8, shopCfg.FunctionOpen);
			// 	return;
			// }
			if (!hasBuyTimes)
			{
				return;
			}
		
			// e_consumeIconImg.gameObject.SetActive(true);
			e_soldOutTxt.gameObject.SetActive(false);
			e_soldOutTxt.text = string.Empty;
			if (shopCfg.BuyType == (int)ShopPaymentMode.Ads) // 广告
			{
				e_priceIconImg.gameObject.SetActive(false);
				e_priceTxt.gameObject.SetActive(false);
				e_adsIconGo.SetActive(true);
				// baseUI.SetImageSprite(e_consumeIconImg, GameConst.ImageCommonPath, "common_icon_ad");
				// e_consumeNumTxt.text = $"<color={GameConst.Green3Golor}>{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips4)}</color>";
				// e_consumeIconImg.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
			}
			else if (shopCfg.BuyType == (int)ShopPaymentMode.Free) // 免费
			{
				// e_consumeIconImg.gameObject.SetActive(false);
				// e_consumeNumTxt.text =  $"<color={GameConst.Green3Golor}>{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips4)}</color>";
			}
			else
			{
				e_priceIconImg.gameObject.SetActive(true);
				e_priceTxt.gameObject.SetActive(true);
				e_adsIconGo.SetActive(false);
				// e_consumeIconImg.transform.localScale = new Vector3(1f, 1f, 1f);
				var ownCount = GameUtils.GetShopConsumeOwnCount(shopCfg.BuyType);
				var color = ownCount >= shopCfg.PriceDimond ? GameConst.Green3Golor : GameConst.Red1Color;
				e_priceTxt.text = $"<color={color}>{GameUtils.Num2Str(shopCfg.PriceDimond)}</color>";
				var itemIcon = ConfigCenter.ItemCfgColl.GetDataById(shopCfg.BuyType).Icon;
				baseUI.SetImageSprite(e_priceIconImg, GameConst.IconItemPath, itemIcon);
			}
		}
		
		private void OnBuyBtn()
		{
			if (DataCenter.RoleData.RoleLv < shopCfg.FunctionOpen)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon8, shopCfg.FunctionOpen));
				return;
			}
			if (shopCfg.BuyType == (int)ShopPaymentMode.Ads) //广告
			{
				// 判断是否有免广告特权
				if (DataCenter.MonthCardData.AdCardIsBuy)
				{
					ShopController.Instance.SendShopBuy(shopCfg.Type, shopCfg.Id);
				}
				else
				{
					AdsController.Instance.ShowRewardAds("ads_grocery_shop_buy_" + shopCfg.Id, () =>
					{
						RELog.Log(" === ads normal shop buy ads callback success");
						ShopController.Instance.SendShopBuy(shopCfg.Type, shopCfg.Id);
					});
				}
			}
			else if (shopCfg.BuyType == (int)ShopPaymentMode.Free) //免费
			{
				ShopController.Instance.SendShopBuy(shopCfg.Type, shopCfg.Id);
			}
			else
			{
				if (DataCenter.BagData.GetItemNum(shopCfg.BuyType) < shopCfg.PriceDimond)
				{
					GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon5));
					return;
				}
				ShopController.Instance.OpenShopBuyMultiUI(shopCfg, goodsIndex, buyTimes);
			}
		}
	}
}
