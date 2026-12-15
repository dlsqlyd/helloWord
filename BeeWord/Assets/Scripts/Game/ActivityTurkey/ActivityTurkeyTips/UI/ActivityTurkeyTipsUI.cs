using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;

namespace Slot.Game
{
	public class ActivityTurkeyTipsUI : ActivityTurkeyTipsUIBase
	{
        public override bool FullScreen => false;

        public CommonResObj diamondRes;

        private ActivityTurkeyDataHub dataHub => DataCenter.ActivityTurkeyData;

        public override void Init()
        {
            base.Init();
            diamondRes.SetBaseUI(this);
            diamondRes.Init();
        }

        public override void Refresh()
        {
            RefreshContent();
        }

        private void RefreshContent()
        {
            diamondRes.Refresh();

            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips);
            // e_activeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText8);
            // e_freeActiveBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText7);

            // e_tipsContentTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText6);

            // var activedBuffTimes = dataHub.useBuffDiamondTimes;
            // var remainActiveTimes = Mathf.Max(0, dataHub.TurkeyBuffDiamond - activedBuffTimes);
            // var tipsStr = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText20);
            // var timesStrColor = remainActiveTimes > 0 ? GameConst.Green1Golor : GameConst.Red1Color;
            // var timesStr = $"<color={timesStrColor}>{remainActiveTimes}</color>";
            // e_remainTimesTxt.text = string.Format(tipsStr, timesStr);

            long ownNum = DataCenter.BagData.GetItemNum(ItemConst.DiamondId);
            e_costNumTxt.text = ownNum < dataHub.TurkeyBuffDiamondPrice
                ? $"<color={GameConst.Red1Color}>{dataHub.TurkeyBuffDiamondPrice}</color>"
                : $"<color={GameConst.Green1Golor}>{dataHub.TurkeyBuffDiamondPrice}</color>";

            RefreshFreeActiveBtn();
        }

        private void RefreshFreeActiveBtn()
        {
            var canFreeActive = dataHub.CanFreeActive();
            GameUtils.SetGrey(e_freeIconImg, !canFreeActive);
            //GameUtils.SetGrey(e_freeActiveBtn.transform, !canFreeActive);
            GameUtils.SetGreyText(e_freeActiveBtnTxt, !canFreeActive);
            e_freeActiveCoolingTxt.gameObject.SetActive(!canFreeActive);
            if (!canFreeActive)
            {
                e_freeActiveCoolingTxt.text = GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd);
            }
        }

        private void ActiveBuff(bool useAdv)
        {
            ActivityController.Instance.SendActiveBuffActTurkey(useAdv);
        }

        private void RefreshRemainTime()
        {
            RefreshFreeActiveBtn();
        }

        /// <summary>
        /// 钻石激活
        /// </summary>
        protected override void OnActiveBtn()
        {
            var activedBuffTimes = dataHub.useBuffDiamondTimes;
            var remainActiveTimes = Mathf.Max(0, dataHub.TurkeyBuffDiamond - activedBuffTimes);
            if (remainActiveTimes <= 0)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText14));
                return;
            }
            ActiveBuff(false);
            CloseUI();
        }

        /// <summary>
        /// 广告激活
        /// </summary>
        protected override void OnFreeActiveBtn()
        {
            var remainFreeActiveTimes = dataHub.TurkeyBuffAdFree - dataHub.buffUseAdTimes;
            if (remainFreeActiveTimes <= 0)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText13));
                return;
            }

            // 判断是否有免广告特权
            if (DataCenter.MonthCardData.AdCardIsBuy)
            {
                ActiveBuff(true);
            }
            else
            {
                AdsController.Instance.ShowRewardAds("ActTurkeyFreeActiveBuff", () => { ActiveBuff(true); });
            }

            CloseUI();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            diamondRes.InitEventListener();
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshRemainTime);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActiveBuffActTurkey, HandleRspActiveBuffActTurkey);
        }

        public override void RemoveEventListener()
        {
            diamondRes.RemoveEventListener();
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshRemainTime);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActiveBuffActTurkey, HandleRspActiveBuffActTurkey);
        }

        private void HandleRspActiveBuffActTurkey(IMessage message)
        {
            var data = message as RspActiveBuffActTurkey;
            if (data.Status != 0) return;

            RefreshContent();
        }

    }
}
