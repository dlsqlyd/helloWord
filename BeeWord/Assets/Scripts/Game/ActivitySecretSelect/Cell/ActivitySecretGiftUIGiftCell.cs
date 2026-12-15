using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using SP.Base;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class ActivitySecretGiftUIGiftCell : ActivitySecretGiftUIGiftCellBase
	{
        private enum GiftBuyState
        {
            Buy,
            SoldOut,
        }

        public UIPreRewardsObj rewardsObj;

        private RechargeCfg rechargeCfg;
        private PackageCfg packageCfg;
        private GiftBuyState giftState;
        private int remainBuyTimes;
        private ActivityType activityType;
        private ShopGoodsGetType goodsType;

        public override void Init()
        {
            base.Init();
            rewardsObj.Init();
            rewardsObj.baseUI = baseUI;
        }

        public void Refresh(RechargeCfg rechargeCfg, PackageCfg packageCfg, ActivityType actType, int buyTimes)
        {
            this.rechargeCfg = rechargeCfg;
            this.packageCfg = packageCfg;
            activityType = actType;

            int limitTimes = packageCfg.BuyLimit;
            remainBuyTimes = Mathf.Clamp(limitTimes - buyTimes, 0, limitTimes);
            giftState = buyTimes >= limitTimes ? GiftBuyState.SoldOut : GiftBuyState.Buy;
            goodsType = (ShopGoodsGetType)packageCfg.RechargeId;
            RefreshBG();
            RefreshRewards();
            RefreshLimitNum();
            RefreshBtn();
            RefreshGoodsName();
        }

        private void RefreshBG()
        {
            e_gotBgGo.gameObject.SetActive(giftState == GiftBuyState.SoldOut);
            // e_normalBgGo.gameObject.SetActive(giftState != GiftBuyState.SoldOut);
        }

        private void RefreshRewards()
        {
            rewardsObj.RefreshRewards(packageCfg.Reward, false, false);
        }

        private void RefreshLimitNum()
        {
            bool bShowFree = goodsType == ShopGoodsGetType.Free || goodsType == ShopGoodsGetType.WatchAds;
            // string str = ConfigCenter.GetGlobalString(bShowFree ? GlobalLanguageId.ConfShopText1 : GlobalLanguageId.ConfShopTips3);
            // e_limitTxt.text = string.Format(str, remainBuyTimes, packageCfg.BuyLimit);
        }

        private void RefreshBtn()
        {
            e_buyBtn.gameObject.SetActive(giftState == GiftBuyState.Buy);
            e_adGo.SetActive(goodsType == ShopGoodsGetType.WatchAds && giftState == GiftBuyState.Buy);
            // e_effectGo.gameObject.SetActive(goodsType == ShopGoodsGetType.Free);
            e_soldOutTxt.text = string.Empty;
            e_receiveTxt.text = string.Empty;
            e_priceTxt.text = string.Empty;
            e_adFreeTxt.text = string.Empty;

            e_soldOutGo.SetActive(giftState == GiftBuyState.SoldOut);
            if (giftState == GiftBuyState.SoldOut)
            {
                // e_soldOutTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips5);
                return;
            }

            if (goodsType == ShopGoodsGetType.Free)
            {
                // e_priceTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips4);
            }
            else if (goodsType == ShopGoodsGetType.WatchAds)
            {
                // e_adFreeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask9);
            }
            else
            {
                e_priceTxt.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId);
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
            e_giftNameTxt.text = languageCfg.PayName;
        }

        public void OnInstantiateCell(BaseCell baseCell)
        {
            var rewardCell = baseCell as RewardCell;
            rewardCell.InitShowTipsClickListener();
            rewardCell.SetParentUI(baseUI);
        }

        public void OnRefreshCell(int dataIndex, BaseCell baseCell)
        {
            var rewardCell = baseCell as RewardCell;
            var rewardList = packageCfg.Reward;

            rewardCell.Refresh(rewardList[dataIndex]);
        }

        protected override void OnBuyBtn()
        {
            if (goodsType == ShopGoodsGetType.Free)
            {
                ActivityController.Instance.SendDrawFreePkgAct(packageCfg.Id, activityType);
            }
            else if (goodsType == ShopGoodsGetType.WatchAds)
            {
                // 判断是否有免广告特权
                if (DataCenter.MonthCardData.AdCardIsBuy)
                {
                    ActivityController.Instance.SendDrawFreePkgAct(packageCfg.Id, activityType);
                }
                else
                {
                    AdsController.Instance.ShowRewardAds("ads_act_secret_gift_buy_" + packageCfg.Id, () =>
                    {
                        RELog.Log(" === ads secret gift buy ads callback success");
                        ActivityController.Instance.SendDrawFreePkgAct(packageCfg.Id, activityType);
                    });
                }
            }
            else
            {
                PayController.Instance.Pay(rechargeCfg.Id);
            }
        }
    }
}
