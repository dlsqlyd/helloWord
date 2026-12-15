using ChillyRoom.UnityEditor.iOS.Xcode;
using UnityEngine;

namespace DHEditor.DHLogin.AddPluginForXcode
{
    /// <summary>
    /// 客服系统，权限设置
    /// </summary>
    public class DhAicsForXcode : IAddPluginForXcodeProject
    {
        public static class IAddPluginForXcodeProjectCompiler
        {
            public static void Check()
            {
                Debug.Log("Check DhAicsForXcode");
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
            if (!buildSettings.enableAICS)
            {
                return;
            }
            
            rootDict.SetString("NSCameraUsageDescription", "访问相机以拍照");
            rootDict.SetString("NSLocationUsageDescription", "允许定位以把位置保存到照片中");
            rootDict.SetString("NSLocationWhenInUseUsageDescription", "允许定位以把位置保存到照片中");
            rootDict.SetString("NSPhotoLibraryUsageDescription", "访问相册以选择照片");

            //设置字体路径
            var fontResPath = rootDict.CreateArray("UIAppFonts");
            fontResPath.AddString("RNSDKResource.bundle/iconfont.ttf");
        }

        public string UpdateCode(string preprocessorCode, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableAICS)
            {
                preprocessorCode = preprocessorCode.Replace("#define DH_USE_AICS 0", "#define DH_USE_AICS 1");
            }
            
            return preprocessorCode;
        }

        public void UpdateCapabilityInfo(ProjectCapabilityManager manager, IOSBuildSettings.BuildSetting buildSettings)
        {
            
        }
    }
}