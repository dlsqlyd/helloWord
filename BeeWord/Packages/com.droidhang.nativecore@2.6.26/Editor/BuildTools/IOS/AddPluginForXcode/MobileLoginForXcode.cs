using System;
using ChillyRoom.UnityEditor.iOS.Xcode;
using UnityEngine;
using  System.IO;

namespace DHEditor.DHLogin.AddPluginForXcode
{
    public class MobileLoginForXcode :IAddPluginForXcodeProject
    {
        public static class IAddPluginForXcodeProjectCompiler
        {
            public static void Check()
            {
                Debug.Log("Check MobileLoginForXcode");
            }
        }

        public void AddFrameworkAndBuildFile(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {

        }

        public void AddBuildProperty(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            if (!buildSettings.enableMobileLogin)
            {
                return;
            }

            project.AddBuildProperty(targetGuid,"OTHER_LDFLAGS","-ObjC");
            project.AddBuildProperty(targetGuid,"OTHER_LDFLAGS","-fprofile-instr-generate");
        }

        public void UpdateInfoPList(PlistElementDict rootDict, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (!buildSettings.enableMobileLogin)
            {
                return;
            }
            
            rootDict.SetString("WYyidunBusinessID",buildSettings.yedunAppId);
        }

        public string UpdateCode(string preprocessorCode, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableMobileLogin)
            {
                preprocessorCode = preprocessorCode.Replace("#define DH_USE_WYNTES 0", "#define DH_USE_WYNTES 1");
            }
            else
            {
                preprocessorCode = preprocessorCode.Replace("#define DH_USE_WYNTES 1", "#define DH_USE_WYNTES 0");
            }
            
            return preprocessorCode;
        }

        public void UpdateCapabilityInfo(ProjectCapabilityManager manager, IOSBuildSettings.BuildSetting buildSettings)
        {
            
        }
    }
}