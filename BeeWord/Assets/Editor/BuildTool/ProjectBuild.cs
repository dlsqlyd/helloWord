#if false  // [disabled] 依赖 AssetGraph/WeChatWASM/ToolSet 的旧打包工具，已整体注解
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
#if BEEWORD_DH_ONLINE
using DH.Asset;
using DH.Asset.Editor;
#else
using TaskBenchmark = DHFramework.Benchmark;
#endif
using DHEditor.Toolset;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build.Player;
using UnityEngine;
using UnityEngine.AssetGraph;
using Debug = UnityEngine.Debug;
using Model = UnityEngine.AssetGraph.DataModel.Version2;
using System.Reflection;
using System.Text;
using DHFramework;
using TMPro;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.Build;
using UnityEngine.ResourceManagement.Util;
using AddressableAssetGroup = UnityEditor.AddressableAssets.Settings.AddressableAssetGroup;
using HybridCLR.Editor.Installer;
using UnityEngine.ResourceManagement.ResourceProviders;
using WeChatWASM;

namespace DH.Tool
{
    public static class ProjectBuild
    {
        public static readonly string DllBuildPath =
            $"{Application.dataPath.Replace("Assets", null)}/DllBuild";
        
        private static readonly string LogTag = "[dhinfo] [ProjectBuild] ";
        private static readonly string ErrorLogTag = "[dherror] [ProjectBuild] ";

        /// <summary>
        /// Asset Graph 分组配置根目录
        /// </summary>
        private static readonly string GroupGraphRoot = "Assets/AssetGraph/Flow/Import/Manually";

        private static void Info(string description)
        {
            Debug.Log($"{LogTag} {description}");
        }

        private static void Error(string description)
        {
            Debug.Log($"{ErrorLogTag} {description}");
        }
        
        private static void PrepareDirectory(string dirName)
        {
            if (!Directory.Exists(dirName))
            {
                Directory.CreateDirectory(dirName);
            }
        }

        private static void CompileDll(string buildDir, BuildTarget target)
        {
            var group = BuildPipeline.GetBuildTargetGroup(target);

            ScriptCompilationSettings scriptCompilationSettings = new ScriptCompilationSettings();
            scriptCompilationSettings.group = group;
            scriptCompilationSettings.target = target;
            PrepareDirectory(buildDir);
            ScriptCompilationResult scriptCompilationResult = PlayerBuildInterface.CompilePlayerScripts(scriptCompilationSettings, buildDir);
            foreach (var ass in scriptCompilationResult.assemblies)
            {
                Info($"compile assemblies:{ass}");
            }
        }
        
        [MenuItem("Tools/构建/PrepareAssets")]
        private static void PrepareAssets()
        {
            EditorUserBuildSettings.buildAppBundle = true;
#if BEEWORD_DH_ONLINE
#if !UNITY_WEBGL && !WECHAT_MINI
            DHHybridCLR.Editor.BuildPipeline.BuildPipeline.CheckHCLRInstall();
#endif
            
            if (Directory.Exists(DHAssetsConfig.ReadOnlyPath))
            {
                Directory.Delete(DHAssetsConfig.ReadOnlyPath, true);
            }
#endif

            bool isReleaseMode = IsReleaseMode();
            if (ExecutionEnvironment.InBatchMode)
            {
                var targetGroup = BuildTargetGroup.Unknown;
#if UNITY_ANDROID
                targetGroup = BuildTargetGroup.Android;
#elif UNITY_IOS
                targetGroup = BuildTargetGroup.iOS;
#endif
                if (targetGroup != BuildTargetGroup.Unknown)
                {
                    var defineSymbols = PlayerSettings.GetScriptingDefineSymbolsForGroup(targetGroup);
                    var symbolArray = new List<string>(defineSymbols.Split(';'));
                    if (!isReleaseMode)
                    {
                        if (targetGroup == BuildTargetGroup.Android) //暂时在安卓上加上
                        {
                            if (!symbolArray.Contains("MANAGED_DEVICEINFO"))
                            {
                                symbolArray.Add("MANAGED_DEVICEINFO");
                            }
                        }
                    
                        if (!symbolArray.Contains("DEBUG"))
                        {
                            symbolArray.Add("DEBUG");
                        }
                    
                        if (!symbolArray.Contains("DH_DEBUG"))
                        {
                            symbolArray.Add("DH_DEBUG");
                        }
                    }
                    else
                    {
                        symbolArray.Remove("DEBUG");
                        symbolArray.Remove("DH_DEBUG");
                        symbolArray.Remove("MANAGED_DEVICEINFO");
                    }

                    PlayerSettings.SetScriptingDefineSymbolsForGroup(targetGroup, string.Join(";", symbolArray));
                }
            }

            SetGameConfig(isReleaseMode);

            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ETC2;
            AssetDatabase.Refresh();
        }

