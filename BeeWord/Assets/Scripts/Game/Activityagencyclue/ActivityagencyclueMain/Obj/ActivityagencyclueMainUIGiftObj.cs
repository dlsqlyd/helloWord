using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
using SP.Base;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class ActivityagencyclueMainUIGiftObj : ActivityagencyclueMainUIGiftObjBase
	{
        public RewardCell selectRewardCell;
        private ActivityAgencyClueDataHub dataHub => DataCenter.ActivityAgencyClueData;

        private PackageCfg packageCfg;
        private RechargeCfg rechargeCfg;

        private List<Reward> optionRewards;

        private int optionIndex;

        public void OnEnable()
        {
            dataHub.SetSeen(true);
        }

        public override void Init()
        {
            base.Init();
            selectRewardCell.InitShowTipsClickListener();
            selectRewardCell.SetParentUI(baseUI);
        }

        public override void Refresh()
        {
            gameObject.GetComponent<UISortObjHelper>()?.SortObjList(baseUI.BaseCanvas.sortingOrder);
        }

        public override void RefreshContent()
        {
            packageCfg = dataHub.packageCfg;
            rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packageCfg.RechargeId);
            if (rechargeCfg == null) RELog.LogError($"RechargeCfg is null and RechargeId = {packageCfg.RechargeId}");
            optionIndex = dataHub.curGiftOptionIndex;
            optionRewards = dataHub.packageCfg.OptionalReward[0];
            RefreshTexts();
            RefreshOptionRewards();
            RefreshSelectReward();
            RefreshFixedReward();
            RefreshClueNum();
            RefreshLimitedTimes();
            RefreshBuyBtnTxt();
        }

        protected override void OnSelectScrollInit(BaseCell baseCell)
        {
            var rewardCell = baseCell as RewardCell;
            rewardCell.SetParentUI(baseUI);
            rewardCell.btn.AddLongClickListener(rewardCell.ShowTipsUI);
            rewardCell.btn.AddClickListener(() =>
            {
                OnClickOptionRewardCell(rewardCell);
            });
        }

        private void OnClickOptionRewardCell(RewardCell cell)
        {
            int cellDataIndex = cell.dataIndex;
            if (cellDataIndex >= optionRewards.Count) cellDataIndex = 0;
            if (optionIndex == cellDataIndex + 1) return;
            ActivityController.Instance.SendAgencyChoiceGift(packageCfg.Id, cellDataIndex + 1);
        }

        protected override void OnSelectScrollRefresh(int idx, BaseCell baseCell)
        {
            var rewardCell = baseCell as RewardCell;
            rewardCell.gameObject.SetActive(false);
            if (idx < optionRewards.Count)
            {
                rewardCell.gameObject.SetActive(true);
                rewardCell.Refresh(optionRewards[idx], optionIndex == idx + 1);
            }
        }

        protected override void OnOptionFixedScrollInit(BaseCell baseCell)
        {
            var rewardCell = baseCell as RewardCell;
            rewardCell.InitShowTipsClickListener();
            rewardCell.SetParentUI(baseUI);
        }

        protected override void OnOptionFixedScrollRefresh(int idx, BaseCell baseCell)
        {
            var rewardCell = baseCell as RewardCell;
            rewardCell.gameObject.SetActive(false);
            if (idx < packageCfg.Reward.Count)
            {
                rewardCell.gameObject.SetActive(true);
                rewardCell.Refresh(packageCfg.Reward[idx]);
            }
        }

        private void RefreshTexts()
        {
            // e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_Tips116);
            // e_clueSubTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_Tips118);
            // e_fixedRewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips31);
            // e_selectRewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips32);
            GameUtils.SetLanImage(baseUI, e_languageImg, "activity_agencyclue_title3");
        }

        private void RefreshLimitedTimes()
        {
            int curBuyTimes = dataHub.GetPackageBuyTimes(packageCfg.Id);
            int remainBuyTime = packageCfg.BuyLimit - curBuyTimes;
            if (remainBuyTime < 0) remainBuyTime = 0;
            // e_buyLimitTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips3, remainBuyTime, packageCfg.BuyLimit);
        }

        private void RefreshBuyBtnTxt()
        {
            e_buyTxt.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId);
        }

        private void RefreshClueNum()
        {
            var orderEntities = dataHub.GetOrderEntities();
            int totalClueNum = 0;
            for (int i = 0; i < orderEntities.Count; i++)
            {
                var entity = orderEntities[i];
                int conditionValue = entity.conditionVal;
                if (conditionValue > totalClueNum) totalClueNum = conditionValue;
            }

            int curOwnNum = (int)DataCenter.BagData.GetItemNum(ItemConst.ActClue);
            int needNum = curOwnNum >= totalClueNum ? 0 : (totalClueNum - curOwnNum);
            // e_clueTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_Tips117, string.Empty);
            e_clueNumTxt.text = $"*{needNum}";
        }

        private void RefreshOptionRewards()
        {
            int count = optionRewards.Count;
            e_selectScroll.RefillCells(count);
        }

        private void RefreshFixedReward()
        {
            e_optionFixedScroll.RefillCells(packageCfg.Reward.Count);
        }

        private void RefreshSelectReward()
        {
            selectRewardCell.gameObject.SetActive(optionIndex > 0);
            e_noneGo.gameObject.SetActive(optionIndex <= 0);
            if (optionIndex > 0)
            {
                var reward = optionRewards[optionIndex - 1];
                selectRewardCell.Refresh(reward);
            }
        }

        private void RefreshRemainTime()
        {
            string formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossWeekRefreshCd);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
            e_timeTxt.text = time;
        }

        protected override void OnClueImgBtn()
        {
            RectTransform iconRtf = (RectTransform)e_clueImgBtn.transform;
            CommonPopUIController.Instance.OpenIconTips(iconRtf.position, ItemConst.ActClue);
        }

        protected override void OnBuyBtn()
        {
            if (optionIndex <= 0)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips33));
                return;
            }

            int curBuyTimes = dataHub.GetPackageBuyTimes(packageCfg.Id);
            int remainBuyTime = packageCfg.BuyLimit - curBuyTimes;
            if (remainBuyTime <= 0)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPurchaseLimit));
                return;
            }

            PayController.Instance.Pay(rechargeCfg.Id);
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshRemainTime);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencyChoiceGift, HandleAgencyChoiceGift);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshRemainTime);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencyChoiceGift, HandleAgencyChoiceGift);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
        }

        private void HandleItemNumChange(int itemId)
        {
            if (itemId == ItemConst.ActClue)
            {
                RefreshClueNum();
            }
        }

        private void HandleAgencyChoiceGift(IMessage message)
        {
            var data = message as RspAgencyChoiceGift;
            if (data.Status != 0) return;

            optionIndex = data.OptionRewardIndex;
            e_selectScroll.RefreshAll();
            RefreshSelectReward();
        }

        private void HandlePayReward(int id, Rewards rewards)
        {
            if (id == rechargeCfg?.Id)
            {
                RefreshLimitedTimes();
                GameUtils.ShowServerRewards(rewards);
            }
        }
    }
}
