using ChillyRoom.UnityEditor.iOS.Xcode;
using UnityEngine;

namespace DHEditor.DHLogin.AddPluginForXcode
{
    public class DHCommonForXcode : IAddPluginForXcodeProject
    {
        public static class IAddPluginForXcodeProjectCompiler
        {
            public static void Check()
            {
                Debug.Log("Check DHCommonForXcode");
            }
        }
        
        public void AddFrameworkAndBuildFile(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            // auto added by pod
            /*project.AddFrameworkToProject(targetGuid, "AppTrackingTransparency.framework", false);
            project.AddFrameworkToProject(targetGuid, "AdSupport.framework", false);*/
        }

        public void AddBuildProperty(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            
        }

        public void UpdateInfoPList(PlistElementDict rootDict, IOSBuildSettings.BuildSetting buildSettings)
        {
            rootDict.SetString("NSUserTrackingUsageDescription", buildSettings.iosAttRequestDesc);
        }

        public string UpdateCode(string preprocessorCode, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableAutoAtt)
            {
                preprocessorCode = preprocessorCode.Replace("#define DH_USE_AUTO_IOS_ATT 0", "#define DH_USE_AUTO_IOS_ATT 1");
            }
            
            return preprocessorCode;
        }

        public void UpdateCapabilityInfo(ProjectCapabilityManager manager, IOSBuildSettings.BuildSetting buildSettings)
        {
            
        }
    }
}