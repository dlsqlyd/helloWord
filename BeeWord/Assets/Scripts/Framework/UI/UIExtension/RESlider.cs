using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.U2D;
using Sprites = UnityEngine.Sprites;
using SP.Base;

namespace SP.Framework
{
    /// <summary>
    /// 同时支持支持九宫格 水平/垂直fill模式
    /// </summary>
    [AddComponentMenu("UI/RESlider", 11)]
    public class RESlider : MaskableGraphic, ISerializationCallbackReceiver, ILayoutElement, ICanvasRaycastFilter
    {
        private static class SetPropertyUtility
        {
            public static bool SetStruct<T>(ref T currentValue, T newValue) where T : struct
            {
                if (EqualityComparer<T>.Default.Equals(currentValue, newValue))
                {
                    return false;
                }
                currentValue = newValue;
                return true;
            }

            public static bool SetClass<T>(ref T currentValue, T newValue) where T : class
            {
                if ((currentValue == null && newValue == null) || (currentValue != null && currentValue.Equals(newValue)))
                {
                    return false;
                }
                currentValue = newValue;
                return true;
            }
        }

        public enum FillDirection { Right = 0, Left = 1, Up = 2, Down = 3 }

        private static readonly Vector3[] vertices = new Vector3[4];
        private static readonly Vector2[] uvs = new Vector2[4];
        private static readonly Vector2[] slicedVertices = new Vector2[4];
        private static readonly Vector2[] slicedUVs = new Vector2[4];

        [SerializeField]
        private Sprite mSprite;
        public Sprite sprite
        {
            get
            {
                return mSprite;
            }
            set
            {
                if (SetPropertyUtility.SetClass(ref mSprite, value))
                {
                    SetAllDirty();
                    TrackImage();
                }
            }
        }

        [SerializeField]
        private FillDirection mFillDirection;
        public FillDirection fillDirection
        {
            get
            {
                return mFillDirection;
            }
            set
            {
                if (SetPropertyUtility.SetStruct(ref mFillDirection, value))
                {
                    SetVerticesDirty();
                }
            }
        }

        [Range(0, 1)]
        [SerializeField]
        private float mValue = 1f;
        public float value
        {
            get
            {
                return mValue;
            }
            set
            {
                if (SetPropertyUtility.SetStruct(ref mValue, Mathf.Clamp01(value)))
                {
                    SetVerticesDirty();
                }
            }
        }

        [SerializeField]
        private bool mFillCenter = true;
        public bool fillCenter
        {
            get
            {
                return mFillCenter;
            }
            set
            {
                if (SetPropertyUtility.SetStruct(ref mFillCenter, value))
                {
                    SetVerticesDirty();
                }
            }
        }

        private float mPixelsPerUnitMultiplier = 1f;
        public float pixelsPerUnitMultiplier
        {
            get
            {
                return mPixelsPerUnitMultiplier;
            }
            set
            {
                mPixelsPerUnitMultiplier = Mathf.Max(0.01f, value);
            }
        }

        public float pixelsPerUnit
        {
            get
            {
                float spritePixelsPerUnit = 100;
                if (activeSprite)
                {
                    spritePixelsPerUnit = activeSprite.pixelsPerUnit;
                }

                float referencePixelsPerUnit = 100;
                if (canvas)
                {
                    referencePixelsPerUnit = canvas.referencePixelsPerUnit;
                }

                return mPixelsPerUnitMultiplier * spritePixelsPerUnit / referencePixelsPerUnit;
            }
        }

        [NonSerialized]
        private Sprite mOverrideSprite;
        public Sprite overrideSprite
        {
            get
            {
                return activeSprite;
            }
            set
            {
                if (SetPropertyUtility.SetClass(ref mOverrideSprite, value))
                {
                    SetAllDirty();
                    TrackImage();
                }
            }
        }

        private Sprite activeSprite
        {
            get
            {
                return mOverrideSprite != null ? mOverrideSprite : mSprite;
            }
        }

        public override Texture mainTexture
        {
            get
            {
                if (activeSprite != null)
                {
                    return activeSprite.texture;
                }
                return material != null && material.mainTexture != null ? material.mainTexture : s_WhiteTexture;
            }
        }

        public bool hasBorder
        {
            get
            {
                if (activeSprite != null)
                {
                    var v = activeSprite.border;
                    return v.sqrMagnitude > 0f;
                }
                return false;
            }
        }

        public override Material material
        {
            get
            {
                if (m_Material != null)
                {
                    return m_Material;
                }

                if (activeSprite && activeSprite.associatedAlphaSplitTexture != null)
                {
#if UNITY_EDITOR
                    if (Application.isPlaying)
#endif
                    {
                        return Image.defaultETC1GraphicMaterial;
                    }
                }
                return defaultMaterial;
            }
            set { base.material = value; }
        }

