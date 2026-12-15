using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
using Qd.Proto;
using System;
using SP.Base;
using Google.Protobuf;
using Spine.Unity;

namespace Slot.Game
{
	public class WeaponSummonObj : WeaponSummonObjBase
	{
        public CommonResObj WeaponResObj; // 装备道具
        public CommonResObj DiamondResObj; // 钻石
        public CommonSummonBtnsObj SummonBtnsObj;
        public SkeletonGraphic SpineAnim;
        public UIEffect ForgeEffect;

        public SummonType CurSummonType => curSummonType;

        private WeaponDataHub weaponDataHub => DataCenter.WeaponData;
        private SummonType curSummonType;
        private SummonUseType curSummonUseType; // 当前可以使用哪种类型的道具
        private SummonGachaCfg gachaCfg;

        private int kissLevel;
        private int curRoleId;
        private List<int> rewardKissLvs;

        public override void Init()
        {
            base.Init();
            DiamondResObj.SetBaseUI(baseUI);
            WeaponResObj.SetBaseUI(baseUI);
            DiamondResObj.Init();
            WeaponResObj.Init();
            SummonBtnsObj.SetBaseUI(baseUI);
            SummonBtnsObj.Init();
            rewardKissLvs = new List<int>();
        }

        public override void Refresh()
        {
            RefreshLanguage();
        }

        private void RefreshLanguage()
        {
            SummonBtnsObj.LanguageChange();
            e_kissTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText20);
        }

        public void SetSubTag(int subTab)
        {
            if (subTab <= 0) curSummonType = SummonType.Weapon;
            else curSummonType = (SummonType)subTab;
        }

        public override void RefreshContent()
        {
            DiamondResObj.Refresh();
            WeaponResObj.Refresh();
            curSummonType = SummonType.Weapon;
            OnChangeSummonType(curSummonType);
        }

        private void OnChangeSummonType(SummonType summonType)
        {
            curSummonType = summonType;
            RefreshPanel(summonType);
        }

        private void RefreshPanel(SummonType summonType)
        {
            gachaCfg = ConfigCenter.SummonGachaCfgColl.GetDataById((int)summonType);
            RefreshKissInfo();
            SummonBtnsObj.Refresh(curSummonType);
            GameUtils.SetSpineAnimation(SpineAnim, 0, "idle", true);
            ForgeEffect.gameObject.SetActive(false);
        }

