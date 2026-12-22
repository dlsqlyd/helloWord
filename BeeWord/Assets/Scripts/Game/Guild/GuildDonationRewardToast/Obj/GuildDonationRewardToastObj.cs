#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using DG.Tweening;

namespace Slot.Game
{
	public class GuildDonationRewardToastObj : GuildDonationRewardToastObjBase
	{
        public const float StartY = 35f;        // 单组飘字整体起始高度
        public const float MoveY = 125f;        // 飘字向上移动的距离
        public const float SpacingY = 64f;      // 同组多个奖励之间的纵向间距

        private const float AppearOffsetY = 0f; // 出现瞬间相对起始高度的偏移
        private const float FadeInTime = 0.06f; // 淡入耗时
        private const float StartScale = 0.72f; // 出现瞬间的初始缩放
        private const float PopScale = 1.24f;   // 弹出时放大的最大缩放
        private const float PopTime = 0.12f;    // 从初始缩放弹到最大缩放的耗时
        private const float SettleTime = 0.1f;  // 从最大缩放回落到正常缩放的耗时
        private const float FloatTime = 1.05f;  // 整体上浮耗时
        private const float FadeDelay = 0.62f;  // 开始淡出的延迟
        private const float FadeOutTime = 0.58f;// 淡出耗时

        private RectTransform rectTran;
        private CanvasGroup canvasGroup;
        private Sequence sequence;
        public override void Init()
        {
            base.Init();
            rectTran = GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();
        }

        public override void Refresh()
        {
            base.Refresh();
        }

        public void Refresh(int itemId, long value, float startY, float endY)
        {
            gameObject.SetActive(true);
            var cfg = ConfigCenter.ItemCfgColl.GetDataById(itemId);
            baseUI.SetImageSprite(e_itemIconImg, GameConst.IconItemPath, cfg.Icon);
            e_itemValueTxt.text = $"+{value}";
            ShowToast(startY, endY);
        }


        private void ShowToast(float startY, float endY)
        {
            if (!ReferenceEquals(null, sequence))
            {
                sequence.Kill();
                sequence = null;
            }

            rectTran.anchoredPosition3D = new Vector3(0, startY + AppearOffsetY, 0);
            rectTran.localScale = Vector3.one * StartScale;
            canvasGroup.alpha = 0;
            sequence = DOTween.Sequence();
            sequence.SetAutoKill(true);
            sequence.SetLink(gameObject);

            sequence.Insert(0, canvasGroup.DOFade(1, FadeInTime));
            sequence.Insert(0, rectTran.DOAnchorPos3DY(endY, FloatTime).SetEase(Ease.OutCubic));
            sequence.Insert(0, rectTran.DOScale(PopScale, PopTime).SetEase(Ease.OutBack));
            sequence.Insert(PopTime, rectTran.DOScale(1, SettleTime).SetEase(Ease.OutSine));
            sequence.Insert(FadeDelay, canvasGroup.DOFade(0, FadeOutTime).SetEase(Ease.InSine));
            sequence.OnComplete(() =>
            {
                canvasGroup.alpha = 0;
                rectTran.localScale = Vector3.one;
                sequence = null;
                gameObject.SetActive(false);
            });
        }

        // 09版本
        private void ShowToast()
        {
            if (!ReferenceEquals(null, sequence))
            {
                sequence.Kill();
                sequence = null;
            }

            float floatDistance = 200f;   // Y轴移动距离
            float scaleUpFactor = 1.5f; // 放大倍数
            float duration = 1f;        // 动画总时长
            // 获取初始位置和缩放
            Vector3 startPos = transform.localPosition;
            Vector3 startScale = transform.localScale;

            // 创建动画序列
            sequence = DOTween.Sequence();

            // 1. 淡入效果 (0 -> 1)
            sequence.Append(canvasGroup.DOFade(1, duration * 0.2f));

            // 2. 同时进行移动和缩放动画
            // Y轴移动
            sequence.Join(transform.DOLocalMoveY(startPos.y + floatDistance, duration).SetEase(Ease.OutSine));

            // 缩放动画：先放大后缩小
            sequence.Join(transform.DOScale(startScale * scaleUpFactor, duration * 0.5f)
                .SetEase(Ease.OutBack)
                .OnComplete(() =>
                {
                    transform.DOScale(startScale, duration * 0.5f).SetEase(Ease.InBack);
                }));

            // 3. 淡出效果 (1 -> 0)
            if (canvasGroup != null)
            {
                sequence.Insert(duration * 0.8f, canvasGroup.DOFade(0, duration * 0.2f));
            }

            // 动画完成时销毁组件（可选）
            sequence.OnComplete(() =>
            {
                canvasGroup.alpha = 0;
                rectTran.localScale = Vector3.one;
                this.sequence = null;
                gameObject.SetActive(false);
            });
        }

    }
}

#endif  // [disabled]
