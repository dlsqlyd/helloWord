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
        
        Debug.Log("force_compile begin");
        ShaderVariantCollection collection = Resources.Load<ShaderVariantCollection>("force_compile.shadervariants");
        Debug.Log("force_compile step1");
        if (collection != null)
            collection.WarmUp();
        Debug.Log("force_compile finish");
#if !BEEWORD_DH_ONLINE
        await DHFramework.Localization.Localization.Init("Startup/Localization/LocalizationConfig", SystemLocale);
        if (!Application.isPlaying) return;
#endif
        GameCenter.StartGame();
    }
}
