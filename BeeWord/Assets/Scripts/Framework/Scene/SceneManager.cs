using System;
using System.Collections.Generic;
using DHFramework;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using SP.Base;
using Cysharp.Threading.Tasks;

namespace SP.Framework
{
    public class SceneManager : IManager, ILateUpdateable
    {
        private class AsyncSceneOpHandle : IReference
        {
            public string assetPath;
            public AsyncOperationHandle<SceneInstance> asyncHandle;
            public SceneItem sceneItem;
            public Action<AsyncSceneOpHandle> handleFunction;

            public void Clear()
            {
                assetPath = "";
                sceneItem = null;
                handleFunction = null;
            }
        }

        public class SceneItem
        {
            public AsyncOperationHandle<SceneInstance> asyncLoadOp;
            public Action<float> progressFunc;
            public SceneInstance LoadedScene;
            public bool loading;
            public bool unLoading;
            public List<Action<bool>> pendingFuncs = new List<Action<bool>>();
        }

        public const string emptyScene = "empty_scene.unity";

        private Dictionary<string, SceneItem> scenePathReference = new Dictionary<string, SceneItem>();
        private float updateInternal = 0.02f;
        private float lastUpdateTime;
        private string curScenePath;

        public BaseScene CurrentScene { get; private set; }

        public bool IsInScene(string scenePath)
        {
            return scenePath == curScenePath;
        }

        public void ChangeScene<T>(string scenePath, Action<T> onComplete, Action<float> onProgress = null, Action onFail = null) where T : BaseScene
        {
            curScenePath = scenePath;
            if (CurrentScene)
            {
                CurrentScene.ReleaseRes();
                scenePathReference.Remove(CurrentScene.scenePath);
            }
            LoadEmptyScene(() =>
            {
                LoadScene(scenePath, LoadSceneMode.Single, (loadSucc) =>
                {
                    if (loadSucc)
                    {
                        var t = GameObject.FindObjectOfType<T>();
                        if (t != null)
                        {
                            t.scenePath = scenePath;
                            CurrentScene = t;
                            t.Init();
                        }
                        else
                            RELog.LogError($"{scenePath} 缺失BaseScene组件. 请立即通知客户端同事");
                        onComplete?.Invoke(t);
                        RELog.Log($"load {scenePath} success");
                    }
                    else
                    {
                        onFail?.Invoke();
                        RELog.LogError($"SceneManager LoadScene {scenePath} 出错");
                    }
                }, onProgress);
            }, onFail);
        }

        public void LoadScene(string assetPath, LoadSceneMode loadMode, Action<bool> function, Action<float> progressFunction, bool bAsync = true)
        {
            if (scenePathReference.TryGetValue(assetPath, out var tmpItem))
            {
                if (tmpItem.unLoading)
                {
                    RELog.LogError($"try to load a scene({assetPath}) that is unloading");
                    return;
                }

                if (tmpItem.loading)
                {
                    tmpItem.pendingFuncs.Add(function);
                    return;
                }

                function?.Invoke(true);
                return;
            }

            // mark prefab item loading flag
            tmpItem = new SceneItem()
            {
                loading = true,
            };

            // pending current callback
            tmpItem.pendingFuncs.Add(function);

            scenePathReference.Add(assetPath, tmpItem);
            var sceneHandle = Addressables.LoadSceneAsync(assetPath, loadMode);
            tmpItem.progressFunc = progressFunction;
            tmpItem.asyncLoadOp = sceneHandle;

            sceneHandle.Completed += handle =>
            {
                AddCompleteHandle(assetPath, handle, tmpItem, LoadSceneCompleteHandle);
            };

            if (!bAsync)
            {
                sceneHandle.WaitForCompletion();
            }
        }

        public void UnloadScene(string assetPath, Action<bool> function)
        {
            if (scenePathReference.TryGetValue(assetPath, out var tmpItem))
            {
                if (tmpItem.loading)
                {
                    RELog.LogError($"try to unload a scene({assetPath}) that is loading");
                    return;
                }

                if (tmpItem.unLoading)
                {
                    tmpItem.pendingFuncs.Add(function);
                    return;
                }

                Addressables.UnloadSceneAsync(tmpItem.LoadedScene).Completed += handle =>
                {
                    AddCompleteHandle(assetPath, handle, tmpItem, UnloadSceneCompleteHandle);
                };
            }
            else
            {
                RELog.LogError("Try to unload a scene that is not loaded");
            }
        }

