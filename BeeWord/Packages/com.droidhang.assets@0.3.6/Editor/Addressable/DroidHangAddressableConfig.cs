using System.IO;
using UnityEditor;
using UnityEngine;

namespace DH.Asset.Editor
{
    public static class DroidHangAddressableConfig
    {
        public static string LocalBuildPath = Path.Combine(Application.dataPath, "../AddressableData/[BuildTarget]/assetsBundle");
        // 首包资源存放位置
        public static string LocalDataPath = Path.Combine(Application.streamingAssetsPath, "assetsBundle");
        // 分渠道资源存放位置
        public static string LocalBuildPathChanneled = Path.Combine(Application.dataPath, "../HotUpdateData/{0}/{1}/{2}");
        // 基础资源存放位置，每次打包会清空文件夹
        public static string LocalCachePath = Path.Combine(Application.dataPath, "../AddressableData");
    }
}