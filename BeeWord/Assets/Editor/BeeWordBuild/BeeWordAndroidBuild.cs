#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Build.DataBuilders;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Slot.EditorTools
{
    /// <summary>
    /// BeeWord 本地安卓打包：jokergame 证书 + IL2CPP + Addressables 内容 + APK 输出。
    /// 菜单：Tools/BeeWord/打包安卓 APK(jokergame)
    /// 也支持通过 Temp/BeeWordAndroidBuild.trigger 文件触发（在已打开的编辑器里执行）。
    /// </summary>
    public static class BeeWordAndroidBuild
    {
        private const string KeystorePath = "/Users/liyudong/Documents/ydli/private/jokergame.keystore";
        private const string Keyalias = "jokergame";
        private const string KeystorePass = "jokergame";
        private const string KeyaliasPass = "jokergame";
        private const string PackageName = "com.jokergame.slashfruit.android";

        private const string ManifestAssetPath = "Assets/Plugins/Android/AndroidManifest.xml";
        private const string StatusFile = "Temp/BeeWordAndroidBuild.status.txt";

        private static bool building;
        private static bool hooked;

        [InitializeOnLoadMethod]
        private static void Hook()
        {
            if (hooked) return;
            hooked = true;
            EditorApplication.update += Poll;
        }

        private static string ProjectRoot => Directory.GetParent(Application.dataPath).FullName;
        private static string TriggerFile => Path.Combine(ProjectRoot, "Temp/BeeWordAndroidBuild.trigger");

        private static void Poll()
        {
            if (building) return;
            if (!File.Exists(TriggerFile)) return;
            // 等编辑器空闲：不在编译、不在刷新资源、不在 Play 模式
            if (EditorApplication.isCompiling || EditorApplication.isUpdating ||
                EditorApplication.isPlayingOrWillChangePlaymode) return;

            File.Delete(TriggerFile);
            building = true;
            EditorApplication.delayCall += () =>
            {
                try { Build(); }
                catch (Exception e)
                {
                    WriteStatus("FAILED: " + e);
                    Debug.LogException(e);
                }
                finally { building = false; }
            };
        }

        [MenuItem("Tools/BeeWord/打包安卓 APK(jokergame)")]
        public static void BuildFromMenu()
        {
            if (building) return;
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("打包安卓 APK", "请先退出 Play 模式再打包。", "好的");
                return;
            }
            building = true;
            try { Build(); }
            catch (Exception e)
            {
                WriteStatus("FAILED: " + e);
                Debug.LogException(e);
                throw;
            }
            finally { building = false; }
        }

        /// <summary>命令行入口: -batchmode -quit -executeMethod Slot.EditorTools.BeeWordAndroidBuild.BuildBatch</summary>
        public static void BuildBatch()
        {
            if (building) return;
            building = true;
            try
            {
                Build();
            }
            catch (Exception e)
            {
                WriteStatus("FAILED: " + e);
                Debug.LogException(e);
                EditorApplication.Exit(1);
            }
            finally { building = false; }
        }

        private static void WriteStatus(string message)
        {
            var line = $"[{DateTime.Now:HH:mm:ss}] {message}";
            Debug.Log("[BeeWordBuild] " + line);
            try
            {
                var path = Path.Combine(ProjectRoot, StatusFile);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.AppendAllText(path, line + Environment.NewLine);
            }
            catch { /* ignore */ }
        }

        private static void Build()
        {
            var statusPath = Path.Combine(ProjectRoot, StatusFile);
            if (File.Exists(statusPath)) File.Delete(statusPath);
            WriteStatus("==== 开始打包 BeeWord Android APK ====");

            // 1. 切换构建平台到 Android
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                WriteStatus("切换构建平台到 Android ...");
                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
                    throw new Exception("切换 Android 构建平台失败");
                WriteStatus("已切换到 Android");
            }

            // 2. 证书与构建参数
            WriteStatus("配置 jokergame 证书与构建参数 ...");
            if (!File.Exists(KeystorePath)) throw new Exception("找不到证书文件: " + KeystorePath);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PackageName);
            PlayerSettings.productName = "slashfruit";
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = KeystorePath;
            PlayerSettings.Android.keystorePass = KeystorePass;
            PlayerSettings.Android.keyaliasName = Keyalias;
            PlayerSettings.Android.keyaliasPass = KeyaliasPass;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
            WriteStatus($"包名={PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android)}, 版本={PlayerSettings.bundleVersion}({PlayerSettings.Android.bundleVersionCode}), 架构={PlayerSettings.Android.targetArchitectures}");

            // 3. 当前自定义 AndroidManifest（DH 渠道模板）引用了工程里不存在的 USdk 类（USdkApplication / UnityPlayerDhUActivity），
            //    本地工程没有对应的 aar，打进去会启动崩溃。本地打包时临时停用它，构建结束再恢复。
            var manifestAbs = Path.Combine(ProjectRoot, ManifestAssetPath);
            var manifestBak = manifestAbs + ".localbak";
            bool manifestDisabled = false;
            if (File.Exists(manifestAbs))
            {
                if (File.Exists(manifestBak)) File.Delete(manifestBak);
                File.Move(manifestAbs, manifestBak);
                manifestDisabled = true;
                AssetDatabase.ImportAsset(ManifestAssetPath, ImportAssetOptions.ForceUpdate);
                WriteStatus("已临时停用自定义 AndroidManifest（缺少 USdk aar），将使用 Unity 默认 Manifest");
            }

            try
            {
                // 4. 构建 Addressables 内容（本地打包不自动构建，需要手动生成 bundle）
                WriteStatus("构建 Addressables 内容 ...");
                var settings = AddressableAssetSettingsDefaultObject.Settings;
                if (settings == null) throw new Exception("未找到 AddressableAssetSettings");
                for (int i = 0; i < settings.DataBuilders.Count; i++)
                {
                    if (settings.DataBuilders[i] is BuildScriptPackedMode)
                    {
                        settings.ActivePlayerDataBuilderIndex = i;
                        break;
                    }
                }
                AddressableAssetSettings.BuildPlayerContent(out var addressesResult);
                if (addressesResult != null && !string.IsNullOrEmpty(addressesResult.Error))
                    throw new Exception("Addressables 构建失败: " + addressesResult.Error);
                WriteStatus($"Addressables 完成: {addressesResult?.OutputPath}");

                // 5. BuildPlayer -> APK
                var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
                if (scenes.Length == 0) throw new Exception("没有启用的场景");
                var outDir = Path.Combine(ProjectRoot, "Build/Android");
                Directory.CreateDirectory(outDir);
                var apkPath = Path.Combine(outDir, $"Slashfruit_{PlayerSettings.bundleVersion}.apk");
                if (File.Exists(apkPath)) File.Delete(apkPath);

                WriteStatus("开始 BuildPlayer -> " + apkPath);
                var options = new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = apkPath,
                    target = BuildTarget.Android,
                    targetGroup = BuildTargetGroup.Android,
                    options = BuildOptions.None,
                };
                var report = BuildPipeline.BuildPlayer(options);
                var summary = report.summary;
                WriteStatus($"BuildPlayer 结束: result={summary.result}, errors={summary.totalErrors}, size={summary.totalSize / (1024f * 1024f):F1}MB, time={summary.totalTime}");
                if (summary.result != BuildResult.Succeeded)
                    throw new Exception("BuildPlayer 失败: " + summary.result);

                WriteStatus("SUCCESS: " + apkPath);
            }
            finally
            {
                // 6. 恢复自定义 AndroidManifest
                if (manifestDisabled && File.Exists(manifestBak))
                {
                    if (File.Exists(manifestAbs)) File.Delete(manifestAbs);
                    File.Move(manifestBak, manifestAbs);
                    AssetDatabase.ImportAsset(ManifestAssetPath, ImportAssetOptions.ForceUpdate);
                    WriteStatus("已恢复自定义 AndroidManifest");
                }
            }
        }
    }
}
#endif