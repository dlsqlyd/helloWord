using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class ArenaMainUI : ArenaMainUIBase
	{
        public override bool FullScreen => false;

        public List<ArenaTopRoleRankObj> TopRankObjs;
        public CommonResObj CommonRes1Obj;
        public CommonRankObj SelfRankObj;

        private ArenaDataHub dataHub => DataCenter.ArenaData;
        private int syncTime = 10;
        private int cutdownTime;

        private int curRoleId = 1;

        public override void Init()
        {
            base.Init();
            CommonRes1Obj.SetBaseUI(this);
            CommonRes1Obj.Init();
            SelfRankObj.SetBaseUI(this);
            SelfRankObj.Init();
            for (int i = 0; i < TopRankObjs.Count; i++)
            {
                var obj = TopRankObjs[i];
                obj.SetBaseUI(this);
                obj.Init();
            }
            AdaptUI();
        }

        private void AdaptUI()
        {
            var scrollRect = e_rankScroll.GetComponent<ScrollRect>();
            var rectScroll = e_rankScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        public override void LanguageChange()
        {
            base.LanguageChange();
            e_rankTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardText1);
            e_myRankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips12);
            e_historyBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRecordTitle);
            e_rewardBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaReward);
            e_formationBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaDefenceLine);
            e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChallenge);
            e_shopTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips26);
        }

        public override void Refresh()
        {
            RefreshPanel();
        }

        private void RefreshPanel()
        {
            CommonRes1Obj.Refresh();
            RefreshTime();
            int maxFreeTimes = dataHub.MaxFreeTimes;
            e_challengeTicketImg.gameObject.SetActive(false/*dataHub.FreeTicket <= 0*/);
            if (dataHub.FreeTicket > 0)
                e_challengeRemainTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChallengeText, dataHub.FreeTicket, maxFreeTimes);
            else
                e_challengeRemainTxt.text = "";

            RefreshTop3View();

            //刷新排行榜信息
            e_rankScroll.RefillCells(dataHub.NormalRankInfos.Count);

            //显示自己的信息
            SelfRankObj.Refresh(dataHub.RankSelfInfo);

            LayoutRebuilder.ForceRebuildLayoutImmediate(e_challengeLayoutRtf);
        }

        private void RefreshTime()
        {
            e_countdownTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaSeasonEnd)}<color={GameConst.Green1Golor}>{GameUtils.FormatTime(dataHub.SeasonCd)}</color>";
        }

        private void RefreshTop3View()
        {
            for (int i = 0; i < TopRankObjs.Count; i++)
            {
                var obj = TopRankObjs[i];
                obj.gameObject.SetActive(false);
            }

            var rankInfos = dataHub.NormalRankInfos;
            if (rankInfos == null)
            {
                return;
            }

            int _count = Mathf.Min(dataHub.NormalRankInfos.Count, 3);
            for (int i = 0; i < _count; i++)
            {
                var rankInfo = dataHub.NormalRankInfos[i];
                var campDigest = dataHub.No123RoleWears[i];
                var obj = TopRankObjs[i];
                obj.gameObject.SetActive(true);
                obj.Refresh(rankInfo, campDigest);
            }
        }

        protected override void OnRankScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ArenaMainUIRankCell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnRankScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ArenaMainUIRankCell;
            cell.Refresh(dataHub.NormalRankInfos[idx]);
        }

        protected override void OnChallengeBtn()
        {
            long ticketNum = DataCenter.ArenaData.Ticket;
            //门票不足 且 免费挑战次数不足
            if (ticketNum <= 0 && DataCenter.ArenaData.FreeTicket <= 0)
            {
                //可以购买挑战次数
                if (DataCenter.ArenaData.BuyTimes < DataCenter.ArenaData.TicketDimondsCfg.Value)
                {
                    ArenaController.Instance.OpenArenaBuyTicketUI();
                }
                else
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaChallengeTips));
            }
            else
            {
                ArenaController.Instance.OpenArenaChallengeUI();
            }
        }

        protected override void OnHistoryBtn()
        {
            ArenaController.Instance.OpenArenaHistoryUI();
        }

        override protected void OnRewardBtn()
        {
            ArenaController.Instance.OpenArenaRewardUI();
        }

        protected override void OnFormationBtn()
        {
            var defForm = DataCenter.ArenaData.GetArenaForm(curRoleId, ArenaFormModeType.DEF_Mode);
            FormationUIData uiData = new FormationUIData(FormationUIType.Arena, ArenaFormModeType.DEF_Mode);
            uiData.SelfFormInfo = defForm;
            ArenaController.Instance.OpenArenaFormationUI(uiData);
        }

        protected override void OnHelpBtn()
        {
            InformController.Instance.OpenInformUI(HelpInfoType.Arena);
        }

        protected override void OnShopBtn()
        {
            // 竞技商店
            GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Shop, (int)BottomPageTag.ShopMain, 2);
        }

        protected override void OnIconBtn()
        {
            // 竞技商店
            GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Shop, (int)BottomPageTag.ShopMain, 2);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            base.InitEventListener();
            CommonRes1Obj.InitEventListener();
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncSingleArena, HandleSyncSingleArena);
        }

        public override void RemoveEventListener()
        {
            base.RemoveEventListener();
            CommonRes1Obj.RemoveEventListener();
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncSingleArena, HandleSyncSingleArena);
        }

        private void HandleTimeTick()
        {
            if (cutdownTime <= 0)
            {
                cutdownTime = syncTime;
                if (DataCenter.ArenaData.IsSetFormat)
                    ArenaController.Instance.SyncArenaData();
            }
            else
                cutdownTime--;

            RefreshTime();
        }

        private void HandleSyncSingleArena(IMessage message)
        {
            var data = message as RspSyncSingleArena;
            if (data.Status != 0) return;
            RefreshPanel();
        }
    }
}
