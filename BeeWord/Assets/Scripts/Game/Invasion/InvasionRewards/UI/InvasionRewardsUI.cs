using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
using BGame.Battle;

namespace Slot.Game
{
	public class InvasionRewardsUI : InvasionRewardsUIBase
	{
        public override bool FullScreen => false;
        public RectTransform e_content_rtf;
        public CommonItemObj itemIcon;
        public ScrollRect scrollRect;
        private Action closeCall;
        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            closeCall = (Action)this.uiParams[1];

            GameUtils.SetLanImage(this, e_titleImg, "reward_img_title");
            //播放音效
            ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UiGetreward);
            List<RewardData> rewards = (List<RewardData>)this.uiParams[0];

            e_content_rtf.SetShowChild(false);
            //处理通用奖励数据
            for (int i = 0; i < rewards.Count; i++)
            {
                SetItemData(i, rewards[i]);
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_content_rtf);
            scrollRect.verticalNormalizedPosition = 1;

            SetDamage();
        }

        private void SetDamage()
        {
           
        }

        private void SetItemData(int index, RewardData rewardData)
        {
            CommonItemObj itemIconObj = null;
            if (index < e_content_rtf.childCount)
                itemIconObj = e_content_rtf.GetChild(index).GetComponent<CommonItemObj>();
            else
                itemIconObj = GameObject.Instantiate<CommonItemObj>(itemIcon, e_content_rtf, false);
            itemIconObj.SetParentUI(this);
            itemIconObj.SetShowDesc(true);
            itemIconObj.gameObject.SetActive(true);
            itemIconObj.SetData(rewardData);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void OnClose()
        {
            closeCall?.Invoke();
        }
    }
}
