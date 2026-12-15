using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DHEditor.DHLogin
{
    public static class IOSBuildEditor
    {
        private const string SettingsAssetPath = "Assets/DroidHang/Build";
        private const string SettingsFileName = "IOSBuildSettings.asset";

        public static string GetSettingPath()
        {
            return SettingsAssetPath;
        }

        [MenuItem("Tools/DHU3DCore/Create IOS Build Settings")]
        public static void ShowChangeDevAccountWindow()
        {
            //EditorWindow.GetWindow(typeof(IOSBuildEditor));

            CreateBuildSettings();
        }

        private static void CreateBuildSettings()
        {
            Debug.Log($"{Application.dataPath}");

            string filePath = Path.Combine(SettingsAssetPath, SettingsFileName);
            if (File.Exists(filePath))
            {
                var iosBuildSettings = AssetDatabase.LoadAssetAtPath<IOSBuildSettings>(filePath);
            }
            else
            {
                var iosBuildSettings = ScriptableObject.CreateInstance<IOSBuildSettings>();

                PrepareDirectory(SettingsAssetPath);
                
                AssetDatabase.CreateAsset(iosBuildSettings, filePath);
                EditorUtility.SetDirty(iosBuildSettings);
            }
        }

        public static IOSBuildSettings ReadIOSBuildSettings()
        {
            string filePath = Path.Combine(SettingsAssetPath, SettingsFileName);
            IOSBuildSettings iosBuildSettings = null;
            if (File.Exists(filePath))
            {
                iosBuildSettings = AssetDatabase.LoadAssetAtPath<IOSBuildSettings>(filePath);
            }

            return iosBuildSettings;
        }

        private static void PrepareDirectory(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }
        
    }
}