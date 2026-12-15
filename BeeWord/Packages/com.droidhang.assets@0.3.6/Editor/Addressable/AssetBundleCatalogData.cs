using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DHFramework;
using UnityEngine;

namespace DH.Asset.Editor
{
    public class AssetBundleCatalogData
    {
        /// <summary>
        /// 热更新需要用到的配置，请勿修改属性名称
        /// </summary>
        public class BundleInfo
        {
            public string zipPath;
            public string path;
            public string[] assetsPath;
            public string md5;
            public int size;
            public int priority;
        }

        private static List<string> ValidExtension = new List<string>()
            {"*.json", "*.ab", "*.bytes", "*.bundle", "*.hash"};
        private static List<string> ValidExtensionName = new List<string>()
            {".json", ".ab", ".bytes", ".bundle", ".hash"};


        private static List<string> ExcludeFiles = new List<string>() { DHAssetsConfig.AssetCatalogFilename};
        
        public string version;
        public List<BundleInfo> manifiest;

        public static bool CheckExtensionValid(string filePath)
        {
            return ValidExtensionName.Where(x => filePath.EndsWith(x))?.Count() > 0;
        }

        public static void GenerateCatalogFile(string sourcePath, string version, string destPath)
        {
            DirectoryInfo dirInfo = new DirectoryInfo(sourcePath);
            sourcePath = dirInfo.FullName;
            
            var data = Create(sourcePath, version);
            var json = DHUtility.Json.ToJson(data);
            if (File.Exists(destPath))
            {
                File.Delete(destPath);
            }

            // 检查渠道文件清单目录是否存在，不存在则创建该目录
            var directory = Directory.GetParent(destPath);
            if (!directory?.Exists ?? false)
            {
                directory.Create();
            }
            
            using (var fileStream = new FileStream(destPath,FileMode.OpenOrCreate))
            {
                fileStream.Position = 0;
                var bytes = Encoding.UTF8.GetBytes(json);
                fileStream.Write(bytes,0,bytes.Length);
            }
        }
        
        public static AssetBundleCatalogData Create(string sourcePath,string version)
        {
            AssetBundleCatalogData data = new AssetBundleCatalogData
            {
                version = version, manifiest = GetBundleInfos(sourcePath)
            };
            return data;
        }

        public static List<BundleInfo> GetBundleInfos(string path)
        {
            if (!Directory.Exists(path))
            {
                return new List<BundleInfo>();
            }

            List<BundleInfo> bundleInfos = new List<BundleInfo>();
            foreach (var item in ValidExtension)
            {
                GetAllFiles(bundleInfos, path, item);
            }
            return bundleInfos;
        }

        private static void GetAllFiles(List<BundleInfo> fileContainer,string path,string searchPattern)
        {
            var directory = new DirectoryInfo(path);
            var files = directory.GetFiles(searchPattern, SearchOption.AllDirectories);
            object locker = new object();
            Parallel.ForEach(files, (item) =>
            {
                if (ExcludeFiles.Contains(item.Name))
                {
                    return;
                }

                var bundleInfo = new BundleInfo()
                {
                    path = item.FullName.Replace($"{path}/",null),
                    priority = 1,
                };

                CalculateMd5AndFileSize(item.FullName, out bundleInfo.md5, out bundleInfo.size);
                lock (locker)
                {
                    fileContainer.Add(bundleInfo);
                }
            });
        }

        private static void CalculateMd5AndFileSize(string path, out string md5, out int size)
        {
            try
            {
                using (var fileStream = new FileStream(path,FileMode.Open))
                {
                    size = (int)fileStream.Length;
                    md5 = DHUtility.MD5Hash(fileStream);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[dherror] 计算资源MD5发生异常 {e}");
                md5 = string.Empty;
                size = 0;
            }
        }
    }
}