        private static bool IsContainSymbol(string[] symbolArray, string symbol)
        {
            bool contain = false;

            foreach (var s in symbolArray)
            {
                if (s.Equals(symbol))
                {
                    contain = true;
                    break;
                }
            }
            
            return contain;
        }

        private static void ValidateGroupGraph(string file)
        {
            var yaml = File.ReadAllText(file);
            var nodes = System.Text.RegularExpressions.Regex.Matches(yaml,
                @"(?m)^\s*m_className:\s*([^,\r\n]+,\s*[^,\r\n]+)");
            if (nodes.Count == 0 || yaml.Contains("m_allConnections: []"))
                throw new BuildFailedException("分组配置为空或不完整，请从版本库恢复 " + file);
            foreach (System.Text.RegularExpressions.Match node in nodes)
            {
                var name = node.Groups[1].Value.Trim();
                var type = Type.GetType(name, false);
                if (type == null || type.IsAbstract || !typeof(UnityEngine.AssetGraph.Node).IsAssignableFrom(type)
                    || type.GetConstructor(Type.EmptyTypes) == null)
                    throw new BuildFailedException($"分组节点不可用，已停止刷新 {file} {name}");
            }
        }

        private static void PrepareAddressableSetting(bool isCheck)
        {
            using (new TaskBenchmark("Addressable分组"))
            {
                var fileInfos = Directory.GetFiles(GroupGraphRoot, "*.asset",
                    SearchOption.TopDirectoryOnly);
                // ConfigGraph.OnEnable removes unresolved nodes. Check every file before loading any graph.
                if (fileInfos.Length == 0)
                    throw new BuildFailedException("未找到分组配置 " + GroupGraphRoot);
                foreach (var file in fileInfos)
                    ValidateGroupGraph(file);

                if (!AddressableAssetSettingsDefaultObject.GetSettings(true))
                    throw new BuildFailedException("无法创建 Addressables 设置。");

                foreach (var file in fileInfos)
                {
                    var graph = AssetDatabase.LoadAssetAtPath<Model.ConfigGraph>(file);
                    if (!graph)
                        throw new BuildFailedException("加载分组配置失败 " + file);
                    var result = AssetGraphUtility.ExecuteGraph(graph);
                    if (result.IsAnyIssueFound)
                        throw new BuildFailedException(file + " " + string.Join(" / ", result.Issues.Select(x => x.Reason)));
                }
            }
            if (isCheck)
            {
                var settings = AddressableAssetSettingsDefaultObject.GetSettings(false);
                using (new TaskBenchmark("冗余依赖分析"))
                {
                    var rule = new CheckBundleDupeDependenciesV2();
                    try
                    {
                        rule.CheckUISprite += RuleOnCheckUISprite;
                        rule.ClearGroupData(settings);
                        rule.ClearAnalysis();
                        rule.RefreshAnalysis(settings);
                        rule.FixIssues(settings);
                    }
                    finally
                    {
                        rule.CheckUISprite -= RuleOnCheckUISprite;
                    }

                    SetDupGroup(settings,CheckBundleDupeDependenciesV2.GroupName);
                }

                using (new TaskBenchmark("移除未使用的Group"))
                { 
                    AddressableHelper.RemoveMissingGroupReferences(settings);
                }

                using (new TaskBenchmark("移除未使用的Label"))
                {
                    HashSet<string> usedLabels = new HashSet<string>();
                    foreach (AddressableAssetGroup assetGroup in settings.groups)
                    {
                        foreach (AddressableAssetEntry entry in assetGroup.entries)
                        {
                            foreach (string label in entry.labels)
                                usedLabels.Add(label);
                        }
                    }

                    HashSet<string> unused = new HashSet<string>(settings.GetLabels());
                    unused.RemoveWhere(l => usedLabels.Contains(l));
                    if (unused.Count > 0)
                    {
                        foreach (string s in unused)
                            settings.RemoveLabel(s, false);
                    }
                }
            }
        }
        
