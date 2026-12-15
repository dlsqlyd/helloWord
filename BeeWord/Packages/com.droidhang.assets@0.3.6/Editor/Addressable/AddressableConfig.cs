using UnityEngine;

namespace DH.Asset.Editor
{
    public static class AddressableConfig
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void InitAssetBundleMode()
        {
            var settings = UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.GetSettings(false);
            if (settings != null && settings.ActivePlayModeDataBuilder.GetType() ==
                typeof(UnityEditor.AddressableAssets.Build.DataBuilders.BuildScriptFastMode))
            {
                AssetsManager.InternalUseAssetBundle = false;
            }
            else
            {
                AssetsManager.InternalUseAssetBundle = true;
            }
        }
    }
}