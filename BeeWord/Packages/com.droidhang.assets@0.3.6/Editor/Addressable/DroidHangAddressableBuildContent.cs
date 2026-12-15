using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using DHEditor.Toolset;
using DHFramework;
using DHFramework.Json;
using Facebook.MiniJSON;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Debug = UnityEngine.Debug;

namespace DH.Asset.Editor
{
    public class AssetPriorityConfig
    {
        public string Address;
        public int Priority;
        public int Type;
        public long FileSize;
        public FileInfo CacheFileInfo;
    }

    public enum GroupPriority
    {
        /// <summary>
        /// 在首包中
        /// </summary>
        InPack = 1,

        /// <summary>
        /// 预选资源，在设置为首包的资源无法完全耗尽情况下，将预选资源也放到首包中
        /// </summary>
        Pending = 2,

        /// <summary>
        /// 可静默更新的资源，目前由策划配置表决定哪些资源可以热更新
        /// </summary>
        SilentDownload = 3,
    }
    
    public class TaskBenchmark : IDisposable
    {
        private Stopwatch sw;
        private string tag;

        public TaskBenchmark(string tag)
        {
            this.tag = tag;
            sw = Stopwatch.StartNew();
        }

        public void Dispose()
        {
            sw.Stop();
            UnityEngine.Debug.Log($"{DroidHangAddressableBuildContent.LogTag} 执行任务{tag}耗时{sw.Elapsed.TotalSeconds}秒");
        }
    }

    public class DroidHangAddressableBuildContent
    {
        internal static string LogTag = "[dhinfo] [BpcBuild] ";
        internal static string ErrorLogTag = "[dherror] [BpcBuild] ";

        public class ChannelConfig
        {
            public string usdk_id;
            public string version;
            public string mode;
        }

        public class BundleConfig
        {
            public string bundleName;
            public string mode;
            public string version;
            public GitInfo[] git_info;
        }

        public class GitInfo
        {
            public string project_name;
            public string hash;
            public string branch;
        }

        private AddressableAssetSettings settings;

        public AddressableAssetSettings Settings => settings;

        public DroidHangAddressableBuildContent()
        {
            settings = AddressableAssetSettingsDefaultObject.GetSettings(true);

            settings.profileSettings.SetValue(settings.activeProfileId, "LocalBuildPath",
                DroidHangAddressableConfig.LocalBuildPath);
            settings.profileSettings.SetValue(settings.activeProfileId, "LocalLoadPath",
                "{DH.Asset.DHAssetsConfig.RuntimeDataPath}");
        }

        /// <summary>
        /// Asset Bundle构建完成后，完成后续文件拷贝操作
        /// </summary>
        public void PostProcessContent(Dictionary<string, AssetPriorityConfig> assetPriorityConfigs,
            bool buildFullPack,
            Action<string> customizedEncrypt = null)
        {
            using (new TaskBenchmark("拷贝Catalog文件到输出目录"))
            {
                CopyCatalogFile();
            }

            using (new TaskBenchmark("拷贝Setting文件到输出目录"))
            {
                CopySettingFile();
            }

            // 替换AssetBundle打包源路径的平台名称
            var localBuildPath =
                DroidHangAddressableConfig.LocalBuildPath.Replace("[BuildTarget]",
                    EditorUserBuildSettings.activeBuildTarget.ToString());

            if (customizedEncrypt != null)
            {
                customizedEncrypt.Invoke(localBuildPath);
            }
            else
            {
                // 加固AssetsBundle
                BatchBuildTools.EncryptAssetBundle(localBuildPath);
            }
            
            AssetBundleCatalogData.GenerateCatalogFile(localBuildPath, "1.0.0",
                Path.Combine(localBuildPath, DHAssetsConfig.AssetCatalogFilename));

            var channels = GetChannelNames();
            using (new TaskBenchmark("拷贝资源文件到多渠道目录"))
            {
                CopyAssetBundleToChannel(channels, buildFullPack);
            }

            if (!buildFullPack)
            {
                return;
            }

            using (new TaskBenchmark("拷贝首包资源到StreamingAssets目录"))
            {
                CopyFirstPackageAssets(assetPriorityConfigs);
            }

            using (new TaskBenchmark("拷贝x.x.1版本到多渠道目录"))
            {
                CopyBasePackageToChannel(channels);
            }
        }

