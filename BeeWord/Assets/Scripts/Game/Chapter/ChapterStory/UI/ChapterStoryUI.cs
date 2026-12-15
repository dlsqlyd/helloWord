using System;
using System.Collections.Generic;
using DG.Tweening;
using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public class ChapterStoryUI : ChapterStoryUIBase
    {
        private const int ChapterConfigIdOffset = 0;
        private const float FadeDuration = 1f;
        private const string PicturePathFormat = "bgs/chapter/{0}.png";

        private int prologueConfigId = 1;
        private bool isPrologue;
        private bool isFinishing;
        private List<string> pictureNames;
        private List<int> textIds;
        private float pageInterval;
        private int pageIndex;
        private int scheduleId;
        private int displayVersion;
        private Action onComplete;
        private CanvasGroup firstPageCanvasGroup;
        private CanvasGroup secondPageCanvasGroup;

        public override void Init()
        {
            base.Init();

            pageInterval = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.ChapterShowTime).Value;
            var cfgs = ConfigCenter.ChapterTextCfgColl.DataItems;
            prologueConfigId = cfgs[0].Id;
            firstPageCanvasGroup = e_img1Rtf.GetComponent<CanvasGroup>();
            secondPageCanvasGroup = e_img2Rtf.GetComponent<CanvasGroup>();
        }

        public override void Refresh()
        {
            base.Refresh();

            ResetState();
            isPrologue = (bool)uiParams[0];
            onComplete = (Action)uiParams[1];

            if (!TryLoadStoryConfig())
            {
                FinishStory(false);
                return;
            }

            e_continueBtn.gameObject.SetActive(true);
            e_continueBtn.GetComponent<TextMeshProUGUI>().text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfNext);

            ShowPage(0, false);
        }

        public override void OnClose()
        {
            CancelPageSchedule();
            InvalidateDisplayRequest();
            StopPageTransitions();
            onComplete = null;
            base.OnClose();
        }

        protected override void OnContinueBtn()
        {
            AdvanceStory();
        }

        protected override void OnContinue1Btn()
        {
            AdvanceStory();
        }

        private bool TryLoadStoryConfig()
        {
            int chapter = DataCenter.AdventureData.BattleChapter;
            int configId = isPrologue ? prologueConfigId : chapter + ChapterConfigIdOffset;
            ChapterTextCfg config = ConfigCenter.ChapterTextCfgColl.GetDataById(configId);

            if (config?.Pic == null || config.TextId == null || config.Pic.Count == 0)
            {
                RELog.LogError($"Chapter story config is invalid. configId: {configId}");
                return false;
            }

            if (config.Pic.Count != config.TextId.Count)
            {
                RELog.LogError($"Chapter story picture and text counts do not match.  configId: {configId}, pictures: {config.Pic.Count}, texts: {config.TextId.Count}");
                return false;
            }

            pictureNames = config.Pic;
            textIds = config.TextId;
            return true;
        }

        private void ResetState()
        {
            CancelPageSchedule();
            InvalidateDisplayRequest();
            StopPageTransitions();

            isFinishing = false;
            pageIndex = 0;
            pictureNames = null;
            textIds = null;
            onComplete = null;

            firstPageCanvasGroup.alpha = 0f;
            secondPageCanvasGroup.alpha = 0f;
        }

        private void AdvanceStory()
        {
            if (isFinishing)
            {
                return;
            }

            CancelPageSchedule();
            InvalidateDisplayRequest();

            int nextPageIndex = pageIndex + 1;
            if (nextPageIndex < pictureNames.Count)
            {
                ShowPage(nextPageIndex, true);
                return;
            }

            FinishStory(true);
        }

        private void ShowPage(int index, bool needFade)
        {
            CancelPageSchedule();
            pageIndex = index;

            bool useFirstPage = index % 2 == 0;
            RectTransform targetRoot = useFirstPage ? e_img1Rtf : e_img2Rtf;
            CanvasGroup targetCanvasGroup = useFirstPage ? firstPageCanvasGroup : secondPageCanvasGroup;
            CanvasGroup previousCanvasGroup = useFirstPage ? secondPageCanvasGroup : firstPageCanvasGroup;
            Image targetImage = useFirstPage ? e_img1Img : e_img2Img;
            Image targetTextBackground = useFirstPage ? e_img1TxtImg : e_img2TxtImg;
            TextMeshProUGUI targetText = useFirstPage ? e_img1Txt : e_img2Txt;

            StopPageTransitions();
            targetRoot.SetSiblingIndex(1);
            targetCanvasGroup.alpha = 0f;
            if (needFade)
            {
                previousCanvasGroup.alpha = 1f;
            }

            RefreshText(targetText, targetTextBackground, index);

            int requestVersion = ++displayVersion;
            string picturePath = string.Format(PicturePathFormat, pictureNames[index]);
            SetBigSprite(targetImage, picturePath, sprite =>
            {
                if (requestVersion != displayVersion || isFinishing)
                {
                    return;
                }

                targetImage.sprite = sprite;
                if (needFade)
                {
                    targetCanvasGroup.DOFade(1f, FadeDuration);
                    previousCanvasGroup.DOFade(0f, FadeDuration);
                }
                else
                {
                    targetCanvasGroup.alpha = 1f;
                    previousCanvasGroup.alpha = 0f;
                }

                ScheduleNextPage();
            });
        }

        private void RefreshText(TextMeshProUGUI text, Image background, int index)
        {
            var languageConfig =
                ConfigCenter.ChapterTextLanguageCfgColl.GetDataById(textIds[index]);
            text.text = languageConfig?.Text ?? string.Empty;

            RectTransform textRect = text.rectTransform;
            LayoutRebuilder.ForceRebuildLayoutImmediate(textRect);
            background.rectTransform.sizeDelta = new Vector2(background.rectTransform.sizeDelta.x, text.preferredHeight + 100f);
            background.rectTransform.anchoredPosition = new Vector2(background.rectTransform.anchoredPosition.x, textRect.anchoredPosition.y - 50f);
        }

        private void ScheduleNextPage()
        {
            CancelPageSchedule();
            scheduleId = RETime.Instance.CreateSchedule(AdvanceStory, pageInterval);
        }

        private void CancelPageSchedule()
        {
            if (scheduleId <= 0)
            {
                return;
            }

            RETime.Instance.UnSchedule(scheduleId);
            scheduleId = 0;
        }

        private void FinishStory(bool saveProgress)
        {
            if (isFinishing)
            {
                return;
            }

            isFinishing = true;
            CancelPageSchedule();
            InvalidateDisplayRequest();
            StopPageTransitions();

            if (saveProgress)
            {
                SaveStoryProgress();
            }

            CloseStory();
        }

        private void SaveStoryProgress()
        {
            if (isPrologue)
            {
                DataCenter.ChapterStoryData.SetFirstStoryComplete();
                return;
            }

            DataCenter.ChapterStoryData.SetChapterStoryComplete(DataCenter.AdventureData.BattleChapter);
        }

        private void CloseStory()
        {
            Action completeCallback = onComplete;
            onComplete = null;
            completeCallback?.Invoke();
            CloseUI();
        }

        private void InvalidateDisplayRequest()
        {
            displayVersion++;
        }

        private void StopPageTransitions()
        {
            firstPageCanvasGroup?.DOKill();
            secondPageCanvasGroup?.DOKill();
        }
    }
}
