#if !UNITY_WEBGL

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cysharp.Threading.Tasks;
using DH.Asset;
using DH.Config;
#if !DISABLE_BESTHTTP
using DHBestHttp;
#endif
using DHFramework.Download;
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
#if !DISABLE_BESTHTTP
        _ = new BestHttpHelper();
#endif
        _ = new ResourceComponent();
        _ = new DownloaderComponent();
        TestEnum tmpEnum = TestEnum.E1;
        _ = Unsafe.As<TestEnum, Int32>(ref tmpEnum);
        _ = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),//转成小写
            DefaultValueHandling = DefaultValueHandling.Ignore // 忽略默认值
        };
        new RefCfgClass().Add();
        Task().Forget();
        _ = BigInteger.Parse("1");
        _ = (int[])Enum.GetValues(typeof(TestEnum));
        _ = JsonConvert.DeserializeObject<object>("");
        TaskWithReturn().Forget();
        Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>("");
        DataTableManager.LoadLocalizeTable<RefCfgClass>("");
    }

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

    [Preserve]
    private async UniTask Load()
    {
        await DataTableManager.LoadLocalizeTableAsync<RefCfgClass>("");
    }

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
}
#endif