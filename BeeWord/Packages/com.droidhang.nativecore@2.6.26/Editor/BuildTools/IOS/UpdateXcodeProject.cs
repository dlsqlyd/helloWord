using System;
using System.Collections.Generic;
using DHEditor.DHLogin.AddPluginForXcode;
using UnityEngine;
using System.IO;
using ChillyRoom.UnityEditor.iOS.Xcode;
using UnityEditor;
using Debug = UnityEngine.Debug;

namespace DHEditor.DHLogin
{
    public static class UpdateXcodeProject
    {
        public static void CheckNativeCoreValid()
        {
            IAddPluginForXcodeProjectCompiler.Check();
            AppleIdForXcode.IAddPluginForXcodeProjectCompiler.Check();
            ApplePayForXcode.IAddPluginForXcodeProjectCompiler.Check();
            AppsflyerForXcode.IAddPluginForXcodeProjectCompiler.Check();
            BuglyForXcode.IAddPluginForXcodeProjectCompiler.Check();
            DhAicsForXcode.IAddPluginForXcodeProjectCompiler.Check();
            DHCommonForXcode.IAddPluginForXcodeProjectCompiler.Check();
            DhGameCommunityForXcode.IAddPluginForXcodeProjectCompiler.Check();
            FacebookPluginForXcode.IAddPluginForXcodeProjectCompiler.Check();
            RemoteNotificationForXcode.IAddPluginForXcodeProjectCompiler.Check();
            ShuMeiForXcode.IAddPluginForXcodeProjectCompiler.Check();

            Debug.Log("项目侧在Editor代码的任意位置调用此函数，防止宏定义未启用造成打包错误");
        }

        //[PostProcessBuild(9999)]
        public static void UpdateBuild(BuildTarget buildTarget, string pathToBuiltProject)
        {
            if (buildTarget != BuildTarget.iOS)
            {
                return;
            }

            var buildSettings = IOSBuildEditor.ReadIOSBuildSettings();
            IOSBuildSettings.BuildSetting buildSetting = buildSettings.defaultBuildSetting;
            foreach (var iosBuildSetting in buildSettings.BuildSettings)
            {
                if (iosBuildSetting.bundleId == Application.identifier)
                {
                    buildSetting = iosBuildSetting;
                    break;
                }
            }

            if (buildSetting == null)
            {
                throw new ArgumentNullException("");
            }

            List<IAddPluginForXcodeProject> plugins = new List<IAddPluginForXcodeProject>()
            {
                new ShuMeiForXcode(),
                new AppleIdForXcode(),
                new ApplePayForXcode(),
                new FacebookPluginForXcode(),
                new DhGameCommunityForXcode(),
                new DhAicsForXcode(),
                new AppsflyerForXcode(),
                new RemoteNotificationForXcode(),
                new DHCommonForXcode(),
                new BuglyForXcode(),
            };

            string projectPath = PBXProject.GetPBXProjectPath(pathToBuiltProject);
            var project = new PBXProject();
            project.ReadFromFile(projectPath);

            var targetName = string.Empty;
            var targetGuid = string.Empty;

#if UNITY_2019_3_OR_NEWER
            targetName = "Unity-iPhone";
            targetGuid = project.GetUnityFrameworkTargetGuid();
#else
            targetName = PBXProject.GetUnityTargetName();
            targetGuid = project.TargetGuidByName(targetName);
#endif

            #region AddFrameworkAndBuildFile & AddBuildProperty

            AddFrameworkAndBuildFile(plugins, buildSetting, project, targetGuid);

            AddBuildProperty(plugins, buildSetting, project, targetGuid);
            
            // save file
            project.WriteToFile(projectPath);

            #endregion

            UpdateInfoPList(plugins, pathToBuiltProject, buildSetting);

            UpdateCode(plugins, pathToBuiltProject, buildSetting);

            UpdateCapabilityInfo(plugins, projectPath, buildSetting, targetName);

            // write localization files
            var localizeFilePath = Path.Combine(IOSBuildEditor.GetSettingPath(), buildSetting.nativeLocalizeDir);
            NativeLocale.AddLocalizedStringsIOS(projectPath, pathToBuiltProject, localizeFilePath);
        }

        private static void AddFrameworkAndBuildFile(List<IAddPluginForXcodeProject> plugins,
            IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            foreach (var plugin in plugins)
            {
                plugin.AddFrameworkAndBuildFile(buildSettings, project, targetGuid);
            }
        }

