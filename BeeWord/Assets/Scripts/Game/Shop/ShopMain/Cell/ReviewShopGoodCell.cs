using Slot.Config;
using SP.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Slot.Data;

namespace Slot.Game
{
    public class ReviewShopGoodCell : BaseCell
    {
        public UIClickEvent buyBtn;
        public TextMeshProUGUI priceText;
        public TextMeshProUGUI goodsName;
        public REScrollRectCommon rewardsScrollRect;
        private RechargeCfg rechargeCfg;

        public void Refresh(RechargeCfg rechargeCfg)
        {
            this.rechargeCfg = rechargeCfg;
            RefreshScrollRect();

            var cfgList = ConfigCenter.RechargeCfgColl.GetDataByPayId(rechargeCfg.PayId);
            var cfg = cfgList[0];
            priceText.text = cfg.PriceStr;    
            goodsName.text = "" + rechargeCfg.Id;
        }

        private void RefreshScrollRect()
        {
            rewardsScrollRect.RefillCells(rechargeCfg.IOSReward.Count, 0);
        }

        public void OnInstantiateCell(BaseCell baseCell)
        {
            var rewardCell = baseCell as RewardCell;
            rewardCell.InitShowTipsClickListener();
        }

        public void OnRefreshCell(int dataIndex, BaseCell baseCell)
        {
            var rewardCell = baseCell as RewardCell;
            var rewardList = rechargeCfg.IOSReward;
            rewardCell.Refresh(rewardList[dataIndex]);
        }

        public void OnClickBuy()
        {
            PayController.Instance.Pay(rechargeCfg.Id);
        }
    }
}