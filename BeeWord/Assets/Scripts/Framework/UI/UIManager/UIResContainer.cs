using UnityEngine;
using System.Collections.Generic;
using SP.Base;
using System;
using Cysharp.Threading.Tasks;
using UObject = UnityEngine.Object;
using DHFramework;

namespace SP.Framework
{
    public class UIResContainer : MonoBehaviour
    {
        private const string uiEffectPath = "prefabs/new_ui_effect/{0}.prefab";

        public List<UIEffect> uiEffectList;
        public List<UISortHelper> uiSortList;

        private bool released;
        private Canvas canvas;
        private List<UIEffect> allUIEffectList;
        private List<UIEffect> loadedUIEffectList;
        private List<GameObject> loadedGameObjectList;
        private Dictionary<string, Sprite> loadedSpriteDict;
        private Dictionary<string, UObject> loadedAssetDict;

        private void Awake()
        {
            canvas = GetComponent<Canvas>();
            RELog.LogAssert(canvas, "UIResContainer miss canvas");
        }

        internal void RefreshChildSortingOrder()
        {
            if (canvas == null)
            {
                canvas = GetComponent<Canvas>();
            }

            if (canvas == null)
            {
                RELog.LogError("UIResContainer canvas is null on {0}", gameObject.name);
                return;
            }

            int order = canvas.sortingOrder;
            if (!ReferenceEquals(null, allUIEffectList))
            {
                int length = allUIEffectList.Count;
                for (int i = 0; i < length; i++)
                {
                    if (allUIEffectList[i] != null)
                    {
                        allUIEffectList[i].SetSortingOrder(order);
                    }
                }
            }
            if (!ReferenceEquals(null, uiEffectList))
            {
                int length = uiEffectList.Count;
                for (int i = 0; i < length; i++)
                {
                    if (uiEffectList[i] != null)
                    {
                        uiEffectList[i].SetSortingOrder(order);
                    }
                }
            }
            if (!ReferenceEquals(null, uiSortList))
            {
                int length = uiSortList.Count;
                for (int i = 0; i < length; i++)
                {
                    UISortHelper iSortHelper = uiSortList[i];
                    if (iSortHelper != null)
                    {
                        iSortHelper.SetSortingOrder(order);
                    }
                }
            }
        }

        internal void InstantiateEffectAsync(string effectName, Transform parent, OrderLevel orderLevel, Action<UIEffect> callback)
        {
            string effectPath = string.Format(uiEffectPath, effectName);
            ManagerCenter.ResMgr.InstantiateAsync(effectPath, parent, false, (gameObj) =>
            {
                if (released)
                {
                    ManagerCenter.ResMgr.ReleaseInstance(gameObj);
                    return;
                }
                if (ReferenceEquals(null, allUIEffectList))
                {
                    allUIEffectList = new List<UIEffect>();
                }
                if (ReferenceEquals(null, loadedUIEffectList))
                {
                    loadedUIEffectList = new List<UIEffect>();
                }
                var uiEffect = gameObj.GetComponentStrict<UIEffect>();
                uiEffect.Init();
                allUIEffectList.Add(uiEffect);
                uiEffect.orderLevel = orderLevel;
                uiEffect.SetSortingOrder(canvas.sortingOrder);
                loadedUIEffectList.Add(uiEffect);
                callback?.Invoke(uiEffect);
            });
        }

#if UNITY_WEBGL && WECHAT_MINI
        internal async UniTask<UIEffect> InstantiateEffectAsync(string effectName, RectTransform parent, OrderLevel orderLevel)
#else
        internal UIEffect InstantiateEffectSync(string effectName, RectTransform parent, OrderLevel orderLevel)
#endif
        {
            string effectPath = string.Format(uiEffectPath, effectName);
#if UNITY_WEBGL && WECHAT_MINI
            var gameObj = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(effectPath, parent, false);
#else
            var gameObj = ManagerCenter.ResMgr.InstantiateSync(effectPath, parent, false);
#endif
            if (ReferenceEquals(null, allUIEffectList))
            {
                allUIEffectList = new List<UIEffect>();
            }
            if (ReferenceEquals(null, loadedUIEffectList))
            {
                loadedUIEffectList = new List<UIEffect>();
            }
            var uiEffect = gameObj.GetComponentStrict<UIEffect>();
            uiEffect.Init();
            allUIEffectList.Add(uiEffect);
            uiEffect.orderLevel = orderLevel;
            uiEffect.SetSortingOrder(canvas.sortingOrder);
            loadedUIEffectList.Add(uiEffect);
            return uiEffect;
        }

