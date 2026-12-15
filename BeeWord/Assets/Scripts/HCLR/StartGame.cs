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
    //Assembly-CSharp
    public static async UniTaskVoid Main()
    {
#if !WECHAT_MINI
        DataTableManager.SetMessagePackSerializerOptions(Slot.MsgPack.Resolvers.GeneratedResolver.Instance);
#endif
        
        Debug.Log("force_compile begin");
        ShaderVariantCollection collection = Resources.Load<ShaderVariantCollection>("force_compile.shadervariants");
        Debug.Log("force_compile step1");
        if (collection != null)
            collection.WarmUp();
        Debug.Log("force_compile finish");
        GameCenter.StartGame();
    }
}
