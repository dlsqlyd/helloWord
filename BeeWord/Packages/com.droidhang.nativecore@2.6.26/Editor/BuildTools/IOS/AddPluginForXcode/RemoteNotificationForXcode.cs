using ChillyRoom.UnityEditor.iOS.Xcode;
using UnityEngine;

namespace DHEditor.DHLogin.AddPluginForXcode
{
    public class RemoteNotificationForXcode : IAddPluginForXcodeProject
    {
        public static class IAddPluginForXcodeProjectCompiler
        {
            public static void Check()
            {
                Debug.Log("Check RemoteNotificationForXcode");
            }
        }
        
        public void AddFrameworkAndBuildFile(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            
        }

        public void AddBuildProperty(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            
        }

        public void UpdateInfoPList(PlistElementDict rootDict, IOSBuildSettings.BuildSetting buildSettings)
        {
            
        }

        public string UpdateCode(string preprocessorCode, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableRemoteNotification)
            {
                preprocessorCode = preprocessorCode.Replace("#define DH_USE_NOTIFICATION 0", "#define DH_USE_NOTIFICATION 1");
            }
            
            return preprocessorCode;
        }

        public void UpdateCapabilityInfo(ProjectCapabilityManager manager, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (!buildSettings.enableRemoteNotification)
            {
                return;
            }
            
            manager.AddPushNotifications(buildSettings.remoteNotificationDebugMode);
            manager.AddBackgroundModes(BackgroundModesOptions.RemoteNotifications);
        }
    }
}