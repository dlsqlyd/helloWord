using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using System.Collections.Generic;
using SP.Base;

namespace Slot.Game
{
	public class ActivityshadowGiftUI : ActivityshadowGiftUIBase
	{
        public ActivityshadowShopObj eventGiftObj;
        public CommonBtnObj btnEvent;
        public CommonBtnObj btnGift;

        private ActivityShadowDataHub dataHub => DataCenter.ActivityShadowData;

        private List<PackageCfg> packageCfgs;

        private bool bHaveEventGift;  // 是否有流浪商人商店
        private ActivityShadowShopType curSelectType;


        public override void Init()
        {
            base.Init();
            eventGiftObj.Init();
            eventGiftObj.SetBaseUI(this);
            btnEvent.Init();
            btnGift.Init(); 
            packageCfgs = new List<PackageCfg>();
            var cfgList = ConfigCenter.PackageCfgColl.GetDataByRule((int)PackageRuleType.ActShadowGift);
            if (cfgList == null)
            {
                RELog.LogError($"PackageCfg is null，rule = {(int)PackageRuleType.ActShadowGift}");
                return;
            }
            for (int i = 0; i < cfgList.Count; i++)
            {
                packageCfgs.Add(cfgList[i]);
            }
            packageCfgs.Sort((a, b) => a.Num.CompareTo(b.Num));

            AdaptUI();
        }

        private void AdaptUI()
        {
            var rectPaper = e_bgPaperGo.GetComponent<RectTransform>();

            float bgPaperSizeY = rectPaper.sizeDelta.y;
            float y = GameUtils.GetAdaptHeight(bgPaperSizeY);
            rectPaper.sizeDelta = new Vector2(rectPaper.sizeDelta.x, y);

            var scrollRect = e_giftScroll.GetComponent<ScrollRect>();
            var rectScroll = e_giftScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        public override void Refresh()
        {
            bHaveEventGift = (bool)uiParams[0];
            curSelectType = bHaveEventGift ? ActivityShadowShopType.EventGift : ActivityShadowShopType.NormalGift;
            btnEvent.Refresh();
            btnGift.Refresh();
            RefreshBtnGiftTabVisible();
            RefreshPanel();
            GameUtils.SetLanImage(this, e_titleImg, "shadow_title2");
            // btnEvent.Refresh((int)ActivityShadowShopType.EventGift, GlobalLanguageId.ConfActivityShadow_Tips24, OnClickTabBtn);
            // btnGift.Refresh((int)ActivityShadowShopType.NormalGift, GlobalLanguageId.ConfActivityShadow_Tips26, OnClickTabBtn);
        }

        protected override void OnGiftScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityshadowGiftUIGiftScrollCell;
            cell.Init();
            cell.SetParentUI(this);
        }

        protected override void OnGiftScrollRefresh(int idx, BaseCell baseCell)
        {
            if (idx == packageCfgs.Count)
            {
                baseCell.gameObject.SetActive(false);
                return;
            }
            var packageCfg = packageCfgs[idx];
            baseCell.gameObject.SetActive(true);
            dataHub.GiftDic.TryGetValue(packageCfg.Id, out int buyTimes);
            var cell = baseCell as ActivityshadowGiftUIGiftScrollCell;

            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packageCfg.RechargeId);
            cell.Refresh(rechargeCfg, packageCfg, ActivityType.Shadow, buyTimes);
        }

        private void RefreshPanel()
        {
            e_shopGo.SetActive(curSelectType == ActivityShadowShopType.EventGift);
            e_normalGiftGo.SetActive(curSelectType == ActivityShadowShopType.NormalGift);
            btnEvent.Select(curSelectType == ActivityShadowShopType.EventGift);
            btnGift.Select(curSelectType == ActivityShadowShopType.NormalGift);
            if (curSelectType == ActivityShadowShopType.EventGift)
            {
                eventGiftObj.Refresh();
            }
            else
            {
                e_giftScroll.RefillCells(packageCfgs.Count);
            }
        }

        private void RefreshTime()
        {
            TryCloseEventGiftShop();
        }

        private void OnClickTabBtn(int shopType)
        {
            curSelectType = (ActivityShadowShopType)shopType;
            RefreshPanel();
        }

        private bool TryCloseEventGiftShop()
        {
            bHaveEventGift = dataHub.EventGiftCd > 0;
            RefreshBtnGiftTabVisible();
            if (!bHaveEventGift && curSelectType == ActivityShadowShopType.EventGift)
            {
                curSelectType = ActivityShadowShopType.NormalGift;
                RefreshPanel();
                return true;
            }
            return false;
        }

        private void RefreshBtnGiftTabVisible()
        {
            btnEvent.gameObject.SetActive(bHaveEventGift);
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            eventGiftObj.InitEventListener();
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTime);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreeShadow, HandleRspDrawFreeShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncShadow, HandleSyncShadow);
        }

        public override void RemoveEventListener()
        {
            eventGiftObj.RemoveEventListener();
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTime);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreeShadow, HandleRspDrawFreeShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncShadow, HandleSyncShadow);
        }

        private void HandlePayReward(int id, Rewards reward)
        {
            GameUtils.ShowServerRewards(reward);
            if (curSelectType == ActivityShadowShopType.NormalGift) e_giftScroll.RefreshAll();
        }

        private void HandleRspDrawFreeShadow(IMessage message)
        {
            var data = message as RspDrawFreeShadow;
            if (data.Status != 0 ) return;

            GameUtils.ShowServerRewards(data.Rewards);
            if (!TryCloseEventGiftShop())
            {
                if (curSelectType == ActivityShadowShopType.NormalGift) e_giftScroll.RefreshAll();
            }
        }

        private void HandleSyncShadow(IMessage message)
        {
            var data = message as RspSyncShadow;
            if (data.Status != 0 || !dataHub.Open)
            {
                return;
            }

            if (!TryCloseEventGiftShop())
            {
                if (curSelectType == ActivityShadowShopType.NormalGift) e_giftScroll.RefreshAll();
            }
        }

    }
}