        public float alphaHitTestMinimumThreshold { get; set; }

        protected RESlider()
        {
            useLegacyMeshGeneration = false;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            TrackImage();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (mTracked)
            {
                UnTrackImage();
            }
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            mPixelsPerUnitMultiplier = Mathf.Max(0.01f, mPixelsPerUnitMultiplier);
        }
#endif

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            if (activeSprite == null)
            {
                base.OnPopulateMesh(vh);
                return;
            }
            GenerateSlicedFilledSprite(vh);
        }

        /// <summary>
        /// Update the renderer's material.
        /// </summary>
        protected override void UpdateMaterial()
        {
            base.UpdateMaterial();

            // Check if this sprite has an associated alpha texture (generated when splitting RGBA = RGB + A as two textures without alpha)
            if (activeSprite == null)
            {
                canvasRenderer.SetAlphaTexture(null);
                return;
            }

            var alphaTex = activeSprite.associatedAlphaSplitTexture;
            if (alphaTex != null)
            {
                canvasRenderer.SetAlphaTexture(alphaTex);
            }
        }

        private void GenerateSlicedFilledSprite(VertexHelper vh)
        {
            vh.Clear();

            if (mValue < 0.001f)
            {
                return;
            }

            var rect = GetPixelAdjustedRect();
            var outer = Sprites.DataUtility.GetOuterUV(activeSprite);
            var padding = Sprites.DataUtility.GetPadding(activeSprite);

            if (!hasBorder)
            {
                var size = activeSprite.rect.size;
                int spriteW = Mathf.RoundToInt(size.x);
                int spriteH = Mathf.RoundToInt(size.y);

                // Image's dimensions used for drawing. X = left, Y = bottom, Z = right, W = top.
                var vertices = new Vector4(
                    rect.x + rect.width * (padding.x / spriteW),
                    rect.y + rect.height * (padding.y / spriteH),
                    rect.x + rect.width * ((spriteW - padding.z) / spriteW),
                    rect.y + rect.height * ((spriteH - padding.w) / spriteH));

                GenerateFilledSprite(vh, vertices, outer, mValue);
                return;
            }


            padding = padding / pixelsPerUnit;
            slicedVertices[0] = new Vector2(padding.x, padding.y);
            slicedVertices[3] = new Vector2(rect.width - padding.z, rect.height - padding.w);

            var border = GetAdjustedBorders(activeSprite.border / pixelsPerUnit, rect);
            slicedVertices[1].x = border.x;
            slicedVertices[1].y = border.y;
            slicedVertices[2].x = rect.width - border.z;
            slicedVertices[2].y = rect.height - border.w;

            for (int i = 0; i < 4; ++i)
            {
                slicedVertices[i].x += rect.x;
                slicedVertices[i].y += rect.y;
            }

            var inner = Sprites.DataUtility.GetInnerUV(activeSprite);
            slicedUVs[0] = new Vector2(outer.x, outer.y);
            slicedUVs[1] = new Vector2(inner.x, inner.y);
            slicedUVs[2] = new Vector2(inner.z, inner.w);
            slicedUVs[3] = new Vector2(outer.z, outer.w);

            float rectStartPos;
            float overTotalSize;
            if (mFillDirection == FillDirection.Left || mFillDirection == FillDirection.Right)
            {
                rectStartPos = slicedVertices[0].x;
                float totalSize = (slicedVertices[3].x - slicedVertices[0].x);
                overTotalSize = totalSize > 0f ? 1f / totalSize : 1f;
            }
            else
            {
                rectStartPos = slicedVertices[0].y;
                float totalSize = (slicedVertices[3].y - slicedVertices[0].y);
                overTotalSize = totalSize > 0f ? 1f / totalSize : 1f;
            }

            for (int x = 0; x < 3; x++)
            {
                int x2 = x + 1;
                for (int y = 0; y < 3; y++)
                {
                    if (!mFillCenter && x == 1 && y == 1)
                    {
                        continue;
                    }
                    int y2 = y + 1;
                    float sliceStart, sliceEnd;
                    switch (mFillDirection)
                    {
                        case FillDirection.Right:
                            sliceStart = (slicedVertices[x].x - rectStartPos) * overTotalSize;
                            sliceEnd = (slicedVertices[x2].x - rectStartPos) * overTotalSize;
                            break;
                        case FillDirection.Up:
                            sliceStart = (slicedVertices[y].y - rectStartPos) * overTotalSize;
                            sliceEnd = (slicedVertices[y2].y - rectStartPos) * overTotalSize;
                            break;
                        case FillDirection.Left:
                            sliceStart = 1f - (slicedVertices[x2].x - rectStartPos) * overTotalSize;
                            sliceEnd = 1f - (slicedVertices[x].x - rectStartPos) * overTotalSize;
                            break;
                        case FillDirection.Down:
                            sliceStart = 1f - (slicedVertices[y2].y - rectStartPos) * overTotalSize;
                            sliceEnd = 1f - (slicedVertices[y].y - rectStartPos) * overTotalSize;
                            break;
                        default: // Just there to get rid of the "Use of unassigned local variable" compiler error
                            sliceStart = sliceEnd = 0f;
                            break;
                    }
                    if (sliceStart >= mValue)
                    {
                        continue;
                    }
                    var vertices = new Vector4(slicedVertices[x].x, slicedVertices[y].y, slicedVertices[x2].x, slicedVertices[y2].y);
                    var uvs = new Vector4(slicedUVs[x].x, slicedUVs[y].y, slicedUVs[x2].x, slicedUVs[y2].y);
                    float fillAmount = (mValue - sliceStart) / (sliceEnd - sliceStart);
                    GenerateFilledSprite(vh, vertices, uvs, fillAmount);
                }
            }
        }