        /// <summary>
        /// 拷贝首包资源
        /// </summary>
        private void CopyFirstPackageAssets(
            Dictionary<string, AssetPriorityConfig> assetPriorityConfigs)
        {
            var localDataPath = DroidHangAddressableConfig.LocalDataPath;
            if (Directory.Exists(localDataPath))
            {
                Directory.Delete(localDataPath, true);
            }

            var localBuildPath =
                DroidHangAddressableConfig.LocalBuildPath.Replace("[BuildTarget]",
                    EditorUserBuildSettings.activeBuildTarget.ToString());
            // 若启用了静默热更新
            if (assetPriorityConfigs != null)
            {
                var values = assetPriorityConfigs.Values;
                object directoryLocker = new object();
                Parallel.ForEach(values, (item) =>
                {
                    if (item.Priority >= 3)
                    {
                        return;
                    }

                    var fileInfo = item.CacheFileInfo;
                    if (Directory.Exists(fileInfo.DirectoryName))
                    {
                        File.Copy(fileInfo.FullName,
                            fileInfo.FullName.Replace(localBuildPath, localDataPath));
                        return;
                    }

                    lock (directoryLocker)
                    {
                        if (Directory.Exists(fileInfo.DirectoryName))
                        {
                            Directory.CreateDirectory(fileInfo.DirectoryName ??
                                                      throw new InvalidOperationException());
                        }
                    }

                    File.Copy(fileInfo.FullName,
                        fileInfo.FullName.Replace(localBuildPath, localDataPath));
                });
            }
            else
            {
                DirectoryCopy(localBuildPath, localDataPath, true);
            }
        }

        /// <summary>
        ///  拷贝Catalog文件到AssetBundle输出目录
        /// </summary>
        private void CopySettingFile()
        {
            var localBuildPath =
                DroidHangAddressableConfig.LocalBuildPath.Replace("[BuildTarget]",
                    EditorUserBuildSettings.activeBuildTarget.ToString());
            var settingPath = Path.Combine(Addressables.BuildPath,
                DHAssetsConfig.RuntimeSettingsFilename);
            var destSettingPath = Path.Combine(localBuildPath,
                DHAssetsConfig.RuntimeSettingsFilename);
            CopyFile(settingPath, destSettingPath);
        }

        /// <summary>
        ///  拷贝Catalog文件到AssetBundle输出目录
        /// </summary>
        private void CopyCatalogFile()
        {
            var localBuildPath =
                DroidHangAddressableConfig.LocalBuildPath.Replace("[BuildTarget]",
                    EditorUserBuildSettings.activeBuildTarget.ToString());
            var catalogPath = Path.Combine(Addressables.BuildPath,
                DHAssetsConfig.RuntimeCatalogFilename);
            catalogPath = Path.Combine(Application.dataPath + "/..", catalogPath);
            var destCatalogPath = Path.Combine(localBuildPath,
                DHAssetsConfig.RuntimeCatalogFilename);
            CopyFile(catalogPath, destCatalogPath);
        }

        private void CopyFile(string source, string dest)
        {
            if (!File.Exists(source))
            {
                return;
            }

            File.Copy(source, dest, true);
        }

        private void CopyBasePackageToChannel(IReadOnlyList<ChannelConfig> channels)
        {
            if (!ExecutionEnvironment.InBatchMode)
            {
                return;
            }

            var localDataPath = DroidHangAddressableConfig.LocalDataPath;
            if (!Directory.Exists(localDataPath))
            {
                throw new FileNotFoundException($"{localDataPath} directory not found");
            }

            try
            {
                Parallel.ForEach(channels, (item) =>
                {
                    var destDir = string.Format(DroidHangAddressableConfig.LocalBuildPathChanneled,
                        item.mode, item.usdk_id,
                        item.version);
                    destDir = Path.GetFullPath(destDir);
                    // 清空目标文件夹
                    if (Directory.Exists(destDir))
                    {
                        Directory.Delete(destDir,true);
                    }

                    Directory.CreateDirectory(destDir);

                    DirectoryCopy(localDataPath, destDir, true);
                    AssetBundleCatalogData.GenerateCatalogFile(destDir, item.version,
                        Path.Combine(destDir, DHAssetsConfig.AssetCatalogFilename));
                    Debug.Log($"{LogTag} 拷贝基础版本{item.usdk_id}渠道资源成功");
                });
            }
            catch (Exception e)
            {
                Debug.LogError($"{ErrorLogTag} 拷贝多渠道资源文件失败{e}");
                ExecutionEnvironment.EditorApplicationExit(-1);
                return;
            }
        }