        internal void ReleaseEffect(UIEffect uiEffect)
        {
            if (loadedUIEffectList.Remove(uiEffect))
            {
                allUIEffectList.Remove(uiEffect);
                ManagerCenter.ResMgr.ReleaseInstance(uiEffect.gameObject);
            }
        }

        internal void InstantiateGameObjectAsync(string gameObjectPath, RectTransform parent, Action<GameObject> callback)
        {
            ManagerCenter.ResMgr.InstantiateAsync(gameObjectPath, parent, false, (gameObj) =>
            {
                if (released)
                {
                    ManagerCenter.ResMgr.ReleaseInstance(gameObj);
                    return;
                }
                if (ReferenceEquals(null, loadedGameObjectList))
                {
                    loadedGameObjectList = new List<GameObject>();
                }
                loadedGameObjectList.Add(gameObj);
                callback?.Invoke(gameObj);
            });
        }

        internal void InstantiateGameObjectAsync(string gameObjectPath, Action<GameObject> callback)
        {
            ManagerCenter.ResMgr.InstantiateAsync(gameObjectPath, (gameObj) =>
            {
                if (released)
                {
                    ManagerCenter.ResMgr.ReleaseInstance(gameObj);
                    return;
                }
                if (ReferenceEquals(null, loadedGameObjectList))
                {
                    loadedGameObjectList = new List<GameObject>();
                }
                loadedGameObjectList.Add(gameObj);
                callback?.Invoke(gameObj);
            });
        }

        internal GameObject InstantiateGameObjectSync(string gameObjectPath, Transform parent)
        {
            var gameObj = ManagerCenter.ResMgr.InstantiateSync(gameObjectPath, parent, false);
            if (ReferenceEquals(null, loadedGameObjectList))
            {
                loadedGameObjectList = new List<GameObject>();
            }
            loadedGameObjectList.Add(gameObj);
            return gameObj;
        }

        internal async UniTask<GameObject> IniTaskInstantiateGameObjectAsync(string gameObjectPath, RectTransform parent)
        {
            var gameObj = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(gameObjectPath, parent, false);
            if (ReferenceEquals(null, loadedGameObjectList))
            {
                loadedGameObjectList = new List<GameObject>();
            }
            loadedGameObjectList.Add(gameObj);
            return gameObj;
        }

        internal void ReleaseGameObject(GameObject gameObject)
        {
            if (ReferenceEquals(null, loadedGameObjectList))
            {
                return;
            }
            if (loadedGameObjectList.Remove(gameObject))
            {
                ManagerCenter.ResMgr.ReleaseInstance(gameObject);
            }
        }

        public void LoadSpriteAsync(string spritePath, Action<Sprite> callback)
        {
            if (ReferenceEquals(null, loadedSpriteDict))
            {
                loadedSpriteDict = new Dictionary<string, Sprite>();
            }

            if (loadedSpriteDict.TryGetValue(spritePath, out Sprite result))
            {
                callback?.Invoke(result);
                return;
            }

            ManagerCenter.ResMgr.LoadSpriteAsync(spritePath, (sprite) =>
            {
                if (released)
                {
#if !UNITY_EDITOR
                    ManagerCenter.ResMgr.Release(sprite);
#endif
                    return;
                }

                if (loadedSpriteDict.TryGetValue(spritePath, out Sprite result))
                {
#if !UNITY_EDITOR
                    ManagerCenter.ResMgr.Release(sprite);
#endif
                    callback?.Invoke(result);
                }
                else
                {
                    loadedSpriteDict.Add(spritePath, sprite);
                    callback?.Invoke(sprite);
                }
            });
        }

