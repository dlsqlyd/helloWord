#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Spine.Unity;
using System.Collections.Generic;
using Qd.Proto;
using SP.Base;
using Google.Protobuf;

namespace Slot.Game
{
	public class GuildDonationMainUI : GuildDonationMainUIBase
	{
        public override bool FullScreen => false;
        private GuildDataHub dataHub => DataCenter.GuildData;
        public List<GuildDonationProgressObj> DonationProgressObjs;
        public CommonConsume2Obj ItemDonateConsumeObj;
        public CommonConsume2Obj DiamondDonateConsumeObj;
        public SkeletonGraphic MachineSpine;
        public Animator BoxAnimator;

        private const float DonationRewardToastGroupInterval = 0f;

        private bool isInDonation;
        private float nextDonationRewardToastGroupTime;
        private GuildDonationRewardToastObj donationRewardToastTemplate;
        private readonly List<int> donationRewardToastDelayScheduleIds = new List<int>();

        public override void Init()
        {
            base.Init();
            ItemDonateConsumeObj.SetBaseUI(this);
            ItemDonateConsumeObj.Init();
            DiamondDonateConsumeObj.SetBaseUI(this);
            DiamondDonateConsumeObj.Init();
            for (int i = 0; i < DonationProgressObjs.Count; i++)
            {
                var obj = DonationProgressObjs[i];
                obj.SetBaseUI(this);
                obj.Init();
            }
            InitDonationRewardToastTemplate();
        }

        public override void Refresh()
        {
            RefreshLanguage();
            isInDonation = false;
            RefreshMachine();
            RefreshDonationBtn();
            RefreshMachineProgressObjs();
        }

