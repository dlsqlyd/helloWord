using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Cysharp.Threading.Tasks;
using DH.NativeCore.MonoSingleton;
using DHFramework;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.U2D;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;
using DH.Foundations.FileSystem;
using UnityEngine.Networking;
#if UNITY_EDITOR
using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("DH.AssetsTool.Editor")]
#endif

namespace DH.Asset
{
    public partial class AssetsManager : MonoSingleton<AssetsManager>
    {
        public interface IAsyncLoadCache : IReference
        {
            Object Complete();
        }
        
        /// <summary>
        /// 缓存异步加载接口返回的AsyncOperationHandle<T>对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        private class AsyncLoadHandleCache<T>:IAsyncLoadCache where T:Object
        {
            public AsyncOperationHandle<T> AsyncLoadHandle;
            public Action<AsyncOperationHandle<T>> CompleteAction;
            
            public void Clear()
            {
                AsyncLoadHandle = new AsyncOperationHandle<T>();
                CompleteAction = null;
            }

            public Object Complete()
            {
                AsyncLoadHandle.Completed -= CompleteAction;
                AsyncLoadHandle.WaitForCompletion();
                return AsyncLoadHandle.Result;
            }
        }
        
        public interface IAsyncResultType : IReference
        {
            Type GetObjectType();
            void HandleAsyncOp();
            void RemoveAsyncOp(long handId);
        }
        
        /// <summary>
        /// 异步回调完成时缓存结果，等待LateUpdate统一处理结果
        /// </summary>
        /// <typeparam name="T"></typeparam>
        private class AsyncResultCollection<T> : IAsyncResultType where T : Object
        {
            private readonly List<AsyncObjectResultHandle<T>> asyncResultHandleList = new List<AsyncObjectResultHandle<T>>();

            public void AddToList(AsyncObjectResultHandle<T> handle)
            {
                asyncResultHandleList.Add(handle);
            }

            public void HandleAsyncOp()
            {
                for(int i = asyncResultHandleList.Count - 1; i >= 0; --i)
                {
                    var handleItem = asyncResultHandleList[i];
                    asyncResultHandleList.RemoveAt(i);

                    try
                    {
                        if (!handleItem.HasReleased)
                        {
                            handleItem.HandleFunc?.Invoke(handleItem);
                        }
                    }
                    catch (UnityException e)
                    {
                        DHLog.Error($"[AssetsManager] {e.Message}\n{e.StackTrace}");
                    }
                    
                    ReferencePool.Release(handleItem);
                }
            }

            public void RemoveAsyncOp(long handId)
            {
                for(int i = asyncResultHandleList.Count - 1; i >= 0; --i)
                {
                    var handleItem = asyncResultHandleList[i];
                    if (handleItem.HandlerId == handId)
                    {
                        handleItem.HasReleased = true;
                        break;
                    }
                }
            }

            public Type GetObjectType()
            {
                return typeof(T);
            }
            
            public void Clear()
            {
                asyncResultHandleList.Clear();
            }
        }
        
        private class AsyncObjectResultHandle<T> : IReference where T : Object
        {
            public long HandlerId;
            public T Result;
            public Action<T> CompleteFunc;
            public Action<AsyncObjectResultHandle<T>> HandleFunc;
            public bool HasReleased = false;

            public void Clear()
            {
                HandlerId = 0;
                Result = null;
                CompleteFunc = null;
                HandleFunc = null;
                HasReleased = false;
            }
        }

        public const string CatalogLocation = "catalog.json";
        public const string CatalogBinaryLocation = "customCatalog.bytes";

        public static bool InternalUseAssetBundle = true;
        public static bool UseAssetBundle => InternalUseAssetBundle;

        private const long InvalidHandleId = -1;

        private static readonly HashSet<long> LoadingAssetHandle = new HashSet<long>();
        private static readonly Dictionary<long, IAsyncLoadCache> LoadingHandleDic = new Dictionary<long, IAsyncLoadCache>();
        private static long LoadingHandlerId = 0;
        
