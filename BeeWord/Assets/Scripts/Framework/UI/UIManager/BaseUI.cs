using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;
using SP.Base;
using Cysharp.Threading.Tasks;

namespace SP.Framework
{
    public abstract class BaseUI : MonoBehaviour
    {
        public bool IsBlur = false;    //是否模糊下面层级
        public virtual bool FullScreen => false;
        public virtual bool PlaySound => true;
        public virtual bool NeedRelease => true; //是否需要被UIManager.CloseAllUI 释放掉
        public virtual bool ExitGame => false; //点击谷歌返回键是否提示退出游戏，true为关闭ui
        public virtual bool PlayEffectOnOpen => true;

        public string UiPath { get; private set; }
        public Canvas BaseCanvas { get; private set; }

        [HideInInspector] public bool closed;
        [HideInInspector] public UIResContainer uiResContainer;
        public List<UIObject> registeredUIObjList;

        internal RectTransform rectTransform;

        protected object[] uiParams;

        private bool closeAniPlaying;

        private void Awake()
        {
            BaseCanvas = GetComponent<Canvas>();

            rectTransform = GetComponent<RectTransform>();

            uiResContainer = transform.GetComponentStrict<UIResContainer>();

            if (!ReferenceEquals(null, registeredUIObjList))
            {
                foreach (var uiObj in registeredUIObjList)
                {
                    if (uiObj != null)
                        uiObj.SetBaseUI(this);
                }
            }
        }

        public abstract void Init();

        public abstract void Refresh();
        //用于处理多语言改变
        public virtual void LanguageChange()
        {
        }

        public virtual void InitEventListener()
        {
        }

        public virtual void RemoveEventListener()
        {
        }

        public virtual void OnClose()
        {
        }

        //手动点击按钮出发
        public virtual void DoClickCloseEvent()
        {
        }


        public virtual object GetUIObjParams(UIObject uiObject)
        {
            return null;
        }

        public object[] GetUIParams()
        {
            return uiParams;
        }

        public void CloseUI()
        {
            CloseUI(true, false);
        }

        public void CloseUI(bool isRelease = false)
        {
            CloseUI(true, isRelease);
        }

        public void CloseUI(bool playAni, bool isRelease = false)
        {
            ManagerCenter.UiMgr.CloseUI(UiPath, playAni, isRelease);
        }

        internal void TryPlayCloseAni(Action onAniEnd)
        {
            if (FullScreen)
            {
                onAniEnd?.Invoke();
                return;
            }

            if (closeAniPlaying)
            {
                onAniEnd?.Invoke();
                return;
            }

            var animator = GetComponent<Animator>();
            if (!animator)
            {
                onAniEnd?.Invoke();
                return;
            }

            float time = GetAnimationClipLength(animator, "close_ui");
            if (time < 0.000001f)
            {
                onAniEnd?.Invoke();
                return;
            }

            var graphicRaycaster = GetComponent<GraphicRaycaster>();
            graphicRaycaster.enabled = false;

            animator.Play("close_ui", -1, 0);
            closeAniPlaying = true;

            RETime.Instance.CreateSchedule(() =>
            {
                closeAniPlaying = false;
                if (graphicRaycaster != null && !ReferenceEquals(graphicRaycaster, null))
                    graphicRaycaster.enabled = true;
                onAniEnd?.Invoke();
            }, time, false);
        }

        private float GetAnimationClipLength(Animator animator, string clipName)
        {
            float length = 0;
            if (animator == null || animator.runtimeAnimatorController == null)
                return length;
            var clips = animator.runtimeAnimatorController.animationClips;
            if (clips == null)
                return length;
            foreach (var clip in clips)
            {
                if (clip != null && clip.name.Equals(clipName))
                {
                    length = clip.length;
                    break;
                }
            }
            return length;
        }

        public void InstantiateEffect(string effectName, Transform parent, OrderLevel orderLevel, Action<UIEffect> callback)
        {
            uiResContainer.InstantiateEffectAsync(effectName, parent, orderLevel, callback);
        }

        public void ReleaseEffect(UIEffect uiEffect)
        {
            uiResContainer.ReleaseEffect(uiEffect);
        }

        public void SetImageSprite(Image image, string atlas, string spriteName, Action<Image> callback = null)
        {
            var spritePath = string.Format(atlas, spriteName);
            uiResContainer.LoadSpriteAsync(spritePath, (sprite) =>
            {
                if (image != null && !ReferenceEquals(null, image))
                {
                    image.sprite = sprite;
                    callback?.Invoke(image);
                }
            });
        }

