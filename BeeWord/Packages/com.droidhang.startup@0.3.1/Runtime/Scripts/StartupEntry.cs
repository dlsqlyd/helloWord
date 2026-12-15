      
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using DH.Asset;
using DH.Config;
using DH.NativeCore.MonoSingleton;
using DH.NativeCore.Platform;
using DHFramework;
using DHFramework.Localization;
using DHHybridCLR.Scripts;
using Newtonsoft.Json;
using UnityEngine;

namespace DH.Launch
{
    /// <summary>
    /// 负责lua环境的初始化及释放、管理启动界面UI、启动初始化阶段1
    /// </summary>
    public partial class StartupEntry : MonoSingleton<StartupEntry>
    {
        private GameObject StartupUIRoot { get; set; }
        public TaskAssembler TaskEntry { get; set; }
        internal StartupLanguageCfgCollection LanguageConfig = new StartupLanguageCfgCollection();
        internal Transform CanvasRootTrans{get;set;} //用于挂启动UI
        
        //用于分服热更新
        private int sid = 0;
        private bool beginHotUpdateForSid = false;
        private bool beginStartGame = false;
        private Action releaseFunc;
        private WaitForSeconds yieldWait = new WaitForSeconds(1f);
        private Coroutine luaCoroutine;
        private bool autoDestroyStartupDlg;

        /// <summary>
        /// 设置游戏dll的加载已经启动函数入口
        /// </summary>
        public IStartGameDll startGameDll;
        
        /// <summary>
        /// 只能全局只调用一次，程序的入口函数
        /// </summary>
        internal async UniTaskVoid Startup()
        {
#if !UNITY_WEBGL
            startGameDll ??= this;
#endif

            StartupConfig = GameRoot.Instance.StartupConfig;
            var canvasRootGo = GameObject.Find(StartupConfig.CanvsRoot);
            
            autoDestroyStartupDlg = StartupConfig.AutoDestroyStartupDlg;
            CanvasRootTrans = canvasRootGo ? canvasRootGo.transform : null;
            
            DHLog.Debug("[Startup] AssetsManager.Instance.Init");
            
            InitAssetManager().Forget();
        }

        public void CheckUpdateForLogin(int sid, Action needUpdateCallback, Action noNeedUpdateCallback)
        {
            TaskEntry.CheckUpdateForLogin(sid, needUpdateCallback, noNeedUpdateCallback).Forget();
        }
        
        /// <summary>
        /// 初始化AssetsManager，同时添加超时逻辑，超时直接重试
        /// </summary>
        private async UniTaskVoid InitAssetManager()
        {
            var initAsset = new Benchmark("[Startup] InitAssetManager");
            AssetsManager.Instance.Init(UniTask.Action(async () =>
            {
                initAsset.Dispose();
                ReportSceneToWeChat(1002, 0);
                await StartLauncherTask();
            }));
            
            Debug.Log($"[Startup] AssetsManager.Instance.Init Finish.");
        }

        /// <summary>
        /// 用于游戏项目组合并使用我们StartupMainDlg的进度条
        /// </summary>
        /// <param name="descText">进度条下方的提示文本</param>
        /// <param name="progress">进度条的进度取值范围[0, 1]</param>
        public void GameAppRefreshStartupProcess(string descText, float progress, bool fromZero = false, Action callback = null)
        {
            if (StartupUIRoot)
            {
                StartupUIRoot.SetActive(true);
            }
            TaskEntry.TaskMgr.GameAppRefreshStartupProcess(descText, progress, 1, fromZero, callback);
        }
    
        /// <summary>
        /// 选择一个服务器后发现有热更新，调用此接口
        /// </summary>
        /// <param name="sid">服务器id</param>
        /// <param name="releaseFunc">当前lua环境的的release函数</param>
        public async void HotUpdateForSid(int sid, Action releaseFunc)
        {
            DHLog.Debug("[BeginStartGame] begin HotUpdateForSid");
            
            await InitStartupPage();
            this.releaseFunc = releaseFunc;
            this.sid = sid;
            beginHotUpdateForSid = true;
        }

        /// <summary>
        /// 共两个字段  !!!!!!!!!!!!!!!! AM定制，不要集成到package
        /// </summary>
        /// <param name="sceneId">必传，在微信后台生成</param>
        /// <param name="costTimeMs">可选，单位为ms，代表完成需要的时间</param>
        /// <exception cref="ArgumentException"></exception>
        public static void ReportSceneToWeChat(int sceneId, int costTimeMs)
        {
#if WECHAT_MINI
            if (sceneId < 1)
            {
                throw new ArgumentException("sceneId error.");
            }

            Dictionary<string, int> sceneArgs = new Dictionary<string, int>()
            {
                {"sceneId", sceneId},
                {"costTimeMs", costTimeMs}
            };

            Usdk.CallFunction("ReportSceneToWeChat", JsonConvert.SerializeObject(sceneArgs));
#endif
        }