        private bool addressableReady;
        private bool resourceReady;
        private Action initFinishCallback;

        private static long AddLoadingHandle()
        {
            var handle = LoadingHandlerId;
            LoadingAssetHandle.Add(LoadingHandlerId);
            LoadingHandlerId++;
            return handle;
        }

        private static void RemoveLoadingHandle(long handleId)
        {
            if (LoadingAssetHandle.Contains(handleId))
            {
                LoadingAssetHandle.Remove(handleId);
            }

            RemoveAsyncHandler(handleId);
        }

        private static void CacheAsyncHandler<T>(long handleId, AsyncOperationHandle<T> handler, Action<AsyncOperationHandle<T>> completeAction) where T : Object
        {
            if (!LoadingHandleDic.ContainsKey(handleId))
            {
                var cacheItem = ReferencePool.Acquire<AsyncLoadHandleCache<T>>();
                cacheItem.AsyncLoadHandle = handler;
                cacheItem.CompleteAction = completeAction;
                
                LoadingHandleDic.Add(handleId, cacheItem);
            }
        }

        private static void RemoveAsyncHandler(long handleId)
        {
            if (LoadingHandleDic.TryGetValue(handleId, out var handler))
            {
                LoadingHandleDic.Remove(handleId);
                ReferencePool.Release(handler);
            }
        }

        /// <summary>
        /// 取消资源加载，需要传入加载时生成的HandlerID
        /// </summary>
        /// <param name="handle">加载时返回的HandlerID</param>
        public static void CancelLoad(long handle)
        {
            if (!LoadingAssetHandle.Contains(handle))
            {
                Debug.LogWarning($"Try to cancel a non exist handle {handle}");
                return;
            }

            RemoveLoadingHandle(handle);
        }

        /// <summary>
        /// 更新Addressable Catalog文件，
        /// 需要在热更新完成后刷新Catalog文件
        /// 需要在启动游戏时调用（如果在初始化流程）
        /// 防止新增或者删除资源后依赖错误，导致资源加载失败
        /// </summary>
        /// <param name="callback"></param>
        public static void UpdateLocationData(Action callback)
        {
            if (UseAssetBundle)
            {
                var catalogInternalId = Path.Combine(DHAssetsConfig.RuntimeDataPath, CatalogLocation);
                var catalogPath = DHAssetBundlePath.GetAssetPath(catalogInternalId, out var offset);
                var catalogBinaryInternalId = Path.Combine(DHAssetsConfig.RuntimeDataPath, CatalogBinaryLocation);
                var catalogBinaryPath = DHAssetBundlePath.GetAssetPath(catalogBinaryInternalId, out offset);
                
                DHLog.Debug($"检查到热更后的Catalog文件:{catalogPath}");
                Addressables.ClearResourceLocators(); 
                Addressables.LoadContentCatalogAsync(catalogPath).Completed += (result) =>
                {
#if UNITY_WEBGL
                    LoadWebGLCatalog(catalogBinaryPath, callback).Forget();
                    //callback?.Invoke();
#else
                    ResourceLocationMap locationMap;
                    var sw = Stopwatch.StartNew();
                    using (var stream = CreateStream(catalogBinaryPath))
                    {
                        using (var writer = new BinaryReader(stream))
                        {
                            locationMap = CustomCatalogSerializer.CustomDeserializeStream(writer);
                        }
                    }
                    sw.Stop();
                    DHLog.Debug($"Read file used time {sw.ElapsedMilliseconds} ms");
                    Addressables.AddResourceLocator(locationMap);
                    callback?.Invoke();
#endif
                };
            }
            else
            {
                callback?.Invoke();
            }
        }

        private static async UniTaskVoid LoadWebGLCatalog(string path, Action callback)
        {
            var webRequest = UnityWebRequest.Get(path);
            var op = await webRequest.SendWebRequest();
            var bytesData = op.downloadHandler.data;        
            ResourceLocationMap locationMap;
            var sw = Stopwatch.StartNew();
            using (var stream = new MemoryStream(bytesData))
            {
                using (var writer = new BinaryReader(stream))
                {
                    locationMap = CustomCatalogSerializer.CustomDeserializeStream(writer);
                }
            }
            sw.Stop();
            DHLog.Debug($"Read file used time {sw.ElapsedMilliseconds} ms");
            Addressables.AddResourceLocator(locationMap);
            callback?.Invoke();
        }

