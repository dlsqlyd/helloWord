using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class ActivityRebateUIShopCell : ActivityRebateUIShopCellBase
	{
        public RewardCell RewardObj;

        private NormalShopCfg shopCfg;
        private int buyTimes;

        public override void Init()
        {
            base.Init();
            RewardObj.InitShowTipsClickListener();
        }

        public void Refresh(NormalShopCfg shopCfg, int buyTimes)
        {
            this.shopCfg = shopCfg;
            this.buyTimes = buyTimes;

            RefreshLimitNum();
            RefreshScoreLimit();
            RefreshGoodsName();

            RewardObj.SetParentUI(baseUI);
            RewardObj.Refresh(shopCfg.Item[0]);
        }

        private void RefreshLimitNum()
        {
            // string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips3);
            // string color = shopCfg.Limit - buyTimes > 0 ? GameConst.Green3Golor : GameConst.Red1Color;
            // e_limitTxt.text = string.Format(str, $"<color={color}>{shopCfg.Limit - buyTimes}</color>", shopCfg.Limit);
        }

        /// <summary>
        /// 刷新积分限制提示
        /// </summary>
        private void RefreshScoreLimit()
        {
            // 历史最高积分
            var score = DataCenter.ActivityRebateData.ShopScore; // 积分限制
            var limitScore = shopCfg.UnlockCondition;

            e_soldOutTxt.text = null;
            e_lockTipGo.SetActive(false);

            if (score < limitScore)
            {
                // var tipsStr = ConfigCenter.GetGlobalString(GlobalLanguageId.ActivitySuperRebate_tips5);//充值积分{0}解锁
                // e_lockTipTxt.text = string.Format(tipsStr, limitScore);
                e_lockTipGo.SetActive(true);

                e_buyBtn.gameObject.SetActive(false);
            }
            else
            {
                var isSoldOut = buyTimes >= shopCfg.Limit;
                e_buyBtn.gameObject.SetActive(!isSoldOut);
                if (isSoldOut)
                {
                    // e_soldOutTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips5);
                }
                else
                {
                    var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(shopCfg.Price[0].Id);
                    if (itemCfg != null) baseUI.SetImageSprite(e_costIconImg, GameConst.IconItemPath, itemCfg.Icon);
                    e_costNumTxt.text = GameUtils.Num2Str(shopCfg.Price[0].Count);
                }
            }
        }

        private void RefreshGoodsName()
        {
            var goods = shopCfg.Item[0];
            e_itemNameTxt.text = GameUtils.GetRewardName(goods.Id, goods.Type);
        }

        protected override void OnBuyBtn()
        {
            if (DataCenter.BagData.GetItemNum(shopCfg.Price[0].Id) < shopCfg.Price[0].Count)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ActivitySuperRebate_tips7));
                return;
            }

            ShopController.Instance.OpenShopBuyMultiUI(shopCfg, 0, buyTimes);
        }
    }
}
