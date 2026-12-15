using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class HangUpMainUI : HangUpMainUIBase
	{
		public override bool FullScreen => false;
		public UIPreRewardsObj RewardsObj;

		private HangUpDataHub dataHub => DataCenter.HangUpData;

		private List<RewardData> rewardDatas;


        public override void Init()
		{
			base.Init();
            RewardsObj.baseUI = this;
			RewardsObj.Init();
            rewardDatas = new List<RewardData>();
        }

		public override void Refresh()
		{
			var rewardData = new RewardData();
            rewardData.Type = RewardType.Item;
            rewardData.Id = dataHub.HangUpRewardId[0];
			rewardDatas.Clear();
            rewardDatas.Add(rewardData);

            RefreshTexts();
			RefreshTime();
			RefreshReward();
            RefreshMonthCard();
        }


		private void RefreshTexts()
		{
			// e_drawTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask9);
			// e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfHangupText2);
   //          e_monthCardDescTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfHangupText5);
   //          e_adDoubleBenifitTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfHangupText6);
			// e_monthCardBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfHangupText8);
            GameUtils.SetLanImage(this, e_titleImg, "hangup_title");
		}

		private void RefreshMonthCard()
		{
			bool activeDoubleBenifit = DataCenter.MonthCardData.AdNormalCardIsBuy;
            e_monthCardGo.SetActive(!PayController.Instance.IsIOSExamine && !activeDoubleBenifit);
            e_adDoubleBenifitTxt.gameObject.SetActive(!PayController.Instance.IsIOSExamine && activeDoubleBenifit);
            int addNum = activeDoubleBenifit ? 2 : 1;
            // string benifitTitle = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfHangupText1);
            // string perTime = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfHangupText7, dataHub.HangUpSettleTime, addNum);
            // e_adBenifitTxt.text = $"{benifitTitle}{perTime}";
		}

		private void RefreshTime()
		{
			// string strTitle = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfHangupText3);
			// string time = $"<color={GameConst.Green1Golor}>{GameUtils.FormatTime(dataHub.RewardTotalTime)}</color>/{GameUtils.FormatTime(dataHub.MaxHangUpTime)}";
			// e_timeTxt.text = $"{strTitle}{time}";
        }

		private void RefreshReward()
		{
            bool activeDouble = DataCenter.MonthCardData.AdNormalCardIsBuy;

            long rewardTotalTime = dataHub.RewardTotalTime;
			int perReward = dataHub.HangUpSettleTime;
			var reward = rewardDatas[0];
			long num = rewardTotalTime / perReward;
			if (activeDouble) num *= 2;
			reward.Count = num;
            RewardsObj.RefreshRewards(rewardDatas, false, true);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnMonthCardBtn()
        {
          /*  SkipController.Instance.SkipByFuntionType(FunctionType.Shop, new List<string>() { "7" });*/
        }

        protected override void OnDrawBtn()
        {
            HangUpController.Instance.SendReqMainLevelHangUpReward();
        }

        protected override void OnHelpBtn()
        {
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTick);
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMainLevelHangUpReward, HandleRspMainLevelHangUpReward);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTick);
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMainLevelHangUpReward, HandleRspMainLevelHangUpReward);
        }

        private void HandleTick()
        {
            RefreshTime();
            RefreshReward();
            RefreshMonthCard();
        }


        //private void HandleRspMainLevelHangUpReward(IMessage message)
        //{
        //    var data = message as RspMainLevelHangUpReward;
        //    if (data.Status != 0) return;
        //    CloseUI();
        //}
    }
}
