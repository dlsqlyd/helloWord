using UnityEngine;
using UnityEngine.UI;
using SP.Framework; 
using Slot.Config;
using Slot.Data; 
using Qd.Proto;
using Google.Protobuf;

namespace Slot.Game
{
	public class GiftLimitUINormalGiftObj : GiftLimitUINormalGiftObjBase
	{
        public RewardCell CurChooseRewardCell;

        private PackageCfg pkgCfg;
        private RechargeCfg rechargeCfg;
        private int curChooseRewardIdx;

        public override void Init()
        {
            base.Init();
            CurChooseRewardCell.SetParentUI(baseUI);
            CurChooseRewardCell.InitShowTipsClickListener();
        }

        public override void Refresh()
        {
            RefershTexts();
        }

        public void RefreshContent(int pkgId,int triggerIndex)
        {
            DataCenter.GiftLimitData.SetRed(pkgId, triggerIndex, 0);
            GiftLimitEntity giftLimitEntity = DataCenter.GiftLimitData.GetGiftLimitEntity(pkgId);
            curChooseRewardIdx = giftLimitEntity.SelectReward -1;
            pkgCfg = ConfigCenter.PackageCfgColl.GetDataById(pkgId);
            rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(pkgCfg.RechargeId);
            RefershSuperText();
            RefreshChooseScroll();
            RefreshFixedScroll();
            RefershCurChooseReward(curChooseRewardIdx); 
            e_payTxt.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId);
            e_limitTxt.text = ConfigCenter.GetGlobalString("ConfShopTips3", giftLimitEntity.Cfg.BuyLimit - giftLimitEntity.BuyNum, giftLimitEntity.Cfg.BuyLimit);
            e_descTxt.text = ConfigCenter.GetGlobalString("ConfActivity_tips30");
        }

        private void RefershTexts()
        {
            // e_fixedTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips31);
            // e_selectTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips32);
            GameUtils.SetLanImage(baseUI, e_languageImg, "gift_limit_title");
        }

        private void RefreshChooseScroll()
        {
            e_chooseScroll.RefillCells(pkgCfg.OptionalReward[0].Count);
        }

        private void RefreshFixedScroll()
        {
            e_fixedScroll.RefillCells(pkgCfg.Reward.Count);
        }

        private void RefershSuperText()
        {
            // e_superTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPopUptext1, pkgCfg.Value);
        }


        private void RefershCurChooseReward(int idx)
        {
            curChooseRewardIdx = idx;

            if (idx < 0)
            {
                CurChooseRewardCell.gameObject.SetActive(false);
                return;
            }
            CurChooseRewardCell.gameObject.SetActive(true);
            GiftLimitController.Instance.SendReqSelectOptionReward(this.pkgCfg.Id, curChooseRewardIdx + 1);
            var reward = pkgCfg.OptionalReward[0][idx];
            CurChooseRewardCell.Refresh(reward);
            e_chooseScroll.RefreshAll();
        }

        private void RefreshLimitedTimes()
        {
            //int curBuyTimes = dataHub.GetPackageBuyTimes(pkgCfg.Id);
            //int remainBuyTime = pkgCfg.BuyLimit - curBuyTimes;
            //if (remainBuyTime < 0) remainBuyTime = 0;
            //e_limitTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips3, remainBuyTime, pkgCfg.BuyLimit);
        }

        private void RefreshTime()
        {
            float timeVal = DataCenter.GiftLimitData.GetResultTime(pkgCfg.Id);
            string formatTime = GameUtils.FormatTime(timeVal);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
            e_timeTxt.text = time;
        }


        protected override void OnChooseScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as RewardCell;
            cell.SetParentUI(baseUI);
            cell.btn.AddLongClickListener(() =>
            {
                cell.ShowTipsUI();
            });

            cell.btn.AddClickListener(()=>
            {
                RefershCurChooseReward(baseCell.dataIndex);
            });
        }

        protected override void OnChooseScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as RewardCell;
            var reward = pkgCfg.OptionalReward[0][idx];
            cell.Refresh(reward, idx == curChooseRewardIdx);
        }

        protected override void OnFixedScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as RewardCell;
            cell.SetParentUI(baseUI);
            cell.InitShowTipsClickListener();
        }

        protected override void OnFixedScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as RewardCell;
            var reward = pkgCfg.Reward[idx];
            cell.Refresh(reward);
        }

        protected override void OnPayBtn()
        {
            int selectIndex = DataCenter.GiftLimitData.GetGiftLimitEntity(pkgCfg.Id).SelectReward;
            if (selectIndex  <= 0)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips33));
                return;
            } 
            int curBuyTimes = DataCenter.GiftLimitData.GetPackageBuyTimes(pkgCfg.Id);
            int remainBuyTime = pkgCfg.BuyLimit - curBuyTimes;
            if (remainBuyTime <= 0)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPurchaseLimit));
                return;
            }
            PayController.Instance.Pay(rechargeCfg.Id);
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAgencyChoiceGift, HandleAgencyChoiceGift);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAgencyChoiceGift, HandleAgencyChoiceGift);
            GameEvent.PayContainer.RemoveListener<int,Rewards>(PayEventType.PayReward, HandlePayReward);
        }

        private void HandleTimeTick()
        {
            RefreshTime();
        }

        private void HandleAgencyChoiceGift(IMessage message)
        {
            var data = message as RspAgencyChoiceGift;
            if (data.Status != 0) return;

            //optionIndex = data.OptionRewardIndex;
            //e_selectScroll.RefreshAll();
            //RefreshSelectReward();
        }

        private void HandlePayReward(int id, Rewards rewards)
        {
            if (id == rechargeCfg?.Id)
            {
                RefreshLimitedTimes();
            }
        }
    }
}
