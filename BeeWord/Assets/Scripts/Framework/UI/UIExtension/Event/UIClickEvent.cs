using UnityEngine;
using System;
using DG.Tweening;
using SP.Base;

namespace SP.Framework
{
    public class UIClickEvent : UITouchEvent
    {
        private const float touchBeginScale = 0.95f;

        [Header("是否播放点击动画")] public bool showClickAnimation = true;

        [Header("是否播放点击音效")] public bool playClickSound = true;

        private Action onClick;

        private Action onBackClick;
        private Action onGuideClick;
        private bool animationStart = false;
        private Vector3 originScale;
        private Sequence sequence;

        private Action onLongClick;
        private float longClickTime;
        private bool IsRepeatLong;
        private int sId;

        [Header("动画播放完毕后是否回到固定的缩放大小")] public bool LockOriginScale = false;
        public Vector3 LockOriginScaleValue;

        public bool HasClickAction()
        {
            return onClick != null;
        }
        
        public void AddClickListener(Action action)
        {
            onClick = action;
        }

        public void AddBackClickListener(Action action)
        {
            onBackClick = action;
        }

        public void AddGuideClickListener(Action action)
        {
            onGuideClick = action;
        }

        public void RemoveClickListener()
        {
            onClick = null;
        }

        public void RemoveBackClickListener()
        {
            onBackClick = null;
        }

        public void SetShowClickAnimation(bool isShow)
        {
            showClickAnimation = isShow;
        }

        public void AddLongClickListener(Action action, float time = 1f, bool isRepeatLong = false)
        {
            onLongClick = action;
            longClickTime = time;
            IsRepeatLong = isRepeatLong;
            ClearLongClickSId();
        }

        protected override void OnTouchBegin()
        {
            // UnityEngine.Debug.Log("=====00000  OnTouchBegin");
            ClearLongClickSId();
            HandleLongClick();
            PlayBeginAni();
        }

        private void HandleLongClick()
        {
            if (ReferenceEquals(null, onLongClick))
            {
                return;
            }

            ClearLongClickSId();

            sId = RETime.Instance.CreateSchedule(() =>
            {
                onLongClick();
            }, longClickTime, IsRepeatLong);
        }

        public void ClearLongClickSId()
        {
            if (sId > 0)
            {
                RETime.Instance.UnSchedule(sId);
                sId = 0;
            }
        }

        private void PlayBeginAni()
        {
            if (!showClickAnimation)
            {
                return;
            }

            if (animationStart)
            {
                return;
            }


            if (sequence != null && sequence.IsPlaying())
            {
                sequence.Pause();
                if (!ReferenceEquals(originScale, null))
                {
                    if (LockOriginScale)
                    {
                        originScale = LockOriginScaleValue;
                    }

                    transform.localScale = originScale;
                }
            }

            if ((LockOriginScale && originScale != LockOriginScaleValue) ||
                (!LockOriginScale && originScale != transform.localScale))
            {
                if (LockOriginScale)
                {
                    originScale = LockOriginScaleValue;
                }
                else
                {
                    originScale = transform.localScale;
                }

                if (sequence != null)
                {
                    sequence.Kill();
                    sequence = null;
                }
            }

            transform.localScale = originScale * touchBeginScale;
            animationStart = true;
        }

        protected override void OnTouchEnd()
        {
            // UnityEngine.Debug.Log("=====00000  OnTouchEnd");

            ClearLongClickSId();
            PlayEndAni();
        }

        private void PlayEndAni()
        {
            if (!showClickAnimation)
            {
                return;
            }

            if (!animationStart)
            {
                return;
            }

            if (sequence == null)
            {
                if (ReferenceEquals(originScale, null))
                {
                    if (LockOriginScale)
                    {
                        originScale = LockOriginScaleValue;
                    }

                    transform.localScale = originScale;
                }

                sequence = DOTween.Sequence().Append(
                    transform.DOScale(originScale * 1.05f, 0.08f).SetEase(Ease.InOutSine)
                ).Append(
                    transform.DOScale(originScale * 0.96f, 0.08f).SetEase(Ease.InOutSine)
                ).Append(
                    transform.DOScale(originScale, 0.08f).SetEase(Ease.InOutSine)
                );
                sequence.SetAutoKill(false);
            }
            else
            {
                sequence.Restart();
            }

            animationStart = false;
        }

        public void Click()
        {
            // UnityEngine.Debug.Log("=====0");
            OnUpInside();
        }

        protected override void OnUpInside()
        {
            // UnityEngine.Debug.Log("=====1");
            if (playClickSound)
            {
                ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UiButton);
            }
            // UnityEngine.Debug.Log("=====2");
            onClick?.Invoke();
            // UnityEngine.Debug.Log("=====3");
            onBackClick?.Invoke();
            // UnityEngine.Debug.Log("=====4");
            onGuideClick?.Invoke();
            // UnityEngine.Debug.Log("=====5");
            onGuideClick = null;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            if (sequence != null)
            {
                sequence.Kill();
                sequence = null;
            }

            ClearLongClickSId();
        }
    }
}