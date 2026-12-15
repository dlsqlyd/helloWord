using ChillyRoom.UnityEditor.iOS.Xcode;
using UnityEngine;

namespace DHEditor.DHLogin.AddPluginForXcode
{
    public class AppleIdForXcode : IAddPluginForXcodeProject
    {
        public static class IAddPluginForXcodeProjectCompiler
        {
            public static void Check()
            {
                Debug.Log("Check AppleIdForXcode");
            }
        }

        public void AddFrameworkAndBuildFile(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            if (buildSettings.enableAppleId)
            {
                //添加Apple Id 登录依赖
                // pod auto add now
                //project.AddFrameworkToProject(targetGuid, "AuthenticationServices.framework", false);
            }
        }

        public void AddBuildProperty(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            
        }

        public void UpdateInfoPList(PlistElementDict rootDict, IOSBuildSettings.BuildSetting buildSettings)
        {
            
        }

        public string UpdateCode(string preprocessorCode, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableAppleId)
            {
                preprocessorCode = preprocessorCode.Replace("#define DH_USE_APPLE_ID_LOGIN 0", "#define DH_USE_APPLE_ID_LOGIN 1");
            }

            return preprocessorCode;
        }

        public void UpdateCapabilityInfo(ProjectCapabilityManager manager, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableAppleId)
            {
                //添加apple id 登录Capability
                manager.AddSignInWithApple();
            }
        }
    }
}
