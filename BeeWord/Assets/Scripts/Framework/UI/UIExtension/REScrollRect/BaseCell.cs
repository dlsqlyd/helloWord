using UnityEngine;
using UnityEngine.UI;
using Spine.Unity;
using Cysharp.Threading.Tasks;

namespace SP.Framework
{
    /// <summary>
    /// cell基类
    /// 加载资源都是同步的，避免处理资源还没加载完，cell已经刷新的情况
    /// </summary>
    public class BaseCell : MonoBehaviour
    {
        public Vector2 AnchoredPosition
        {
            get
            {
                return CachedRectTransform.anchoredPosition;
            }
            set
            {
                CachedRectTransform.anchoredPosition = value;
            }
        }

        public float Width
        {
            get
            {
                return CachedRectTransform.sizeDelta.x * CachedRectTransform.localScale.x;
            }
            set
            {
                CachedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, value);
            }
        }

        public float Height
        {
            get
            {
                return CachedRectTransform.sizeDelta.y * CachedRectTransform.localScale.y;
            }
            set
            {
                CachedRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, value);
            }
        }

        private bool rectTransformInited = false;
        private RectTransform cachedRectTransform;
        public RectTransform CachedRectTransform
        {
            get
            {
                if (!rectTransformInited)
                {
                    cachedRectTransform = GetComponent<RectTransform>();
                    if (cachedRectTransform != null)
                    {
                        rectTransformInited = true;
                    }
                }
                return cachedRectTransform;
            }
        }

        [System.NonSerialized]
        public int dataIndex;
        [System.NonSerialized]
        public REScrollRectBase scrollRectBase;

        protected BaseUI baseUI;
        protected UIResContainer uiResContainer;

#if UNITY_WEBGL && WECHAT_MINI
        protected async UniTask<UIEffect> InstantiateEffectAsync(string effectName, RectTransform parent, OrderLevel orderLevel)
        {
            return await uiResContainer.InstantiateEffectAsync(effectName, parent, orderLevel);
        }
#endif
        protected UIEffect InstantiateEffect(string effectName, RectTransform parent, OrderLevel orderLevel)
        {
#if !UNITY_WEBGL
            return uiResContainer.InstantiateEffectSync(effectName, parent, orderLevel);
#endif
            return null;
        }

        protected void ReleaseEffect(UIEffect uiEffect)
        {
            uiResContainer.ReleaseEffect(uiEffect);
        }

        public void SetImageSprite(Image image, string atlas, string spriteName)
        {
            var spritePath = string.Format(atlas, spriteName);
            uiResContainer.LoadSpriteAsync(spritePath, (sprite) =>
            {
                if (image && sprite)
                    image.sprite = sprite;
            });
        }

        public void SetCircleImageSprite(CircleImage image, string atlas, string spriteName)
        {
            var spritePath = string.Format(atlas, spriteName);
            uiResContainer.LoadSpriteAsync(spritePath, (sprite) =>
            {
                if (image && sprite)
                    image.sprite = sprite;
            });
        }

        protected void SetSkeletonDataAsset(SkeletonGraphic skeletonGraphic, string skeletonDataAssetPath)
        {
            var skeletonAssetData = uiResContainer.LoadAssetSync<SkeletonDataAsset>(skeletonDataAssetPath);
            skeletonGraphic.skeletonDataAsset = skeletonAssetData;
            skeletonGraphic.Initialize(false);
        }

        protected void ReleaseAsset(string path)
        {
            uiResContainer.ReleaseAsset(path);
        }

        public void SetParentUI(BaseUI baseUI)
        {
            if (baseUI)
            {
                this.baseUI = baseUI;
                uiResContainer = baseUI.uiResContainer;
            }
        }
    }
}
