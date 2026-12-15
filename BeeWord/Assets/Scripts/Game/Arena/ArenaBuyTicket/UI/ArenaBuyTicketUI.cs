using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class ArenaBuyTicketUI : ArenaBuyTicketUIBase
	{
        public override bool FullScreen => false;

        public RewardCell RewardCell;
        public CommonConsume2Obj CommonConsumeObj;

        private ArenaDataHub dataHub => DataCenter.ArenaData;
        private int num;
        private int cost;
        private int totalNum;

        public override void Init()
        {
            base.Init();
            RewardCell.SetParentUI(this);
            CommonConsumeObj.SetBaseUI(this);
            CommonConsumeObj.Init();
        }

        public override void Refresh()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTicketTitle);
            e_confirmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTicketBtn);
            e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips18);
            RewardCell.Refresh((int)RewardType.Item, ItemConst.ArenaTicket);
            totalNum = dataHub.TicketDimondsCfg.Value - (int)dataHub.BuyTimes;
            num = 1;
            RefreshCost();
        }


        protected override void OnAddBtn()
        {
            num++;
            RefreshCost();
        }

        protected override void OnReduceBtn()
        {
            num--;
            RefreshCost();
        }

        protected override void OnMaxBtn()
        {
            num = totalNum;
            RefreshCost();
        }

        protected override void OnMinBtn()
        {
            num = 1;
            RefreshCost();
        }

        protected override void OnConfirmBtn()
        {
            if (DataCenter.BagData.GetItemNum(ItemConst.DiamondId) >= cost)
            {
                ArenaController.Instance.SendBuyEntTicket(num);
            }
            else
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon4));
            }
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        private void RefreshCost()
        {
            if (num > totalNum) num = totalNum;
            if (num < 1) num = 1;
            cost = 0;
            int buyTimes = dataHub.BuyTimes;
            int count = buyTimes + num;
            var costCfg = dataHub.TicketDimondsCfg;
            for (int i = buyTimes; i < count; i++)
            {
                cost += costCfg.ValueList[i];
            }
            e_numTxt.text =$"{num}/{totalNum}";
            e_contentTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTicketText, cost);
            CommonConsumeObj.Refresh(ItemConst.DiamondId, cost, true, false);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBuyEntTicket, HandleRspBuyEntTicket);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBuyEntTicket, HandleRspBuyEntTicket);
        }

        private void HandleRspBuyEntTicket(IMessage message)
        {
            var data = message as RspBuyEntTicket;
            if (data.Status != 0) return;
            Rewards rewards = new Rewards();
            rewards.Items.Add(ItemConst.ArenaTicket, data.Nums);
            GameUtils.ShowServerRewards(rewards);
            CloseUI();
        }
    }
}
