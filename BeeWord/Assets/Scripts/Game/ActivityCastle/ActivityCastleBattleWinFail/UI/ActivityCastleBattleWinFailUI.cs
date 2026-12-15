using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System;
using Slot.Config;
using System.Collections.Generic;
using Slot.Data;
using Qd.Proto;

namespace Slot.Game
{
	public class ActivityCastleBattleWinFailUI : ActivityCastleBattleWinFailUIBase
	{
        public override bool FullScreen => false;
        public UIPreRewardsObj RewardsObjs;
        private Action closeCall;
        private bool isWin;

        public override void Init()
        {
            base.Init();
            RewardsObjs.baseUI = this;
            RewardsObjs.Init();
        }

        public override void Refresh()
        {
            Rewards rewards = (Rewards)this.uiParams[0];
            isWin = (bool)uiParams[1];
            closeCall = (Action)this.uiParams[2];

            e_winGo.SetActive(isWin);
            e_failGo.SetActive(!isWin);

            GameUtils.SetLanImage(this, e_winTitleImg, "win_img_title");
            GameUtils.SetLanImage(this, e_failTitleImg, "defeat_img_title");

            e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips11);

            //≤•∑≈“Ù–ß
            ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UiGetreward);
            RewardsObjs.RefreshRewards(rewards, false, true);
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
