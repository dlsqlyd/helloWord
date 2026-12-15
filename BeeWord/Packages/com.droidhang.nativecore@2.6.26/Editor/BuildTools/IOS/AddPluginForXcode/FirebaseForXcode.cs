using System;
using ChillyRoom.UnityEditor.iOS.Xcode;
using UnityEngine;
using  System.IO;

namespace DHEditor.DHLogin.AddPluginForXcode
{
    public class FirebaseForXcode : IAddPluginForXcodeProject
    {
        public static class IAddPluginForXcodeProjectCompiler
        {
            public static void Check()
            {
                Debug.Log("Check FirebaseForXcode");
            }
        }

        public void AddFileToBuild(IOSBuildSettings.BuildSetting buildSettings,PBXProject project, string pathToBuiltProject, string targetGuid)
        {
            
        }
        
        public void AddFrameworkAndBuildFile(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {

        }

        public void AddBuildProperty(IOSBuildSettings.BuildSetting buildSettings, PBXProject project, string targetGuid)
        {
            if (!buildSettings.enableFirebase)
            {
                return;
            }

            project.AddBuildProperty(targetGuid,"OTHER_LDFLAGS","-ObjC");
        }

        public void UpdateInfoPList(PlistElementDict rootDict, IOSBuildSettings.BuildSetting buildSettings)
        {

        }

        public string UpdateCode(string preprocessorCode, IOSBuildSettings.BuildSetting buildSettings)
        {
            if (buildSettings.enableFirebase)
            {
                preprocessorCode = preprocessorCode.Replace("#define DH_USE_FIREBASE 0", "#define DH_USE_FIREBASE 1");
            }
            else
            {
                preprocessorCode = preprocessorCode.Replace("#define DH_USE_FIREBASE 1", "#define DH_USE_FIREBASE 0");
            }
            
            return preprocessorCode;
        }

        public void UpdateCapabilityInfo(ProjectCapabilityManager manager, IOSBuildSettings.BuildSetting buildSettings)
        {
            
        }
    }
}