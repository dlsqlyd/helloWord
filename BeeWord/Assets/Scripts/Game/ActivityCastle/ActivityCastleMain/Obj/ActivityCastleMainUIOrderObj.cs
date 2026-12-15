using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
using SP.Base;
using Qd.Proto;
using Google.Protobuf;
using System;

namespace Slot.Game
{
	public class ActivityCastleMainUIOrderObj : ActivityCastleMainUIOrderObjBase
	{
        private ActivityCastleDataHub dataHub => DataCenter.ActivityCastleData;
        private RechargeCfg rechargeCfg;

        private List<ActivityCastleOrderEntity> orderList;

        public override void Init()
        {
            base.Init();
            AdaptUI();
        }

        private void AdaptUI()
        {
            var scrollRect = e_orderScroll.GetComponent<ScrollRect>();
            var rectScroll = e_orderScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            float safeHeight = GameUtils.GetSafeHeight();
            float offset = safeHeight <= 0 ? 0 : 100;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y) - offset);
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y) - offset);
        }

        public override void Refresh()
        {
            gameObject.GetComponent<UISortObjHelper>()?.SortObjList(baseUI.BaseCanvas.sortingOrder);
        }

        public override void RefreshContent()
        {
            rechargeCfg = ConfigCenter.RechargeCfgColl.GetData(r => r.ActType == (int)RechargeActType.ActCastleOrder);
            if (rechargeCfg == null) RELog.LogError($"RechargeCfg is null and RechargeType = {(int)RechargeActType.ActCastleOrder}");
            RefreshTexts();
            RefreshBuyBtn();
            RefreshScoreNum();

            orderList = dataHub.GetOrderEntities();
            int idx = GetLocateScrollPos();
            e_orderScroll.ClearCacheData();
            e_orderScroll.RefillCells(orderList.Count, idx);

            ActivityController.Instance.SendSyncScoreCastle();
        }

        private void RefreshTexts()
        {
            // e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCastleFightText23);
            // e_boughtTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips9);
            // e_normalTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips10);
            // e_advanceTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips11);
            GameUtils.SetLanImage(baseUI, e_languageImg, "activity_castle2");
        }

        private void RefreshBuyBtn()
        {
            e_boughtTxt.gameObject.SetActive(dataHub.isBuyVip);
            e_buyBtn.gameObject.SetActive(!dataHub.isBuyVip);
            if (!dataHub.isBuyVip)
            {
                e_priceTxt.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId);
            }
        }


        // 刷新线索点数数量
        private void RefreshScoreNum()
        {
            long num = DataCenter.BagData.GetItemNum(ItemConst.ActCastleScore);
            e_itemNumTxt.text = GameUtils.Num2Str(num);
        }

        private void RefreshRemainTime()
        {
            string formatTime = GameUtils.FormatTime(dataHub.Cd);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
            e_timeTxt.text = time;
        }


        // 定位
        private int GetLocateScrollPos()
        {
            int getNormalIdx = -1;
            int getVipIdx = -1;
            int notArriveIdx = -1;
            for (int i = 0; i < orderList.Count; i++)
            {
                var entitiy = orderList[i];
                if (entitiy.state == ActAgencyRewardState.CanGet && getNormalIdx < 0) getNormalIdx = i;
                if (entitiy.state == ActAgencyRewardState.GotNormal && getVipIdx < 0) getVipIdx = i;
                if (entitiy.state == ActAgencyRewardState.NotArrive && notArriveIdx < 0) notArriveIdx = i;
            }

            int idx = getNormalIdx < 0 ? getVipIdx : getNormalIdx;
            if (dataHub.isBuyVip && getVipIdx >= 0 && getVipIdx < getNormalIdx) idx = getVipIdx;
            if (notArriveIdx < 0) notArriveIdx = 0;
            if (idx < 0) idx = notArriveIdx;
            return idx;
        }

        protected override void OnOrderScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityCastleMainUIOrderCell;
            cell.Init();
            cell.SetParentUI(baseUI);
        }

        protected override void OnOrderScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ActivityCastleMainUIOrderCell;
            if (idx >= orderList.Count) cell.gameObject.SetActive(false);
            else
            {
                var data = orderList[idx];
                cell.gameObject.SetActive(true);
                cell.Refresh(data, rechargeCfg);
            }
        }

        protected override void OnItemIconBtn()
        {
            RectTransform iconRtf = (RectTransform)e_itemIconBtn.transform;
            CommonPopUIController.Instance.OpenIconTips(iconRtf.position, ItemConst.ActCastleScore);
        }

        protected override void OnBuyBtn()
        {
            PayController.Instance.Pay(rechargeCfg.Id);
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncScoreCastle, HandleRspSyncScoreCastle);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspCastlePassReward, HandleRspCastlePassReward);

        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncScoreCastle, HandleRspSyncScoreCastle);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspCastlePassReward, HandleRspCastlePassReward);
        }

        private void HandleTimeTick()
        {
            RefreshRemainTime();
        }

        private void HandleItemNumChange(int itemId)
        {
            if (itemId == ItemConst.ActCastleScore)
            {
                RefreshScoreNum();
                e_orderScroll.RefreshAll();
            }
        }

        private void HandlePayReward(int id, Rewards rewards)
        {
            if (id == rechargeCfg?.Id)
            {
                RefreshBuyBtn();
                e_orderScroll.RefreshAll();

                GameUtils.ShowServerRewards(rewards);
            }
        }

        private void HandleRspSyncScoreCastle(IMessage message)
        {
            var data = message as RspSyncScoreCastle;
            if (data.Status == 0)
            {
                RefreshScoreNum();
                e_orderScroll.RefreshAll();
            }
        }

        private void HandleRspCastlePassReward(IMessage message)
        {
            var data = message as RspCastlePassReward;
            if (data.Status != 0) return;
            RefreshScoreNum();
            e_orderScroll.RefreshAll();
        }
    }
}
