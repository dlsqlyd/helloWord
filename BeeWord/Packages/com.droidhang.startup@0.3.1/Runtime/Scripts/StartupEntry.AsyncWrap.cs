using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using DHFramework;
using UnityEngine;

namespace DH.Launch
{
    public partial class StartupEntry
    {
        #region Async Wrap Flag

        private bool updateAsyncFlag = false;

        #endregion


        private void Update()
        {
            UpdateWrap().Forget();
        }

        private async UniTaskVoid UpdateWrap()
        {
            if (updateAsyncFlag)
            {
                return;
            }

            updateAsyncFlag = true;

            await UpdateAsync();

            updateAsyncFlag = false;
        }

        private async UniTask ExecuteStartGameAsync()
        {
            await StartGameAsync();

            if (autoDestroyStartupDlg)
            {
                DestroyStartupPage();
            }
        }

        private async UniTask StartGameAsync()
        {
            using (new Benchmark("[Startup] StartGame"))
            {
                Debug.Log("[GameRoot::RunDll] Begin");

                await startGameDll.RunMainAsync(StartupConfig.StartDllName, StartupConfig.StartTypeName,
                    StartupConfig.StartMethodName);
            }
        }
    }
}