        private static Stream CreateStream(string dataPath)
        {
            bool isReadOnly = dataPath.StartsWith(Application.streamingAssetsPath);
            bool isAndroidRuntime = Application.platform == RuntimePlatform.Android &&
                                    !Application.isEditor;
            if (isReadOnly && isAndroidRuntime)
            {
                DHLog.Debug("current use android streaming assets file stream");
                return new AndroidFileStream(dataPath, FileSystemAccess.Read, false);
            }
            
            return File.OpenRead(dataPath);
        }

        /// <summary>
        /// 检查资源是否在AssetBundle中
        /// 严格模式，在检查Catalog以后，还会继续检查AssetBundle是否存在
        /// </summary>
        /// <param name="key">资源地址</param>
        /// <returns></returns>
        public static bool CheckAssetsValidStrict(string key)
        {

            var locators = Addressables.ResourceLocators;
            var resourceManager = Addressables.ResourceManager;
            foreach (var item in locators)
            {
                if (item.Locate(key, typeof(Object), out var locations))
                {
                    foreach (var location in locations)
                    {
                        var path = resourceManager.TransformInternalId(location);
                        path = DHAssetBundlePath.GetAssetPath(path,out var offset);
                        if (!File.Exists(path))
                        {
                            return false;
                        }
                    }
                    return true;
                }
            }

            return false;
        }
        
        /// <summary>
        /// 检查资源是否在AssetBundle中
        /// 普通模式，只会检查Catalog是否能找到该资源,不会检查文件是否存在
        /// </summary>
        /// <param name="key">资源地址</param>
        /// <returns></returns>
        public static bool CheckAssetsValid(string key)
        {
            var locators = Addressables.ResourceLocators;
            foreach (var item in locators)
            {
                if (item.Locate(key, typeof(Object), out var locations))
                {
                    return true;
                }
            }

            return false;
        }

#region 异步加载接口

        /// <summary>
        /// 异步加载资源同时返回当前资源加载Handle的ID，用于取消资源加载行为
        /// -1的handleId表示加载发生异常
        /// </summary>
        /// <param name="path">资源地址</param>
        /// <param name="complete">加载完成回调</param>
        /// <returns>handleId</returns>
        public static long LoadAssetAsync(string path, Action<Object> complete)
        {
            var handlerId = InvalidHandleId;
            try
            {
                handlerId = AddLoadingHandle();
                var asyncHandle = Addressables.LoadAssetAsync<Object>(path);
                var completeAction = new Action<AsyncOperationHandle<Object>>((handle) =>
                {
                    Instance.AddObjectResultHandle(handlerId, handle.Result, complete);
                });
                
                CacheAsyncHandler(handlerId, asyncHandle, completeAction);
                asyncHandle.Completed += completeAction;
            }
            catch (Exception e)
            {
                RemoveLoadingHandle(handlerId);
                DHLog.Error(e.ToString());
                complete?.Invoke(null);
            }
            
            return handlerId;
        }

        /// <summary>
        /// 异步加载资源同时返回当前资源加载Handle的ID，用于取消资源加载行为
        /// -1的handleId表示加载发生异常
        /// </summary>
        /// <param name="path">资源地址</param>
        /// <param name="complete">加载完成回调</param>
        /// <returns>handleId</returns>
        public static long LoadAssetAsync<T>(string path, Action<T> complete) where T : Object
        {
            var handlerId = InvalidHandleId;
            try
            {
                handlerId = AddLoadingHandle();
                var asyncHandle = Addressables.LoadAssetAsync<T>(path);
                var completeAction = new Action<AsyncOperationHandle<T>>((handle) =>
                {
                    Instance.AddObjectResultHandle(handlerId, handle.Result, complete);
                });
                
                CacheAsyncHandler(handlerId, asyncHandle, completeAction);
                asyncHandle.Completed += completeAction;
            }
            catch (Exception e)
            {
                RemoveLoadingHandle(handlerId);
                DHLog.Error(e.ToString());
                complete?.Invoke(null);
            }
            
            return handlerId;
        }

