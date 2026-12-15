using ChillyRoom.UnityEditor.iOS.Xcode;
using UnityEngine;

namespace DHEditor.DHLogin.AddPluginForXcode
{
    public class ShuMeiForXcode: IAddPluginForXcodeProject
    {
        public static class IAddPluginForXcodeProjectCompiler
        {
            public static void Check()
            {
                Debug.Log("Check ShuMeiForXcode");
            }
        }
        
        public void AddFrameworkAndBuildFile(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            //添加数美依赖
            // auto added by droid hang common pod
           /* project.AddFrameworkToProject(targetGuid, "SystemConfiguration.framework", false);
            project.AddFrameworkToProject(targetGuid, "Security.framework", false);
            project.AddFrameworkToProject (targetGuid, "AdSupport.framework", false);
            project.AddFrameworkToProject (targetGuid, "CoreMotion.framework", false);
            var fileGuid = project.AddFile("usr/lib/libz.tbd", "Frameworks/libz.tbd", PBXSourceTree.Sdk);
            project.AddFileToBuild(targetGuid, fileGuid);
            fileGuid = project.AddFile("usr/lib/libsqlite3.0.tbd", "Frameworks/libsqlite3.0.tbd", PBXSourceTree.Sdk);
            project.AddFileToBuild(targetGuid, fileGuid);
            fileGuid = project.AddFile("usr/lib/libresolv.tbd", "Frameworks/libresolv.tbd", PBXSourceTree.Sdk);
            project.AddFileToBuild(targetGuid, fileGuid);*/
        }

        public void AddBuildProperty(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            
        }

        public void UpdateInfoPList(PlistElementDict rootDict, IOSBuildSettings.BuildSetting buildSettings)
        {
            //设置数美网络要求
            PlistElementDict shuMeiDict = rootDict.CreateDict("NSAppTransportSecurity");
            shuMeiDict.SetBoolean("NSAllowsArbitraryLoads", true);
            
            //设置数美参数
            PlistElementDict shuMeiArgsDic = rootDict.CreateDict("DroidHangShuMei");
            shuMeiArgsDic.SetString("DHShuMeiOrganization", buildSettings.shuMeiOrganization);
            shuMeiArgsDic.SetString("DHShuMeiAppId", buildSettings.shuMeiAppId);
            shuMeiArgsDic.SetString("DHShuMeiChannel", buildSettings.shuMeiChannel);
            shuMeiArgsDic.SetString("DHShuMeiPublicKey", buildSettings.shuMeiPublicKey);
        }

        public string UpdateCode(string preprocessorCode, IOSBuildSettings.BuildSetting buildSettings)
        {
            return preprocessorCode;
        }

        public void UpdateCapabilityInfo(ProjectCapabilityManager manager, IOSBuildSettings.BuildSetting buildSettings)
        {
            
        }
    }
}