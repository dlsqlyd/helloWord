#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using SP.Base;

namespace Slot.Game
{
	public class GuildPVPShopUIRewardCell : GuildPVPShopUIRewardCellBase
	{
		private enum GiftBuyState
        {
            Buying,
            SoldOut,
        }

		public UIPreRewardsObj rewardObj;

		private PackageCfg CurPackage;
		private RechargeCfg RechargeCfg;
		private int remainBuyTimes;
		private GiftBuyState giftState;
        private ShopGoodsGetType goodsType;

        public void Refresh(PackageCfg packageCfg, BaseUI ui)
        {
			baseUI = ui;
			CurPackage = packageCfg;
            RechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packageCfg.RechargeId);
            if (packageCfg.RechargeId > 0 && GameUtils.IsNull(RechargeCfg))
            {
                RELog.LogError($"RechargeCfg config is null，rechargeId: {packageCfg.RechargeId}  packageCfgId: {packageCfg.Id}");
                return;
            }
            goodsType = (ShopGoodsGetType)packageCfg.RechargeId;
            int buyTimes = DataCenter.GuildPVPData.GetPackageBuyTimes(packageCfg.Id);
            int limitTimes = packageCfg.BuyLimit;
            remainBuyTimes = Mathf.Clamp(limitTimes - buyTimes, 0, limitTimes);
            giftState = buyTimes >= limitTimes ? GiftBuyState.SoldOut : GiftBuyState.Buying;

            RefreshBG();
            RefreshScrollRect();
            RefreshLimitNum();
            RefreshBtn();
            RefreshGoodsName();
        }

        private void RefreshBG()
        {
            e_bgBottomGo.SetActive(giftState == GiftBuyState.SoldOut);
            e_bgTopGo.gameObject.SetActive(giftState != GiftBuyState.SoldOut);
        }

        private void RefreshScrollRect()
        {
			rewardObj.Init();
            rewardObj.baseUI = baseUI;
            rewardObj.RefreshRewards(CurPackage.Reward, false, false, -1, -1);
            // if (CurPackage.Reward.Count < 4)
            //     rewardObj.GetComponent<ScrollRect>().enabled = false;
            // else
            //     rewardObj.GetComponent<ScrollRect>().enabled = true;
        }

        private void RefreshLimitNum()
        {
            // string str = ConfigCenter.GetGlobalString(goodsType <= ShopGoodsGetType.Free ? GlobalLanguageId.ConfShopTips3 : GlobalLanguageId.ConfShopTips3); // 每日限购/限购
            // e_limitTxt.text = string.Format(str, remainBuyTimes, CurPackage.BuyLimit);
        }

        private void RefreshBtn()
        {
            e_bgTopGo.SetActive(giftState == GiftBuyState.Buying);
            e_bgBottomGo.SetActive(giftState == GiftBuyState.SoldOut);
            e_buyBtn.gameObject.SetActive(giftState == GiftBuyState.Buying);
            e_adGo.SetActive(goodsType == ShopGoodsGetType.WatchAds);
            e_soldOutTxt.text = string.Empty;
            e_priceTxt.text = string.Empty;
			e_receiveTxt.text = "";
            e_soldOutGo.SetActive(giftState == GiftBuyState.SoldOut);
            if (giftState == GiftBuyState.SoldOut)
            {
                // e_soldOutTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips5);
                return;
            }

            // e_adTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips4);

            if (goodsType > ShopGoodsGetType.Free)
            {
                e_priceTxt.text = PayController.Instance.GetLocalizePrice(RechargeCfg.PayId);
            }
        }

        private void RefreshGoodsName()
        {
            var rechargeLanguageCfg = ConfigCenter.PackageLanguageCfgColl.GetDataById(CurPackage.Id);
            if (rechargeLanguageCfg == null)
            {
                RELog.LogError($"PackageLanguageCfg config is null，packageCfgId: {CurPackage.Id}");
                return;
            }
            e_giftNameTxt.text = rechargeLanguageCfg.PayName;
        }

        protected override void OnBuyBtn()
        {
            if (goodsType <= ShopGoodsGetType.Free)
            {
                // 判断是否有免广告特权
                if (DataCenter.MonthCardData.AdCardIsBuy)
                {
                    GuildPVPController.Instance.SendReqGuildWarDrawPackage(CurPackage.Id);
                    return;
                }

                AdsController.Instance.ShowRewardAds("ads_guild_pvp_gift_pkg", () =>
                {
                    GuildPVPController.Instance.SendReqGuildWarDrawPackage(CurPackage.Id);
                });
            }
            else
            {
                PayController.Instance.Pay(RechargeCfg.Id);
            }
        }
	}
}

#endif  // [disabled]