        /// <summary>
        /// 实例化对象
        /// 当前为基础版本，后续为增加对象使用监控和内存池等功能
        /// 依赖的资源对象为异步加载方式，实例化为同步模式
        /// -1的handleId表示加载发生异常
        /// </summary>
        /// <param name="path">资源地址</param>
        /// <param name="complete">加载完成回调</param>
        /// <returns>handleId</returns>
        public static long InstantiateAsync(string path, Action<GameObject> complete)
        {
            var handlerId = InvalidHandleId;
            try
            {
                handlerId = AddLoadingHandle();
                var asyncHandle = Addressables.InstantiateAsync(path);
                var completeAction = new Action<AsyncOperationHandle<GameObject>>((handle) =>
                {
                    Instance.AddObjectResultHandle(handlerId, handle.Result, complete);
                });
                
                CacheAsyncHandler(handlerId, asyncHandle, completeAction);
                asyncHandle.Completed += completeAction;
            }
            catch (Exception e)
            {
                RemoveLoadingHandle(handlerId);
                DHLog.Error(e.ToString());
                complete?.Invoke(null);
            }

            return handlerId;
        }

        /// <summary>
        /// 实例化对象
        /// 当前为基础版本，后续为增加对象使用监控和内存池等功能
        /// 依赖的资源对象为异步加载方式，实例化为同步模式
        /// -1的handleId表示加载发生异常
        /// </summary>
        /// <param name="path"></param>
        /// <param name="worldStay">实例化对象时是否保持Prefab的世界坐标不变</param>
        /// <param name="parent">挂载节点</param>
        /// <param name="complete">完成回调</param>
        /// <returns>handleId</returns>
        public static long InstantiateAsyncWithParent(string path,Transform parent,bool worldStay, Action<GameObject> complete)
        {
            var handlerId = InvalidHandleId;
            try
            {
                handlerId = AddLoadingHandle();
                
                var asyncHandle = Addressables.InstantiateAsync(path,parent,worldStay);
                var completeAction = new Action<AsyncOperationHandle<GameObject>>((handle) =>
                {
                    Instance.AddObjectResultHandle(handlerId, handle.Result, complete);
                });
                
                CacheAsyncHandler(handlerId, asyncHandle, completeAction);
                asyncHandle.Completed += completeAction;
            }
            catch (Exception e)
            {
                RemoveLoadingHandle(handlerId);
                DHLog.Error(e.ToString());
                complete?.Invoke(null);
            }

            return handlerId;
        }

        /// <summary>
        /// 实例化对象
        /// 当前为基础版本，后续为增加对象使用监控和内存池等功能
        /// 依赖的资源对象为异步加载方式，实例化为同步模式
        /// -1的handleId表示加载发生异常
        /// </summary>
        /// <param name="path">Prefab地址</param>
        /// <param name="parent">挂载节点</param>
        /// <param name="complete">完成回调</param>
        /// <param name="position">实例化对象位置</param>
        /// <param name="rotation">实例化旋转</param>
        /// <returns>handleId</returns>
        public static long InstantiateAsyncWithParams(string path, Vector3 position, Quaternion rotation, Transform parent, Action<GameObject> complete)
        {
            var handlerId = InvalidHandleId;
            try
            {
                handlerId = AddLoadingHandle();
                var asyncHandle = Addressables.InstantiateAsync(path,position,rotation,parent);
                
                var completeAction = new Action<AsyncOperationHandle<GameObject>>((handle) =>
                {
                    Instance.AddObjectResultHandle(handlerId, handle.Result, complete);
                });
                
                CacheAsyncHandler(handlerId, asyncHandle, completeAction);
                asyncHandle.Completed += completeAction;
            }
            catch (Exception e)
            {
                RemoveLoadingHandle(handlerId);
                DHLog.Error(e.ToString());
                complete?.Invoke(null);
            }

            return handlerId;
        }

#endregion

