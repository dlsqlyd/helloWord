using System;
using Cysharp.Threading.Tasks;
using DHFramework;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace DH.Asset
{
    public partial class AssetsManager
    {
        
        private static async UniTaskVoid LoadAssetAsyncWrap(string path, Action<UnityEngine.Object> callback)
        {
            var obj = await LoadAssetAsync(path);
            callback?.Invoke(obj);
        }

        public static async UniTask<UnityEngine.Object> LoadAssetAsync(string path)
        {
            try
            {
                var handle = Addressables.LoadAssetAsync<UnityEngine.Object>(path);
                await handle.Task;
                return handle.Result;
            }
            catch (Exception e)
            {
                DHLog.Error(e.ToString());
                return null;
            }
        }
        
        private static async UniTaskVoid LoadAssetAsyncWrap<T>(string path, Action<T> callback)
        {
            T obj = await LoadAssetAsync<T>(path);
            callback?.Invoke(obj);
        }

        public static async UniTask<T> LoadAssetAsync<T>(string path)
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
        
        private static async UniTaskVoid InstantiateAsyncWrap(string path, Action<GameObject> callback)
        {
            var obj = await InstantiateAsync(path);
            callback?.Invoke(obj);
        }
        
        public static async UniTask<GameObject> InstantiateAsync(string path)
        {
            try
            {
                var handle = Addressables.InstantiateAsync(path);
                await handle.Task;
                return handle.Result;
            }
            catch (Exception e)
            {
                DHLog.Error(e.ToString());
                return null;
            }
        }
        
        private static async UniTaskVoid InstantiateWithParentAsyncWrap(string path, Transform parent,
            bool worldStay,  Action<GameObject> callback)
        {
            var obj = await InstantiateWithParentAsync(path, parent, worldStay);
            callback?.Invoke(obj);
        }
        
        public static async UniTask<GameObject> InstantiateWithParentAsync(string path,Transform parent,bool worldStay)
        {
            try
            {
                var handle = Addressables.InstantiateAsync(path,parent,worldStay);
                await handle.Task;
                return handle.Result;
            }
            catch (Exception e)
            {
                DHLog.Error(e.ToString());
                return null;
            }
        }
        
        private static async UniTaskVoid InstantiateWithParamsAsyncWrap(string path, Vector3 position,
            Quaternion rotation, Transform parent, Action<GameObject> callback)
        {
            var obj = await InstantiateWithParamsAsync(path, position, rotation, parent);
            callback?.Invoke(obj);
        }
        
        public static async UniTask<GameObject> InstantiateWithParamsAsync(string path, Vector3 position, Quaternion rotation, Transform parent)
        {
            try
            {
                var handle = Addressables.InstantiateAsync(path, position, rotation, parent);
                await handle.Task;
                return handle.Result;
            }
            catch (Exception e)
            {
                DHLog.Error(e.ToString());
                return null;
            }
        }
    }
}