using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using DH.Asset;
using UnityEngine;

namespace DH.Launch
{
    public partial class StartupEntry : IStartGameDll
    {
        public float MaxStartupProcess => 1f;

        private GameObject startupInSceneObj;
        public async UniTask<GameObject> LoadStartupUIRoot(string assetPath, Transform canvasRootTrans)
        {
            if (StartupMainDlg.Instance != null)
            {
                startupInSceneObj = StartupMainDlg.Instance.gameObject;
                return startupInSceneObj;
            }
            
            return await AssetsManager.InstantiateWithParentAsync(assetPath, CanvasRootTrans, false);
        }

        public void ReleaseStartupUIRoot(GameObject startupUIRoot)
        {
            if (startupInSceneObj != null)
            {
                Destroy(startupInSceneObj);
                return;
            }
            
            AssetsManager.Release(startupUIRoot);
        }

        public void RunMain(string startDllName, string startTypeName, string startMethodName)
        {
#if UNITY_WEBGL || WECHAT_MINI
                //WebGLStartGame?.Invoke();
                //WebGLStartGame = null;
                //TODO
#else
            System.Reflection.Assembly gameDll = AppDomain.CurrentDomain.GetAssemblies()
                .First(assembly => assembly.GetName().Name == StartupConfig.StartDllName);

            var appType = gameDll.GetType(StartupConfig.StartTypeName);
            if (appType == null)
            {
                Debug.LogError($"[GameRoot::RunDll] {StartupConfig.StartTypeName} is null");
                return;
            }


            var mainMethod = appType.GetMethod(StartupConfig.StartMethodName);
            if (mainMethod == null)
            {
                Debug.LogError($"[GameRoot::RunDll] {StartupConfig.StartMethodName} is null");
                return;
            }

            mainMethod.Invoke(null, null);
#endif
        }

        public async UniTask RunMainAsync(string startDllName, string startTypeName, string startMethodName)
        {
#if UNITY_WEBGL || WECHAT_MINI
                //WebGLStartGame?.Invoke();
                //WebGLStartGame = null;
                //TODO
#else
            System.Reflection.Assembly gameDll = AppDomain.CurrentDomain.GetAssemblies()
                .First(assembly => assembly.GetName().Name == StartupConfig.StartDllName);

            var appType = gameDll.GetType(StartupConfig.StartTypeName);
            if (appType == null)
            {
                Debug.LogError($"[GameRoot::RunDll] {StartupConfig.StartTypeName} is null");
                return;
            }


            var mainMethod = appType.GetMethod(StartupConfig.StartMethodName);
            if (mainMethod == null)
            {
                Debug.LogError($"[GameRoot::RunDll] {StartupConfig.StartMethodName} is null");
                return;
            }

            await (UniTask)mainMethod.Invoke(null, null);
#endif
        }

        public void RunPreLoad()
        {
            
        }
    }
}