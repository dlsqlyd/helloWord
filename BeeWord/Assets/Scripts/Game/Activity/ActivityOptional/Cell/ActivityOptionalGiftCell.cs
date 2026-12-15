using Slot.Config;
using SP.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Slot.Data;
using SP.Base;
using System.Collections.Generic;

namespace Slot.Game
{
    public class ActivityOptionalGiftCell : BaseCell
    {
        private enum GiftBuyState
        {
            Buying,
            SoldOut,
        }

        public GameObject CellBGGot;
        public GameObject CellBGNormal;
        public TextMeshProUGUI BuyLimitText;
        public TextMeshProUGUI GoodsName;
        public TextMeshProUGUI SoldOutText;
        public GameObject SoldOutNode;
        //public GameObject BtnBuyEffectNode;
        public UIClickEvent BtnBuy;
        public UIClickEvent BtnChoose;
        public TextMeshProUGUI BtnBuyText;
        public TextMeshProUGUI BtnChooseText;
        public REScrollRectCommon RewardsScrollRect;

        private ScrollRect scrollRect;
        private RechargeCfg rechargeCfg;
        private PackageCfg packageCfg;

        private bool bFreeCell;

        private ActivityOptionalDataHub dataHub => DataCenter.ActivityOptionalData;
        private GiftBuyState giftState;
        private int remainBuyTimes;
        private List<ActOptionalRewardEntity> rewardEntities;
        private bool bHaveEmpty; // 是否有空余位置  没有自选礼包的一定不会有空位置

        public void OnInstantiate()
        {
            BtnBuy.AddClickListener(OnClickBuy);
            BtnChoose.AddClickListener(OnClickChoose);
            RewardsScrollRect.SetOnInstantiateCellAction(OnInstantiateCell);
            RewardsScrollRect.SetRefreshAction(OnRefreshCell);
            scrollRect = RewardsScrollRect.GetComponent<ScrollRect>();
        }

        public void Refresh(PackageCfg pkgCfg)
        {
            rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(pkgCfg.RechargeId);
            if (pkgCfg.RechargeId != 0 && GameUtils.IsNull(rechargeCfg))
            {
                RELog.LogError($"RechargeCfg config is null，packageCfgId = {pkgCfg.Id}   and rechargeId = {pkgCfg.RechargeId}");
                return;
            }
            packageCfg = pkgCfg;
            bFreeCell = packageCfg.RechargeId == (int)ShopGoodsGetType.Free;
            int buyTimes = dataHub.GetShopBuyTimes(packageCfg.Id);
            int limitTimes = packageCfg.BuyLimit;
            remainBuyTimes = Mathf.Clamp(limitTimes - buyTimes, 0, limitTimes);
            giftState = buyTimes >= limitTimes ? GiftBuyState.SoldOut : GiftBuyState.Buying;

            rewardEntities = dataHub.GetEntities(pkgCfg.Id);
            for (int i = 0; i < rewardEntities.Count; i++)
            {
                var entity = rewardEntities[i];
                bHaveEmpty = entity.ChoosedIndex < 0;
                if (bHaveEmpty) 
                    break;
            }

            RefreshTexts();
            RefreshBG();
            RefreshScroll();
            RefreshLimitNum();
            RefreshBtn();
            RefreshGoodsName();
        }

        private void RefreshTexts()
        {
            // BtnChooseText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySelectionPackage3);
        }

        private void RefreshBG()
        {
            CellBGGot.gameObject.SetActive(giftState == GiftBuyState.SoldOut);
            CellBGNormal.gameObject.SetActive(giftState != GiftBuyState.SoldOut);
        }

        private void RefreshScroll()
        {
            int count = rewardEntities.Count;
            RewardsScrollRect.RefillCells(count, count);
            if (scrollRect)
                scrollRect.enabled = count >= 4;
        }

        private void RefreshLimitNum()
        {
            // string str = ConfigCenter.GetGlobalString(bFreeCell ? GlobalLanguageId.ConfShopText1 : GlobalLanguageId.ConfShopTips3);
            // BuyLimitText.text = string.Format(str, remainBuyTimes, packageCfg.BuyLimit);
        }

        private void RefreshBtn()
        {
            BtnChoose.gameObject.SetActive(false);

            BtnBuy.gameObject.SetActive(giftState == GiftBuyState.Buying);
            GameUtils.SetGrey(BtnBuy.GetComponent<Image>(), bHaveEmpty);
            GameUtils.SetGreyText(BtnBuyText, bHaveEmpty);
            //if(BtnBuyEffectNode != null)
            //    BtnBuyEffectNode.SetActive(bFreeCell && giftState == GiftBuyState.Buying);

            SoldOutNode.SetActive(giftState == GiftBuyState.SoldOut); // 买完的状态一定不会有空位置

            // if (giftState == GiftBuyState.SoldOut)
            // {
            //     SoldOutText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips5);
            //     return;
            // }

            // if (packageCfg.RechargeId == (int)ShopGoodsGetType.Free)
            // {
            //     BtnBuyText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips4);
            // }
            // else
            // {
            //     BtnBuyText.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId);
            // }
        }

        private void RefreshGoodsName()
        {
            var rechargeLanguageCfg = ConfigCenter.PackageLanguageCfgColl.GetDataById(packageCfg.Id);
            if (rechargeLanguageCfg == null)
            {
                RELog.LogError($"PackageLanguageCfg config is null，packageCfgId: {packageCfg.Id}");
                return;
            }
            GoodsName.text = rechargeLanguageCfg.PayName;
        }

        public void OnInstantiateCell(BaseCell baseCell)
        {
            var cell = baseCell as ActivityOptionalGiftRewardCell;
            cell.SetParentUI(baseUI);
            cell.OnInstantiate();
        }

        public void OnRefreshCell(int dataIndex, BaseCell baseCell)
        {
            var cell = baseCell as ActivityOptionalGiftRewardCell;
            var rewardEntity = rewardEntities[dataIndex];
            cell.Refresh(dataHub.ActType, rewardEntity);
        }

        public void OnClickBuy()
        {
            if (bHaveEmpty)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySelectionPackage2));
                return;
            }

            if (bFreeCell)
            {
                ActivityController.Instance.SendDrawFreePkgAct(packageCfg.Id, dataHub.ActType);
            }
            else
            {
                PayController.Instance.Pay(rechargeCfg.Id);
            }
        }

        private void OnClickChoose()
        {
            var entities = dataHub.GetOptionalEntities(packageCfg.Id);
            ActivityController.Instance.OpenOptionalChooseUI(dataHub.ActType, packageCfg.Id, entities);
        }
    }
}