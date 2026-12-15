using SP.Framework;
using TMPro;
using Slot.Data;
using Qd.Proto;
using UnityEngine;
using Slot.Config;
using Google.Protobuf;
using System.Collections.Generic;

namespace Slot.Game
{
    public class UIReviewShopUI : BaseUI
    {
        public UIClickEvent closeBtn;
        public GameObject payClickMask;
        public REScrollRectCommon chargeScroll;
        public RectTransform scrollBg;
        public RectTransform scrollView;

        public override void Init()
        {
            closeBtn.AddClickListener(CloseUI);
            chargeScroll.SetOnInstantiateCellAction(OnInstantiateGoodsCell);
            chargeScroll.SetRefreshAction(OnRefreshCell);
            RefreshScrollSize();
            payClickMask.SetActive(false);
        }

        public void RefreshScrollSize()
        {
            float y = GameUtils.GetAdaptHeight(1100f);
            // scrollBg.sizeDelta = new Vector2(scrollBg.sizeDelta.x, y);

            float y1 =  GameUtils.GetAdaptHeight(1200f);
            scrollView.sizeDelta = new Vector2(scrollView.sizeDelta.x, y1);
        }    

        private void OnInstantiateGoodsCell(BaseCell baseCell)
        {
            var shopGoodCell = baseCell as ReviewShopGoodCell;
            shopGoodCell.SetParentUI(this);
            shopGoodCell.buyBtn.AddClickListener(shopGoodCell.OnClickBuy);
            shopGoodCell.rewardsScrollRect.SetOnInstantiateCellAction(shopGoodCell.OnInstantiateCell);
            shopGoodCell.rewardsScrollRect.SetRefreshAction(shopGoodCell.OnRefreshCell);
        }

        private void OnRefreshCell(int dataIndex, BaseCell baseCell)
        {
            var rechargeCfg = ConfigCenter.RechargeCfgColl.DataItems[dataIndex];
            var shopGoodCell = baseCell as ReviewShopGoodCell;
            shopGoodCell.Refresh(rechargeCfg);
        }

        public override void Refresh()
        {
            chargeScroll.RefillCells(ConfigCenter.RechargeCfgColl.DataItems.Count, 0);
        }      

        public override void InitEventListener()
        {
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.PayContainer.AddListener(PayEventType.DisableClick, HandleDisableClick);
            GameEvent.PayContainer.AddListener(PayEventType.EnableClick, HandleEnableClick);
        }

        public override void RemoveEventListener()
        {
            GameEvent.PayContainer.RemoveListener(PayEventType.DisableClick, HandleDisableClick);
            GameEvent.PayContainer.RemoveListener(PayEventType.EnableClick, HandleEnableClick);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
        }

        private void HandlePayReward(int id, Rewards reward)
        {
            GameUtils.ShowServerRewards(reward);
            RefreshScroll();
        }

        private void RefreshScroll()
        {
            chargeScroll.RefreshAll();
        }

        private void HandleDisableClick()
        {
            payClickMask.SetActive(true);
        }

        private void HandleEnableClick()
        {
            payClickMask.SetActive(false);
        }

    }
}