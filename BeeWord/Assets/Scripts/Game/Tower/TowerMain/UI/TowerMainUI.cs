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
	public class TowerMainUI : TowerMainUIBase
	{
        public UIPreRewardsObj RewardsObj;
        private TowerDataHub dataHub => DataCenter.TowerData;
        private TowerFloorCfg challengeCfg;
        private bool openRankUI;

        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = this;
            RewardsObj.Init();
            openRankUI = false;
        }

        public override void Refresh()
        {
            TowerController.Instance.SendRankTowerFloor();
            RefreshPanel();
        }

        public override void LanguageChange()
        {
            e_rankTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardText1);
            e_rankBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips6);
            e_preRewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerTips8);
            e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips8);
            e_sweepBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips9);
        }

        private void RefreshPanel()
        {
            RefreshRank();

            challengeCfg = dataHub.GetChallengeFloorCfg();
            if (challengeCfg == null)
            {
                challengeCfg = dataHub.GetPassedTowerMaxFloorCfg();
            }
            e_difficultTxt.text = GameUtils.GetTowerDifficultName(challengeCfg.Chapter);
            e_floorNumTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerTips7, challengeCfg.Floor);
            //RewardsObj.ShowNum(false);
            RewardsObj.RefreshRewards(challengeCfg.RewardFirst);

            RefreshBtns();
        }

        private void RefreshRank()
        {
            int rank = dataHub.SelfRank?.Index ?? 0;
            e_rankNumTxt.text = rank > 0 ? rank.ToString() : ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips21);
        }

        private void RefreshBtns()
        {
            int remainTimes = dataHub.GetAllRemainChallengeTime();
            int maxTimes = dataHub.TowerTimeLimit;
            e_challengeRemainTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerTips9, remainTimes, maxTimes);

            bool allFloorPassed = dataHub.IsAllFloorPassed();
            bool showGrey = remainTimes <= 0;
            GameUtils.SetGrey(e_challengeBtn.transform, showGrey || allFloorPassed);
            GameUtils.SetGreyText(e_challengeBtnTxt, showGrey || allFloorPassed);
            GameUtils.SetGrey(e_sweepBtn.transform, showGrey);
            GameUtils.SetGreyText(e_sweepBtnTxt, showGrey);

            bool showSweepBtn = dataHub.CurPassedFloorCfgId > 0;
            e_sweepBtn.gameObject.SetActive(showSweepBtn);

            RefreshAdBtn();
        }

        private void RefreshAdBtn()
        {
            int totalAdTime = dataHub.TowerADTimeLimit;
            int remainAdTimes = dataHub.GetRemainLookAdTimes();
            e_adBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips11, remainAdTimes, totalAdTime);
        }

        protected override void OnRankBtn()
        {
            openRankUI = true;
            TowerController.Instance.SendRankTowerFloor();
        }

        protected override void OnChallengeBtn()
        {
            bool isAllPassed = dataHub.IsAllFloorPassed();
            if (isAllPassed)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips33));
                return;
            }

            int remainTime = dataHub.GetAllRemainChallengeTime();
            if (remainTime == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText42));
                return;
            }
            //始终是发送当前难度的第一关
            TowerController.Instance.SendBeforeFightSyncTowerFloor(DataCenter.TowerData.GetFirstFloorInCurDiff().Id); // 发送战前同步消息
        }

        protected override void OnSweepBtn()
        {
            int remainTime = dataHub.GetAllRemainChallengeTime();
            if (remainTime == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText42));
                return;
            }

            TowerController.Instance.OpenTowerSweepUI();
        }

        protected override void OnAdBtn()
        {
            int remainAdTimes = dataHub.GetRemainLookAdTimes();
            if (remainAdTimes == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText42));
                return;
            }

            // 判断是否有免广告特权
            if (DataCenter.MonthCardData.AdNormalCardIsBuy || DataCenter.MonthCardData.AdCardIsBuy)
            {
                TowerController.Instance.SendAddFightTimesByAdvTowerFloor();
                return;
            }

            AdsController.Instance.ShowRewardAds("tower_challenge_ads_count", () =>
            {
                TowerController.Instance.SendAddFightTimesByAdvTowerFloor();
            });
        }

        protected override void OnHelpBtn()
        {
            InformController.Instance.OpenInformUI(HelpInfoType.Tower);
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        protected override void OnPreViewRewardBtn()
        {
            TowerController.Instance.OpenTowerRewardUI();
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspQuickFightTowerFloor, HandleRspQuickFightTowerFloor);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRankTowerFloor, HandleRspRankTowerFloor);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAddFightTimesByAdvTowerFloor, HandleRspAddFightTimesByAdvTowerFloor);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspQuickFightTowerFloor, HandleRspQuickFightTowerFloor);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRankTowerFloor, HandleRspRankTowerFloor);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAddFightTimesByAdvTowerFloor, HandleRspAddFightTimesByAdvTowerFloor);
        }

        private void HandleCrossDay()
        {
            RefreshBtns();
        }

        private void HandleRspQuickFightTowerFloor(IMessage message)
        {
            RspQuickFightTowerFloor data = message as RspQuickFightTowerFloor;
            if (data.Status != 0) return;
            RefreshBtns();
        }

        // 世界boss排行榜
        private void HandleRspRankTowerFloor(IMessage message)
        {
            RspRankTowerFloor data = message as RspRankTowerFloor;
            if (data.Status != 0) return;
            if (openRankUI)
            {
                openRankUI = false;
                TowerController.Instance.OpenTowerRankUI();
            }
            RefreshRank();
        }

        private void HandleRspAddFightTimesByAdvTowerFloor(IMessage message)
        {
            RspAddFightTimesByAdvTowerFloor data = message as RspAddFightTimesByAdvTowerFloor;
            if (data.Status != 0) return;
            RefreshBtns();
        }

    }
}
