using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DH;
using DH.Config;
#if BEEWORD_DH_ONLINE
using DH.Launch;
#endif
using DHFramework;
using Slot.Game;
using UnityEngine;
#if WECHAT_MINI
using WeChatWASM;
#endif

public class AppMain : MonoBehaviour
#if BEEWORD_DH_ONLINE
    , IStartGameDll
#endif
{
    [SerializeField] [Header("调试标记")] private bool IsDebug;
    [SerializeField] [Header("常驻节点")] private List<GameObject> DontDestroys;
    [SerializeField] [Header("启动屏对象")] private GameObject StartupObj;
    [SerializeField] [Header("事件节点")] private GameObject EventSystemRoot;
    [SerializeField][Header("转圈圈Log")] private GameObject Reporter;
#if !BEEWORD_DH_ONLINE
    private void Start()
    {
#if WECHAT_MINI
        RunPreLoad();
#endif
        RunMain(null, null, null);
    }
#endif

    private void Awake()
    {
#if !UNITY_EDITOR
        // 真机启动兜底：启动阶段若异常/报错直接在屏幕显示，进入主界面后自动销毁
        StartupErrorReporter.Install();
#endif
#if !BEEWORD_DH_ONLINE
        // The offline build has no Startup assembly. Stop the legacy loader before Start.
        foreach (var root in FindObjectsOfType<DHHybridCLR.Scripts.GameRoot>(true))
        {
            if (root.gameObject.scene == gameObject.scene)
                root.enabled = false;
        }
#endif
#if !UNITY_EDITOR && WECHAT_MINI
        foreach (var go in DontDestroys)
        {
            DontDestroyOnLoad(go);
        }
        
        EventSystemRoot.AddComponent<WXTouchInputOverride>();
#else
        EventSystemRoot?.SetActive(false);
#endif
        AppGlobal.Instance.GlobalMono = this;
        
#if UNITY_WEBGL
#if BEEWORD_DH_ONLINE
        StartupEntry.Instance.startGameDll = this;
#endif
#endif
        
#if !UNITY_EDITOR && (WECHAT_MINI || Mr_MiNi)
        DHApplicationExtension.SetKeepScreenOn(true);
        DHApplicationExtension.AdapterTargetFrameLevel();
        DHApplicationExtension.AdapterPerformanceLevel();
        DHApplicationExtension.OnMemoryWarning(OnLowMemoryWarning);
        DHApplicationExtension.InitForceShareApp("", "", "");
        DHApplicationExtension.ReportSceneToWeChat(1001, 0);
#endif
            
#if DH_DEBUG
        AppGlobal.Instance.BeginWatch();
#endif

        if (Reporter != null)
        {
#if DEBUG || DH_DEBUG
        Reporter?.SetActive(true);
#else
        Reporter?.SetActive(false);
#endif
        }
    }

    private void OnDestroy()
    {
    #if !UNITY_EDITOR && (WECHAT_MINI || Mr_MiNi)
        DHApplicationExtension.OffMemoryWarning(OnLowMemoryWarning);
    #endif
    }

#if !UNITY_EDITOR && (WECHAT_MINI || Mr_MiNi)
    private void OnLowMemoryWarning(WeChatWASM.OnMemoryWarningListenerResult result)
    {
        DHLog.Warning($"=====》收到内存警告信息，请注意释放内存，避免crash ！！！");
        Resources.UnloadUnusedAssets();
        GC.Collect();
#if !UNITY_EDITOR && WECHAT_MINI
        WX.TriggerGC();
#endif
    }
#endif

    #region 启动流程中，游戏启动流程，相当于执行游戏的main函数

    public float MaxStartupProcess => 1f;
    
    public UniTask<GameObject> LoadStartupUIRoot(string assetPath, Transform canvasRootTrans)
    {
        return UniTask.FromResult(StartupObj);
    }

    public void ReleaseStartupUIRoot(GameObject startupUIRoot)
    {
        DHLog.Debug($"[Startup] DestroyStartupPage 2222 StartupObj != null? {StartupObj != null}");
        //StartupObj.SetActive(false);
        Destroy(StartupObj);
    }

    public void RunMain(string startDllName, string startTypeName, string startMethodName)
    {
#if !UNITY_EDITOR && (WECHAT_MINI || Mr_MiNi)
        DHApplicationExtension.ReportSceneToWeChat(1005, 0);
#endif
        
#if Mr_MiNi
        GameCenter.MrAdapter = DH.JsSDK.MrSDKAdapter.Instance;
        WxDeviceUtilityHelper.GameAdapter = DH.JsSDK.WXGameAdapter.Instance;
#endif
        DHLog.Debug("[AppMain] RunMain");
        StartGame.Main().Forget();
        //GameCenter.StartGame();
    }

    public UniTask RunMainAsync(string startDllName, string startTypeName, string startMethodName)
    {
        throw new NotImplementedException();
    }

    public void RunPreLoad()
    {
        // Slot.Proto(Slot.MsgPack) 已删除，MessagePack 序列化配置注解
        // DataTableManager.SetMessagePackSerializerOptions(Slot.MsgPack.Resolvers.GeneratedResolver.Instance);
        
#if WECHAT_MINI
        DynamicFontAssetUtil.PreloadFontAsset();
#endif
    }

    #endregion
}
