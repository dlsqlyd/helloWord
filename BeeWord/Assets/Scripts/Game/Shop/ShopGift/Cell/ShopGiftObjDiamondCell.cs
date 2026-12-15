using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ShopGiftObjDiamondCell : ShopGiftObjDiamondCellBase
	{
		private RechargeCfg rechargeCfg;
		private bool isFirstBuy;
		
		public void Refresh(RechargeCfg rechargeCfg, bool isFirstBuy)
		{
			this.rechargeCfg = rechargeCfg;
			this.isFirstBuy = isFirstBuy;
			RefreshDoubleTips();
			RefreshGoodsName();
			RefreshBtn();
			RefreshIcon();
		}
		
		private void RefreshDoubleTips()
		{
			e_doubleTipsGo.SetActive(isFirstBuy);
			e_doubleTips2Txt.gameObject.SetActive(isFirstBuy);
			e_doubleTips1Txt.text = "200%";
			e_doubleTips2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallPackage5);
		}

		private void RefreshGoodsName()
		{
			//string str = GameUtils.GetRewardName(ItemConst.DiamondId, (int)RewardType.Item);
			int num = isFirstBuy ? rechargeCfg.Diamonds * 2 : rechargeCfg.Diamonds;
			e_nameTxt.text = GameUtils.Num2Str(num);// + str;
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_numberLayoutRtf);
		}
    
		private void RefreshIcon()
		{
			SetImageSprite(e_iconImg, GameConst.ImageShopPath, rechargeCfg.Icon);
			e_iconImg.SetNativeSize();
		}

		private void RefreshBtn()
		{
			e_consumeTxt.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId);
		}

		protected override void OnIconBtn()
		{
			CommonPopUIController.Instance.OpenIconTips(e_iconBtn.transform.position, ItemConst.DiamondId);
		}

		protected override void OnBuyBtn()
		{
			PayController.Instance.Pay(rechargeCfg.Id);
		}
	}
}
