using System.IO;
using DHFramework;
using UnityEngine;

namespace DH.Asset
{
    public static class DHAssetBundlePath
    {
        private static readonly string RuntimePath = $"{DHAssetsConfig.RuntimeDataPath}/";
        /// <summary>
        /// 获取资源实际加载路径，可以使用不带基础目录的internalId或者带完整的可读写目录下的internalId进行映射
        /// </summary>
        /// <param name="internalId">资源相对或者绝对路径，绝对路径只能在可读写目录下</param>
        /// <param name="offset">文件偏移值，用于小文件的虚拟文件系统</param>
        /// <returns></returns>
        public static string GetAssetPath(string internalId, out int offset)
        {
            offset = 0;

#if !UNITY_WEBGL && !WECHAT_MINI
            if (AssetsManager.UseAssetBundle)
            {
                return UDownload.GetAssetPath(internalId, out offset);
            }
#endif
            
            return internalId;
        }
    }
}