using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class DailyTaskUI : DailyTaskUIBase
    {
        private DailyTaskDataHub DataHub => DataCenter.DailyTaskData;
        private List<Transform> progressGiftList;
        public UIPreRewardsObj progressGiftPreObj;
        private List<DailyTaskEntity> filteredTaskEntities = new List<DailyTaskEntity>(); // 存储过滤后的任务列表

        public override void Init()
        {
            base.Init();
            e_scroll.baseUI = this;
            progressGiftPreObj.baseUI = this;
            progressGiftPreObj.Init();
            progressGiftList = new List<Transform>();
            var dataItems = ConfigCenter.TaskDailyProgressCfgColl.DataItems;
            var dataItemsCount = dataItems.Count;
            for (int i = 0; i < dataItemsCount; i++)
            {
                var gift = Instantiate(e_giftContentRtf.GetChild(0), e_giftContentRtf);
                var giftEffect = gift.GetComponentInChildren<UIEffect>(includeInactive: true);
                transform.GetComponent<UIResContainer>().uiEffectList.Add(giftEffect);
                gift.name = $"gift_{i + 1}"; 
                this.SetImageSprite(gift.GetComponent<Image>(),GameConst.ImageActivityCircusPath,
                    ConfigCenter.TaskDailyProgressCfgColl.GetDataById(i+1).RewardShow);
                this.SetImageSprite(gift.Find("get_1_rtf").GetComponent<Image>(),GameConst.ImageActivityCircusPath,
                    ConfigCenter.TaskDailyProgressCfgColl.GetDataById(i+1).RewardShow);
                gift.GetChild(1).GetComponent<TextMeshProUGUI>().text = 
                    ConfigCenter.TaskDailyProgressCfgColl.GetDataById(i + 1).ActivePoint.ToString();
                progressGiftList.Add(gift);
            }

            e_giftContentRtf.GetChild(0).GetComponent<CanvasGroup>().alpha = 0;
            for (var i = 0; i < progressGiftList.Count; i++)
            {
                var index = i + 1;
                progressGiftList[i].GetComponent<UIClickEvent>().AddClickListener(() => OnClickProgressGift(index));
            }
        }
        private void UpdateSpacing(Transform transform, HorizontalLayoutGroup layout)
        {
            RectTransform rt = (RectTransform)transform;
            float totalWidth = rt.rect.width;
            float childrenWidthSum = 0;
            int childCount = transform.childCount;

            // 计算所有子元素的总宽度
            for (int i = 0; i < childCount; i++)
            {
                RectTransform childRt = (RectTransform)transform.GetChild(i);
                childrenWidthSum += childRt.rect.width;
            }

            // 剩下的空间，平分到元素之间
            float availableSpace = totalWidth - childrenWidthSum;
            if (childCount > 1 && availableSpace > 0)
            {
                float spacing = availableSpace / (childCount - 1);
                layout.spacing = spacing;
            }
            else
            {
                layout.spacing = 0;
            }
        }

        public override void InitEventListener()
        {
            base.InitEventListener();
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTimeText);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawDailyProgress,
                HandleGetProgressReward);
            DataEvent.DailyTaskContainer.AddListener(DailyTaskEventType.TaskNumRefresh, HandleTaskNumRefresh);
        }

        public override void RemoveEventListener()
        {
            base.RemoveEventListener();
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTimeText);
            DataEvent.DailyTaskContainer.RemoveListener(DailyTaskEventType.TaskNumRefresh, HandleTaskNumRefresh);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawDailyProgress,
                HandleGetProgressReward);
        }
        
        private void HandleTaskNumRefresh()
        {
            // Refresh();
            e_scroll.RefreshAll();
            RefreshProgress();
        }

        public override void Refresh()
        {
            e_scroll.ClearCells();
            UpdateSpacing(e_giftContentRtf, e_giftContentRtf.GetComponent<HorizontalLayoutGroup>());
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_giftContentRtf);
            // for (var i = 0; i < progressGiftList.Count; i++)
            // {
            //     progressGiftList[i].GetChild(1).GetComponent<TextMeshProUGUI>().text =
            //         ConfigCenter.TaskDailyProgressCfgColl.GetDataById(i + 1).ActivePoint.ToString();
            // }

            // 过滤TaskDisplay值为0的项（不修改原始列表，而是创建新列表）
            var filteredEntities = DataHub.TaskEntityList.Where(entity => entity.Cfg.TaskDisplay != 0).ToList();
            e_scroll.RefillCells(filteredEntities.Count);
            
            // 保存过滤后的列表供OnScrollRefresh使用
            filteredTaskEntities = filteredEntities;

            RefreshTimeText();
            RefreshProgress();
        }

        public override void LanguageChange()
        {
            base.LanguageChange();
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTaskDaily1);
            e_taskTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTaskDaily2);
        }

        private void RefreshProgress()
        {
            var dataItems = ConfigCenter.TaskDailyProgressCfgColl.DataItems;
            if (dataItems == null || dataItems.Count == 0) return;

            float sc = DataHub.Score;
            float totalFillAmount = 0;
            float stepFillAmount = (1- (dataItems.Count-1)*0.1f)/dataItems.Count;
            List<(float,float)> fillAmounts = new List<(float,float)>();
            for (int i = 0; i < dataItems.Count; i++)
            {
                fillAmounts.Add((i * 0.1f + stepFillAmount * i, i * 0.1f + stepFillAmount * i + stepFillAmount));
            }

            for (int i = 0; i < dataItems.Count; i++)
            {
                float prevLevel = i == 0 ? 0 : dataItems[i - 1].ActivePoint;
                float curLevel = dataItems[i].ActivePoint;

                if (sc < curLevel && sc >= prevLevel)
                {
                    float ratio = (sc - prevLevel) / (curLevel - prevLevel);
                    totalFillAmount= fillAmounts[i].Item1+ ratio * (fillAmounts[i].Item2 - fillAmounts[i].Item1);
                    break;
                }
                else if(sc>=curLevel)
                {
                    totalFillAmount = 1;
                    //     if (sc > prevLevel)
                    //     {
                    //         float ratio = (sc - prevLevel) / (curLevel - prevLevel);
                    //         totalFillAmount += ratio * stepFillAmount;
                    //         totalFillAmount= fillAmounts[i].Item1+ ratio * (fillAmounts[i].Item2 - fillAmounts[i].Item1);
                    //     }
                    //
                }
            }
            
            e_fillImg.fillAmount = totalFillAmount;
            e_curScoreTxt.text = sc.ToString();

            for (var i = 0; i < dataItems.Count; i++)
            {
                var got = DataHub.IsGotScoreReward(dataItems[i].Id);
                var canClaim = !got && sc >= dataItems[i].ActivePoint;
                var animator = progressGiftList[i].GetComponent<Animator>();

                // 可领取时播放动画（重启动画），否则关闭
                if (canClaim)
                {
                    animator.enabled = false;
                    animator.enabled = true;
                }
                else
                {
                    animator.enabled = false;
                }

                progressGiftList[i].GetChild(0).gameObject.SetActive(got);
                GameUtils.SetGrey(progressGiftList[i].GetComponent<Image>(), got);
            }
        }

        private void OnClickProgressGift(int idx)
        {
            if (DataHub.Score >= ConfigCenter.TaskDailyProgressCfgColl.GetDataById(idx).ActivePoint &&
                !DataHub.IsGotScoreReward(idx))
            {
                DailyTaskController.Instance.SendDrawDailyProgress(ConfigCenter.TaskDailyProgressCfgColl
                    .GetDataById(idx).Id);
                progressGiftList[idx - 1].GetComponent<Animator>().enabled = false;
                progressGiftList[idx -1].Find("ui_gift_effect").gameObject.SetActive(false);
            }
            else
            {
                e_showRewardsImg.gameObject.SetActive(true);
                e_showRewardsImg.transform.position = progressGiftList[idx - 1].position + new Vector3(0, 0.5f, 0);
                var rewards = ConfigCenter.TaskDailyProgressCfgColl.GetDataById(idx).Reward;
                progressGiftPreObj.RefreshRewards(rewards, center: true);
            }
        }

        private void RefreshTimeText()
        {
            string formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd);
            string time = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips2), formatTime);
            e_timeTxt.text = time;
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_timeNodeRtf);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnShowRewardsCloseBtn()
        {
            e_showRewardsImg.gameObject.SetActive(false);
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as DailyTaskUICell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            base.OnScrollRefresh(idx, baseCell);
            var cell = baseCell as DailyTaskUICell;
            // 使用过滤后的列表，确保idx对应正确的任务
            var filteredEntities = DataHub.TaskEntityList.Where(entity => entity.Cfg.TaskDisplay != 0).ToList();
            cell.RefreshTask(filteredEntities[idx]);
        }

        private void HandleGetProgressReward(IMessage msg)
        {
            RspDrawDailyProgress rspDraw = msg as RspDrawDailyProgress;
            if (rspDraw.Status != 0)
            {
                return;
            }

            for (var i = 0; i < progressGiftList.Count; i++)
            {
                if (rspDraw.ProgressId == i + 1)
                {
                    progressGiftList[i].GetChild(0).gameObject.SetActive(true);
                    GameUtils.SetGrey(progressGiftList[i].GetComponent<Image>(), true);
                }
            }
        }
    }
}