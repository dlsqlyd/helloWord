using ChillyRoom.UnityEditor.iOS.Xcode;
using UnityEngine;

namespace DHEditor.DHLogin.AddPluginForXcode
{
    public class AppsflyerForXcode : IAddPluginForXcodeProject
    {
        public static class IAddPluginForXcodeProjectCompiler
        {
            public static void Check()
            {
                Debug.Log("Check AppsflyerForXcode");
            }
        }
        
        public void AddFrameworkAndBuildFile(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            if (buildSettings.enableAppflyer)
            {
                // auto added by pod
                /*project.AddFrameworkToProject(targetGuid, "AdSupport.framework", false);
                project.AddFrameworkToProject(targetGuid, "iAd.framework", false);
                project.AddFrameworkToProject(targetGuid, "AdServices.framework", true);*/
            }
        }

        public void AddBuildProperty(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            
        }

        public void UpdateInfoPList(PlistElementDict rootDict, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableAppflyer)
            {
                rootDict.SetString("AppsflyerDevKey", buildSettings.appsflyerDevKey);
                rootDict.SetString("AppleAppId", buildSettings.appleAppId);
            }
        }

        public string UpdateCode(string preprocessorCode, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableAppflyer)
            {
                preprocessorCode = preprocessorCode.Replace("#define DH_USE_APPFLYER 0", "#define DH_USE_APPFLYER 1");
            }
            
            return preprocessorCode;
        }

        public void UpdateCapabilityInfo(ProjectCapabilityManager manager, IOSBuildSettings.BuildSetting buildSettings)
        {
            
        }
    }
}