using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.VersionControl;

namespace DH.Asset.Editor
{
    public static class BuildScriptExtension
    {
        public static bool GroupFilterEx(AddressableAssetGroup g)
        {
            if (g == null)
                return false;
            if (!g.HasSchema<ContentUpdateGroupSchema>() || !g.GetSchema<ContentUpdateGroupSchema>().StaticContent)
                return false;
            if (!g.HasSchema<BundledAssetGroupSchema>() || !g.GetSchema<BundledAssetGroupSchema>().IncludeInBuild)
                return false;
            return true;
        }
        
        public static bool IsVCAssetOpenForEdit(string path)
        {
            AssetList VCAssets = GetVCAssets(path);
            foreach (UnityEditor.VersionControl.Asset vcAsset in VCAssets)
            {
                if (vcAsset.path == path)
                    return Provider.IsOpenForEdit(vcAsset);
            }
            return false;
        }

        public static AssetList GetVCAssets(string path)
        {
            Task op = Provider.Status(path);
            op.Wait();
            return op.assetList;
        }
    }
}