        public static Object CompleteAsyncLoad(long handleId)
        {
            if (LoadingHandleDic.TryGetValue(handleId, out var cacheHandler))
            {
                Object result = cacheHandler.Complete();

                CancelLoad(handleId);
                Instance.RemoveWaitingInvokeResult(handleId);
                return result;
            }

            return null;
        }

#region 同步接口

        /// <summary>
        /// 同步加载资源，返回通用的Object类型
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static async UniTask<Object> LoadAssetSync(string path)
        {
            return await LoadAssetSyncWrap<Object>(path);
        }

        /// <summary>
        /// 同步加载资源，返回通用的Object类型
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static Object LoadAssetSyncWithoutUniTask(string path)
        {
            try
            {
                var handle = Addressables.LoadAssetAsync<Object>(path);
                handle.WaitForCompletion();
                return handle.Result;
            }
            catch (Exception e)
            {
                DHLog.Error(e.ToString());
                return null;
            }
        }

        /// <summary>
        /// 泛型同步加载资源
        /// </summary>
        /// <param name="path"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T LoadAssetSync<T>(string path)
        {
            T asset = default(T);
            try
            {
                var handle = Addressables.LoadAssetAsync<T>(path);
                handle.WaitForCompletion();
                return handle.Result;
            }
            catch (Exception e)
            {
                DHLog.Error(e.ToString());
                return asset;
            }
        }
        
        /// <summary>
        /// 泛型同步加载资源
        /// </summary>
        /// <param name="path"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static async UniTask<T> LoadAssetSyncWrap<T>(string path)
        {
            try
            {
                var handle = Addressables.LoadAssetAsync<T>(path);
                await handle.Task;
                return handle.Result;
            }
            catch (Exception e)
            {
                DHLog.Error(e.ToString());
                return default(T);
            }
        }
        
        /// <summary>
        /// 泛型同步加载资源
        /// </summary>
        /// <param name="path"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static async UniTaskVoid LoadAssetSyncWrap<T>(string path, Action<T> complete)
        {
            try
            {
                var handle = Addressables.LoadAssetAsync<T>(path);
                await handle.Task;
                complete?.Invoke(handle.Result);
            }
            catch (Exception e)
            {
                DHLog.Error(e.ToString());
            }
        }
        public static void LoadAssetAsyncWithCallback(string path, Action<UnityEngine.Object> callback)
        {
            LoadAssetAsyncWrap(path,callback).Forget();
        }

        public static void LoadAssetAsyncWithCallback<T>(string path, Action<T> callback)
        {
            LoadAssetAsyncWrap(path,callback).Forget();
        }

        /// <summary>
        /// 同步实例化对象
        /// </summary>
        /// <param name="path">Prefab地址</param>
        /// <returns></returns>
        public static GameObject InstantiateSync(string path)
        {
            try
            {
                var handle = Addressables.InstantiateAsync(path);
                handle.WaitForCompletion();
                return handle.Result;
            }
            catch (Exception e)
            {
                DHLog.Error(e.ToString());
                return null;
            }
        }
        
        public static void InstantiateAsyncWithCallback(string path,Action<GameObject> callback)
        {
            InstantiateAsyncWrap(path, callback).Forget();
        }

        /// <summary>
        /// 同步实例化对象
        /// </summary>
        /// <param name="path">Prefab地址</param>
        /// <param name="worldStay">实例化对象时是否保持Prefab的世界坐标不变</param>
        /// <param name="parent">挂载节点</param>
        /// <returns></returns>
        public static GameObject InstantiateWithParentSync(string path,Transform parent,bool worldStay)
        {
            try
            {
                var handle = Addressables.InstantiateAsync(path,parent,worldStay);
                handle.WaitForCompletion();
                return handle.Result;
            }
            catch (Exception e)
            {
                DHLog.Error(e.ToString());
                return null;
            }
        }

