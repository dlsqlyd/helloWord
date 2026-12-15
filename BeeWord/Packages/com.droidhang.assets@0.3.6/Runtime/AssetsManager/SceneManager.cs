using System;
using System.Collections.Generic;
using DH.NativeCore.MonoSingleton;
using DHFramework;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Assertions;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace DH.UIFramework
{
    public class SceneManager : MonoSingleton<SceneManager>
    {
        private class AsyncSceneOpHandle:IReference
        {
            public string AssetPath;
            public AsyncOperationHandle<SceneInstance> AsyncHandle;
            public SceneItem CacheSceneItem;
            public Action<AsyncSceneOpHandle> HandleFunction;
            
            public void Clear()
            {
                AssetPath = "";
                CacheSceneItem = null;
                HandleFunction = null;
            }
        }
        
        public class SceneItem
        {
            public AsyncOperationHandle<SceneInstance> AsyncLoadOp;
            public Action<float> ProgressFunc;
            public SceneInstance LoadedScene;
            public LoadSceneMode LoadMode;
            public bool Loading;
            public bool UnLoading;
            public List<Action<bool>> PendingFuncs = new List<Action<bool>>();
        }
        
        private Dictionary<string, SceneItem> scenePathReference = new Dictionary<string, SceneItem>();
        private float updateInternal = 0.02f;
        private float lastUpdateTime;

        /// <summary>
        /// 加载场景
        /// </summary>
        /// <param name="assetPath">场景的 adderssable 地址</param>
        /// <param name="loadMode">场景的加载模式</param>
        /// <param name="function">场景加载完成后的回调</param>
        /// <param name="progressFunction">场景加载过程中进度的回调</param>
        /// <param name="bAsync">场景是否需要同步加载</param>
        public void LoadScene(string assetPath, LoadSceneMode loadMode, Action<bool> function, Action<float> progressFunction, bool bAsync = true)
        {
            if (scenePathReference.TryGetValue(assetPath,out var tmpItem))
            {
                if (tmpItem.UnLoading)
                {
                    Debug.LogError($"try to load a scene({assetPath}) that is unloading");
                    return;
                }
                
                if (tmpItem.Loading)
                {
                    tmpItem.PendingFuncs.Add(function);
                    return;
                }
                
                function?.Invoke(true);
                return;
            }

            // mark prefab item loading flag
            tmpItem = new SceneItem()
            {
                Loading = true,
                LoadMode = loadMode,
            };
            
            // pending current callback
            tmpItem.PendingFuncs.Add(function);
            
            scenePathReference.Add(assetPath,tmpItem);
            var sceneHandle = Addressables.LoadSceneAsync(assetPath, loadMode);
            tmpItem.ProgressFunc = progressFunction;
            tmpItem.AsyncLoadOp = sceneHandle;
            
            sceneHandle.Completed += handle =>
            {
                AddCompleteHandle(assetPath, handle, tmpItem, LoadSceneCompleteHandle);
            };

            if (!bAsync)
            {
                sceneHandle.WaitForCompletion();
            }
        }

        /// <summary>
        /// 卸载场景
        /// </summary>
        /// <param name="assetPath">场景的 adderssable 地址</param>
        /// <param name="function">场景卸载完成后的回调</param>
        public void UnloadScene(string assetPath, Action<bool> function)
        {
            if (scenePathReference.TryGetValue(assetPath,out var tmpItem))
            {
                if (tmpItem.Loading)
                {
                    Debug.LogError($"try to unload a scene({assetPath}) that is loading");
                    return;
                }
                
                if (tmpItem.UnLoading)
                {
                    tmpItem.PendingFuncs.Add(function);
                    return;
                }
                
                tmpItem.UnLoading = true;
                // pending current callback
                tmpItem.PendingFuncs.Add(function);
                if (tmpItem.LoadMode == LoadSceneMode.Single)
                {
                    AddCompleteHandle(assetPath, new AsyncOperationHandle<SceneInstance>(), tmpItem, UnloadSceneCompleteHandle);
                }
                else
                {
                    Addressables.UnloadSceneAsync(tmpItem.LoadedScene).Completed += handle =>
                    {
                        AddCompleteHandle(assetPath, handle, tmpItem, UnloadSceneCompleteHandle);
                    };
                }
            }
            else
            {
                Debug.LogError($"Try to unload a scene({assetPath}) that is not loaded");
            }
        }
        
        /// <summary>
        /// 获取场景的对象
        /// </summary>
        /// <param name="address">场景的 adderssable 地址</param>
        /// <returns>Scene 对象</returns>
        public Scene GetSceneInstance(string address)
        {
            if (scenePathReference.TryGetValue(address,out var tmpItem))
            {
                if (tmpItem.Loading)
                {
                    return new Scene();
                }
                
                bool isValid = tmpItem.LoadedScene.Scene.IsValid();
                Assert.IsTrue(isValid, "[SceneManager]GetSceneInstance scene is not valid!");
                return tmpItem.LoadedScene.Scene;
            }

            return new Scene();
        }
        
        private readonly Queue<AsyncSceneOpHandle> asyncOpHandleList = new Queue<AsyncSceneOpHandle>();
        
        private void AddCompleteHandle(string assetPath, AsyncOperationHandle<SceneInstance> handle, SceneItem item, Action<AsyncSceneOpHandle> handleFunction)
        {
            var loadedItem = ReferencePool.Acquire<AsyncSceneOpHandle>();
            loadedItem.AssetPath = assetPath;
            loadedItem.AsyncHandle = handle;
            loadedItem.CacheSceneItem = item;
            loadedItem.HandleFunction = handleFunction;
            asyncOpHandleList.Enqueue(loadedItem);
        }

        private void LoadSceneCompleteHandle(AsyncSceneOpHandle asyncOpHandle)
        {
            var tmpItem = asyncOpHandle.CacheSceneItem;
            var handle = asyncOpHandle.AsyncHandle;
            var assetPath = asyncOpHandle.AssetPath;

            // reset loading flag
            tmpItem.Loading = false;
            tmpItem.ProgressFunc = null;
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

            for (int i = tmpItem.PendingFuncs.Count - 1; i >= 0; --i)
            {
                var func = tmpItem.PendingFuncs[i];
                func?.Invoke(succeeded);

                tmpItem.PendingFuncs.RemoveAt(i);
            }
        }

        private void UnloadSceneCompleteHandle(AsyncSceneOpHandle asyncOpHandle)
        {
            var tmpItem = asyncOpHandle.CacheSceneItem;
            var handle = asyncOpHandle.AsyncHandle;
            var assetPath = asyncOpHandle.AssetPath;
            var unloadSuccess = !handle.IsValid() || handle.Status == AsyncOperationStatus.Succeeded;

            for (int i = tmpItem.PendingFuncs.Count - 1; i >= 0; --i)
            {
                var func = tmpItem.PendingFuncs[i];
                func?.Invoke(unloadSuccess);

                tmpItem.PendingFuncs.RemoveAt(i);
            }
                    
            if (unloadSuccess)
            {
                scenePathReference.Remove(assetPath);
            }
        }

        public void LateUpdate()
        {
            while (asyncOpHandleList.Count > 0)
            {
                var handleItem = asyncOpHandleList.Dequeue();

                if (handleItem.CacheSceneItem != null)
                {
                    handleItem.HandleFunction?.Invoke(handleItem);
                }
                
                ReferencePool.Release(handleItem);
            }
            
            if (scenePathReference.Count > 0 && Time.unscaledTime - lastUpdateTime > updateInternal)
            {
                foreach (var sceneItemPair in scenePathReference)
                {
                    var item = sceneItemPair.Value;
                    if (item.Loading && item.ProgressFunc != null && item.AsyncLoadOp.IsValid())
                    {
                        item.ProgressFunc?.Invoke(item.AsyncLoadOp.PercentComplete);
                    }
                }
                
                lastUpdateTime = Time.unscaledTime;
            }
        }
    }
}
