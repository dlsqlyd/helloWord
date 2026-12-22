#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System;
using Slot.Data;
using System.Collections.Generic;
using Slot.Config;

namespace Slot.Game
{
	public class GuildPVPBattleWinFailUI : GuildPVPBattleWinFailUIBase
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
            List<RewardData> rewards = (List<RewardData>)this.uiParams[0];
            isWin = (bool)uiParams[1];
            // Debug.LogError("===GuildPVPBattleWinFailUI uiParams = " + uiParams[0] + " / " + uiParams[1] + "/ " + uiParams[2] + " / " + uiParams[3]);
            long changeScore = (long)uiParams[2];
            string fightStr = (string)uiParams[3];
            closeCall = (Action)this.uiParams[4];

            e_winGo.SetActive(isWin);
            e_failGo.SetActive(!isWin);

            GameUtils.SetLanImage(this, e_winTitleImg, "reward_img_title");
            GameUtils.SetLanImage(this, e_failTitleImg, "defeat_img_title");

            // e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips2);
            //
            // //播放音效
            // ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UiGetreward);
            // RewardsObjs.RefreshRewards(rewards, false, true);
            //
            // if (isWin)
            //     e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText22);
            // else
            //     e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText23);
            // e_scoreValueTxt.text =  string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText14), changeScore);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_damageLayoutRtf);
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

#endif  // [disabled]
