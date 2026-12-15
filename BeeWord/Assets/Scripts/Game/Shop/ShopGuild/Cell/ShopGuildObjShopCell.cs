using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using SP.Base;
using Slot.Data;

namespace Slot.Game
{
	public class ShopGuildObjShopCell : ShopGuildObjShopCellBase
	{
        public RewardCell rewardCell;

        private GuildShopCfg shopCfg;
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

        public void Refresh(GuildShopCfg shopCfg, int buyTimes, int goodsIndex)
        {
            this.shopCfg = shopCfg;
            this.buyTimes = buyTimes;
            this.goodsIndex = goodsIndex;
            RefreshLimitNum();
            RefreshBtn();
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_buyBtn.transform as RectTransform);
            RefreshGoodsName();
            rewardCell.Refresh(this.shopCfg.Item[this.goodsIndex]);

            // e_sellOutTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips5);
            RefreshGuildLevelLimit();
        }

        private void RefreshLimitNum()
        {
            // string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips3);
            // string color = shopCfg.Limit - buyTimes > 0 ? GameConst.Green3Golor : GameConst.Red1Color;
            // e_limitTxt.text = string.Format(str, $"<color={color}>{shopCfg.Limit - buyTimes}</color>", shopCfg.Limit);
        }

        private void RefreshGoodsName()
        {
            var goodsType = shopCfg.Item[0].Type;
            var goodsId = shopCfg.Item[0].Id;
            e_nameTxt.text = GameUtils.GetRewardName(goodsId, goodsType);
        }

        private void RefreshGuildLevelLimit()
        {

        }

        private void RefreshBtn()
        {
            int guildLv = DataCenter.GuildData.HaveGuild ? DataCenter.GuildData.SelfGuild.Level : 0;
            bool isLock = guildLv < shopCfg.GuildLv;
            e_lockTipGo.gameObject.SetActive(isLock);
            if (isLock)
            {
                // string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS62);
                // e_lockTipTxt.text = string.Format(str, shopCfg.GuildLv);
            }

            e_buyBtn.gameObject.SetActive(!isLock && buyTimes < shopCfg.Limit);

            if (buyTimes >= shopCfg.Limit)
            {
                e_sellOutTxt.gameObject.SetActive(true);
                return;
            }

            e_consumeIconImg.gameObject.SetActive(true);
            e_sellOutTxt.gameObject.SetActive(false);
            e_consumeIconImg.transform.localScale = new Vector3(1f, 1f, 1f);
            int costId = shopCfg.PriceMedal[0].Id;
            long ownCount = DataCenter.BagData.GetItemNum(costId);
            int costVlaue = shopCfg.PriceMedal[0].Count;
            var color = ownCount >= costVlaue ? GameConst.Green3Golor : GameConst.Red1Color;
            e_consumeNumTxt.text = $"<color={color}>{GameUtils.Num2Str(costVlaue)}</color>";
            var itemIcon = ConfigCenter.ItemCfgColl.GetDataById(shopCfg.PriceMedal[0].Id).Icon;
            baseUI.SetImageSprite(e_consumeIconImg, GameConst.IconItemPath, itemIcon);
        }

        protected override void OnBuyBtn()
        {
            if (DataCenter.BagData.GetItemNum(shopCfg.PriceMedal[0].Id) < shopCfg.PriceMedal[0].Count)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }
            ShopController.Instance.OpenShopBuyMultiUI(shopCfg, goodsIndex, buyTimes);
        }
    }
}
