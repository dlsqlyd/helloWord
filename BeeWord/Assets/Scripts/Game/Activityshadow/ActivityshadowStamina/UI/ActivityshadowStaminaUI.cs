using System;
using Slot.Config;
using Slot.Data;
using UnityEngine;

namespace Slot.Game
{
    public class ActivityshadowStaminaUI : ActivityshadowStaminaUIBase
    {
        public override bool FullScreen => false;

        public RewardCell reward;
        private Action<int> confirmAction;
        private int itemOwnNum;
        private int itemCurNum;

        public override void Init()
        {
            base.Init();
            reward.SetParentUI(this);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnCancleBtn()
        {
            CloseUI();
        }

        protected override void OnConfirmBtn()
        {
            confirmAction?.Invoke(itemCurNum);
            CloseUI();
        }

        protected override void OnSmallAddBtn()
        {
            itemCurNum = Mathf.Clamp(itemCurNum + 1, 0, itemOwnNum);
            RefreshNum(itemCurNum);
        }

        protected override void OnSmallDeleteBtn()
        {
            itemCurNum = Mathf.Clamp(itemCurNum - 1, 0, itemOwnNum);
            RefreshNum(itemCurNum);
        }

        protected override void OnBigAddBtn()
        {
            itemCurNum = itemOwnNum;
            RefreshNum(itemCurNum);
        }

        protected override void OnBigDeleteBtn()
        {
            itemCurNum = 0;
            RefreshNum(itemCurNum);
        }

        public override void Refresh()
        {
            confirmAction = (Action<int>)uiParams[0];
            itemOwnNum = (int)DataCenter.BagData.GetItemNum(ItemConst.ShadowSpinachID);
            itemCurNum = itemOwnNum > 0 ? 1 : 0;
            reward.InitShowTipsClickListener();
            reward.Refresh(new RewardData(RewardType.Item, ItemConst.ShadowSpinachID, itemOwnNum));
            reward.num.text = itemOwnNum.ToString();
            RefreshNum(itemCurNum);
            RefreshLanguage();
        }

        public void RefreshLanguage()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips48);
            e_confirmTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
            e_cancleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCancel);
            string rewardName = GameUtils.GetRewardNameAndDesc(ItemConst.ShadowSpinachID, (int)RewardType.Item, out string rewardDesc);
            e_itemNameTxt.text = rewardName;
            e_itemDesTxt.text = rewardDesc;
        }

        public void RefreshNum(int num)
        {
            num = num < 0 ? 0 : num;
            e_numTxt.text = "" + num;
            long addNum = ConfigCenter.ItemCfgColl.GetDataById(ItemConst.ShadowSpinachID).Use[0].Count;
            e_addStaminaNumTxt.text = $"+{num * addNum}";
        }
    }
}