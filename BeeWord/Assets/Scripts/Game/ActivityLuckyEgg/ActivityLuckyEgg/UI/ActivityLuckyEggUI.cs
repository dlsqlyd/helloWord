using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using System.Collections.Generic;
using SP.Base;
using System;

namespace Slot.Game
{
	public class ActivityLuckyEggUI : ActivityLuckyEggUIBase
	{
        private ActivityLuckyEggDataHub dataHub => DataCenter.ActivityLuckyEggData;

        public List<ActivityLuckyEggRewardObj> RewardObjs;
        public List<ActivityLuckyEggItemObj> EggObjs;

        private List<Reward> rewards;
        private bool canClickTip;

        public override void Init()
        {
            base.Init();
            for (int i = 0; i < RewardObjs.Count; i++)
            {
                var obj = RewardObjs[i];
                obj.SetBaseUI(this);
                obj.Init();
            }

            for (int i = 0; i < EggObjs.Count; i++)
            {
                var obj = EggObjs[i];
                obj.SetBaseUI(this);
                obj.Init();
            }
            var btn = e_eggTipsTxt.GetComponent<UIClickEvent>();
            btn.AddClickListener(OnClickTipsBtn);
        }

        public override void Refresh()
        {
            RefreshTexts();
            var cfgs = ConfigCenter.ActivityLuckyEggCfgColl.DataItems;
            rewards = cfgs[0].Reward;
            dataHub.Seen();
            RefreshPanel();
        }

        private void RefreshTexts()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips120);
            // e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips121);
            // e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips122);
            // e_rewardTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips123);
        }

        private void RefreshPanel()
        {
            RefreshTime();
            RefreshRewards();
            RefreshEggObjs();
            RefreshBottomTip();
        }

        private void RefreshRewards()
        {
            int rewardCount = rewards.Count;
            for (int i = 0; i < RewardObjs.Count; i++)
            {
                var obj = RewardObjs[i];
                var reward = rewards[i];
                bool isBigReward = i == rewardCount - 1;
                obj.Refresh(reward, i, isBigReward);
            }
        }

        private void RefreshEggObjs()
        {
            var cfgs = ConfigCenter.ActivityLuckyEggCfgColl.DataItems;
            for (int i = 0; i < EggObjs.Count; i++)
            {
                var obj = EggObjs[i];
                var cfg = cfgs[i];
                obj.Refresh(cfg);
            }
        }

        private void RefreshBottomTip()
        {
            canClickTip = false;
            int canRerwardTime = dataHub.CanRewardTimes;
            bool isTodayCharge = dataHub.IsTodayCharge;
            if (canRerwardTime > 0 || isTodayCharge)
            {
                // e_eggTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips124, canRerwardTime);
                return;
            }

            canClickTip = true;
            // e_eggTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips127);
        }

        private void RefreshTime()
        {
            string formatTime = GameUtils.FormatTime(dataHub.Cd);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
            // e_timeTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS135)}{time}";
        }

        private void StartPlayAnim(int eggId, Rewards rewards)
        {
            ActivityLuckyEggItemObj eggObj = null;
            for (int i = 0; i < EggObjs.Count; i++)
            {
                var obj = EggObjs[i];
                obj.DisableClick();
                if (obj.Id == eggId)
                {
                    eggObj = obj;
                }
            }

            if (eggObj == null)
            {
                GameUtils.ShowServerRewards(rewards);
                RefreshPanel();
                return;
            }

            eggObj.PlayAnimProgress(() =>
            {
                GameUtils.ShowServerRewards(rewards);
                RefreshPanel();
            });
        }

        private void OnClickTipsBtn()
        {
            if (!canClickTip) return;
           /* SkipController.Instance.SkipByFuntionType(FunctionType.Shop, new List<string>() { "3" }); // 跳转到礼包商店*/
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTick);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncCalRecharge, HandleRspSyncCalRecharge);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGachaCalRecharge, HandleRspGachaCalRecharge);
            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTick);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncCalRecharge, HandleRspSyncCalRecharge);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGachaCalRecharge, HandleRspGachaCalRecharge);
            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        }

        private void HandleTick()
        {
            RefreshTime();
        }

        private void HandleRspSyncCalRecharge(IMessage message)
        {
            var data = message as RspSyncCalRecharge;
            if (data.Status != 0) return;
        }

        private void HandleRspGachaCalRecharge(IMessage message)
        {
            var data = message as RspGachaCalRecharge;
            if (data.Status != 0) return;
            StartPlayAnim(data.EggId, data.Rewards);
        }

        private void HandleActivityEnd(int actId)
        {
            if (actId != dataHub.ActId || ManagerCenter.UiMgr.messageBoxUI.canvas.enabled) return;

            GameUtils.ShowActivityEndTipUI(() =>
            {
                CloseUI();
            }, true);
        }
    }
}
