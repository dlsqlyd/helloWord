using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using DH.Asset;
using DHFramework;
using SP.Base;
using UObject = UnityEngine.Object;

namespace SP.Framework
{
    public partial class ResourceManager : IManager
    {
        public void Init(Action callback)
        {
            AssetsManager.Instance.Init(callback);
        }

        /// <summary>
        /// 取消资源加载，需要传入加载时生成的HandlerID
        /// </summary>
        /// <param name="handle">加载时返回的HandlerID</param>
        public void CancelLoad(long handle)
        {
            AssetsManager.CancelLoad(handle);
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
            AssetsManager.UpdateLocationData(callback);
        }

        /// <summary>
        /// 同步加载资源
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public async UniTask<UObject> LoadAssetSync(string path)
        {
            return await AssetsManager.LoadAssetSync(path);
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
            return AssetsManager.LoadAssetSync<T>(path);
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
            return AssetsManager.LoadAssetSyncWithoutUniTask(path) as T;
        }
#endif
        /// <summary>
        /// 同步实例化游戏对象
        /// </summary>
        /// <param name="path"></param>
        /// <param name="complete"></param>
        public void InstantiateSyncWithCallback<T>(string path, Action<T> callback)
        {
            AssetsManager.LoadAssetAsyncWithCallback(path, callback);
        }

        /// <summary>
        /// 同步实例化游戏对象
        /// </summary>
        /// <param name="path"></param>
        /// <param name="complete"></param>
        public GameObject InstantiateSync(string path)
        {
            return AssetsManager.InstantiateSync(path);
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
            return AssetsManager.InstantiateWithParentSync(path, parent, worldStay);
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
            return AssetsManager.InstantiateWithParamsSync(path, position, rotation, parent);
        }

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <param name="path"></param>
        /// <param name="complete"></param>
        /// <returns></returns>
        public long LoadAssetAsync(string path, Action<UObject> complete)
        {
            long id = AssetsManager.LoadAssetAsync(path, complete);
            RELog.LogAssert(id >= 0, $"LoadAssetAsync {path} 出错");
            return id;
        }

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <param name="path"></param>
        /// <param name="complete"></param>
        /// <returns></returns>
        public long LoadAssetAsync<T>(string path, Action<T> complete) where T : UObject
        {
            long id = AssetsManager.LoadAssetAsync(path, complete);
            RELog.LogAssert(id >= 0, $"LoadAssetAsync {path} 出错");
            return id;
        }

        /// <summary>
        /// 异步实例化游戏对象
        /// </summary>
        /// <param name="path"></param>
        /// <param name="complete"></param>
        /// <returns></returns>
        public long InstantiateAsync(string path, Action<GameObject> complete)
        {
            long id = AssetsManager.InstantiateAsync(path, complete);
            RELog.LogAssert(id >= 0, $"InstantiateAsync {path} 出错");
            return id;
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
            long id = AssetsManager.InstantiateAsyncWithParent(path, parent, worldStay, complete);
            RELog.LogAssert(id >= 0, $"InstantiateAsyncWithParent {path} 出错");
            return id;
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
            long id = AssetsManager.InstantiateAsyncWithParams(path, position, rotation, parent, complete);
            RELog.LogAssert(id >= 0, $"InstantiateAsyncWithParent {path} 出错");
            return id;
        }

        /// <summary>
        /// 释放资源对象
        /// 并不是释放实例化对象
        /// </summary>
        /// <param name="obj"></param>
        public void Release(UObject obj)
        {
            try
            {
                AssetsManager.Release(obj);
            }
            catch (Exception e)
            {
                DHLog.Error($"Release exception: {e.Message}\n{e.StackTrace}");
            }
        }

        /// <summary>
        /// 释放实例化对象
        /// </summary>
        /// <param name="gameObject"></param>
        public void ReleaseInstance(GameObject gameObject)
        {
            try
            {
                AssetsManager.ReleaseInstance(gameObject);
            }
            catch (Exception e)
            {
                DHLog.Error($"ReleaseInstance exception: {e.Message}\n{e.StackTrace}");
            }
        }

        /// <summary>
        /// 同步加载图片
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public Sprite LoadSpriteSync(string path)
        {
            return AssetsManager.LoadSpriteSync(path);
        }

        /// <summary>
        /// 异步加载图片
        /// </summary>
        /// <param name="path"></param>
        /// <param name="complete"></param>
        /// <returns></returns>
        public long LoadSpriteAsync(string path, Action<Sprite> complete)
        {
            long id = AssetsManager.LoadSpriteAsync(path, complete);
            RELog.LogAssert(id >= 0, $"LoadSpriteAsync {path} 出错");
            return id;
        }

        public bool CheckAssetsValidStrict(string key)
        {
            return AssetsManager.CheckAssetsValidStrict(key);
        }

        public bool CheckAssetsValid(string key)
        {
            return AssetsManager.CheckAssetsValid(key);
        }
    }
}