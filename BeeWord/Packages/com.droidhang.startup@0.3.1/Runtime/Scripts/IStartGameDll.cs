using Cysharp.Threading.Tasks;
using UnityEngine;

namespace DH.Launch
{
    public interface IStartGameDll
    {
        /// <summary>
        /// 用于控制通用启动流程，在启动屏进度条的最大进度，取值为[0, 1]
        /// </summary>
        float MaxStartupProcess => 1;

        UniTask<GameObject> LoadStartupUIRoot(string assetPath, Transform canvasRootTrans);

        void ReleaseStartupUIRoot(GameObject startupUIRoot);
        
        void RunMain(string startDllName, string startTypeName, string startMethodName);
        
        UniTask RunMainAsync(string startDllName, string startTypeName, string startMethodName);

        void RunPreLoad();
    }
}