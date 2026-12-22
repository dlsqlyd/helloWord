#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using SP.Base;
using Slot.Data;

namespace Slot.Game
{
	public class CommonActivityGiftObj : CommonActivityGiftObjBase
	{
        public enum GiftBuyState
        {
            Buying,
            SoldOut,
        }

        public UIPreRewardsObj RewardsScrollRect;

        private RechargeCfg rechargeCfg;
        private PackageCfg packageCfg;
        private GiftBuyState giftState;
        private int remainBuyTimes;
        private ActivityType activityType;
        private ShopGoodsGetType pkgBuyType;

        public override void Init()
        {
            base.Init();
            RewardsScrollRect.baseUI = baseUI;
            RewardsScrollRect.Init();
        }

        public void Refresh(RechargeCfg rechargeCfg, PackageCfg packageCfg, ActivityType actType, int buyTimes)
        {
            this.rechargeCfg = rechargeCfg;
            this.packageCfg = packageCfg;
            activityType = actType;

            int limitTimes = packageCfg.BuyLimit;
            remainBuyTimes = Mathf.Clamp(limitTimes - buyTimes, 0, limitTimes);
            giftState = buyTimes >= limitTimes ? GiftBuyState.SoldOut : GiftBuyState.Buying;
            int pkgRechargeId = packageCfg.RechargeId;
            pkgBuyType = pkgRechargeId <= 0 ? (ShopGoodsGetType)pkgRechargeId : ShopGoodsGetType.Money;
            RefreshTexts();
            RefreshBG();
            RefreshScrollRect();
            RefreshLimitNum();
            RefreshBtn();
            RefreshGoodsName();
        }

        private void RefreshBG()
        {
            e_gotBgGo.gameObject.SetActive(giftState == GiftBuyState.SoldOut);
            e_normalBgGo.gameObject.SetActive(giftState != GiftBuyState.SoldOut);
        }

        private void RefreshTexts()
        {
            // e_freeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips4);
            // e_freeAdBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips4);
        }

        private void RefreshScrollRect()
        {
            RewardsScrollRect.RefreshRewards(packageCfg.Reward, false, false);
        }

        private void RefreshLimitNum()
        {
            // e_limitTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips3, remainBuyTimes, packageCfg.BuyLimit);
        }

        private void RefreshBtn()
        {
            e_buyBtn.gameObject.SetActive(pkgBuyType == ShopGoodsGetType.Money && giftState == GiftBuyState.Buying);
            e_freeBtn.gameObject.SetActive(pkgBuyType == ShopGoodsGetType.Free && giftState == GiftBuyState.Buying);
            e_freeAdBtn.gameObject.SetActive(pkgBuyType == ShopGoodsGetType.WatchAds && giftState == GiftBuyState.Buying);
            e_gotGo.SetActive(giftState == GiftBuyState.SoldOut);
            if (PayController.Instance.IsIOSExamine)
			{
				e_freeAdBtn.gameObject.SetActive(false);
			}
            e_gotTxt.text = string.Empty;

            bool showMarkNode = giftState == GiftBuyState.Buying && pkgBuyType == ShopGoodsGetType.Money && !string.IsNullOrEmpty(packageCfg.Value);
            e_priceMarkGo.SetActive(showMarkNode);
            // e_priceMarkTxt.text = showMarkNode ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySevenDay3, packageCfg.Value) : string.Empty;

            if (giftState == GiftBuyState.SoldOut)
            {
                // e_gotTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips5);
                return;
            }

            if (pkgBuyType == ShopGoodsGetType.Money)
            {
                e_buyBtnTxt.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId);
            }
        }

        private void RefreshGoodsName()
        {
            var languageCfg = ConfigCenter.PackageLanguageCfgColl.GetDataById(packageCfg.Id);
            if (languageCfg == null)
            {
                RELog.LogError($"PackageLanguageCfg is null, and cfgID = {packageCfg.Id}, please check !!!");
                return;
            }
            e_titleTxt.text = languageCfg.PayName;
        }

        private void SendDrawFreeGift()
        {
            if (activityType == ActivityType.Shadow)
            {
                ActivityShadowController.Instance.SendReqDrawFreeShadow(packageCfg.Id);
            }
            else if (activityType == ActivityType.SummonStandard)
            {
                ActivityController.Instance.SendReqSummonStandardFreePkg(packageCfg.Id);
            }
            else
            {
                ActivityController.Instance.SendDrawFreePkgAct(packageCfg.Id, activityType);
            }
        }

        protected override void OnBuyBtn()
        {
            PayController.Instance.Pay(rechargeCfg.Id);
        }

        protected override void OnFreeBtn()
        {
            SendDrawFreeGift();
        }

        // 看广告
        protected override void OnFreeAdBtn()
        {
            // 判断是否有免广告特权
            if (DataCenter.MonthCardData.AdCardIsBuy)
            {
                SendDrawFreeGift();
                return;
            }

            AdsController.Instance.ShowRewardAds($"ads_activity_gift_buy_{activityType}_{packageCfg.Id}", () =>
            {
                SendDrawFreeGift();
            });
        }
    }
}

#endif  // [disabled]
