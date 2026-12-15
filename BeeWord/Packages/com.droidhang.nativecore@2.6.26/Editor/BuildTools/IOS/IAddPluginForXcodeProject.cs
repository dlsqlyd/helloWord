using ChillyRoom.UnityEditor.iOS.Xcode;
using UnityEngine;

namespace DHEditor.DHLogin
{
    public static class IAddPluginForXcodeProjectCompiler
    {
        public static void Check()
        {
            Debug.Log("Check IAddPluginForXcodeProjectCompiler");
        }

        public static void OutputLog(string log)
        {
            Debug.Log($"Plugin For Xcode ProjectCompiler : " + log);
        }
    }

    public interface IAddPluginForXcodeProject
    {
        /// <summary>
        /// 添加ios编译的依赖库，以及依赖源文件
        /// </summary>
        /// <param name="buildSettings"></param>
        /// <param name="project"></param>
        /// <param name="targetGuid"></param>
        void AddFrameworkAndBuildFile(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid);

        /// <summary>
        /// 可以添加buildSettings的设置
        /// project.AddBuildProperty(targetGuid, "OTHER_LDFLAGS", "-lxml2");
        /// project.SetBuildProperty(targetGuid, "CLANG_ENABLE_MODULES", "YES");
        /// project.SetBuildProperty(targetGuid, "ENABLE_BITCODE", "NO");
        /// project.AddBuildProperty(targetGuid, "OTHER_LDFLAGS", "-ObjC");
        /// </summary>
        /// <param name="buildSettings"></param>
        /// <param name="project"></param>
        /// <param name="targetGuid"></param>
        void AddBuildProperty(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid);

        /// <summary>
        /// 更新Xcode的info.plist文件
        /// </summary>
        /// <param name="rootDict"></param>
        /// <param name="buildSettings"></param>
        void UpdateInfoPList(PlistElementDict rootDict, IOSBuildSettings.BuildSetting buildSettings);

        /// <summary>
        /// 设置是否启用某一插件功能，会修改DroidHangPreprocessor.h文件中的条件编译
        /// </summary>
        /// <param name="preprocessorCode">生成的代码字符串</param>
        /// <param name="buildSettings"></param>
        /// <returns></returns>
        string UpdateCode(string preprocessorCode, IOSBuildSettings.BuildSetting buildSettings);

        /// <summary>
        /// 添加ios的 Capabilities
        /// </summary>
        /// <param name="manager"></param>
        /// <param name="buildSettings"></param>
        void UpdateCapabilityInfo(ProjectCapabilityManager manager, IOSBuildSettings.BuildSetting buildSettings);
    }
}