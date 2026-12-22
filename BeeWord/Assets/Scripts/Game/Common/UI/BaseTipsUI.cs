#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using SP.Framework;
using UnityEngine;

namespace Slot.Game
{
    public enum TipsAlignType
    {
        Adaptive = 0,
        Center = 1,
        TopLeft = 2,
        TopCenter = 3,
        TopRight = 4,
        BottomLeft = 5,
        BottomCenter = 6,
        BottomRight = 7,
        LeftTop = 8,
        LeftCenter = 9,
        LeftBottom = 10,
        RightTop = 11,
        RightCenter = 12,
        RightBottom = 13
    }
    public abstract class BaseTipsUI : BaseUI
    {
        public override bool FullScreen => false;

        public RectTransform tipsUI;

        protected int offsetX = 10;
        protected int offsetY = 10;
        protected float posPercentX = 0.25f;
        protected float posPercentY = 0.15f;
        protected int finalX = 0;
        protected int finalY = 0;

        private TipsAlignType tipsLocation;
        private Vector3 tarCornerScreenPos;

        //复制的老项目代码 不是我写的
        protected void Locate(RectTransform tarRectTransform, TipsAlignType tipsAlignType, Vector2 originSizeDelta, RectTransform node, RectTransform arrowNode = null)
        {
            SetScreenPosition(tarRectTransform, tipsAlignType);
            tipsUI = node;
            var uiCamera = ManagerCenter.UiMgr.uiCamera;
            var tarCornerLp = RectTransformScreenPointToLocalPointInRectangle(ManagerCenter.UiMgr.GetMainCanvas(), new Vector2(tarCornerScreenPos.x, tarCornerScreenPos.y), uiCamera);
            if (tipsLocation == TipsAlignType.TopCenter)
            {
                node.pivot = new Vector2(0.5f, 0);
                float x = node.localPosition.x + tarCornerLp.x;
                float y = node.localPosition.y + tarCornerLp.y + offsetY;
                node.localPosition = new Vector3(x, y, 0);
                AdaptWhenOverScreen(node, 0.5f, 0);
            }
            else if (tipsLocation == TipsAlignType.TopLeft)
            {
                node.pivot = new Vector2(0, 0);
                float x = node.localPosition.x + tarCornerLp.x - node.sizeDelta.x * posPercentX;
                float y = node.localPosition.y + tarCornerLp.y + offsetY;
                node.localPosition = new Vector3(x, y, 0);
                AdaptWhenOverScreen(node, 0, 0);
            }
            else if (tipsLocation == TipsAlignType.TopRight)
            {
                node.pivot = new Vector2(1, 0);
                float x = node.localPosition.x + tarCornerLp.x + node.sizeDelta.x * posPercentX;
                float y = node.localPosition.y + tarCornerLp.y + offsetY;
                node.localPosition = new Vector3(x, y, 0);
                AdaptWhenOverScreen(node, 1, 0);
            }
            else if (tipsLocation == TipsAlignType.BottomCenter)
            {
                node.pivot = new Vector2(0.5f, 1);
                float x = node.localPosition.x + tarCornerLp.x;
                float y = node.localPosition.y + tarCornerLp.y - offsetY;
                node.localPosition = new Vector3(x, y, 0);
                AdaptWhenOverScreen(node, 0.5f, 1);
            }
            else if (tipsLocation == TipsAlignType.BottomLeft)
            {
                node.pivot = new Vector2(0, 1);
                float x = node.localPosition.x + tarCornerLp.x - node.sizeDelta.x * posPercentX;
                float y = node.localPosition.y + tarCornerLp.y - offsetY;
                node.localPosition = new Vector3(x, y, 0);
                AdaptWhenOverScreen(node, 0, 1);
            }
            else if (tipsLocation == TipsAlignType.BottomRight)
            {
                node.pivot = new Vector2(1, 1);
                float x = node.localPosition.x + tarCornerLp.x + node.sizeDelta.x * posPercentX;
                float y = node.localPosition.y + tarCornerLp.y - offsetY;
                node.localPosition = new Vector3(x, y, 0);
                AdaptWhenOverScreen(node, 1, 1);
            }
            else if (tipsLocation == TipsAlignType.LeftCenter)
            {
                node.pivot = new Vector2(1, 0.5f);
                float x = node.localPosition.x + tarCornerLp.x - offsetX;
                float y = node.localPosition.y + tarCornerLp.y;
                node.localPosition = new Vector3(x, y, 0);
                AdaptWhenOverScreen(node, 1, 0.5f);
            }
            else if (tipsLocation == TipsAlignType.LeftTop)
            {
                node.pivot = new Vector2(1, 0.5f);
                float x = node.localPosition.x + tarCornerLp.x - offsetX;
                float y = node.localPosition.y + tarCornerLp.y - (node.sizeDelta.y / 2 - originSizeDelta.y * (0.5f - posPercentY));
                node.localPosition = new Vector3(x, y, 0);
                AdaptWhenOverScreen(node, 1, 0.5f);
            }
            else if (tipsLocation == TipsAlignType.LeftBottom)
            {
                node.pivot = new Vector2(1, 0.5f);
                float x = node.localPosition.x + tarCornerLp.x - offsetX;
                float y = node.localPosition.y + tarCornerLp.y + (node.sizeDelta.y / 2 - originSizeDelta.y * (0.5f - posPercentY));
                node.localPosition = new Vector3(x, y, 0);
                AdaptWhenOverScreen(node, 1, 0.5f);
            }
            else if (tipsLocation == TipsAlignType.RightCenter)
            {
                node.pivot = new Vector2(0, 0.5f);
                float x = node.localPosition.x + tarCornerLp.x + offsetX;
                float y = node.localPosition.y + tarCornerLp.y;
                node.localPosition = new Vector3(x, y, 0);
                AdaptWhenOverScreen(node, 0, 0.5f);
            }
            else if (tipsLocation == TipsAlignType.RightTop)
            {
                node.pivot = new Vector2(0, 0.5f);
                float x = node.localPosition.x + tarCornerLp.x + offsetX;
                float y = node.localPosition.y + tarCornerLp.y - (node.sizeDelta.y / 2 - originSizeDelta.y * (0.5f - posPercentY));
                node.localPosition = new Vector3(x, y, 0);
                AdaptWhenOverScreen(node, 0, 0.5f);
            }
            else if (tipsLocation == TipsAlignType.RightBottom)
            {
                node.pivot = new Vector2(0, 0.5f);
                float x = node.localPosition.x + tarCornerLp.x + offsetX;
                float y = node.localPosition.y + tarCornerLp.y + (node.sizeDelta.y / 2 - originSizeDelta.y * (0.5f - posPercentY));
                node.localPosition = new Vector3(x, y, 0);
                AdaptWhenOverScreen(node, 0, 0.5f);
            }
            FinalSetPos(node);
        }

