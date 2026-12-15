using UnityEngine;
using TMPro;
using System;
using SP.Base;

namespace SP.Framework
{
    public class LoadingUI : MonoBehaviour
    {
        private const float TickInterval = 0.017f;
        private const float CatchUpSpeed = 75f;
        private const float CreepSpeed = 4f;
        private const float FinishSpeed = 95f;
        private const float FinishVisibleTime = 0.15f;

        public RESlider slider;
        public TextMeshProUGUI tmp;
        public TextMeshProUGUI loadingNum;
        public Action closeLoadingCallback;
        public RectTransform sliderTrans;
        public RectTransform spineRoot;

        private Canvas canvas;
        private float curProgress;
        private int displayProgress;
        private int destProgress;
        private float visualTargetProgress;
        private string loadingStr;
        private int sId;
        private float finishVisibleEndTime;
        private float sliderLength;
        private float startSpineX;
        private float startSpineY;
        private int extraProgress;

        private void Awake()
        {
            canvas = GetComponent<Canvas>();
            sliderLength = sliderTrans.sizeDelta.x;
            startSpineX = spineRoot.anchoredPosition.x;
            startSpineY = spineRoot.anchoredPosition.y;
        }

        private void OnDestroy()
        {
            if (sId > 0)
            {
                RETime.Instance.UnSchedule(sId);
                sId = 0;
            }
        }

        public void InitLoading(string loadingStr, Action closeLoadingCallback = null)
        {
            if (sId > 0)
            {
                RETime.Instance.UnSchedule(sId);
                sId = 0;
            }

            this.loadingStr = loadingStr;
            this.closeLoadingCallback = closeLoadingCallback;
            curProgress = 0;
            displayProgress = 0;
            destProgress = 0;
            visualTargetProgress = 0;
            finishVisibleEndTime = 0;
            extraProgress = 0;
            tmp.text = loadingStr;
            slider.value = 0;
            loadingNum.text = $"{displayProgress}%";
            spineRoot.anchoredPosition = new Vector2(startSpineX, startSpineY);
            canvas.enabled = true;
        }

        /// <summary>
        /// 更新loading进度
        /// </summary>
        /// <param name="progress">0-100</param>
        public void UpdateLoading(int progress)
        {
            if(slider == null)
                return;
            int targetProgress = Mathf.Clamp(progress + extraProgress, 0, 100);
            destProgress = Mathf.Max(destProgress, targetProgress);
            visualTargetProgress = Mathf.Max(visualTargetProgress, destProgress);
            RefreshProgressView();

            if (sId <= 0)
            {
                sId = RETime.Instance.CreateSchedule(() =>
                {
                    TickProgress();

                    if (destProgress >= 100 && curProgress >= 100f)
                    {
                        if (finishVisibleEndTime <= 0)
                        {
                            finishVisibleEndTime = Time.realtimeSinceStartup + FinishVisibleTime;
                            return;
                        }

                        if (Time.realtimeSinceStartup < finishVisibleEndTime)
                        {
                            return;
                        }

                        RETime.Instance.UnSchedule(sId);
                        sId = 0;
                        curProgress = 100f;
                        RefreshProgressView();

                        RETime.Instance.AddDelayOneFrame(() =>
                        {
                            CloseLoading();
                            RELog.Log($"==>>【loading ui】  加载完成，关闭loading界面");
                        });
                    }
                }, TickInterval, true);
            }


            // RELog.Log($"==>>【loading ui】  canvas.enabled = {canvas.enabled}    progress = {progress} ");

            if (!canvas.enabled && progress > 0)
            {
                canvas.enabled = true;
            }
        }

        public void UpdateLoadingExtra(int extra)
        {
            int baseProgress = destProgress - extraProgress;
            extraProgress += extra;
            UpdateLoading(baseProgress);
        }

        private void TickProgress()
        {
            visualTargetProgress = Mathf.Max(visualTargetProgress, destProgress);
            if (destProgress < 100)
            {
                visualTargetProgress = Mathf.Min(GetSoftCapProgress(destProgress), visualTargetProgress + CreepSpeed * TickInterval);
            }

            float speed = destProgress >= 100 ? FinishSpeed : CatchUpSpeed;
            if (curProgress >= destProgress)
            {
                speed = destProgress >= 100 ? FinishSpeed : CreepSpeed;
            }

            curProgress = Mathf.MoveTowards(curProgress, visualTargetProgress, speed * TickInterval);
            if (destProgress < 100)
            {
                curProgress = Mathf.Min(curProgress, 99f);
            }

            RefreshProgressView();
        }

        private int GetSoftCapProgress(int progress)
        {
            if (progress >= 96)
                return 99;
            if (progress >= 92)
                return 95;
            if (progress >= 88)
                return 91;
            if (progress >= 78)
                return 87;
            if (progress >= 65)
                return 76;
            if (progress >= 60)
                return 64;
            return progress;
        }

        private void RefreshProgressView()
        {
            displayProgress = destProgress >= 100 ? Mathf.FloorToInt(curProgress) : Mathf.Min(99, Mathf.FloorToInt(curProgress));
            loadingNum.text = $"{displayProgress}%";
            if (slider != null && !ReferenceEquals(null, slider))
            {
                slider.value = curProgress / 100f;
                spineRoot.anchoredPosition = new Vector2(startSpineX + sliderLength * slider.value, startSpineY);
            }
        }

        public void CloseLoading()
        {
            closeLoadingCallback?.Invoke();

            Clear();
        }

        public void Clear()
        {
            if (sId > 0)
            {
                RETime.Instance.UnSchedule(sId);
                sId = 0;
            }

            closeLoadingCallback.Clear();
            closeLoadingCallback = null;
            curProgress = 0;
            displayProgress = 0;
            destProgress = 0;
            visualTargetProgress = 0;
            finishVisibleEndTime = 0;
            extraProgress = 0;
            loadingStr = string.Empty;

            if (canvas)
            {
                canvas.enabled = false;
            }

            RELog.Log($"==>>【loading ui】  调用Clear()， canvas.enabled = {canvas.enabled}");
        }
    }
}