        private Vector4 GetAdjustedBorders(Vector4 border, Rect adjustedRect)
        {
            var originalRect = rectTransform.rect;

            for (int axis = 0; axis <= 1; axis++)
            {
                float borderScaleRatio;

                // The adjusted rect (adjusted for pixel correctness) may be slightly larger than the original rect.
                // Adjust the border to match the adjustedRect to avoid small gaps between borders (case 833201).
                if (originalRect.size[axis] != 0)
                {
                    borderScaleRatio = adjustedRect.size[axis] / originalRect.size[axis];
                    border[axis] *= borderScaleRatio;
                    border[axis + 2] *= borderScaleRatio;
                }

                // If the rect is smaller than the combined borders, then there's not room for the borders at their normal size.
                // In order to avoid artefacts with overlapping borders, we scale the borders down to fit.
                float combinedBorders = border[axis] + border[axis + 2];
                if (adjustedRect.size[axis] < combinedBorders && combinedBorders != 0)
                {
                    borderScaleRatio = adjustedRect.size[axis] / combinedBorders;
                    border[axis] *= borderScaleRatio;
                    border[axis + 2] *= borderScaleRatio;
                }
            }

            return border;
        }

        private void GenerateFilledSprite(VertexHelper vh, Vector4 vertices, Vector4 uvs, float fillAmount)
        {
            if (mValue < 0.001f)
            {
                return;
            }

            float uvLeft = uvs.x;
            float uvBottom = uvs.y;
            float uvRight = uvs.z;
            float uvTop = uvs.w;

            if (fillAmount < 1f)
            {
                if (mFillDirection == FillDirection.Left || mFillDirection == FillDirection.Right)
                {
                    if (mFillDirection == FillDirection.Left)
                    {
                        vertices.x = vertices.z - (vertices.z - vertices.x) * fillAmount;
                        uvLeft = uvRight - (uvRight - uvLeft) * fillAmount;
                    }
                    else
                    {
                        vertices.z = vertices.x + (vertices.z - vertices.x) * fillAmount;
                        uvRight = uvLeft + (uvRight - uvLeft) * fillAmount;
                    }
                }
                else
                {
                    if (mFillDirection == FillDirection.Down)
                    {
                        vertices.y = vertices.w - (vertices.w - vertices.y) * fillAmount;
                        uvBottom = uvTop - (uvTop - uvBottom) * fillAmount;
                    }
                    else
                    {
                        vertices.w = vertices.y + (vertices.w - vertices.y) * fillAmount;
                        uvTop = uvBottom + (uvTop - uvBottom) * fillAmount;
                    }
                }
            }

            RESlider.vertices[0] = new Vector3(vertices.x, vertices.y);
            RESlider.vertices[1] = new Vector3(vertices.x, vertices.w);
            RESlider.vertices[2] = new Vector3(vertices.z, vertices.w);
            RESlider.vertices[3] = new Vector3(vertices.z, vertices.y);

            RESlider.uvs[0] = new Vector2(uvLeft, uvBottom);
            RESlider.uvs[1] = new Vector2(uvLeft, uvTop);
            RESlider.uvs[2] = new Vector2(uvRight, uvTop);
            RESlider.uvs[3] = new Vector2(uvRight, uvBottom);

            int startIndex = vh.currentVertCount;

            for (int i = 0; i < 4; i++)
            {
                vh.AddVert(RESlider.vertices[i], base.color, RESlider.uvs[i]);
            }

            vh.AddTriangle(startIndex, startIndex + 1, startIndex + 2);
            vh.AddTriangle(startIndex + 2, startIndex + 3, startIndex);
        }

