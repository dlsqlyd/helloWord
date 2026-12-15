using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public class ShopGiftCell : BaseCell
    {
	    public TextMeshProUGUI e_nameTxt;
	    public TextMeshProUGUI e_limitTxt;
	    public REScrollRectBase e_rewardScroll;
	    public GameObject e_soldOutGo;
	    public TextMeshProUGUI e_soldOutTxt;
	    public UIClickEvent e_buyBtn;
	    public TextMeshProUGUI e_priceTxt;
	    public GameObject e_adsIconGo;
	    public TextMeshProUGUI e_receiveTxt;
		public GameObject NormalBgGo;
		public GameObject GotBgGo;
        
        private RechargeCfg rechargeCfg;
        private PackageCfg packageCfg;
        private int buyTimes;
        
        public void Init()
        {
	        e_buyBtn.AddClickListener(OnBuyBtn);
	        e_rewardScroll.SetOnInstantiateCellAction(OnRewardScrollInit);
	        e_rewardScroll.SetRefreshAction(OnRewardScrollRefresh);
        }
        
        public void Refresh(RechargeCfg rechargeCfg, PackageCfg packageCfg, int buyTimes)
		{
			this.rechargeCfg = rechargeCfg;
			this.packageCfg = packageCfg;
			this.buyTimes = buyTimes;
			
			e_nameTxt.text = ConfigCenter.PackageLanguageCfgColl.GetDataById(packageCfg.Id).PayName;
			RefreshScrollRect();
			RefreshLimitNum();
			RefreshBtn();
		}
		
		private void RefreshScrollRect()
		{
			e_rewardScroll.RefillCells(packageCfg.Reward.Count, packageCfg.Reward.Count);
			if (packageCfg.Reward.Count < 4)
				e_rewardScroll.GetComponent<ScrollRect>().enabled = false;
			else
				e_rewardScroll.GetComponent<ScrollRect>().enabled = true;
		}
		
		private void RefreshLimitNum()
		{
			string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon1);
			if (packageCfg.BuyLimit - buyTimes < 0)
			{
				// 如果配置表有改动且当天已经购买完的情况下，会出现负数
				e_limitTxt.text = string.Format(str, $"<color={GameConst.Red1Color}>{0}</color>", packageCfg.BuyLimit);
			}
			else
			{
				if(packageCfg.BuyLimit - buyTimes == 0)
					e_limitTxt.text = string.Format(str, $"<color={GameConst.Red1Color}>{0}</color>", packageCfg.BuyLimit);
				else
					e_limitTxt.text = string.Format(str, $"<color={GameConst.Green3Golor}>{packageCfg.BuyLimit - buyTimes}</color>", packageCfg.BuyLimit);
			}
		}
		
		private void RefreshBtn()
		{
			e_buyBtn.gameObject.SetActive(buyTimes < packageCfg.BuyLimit);
			e_soldOutTxt.text = string.Empty;
			e_receiveTxt.text = string.Empty;
			e_priceTxt.text = string.Empty;
			e_adsIconGo.SetActive(false);
			NormalBgGo.SetActive(false);
			GotBgGo.SetActive(false);


            if (buyTimes >= packageCfg.BuyLimit)
			{
				e_soldOutTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon4);
				e_soldOutGo.SetActive(true);
                GotBgGo.SetActive(true);
                return;
			}

            NormalBgGo.SetActive(true);
            e_soldOutGo.SetActive(false);
			if (!GameUtils.IsNull(rechargeCfg))
			{
				e_priceTxt.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId);
				return;
			}

			if (packageCfg.RechargeId == (int)ShopGoodsGetType.Free)
			{
				e_priceTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFree);
			}
			else if (packageCfg.RechargeId == (int)ShopGoodsGetType.WatchAds)
			{
				e_adsIconGo.SetActive(true);
				e_receiveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon3);
				LayoutRebuilder.ForceRebuildLayoutImmediate(e_adsIconGo.GetComponent<RectTransform>());
			}
		}

		protected void OnRewardScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as RewardCell;
			cell.SetParentUI(baseUI);
			cell.InitShowTipsClickListener();
		}

		protected void OnRewardScrollRefresh(int idx, BaseCell baseCell)
		{
			var cell = baseCell as RewardCell;
			bool soldOut = buyTimes >= packageCfg.BuyLimit;
            cell.Refresh(packageCfg.Reward[idx], soldOut);
		}

		protected void OnBuyBtn()
		{
			if (!GameUtils.CanGetReward(DataUtils.ConvertRewardData(packageCfg.Reward)))
			{
				return;
			}
			if (!GameUtils.IsNull(rechargeCfg))
			{
				PayController.Instance.Pay(rechargeCfg.Id);
				return;
			}
			if (packageCfg.RechargeId == (int)ShopGoodsGetType.Free)
			{
				ShopController.Instance.SendGiftFree(packageCfg.Rule, packageCfg.Id);
				return;
			}
			if (packageCfg.RechargeId == (int)ShopGoodsGetType.WatchAds)
			{
				// 判断是否有免广告特权
				if (DataCenter.MonthCardData.AdCardIsBuy)
				{
					ShopController.Instance.SendGiftFree(packageCfg.Rule, packageCfg.Id);
					return;
				}

				AdsController.Instance.ShowRewardAds("ads_gift_shop_buy_" + packageCfg.Id.ToString(), () =>
				{
					RELog.Log(" === ads gift shop buy ads callback success");
					ShopController.Instance.SendGiftFree(packageCfg.Rule, packageCfg.Id);
				});
			}
		}
    }
}