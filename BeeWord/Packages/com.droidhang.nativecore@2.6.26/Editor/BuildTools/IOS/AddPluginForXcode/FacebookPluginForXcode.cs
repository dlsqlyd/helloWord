using ChillyRoom.UnityEditor.iOS.Xcode;
using UnityEngine;

namespace DHEditor.DHLogin.AddPluginForXcode
{
    public class FacebookPluginForXcode : IAddPluginForXcodeProject
    {
        public static class IAddPluginForXcodeProjectCompiler
        {
            public static void Check()
            {
                Debug.Log("Check FacebookPluginForXcode");
            }
        }
        
        public void AddFrameworkAndBuildFile(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            if (buildSettings.enableFB)
            {
                //添加FB依赖
                // auto added by facebook kit pod
                //project.AddFrameworkToProject(targetGuid, "Accelerate.framework", false);
            }
        }

        public void AddBuildProperty(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            if (!buildSettings.enableFB)
            {
                return;
            }
            
            // auto added by facebook kit pod
            /*project.AddBuildProperty(targetGuid, "OTHER_LDFLAGS", "-force_load $(PROJECT_DIR)/Frameworks/com.droidhang.nativecore/Plugins/iOS/FBSDKCoreKit.framework/FBSDKCoreKit");
            project.AddBuildProperty(targetGuid, "OTHER_LDFLAGS", "-force_load $(PROJECT_DIR)/Frameworks/com.droidhang.nativecore/Plugins/iOS/FBSDKLoginKit.framework/FBSDKLoginKit");*/
        }

        public void UpdateInfoPList(PlistElementDict rootDict, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableFB)
            {
                string fbAppId = buildSettings.facebookAppId;
                
                //添加fb配置
                PlistElementArray urlTypes = rootDict.CreateArray("CFBundleURLTypes");
                PlistElementDict dic = urlTypes.AddDict();
                PlistElementArray urlSchemes = dic.CreateArray("CFBundleURLSchemes");
                urlSchemes.AddString($"fb{buildSettings.facebookAppId}");
                rootDict.SetString("FacebookAppID", buildSettings.facebookAppId);
                rootDict.SetString("FacebookDisplayName", buildSettings.facebookDisplayName);
                
                //启用自动统计
                rootDict.SetBoolean("FacebookAdvertiserIDCollectionEnabled", true);
                rootDict.SetBoolean("FacebookAutoLogAppEventsEnabled", true);

                urlTypes = rootDict.CreateArray("LSApplicationQueriesSchemes");
                urlTypes.AddString("fbapi");
                urlTypes.AddString("fbapi20130214");
                urlTypes.AddString("fbapi20130410");
                urlTypes.AddString("fbapi20130702");
                urlTypes.AddString("fbapi20131010");
                urlTypes.AddString("fbapi20131219");
                urlTypes.AddString("fbapi20140410");
                urlTypes.AddString("fbapi20140116");
                urlTypes.AddString("fbapi20150313");
                urlTypes.AddString("fbapi20150629");
                urlTypes.AddString("fbapi20160328");
                urlTypes.AddString("fb-messenger-share-api");
                urlTypes.AddString("fbauth2");
                urlTypes.AddString("fbshareextension");
            }
        }

        public string UpdateCode(string preprocessorCode, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableFB)
            {
                preprocessorCode = preprocessorCode.Replace("#define DH_USE_FB_LOGIN 0", "#define DH_USE_FB_LOGIN 1");
            }
            
            return preprocessorCode;
        }

        public void UpdateCapabilityInfo(ProjectCapabilityManager manager, IOSBuildSettings.BuildSetting buildSettings)
        {
            
        }
    }
}