        public static void InstantiateWithParentAsyncWithCallback(string path, Transform parent, bool worldStay, Action<GameObject> callback)
        {
            InstantiateWithParentAsyncWrap(path, parent, worldStay, callback).Forget();
        }

        /// <summary>
        /// 同步实例化对象
        /// </summary>
        /// <param name="path">Prefab地址</param>
        /// <param name="parent">挂载节点</param>
        /// <param name="position">实例化对象位置</param>
        /// <param name="rotation">实例化旋转</param>
        /// <returns></returns>
        public static GameObject InstantiateWithParamsSync(string path, Vector3 position, Quaternion rotation, Transform parent)
        {
            try
            {
                var handle = Addressables.InstantiateAsync(path, position, rotation, parent);
                handle.WaitForCompletion();
                return handle.Result;
            }
            catch (Exception e)
            {
                DHLog.Error(e.ToString());
                return null;
            }
        }

        public static void InstantiateWithParamsAsyncWithCallback(string path, Vector3 position,
            Quaternion rotation, Transform parent, Action<GameObject> callback)
        {
            InstantiateWithParamsAsyncWrap(path, position, rotation, parent, callback).Forget();
        }

#endregion

        /// <summary>
        /// 释放资源对象
        /// 并不是释放实例化对象
        /// </summary>
        /// <param name="obj"></param>
        public static void Release(Object obj)
        {
#if UNITY_EDITOR
            // 在Editor下如果是Sprite并且没有打图集的情况下，Release就忽略
            if (obj is Sprite && UnityEditor.EditorSettings.spritePackerMode != SpritePackerMode.AlwaysOnAtlas)
            {
                return;
            }
#endif
            Addressables.Release(obj);
        }

        /// <summary>
        /// 释放实例化对象
        /// </summary>
        /// <param name="gameObject"></param>
        public static void ReleaseInstance(GameObject gameObject)
        {
            Addressables.ReleaseInstance(gameObject);
        }

#region Sprite的加载

        /// <summary>
        /// 同步加载图片
        /// 编辑器模式下未开启图集的情况下将直接加载资源
        /// </summary>
        /// <param name="path">AtlasPath[SpriteName]</param>
        /// <returns></returns>
        public static Sprite LoadSpriteSync(string path)
        {
#if UNITY_EDITOR
            if (!path.Contains("["))
            {
                DHLog.Error($"Invalid sprite path {path}");
                return null;
            }

            var mode = UnityEditor.EditorSettings.spritePackerMode;
            if (mode != SpritePackerMode.AlwaysOnAtlas)
            {
                // 编辑器模式下处理图集未Build的情况
                ExtractKeyAndSubKey(path, out var mainKey, out var subKey);
                var editorHandle = Addressables.LoadAssetAsync<SpriteAtlas>(mainKey);
                editorHandle.WaitForCompletion();
                Sprite result = editorHandle.Result.GetSprite(subKey);
                if (result)
                {
                    return result;
                }

                var packableData = UnityEditor.U2D.SpriteAtlasExtensions.GetPackables(editorHandle.Result);
                foreach (var item in packableData)
                {
                    var type = item.GetType();
                    if (type == typeof(DefaultAsset))
                    {
                        var spritePath = Path.Combine(AssetDatabase.GetAssetPath(item),
                            subKey + ".png");
                        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
                        if (sprite)
                        {
                            return sprite;
                        }
                    }
                    else if (type == typeof(Sprite) && item.name == subKey)
                    {
                        return item as Sprite;
                    }
                }

                return null;
            }
#endif

            try
            {
                var handle = Addressables.LoadAssetAsync<Sprite>(path);
                handle.WaitForCompletion();
                return handle.Result;
            }
            catch (Exception e)
            {
                DHLog.Error(e.ToString());
                return null;
            }
        }
        