        private async UniTask StartLauncherTask()
        {
            if (StartupMainDlg.Instance)
            {
                StartupMainDlg.Instance.RefreshProgress(0.5f, false, null, 2);
            }
            
            var watcher = new Benchmark("[Startup] Localization.Init");
            await Localization.Init(GameRoot.Instance.StartupConfig.LocalizationConfigPath,DeviceUtility.GetLanguage);
            watcher.Dispose();

            ReportSceneToWeChat(1003, 0);
            
            watcher = new Benchmark("[Startup] InitConfig");
            await InitConfig();
            watcher.Dispose();
                
            TaskEntry = new TaskAssembler();
            await InitStartupPage();
            
            TaskEntry.LauncherTasks(OnComplete, OnComplete).Forget();
            startGameDll.RunPreLoad();
        }

        /// <summary>
        /// 初始化读startup配置
        /// </summary>
        private async UniTask InitConfig()
        {
            var languageCode = Localization.GetCurrentLanguage();
            DataTableManager.LanguageChanged(languageCode);
            
            await LanguageConfig.LoadAsync();
        }

        /// <summary>
        /// 启动阶段完成的回调，需要更新catalog
        /// </summary>
        private void OnComplete()
        {
#if UNITY_WEBGL
            beginStartGame = true;
#else
            AssetsManager.UpdateLocationData(() =>
            {
                beginStartGame = true;
            });      
#endif
        }

        /// <summary>
        /// 从登录界面来的热更新完成事件
        /// </summary>
        private void OnCompleteFromGameLogic()
        {
            TaskEntry.TaskMgr.TipRestartGame();
        }

        private async UniTask UpdateAsync()
        {
            if (TaskEntry != null)
            {
                TaskEntry.Update(Time.deltaTime, Time.unscaledDeltaTime);
            }

            if (beginStartGame)
            {
                beginStartGame = false;
                if (StartupConfig.UseAsyncAwait)
                {
                    await ExecuteStartGameAsync();
                }
                else
                {
                    ExecuteStartGame();
                } 
            }

            if (beginHotUpdateForSid)
            {
                beginHotUpdateForSid = false;
                StartCoroutine(BeginHotUpdateForSid(sid));
            }
        }
        
    
        /// <summary>
        /// 选服后发现需要热更新，释放上一次lua环境，重新启动初始化阶段1
        /// </summary>
        /// <param name="sid"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        protected IEnumerator BeginHotUpdateForSid(int sid)
        {
            releaseFunc?.Invoke();
            this.releaseFunc = null;
        
            yield return new WaitForEndOfFrame();

            TaskEntry.HotUpdateForSid(sid, OnCompleteFromGameLogic);
        }

        #region 启动界面

        /// <summary>
        /// 显示启动界面，用于显示初始化的文字描述和进度条
        /// </summary>
        private async UniTask InitStartupPage()
        {
            if (!StartupUIRoot)
            {
                var path = StartupConfig.StartupMainUIPath;
                StartupUIRoot = await startGameDll.LoadStartupUIRoot(path, CanvasRootTrans);
                if (StartupUIRoot)
                {
                    RectTransform rect = StartupUIRoot.GetComponent<RectTransform>();
                    rect.anchoredPosition = Vector2.zero;
                }
            }
        }

        /// <summary>
        /// 删除启动界面
        /// </summary>
        public void DestroyStartupPage()
        {
            DHLog.Debug($"[Startup] DestroyStartupPage 1111");
            if (StartupUIRoot)
            {
                startGameDll.ReleaseStartupUIRoot(StartupUIRoot);
                // StartupUIRoot = null;
            }
        }
    
        #endregion

        #region 启动游戏

        private void ExecuteStartGame()
        {
            StartGame();

            if (autoDestroyStartupDlg)
            {
                DestroyStartupPage();
            }
        }

        private void StartGame()
        {
            using (new Benchmark("[Startup] StartGame"))
            {
                Debug.Log("[GameRoot::RunDll] Begin");

                startGameDll.RunMain(StartupConfig.StartDllName, StartupConfig.StartTypeName,
                    StartupConfig.StartMethodName);
            }
        }

        #endregion
    }
}

    