        [MenuItem("Tools/构建/清除UIReference的资源")]
        private static void ClearUIReferenceRes()
        {
            using (new TaskBenchmark("清除UIReference的资源"))
            {
                FieldInfo editorFontRef = typeof(TMP_FontAsset).GetField("m_SourceFontFile_EditorRef", BindingFlags.NonPublic | BindingFlags.Instance);
                
                var basePath = Path.GetFullPath(".") + "/";
                basePath = DHUtility.Path.GetRegularPath(basePath);
            
                //处理拼UI时引用的字体
                var fontAssetsPath = Directory.GetFiles(Path.Combine(Application.dataPath, "GameRes/fonts/tmp/default"),
                    "*.asset", SearchOption.AllDirectories);

                foreach (var path in fontAssetsPath)
                {
                    var regularPath = DHUtility.Path.GetRegularPath(path);
                    var filePath = regularPath.Replace(basePath, string.Empty);
                    filePath = DHUtility.Path.GetRegularPath(filePath);
                
                    TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(filePath);
                    if (fontAsset)
                    {
                        if (editorFontRef != null)
                        {
                            editorFontRef.SetValue(fontAsset, null);
                        }
                        
                        fontAsset.atlasPopulationMode = AtlasPopulationMode.Static;
                        fontAsset.ClearFontAssetData(true);
                    }
                }
            
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
        }

        private static string[] GetBuildScenes()
        {
            List<string> scenes = new List<string>();
            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (!scene.enabled)
                {
                    continue;
                }

                scenes.Add(scene.path);
            }

            return scenes.ToArray();
        }

        /// <summary>
        /// 导出AndroidStudio工程或者Xcode工程
        /// </summary>
        private static void ExportProject()
        {
            var outputPath = ExecutionEnvironment.InBatchMode ? ExecutionEnvironment.NeoBuildDir : 
                Path.Combine(Path.GetFullPath("."),"LocalBuild");
            var buildMethod = ExecutionEnvironment.InBatchMode ? BatchBuildTools.BuildMethod.Neo : BatchBuildTools.BuildMethod.Local;
#if BEEWORD_DH_ONLINE
            DHHybridCLR.Editor.BuildPipeline.BuildPipeline.PrepareFcg();
#endif
#if UNITY_2022_1_OR_NEWER
            PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.FromBuildTargetGroup(EditorUserBuildSettings.selectedBuildTargetGroup),Il2CppCodeGeneration.OptimizeSpeed);
#else
            EditorUserBuildSettings.il2CppCodeGeneration = Il2CppCodeGeneration.OptimizeSpeed;
#endif
#if UNITY_ANDROID
            BuildPlayerOptions options = new BuildPlayerOptions()
            {
                scenes = GetBuildScenes(),
                locationPathName = outputPath,
                options = IsReleaseOrVsnMode() ? BuildOptions.None : BuildOptions.Development,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
            };

