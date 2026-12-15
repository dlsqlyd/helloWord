using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
  /*  public class ActivityagencyclueMainUIRewardScrollCell : ActivityagencyclueMainUIRewardScrollCellBase
    {
        public UIRewardObj baseRewardObj;
        public UIPreRewardsObj vipRewardObj;

        private ActivityAgencyOrderEntity orderEntity;
        private RechargeCfg rechargeCfg;
        private ActivityAgencyClueDataHub dataHub; // => DataCenter.ActivityAgencyClueData;

        public override void Init()
        {
            base.Init();
            baseRewardObj.Init();
            baseRewardObj.SetBaseUI(baseUI);
            baseRewardObj.InitShowTipsClickListener();

            vipRewardObj.Init();
            vipRewardObj.baseUI = baseUI;
        }

        public void Refresh(ActivityAgencyOrderEntity entity, RechargeCfg rechargeCfg)
        {
            orderEntity = entity;
            this.rechargeCfg = rechargeCfg;
            e_clueTxt.text = entity.conditionVal.ToString();
            RefreshBtnBuy();
            RefreshBaseReward();
            RefreshVipReward();
        }

        private void RefreshBtnBuy()
        {
            e_gotTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMercenaryBtn5);
            e_gotTxt.gameObject.SetActive(orderEntity.state == ActAgencyRewardState.GotVip);
            e_buyBtn.gameObject.SetActive(orderEntity.state != ActAgencyRewardState.GotVip);
            bool bShowEffect = orderEntity.state == ActAgencyRewardState.CanGet || (dataHub.isBuyVip && orderEntity.state == ActAgencyRewardState.GotNormal);
            e_effectGo.SetActive(bShowEffect);

            if (orderEntity.state == ActAgencyRewardState.GotNormal)
            {
                e_buyBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopWarriorOrderBtn); // 继续领取
            }
            else
            {
                e_buyBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMercenaryBtn1); // 领取
            }

            bool bGrey = orderEntity.state == ActAgencyRewardState.NotArrive;
            GameUtils.SetGrey(e_buyBtn.transform, bGrey);
            GameUtils.SetGreyText(e_buyBtnTxt, bGrey);
        }

        private void RefreshBaseReward()
        {
            var baseReward = orderEntity.normalRewards[0];
            bool bSelected = orderEntity.state == ActAgencyRewardState.GotNormal || orderEntity.state == ActAgencyRewardState.GotVip;
            bool bShowEffect = orderEntity.state == ActAgencyRewardState.CanGet;
            baseRewardObj.Refresh(baseReward, bSelected, bShowEffect);
        }

        private void RefreshVipReward()
        {
            bool bSelected = orderEntity.state == ActAgencyRewardState.GotVip;
            bool bShowEffect = dataHub.isBuyVip && (orderEntity.state == ActAgencyRewardState.CanGet || orderEntity.state == ActAgencyRewardState.GotNormal);
            vipRewardObj.SetShowCellEffect(bShowEffect);
            vipRewardObj.RefreshRewards(orderEntity.vipRewards, bSelected, false);
        }

        protected override void OnBuyBtn()
        {
            if (orderEntity.state == ActAgencyRewardState.NotArrive)
            {
            }
            else if (orderEntity.state == ActAgencyRewardState.CanGet)
            {
                if (dataHub.isBuyVip)
                {
                    ActivityController.Instance.SendAgencyClueReward(orderEntity.CfgId, 2);
                }
                else
                {
                    ActivityController.Instance.SendAgencyClueReward(orderEntity.CfgId, 1);
                }
            }
            else if (orderEntity.state == ActAgencyRewardState.GotNormal)
            {
                if (dataHub.isBuyVip)
                {
                    ActivityController.Instance.SendAgencyClueReward(orderEntity.CfgId, 2);
                }
                else
                {
                    VoucherController.Instance.GoPayProcess(rechargeCfg.Id);
                }
            }
        }

    }*/
}