        private void RefreshKissInfo()
        {
            int totalSummonTimes = weaponDataHub.TotalGaChaTimes;
            var times = gachaCfg.LvTimes;
            var rewards = gachaCfg.LvTReward;
            kissLevel = 1;
            int curValue = 0;
            int maxValue = 1;
            bool isMax = true;
            int prevTime = 0;
            for (int i = 0; i < times.Count; i++)
            {
                var time = times[i];
                if (totalSummonTimes < time)
                {
                    kissLevel = i + 1;
                    curValue = totalSummonTimes - prevTime;
                    maxValue = time - prevTime;
                    if (curValue < 0) curValue = 0;
                    if (maxValue <= 0) maxValue = 1;
                    isMax = false;
                    break;
                }
                prevTime = time;
            }

            if (isMax)
            {
                kissLevel = times.Count + 1;
            }

            rewardKissLvs.Clear();

            // 当前奖励状态
            long showRewardItemCount = 0;
            int showRewardIdx = 0;
            for (int i = 0; i < rewards.Count; i++)
            {
                var reward = rewards[i];
                int lv = i + 2;
                if (lv > kissLevel) break;
                long rewardCount = reward.Count;

                bool isRewarded = weaponDataHub.CheckSummonLvRewarded(lv);
                if (isRewarded) continue;
                if (showRewardItemCount == 0)
                {
                    showRewardIdx = i;
                }
                showRewardItemCount += rewardCount;
                rewardKissLvs.Add(lv);
            }

            bool canReward = rewardKissLvs.Count > 0;
            e_kissEffectGo.SetActive(canReward);
            e_kissRewardBtn.gameObject.SetActive(canReward);

            bool isRewardedMax = isMax && showRewardItemCount == 0;
            if (showRewardItemCount == 0)
            {
                showRewardIdx = isMax ? kissLevel - 2 : kissLevel - 1;
            }
            showRewardIdx = Mathf.Clamp(showRewardIdx, 0, rewards.Count - 1);
            var showReward = rewards[showRewardIdx];

            var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(showReward.Id);
            baseUI.SetImageSprite(e_kissRewardImg, GameConst.IconItemPath, itemCfg.Icon);
            e_kissRewardedImg.sprite = e_kissRewardImg.sprite;

            e_kissRewardedImg.gameObject.SetActive(isRewardedMax);
            if (showRewardItemCount == 0)
            {
                showRewardItemCount = showReward.Count;
            }

            e_kissRewardValueTxt.text = $"x{GameUtils.Num2Str(showRewardItemCount)}";
            e_kissLevelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, kissLevel);
            if (isMax)
            {
                e_kissSliderValueTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText24);
                e_kissSliderImg.fillAmount = 1;
                return;
            }

            e_kissSliderValueTxt.text = $"{curValue}/{maxValue}";
            float r = (float)curValue/ maxValue;
            if (r > 1) r = 1;
            e_kissSliderImg.fillAmount = r;
        }

        // 进入展示召唤结果流程
        private void ShowResults(Rewards rewards)
        {
            var resultUI = ManagerCenter.UiMgr.GetUI(WeaponController.WeaponSummonResultUIPath);
            if (resultUI != null)
            {
                RefreshPanel(curSummonType);
                ManagerCenter.UiMgr.SetClick(true, "weapon_summon_block");
                return; // 如果结算界面已经打开，这里不再播放动画，只刷新界面
            }

            // 播放召唤动画
            PlaySummonAnim(() =>
            {
                RefreshPanel(curSummonType);
                OpenResultUI(rewards);
            });
        }

        private void PlaySummonAnim(Action callback)
        {
            float delayCallTime = 0.66f;
            if (curSummonType == SummonType.Weapon)
            {
                GameUtils.SetSpineAnimation(SpineAnim, 0, "open", false);
                //e_superSummonEffectGo.SetActive(true);
            }

            ForgeEffect.gameObject.SetActive(true);

            RETime.Instance.CreateSchedule(callback, delayCallTime);
        }

        private void OpenResultUI(Rewards rewards)
        {
            List<RewardData> rewardDatas = new List<RewardData>();
            var weapons = rewards.Weapon;
            foreach (var weapon in weapons)
            {
                RewardData rewardData = new RewardData(RewardType.Weapon, weapon.Key, weapon.Value.Num);
                rewardDatas.Add(rewardData);
            }

            WeaponController.Instance.OpenSummonResultUI(rewardDatas, curSummonType);
        }

        protected override void OnInfoBtn()
        {
            InformController.Instance.OpenInformUI(HelpInfoType.Weapon);
        }

        protected override void OnKissDetailBtn()
        {
            WeaponController.Instance.OpenWeaponKissRateUI(kissLevel);
        }

        protected override void OnKissRewardBtn()
        {
            WeaponController.Instance.SendWeaponGaChaLvReward(rewardKissLvs);
        }

        public override void InitEventListener()
        {
            DiamondResObj.InitEventListener();
            WeaponResObj.InitEventListener();
            SummonBtnsObj.InitEventListener();
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponGaCha, HandleRspWeaponGaCha);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponGaChaLvReward, HandleRspWeaponGaChaLvReward);
        }

        public override void RemoveEventListener()
        {
            DiamondResObj.RemoveEventListener();
            WeaponResObj.RemoveEventListener();
            SummonBtnsObj.RemoveEventListener();
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponGaCha, HandleRspWeaponGaCha);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponGaChaLvReward, HandleRspWeaponGaChaLvReward);
        }

        private void HandleCrossDay()
        {
            SummonBtnsObj.Refresh(curSummonType);
        }

        private void HandleRspWeaponGaCha(IMessage message)
        {
            var data = message as RspWeaponGaCha;
            if (data.Status != 0)
            {
                ManagerCenter.UiMgr.SetClick(true, "weapon_summon_block");
                return;
            }
            ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UIHammer);
            ShowResults(data.Rewards);
        }

        private void HandleRspWeaponGaChaLvReward(IMessage message)
        {
            var data = message as RspWeaponGaChaLvReward;
            if (data.Status != 0) return;
            SummonBtnsObj.Refresh(curSummonType);
            RefreshKissInfo();
        }
    }
}
