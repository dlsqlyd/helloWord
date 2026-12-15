#if !UNITY_WEBGL

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cysharp.Threading.Tasks;
#if BEEWORD_DH_ONLINE
using DH.Asset;
#endif
using DH.Config;
#if BEEWORD_DH_ONLINE
#if !DISABLE_BESTHTTP
using DHBestHttp;
#endif
using DHFramework.Download;
#endif
using UnityEngine;
using UnityEngine.Scripting;
using System.Numerics;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;


public class RefTypes
{
    private enum TestEnum
    {
        E1,
        E2,
    }

    [Preserve]
    private class RefCfgClass : LocalizeCollectionBase<RefCfgClass>
    {
        public void Add()
        {
            AddItem(new Dictionary<string, RefCfgClass>(), "", new RefCfgClass());
        }
    }

    [Preserve]
    public void MyAOTRefs()
    {
#if BEEWORD_DH_ONLINE
#if !DISABLE_BESTHTTP
        _ = new BestHttpHelper();
#endif
        _ = new ResourceComponent();
        _ = new DownloaderComponent();
#endif
        TestEnum tmpEnum = TestEnum.E1;
        _ = Unsafe.As<TestEnum, Int32>(ref tmpEnum);
        _ = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),//转成小写
            DefaultValueHandling = DefaultValueHandling.Ignore // 忽略默认值
        };
        new RefCfgClass().Add();
#if BEEWORD_DH_ONLINE
        Task().Forget();
#endif
        _ = BigInteger.Parse("1");
        _ = (int[])Enum.GetValues(typeof(TestEnum));
        _ = JsonConvert.DeserializeObject<object>("");
#if BEEWORD_DH_ONLINE
        TaskWithReturn().Forget();
#endif
        Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>("");
        DataTableManager.LoadLocalizeTable<RefCfgClass>("");
    }

#if BEEWORD_DH_ONLINE
    [Preserve]
    private async UniTask<TextAsset> TaskWithReturn()
    {
        var result = await AssetsManager.LoadAssetAsync<TextAsset>("");
        return result;
    }
    
    [Preserve]
    private async UniTaskVoid Task()
    {
        var result = await AssetsManager.LoadAssetAsync<TextAsset>("");
    }
#endif
    [Preserve]
    private async UniTask Load()
    {
        await DataTableManager.LoadLocalizeTableAsync<RefCfgClass>("");
    }

#if BEEWORD_DH_ONLINE
    [Preserve]
    private void Startup()
    {
        InitAssetManager().Forget();
        InitAssetManager2().Forget();
    }

    private async UniTaskVoid InitAssetManager()
    {
        var result = await AssetsManager.LoadAssetAsync<TextAsset>("");
    }
    
    private async UniTask InitAssetManager2()
    {
        var result = await AssetsManager.LoadAssetAsync<TextAsset>("");
    }
#endif

}
#endif