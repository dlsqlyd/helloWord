using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class TitleGetUI : TitleGetUIBase
	{
        public override bool FullScreen => false;
        private int titleId;
        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            titleId = (int)uiParams[0];
            RefreshLanguage();
            e_titleNameTxt.text = GameUtils.GetTitleName(titleId);
        }

        private void RefreshLanguage()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText39);
            e_wearBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle24);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnWearBtn()
        {
            int curTitleId = DataCenter.TitleData.CurTitle;
            if (curTitleId > 0)
            {
                var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
                var strCurTitle = GameUtils.GetTitleName(curTitleId, false);
                tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle12, strCurTitle);
                tipsData.TipsType = CommonTipsType.WearTitle;
                tipsData.OkCallBack = () =>
                {
                    TitleController.Instance.SendWearTitle(titleId);
                };
                CommonPopUIController.Instance.OpenSecondTips(tipsData);
                return;
            }

            TitleController.Instance.SendWearTitle(titleId);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearTitle, HandleWearTitle);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearTitle, HandleWearTitle);
        }

        private void HandleWearTitle(IMessage message)
        {
            var data = message as RspWearTitle;
            if (data.Status != 0) return;
            CloseUI();
        }
    }
}
