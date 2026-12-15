using ChillyRoom.UnityEditor.iOS.Xcode;
using UnityEngine;

namespace DHEditor.DHLogin.AddPluginForXcode
{
    public class ApplePayForXcode : IAddPluginForXcodeProject
    {
        public static class IAddPluginForXcodeProjectCompiler
        {
            public static void Check()
            {
                Debug.Log("Check ApplePayForXcode");
            }
        }
        
        public void AddFrameworkAndBuildFile(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            if (buildSettings.enableApplePay)
            {
                //添加支付
                // auto added by pod
                //project.AddFrameworkToProject(targetGuid, "StoreKit.framework", false);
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
            if (buildSettings.enableApplePay)
            {
                preprocessorCode = preprocessorCode.Replace("#define DH_USE_DHPAY 0", "#define DH_USE_DHPAY 1");
            }
            
            return preprocessorCode;
        }

        public void UpdateCapabilityInfo(ProjectCapabilityManager manager, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableApplePay)
            {
                //添加inApp purchase 内购Capability
                manager.AddInAppPurchase();
            }
        }
    }
}