        internal Sprite LoadSpriteSync(string spritePath)
        {
            if (released)
            {
                return null;
            }

            if (ReferenceEquals(null, loadedSpriteDict))
            {
                loadedSpriteDict = new Dictionary<string, Sprite>();
            }
            else
            {
                if (loadedSpriteDict.TryGetValue(spritePath, out Sprite result))
                {
                    return result;
                }
            }

            var sprite = ManagerCenter.ResMgr.LoadSpriteSync(spritePath);
            if (loadedSpriteDict.TryGetValue(spritePath, out Sprite result2))
            {
#if !UNITY_EDITOR
                ManagerCenter.ResMgr.Release(sprite);
#endif
                return result2;
            }
            else
            {
                loadedSpriteDict.Add(spritePath, sprite);
                return sprite;
            }
        }

        internal void LoadAssetAsync<T>(string path, Action<T> callback) where T : UObject
        {
            if (ReferenceEquals(null, loadedAssetDict))
            {
                loadedAssetDict = new Dictionary<string, UObject>();
            }

            if (loadedAssetDict.TryGetValue(path, out UObject result))
            {
                callback?.Invoke(result as T);
                return;
            }

            ManagerCenter.ResMgr.LoadAssetAsync<T>(path, (obj) =>
            {
                if (released)
                {
                    ManagerCenter.ResMgr.Release(obj);
                    return;
                }

                if (loadedAssetDict.TryGetValue(path, out UObject result))
                {
                    ManagerCenter.ResMgr.Release(obj);
                    callback?.Invoke(result as T);
                }
                else
                {
                    loadedAssetDict.Add(path, obj);
                    callback?.Invoke(obj);
                }
            });
        }

        internal T LoadAssetSync<T>(string path) where T : UObject
        {
            if (released)
            {
                return null;
            }

            if (ReferenceEquals(null, loadedAssetDict))
            {
                loadedAssetDict = new Dictionary<string, UObject>();
            }
            else
            {
                if (loadedAssetDict.TryGetValue(path, out UObject result))
                {
                    return result as T;
                }
            }

            var asset = ManagerCenter.ResMgr.LoadSpriteSync(path);
            if (loadedAssetDict.TryGetValue(path, out UObject result2))
            {
                ManagerCenter.ResMgr.Release(asset);
                return result2 as T;
            }
            else
            {
                loadedAssetDict.Add(path, asset);
                return asset as T;
            }
        }

        internal void ReleaseAsset(string assetPath)
        {
            if (ReferenceEquals(null, loadedAssetDict))
            {
                return;
            }
            if (loadedAssetDict.TryGetValue(assetPath, out UObject asset))
            {
                loadedAssetDict.Remove(assetPath);
                ManagerCenter.ResMgr.Release(asset);
            }
        }

        internal void ReleaseRes()
        {
            if (!ReferenceEquals(null, loadedUIEffectList))
            {
                for (int i = loadedUIEffectList.Count - 1; i >= 0; i--)
                {
                    ReleaseEffect(loadedUIEffectList[i]);
                }
                loadedUIEffectList.Clear();
            }

            if (!ReferenceEquals(null, loadedSpriteDict))
            {
                foreach (var sprite in loadedSpriteDict.Values)
                {
#if !UNITY_EDITOR
                    ManagerCenter.ResMgr.Release(sprite);
#endif
                }
                loadedSpriteDict.Clear();
            }

            if (!ReferenceEquals(null, loadedAssetDict))
            {
                foreach (var asset in loadedAssetDict.Values)
                {
                    ManagerCenter.ResMgr.Release(asset);
                }
                loadedAssetDict.Clear();
            }

            released = true;
        } 
    }
}