        /// <summary>
        /// 添加build属性
        /// project.AddBuildProperty(targetGuid, "OTHER_LDFLAGS", "-lxml2");
        /// project.SetBuildProperty(targetGuid, "CLANG_ENABLE_MODULES", "YES");
        /// project.SetBuildProperty(targetGuid, "ENABLE_BITCODE", "NO");
        /// project.AddBuildProperty(targetGuid, "OTHER_LDFLAGS", "-ObjC");
        /// </summary>
        /// <param name="plugins"></param>
        /// <param name="buildSettings"></param>
        /// <param name="project"></param>
        /// <param name="targetGuid"></param>
        private static void AddBuildProperty(List<IAddPluginForXcodeProject> plugins,
            IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            // some plugins not support bit code
            project.SetBuildProperty(targetGuid, "ENABLE_BITCODE", "YES");
            Debug.Log($"ENABLE_BITCODE is YES");

            // added swift language version
            project.SetBuildProperty(targetGuid, "SWIFT_VERSION", "5.0");
            Debug.Log($"SWIFT_VERSION is 5.0");


            foreach (var plugin in plugins)
            {
                plugin.AddBuildProperty(buildSettings, project, targetGuid);
            }
        }

        private static void UpdateCapabilityInfo(List<IAddPluginForXcodeProject> plugins, string projectPath,
            IOSBuildSettings.BuildSetting buildSettings, string targetName)
        {
            //添加Capability
            var manager = new ProjectCapabilityManager(projectPath, "droidhang.entitlements", targetName);

            foreach (var plugin in plugins)
            {
                plugin.UpdateCapabilityInfo(manager, buildSettings);
            }

            manager.WriteToFile();
        }

        /// <summary>
        /// add plist
        /// rootDict.SetString("NSCalendarsUsageDescription", "AD may access Calendars");
        /// rootDict.SetString("NSPhotoLibraryUsageDescription", "AD may access PhotoLibrary");
        /// rootDict.SetString("NSCameraUsageDescription", "Some ad content may access camera to take picture.");
        /// rootDict.SetString("NSMotionUsageDescription", "Some ad content may require access to accelerometer for interactive ad experience.");
        /// rootDict.SetString("NSLocationWhenInUseUsageDescription", "Some ad content may access location when in use usage.");
        /// rootDict.SetString("NSMicrophoneUsageDescription", "Some ad content may access microphone.");
        /// rootDict.SetString("NSLocationAlwaysUsageDescription", "Some ad content may access location.");
        /// 添加google的配置
        /// rootDict.SetString("GADApplicationIdentifier", "ca-app-pub-8925442094833727~3801903279");
        /// </summary>
        /// <param name="plugins"></param>
        /// <param name="projectPath"></param>
        /// <param name="buildSettings"></param>
        private static void UpdateInfoPList(List<IAddPluginForXcodeProject> plugins, string projectPath,
            IOSBuildSettings.BuildSetting buildSettings)
        {
            // Get plist
            string plistPath = projectPath + "/Info.plist";
            PlistDocument plist = new PlistDocument();
            plist.ReadFromString(File.ReadAllText(plistPath));
            // Get root
            PlistElementDict rootDict = plist.root;

            //设置应用名字
            rootDict.SetString("CFBundleDisplayName", buildSettings.appDisplayName);

            foreach (var plugin in plugins)
            {
                plugin.UpdateInfoPList(rootDict, buildSettings);
            }

            // Write to file
            File.WriteAllText(plistPath, plist.WriteToString());
        }

        /// <summary>
        /// 控制条件编译的启用，或修改xcode中的源码文件
        /// disable remote notifications
        /// string preprocessorPath = pathToBuiltProject + "/Classes/Preprocessor.h";
        /// string text = File.ReadAllText(preprocessorPath);
        /// text = text.Replace("#define UNITY_USES_REMOTE_NOTIFICATIONS 1", "#define UNITY_USES_REMOTE_NOTIFICATIONS 0");
        /// File.WriteAllText(preprocessorPath, text);
        /// </summary>
        /// <param name="plugins"></param>
        /// <param name="pathToBuiltProject"></param>
        /// <param name="buildSettings"></param>
        private static void UpdateCode(List<IAddPluginForXcodeProject> plugins, string pathToBuiltProject,
            IOSBuildSettings.BuildSetting buildSettings)
        {
            string preprocessorPath = pathToBuiltProject +
                                      "/Libraries/com.droidhang.nativecore/Plugins/iOS/DroidHangPreprocessor.h";
            string text = File.ReadAllText(preprocessorPath);

            text = text.Replace("#define DH_BUILD_WITH_UNITY 0", "#define DH_BUILD_WITH_UNITY 1");

            if (buildSettings.isOrientationPortrait)
            {
                text = text.Replace("#define GAME_ORIENTATION_PORTRAIT 0", "#define GAME_ORIENTATION_PORTRAIT 1");
            }

            foreach (var plugin in plugins)
            {
                text = plugin.UpdateCode(text, buildSettings);
            }

            File.WriteAllText(preprocessorPath, text);
        }
    }
}