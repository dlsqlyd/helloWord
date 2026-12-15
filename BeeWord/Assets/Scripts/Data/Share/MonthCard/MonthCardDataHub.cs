using Google.Protobuf;
using Qd.Proto;
using Slot.Config;

namespace Slot.Data
{
    public class MonthCardDataHub : BaseData
    {
        /// <summary>广告特权卡是否购买</summary>
        public bool AdCardIsBuy => foreverCard != null ? foreverCard.IsBuy : false;
        // 月卡特权卡是否购买
        public bool AdNormalCardIsBuy => normalCard != null ? normalCard.IsBuy : false;
        // /// <summary>广告特权卡充值配置</summary>
        // public RechargeCfg AdCardRechargeCfg { get; private set; }

        // /// <summary>月卡是否购买</summary>
        // public bool MonthCardIsBuy { get; private set; }
        // /// <summary>今日能否领取月卡奖励</summary>
        // public bool MonthCardCanDraw { get; private set; }
        // /// <summary>月卡累计购买次数</summary>
        // public long MonthCardBuyTimes { get; private set; }
        // /// <summary>月卡剩余天数</summary>
        // public int MonthCardRemainDays { get; private set; }
        // /// <summary>月卡充值配置</summary>
        // public RechargeCfg MonthCardRechargeCfg { get; private set; }
        // /// <summary>月卡每次购买累计天数</summary>
        // public int MonthCardAddDays { get; private set; }
        // /// <summary>月卡最大购买次数</summary>
        // public int MonthCardMaxBuyTimes { get; private set; }

        private Card normalCard;
        private Card foreverCard;

        protected override void InitData()
        {
            base.InitData();
            // AdCardRechargeCfg = ConfigCenter.RechargeCfgColl.GetDataByActType((int)RechargeActType.AdCard)[0];
            //
            // MonthCardRechargeCfg = ConfigCenter.RechargeCfgColl.GetDataByActType((int)RechargeActType.MonthCard)[0];
            // MonthCardAddDays = MonthCardRechargeCfg.Days;
            // MonthCardMaxBuyTimes = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.MonthlyCardBuyLimit).Value / MonthCardAddDays;
        }

        public override void HandleSync(RspSync syncData)
        {
            base.HandleSync(syncData);
            var monthCardMgr = syncData.MonthCardMgr;
            normalCard = monthCardMgr.NormalCard;
            foreverCard = monthCardMgr.ForeverCard;
            CheckRedPoint();
        }

        // private void SyncMonthCard(MonthCardMgr monthCardMgr)
        // {
        //     MonthCardIsBuy = monthCard.IsBuy;
        //     MonthCardCanDraw = monthCard.CanDrawToday;
        //     MonthCardBuyTimes = monthCard.AllNums;
        //     MonthCardRemainDays = monthCard.Cd;
        //     RefreshRed();
        // }
        
        private void CheckRedPoint()
        {
            if (GetRedPoint())
            {
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.MonthCardReward);
            }
            else
            {
                DataCenter.RedPointData.RemoveTriggerId(RPTrigerId.MonthCardReward);
            }
        }
        
        private bool GetRedPoint()
        {
            if (foreverCard.CanDrawToday && foreverCard.IsBuy)
            {
                return true;
            }
            if (normalCard.CanDrawToday && normalCard.IsBuy)
            {
                return true;
            }
            return false;
        }
        
        public Card GetCardData(MonthCardType type)
        {
            if (type == MonthCardType.Normal)
                return normalCard;
            else
                return foreverCard;
        }

        protected override void InitEventListener()
        {
            DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMonthCardSync, HandleMonthCardSync);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMonthCardDraw, HandleMonthCardDraw);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMonthCardSync, HandleMonthCardSync);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMonthCardDraw, HandleMonthCardDraw);
        }
        
        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(id);
            if (DataUtils.IsNull(rechargeCfg))
            {
                return;
            }
            var actType = (RechargeActType)rechargeCfg.ActType;
            if (actType != RechargeActType.AdCard && actType != RechargeActType.MonthCard)
            {
                return;
            }
            var card = actType == RechargeActType.AdCard ? foreverCard : normalCard;
            if (!card.IsBuy)
            {
                card.AllNums = 0;
                card.CanDrawToday = true;
                card.Cd = rechargeCfg.Days - 1;
            }
            card.IsBuy = true;
            
            DataUtils.AddReward(rewards);
            CheckRedPoint();
        }

        private void HandleMonthCardSync(IMessage message)
        {
            var data = message as RspMonthCardSync;
            if (data == null)
            {
                return;
            }
            var monthCardMgr = data.MonthCardMgr;
            if (data.CardTyp == (int)MonthCardType.Normal)
            {
                normalCard = monthCardMgr.NormalCard;
            }
            else if (data.CardTyp == (int)MonthCardType.Forever)
            {
                foreverCard = monthCardMgr.ForeverCard;
            }
            CheckRedPoint();
            //月卡结束调用一次属性同步
            if (!normalCard.IsBuy)
            {
                DataCenter.RoleData.SendSyncCampDigest();
            }
        }

        private void HandleMonthCardDraw(IMessage message)
        {
            var data = message as RspMonthCardDraw;
            if (data?.Status != 0)
            {
                return;
            }
            var card = data.CardTyp == (int)MonthCardType.Normal ? normalCard : foreverCard;
            card.CanDrawToday = false;
            DataUtils.AddReward(data.Rewards);
            CheckRedPoint();
        }
    }
}