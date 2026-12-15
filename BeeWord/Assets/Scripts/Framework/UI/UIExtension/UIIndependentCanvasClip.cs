using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SP.Framework
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class UIIndependentCanvasClip : UIBehaviour, IClippable, IMaskable
    {
        private readonly Vector3[] maskCorners = new Vector3[4];
        private RectMask2D parentRectMask;
        private Mask parentMask;
        private CanvasRenderer targetRenderer;
        private Canvas rootCanvas;
        private Rect lastClipRect;
        private bool hasClipRect;

        public RectTransform rectTransform => transform as RectTransform;

        protected override void OnEnable()
        {
            base.OnEnable();
            UpdateClipParent();
        }

        protected override void OnDisable()
        {
            RemoveClipParent();
            base.OnDisable();
        }

        protected override void OnTransformParentChanged()
        {
            base.OnTransformParentChanged();
            if (isActiveAndEnabled) UpdateClipParent();
        }

        protected override void OnCanvasHierarchyChanged()
        {
            base.OnCanvasHierarchyChanged();
            if (isActiveAndEnabled) UpdateClipParent();
        }

        public void RecalculateClipping()
        {
            UpdateClipParent();
        }

        public void RecalculateMasking()
        {
            UpdateClipParent();
        }

        public void Cull(Rect clipRect, bool validRect) { }

        public void SetClipRect(Rect clipRect, bool validRect)
        {
            targetRenderer ??= GetComponent<CanvasRenderer>();
            if (validRect) targetRenderer.EnableRectClipping(clipRect);
            else targetRenderer.DisableRectClipping();
        }

        public void SetClipSoftness(Vector2 clipSoftness)
        {
            targetRenderer ??= GetComponent<CanvasRenderer>();
            targetRenderer.clippingSoftness = clipSoftness;
        }

        private void UpdateClipParent()
        {
            RectMask2D newRectMask = FindActiveParent<RectMask2D>();
            Mask newMask = newRectMask ? null : FindActiveParent<Mask>();
            if (parentRectMask == newRectMask && parentMask == newMask) return;

            RemoveClipParent();
            parentRectMask = newRectMask;
            parentMask = newMask;
            if (parentRectMask)
            {
                parentRectMask.AddClippable(this);
                return;
            }

            if (!parentMask) return;
            Canvas canvas = GetComponentInParent<Canvas>();
            rootCanvas = canvas ? canvas.rootCanvas : null;
            Canvas.willRenderCanvases += RefreshMaskClip;
            RefreshMaskClip();
        }

        private T FindActiveParent<T>() where T : Behaviour
        {
            for (Transform parent = transform.parent; parent; parent = parent.parent)
            {
                T mask = parent.GetComponent<T>();
                if (mask && mask.isActiveAndEnabled) return mask;
            }

            return null;
        }

        private void RefreshMaskClip()
        {
            if (!parentMask || !parentMask.isActiveAndEnabled)
            {
                UpdateClipParent();
                return;
            }

            parentMask.rectTransform.GetWorldCorners(maskCorners);
            if (rootCanvas)
            {
                Transform canvasTransform = rootCanvas.transform;
                for (int i = 0; i < maskCorners.Length; i++) maskCorners[i] = canvasTransform.InverseTransformPoint(maskCorners[i]);
            }

            Vector2 min = maskCorners[0];
            Vector2 max = maskCorners[0];
            for (int i = 1; i < maskCorners.Length; i++)
            {
                min = Vector2.Min(min, maskCorners[i]);
                max = Vector2.Max(max, maskCorners[i]);
            }

            Rect clipRect = new Rect(min, max - min);
            if (hasClipRect && lastClipRect == clipRect) return;
            hasClipRect = true;
            lastClipRect = clipRect;
            SetClipRect(clipRect, true);
        }

        private void RemoveClipParent()
        {
            Canvas.willRenderCanvases -= RefreshMaskClip;
            if (parentRectMask) parentRectMask.RemoveClippable(this);
            else SetClipRect(default, false);
            parentRectMask = null;
            parentMask = null;
            rootCanvas = null;
            hasClipRect = false;
        }
    }
}
