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
    public enum TopArenaMainUITabType
    {
        Honor,
        Group,
        Champion
    }

    public class ToparenaMainUI : ToparenaMainUIBase
    {
        public override bool NeedRelease => false; //�Ƿ���Ҫ��UIManager.CloseAllUI �ͷŵ�

        public CommonBtnObj HonorTabBtn;
        public CommonBtnObj GroupTabBtn;
        public CommonBtnObj ChampionTabBtn;

        private ToparenaDataHub dataHub => DataCenter.ToparenaData;

        private TopArenaMainUITabType curTab;

        public override void Init()
        {
            base.Init();
            e_honorObj.SetBaseUI(this);
            e_groupObj.SetBaseUI(this);
            e_championObj.SetBaseUI(this);
            e_honorObj.Init();
            e_groupObj.Init();
            e_championObj.Init();

            HonorTabBtn.Init();
            GroupTabBtn.Init();
            ChampionTabBtn.Init();
        }

        public override void Refresh()
        {
            RefreshTexts();
            InitTabs();
            curTab = (TopArenaMainUITabType)uiParams[0];
            var honorList = dataHub.HonorRankList;
            if (curTab == TopArenaMainUITabType.Honor && honorList.Count == 0)
            {
                curTab = TopArenaMainUITabType.Group;
            }

            if (curTab == TopArenaMainUITabType.Champion && dataHub.CurState < TopArenaState.Taschampion)
            {
                curTab = TopArenaMainUITabType.Group;
            }

            OnChangeTab(curTab);

            var rectTran = e_timeGo.transform as RectTransform;
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTran);
        }

        private void InitTabs()
        {
            // HonorTabBtn.Refresh((int)TopArenaMainUITabType.Honor, GlobalLanguageId.TopArena_seasonRank, OnTabClick);
            // GroupTabBtn.Refresh((int)TopArenaMainUITabType.Group, GlobalLanguageId.TopArena_groupStage, OnTabClick);
            // ChampionTabBtn.Refresh((int)TopArenaMainUITabType.Champion, GlobalLanguageId.TopArena_championStage, OnTabClick);
        }

        private void RefreshTexts()
        {
            // e_recordBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText4);
            // e_rewardBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonReward);
            // e_honorRewardBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonReward);
        }

        private void OnTabClick(int subTab)
        {
            if ((int)curTab == subTab) return;

            // if (subTab == (int)TopArenaMainUITabType.Honor && dataHub.HonorRankList.Count == 0)
            // {
            //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanText8));
            //     return;
            // }
            //
            // if (subTab == (int)TopArenaMainUITabType.Champion && dataHub.CurState < TopArenaState.Taschampion)
            // {
            //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.TopArena_Tips_20));
            //     return;
            // }

            OnChangeTab((TopArenaMainUITabType)subTab);
        }

        private void OnChangeTab(TopArenaMainUITabType tabType)
        {
            curTab = tabType;

            e_timeGo.SetActive(curTab != TopArenaMainUITabType.Honor);

            HonorTabBtn.Select(curTab == TopArenaMainUITabType.Honor, e_honorObj.gameObject);
            GroupTabBtn.Select(curTab == TopArenaMainUITabType.Group, e_groupObj.gameObject);
            ChampionTabBtn.Select(curTab == TopArenaMainUITabType.Champion, e_championObj.gameObject);

            if (curTab == TopArenaMainUITabType.Honor)
            {
                e_honorObj.RefreshContent();
            }
            else if (curTab == TopArenaMainUITabType.Group)
            {
                e_groupObj.RefreshContent();
            }
            else if (curTab == TopArenaMainUITabType.Champion)
            {
                e_championObj.RefreshContent();
            }

            e_honorRewardBtn.gameObject.SetActive(false);
            e_recordBtn.gameObject.SetActive(curTab != TopArenaMainUITabType.Honor);

            // e_zoneTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.TopArena_Tips_11, dataHub.CurZoneId);
            RefreshTime();
        }

        private void RefreshTime()
        {
            if (curTab == TopArenaMainUITabType.Honor)
            {
                return;
            }

            var state = dataHub.CurState;
            string formatTime = GameUtils.FormatTime(dataHub.SeasonCd);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
            // if (state == TopArenaState.Tasgroup)
            // {
            //     e_timeTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanTime4)}{time}";
            // }
            // else if (state == TopArenaState.Taschampion)
            // {
            //     e_timeTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanTime5)}{time}";
            // }
            // else if (state == TopArenaState.TasseasonWait)
            // {
            //     e_timeTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanTime1)}{time}";
            // }
        }

        protected override void OnHonorRewardBtn()
        {
            ToparenaController.Instance.OpenTopArenaRewardUI(ToparenaRewadType.Season);
        }

        protected override void OnRewardBtn()
        {
            ToparenaController.Instance.OpenTopArenaRewardUI(ToparenaRewadType.Season);
        }

        protected override void OnRecordBtn()
        {
            ToparenaController.Instance.OpenTopArenaRecordUI();
        }

        protected override void OnHelpBtn()
        {
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
        }

        private void HandleTimeTick()
        {
            RefreshTime();
        }
    }
}