        int ILayoutElement.layoutPriority { get { return 0; } }
        float ILayoutElement.minWidth { get { return 0; } }
        float ILayoutElement.minHeight { get { return 0; } }
        float ILayoutElement.flexibleWidth { get { return -1; } }
        float ILayoutElement.flexibleHeight { get { return -1; } }

        float ILayoutElement.preferredWidth
        {
            get
            {
                if (activeSprite == null)
                {
                    return 0;
                }
                return Sprites.DataUtility.GetMinSize(activeSprite).x / pixelsPerUnit;
            }
        }

        float ILayoutElement.preferredHeight
        {
            get
            {
                if (activeSprite == null)
                {
                    return 0;
                }
                return Sprites.DataUtility.GetMinSize(activeSprite).y / pixelsPerUnit;
            }
        }

        void ILayoutElement.CalculateLayoutInputHorizontal() { }
        void ILayoutElement.CalculateLayoutInputVertical() { }

        bool ICanvasRaycastFilter.IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (alphaHitTestMinimumThreshold <= 0)
            {
                return true;
            }

            if (alphaHitTestMinimumThreshold > 1)
            {
                return false;
            }

            if (activeSprite == null)
            {
                return true;
            }

            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, eventCamera, out local))
            {
                return false;
            }

            var rect = GetPixelAdjustedRect();

            // Convert to have lower left corner as reference point.
            local.x += rectTransform.pivot.x * rect.width;
            local.y += rectTransform.pivot.y * rect.height;

            var spriteRect = activeSprite.rect;
            var border = activeSprite.border;
            var adjustedBorder = GetAdjustedBorders(border / pixelsPerUnit, rect);

            for (int i = 0; i < 2; i++)
            {
                if (local[i] <= adjustedBorder[i])
                {
                    continue;
                }

                if (rect.size[i] - local[i] <= adjustedBorder[i + 2])
                {
                    local[i] -= (rect.size[i] - spriteRect.size[i]);
                    continue;
                }

                float lerp = Mathf.InverseLerp(adjustedBorder[i], rect.size[i] - adjustedBorder[i + 2], local[i]);
                local[i] = Mathf.Lerp(border[i], spriteRect.size[i] - border[i + 2], lerp);
            }

            // Normalize local coordinates.
            var textureRect = activeSprite.textureRect;
            var normalized = new Vector2(local.x / textureRect.width, local.y / textureRect.height);

            // Convert to texture space.
            float x = Mathf.Lerp(textureRect.x, textureRect.xMax, normalized.x) / activeSprite.texture.width;
            float y = Mathf.Lerp(textureRect.y, textureRect.yMax, normalized.y) / activeSprite.texture.height;

            switch (mFillDirection)
            {
                case FillDirection.Right:
                    if (x > mValue)
                    {
                        return false;
                    }
                    break;
                case FillDirection.Left:
                    if (1f - x > mValue)
                    {
                        return false;
                    }
                    break;
                case FillDirection.Up:
                    if (y > mValue)
                    {
                        return false;
                    }
                    break;
                case FillDirection.Down:
                    if (1f - y > mValue)
                    {
                        return false;
                    }
                    break;
            }

            try
            {
                return activeSprite.texture.GetPixelBilinear(x, y).a >= alphaHitTestMinimumThreshold;
            }
            catch (UnityException e)
            {
                RELog.LogError("Using alphaHitTestMinimumThreshold greater than 0 on Image whose sprite texture cannot be read. " + e.Message + " Also make sure to disable sprite packing for this sprite.", this);
                return true;
            }
        }

        void ISerializationCallbackReceiver.OnBeforeSerialize() { }
        void ISerializationCallbackReceiver.OnAfterDeserialize()
        {
            mValue = Mathf.Clamp01(mValue);
        }

        // Whether this is being tracked for Atlas Binding
        private bool mTracked = false;

        private static List<RESlider> mTrackedTexturelessImages = new List<RESlider>();
        private static bool sInitialized;

        private void TrackImage()
        {
            if (activeSprite != null && activeSprite.texture == null)
            {
                if (!sInitialized)
                {
                    SpriteAtlasManager.atlasRegistered += RebuildImage;
                    sInitialized = true;
                }
                mTrackedTexturelessImages.Add(this);
                mTracked = true;
            }
        }

        private void UnTrackImage()
        {
            mTrackedTexturelessImages.Remove(this);
            mTracked = false;
        }

        private static void RebuildImage(SpriteAtlas spriteAtlas)
        {
            for (int i = mTrackedTexturelessImages.Count - 1; i >= 0; i--)
            {
                var image = mTrackedTexturelessImages[i];
                if (spriteAtlas.CanBindTo(image.activeSprite))
                {
                    image.SetAllDirty();
                    mTrackedTexturelessImages.RemoveAt(i);
                }
            }
        }
    }
}