        private void RefreshLanguage()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild125);
            e_donationDescTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild126);
            e_itemDonationBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild23);
            e_diamondDonationBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild23);
            e_diamondProgressTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild24, dataHub.GuildChangeDiamondDonationProgress);
        }

        private void RefreshDonationBtn()
        {
            e_machineEffectGo.SetActive(false);
            long ownDonate = DataCenter.BagData.GetItemNum(ItemConst.GuildDonateId);
            ItemDonateConsumeObj.Refresh(ItemConst.GuildDonateId, ownDonate, true, false, false, false);
            long diamondCost = dataHub.GetDiamondDonateCost();
            DiamondDonateConsumeObj.Refresh(ItemConst.DiamondId, diamondCost, true, false, false, false);

            int diamondRemainTime = dataHub.GetDiamondDonateRemainTime();
            e_diamondDonationTimeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerTips9, diamondRemainTime, dataHub.GuildChangeDiamondDonationLimit);
        }

        private void RefreshMachine()
        {
            // 刷新刻度，压力计进度
            // 显示是否可领取捐献奖励特效
            var canRewardIds = dataHub.GetDonationCanRewardCfgIds();
            e_donationRewardBoxEffectGo.SetActive(canRewardIds.Count > 0);
            BoxAnimator.enabled = canRewardIds.Count > 0;

            int weeklyDonate = dataHub.WeeklyDonate;
            int nextProgress = 0;
            var cfgs = ConfigCenter.GuildDonateProgressCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                int score = cfg.Progress;
                if (score > weeklyDonate)
                {
                    nextProgress = score;
                    break;
                }
            }

            var maxProgress = cfgs[cfgs.Count - 1].Progress;
            if (nextProgress == 0) nextProgress = maxProgress;
            e_donationCurProgressTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips35, weeklyDonate, nextProgress);

            float progress = (float)weeklyDonate / maxProgress;
            progress = Mathf.Clamp01(progress);
            bool clockwise = true;      // 是否顺时针旋转
            float t = clockwise ? progress : (1 - progress);
            float angle = Mathf.Lerp(100, -100, t);
            e_compassProgressRtf.localRotation = Quaternion.Euler(0, 0, angle);

            e_markCircleImg.fillAmount = progress;
        }

        private void RefreshMachineProgressObjs()
        {
            var cfgs = ConfigCenter.GuildDonateProgressCfgColl.DataItems;
            for (int i = 0; i < DonationProgressObjs.Count; i++)
            {
                var obj = DonationProgressObjs[i];
                var cfg = cfgs[i];
                obj.Refresh(cfg);
            }
        }

        private void PlayMachineDonationAnim(Rewards rewards)
        {
            e_machineEffectGo.SetActive(true);
            // 播放机器动画
            GameUtils.SetAnimation(MachineSpine, "open", false);
            float animTime = 1.0f;
            RETime.Instance.CreateSchedule(() =>
            {
                isInDonation = false;
                //GameUtils.ShowServerRewards(rewards); // 不走弹窗奖励展示了，改走飘字奖励
                ShowDonationReward(rewards);
                e_machineEffectGo.SetActive(false);
                GameUtils.SetAnimation(MachineSpine, "idle", true);
            }, animTime);
        }

        // 显示捐献动画
        private void ShowDonationReward(Rewards data)
        {
            var rewards = DataUtils.ServerRewardsConvertReward(data);
            var rewardList = new List<RewardData>();
            for (int i = 0; i < rewards.Count; i++)
            {
                var reward = rewards[i];
                if (reward.Type != RewardType.Item || reward.Count <= 0) continue;
                rewardList.Add(reward);
            }

            if (rewardList.Count <= 0) return;

            DelayPlayDonationRewardToastGroup(rewardList);
        }

        private void DelayPlayDonationRewardToastGroup(List<RewardData> rewards)
        {
            float now = Time.time;
            float delayTime = Mathf.Max(0, nextDonationRewardToastGroupTime - now);
            nextDonationRewardToastGroupTime = Mathf.Max(now, nextDonationRewardToastGroupTime) + DonationRewardToastGroupInterval;

            if (delayTime <= 0)
            {
                PlayDonationRewardToastGroup(rewards);
                return;
            }

            int scheduleId = 0;
            scheduleId = RETime.Instance.CreateSchedule(() =>
            {
                donationRewardToastDelayScheduleIds.Remove(scheduleId);
                PlayDonationRewardToastGroup(rewards);
            }, delayTime);
            donationRewardToastDelayScheduleIds.Add(scheduleId);
        }

        private void PlayDonationRewardToastGroup(List<RewardData> rewards)
        {
            if (rewards == null) return;
            int rewardsCount = rewards.Count;

            if (rewardsCount <= 0) return;

            float firstStartY = GuildDonationRewardToastObj.StartY + (rewardsCount - 1) * GuildDonationRewardToastObj.SpacingY * 0.5f;
            for (int i = 0; i < rewardsCount; i++)
            {
                var toastObj = GetToastObj();
                if (toastObj == null) continue;

                var reward = rewards[i];
                float startY = firstStartY - i * GuildDonationRewardToastObj.SpacingY;
                toastObj.Refresh(reward.Id, reward.Count, startY, startY + GuildDonationRewardToastObj.MoveY);
            }
        }

        private void InitDonationRewardToastTemplate()
        {
            if (e_donationToastNodeRtf == null) return;
            if (e_donationToastNodeRtf.childCount <= 0) return;

            donationRewardToastTemplate = e_donationToastNodeRtf.GetChild(0).GetComponent<GuildDonationRewardToastObj>();
            if (donationRewardToastTemplate == null) return;

            donationRewardToastTemplate.SetBaseUI(this);
            donationRewardToastTemplate.Init();
            donationRewardToastTemplate.gameObject.SetActive(false);
        }

        private GuildDonationRewardToastObj GetToastObj()
        {
            if (e_donationToastNodeRtf == null) return null;
            if (donationRewardToastTemplate == null)
            {
                InitDonationRewardToastTemplate();
            }

            for (int i = 0; i < e_donationToastNodeRtf.childCount; i++)
            {
                var child = e_donationToastNodeRtf.GetChild(i);
                if (child.gameObject.activeSelf) continue;

                var toastObj = child.GetComponent<GuildDonationRewardToastObj>();
                if (toastObj != null) return toastObj;
            }

            if (donationRewardToastTemplate == null) return null;

            var obj = Instantiate(donationRewardToastTemplate, e_donationToastNodeRtf, false);
            obj.SetBaseUI(this);
            obj.Init();
            obj.gameObject.SetActive(false);
            return obj;
        }

        private void ClearDonationRewardToast()
        {
            for (int i = 0; i < donationRewardToastDelayScheduleIds.Count; i++)
            {
                RETime.Instance.UnSchedule(donationRewardToastDelayScheduleIds[i]);
            }
            donationRewardToastDelayScheduleIds.Clear();
            nextDonationRewardToastGroupTime = 0;

            if (e_donationToastNodeRtf == null) return;

            for (int i = 0; i < e_donationToastNodeRtf.childCount; i++)
            {
                e_donationToastNodeRtf.GetChild(i).gameObject.SetActive(false);
            }
        }


        protected override void OnItemDonationBtn()
        {
            if (!ItemDonateConsumeObj.Enough)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }
            if (isInDonation) return;
            isInDonation = true;
            GuildController.Instance.SendGuildDonate(GuildDonationType.Item, ItemDonateConsumeObj.Cost);
        }

        protected override void OnDiamondDonationBtn()
        {
            if (!DiamondDonateConsumeObj.Enough)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon4));
                return;
            }

            int diamondRemainTime = dataHub.GetDiamondDonateRemainTime();
            if (diamondRemainTime <= 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText42));
                return;
            }

            if (isInDonation) return;
            isInDonation = true;
            GuildController.Instance.SendGuildDonate(GuildDonationType.Diamond, DiamondDonateConsumeObj.Cost);
        }

        protected override void OnDonationRewardBtn()
        {
            // 捐献领奖
            var canRewardIds = dataHub.GetDonationCanRewardCfgIds();
            if (canRewardIds.Count > 0)
            {
                GuildController.Instance.SendGuildDonateReward(canRewardIds);
                return;
            }

            GuildController.Instance.OpenGuildDonationUI();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            ItemDonateConsumeObj.InitEventListener();
            DiamondDonateConsumeObj.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildDonate, HandleGuildDonate);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildDonateReward, HandleGuildDonateReward);
        }

        public override void RemoveEventListener()
        {
            ItemDonateConsumeObj.RemoveEventListener();
            DiamondDonateConsumeObj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildDonate, HandleGuildDonate);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildDonateReward, HandleGuildDonateReward);
        }

        public override void OnClose()
        {
            ClearDonationRewardToast();
        }

        private void HandleGuildDonate(IMessage message)
        {
            var data = message as RspGuildDonate;
            if (data.Status != 0)
            {
                isInDonation = false;
                return;
            }

            PlayMachineDonationAnim(data.Rewards);
            RefreshDonationBtn();
            RefreshMachine();
        }

        private void HandleGuildDonateReward(IMessage message)
        {
            var data = message as RspGuildDonateReward;
            if (data.Status != 0) return;
            RefreshMachine();
        }

    }
}

#endif  // [disabled]
