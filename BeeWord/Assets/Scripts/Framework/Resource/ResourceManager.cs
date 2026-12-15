using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
#if BEEWORD_DH_ONLINE
using DH.Asset;
#endif
using DHFramework;
using SP.Base;
using UObject = UnityEngine.Object;

namespace SP.Framework
{
    public partial class ResourceManager : IManager
    {
        public void Init(Action callback)
        {
#if BEEWORD_DH_ONLINE
            AssetsManager.Instance.Init(callback);
#else
            callback?.Invoke();
#endif
        }

        /// <summary>
        /// 取消资源加载，需要传入加载时生成的HandlerID
        /// </summary>
        /// <param name="handle">加载时返回的HandlerID</param>
        public void CancelLoad(long handle)
        {
#if BEEWORD_DH_ONLINE
            AssetsManager.CancelLoad(handle);
#endif
        }

        /// <summary>
        /// 更新Addressable Catalog文件，
        /// 需要在热更新完成后刷新Catalog文件
        /// 需要在启动游戏时调用（如果在初始化流程）
        /// 防止新增或者删除资源后依赖错误，导致资源加载失败
        /// </summary>
        /// <param name="callback"></param>
        public void UpdateLocationData(Action callback)
        {
#if BEEWORD_DH_ONLINE
            AssetsManager.UpdateLocationData(callback);
#else
            callback?.Invoke();
#endif
        }

        /// <summary>
        /// 同步加载资源
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public async UniTask<UObject> LoadAssetSync(string path)
        {
#if BEEWORD_DH_ONLINE
            return await AssetsManager.LoadAssetSync(path);
#else
            return Resources.Load(path);
#endif
        }
#if !UNITY_EDITOR && UNITY_WEBGL

        /// <summary>
        /// 同步加载资源泛型接口
        /// </summary>
        /// <param name="path"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T LoadAssetSync<T>(string path)
        {
#if BEEWORD_DH_ONLINE
            return AssetsManager.LoadAssetSync<T>(path);
#else
            return default;
#endif
        }

#else

        /// <summary>
        /// 同步加载资源泛型接口
        /// </summary>
        /// <param name="path"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public T LoadAssetSync<T>(string path) where T: UnityEngine.Object
        {
#if BEEWORD_DH_ONLINE
            return AssetsManager.LoadAssetSyncWithoutUniTask(path) as T;
#else
            return Resources.Load<T>(path);
#endif
        }
#endif
        /// <summary>
        /// 同步实例化游戏对象
        /// </summary>
        /// <param name="path"></param>
        /// <param name="complete"></param>
        public void InstantiateSyncWithCallback<T>(string path, Action<T> callback)
        {
#if BEEWORD_DH_ONLINE
            AssetsManager.LoadAssetAsyncWithCallback(path, callback);
#else
            callback?.Invoke(default);
#endif
        }

        /// <summary>
        /// 同步实例化游戏对象
        /// </summary>
        /// <param name="path"></param>
        /// <param name="complete"></param>
        public GameObject InstantiateSync(string path)
        {
#if BEEWORD_DH_ONLINE
            return AssetsManager.InstantiateSync(path);
#else
            return null;
#endif
        }

        /// <summary>
        /// 同步实例化游戏对象
        /// </summary>
        /// <param name="path"></param>
        /// <param name="parent"></param>
        /// <param name="worldStay"></param>
        /// <param name="complete"></param>
        public GameObject InstantiateSync(string path, Transform parent, bool worldStay)
        {
#if BEEWORD_DH_ONLINE
            return AssetsManager.InstantiateWithParentSync(path, parent, worldStay);
#else
            return null;
#endif
        }

        /// <summary>
        /// 同步实例化游戏对象
        /// </summary>
        /// <param name="path"></param>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="parent"></param>
        /// <param name="complete"></param>
        public GameObject InstantiateSync(string path, Vector3 position, Quaternion rotation, Transform parent)
        {
#if BEEWORD_DH_ONLINE
            return AssetsManager.InstantiateWithParamsSync(path, position, rotation, parent);
#else
            return null;
#endif
        }

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <param name="path"></param>
        /// <param name="complete"></param>
        /// <returns></returns>
        public long LoadAssetAsync(string path, Action<UObject> complete)
        {
#if BEEWORD_DH_ONLINE
            long id = AssetsManager.LoadAssetAsync(path, complete);
            RELog.LogAssert(id >= 0, $"LoadAssetAsync {path} 出错");
            return id;
#else
            complete?.Invoke(null);
            return -1;
#endif
        }

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <param name="path"></param>
        /// <param name="complete"></param>
        /// <returns></returns>
        public long LoadAssetAsync<T>(string path, Action<T> complete) where T : UObject
        {
#if BEEWORD_DH_ONLINE
            long id = AssetsManager.LoadAssetAsync(path, complete);
            RELog.LogAssert(id >= 0, $"LoadAssetAsync {path} 出错");
            return id;
#else
            complete?.Invoke(null);
            return -1;
#endif
        }

