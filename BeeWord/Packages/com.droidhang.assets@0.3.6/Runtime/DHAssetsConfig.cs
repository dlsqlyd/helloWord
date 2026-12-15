using UnityEngine;

namespace DH.Asset
{
    public class DHAssetsConfig
    {
        /// <summary>
        /// The name of the default Runtime Settings file.
        /// </summary>
        public static string RuntimeSettingsFilename = "settings.json";

        /// <summary>
        /// The name of the default Runtime Catalog file.
        /// </summary>
        public static string RuntimeCatalogFilename = "catalog.json";
        
        /// <summary>
        ///  The file list of asset bundles Catalog file.
        /// </summary>
        public static string AssetCatalogFilename = "AssetBundle.json";
        
        public static string RuntimeDataPath => $"{Application.streamingAssetsPath}/assetsBundle";

        public static string ReadOnlyPath => $"{Application.streamingAssetsPath}/assetsBundle";

        public static string ReadWritePath => $"{Application.persistentDataPath}/assetsBundle";
    }
}