        /// <summary>
        /// 异步回调方式加载图片
        /// </summary>
        /// <param name="path">AtlasPath[SpriteName]</param>
        /// <returns></returns>
        public static long LoadSpriteAsync(string path,Action<Sprite> complete)
        {
            var handlerId = InvalidHandleId;
#if UNITY_EDITOR
            if (!path.Contains("["))
            {
                DHLog.Error($"Invalid sprite path {path}");
                complete?.Invoke(null);
                return handlerId;
            }
            var mode = UnityEditor.EditorSettings.spritePackerMode;
            if (mode != SpritePackerMode.AlwaysOnAtlas)
            {
                // 编辑器模式下处理图集未Build的情况
                ExtractKeyAndSubKey(path, out var mainKey, out var subKey);
                handlerId = AddLoadingHandle();
                Addressables.LoadAssetAsync<SpriteAtlas>(mainKey).Completed += (handle) =>
                {
                    // 用于取消了加载行为，不再回调加载结果;同时直接释放已加载的资源
                    if (!LoadingAssetHandle.Contains(handlerId))
                    {
                        Addressables.Release(handle.Result);
                        return;
                    }
                    
                    RemoveLoadingHandle(handlerId);
                    Sprite result = handle.Result.GetSprite(subKey);
                    if (result)
                    {
                        complete?.Invoke(result);
                        return;
                    }

                    var packableData = UnityEditor.U2D.SpriteAtlasExtensions.GetPackables(handle.Result);
                    foreach (var item in packableData)
                    {
                        var type = item.GetType();
                        if (type == typeof(DefaultAsset))
                        {
                            var sprite =
                                AssetDatabase.LoadAssetAtPath<Sprite>(Path.Combine(AssetDatabase.GetAssetPath(item),
                                    subKey + ".png"));
                            if (!sprite)
                            {
                                complete?.Invoke(sprite);
                                return;
                            }
                        }
                        else if (type == typeof(Sprite) && item.name == subKey)
                        {
                            complete?.Invoke(item as Sprite);
                            return;
                        }
                    }

                    complete?.Invoke(null);
                };
                return handlerId;
            }
#endif

            try
            {
                handlerId = AddLoadingHandle();
                
                Addressables.LoadAssetAsync<Sprite>(path).Completed += (handle) =>
                {
                    // 用于取消了加载行为，不再回调加载结果;同时直接释放已加载的资源
                    if (!LoadingAssetHandle.Contains(handlerId))
                    {
                        Addressables.Release(handle.Result);
                        return;
                    }

                    RemoveLoadingHandle(handlerId);
                    complete?.Invoke(handle.Result);
                };
            }
            catch (Exception e)
            {
                RemoveLoadingHandle(handlerId);
                DHLog.Error(e.ToString());
                complete?.Invoke(null);
            }

            return handlerId;
        }
        
        /// <summary>
        /// Extracts main and sub object keys if properly formatted
        /// </summary>
        /// <param name="keyObj">The key as an object.</param>
        /// <param name="mainKey">The key of the main asset.  This will be set to null if a sub key is not found.</param>
        /// <param name="subKey">The key of the sub object.  This will be set to null if not found.</param>
        /// <returns></returns>
        internal static bool ExtractKeyAndSubKey(string keyObj, out string mainKey, out string subKey)
        {
            var key = keyObj;
            if (key != null)
            {
                var i = key.IndexOf('[');
                if (i > 0)
                {
                    var j = key.LastIndexOf(']');
                    if (j > i)
                    {
                        mainKey = key.Substring(0, i);
                        subKey = key.Substring(i + 1, j - (i + 1));
                        return true;
                    }
                }
            }
            mainKey = null;
            subKey = null;
            return false;
        }

#endregion
        
#region 处理异步回调

        /// <summary>
        /// 初始化
        /// </summary>
        public void Init(Action callback)
        {
            if (addressableReady && resourceReady)
            {
                callback?.Invoke();
                return;
            }
            
            initFinishCallback = callback;
            var handle = Addressables.InitializeAsync();
            handle.Completed += operationHandle =>
            {
                UpdateLocationData(() => { addressableReady = true; });
            };

#if !UNITY_WEBGL && !WECHAT_MINI
            UDownload.Setup(DHAssetsConfig.ReadWritePath, DHAssetsConfig.ReadOnlyPath,
                DHAssetsConfig.RuntimeDataPath,
                (result) => { resourceReady = true; });
#else
            resourceReady = true;
#endif
        }

