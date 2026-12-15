using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class ActivityTurkeyShopObjShopCell : ActivityTurkeyShopObjShopCellBase
	{
        public RewardCell rewardCell;

        private NormalShopCfg shopCfg;
        private int buyTimes;
        private UIEffect effect;
        private string curEffectName;
        private int goodsIndex;

        public override void Init()
        {
            base.Init();
            rewardCell.SetParentUI(baseUI);
            rewardCell.InitShowTipsClickListener();
        }

        public void Refresh(NormalShopCfg shopCfg, int buyTimes, int goodsIndex = 0)
        {
            this.shopCfg = shopCfg;
            this.buyTimes = buyTimes;
            this.goodsIndex = goodsIndex;
            RefreshLimitNum();
            RefreshBtn();
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_buyBtn.transform as RectTransform);
            RefreshGoodsName();
            var reward = shopCfg.Item == null || shopCfg.Item.Count == 0 ? shopCfg.Box2Reward[goodsIndex] : shopCfg.Item[goodsIndex];
            rewardCell.Refresh(reward);

            // e_sellOutTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips5);
        }

        private void RefreshLimitNum()
        {
            // string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips3);
            // string color = shopCfg.Limit - buyTimes > 0 ? GameConst.Green3Golor : GameConst.Red1Color;
            // e_limitTxt.text = string.Format(str, $"<color={color}>{shopCfg.Limit - buyTimes}</color>", shopCfg.Limit);
        }

        private void RefreshGoodsName()
        {
            var reward = shopCfg.Item == null || shopCfg.Item.Count == 0 ? shopCfg.Box2Reward[0] : shopCfg.Item[0];
            var goodsType = reward.Type;
            var goodsId = reward.Id;
            e_nameTxt.text = GameUtils.GetRewardName(goodsId, goodsType);
        }

        private void RefreshBtn()
        {
            e_sellOutTxt.gameObject.SetActive(false);
            e_buyBtn.gameObject.SetActive(false);

            // 历史最高积分
            var score = DataCenter.ActivityTurkeyData.score;
            // 积分限制
            var limitScore = shopCfg.UnlockCondition;

            if (score < limitScore)
            {
                // var tipsStr = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText10);
                // e_lockTipTxt.text = string.Format(tipsStr, limitScore);
                // e_lockTipGo.SetActive(true);

                e_buyBtn.gameObject.SetActive(false);
            }
            else
            {
                var isSoldOut = buyTimes >= shopCfg.Limit;
                e_lockTipGo.SetActive(false);
                e_buyBtn.gameObject.SetActive(!isSoldOut);
                e_sellOutTxt.gameObject.SetActive(isSoldOut);
                if (isSoldOut)
                {
                    return;
                }

                int costId = shopCfg.Price[0].Id;
                long ownCount = DataCenter.BagData.GetItemNum(costId);
                int costVlaue = shopCfg.Price[0].Count;
                var color = ownCount >= costVlaue ? GameConst.Green3Golor : GameConst.Red1Color;
                e_consumeNumTxt.text = $"<color={color}>{GameUtils.Num2Str(costVlaue)}</color>";

                e_consumeIconImg.gameObject.SetActive(true);
                e_consumeIconImg.transform.localScale = new Vector3(1f, 1f, 1f);
                var itemIcon = ConfigCenter.ItemCfgColl.GetDataById(shopCfg.Price[0].Id).Icon;
                baseUI.SetImageSprite(e_consumeIconImg, GameConst.IconItemPath, itemIcon);
            }
        }

        protected override void OnBuyBtn()
        {
            if (DataCenter.BagData.GetItemNum(shopCfg.Price[0].Id) < shopCfg.Price[0].Count)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }
            ShopController.Instance.OpenShopBuyMultiUI(shopCfg, goodsIndex, buyTimes);
        }
    }
}