        /// <summary>
        /// 设置tips的位置
        /// </summary>
        /// <param name="tarRectTransform">原点物体位置</param>
        /// <param name="tipsAlignType">对齐方式</param>
        private void SetScreenPosition(RectTransform tarRectTransform, TipsAlignType tipsAlignType)
        {
            var uiCamera = ManagerCenter.UiMgr.uiCamera;
            var pivot = tarRectTransform.pivot;
            var rect = tarRectTransform.rect;
            tipsLocation = tipsAlignType;
            if (tipsAlignType == TipsAlignType.Adaptive)
            {
                tarCornerScreenPos = GetAdaptiveLocation(tarRectTransform, out TipsAlignType location);
                tipsLocation = location;
                return;
            }
            Vector3 tarCorner;
            if (tipsAlignType == TipsAlignType.TopLeft || tipsAlignType == TipsAlignType.TopCenter || tipsAlignType == TipsAlignType.TopRight)
            {
                tarCorner = tarRectTransform.TransformPoint(new Vector3(rect.width * (0.5f - pivot.x), rect.height * (1 - pivot.y), 0));
            }
            else if (tipsAlignType == TipsAlignType.BottomLeft || tipsAlignType == TipsAlignType.BottomCenter || tipsAlignType == TipsAlignType.BottomRight)
            {
                tarCorner = tarRectTransform.TransformPoint(new Vector3(rect.width * (0.5f - pivot.x), -rect.height * pivot.y, 0));
            }
            else if (tipsAlignType == TipsAlignType.LeftBottom || tipsAlignType == TipsAlignType.LeftCenter || tipsAlignType == TipsAlignType.LeftTop)
            {
                tarCorner = tarRectTransform.TransformPoint(new Vector3(-rect.width * pivot.x, rect.height * (0.5f - pivot.y), 0));
            }
            else
            {
                tarCorner = tarRectTransform.TransformPoint(new Vector3(rect.width * (1 - pivot.x), rect.height * (0.5f - pivot.y), 0));
            }
            tarCornerScreenPos = uiCamera.WorldToScreenPoint(tarCorner);
        }