        // public void SetImageSpriteSync(Image image, string atlas, string spriteName)
        // {
        //     try
        //     {
        //         if (image == null)
        //             return;
        //         var spritePath = string.Format(atlas, spriteName);
        //         Sprite sprite = uiResContainer.LoadSpriteSync(spritePath);
        //         image.sprite = sprite;
        //     }
        //     catch (Exception e)
        //     {
        //         throw e;
        //     }
        // }

        public void SetBigSprite(UnityEngine.UI.Image image, string path, Action<Sprite> call = null)
        {
            ManagerCenter.ResMgr.LoadAssetAsync<Sprite>(path, call);
        }

        public void SetCircleImageSprite(CircleImage image, string atlas, string spriteName, Action<CircleImage> callback = null)
        {
            var spritePath = string.Format(atlas, spriteName);
            uiResContainer.LoadSpriteAsync(spritePath, (sprite) =>
            {
                image.sprite = sprite;
                callback?.Invoke(image);
            });
        }

        public Sprite LoadSpriteSync(string atlas, string spriteName)
        {
            var spritePath = string.Format(atlas, spriteName);
            return uiResContainer.LoadSpriteSync(spritePath);
        }

        public void LoadAssetSpriteAsync(Image img, string atlas, string spriteName, Action<Sprite> callback = null)
        {
            var path = string.Format(atlas, spriteName);
            uiResContainer.LoadAssetAsync<Sprite>(path, (sprite)=>
            {
                img.sprite = sprite;
                callback?.Invoke(sprite);
            });
        }

        public void LoadAssetAsync<T>(string atlas, string spriteName, Action<T> callback) where T : UnityEngine.Object
        {
            var path = string.Format(atlas, spriteName);
            LoadAssetAsync(path, callback);
            uiResContainer.LoadAssetAsync<T>(path, callback);
        }

        public void LoadAssetAsync<T>(string path, Action<T> callback) where T : UnityEngine.Object
        {
            uiResContainer.LoadAssetAsync<T>(path, callback);
        }

        public void InstantiateGameObjectAsync(string gameObjectPath, RectTransform parent, Action<GameObject> callback)
        {
            uiResContainer.InstantiateGameObjectAsync(gameObjectPath, parent, callback);
        }

        public void InstantiateGameObjectAsync(string gameObjectPath, Action<GameObject> callback)
        {
            uiResContainer.InstantiateGameObjectAsync(gameObjectPath, callback);
        }

        public GameObject InstantiateGameObjectSync(string gameObjectPath, Transform parent)
        {
            return uiResContainer.InstantiateGameObjectSync(gameObjectPath, parent);
        }

        public async UniTask<GameObject> InstantiateGameObjectAsync(string gameObjectPath, RectTransform parent)
        {
            return await uiResContainer.IniTaskInstantiateGameObjectAsync(gameObjectPath, parent);
        }

        public void ReleaseGameObject(GameObject gameObject)
        {
            uiResContainer.ReleaseGameObject(gameObject);
        }

        public void PlayBindEffectAndAnimation()
        {
            PlayBindEffect();
            PlayBindAnimation();
        }

        public void PlayBindEffect()
        {
            if (!PlayEffectOnOpen)
            {
                return;
            }

            if (!ReferenceEquals(uiResContainer.uiEffectList, null))
            {
                for (int i = 0; i < uiResContainer.uiEffectList.Count; i++)
                {
                    if (uiResContainer.uiEffectList[i] != null)
                    {
                        uiResContainer.uiEffectList[i].Play();
                    }
                }
            }
        }

        public void PlayBindAnimation()
        {
            var animator = transform.GetComponent<Animator>();
            if (animator && animator.runtimeAnimatorController != null && animator.runtimeAnimatorController.animationClips.Length > 0)
            {
                var clips = animator.runtimeAnimatorController.animationClips;
                if (clips[0] != null)
                {
                    string aniName = clips[0].name;
                    animator.Play(aniName, -1, 0);
                }
            }
        }

        internal void SetUIPath(string uiPath)
        {
            UiPath = uiPath;
        }

        internal void SetUIParams(params object[] uiParams)
        {
            this.uiParams = uiParams;
        }

        internal void ReleaseRes()
        {
            if (!ReferenceEquals(null, registeredUIObjList))
            {
                foreach (var uiObj in registeredUIObjList)
                {
                    if (uiObj != null)
                    {
                        uiObj.ReleaseRes();
#if BEEWORD_DH_ONLINE
                        DH.Asset.AssetsManager.ReleaseInstance(uiObj.gameObject);
#else
                        UnityEngine.Object.Destroy(uiObj.gameObject);
#endif
                    }
                }
            }
            uiResContainer.ReleaseRes();
        }

