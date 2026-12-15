using ChillyRoom.UnityEditor.iOS.Xcode;
using UnityEngine;

namespace DHEditor.DHLogin.AddPluginForXcode
{
    public class BuglyForXcode : IAddPluginForXcodeProject
    {
        public static class IAddPluginForXcodeProjectCompiler
        {
            public static void Check()
            {
                Debug.Log("Check BuglyForXcode");
            }
        }
        
        public void AddFrameworkAndBuildFile(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            if (buildSettings.enableAppflyer)
            {
                
            }
        }

        public void AddBuildProperty(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            if (buildSettings.debugBugly && buildSettings.enableBugly)
            {
                project.SetBuildProperty(targetGuid,"GCC_ENABLE_OBJC_EXCEPTIONS","YES");
            }
        }

        public void UpdateInfoPList(PlistElementDict rootDict, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableBugly)
            {
                rootDict.SetString("BuglyAppIDString", buildSettings.buglyAppId);
                rootDict.SetString("BuglyAppKeyString", buildSettings.buglyAppKey);
            }
        }

        public string UpdateCode(string preprocessorCode, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableBugly && buildSettings.enableBugly)
            {
                preprocessorCode = preprocessorCode.Replace("#define DH_USE_BUGLY 0", "#define DH_USE_BUGLY 1");
            }

            if (buildSettings.debugBugly)
            {
                preprocessorCode = preprocessorCode.Replace("#define DH_DEBUG_BUGLY 0", "#define DH_DEBUG_BUGLY 1");
            }
            
            return preprocessorCode;
        }

        public void UpdateCapabilityInfo(ProjectCapabilityManager manager, IOSBuildSettings.BuildSetting buildSettings)
        {
            
        }
    }
}