        private readonly Dictionary<Type, IAsyncResultType> asyncResultDic = new Dictionary<Type, IAsyncResultType>();
        private readonly List<IAsyncResultType> pendingAsyncResultList = new List<IAsyncResultType>();

        private void AddObjectResultHandle<T>(long handlerId, T result, Action<T> completeFunc) where T : Object
        {
            var loadedItem = ReferencePool.Acquire<AsyncObjectResultHandle<T>>();
            loadedItem.HandlerId = handlerId;
            loadedItem.Result = result;
            loadedItem.CompleteFunc = completeFunc;
            loadedItem.HandleFunc = LoadObjectHandle;

            IAsyncResultType opHandleObj = null;
    
            bool bFind = false;
            foreach (var tmpOpHandleObj in pendingAsyncResultList)
            {
                if (tmpOpHandleObj is AsyncResultCollection<T> tmpOpHandle)
                {
                    opHandleObj = tmpOpHandle;
                    bFind = true;
                    break;
                }
            }

            if (!bFind)
            {
                opHandleObj = ReferencePool.Acquire<AsyncResultCollection<T>>();
                pendingAsyncResultList.Add(opHandleObj);
            }

            if (opHandleObj is AsyncResultCollection<T> opHandle)
            {
                opHandle.AddToList(loadedItem);
            }
        }

        private void LoadObjectHandle<T>(AsyncObjectResultHandle<T> asyncResultHandle) where T : Object
        {
            var handlerId = asyncResultHandle.HandlerId;
            // 用于取消了加载行为，不再回调加载结果;同时直接释放已加载的资源
            if (!LoadingAssetHandle.Contains(handlerId))
            {
                Addressables.Release(asyncResultHandle.Result);
                return;
            }

            RemoveLoadingHandle(handlerId);
            
            Action<T> complete = asyncResultHandle.CompleteFunc;
            complete?.Invoke(asyncResultHandle.Result);
        }

        /// <summary>
        /// 取消异步变成同步时，如果有正在排队在lateupdate里等待处理的回调，也需要去除掉
        /// </summary>
        /// <param name="handleId"></param>
        public void RemoveWaitingInvokeResult(long handleId)
        {
            if (pendingAsyncResultList.Count > 0)
            {
                foreach (var tmpOpHandleObj in pendingAsyncResultList)
                {
                    tmpOpHandleObj.RemoveAsyncOp(handleId);
                }
            }
            
            if (asyncResultDic.Count > 0)
            {
                foreach (var opHandlePair in asyncResultDic)
                {
                    opHandlePair.Value.RemoveAsyncOp(handleId);
                }
            }
        }

        public void LateUpdate()
        {
            if (pendingAsyncResultList.Count > 0)
            {
                asyncResultDic.Clear();
                
                foreach (var tmpOpHandleObj in pendingAsyncResultList)
                {
                    var typeKey = tmpOpHandleObj.GetObjectType();

                    if (asyncResultDic.ContainsKey(typeKey))
                    {
                        DHLog.Error("Already has key, it's wired");
                    }
                    asyncResultDic.Add(tmpOpHandleObj.GetObjectType(), tmpOpHandleObj);
                }
                
                pendingAsyncResultList.Clear();
            }

            if (asyncResultDic.Count > 0)
            {
                foreach (var opHandlePair in asyncResultDic)
                {
                    opHandlePair.Value.HandleAsyncOp();
                    ReferencePool.Release(opHandlePair.Value);
                }
            
                asyncResultDic.Clear();
            }

            if (initFinishCallback != null)
            {
                if (!addressableReady || !resourceReady)
                {
                    return;
                }

                initFinishCallback();
                initFinishCallback = null;
            }
        }

#endregion
    }
}