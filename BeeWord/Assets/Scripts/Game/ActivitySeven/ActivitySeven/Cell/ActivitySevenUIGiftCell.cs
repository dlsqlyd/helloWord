using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using SP.Base;

namespace Slot.Game
{
	public class ActivitySevenUIGiftCell : ActivitySevenUIGiftCellBase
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
        private bool bFreeCell;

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
            bFreeCell = packageCfg.RechargeId == (int)ShopGoodsGetType.Free;
            RefreshBG();
            RefreshScrollRect();
            RefreshLimitNum();
            RefreshBtn();
            RefreshGoodsName();
        }

        private void RefreshBG()
        {
            //e_bgGotGo.gameObject.SetActive(giftState == GiftBuyState.SoldOut);
            //e_normalBgImg.gameObject.SetActive(giftState != GiftBuyState.SoldOut);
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
            e_buyBtn.gameObject.SetActive(!bFreeCell && giftState == GiftBuyState.Buying);
            e_freeBtn.gameObject.SetActive(bFreeCell && giftState == GiftBuyState.Buying);
            e_gotTxt.text = string.Empty;

            bool showMarkNode = giftState == GiftBuyState.Buying && !bFreeCell && !string.IsNullOrEmpty(packageCfg.Value);
            e_priceMarkGo.SetActive(showMarkNode);
            // e_priceMarkTxt.text = showMarkNode ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySevenDay3, packageCfg.Value) : string.Empty;

            if (giftState == GiftBuyState.SoldOut)
            {
                // e_gotTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips5);
                return;
            }

            if (bFreeCell)
            {
                // e_freeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips4);
            }
            else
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

        protected override void OnBuyBtn()
        {
            PayController.Instance.Pay(rechargeCfg.Id);
        }

        protected override void OnFreeBtn()
        {
            ActivityController.Instance.SendDrawActivFreePkgAct(packageCfg.Id);
        }

    }
}