        private readonly Queue<AsyncSceneOpHandle> asyncOpHandleList = new Queue<AsyncSceneOpHandle>();

        private void AddCompleteHandle(string assetPath, AsyncOperationHandle<SceneInstance> handle, SceneItem item, Action<AsyncSceneOpHandle> handleFunction)
        {
            var loadedItem = ReferencePool.Acquire<AsyncSceneOpHandle>();
            loadedItem.assetPath = assetPath;
            loadedItem.asyncHandle = handle;
            loadedItem.sceneItem = item;
            loadedItem.handleFunction = handleFunction;
            asyncOpHandleList.Enqueue(loadedItem);
        }

        private void LoadSceneCompleteHandle(AsyncSceneOpHandle asyncOpHandle)
        {
            var tmpItem = asyncOpHandle.sceneItem;
            var handle = asyncOpHandle.asyncHandle;
            var assetPath = asyncOpHandle.assetPath;

            // reset loading flag
            tmpItem.loading = false;
            tmpItem.progressFunc = null;
            bool succeeded = handle.IsValid() && handle.Status == AsyncOperationStatus.Succeeded;

            if (succeeded)
            {
                // save scene instance
                tmpItem.LoadedScene = handle.Result;
            }
            else
            {
                scenePathReference.Remove(assetPath); //没有加载成功就不缓存到字典里
            }

            // invoke all callbacks
            foreach (var func in tmpItem.pendingFuncs)
            {
                func?.Invoke(succeeded);
            }

            tmpItem.pendingFuncs.Clear();
        }

        private void UnloadSceneCompleteHandle(AsyncSceneOpHandle asyncOpHandle)
        {
            var tmpItem = asyncOpHandle.sceneItem;
            var handle = asyncOpHandle.asyncHandle;
            var assetPath = asyncOpHandle.assetPath;

            // invoke all callbacks
            foreach (var func in tmpItem.pendingFuncs)
            {
                func?.Invoke(handle.Status == AsyncOperationStatus.Succeeded);
            }

            tmpItem.pendingFuncs.Clear();

            if (!handle.IsValid() || handle.Status == AsyncOperationStatus.Succeeded)
            {
                scenePathReference.Remove(assetPath);
            }
        }

        public void LoadEmptyScene(Action onSuccess, Action onFail)
        {
            LoadScene(emptyScene, LoadSceneMode.Single, (loadEmptySucc) =>
            {
                if (loadEmptySucc)
                {
                    RELog.Log("load empty_scene success");
#if !UNITY_WEBGL && !WECHAT_MINI
                    Resources.UnloadUnusedAssets();
                    GC.Collect();
#endif
                    onSuccess?.Invoke();
                    RELog.Log("GC.Collect()");
                }
                else
                {
                    RELog.LogError("SceneManager LoadScene empty_scene出错");
                    onFail?.Invoke();
                }
            }, null);
        }

        async UniTask ILateUpdateable.LateUpdate()
        {
            while (asyncOpHandleList.Count > 0)
            {
                var handleItem = asyncOpHandleList.Dequeue();

                if (handleItem.sceneItem != null)
                {
                    handleItem.handleFunction?.Invoke(handleItem);
                }

                ReferencePool.Release(handleItem);
            }

            if (scenePathReference.Count > 0 && Time.unscaledTime - lastUpdateTime > updateInternal)
            {
                foreach (var sceneItemPair in scenePathReference)
                {
                    var item = sceneItemPair.Value;
                    if (item.loading && item.progressFunc != null && item.asyncLoadOp.IsValid())
                    {
                        item.progressFunc?.Invoke(item.asyncLoadOp.PercentComplete);
                    }
                }

                lastUpdateTime = Time.unscaledTime;
            }
        }
    }
}