        internal void RefreshSortingOrder(int order)
        {
            BaseCanvas.sortingOrder = order;
            uiResContainer.RefreshChildSortingOrder();
        }

        internal void SetVisible(bool visible)
        {
            if (!rectTransform) return;
            var pos = rectTransform.localPosition;
            if (visible)
            {
                rectTransform.localPosition = new Vector3(pos.x, pos.y, 0);
            }
            else
            {
                rectTransform.localPosition = new Vector3(pos.x, pos.y, 1000000);
            }

        }

        internal void InitUIObj()
        {
            if (ReferenceEquals(null, registeredUIObjList))
            {
                return;
            }

            for (int i = 0; i < registeredUIObjList.Count; i++)
            {
                var uiObj = registeredUIObjList[i];
                if (uiObj != null)
                {
                    uiObj.Init();
                    uiObj.InitChild();
                }
            }
        }

        public void RefreshUIObj()
        {
            if (ReferenceEquals(null, registeredUIObjList))
            {
                return;
            }

            for (int i = 0; i < registeredUIObjList.Count; i++)
            {
                var uiObj = registeredUIObjList[i];
                if (uiObj != null)
                {
                    // try
                    {
                        uiObj.Refresh();
                        uiObj.RefreshChild();
                        uiObj.LanguageChange();
                        uiObj.LanguageChangeChild();
                    }
                    // catch (Exception e)
                    // {
                    //     // throw e;
                    // }
                }
            }
        }

        internal void InitEventListenerUIObj()
        {
            if (ReferenceEquals(null, registeredUIObjList))
            {
                return;
            }

            foreach (var uiObj in registeredUIObjList)
            {
                if (uiObj != null)
                {
                    uiObj.InitEventListener();
                    uiObj.InitEventListenerChild();
                }
            }
        }

        internal void RemoveEventListenerUIObj()
        {
            if (ReferenceEquals(null, registeredUIObjList))
            {
                return;
            }

            foreach (var uiObj in registeredUIObjList)
            {
                if (uiObj != null)
                {
                    uiObj.RemoveEventListener();
                    uiObj.RemoveEventListenerChild();
                }
            }
        }

        internal void OnCloseUIObj()
        {
            if (ReferenceEquals(null, registeredUIObjList))
            {
                return;
            }

            foreach (var uiObj in registeredUIObjList)
            {
                if (uiObj != null)
                {
                    uiObj.OnClose();
                    uiObj.OnCloseChild();
                }
            }
        }

        internal void TryPlayUiSound()
        {
            // if (!FullScreen)
            // {
            //     return;
            // }

            if (PlaySound)
            {
                ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UiEnter);
            }
        }

        public void TryWaitAnimStartPlay(Action callback)
        {
            var animator = GetComponent<Animator>();
            if (animator)
            {
                RETime.Instance.AddDelayOneFrame(callback);
            }
            else
            {
                callback?.Invoke();
            }
        }

        private void LoadUIObject(UIObject uiObj, RectTransform parent)
        {
            uiObj.SetBaseUI(this);
            uiObj.Init();
            uiObj.InitChild();
            uiObj.InitEventListener();
            uiObj.InitEventListenerChild();
            int parentOrder = -1;
            var parentCanvas = parent.GetComponent<Canvas>();
            if (parentCanvas != null)
                parentOrder = parentCanvas.sortingOrder;
            RefreshUIObjectOrder(uiObj, parentOrder);
            uiObj.Refresh();
            uiObj.RefreshChild();
            uiObj.LanguageChange();
            uiObj.LanguageChangeChild();
            if (ReferenceEquals(null, registeredUIObjList))
                registeredUIObjList = new List<UIObject>();
            registeredUIObjList.Add(uiObj);
        }

        public async UniTask<T> LoadUIObject<T>(string path, RectTransform parent) where T : UIObject
        {
            var uiPrefab = await InstantiateGameObjectAsync(path, parent);
            var uiObj = uiPrefab.GetComponent<T>();
            if (ReferenceEquals(uiObj, null))
                return null;
            LoadUIObject(uiObj, parent);
            return uiObj;
        }

        public void RefreshUIObjectOrder(UIObject uiObj, int parentOrder = -1)
        {
            if (ReferenceEquals(uiObj, null))
            {
                return;
            }

            var uiObjSort = uiObj.gameObject.GetComponent<UISortObjHelper>();
            if (!ReferenceEquals(null, uiObjSort))
            {
                if (parentOrder == -1)
                    uiObjSort.SortObjList(BaseCanvas.sortingOrder);
                else
                    uiObjSort.SortObjList(parentOrder);
            }
        }

        public virtual void OnLoadFinish()
        {
        }
    }
}