using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using SP.Base;
using Qd.Proto;
using System.Collections.Generic;
using Google.Protobuf;

namespace Slot.Game
{
    public class ActivityagencyclueMainUIOrderObj : ActivityagencyclueMainUIOrderObjBase
    {
        private ActivityAgencyClueDataHub dataHub => DataCenter.ActivityAgencyClueData;
        private RechargeCfg rechargeCfg;

        private List<ActivityAgencyOrderEntity> orderList;

        public override void Init()
        {
            base.Init();
            AdaptUI();
        }

        private void AdaptUI()
        {
            var scrollRect = e_rewardScroll.GetComponent<ScrollRect>();
            var rectScroll = e_rewardScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        public override void Refresh()
        {
            gameObject.GetComponent<UISortObjHelper>()?.SortObjList(baseUI.BaseCanvas.sortingOrder);
        }

        public override void RefreshContent()
        {
            rechargeCfg = ConfigCenter.RechargeCfgColl.GetData(r => r.ActType == (int)RechargeActType.ActAgencyOrder);
            if (rechargeCfg == null) RELog.LogError($"RechargeCfg is null and RechargeType = {(int)RechargeActType.ActAgencyOrder}");
            RefreshTexts();
            RefreshBuyBtn();
            RefreshClueNum();

            orderList = dataHub.GetOrderEntities();
            int idx = GetLocateScrollPos();
            e_rewardScroll.ClearCacheData();
            e_rewardScroll.RefillCells(orderList.Count, idx);
        }

        private void RefreshTexts()
        {
            // e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_Tips111);
            // e_boughtTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips9);
            // e_normalTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips10);
            // e_advanceTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips11);
            GameUtils.SetLanImage(baseUI, e_languageImg, "activity_agencyclue_title1");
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
        private void RefreshClueNum()
        {
            long num = DataCenter.BagData.GetItemNum(ItemConst.ActClue);
            e_itemNumTxt.text = GameUtils.Num2Str(num);
        }

        private void RefreshRemainTime()
        {
            string formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossWeekRefreshCd);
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

        protected override void OnRewardScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityagencyclueMainUIRewardCell;
            cell.Init();
            cell.SetParentUI(baseUI);
        }

        protected override void OnRewardScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ActivityagencyclueMainUIRewardCell;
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
            CommonPopUIController.Instance.OpenIconTips(iconRtf.position, ItemConst.ActClue);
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
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencyClueReward, HandleAgencyClueReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencySync, HandleAgencySync);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencyClueReward, HandleAgencyClueReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencySync, HandleAgencySync);
        }

        private void HandleTimeTick()
        {
            RefreshRemainTime();
        }

        private void HandleItemNumChange(int itemId)
        {
            if (itemId == ItemConst.ActClue)
            {
                RefreshClueNum();
                e_rewardScroll.RefreshAll();
            }
        }

        private void HandlePayReward(int id, Rewards rewards)
        {
            if (id == rechargeCfg?.Id)
            {
                RefreshBuyBtn();
                e_rewardScroll.RefreshAll();

                GameUtils.ShowServerRewards(rewards);
            }
        }

        private void HandleAgencyClueReward(IMessage message)
        {
            var data = message as RspAgencyClueReward;
            if (data.Status == 0)
            {
                e_rewardScroll.RefreshAll();
            }
        }

        private void HandleAgencySync(IMessage message)
        {
            var data = message as RspAgencySync;
            if (data.Status != 0) return;

            RefreshClueNum();
            e_rewardScroll.RefreshAll();
        }
    }
}
