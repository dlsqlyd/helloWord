using ChillyRoom.UnityEditor.iOS.Xcode;
using UnityEngine;

namespace DHEditor.DHLogin.AddPluginForXcode
{
    /// <summary>
    /// 游戏社区设置
    /// </summary>
    public class DhGameCommunityForXcode : IAddPluginForXcodeProject
    {
        public static class IAddPluginForXcodeProjectCompiler
        {
            public static void Check()
            {
                Debug.Log("Check DhGameCommunityForXcode");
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
            if (!buildSettings.enableCommunity)
            {
                return;
            }
            
            rootDict.SetString("NSPhotoLibraryUsageDescription", "社区系统访问相册，用以选择照片");
            rootDict.SetString("NSCameraUsageDescription", "社区录制视频、拍照需要,访问相机权限");
            rootDict.SetString("NSPhotoLibraryAddUsageDescription", "玩家保存社区图片时需要访问此权限");
        }

        public string UpdateCode(string preprocessorCode, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableCommunity)
            {
                preprocessorCode = preprocessorCode.Replace("#define DH_USE_SOCIAL 0", "#define DH_USE_SOCIAL 1");
            }
            
            return preprocessorCode;
        }

        public void UpdateCapabilityInfo(ProjectCapabilityManager manager, IOSBuildSettings.BuildSetting buildSettings)
        {
            
        }
    }
}