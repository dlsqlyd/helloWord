#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System;
using Slot.Config;

namespace Slot.Game
{
	public class CommonRewardTipsUI : CommonRewardTipsUIBase
	{
        public class CommonRewardTipUIData
        {
            public string Title;
            public string Content;
            public int RewardItemId;
            public int RewardNum;
            public string BtnOkStr;
            public string BtnCancelStr;
            public Action OkCallBack;
            public Action CancelCallBack;
            public CommonTipsType TipsType;
            public int ShowBtnState; // 显示按钮状态   0:全部显示   1:只显示OK   
        }

        private CommonRewardTipUIData paramData;
        private CommonTipsType tipsType;
        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            paramData = (CommonRewardTipUIData)uiParams[0];
            tipsType = paramData.TipsType;
            if (!CommonPopUIController.Instance.IsCanScecondShow((int)tipsType))
            {
                paramData.OkCallBack?.Invoke();
                CloseUI(false);
                return;
            }

            e_titleTxt.text = string.IsNullOrEmpty(paramData.Title) ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips) : paramData.Title;
            e_confirmBtnTxt.text = string.IsNullOrEmpty(paramData.BtnOkStr) ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk) : paramData.BtnOkStr;
            e_cancelBtnTxt.text = string.IsNullOrEmpty(paramData.BtnCancelStr) ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCancel) : paramData.BtnCancelStr;
            e_contentTxt.text = paramData.Content;
            e_secondTipTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon1);
            if (tipsType == CommonTipsType.SellEquip 
                || tipsType == CommonTipsType.ForgeQuickFinish
                || tipsType == CommonTipsType.TalentPointReset
                || tipsType == CommonTipsType.ArenaChallenge)
            {
                e_secondTipGo.SetActive(true);
                e_secondMarkTipGo.SetActive(false);
            }
            else
            {
                e_secondTipGo.SetActive(false);
            }

            int btnShowState = paramData.ShowBtnState;
            e_closeBtn.enabled = btnShowState != 1;
            e_cancelBtn.gameObject.SetActive(btnShowState != 1);

            e_rewardGo.SetActive(paramData.RewardItemId > 0);
            e_rewardNumTxt.text = $"x{paramData.RewardNum}";
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_bottomLayoutRtf);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_secondTipLayoutRtf);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_layoutRtf);
        }

        private void ResetSecondShowFlag()
        {
            e_secondMarkTipGo.SetActive(false);
            CommonPopUIController.Instance.SetSecondShowFlag((int)tipsType, 0);
        }

        protected override void OnCloseBtn()
        {
            ResetSecondShowFlag();
            CloseUI();
            paramData.CancelCallBack?.Invoke();
        }

        protected override void OnCancelBtn()
        {
            ResetSecondShowFlag();
            CloseUI();
            paramData.CancelCallBack?.Invoke();
        }

        protected override void OnConfirmBtn()
        {
            CloseUI();
            paramData.OkCallBack?.Invoke();
        }

        protected override void OnSecondTipBtn()
        {
            bool ret = !e_secondMarkTipGo.activeSelf;
            e_secondMarkTipGo.SetActive(ret);
            CommonPopUIController.Instance.SetSecondShowFlag((int)tipsType, ret ? 1 : 0);
        }

    }
}

#endif  // [disabled]