        private Vector3 GetAdaptiveLocation(RectTransform tarRectTransform, out TipsAlignType location)
        {
            var uiCamera = ManagerCenter.UiMgr.uiCamera;
            var pivot = tarRectTransform.pivot;
            var rect = tarRectTransform.rect;
            var tarMid = tarRectTransform.TransformPoint(new Vector3(rect.width * (0.5f - pivot.x), rect.height * (0.5f - pivot.y), 0));
            var tarSp = uiCamera.WorldToScreenPoint(tarMid);
            bool isTop = false;
            bool isRight = false;
            bool isCenter = false;

            if (tarSp.x < Screen.width * 0.45)
            {
                isRight = false;
            }
            else if (tarSp.x > Screen.height * 0.55)
            {
                isRight = true;
            }
            else
            {
                isCenter = true;
            }

            if (tarSp.y < Screen.height * 0.6)
            {
                isTop = true;
            }
            else
            {
                isTop = false;
            }
            if (isTop)
            {
                if (isCenter)
                {
                    location = TipsAlignType.TopCenter;
                }
                else
                {
                    if (isRight)
                    {
                        location = TipsAlignType.TopRight;
                    }
                    else
                    {
                        location = TipsAlignType.TopLeft;
                    }
                }
                var tarCorner = tarRectTransform.TransformPoint(new Vector3(rect.width * (0.5f - pivot.x), rect.height * (1 - pivot.y), 0));
                var screenPoint = uiCamera.WorldToScreenPoint(tarCorner);
                return screenPoint;
            }
            else
            {
                if (isCenter)
                {
                    location = TipsAlignType.BottomCenter;
                }
                else
                {
                    if (isRight)
                    {
                        location = TipsAlignType.BottomRight;
                    }
                    else
                    {
                        location = TipsAlignType.BottomLeft;
                    }
                }
                var tarCorner = tarRectTransform.TransformPoint(new Vector3(rect.width * (0.5f - pivot.x), -rect.height * pivot.y, 0));
                var screenPoint = uiCamera.WorldToScreenPoint(tarCorner);
                return screenPoint;
            }
        }

        private Vector2 RectTransformScreenPointToLocalPointInRectangle(RectTransform rt, Vector2 sp, Camera cam)
        {
            Vector2 lp;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, sp, cam, out lp);
            return lp;
        }

        private void AdaptWhenOverScreen(RectTransform node, float pivotX, float pivotY)
        {
            float halfWidth = ManagerCenter.UiMgr.GetMainCanvas().rect.width / 2;
            float halfHeight = ManagerCenter.UiMgr.GetMainCanvas().rect.height / 2;
            var anchoredPos = node.anchoredPosition;
            var sizeDelta = node.sizeDelta;
            float leftX = anchoredPos.x - sizeDelta.x * (pivotX - 0);
            float rightX = anchoredPos.x + sizeDelta.x * (1 - pivotX);
            float topY = anchoredPos.y + sizeDelta.y * (1 - pivotY);
            float bottomY = anchoredPos.y - sizeDelta.y * (pivotY - 0);

            //左边超出屏幕
            if (Math.Abs(leftX) > halfWidth)
            {
                node.anchoredPosition = new Vector2(node.anchoredPosition.x + Math.Abs(leftX) - halfWidth, node.anchoredPosition.y);
            }

            //右边超出屏幕
            if (Math.Abs(rightX) > halfWidth)
            {
                node.anchoredPosition = new Vector2(node.anchoredPosition.x + halfWidth - Math.Abs(rightX), node.anchoredPosition.y);
            }

            //上边超出屏幕
            if (Math.Abs(topY) > halfHeight)
            {
                node.anchoredPosition = new Vector2(node.anchoredPosition.x, node.anchoredPosition.y + halfHeight - Math.Abs(topY));
            }

            //下边超出屏幕
            if (Math.Abs(bottomY) > halfHeight)
            {
                node.anchoredPosition = new Vector2(node.anchoredPosition.x, node.anchoredPosition.y + Math.Abs(bottomY) - halfHeight);
            }
        }

        private void FinalSetPos(RectTransform node)
        {
            node.localPosition = new Vector3(node.localPosition.x + finalX, node.localPosition.y + finalY, 0);
        }

        public override void OnClose()
        {
            tipsUI.localPosition = new Vector3(0, 0, 0);
        }
    }
}

#endif  // [disabled]
