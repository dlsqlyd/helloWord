#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using Slot.Data;
using Spine.Unity;
namespace Slot.Game
{
	public class GuildMainObj : GuildMainObjBase
	{
        public SkeletonGraphic MachineSpine;
        private GuildDataHub dataHub => DataCenter.GuildData;

        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            RefreshTexts();
        }

        public override void RefreshContent()
        {
            var sortObjHelper = GetComponent<UISortObjHelper>();
            sortObjHelper?.SortObjList(baseUI.BaseCanvas.sortingOrder);
            GameUtils.SetAnimation(MachineSpine, "idle", true);
            RefreshMachine();
        }

        private void RefreshTexts()
        {
            e_shopBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild21);
            e_managerBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild22);
            e_roomBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild27);
            e_donationTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild125);
        }

        private void RefreshMachine()
        {
            // 刷新刻度，压力计进度
            // 显示是否可领取捐献奖励特效
            var canRewardIds = dataHub.GetDonationCanRewardCfgIds();
            e_donationRewardBoxEffectGo.SetActive(canRewardIds.Count > 0);

            int weeklyDonate = dataHub.WeeklyDonate;
            var cfgs = ConfigCenter.GuildDonateProgressCfgColl.DataItems;
            var maxProgress = cfgs[cfgs.Count - 1].Progress;
            float progress = (float)weeklyDonate / maxProgress;
            progress = Mathf.Clamp01(progress);
            bool clockwise = true;      // 是否顺时针旋转
            float t = clockwise ? progress : (1 - progress);
            float angle = Mathf.Lerp(100, -100, t);
            e_compassProgressRtf.localRotation = Quaternion.Euler(0, 0, angle);

            e_markCircleImg.fillAmount = progress;
        }



        protected override void OnDonationBtn()
        {
            GuildController.Instance.OpenGuildDonationMainUI();
        }

        protected override void OnShopBtn()
        {
            // 联盟商店
            GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Shop, (int)BottomPageTag.ShopMain, 1);
        }

        protected override void OnManagerBtn()
        {
            GuildController.Instance.OpenGuildManagerUI();
        }

        protected override void OnRoomBtn()
        {
            // 打开联盟boss界面
            GuildController.Instance.OpenGuildBossUI();
        }

        protected override void OnInfoBtn()
        {
            InformController.Instance.OpenInformUI(HelpInfoType.Guild);
        }

        protected override void OnBackBtn()
        {
            //CloseUI();
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildDonate, HandleGuildDonate);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildDonateReward, HandleGuildDonateReward);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildDonate, HandleGuildDonate);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildDonateReward, HandleGuildDonateReward);
        }

        private void HandleGuildDonate(IMessage message)
        {
            var data = message as RspGuildDonate;
            if (data.Status != 0)
            {
                return;
            }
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
