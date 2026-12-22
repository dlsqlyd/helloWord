#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Slot.Game
{
    public enum GuideMaskShape
    {
        Rectangle,
        Circle,
    }

    public class GuideMask : MaskableGraphic, ICanvasRaycastFilter, IPointerClickHandler, IBeginDragHandler,
        IDragHandler, IEndDragHandler, ICancelHandler
    {
        public Action ClickCall;
        public Func<PointerEventData, bool> BeginDragCall;
        public Action<PointerEventData> DragCall;
        public Action<PointerEventData> EndDragCall;
        public Action CancelDragCall;

        [SerializeField]
        private RectTransform target;
        [SerializeField]
        private Shader maskShader;

        private Material maskMaterial;
        private Vector4 sourceHole;
        private RectTransform _dragDestination; // 双向引导允许作为拖拽起点的终点格
        private Vector4 _destinationHole; // 双向拖拽终点的遮罩几何
        private bool _allowDestinationDrag; // 仅双向引导允许从终点反向拖动
        private bool insideTarget;
        private bool clickIgnoreTarget;
        private bool forwardingDrag; // 当前指针是否已被业务界面接管
        private GuideMaskShape shape;
        private readonly Vector3[] corners = new Vector3[4];
        private RectTransform _guideKuang;
        private RectTransform _rectKuang;
        private RectTransform _circleKuang;

        protected override void Awake()
        {
            base.Awake();
            if (maskShader == null)
            {
                Debug.LogError("GuideMask shader is missing", this);
                return;
            }

            maskMaterial = new Material(maskShader) { hideFlags = HideFlags.HideAndDontSave };
            material = maskMaterial;
            Transform kuang = transform.parent != null ? transform.parent.Find("guide_kuang") : null;
            _guideKuang = kuang as RectTransform;
            _rectKuang = kuang != null ? kuang.Find("rect") as RectTransform : null;
            _circleKuang = kuang != null ? kuang.Find("circle") as RectTransform : null;
            if (_rectKuang == null || _circleKuang == null)
                Debug.LogError("GuideMask缺少guide_kuang/rect或guide_kuang/circle节点", this);
            if (_rectKuang != null && _rectKuang.TryGetComponent(out Graphic rectGraphic))
                rectGraphic.raycastTarget = false;
            if (_circleKuang != null && _circleKuang.TryGetComponent(out Graphic circleGraphic))
                circleGraphic.raycastTarget = false;
        }

        protected override void OnDestroy()
        {
            CancelForwardedDrag();
            base.OnDestroy();
            if (maskMaterial == null) return;
            if (Application.isPlaying) Destroy(maskMaterial);
            else DestroyImmediate(maskMaterial);
        }

        public void SetTarget(RectTransform source, RectTransform destination, List<int> holeSize, bool ignoreTarget,
            GuideMaskShape maskShape, bool allowDestinationDrag = false)
        {
            target = source;
            clickIgnoreTarget = ignoreTarget;
            shape = maskShape;
            sourceHole = GetHole(source, holeSize);
            _dragDestination = destination;
            _destinationHole = GetHole(destination, holeSize);
            _allowDestinationDrag = allowDestinationDrag;
            SetHoles(sourceHole, _destinationHole);
        }
        
        public void ClearMask()
        {
            CancelForwardedDrag();
            target = null;
            sourceHole = Vector4.zero;
            _dragDestination = null;
            _destinationHole = Vector4.zero;
            _allowDestinationDrag = false;
            insideTarget = false;
            clickIgnoreTarget = false;
            shape = GuideMaskShape.Rectangle;
            if (_guideKuang != null)
                _guideKuang.gameObject.SetActive(false);
            color = Color.clear;
            SetHoles(Vector4.zero, Vector4.zero);
        }

        public void SetGuideKuang(RectTransform source, int guideKuangType, List<int> guideKuangParam)
        {
            if (_guideKuang == null)
                return;

            bool showRect = guideKuangType == 1 && _rectKuang != null;
            bool showCircle = guideKuangType == 2 && _circleKuang != null;
            bool hasSize = guideKuangParam != null && guideKuangParam.Count >= 2
                           && guideKuangParam[0] > 0 && guideKuangParam[1] > 0;
            bool show = source != null && hasSize && (showRect || showCircle);
            _guideKuang.gameObject.SetActive(show);
            if (!show)
                return;

            if (_rectKuang != null)
                _rectKuang.gameObject.SetActive(showRect);
            if (_circleKuang != null)
                _circleKuang.gameObject.SetActive(showCircle);
            _guideKuang.position = source.TransformPoint(source.rect.center);

            // 框使用自身配置的宽高
            RectTransform activeKuang = showCircle ? _circleKuang : _rectKuang;
            activeKuang.anchoredPosition = Vector2.zero;
            activeKuang.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, guideKuangParam[0]);
            activeKuang.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, guideKuangParam[1]);
        }

        private Vector4 GetHole(RectTransform rect, List<int> holeSize)
        {
            if (rect == null) return Vector4.zero;
            rect.GetWorldCorners(corners);
            Vector3 min = transform.InverseTransformPoint(corners[0]);
            Vector3 max = min;
            for (int i = 1; i < corners.Length; i++)
            {
                Vector3 point = transform.InverseTransformPoint(corners[i]);
                min = Vector3.Min(min, point);
                max = Vector3.Max(max, point);
            }

            Vector3 center = (min + max) * 0.5f;
            Vector3 halfSize = (max - min) * 0.5f;
            if (holeSize != null && holeSize.Count >= 2 && holeSize[0] > 0 && holeSize[1] > 0)
            {
                halfSize.x = holeSize[0] * 0.5f;
                halfSize.y = holeSize[1] * 0.5f;
            }
            return new Vector4(center.x, center.y, halfSize.x, halfSize.y);
        }

        private void SetHoles(Vector4 source, Vector4 destination)
        {
            if (maskMaterial == null) return;
            maskMaterial.SetVector("_SourceHole", source);
            maskMaterial.SetVector("_DestinationHole", destination);
            maskMaterial.SetFloat("_HoleShape", shape == GuideMaskShape.Circle ? 1 : 0);
            SetMaterialDirty();
        }

        bool ICanvasRaycastFilter.IsRaycastLocationValid(Vector2 screenPos, Camera eventCamera)
        {
            insideTarget = IsInsideTarget(screenPos, eventCamera);
            return true;
        }

        private bool IsInsideTarget(Vector2 screenPos, Camera eventCamera)
        {
            if (target == null || clickIgnoreTarget)
                return true;
            return IsInsideTargetRect(target, sourceHole, screenPos, eventCamera);
        }

        private bool IsInsideTargetRect(RectTransform targetRect, Vector4 hole, Vector2 screenPos, Camera eventCamera)
        {
            if (targetRect == null)
                return false;
            if (shape == GuideMaskShape.Circle)
            {
                return RectTransformUtility.ScreenPointToLocalPointInRectangle(
                           rectTransform,
                           screenPos,
                           eventCamera,
                           out Vector2 point)
                       && Vector2.Distance(point, new Vector2(hole.x, hole.y))
                       <= Mathf.Max(hole.z, hole.w);
            }

            return RectTransformUtility.RectangleContainsScreenPoint(targetRect, screenPos, eventCamera);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            // 点击使用本次坐标 避免沿用上一帧或上一步的命中状态
            if (eventData != null && IsInsideTarget(eventData.position, eventData.pressEventCamera))
                ClickCall?.Invoke();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData == null)
                return;
            bool insideStart = IsInsideTarget(eventData.pressPosition, eventData.pressEventCamera)
                || (_allowDestinationDrag && IsInsideTargetRect(_dragDestination, _destinationHole,
                    eventData.pressPosition, eventData.pressEventCamera));
            forwardingDrag = insideStart && BeginDragCall != null && BeginDragCall.Invoke(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (forwardingDrag)
                DragCall?.Invoke(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!forwardingDrag)
                return;

            forwardingDrag = false;
            EndDragCall?.Invoke(eventData);
        }

        public void OnCancel(BaseEventData eventData)
        {
            CancelForwardedDrag();
        }

        private void CancelForwardedDrag()
        {
            if (!forwardingDrag)
                return;

            forwardingDrag = false;
            CancelDragCall?.Invoke();
        }
    }
}

#endif  // [disabled]