        /// <summary>
        /// 异步实例化游戏对象
        /// </summary>
        /// <param name="path"></param>
        /// <param name="complete"></param>
        /// <returns></returns>
        public long InstantiateAsync(string path, Action<GameObject> complete)
        {
#if BEEWORD_DH_ONLINE
            long id = AssetsManager.InstantiateAsync(path, complete);
            RELog.LogAssert(id >= 0, $"InstantiateAsync {path} 出错");
            return id;
#else
            complete?.Invoke(null);
            return -1;
#endif
        }

        /// <summary>
        /// 异步实例化游戏对象
        /// </summary>
        /// <param name="path"></param>
        /// <param name="parent"></param>
        /// <param name="worldStay"></param>
        /// <param name="complete"></param>
        /// <returns></returns>
        public long InstantiateAsync(string path, Transform parent, bool worldStay, Action<GameObject> complete)
        {
#if BEEWORD_DH_ONLINE
            long id = AssetsManager.InstantiateAsyncWithParent(path, parent, worldStay, complete);
            RELog.LogAssert(id >= 0, $"InstantiateAsyncWithParent {path} 出错");
            return id;
#else
            complete?.Invoke(null);
            return -1;
#endif
        }

        /// <summary>
        /// 异步实例化游戏对象
        /// </summary>
        /// <param name="path"></param>
        /// <param name="position"></param>
        /// <param name="rotation"></param>
        /// <param name="parent"></param>
        /// <param name="complete"></param>
        /// <returns></returns>
        public long InstantiateAsync(string path, Vector3 position, Quaternion rotation, Transform parent, Action<GameObject> complete)
        {
#if BEEWORD_DH_ONLINE
            long id = AssetsManager.InstantiateAsyncWithParams(path, position, rotation, parent, complete);
            RELog.LogAssert(id >= 0, $"InstantiateAsyncWithParent {path} 出错");
            return id;
#else
            complete?.Invoke(null);
            return -1;
#endif
        }

        /// <summary>
        /// 释放资源对象
        /// 并不是释放实例化对象
        /// </summary>
        /// <param name="obj"></param>
        public void Release(UObject obj)
        {
#if BEEWORD_DH_ONLINE
            try
            {
                AssetsManager.Release(obj);
            }
            catch (Exception e)
            {
                DHLog.Error($"Release exception: {e.Message}\n{e.StackTrace}");
            }
#endif
        }

        /// <summary>
        /// 释放实例化对象
        /// </summary>
        /// <param name="gameObject"></param>
        public void ReleaseInstance(GameObject gameObject)
        {
#if BEEWORD_DH_ONLINE
            try
            {
                AssetsManager.ReleaseInstance(gameObject);
            }
            catch (Exception e)
            {
                DHLog.Error($"ReleaseInstance exception: {e.Message}\n{e.StackTrace}");
            }
#else
            UObject.Destroy(gameObject);
#endif
        }

        /// <summary>
        /// 同步加载图片
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public Sprite LoadSpriteSync(string path)
        {
#if BEEWORD_DH_ONLINE
            return AssetsManager.LoadSpriteSync(path);
#else
            return Resources.Load<Sprite>(path);
#endif
        }

        /// <summary>
        /// 异步加载图片
        /// </summary>
        /// <param name="path"></param>
        /// <param name="complete"></param>
        /// <returns></returns>
        public long LoadSpriteAsync(string path, Action<Sprite> complete)
        {
#if BEEWORD_DH_ONLINE
            long id = AssetsManager.LoadSpriteAsync(path, complete);
            RELog.LogAssert(id >= 0, $"LoadSpriteAsync {path} 出错");
            return id;
#else
            complete?.Invoke(null);
            return -1;
#endif
        }

        public bool CheckAssetsValidStrict(string key)
        {
#if BEEWORD_DH_ONLINE
            return AssetsManager.CheckAssetsValidStrict(key);
#else
            return false;
#endif
        }

        public bool CheckAssetsValid(string key)
        {
#if BEEWORD_DH_ONLINE
            return AssetsManager.CheckAssetsValid(key);
#else
            return false;
#endif
        }
    }
}