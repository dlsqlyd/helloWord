using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class ActivityCastleMainUIOrderCell : ActivityCastleMainUIOrderCellBase
	{
        public RewardCell baseRewardObj;
        public UIPreRewardsObj vipRewardObj;
        public UIEffect EffectGo;

        private ActivityCastleOrderEntity orderEntity;
        private RechargeCfg rechargeCfg;
        private ActivityCastleDataHub dataHub => DataCenter.ActivityCastleData;

        public override void Init()
        {
            base.Init();
            baseRewardObj.InitShowTipsClickListener();
            baseRewardObj.SetParentUI(baseUI);
            baseRewardObj.InitShowTipsClickListener();

            vipRewardObj.Init();
            vipRewardObj.baseUI = baseUI;
        }

        public void Refresh(ActivityCastleOrderEntity entity, RechargeCfg rechargeCfg)
        {
            orderEntity = entity;
            this.rechargeCfg = rechargeCfg;
            e_lvTxt.text = entity.conditionVal.ToString();
            RefreshBtnBuy();
            RefreshBaseReward();
            RefreshVipReward();
        }

        private void RefreshBtnBuy()
        {
            e_receivedTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips12);
            e_receivedGo.gameObject.SetActive(orderEntity.state == ActAgencyRewardState.GotVip);
            e_receiveBtn.gameObject.SetActive(orderEntity.state != ActAgencyRewardState.GotVip);
            bool bShowEffect = orderEntity.state == ActAgencyRewardState.CanGet || (dataHub.isBuyVip && orderEntity.state == ActAgencyRewardState.GotNormal);
            EffectGo.gameObject.SetActive(bShowEffect);

            // 领取或者继续领取
            string str = "";
            if (orderEntity.state == ActAgencyRewardState.GotNormal)
            {
                str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips13);
            }
            else
            {
                // str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask9);
            }

            bool bGrey = orderEntity.state == ActAgencyRewardState.NotArrive;
            e_receiveGreyGo.gameObject.SetActive(bGrey);
            if (bGrey)
            {
                e_receiveTxt.text = $"<color={GameConst.Grey8Golor}>{str}</color>";
            }
            else
            {
                e_receiveTxt.text = str;//$"<color={GameConst.GroilColor}>{str}</color>";
            }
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

        protected override void OnReceiveBtn()
        {
            if (orderEntity.state == ActAgencyRewardState.NotArrive)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySevenDay10));
            }
            else if (orderEntity.state == ActAgencyRewardState.CanGet)
            {
                if (dataHub.isBuyVip)
                {
                    ActivityController.Instance.SendCastlePassReward(orderEntity.battlepassCfg.RewardLv, 2, orderEntity.CfgId);
                }
                else
                {
                    ActivityController.Instance.SendCastlePassReward(orderEntity.battlepassCfg.RewardLv, 1, orderEntity.CfgId);
                }
            }
            else if (orderEntity.state == ActAgencyRewardState.GotNormal)
            {
                if (dataHub.isBuyVip)
                {
                    ActivityController.Instance.SendCastlePassReward(orderEntity.battlepassCfg.RewardLv, 2, orderEntity.CfgId);
                }
                else
                {
                    PayController.Instance.Pay(rechargeCfg.Id);
                }
            }
        }
    }
}
