using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Qd.Proto;
using Google.Protobuf;

namespace Slot.Game
{
    public class ToparenaHallUI : ToparenaHallUIBase
    {
        public override bool FullScreen => false;
        public RankCell SelfRankCell;

        private ToparenaDataHub dataHub => DataCenter.ToparenaData;
        private TopArenaState lastState;


        public override void Init()
        {
            base.Init();
            SelfRankCell.SetParentUI(this);
            SelfRankCell.Init();
            SelfRankCell.SetImgBtnCallBack(() =>
            {
                RectTransform iconRtf = (RectTransform)SelfRankCell.ImgBtn.transform;
                CommonPopUIController.Instance.OpenIconTips(iconRtf.position, ItemConst.TopArenaScore);
            });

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

        public override void Refresh()
        {
            lastState = dataHub.CurState;
            RefreshTexts();
            RefreshPanel();
            dataHub.SetSeen(true);
        }

        private void RefreshTexts()
        {
            // e_recordBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText4);
            // e_rewardBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonReward);
            // e_selfRankTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMyRank1);
        }

        private void RefreshPanel()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.TopArena_selectionStage);
            // e_zoneTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.TopArena_Tips_11, dataHub.CurZoneId);
            RefreshBottoms();
            RefreshRank();
            RefreshTime();
        }

        private void RefreshBottoms()
        {
            var state = dataHub.CurState;
            bool isFullPeople = dataHub.TrialRankList.Count >= 64;

            e_challengeBtn.gameObject.SetActive(state == TopArenaState.Tastrials);
            e_tipsTxt.gameObject.SetActive(state != TopArenaState.Tastrials);
            if (state == TopArenaState.Tastrials)
            {
                int maxTime = dataHub.MaxFreeTime;
                int remainTime = dataHub.GetRemainFreeTime();
                string str = $"({remainTime}/{maxTime})";
                // e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.TopArena_Button_1, str);
            }

            // if (state == TopArenaState.Tasclose)
            // {
            //     e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanText11); // 当前参赛人数不足以参加后续比赛
            // }
            // else if (isFullPeople)
            // {
            //     e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanText9); // 选拔赛已结束
            // }
            // else
            // {
            //     e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.TopArena_Tips_14); // 当前参赛人数不足以参加后续比赛
            // }
        }

        private void RefreshRank()
        {
            SelfRankCell.RefreshSelfTopArenaHallRank(dataHub.TrialRankSelf);
            e_rankScroll.RefillCells(dataHub.TrialRankList.Count);
        }

        private void RefreshTime()
        {
            var state = dataHub.CurState;
            string formatTime = GameUtils.FormatTime(dataHub.SeasonCd);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);

            // if (state == TopArenaState.Tastrials)
            // {
            //     // e_timeTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanTime2)}{time}";
            // }
            // else if (state == TopArenaState.TastrialsWait)
            // {
            //     bool isFullPeople = dataHub.TrialRankList.Count >= 64;
            //     if (isFullPeople)
            //     {
            //         e_timeTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanTime3)}{time}";
            //     }
            //     else
            //     {
            //         e_timeTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanTime1)}{time}";
            //     }
            // }
            // else if (state == TopArenaState.Tasclose)
            // {
            //     e_timeTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanTime1)}{time}";
            // }
        }

        protected override void OnRankScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as RankCell;
            cell.SetParentUI(this);
            cell.Init();
            cell.SetImgBtnCallBack(() =>
            {
                RectTransform iconRtf = (RectTransform)cell.ImgBtn.transform;
                CommonPopUIController.Instance.OpenIconTips(iconRtf.position, ItemConst.TopArenaScore);
            });
        }

        protected override void OnRankScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as RankCell;
            var rankInfo = dataHub.TrialRankList[idx];
            cell.RefreshTopArenaHallRank(rankInfo);
        }

        protected override void OnChallengeBtn()
        {
            int remainTime = dataHub.GetRemainFreeTime();
            if (remainTime == 0)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.TopArena_Tips_12));
                return;
            }

            if (dataHub.IsTrialDailySettle)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText30));
                return;
            }

            ToparenaController.Instance.OpenTopArenaRecommendUI();
        }

        protected override void OnRewardBtn()
        {
            ToparenaController.Instance.OpenTopArenaRewardUI(ToparenaRewadType.Daily);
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
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncTopArena, HandleRspSyncTopArena);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncTopArena, HandleRspSyncTopArena);
        }

        private void HandleTimeTick()
        {
            RefreshTime();
        }

        private void HandleRspSyncTopArena(IMessage msg)
        {
            var data = msg as RspSyncTopArena;
            if (data.Status != 0) return;

            var curState = dataHub.CurState;
            if (lastState != curState)
            {
                lastState = curState;
                if (curState == TopArenaState.Tasgroup)
                {
                    // string content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanText1);
                    // var tipsData = new CommonTipsPopUI.TipsData()
                    // {
                    //     Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
                    //     Content = content,
                    //     OkCall = () =>
                    //     {
                    //         ToparenaController.Instance.CloseAllUI();
                    //     },
                    //     CancelCall = () =>
                    //     {
                    //         ToparenaController.Instance.CloseAllUI();
                    //     }
                    // };
                    // CommonPopUIController.Instance.OpenTips(tipsData);
                    return;
                }
            }

            RefreshPanel();
        }

    }
}