        /// <summary>
        /// 多渠道打包热更资源拷贝
        /// </summary>
        private void CopyAssetBundleToChannel(IReadOnlyList<ChannelConfig> channels,
            bool buildFullPack)
        {
            if (!ExecutionEnvironment.InBatchMode)
            {
                return;
            }

            // 替换AssetBundle打包源路径的平台名称
            var sourceDir =
                DroidHangAddressableConfig.LocalBuildPath.Replace("[BuildTarget]",
                    EditorUserBuildSettings.activeBuildTarget.ToString());
            try
            {
                Parallel.ForEach(channels, (item) =>
                {
                    var version = buildFullPack ? item.version.Replace(".0", ".1") : item.version;
                    var destDir = string.Format(DroidHangAddressableConfig.LocalBuildPathChanneled,
                        item.mode, item.usdk_id,
                        version);
                    // 清空目标文件夹
                    if (Directory.Exists(destDir))
                    {
                        Directory.Delete(destDir,true);
                    }

                    Directory.CreateDirectory(destDir);

                    DirectoryCopy(sourceDir, destDir, true);
                    AssetBundleCatalogData.GenerateCatalogFile(destDir, version,
                        Path.Combine(destDir, DHAssetsConfig.AssetCatalogFilename));
                    Debug.Log($"{LogTag} 拷贝{item.usdk_id}渠道资源成功");
                });
            }
            catch (Exception e)
            {
                Debug.LogError($"{ErrorLogTag} 拷贝多渠道资源文件失败{e}");
                ExecutionEnvironment.EditorApplicationExit(-1);
            }
        }

        /// <summary>
        /// 获取多渠道配置信息
        /// </summary>
        /// <returns></returns>
        private List<ChannelConfig> GetChannelNames()
        {
            if (!ExecutionEnvironment.InBatchMode)
            {
                return null;
            }

            var configJsonPath = ExecutionEnvironment.NeoConfigDir;
            if (!File.Exists(configJsonPath))
            {
                Debug.Log("[dhinfo] Neo打包多渠道热更资源时，未正确传入-neo_config_path参数");
                ExecutionEnvironment.EditorApplicationExit(-1);
                return null;
            }

            string mode = string.Empty;
            try
            {
                var configDataJson = ExecutionEnvironment.GetCommandLineParam("-data");
                var configData = DHUtility.Json.ToObject<List<BundleConfig>>(configDataJson);
                mode = configData[0].mode;
            }
            catch (Exception e)
            {
                Debug.Log($"[dherror] Neo打包多渠道热更资源时，未正确传入mode参数 {e}");
                ExecutionEnvironment.EditorApplicationExit(-1);
                return null;
            }

            var jsonText = File.ReadAllText(configJsonPath);
            var jsonData = DHUtility.Json.ToObject<List<NeoConfigData>>(jsonText);

            List<ChannelConfig> channelIds = new List<ChannelConfig>();
            foreach (var data in jsonData)
            {
                Debug.Log($"[dhinfo] Neo打包多渠道热更资源，读取 Neo 配置，{data}");
                if (!data.IsValid())
                {
                    Debug.Log("[dhinfo] Neo打包多渠道热更资源时，未正确传入usdk_id或者version参数");
                    ExecutionEnvironment.EditorApplicationExit(-1);
                }

                channelIds.Add(new ChannelConfig()
                    {version = data.app_version, usdk_id = data.bundle_id, mode = mode});
            }

            return channelIds;
        }

        private static void DirectoryCopy(string sourceDirName, string destDirName,
            bool copySubDirs)
        {
            if (!Directory.Exists(sourceDirName))
            {
                throw new DirectoryNotFoundException(
                    $"Source directory does not exist or could not be found: {sourceDirName}");
            }

            sourceDirName = Path.GetFullPath(sourceDirName);
            destDirName = Path.GetFullPath(destDirName);

            var fileInfos = Directory.GetFiles(sourceDirName, "*",
                copySubDirs ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly);
            object directoryLocker = new object();

            try
            {
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

            try
            {
                Parallel.ForEach(fileInfos, (fileInfo) =>
                {
                    var targetFileFullPath = fileInfo.Replace(sourceDirName, destDirName);
                    var fileMetadata = new FileInfo(targetFileFullPath);

                    if (!AssetBundleCatalogData.CheckExtensionValid(fileMetadata.Name))
                    {
                        return;
                    }

                    if (Directory.Exists(fileMetadata.DirectoryName))
                    {
                        File.Copy(fileInfo, targetFileFullPath);
                    }
                    else
                    {
                        lock (directoryLocker)
                        {
                            if (!Directory.Exists(fileMetadata.DirectoryName))
                            {
                                Directory.CreateDirectory(fileMetadata.DirectoryName ??
                                                          throw new InvalidOperationException());
                            }

                            File.Copy(fileInfo, targetFileFullPath);
                        }
                    }
                });
            }
            catch (Exception e)
            {
                Debug.Log($"{ErrorLogTag}:{e.Message}\r\n{e.StackTrace}");
                ExecutionEnvironment.EditorApplicationExit(-1);
            }
        }
    }
}