            using (new TaskBenchmark("导出AndroidStudio工程"))
            {
                BatchBuildTools.AndroidBatchBuild(buildMethod, options);
            }
#elif UNITY_IOS
            BuildPlayerOptions options = new BuildPlayerOptions()
            {
                scenes = GetBuildScenes(),
                locationPathName = outputPath,
                options = IsReleaseMode() ? BuildOptions.None : BuildOptions.Development,
                target = BuildTarget.iOS,
                targetGroup = BuildTargetGroup.iOS,
            };
            using (var bench = new TaskBenchmark("导出Xcode工程"))
            {
                BatchBuildTools.IosBatchBuild(buildMethod, options);
            }
#elif UNITY_WEBGL && Mr_MiNi
            WeChatMiniBuildProject(outputPath, buildMethod);

            string srcJsDir = Path.Combine(Application.dataPath, "MrSDK", "SDK-JS");
            string destJsDir = Path.Combine(WeChatWASM.WXConvertCore.config.ProjectConf.DST, "minigame");
            CopyMiniGameJsLibrary(srcJsDir, destJsDir);

            RemoveUselessJavaScriptCodeForMini();
#elif UNITY_WEBGL && WECHAT_MINI
            WeChatMiniBuildProject(outputPath, buildMethod);
#elif UNITY_WEBGL
            BuildPlayerOptions options = new BuildPlayerOptions()
            {
                scenes = GetBuildScenes(),
                locationPathName = outputPath,
                options = BuildOptions.Development,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL,
            };
            using (var bench = new Benchmark("WebGL打包"))
            {
                BatchBuildTools.WebGLBatchBuild(buildMethod, options, false);
            }
#endif
        }

        private static void RemoveUselessJavaScriptCodeForMini()
        {
#if UNITY_WEBGL && Mr_MiNi
            try
            {
                var gameJsFilePath = Path.Combine(WeChatWASM.WXConvertCore.config.ProjectConf.DST, "minigame", "game.js");
                Debug.Log($"[dhinfo] 小游戏构建: ====> RemoveUselessJavaScriptCodeForMini {gameJsFilePath}");

                
                var fileText = File.ReadAllLines(gameJsFilePath).ToList();

                var index = fileText.IndexOf("import { launchEventType, scaleMode } from './plugin-config';");
                fileText.Insert(index + 1, "import './dh-sdk';");

                index = -1;
                foreach (var line in fileText)
                {
                    index++;
                    if (line.Contains("preloadDataList: ["))
                    {
                        break;
                    }
                }

                index++;
                while (index >= 0 && !fileText[index].Contains(" ],"))
                {
                    var curLineText = fileText[index];
                    if (curLineText.Contains("assetsBundle/"))
                    {
                        fileText[index] = curLineText.Replace("assetsBundle/", "StreamingAssets/assetsBundle/");
                        index++;
                    }
                    else
                    {
                        fileText.RemoveAt(index);
                    }
                }
                File.WriteAllLines(gameJsFilePath, fileText);
            }
            catch (Exception e)
            {
                Debug.Log($"[dhinfo] 游戏构建出错: ====> {e.Message}");
                ExecutionEnvironment.EditorApplicationExit(-1);
            }
#endif
        }
        
