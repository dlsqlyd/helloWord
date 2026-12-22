#if BEEWORD_DH_ONLINE
using DH.Asset;
#endif
using Slot.Game;
using UIFramework.Binding;
using UnityEngine;
using SP.Base;
using System;
using Cysharp.Threading.Tasks;
using DH.Config;

public static class StartGame
{
#if !BEEWORD_DH_ONLINE
    private static string SystemLocale()
    {
#if UNITY_WEBGL || WECHAT_MINI
        return "zh_CN";
#else
        switch (Application.systemLanguage)
        {
            case SystemLanguage.Chinese:
            case SystemLanguage.ChineseSimplified: return "zh_CN";
            case SystemLanguage.ChineseTraditional: return "zh_TW";
            case SystemLanguage.Korean: return "ko_KR";
            case SystemLanguage.Japanese: return "ja_JP";
            default: return "en_US";
        }
#endif
    }
#endif

    //Assembly-CSharp
    public static async UniTaskVoid Main()
    {
#if !WECHAT_MINI
        // Slot.Proto(Slot.MsgPack) 已删除，MessagePack 序列化配置注解
        // DataTableManager.SetMessagePackSerializerOptions(Slot.MsgPack.Resolvers.GeneratedResolver.Instance);
#endif
        
        Debug.Log("[BeeWord] StartGame.Main begin");
        try
        {
            Debug.Log("force_compile begin");
            ShaderVariantCollection collection = Resources.Load<ShaderVariantCollection>("force_compile.shadervariants");
            Debug.Log("force_compile step1");
            if (collection != null)
                collection.WarmUp();
            Debug.Log("force_compile finish");
        }
        catch (Exception e)
        {
            Debug.LogError("[BeeWord] force_compile warmup 异常，继续启动: " + e);
        }
#if !BEEWORD_DH_ONLINE
        try
        {
            // 真机兜底：本地化初始化最多等待 5 秒，异常/超时都继续走后续启动流程，避免卡在黑屏
            var locTask = DHFramework.Localization.Localization.Init("Startup/Localization/LocalizationConfig", SystemLocale);
            int winner = await UniTask.WhenAny(locTask, UniTask.Delay(5000));
            Debug.Log($"[BeeWord] Localization.Init finished, winner={(winner == 0 ? "loc" : "timeout")}");
        }
        catch (Exception e)
        {
            Debug.LogError("[BeeWord] Localization.Init 异常，继续启动: " + e);
        }
        if (!Application.isPlaying) return;
#endif
        Debug.Log("[BeeWord] GameCenter.StartGame");
        GameCenter.StartGame();
    }
}