        private static void CopyMiniGameJsLibrary(string src, string dest)
        {
            Debug.Log($"[dhinfo] 小游戏构建: ====> CopyMiniGameJsLibrary {src}, {dest}");
            
            try
            {
                if (!Directory.Exists(src))
                {
                    Debug.Log($"[dhinfo] 游戏构建出错: ====> 源目录不存在： {dest}");
                    ExecutionEnvironment.EditorApplicationExit(-1);
                    return;
                }

                if (!Directory.Exists(dest))
                {
                    Debug.Log($"[dhinfo] 游戏构建出错: ====> 目的目录不存在： {dest}");
                    ExecutionEnvironment.EditorApplicationExit(-1);
                    return;
                }
                
                foreach (string fls in Directory.GetFiles(src))
                {

                    FileInfo flinfo = new FileInfo(fls);
                    if (flinfo.Extension == ".meta")
                    {
                        continue;
                    }

                    flinfo.CopyTo(Path.Combine(dest, flinfo.Name), true);
                }
                
                foreach (string drs in Directory.GetDirectories(src))
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(drs);
                    CopyMiniGameJsLibrary(drs, Path.Combine(dest, dirInfo.Name));
                }
                
            }
            catch (Exception e)
            {
                Debug.Log($"[dhinfo] 游戏构建出错: ====> {e.Message}");
                ExecutionEnvironment.EditorApplicationExit(-1);
            }
        }

        private static void WeChatMiniBuildProject(string outputPath, BatchBuildTools.BuildMethod buildMethod)
        {
            WeChatWASM.WXConvertCore.Init();
            if (buildMethod == BatchBuildTools.BuildMethod.Neo)
            {
                var outputDir = ExecutionEnvironment.NeoOutputDir;
                outputPath = Path.Combine(outputDir, ExecutionEnvironment.TimeStamp);
                PrepareDirectory(outputPath);

                var outputDst = Path.Combine(Directory.GetCurrentDirectory(), outputPath);
                WeChatWASM.WXConvertCore.config.ProjectConf.DST = outputDst;
            }
            else
            {
                outputPath = Path.Combine(Application.dataPath.Replace("/Assets", ""), "Build/WeChatMiniGame");
                PrepareDirectory(outputPath);
                WeChatWASM.WXConvertCore.config.ProjectConf.DST = outputPath;
            }
            
            //剔除DH_DEBUG
            var scriptingDefines = PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.WebGL);
            if (IsReleaseMode())
            {
                var newScriptingDefines = scriptingDefines.Replace("DH_DEBUG", "");
                PlayerSettings.SetScriptingDefineSymbols(NamedBuildTarget.WebGL, newScriptingDefines);
            }

            PlayerSettings.stripEngineCode = true;
            PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.WebGL, ManagedStrippingLevel.High);

            Debug.Log($"[dhinfo] 小游戏输出目录: ====> { WeChatWASM.WXConvertCore.config.ProjectConf.DST}");

            try
            {
                BuildPlayerOptions options = new BuildPlayerOptions()
                {
                    scenes = GetBuildScenes(),
                    locationPathName = outputPath,
                    options = IsReleaseMode() ? BuildOptions.None : BuildOptions.Development,
                    target = BuildTarget.WebGL,
                    targetGroup = BuildTargetGroup.WebGL,
                };
                
                using (var bench = new Benchmark("WebGL打包"))
                {
                    BatchBuildTools.WebGLBatchBuild(buildMethod, options, true);
                }
                
                string sPath = Environment.GetEnvironmentVariable("PYTHONPATH");
                Debug.Log($"[dhinfo] 当前PYTHONPATH: ====> {sPath}");
                Environment.SetEnvironmentVariable("PYTHONPATH", "");
                
                sPath = Environment.GetEnvironmentVariable("PYTHONPATH");
                Debug.Log($"[dhinfo] 置空后的新PYTHONPATH: ====> {sPath}");

                var resultCode = WeChatWASM.WXConvertCore.DoExport(true);
                if (resultCode != 0)
                {
                    Debug.Log($"[dhinfo] 微信小游戏构建插件构建出错resultCode: ====> {resultCode}");
                    ExecutionEnvironment.EditorApplicationExit(-1);
                    return;
                }
#if !UNITY_EDITOR && (WECHAT_MINI || Mr_MiNi)

                string audioDirName = "sound";
                WxBatchBuildTools.ExportAudioAssets($"GameRes/{audioDirName}", WeChatWASM.WXConvertCore.config.ProjectConf.DST, audioDirName);
#endif
                if (buildMethod == BatchBuildTools.BuildMethod.Neo)
                {
#if UNITY_EDITOR_OSX
                    var newMonoPath = "/Library/Frameworks/Mono.framework/Versions/Current/Commands/mono";
                    var oldMonoPath = WXAssetsTextTools.MONO_PATH;
                    WXAssetsTextTools.MONO_PATH = newMonoPath;
#endif
                    
                    WXAssetsTextTools.CompressText((success, msg) =>
                    {
                        if (success)
                        {
                            Debug.Log("微信压缩纹理转换完成！");
                            //ExecutionEnvironment.EditorApplicationExit(0);
                        }
                        else
                        {
                            Debug.Log($"[dhinfo] 小游戏构建出错: 微信压缩纹理转换失败====> {msg}");
                            ExecutionEnvironment.EditorApplicationExit(-1);
                        }

                    }, null, null, false, false);
                }

            }
            catch (Exception e)
            {
                Debug.Log($"[dhinfo] 小游戏构建出错: ====> {e.Message}");
                ExecutionEnvironment.EditorApplicationExit(-1);
            }
            
            //reset
            PlayerSettings.SetScriptingDefineSymbols(NamedBuildTarget.WebGL, scriptingDefines);
        }

        //构建完成后，处理微信小游戏的js文件修改
        private static void PostBuildReplaceGameJsFieldValue(string output)
        {
#if UNITY_WEBGL && (WECHAT_MINI || Mr_MiNi)

            try
            {
                var gameJsFilePath = Path.Combine(output, "minigame", "game.js");
                var fileText = File.ReadAllLines(gameJsFilePath).ToList();
                for (int i = 0; i < fileText.Count; i++)
                {
                    var line = fileText[i];
                    if (line.Contains(" DATA_FILE_SIZE:"))
                    {
                        var webglMinPath = Path.Combine(output, "webgl-min");
                        if (Directory.Exists(webglMinPath))
                        {
                            var allFiles = Directory.GetFiles(webglMinPath);
                            var  unitywebFilePath = allFiles.First(x => x.Contains(".webgl.data.unityweb.bin.txt"));
                            if (!string.IsNullOrEmpty(unitywebFilePath))
                            {
                                FileInfo fileInfo = new FileInfo(unitywebFilePath);
                                fileText[i] = $"    DATA_FILE_SIZE: {fileInfo.Length},";
                            }
                        }
                    }
                    
                    
                }

                File.WriteAllLines(gameJsFilePath, fileText);
            }
            catch (Exception e)
            {
                Debug.Log($"[dhinfo] 游戏构建出错: ====> {e.Message}");
                ExecutionEnvironment.EditorApplicationExit(-1);
            }
#endif
        }
        
        
        [MenuItem("Tools/构建/编译链接库")]
        public static void CompileCurrentTargetDll()
        {
            CompileDll(DllBuildPath,EditorUserBuildSettings.activeBuildTarget);
        }

        [MenuItem("Tools/构建/刷新Addressable Group(不检查重复资源)")]
        public static void RefreshAssetGroup()
        {
            PrepareAddressableSetting(false);
            // EditorUtility.SetDirty(true);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        //  [MenuItem("Tools/构建/刷新Addressable Group(检查重复资源)")]
        // public static void RefreshAssetGroup2()
        // {
        //     PrepareAddressableSetting(true);
        //     // EditorUtility.SetDirty(true);
        //     AssetDatabase.SaveAssets();
        //     AssetDatabase.Refresh();
        // }

        /// <summary>
        /// 构建整包
        /// </summary>
        [MenuItem("Tools/构建/构建整包")]
        public static void BuildFull()
        {
#if BEEWORD_DH_ONLINE
            if (DHHybridCLR.Editor.BuildPipeline.BuildPipeline.IsEnableHybridCLR())
            {
                var controller = new InstallerController();
                if (!controller.HasInstalledHybridCLR())
                {
                    Debug.Log($"[dhinfo][BuildPipeline::CheckHCLRInstall] Start Install");
                    controller.InstallDefaultHybridCLR();
                }
            }
#endif
            BuildAssets(true);
            ExportProject();
        }

        /// <summary>
        /// 构建AssetBundle
        /// </summary>
#if BEEWORD_DH_ONLINE
        [MenuItem("Tools/构建/构建热更新资源")]
#endif
        public static void BuildAssetBundle()
        {
            BuildAssets(false);
        }
        
        public static void BuildAssets(bool buildFullApk)
        {
#if !BEEWORD_DH_ONLINE
            if (!buildFullApk)
                throw new BuildFailedException("热更新资源构建需要 BEEWORD_DH_ONLINE 和 DH.Asset 工具链。");
#endif
            PrepareAssets();

#if BEEWORD_DH_ONLINE
            //使用工具检查重复资源， 不再使用自动处理。 （自动处理会导致分包结果不可控，从而引起非必要的更新）
            //更严重的问题，因为自动处理的二次加工， 后续根本没办法通过回退来 保证不更新某个包
            PrepareAddressableSetting(false); 
            
            ClearUIReferenceRes();
            PlayerSettings.SplashScreen.show = false;
            var content = new DroidHangAddressableBuildContent();
            // Build addressable
            AddressableAssetSettingsDefaultObject.Settings = content.Settings;
            
            if (Directory.Exists(DroidHangAddressableConfig.LocalCachePath))
            {
                Directory.Delete(DroidHangAddressableConfig.LocalCachePath, true);
            }
            
            using (new TaskBenchmark("SBP构建AssetBundle"))
            {
                var settings = AddressableAssetSettingsDefaultObject.Settings;
                for(int index = 0;index < settings.DataBuilders.Count;index++)
                {
#if UNITY_WEBGL && WECHAT_MINI
                    if (settings.DataBuilders[index] is WebChatCustomBuildScriptPackedMode)
#else
                    if (settings.DataBuilders[index] is CustomBuildScriptPackedMode)
#endif
                    {
                        settings.ActivePlayerDataBuilderIndex = index;
                        break;
                    }
                }
                
                AddressableAssetSettings.BuildPlayerContent(out var result);
                if (!string.IsNullOrEmpty(result.Error))
                {
                    Error($"构建AssetBundle失败，失败原因:{result.Error}，路径：{result.Duration}, outPath：{result.OutputPath}");
                    ExecutionEnvironment.EditorApplicationExit(-1);
                    return;
                }
            }

            using (new TaskBenchmark("AssetBundle后处理"))
            {
#if !UNITY_WEBGL && !WECHAT_MINI
                DHHybridCLR.Editor.BuildPipeline.BuildPipeline.BeforeBuild();
#endif
                content.PostProcessContent(null,buildFullApk);
            }
#endif
        }

        private static bool IsReleaseMode()
        {
            string mode = ExecutionEnvironment.GetCommandLineParam("-mode");
            return mode.Contains("release");
        }

        private static bool IsReleaseOrVsnMode()
        {
            string mode = ExecutionEnvironment.GetCommandLineParam("-mode");
            return mode.Contains("release") || mode.Contains("vsn");
        }
        
        /// <summary>
        /// 创建或修改游戏gameconfig文件
        /// </summary>
        static void SetGameConfig(bool enableRelease)
        {
            var configAsset = Resources.Load<StartupLauncherConfig>("StartupLauncherConfig");
            if (configAsset == null)
            {
                Debug.LogError("StartupLauncherConfig 未找到");
                return;
            }

            configAsset.EnableRelease = enableRelease;

            Debug.Log($"[ProjectBuild:SetGameConfig] 游戏配置文件: EnableRelease: {configAsset.EnableRelease}");
            EditorUtility.SetDirty(configAsset);
            AssetDatabase.SaveAssets();
        }
        
        private static bool RuleOnCheckUISprite(string assetPath)
        {
            return assetPath.Contains("ui/img") && assetPath.EndsWith(".png",StringComparison.Ordinal);
        }
        
        private static void SetDupGroup(AddressableAssetSettings aaSettings, string groupName,bool includeAddress = false)
        {
            var group = aaSettings.FindGroup(groupName);
            if (!group)
                group = aaSettings.CreateGroup(groupName, false, false, false, null, typeof(ContentUpdateGroupSchema), typeof(BundledAssetGroupSchema));

            foreach (var schema in group.Schemas)
            {
                var assetSchema = schema as BundledAssetGroupSchema;
                if (assetSchema != null)
                {
                    assetSchema.IncludeInBuild = true;
                    assetSchema.UseAssetBundleCrc = false;
                    assetSchema.IncludeAddressInCatalog = includeAddress;
                    assetSchema.IncludeLabelsInCatalog = false;
                    assetSchema.IncludeGUIDInCatalog = false;
                    assetSchema.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackTogetherByLabel;
                    assetSchema.BundleNaming = BundledAssetGroupSchema.BundleNamingStyle.NoHash;
                    assetSchema.InternalBundleIdMode =
                        BundledAssetGroupSchema.BundleInternalIdMode.GroupGuid;
                    assetSchema.Compression = BundledAssetGroupSchema.BundleCompressionMode.LZ4;
                    assetSchema.InternalIdNamingMode = BundledAssetGroupSchema.AssetNamingMode.GUID;
                    ForceSetProvider(assetSchema);
                }
            }
        }
        
        private static void ForceSetProvider(BundledAssetGroupSchema schema)
        {
            var type = schema.GetType();
            bool dirty = false;

#if UNITY_WEBGL || !BEEWORD_DH_ONLINE
            if (schema.AssetBundleProviderType.Value != typeof(AssetBundleProvider))
            {
                var assetBundleProviderProp = type.GetField("m_AssetBundleProviderType",BindingFlags.Instance | BindingFlags.NonPublic);
                var assetBundleProvider = new SerializedType()
                {
                    Value = typeof(AssetBundleProvider)
                };
                assetBundleProviderProp?.SetValue(schema,assetBundleProvider);
                dirty = true;
            }

            if (schema.BundledAssetProviderType.Value != typeof(BundledAssetProvider))
            {
                var bundledProviderProp = type.GetField("m_BundledAssetProviderType",BindingFlags.Instance | BindingFlags.NonPublic);
                var bundledProvider = new SerializedType()
                {
                    Value = typeof(BundledAssetProvider)
                };
                bundledProviderProp?.SetValue(schema,bundledProvider);
                dirty = true;
            }

            schema.UseAssetBundleCache = false;
            schema.BundleNaming = BundledAssetGroupSchema.BundleNamingStyle.AppendHash;
#else
            if (schema.AssetBundleProviderType.Value != typeof(DHAssetBundleProvider))
            {
                var assetBundleProviderProp = type.GetField("m_AssetBundleProviderType",BindingFlags.Instance | BindingFlags.NonPublic);
                var assetBundleProvider = new SerializedType()
                {
                    Value = typeof(DHAssetBundleProvider)
                };
                assetBundleProviderProp?.SetValue(schema,assetBundleProvider);
                dirty = true;
            }

            if (schema.BundledAssetProviderType.Value != typeof(DHBundledAssetProvider))
            {
                var bundledProviderProp = type.GetField("m_BundledAssetProviderType",BindingFlags.Instance | BindingFlags.NonPublic);
                var bundledProvider = new SerializedType()
                {
                    Value = typeof(DHBundledAssetProvider)
                };
                bundledProviderProp?.SetValue(schema,bundledProvider);
                dirty = true;
            }

            schema.UseAssetBundleCache = true;
            schema.BundleNaming = BundledAssetGroupSchema.BundleNamingStyle.NoHash;
#endif
           
            

            if (dirty)
            {
                EditorUtility.SetDirty(schema);
            }
        }
    }
}

#endif  // [disabled]
