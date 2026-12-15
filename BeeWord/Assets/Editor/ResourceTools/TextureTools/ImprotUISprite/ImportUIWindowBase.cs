using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

namespace Slot.Editor
{
    public class ImportUIWindowBase : EditorWindow
    {
        protected virtual string savePathKey { get { return ""; } }
        protected virtual string unityResPath { get { return ""; } }

        private string pngPath;
        private List<string> moduleList = new List<string>();

        private void OnEnable()
        {
            pngPath = PlayerPrefs.GetString(savePathKey, "");
            ReadModuleList();
        }

        private void OnGUI()
        {
            DrawTop();
            DrawExportList();
        }

        private void DrawTop()
        {
            GUILayout.Space(18);
            GUILayout.Label("选择png路径");

            GUILayout.Space(2);
            GUILayout.TextField(pngPath, GUILayout.Width(300));

            GUILayout.Space(2);
            if (GUILayout.Button("选择路径", GUILayout.Width(110)))
            {
                var openPath = EditorUtility.OpenFolderPanel("选择png路径", pngPath, "");
                if (openPath.CompareTo("") != 0)
                {
                    pngPath = openPath;
                    PlayerPrefs.SetString(savePathKey, pngPath);
                    ReadModuleList();
                }
            }
        }

        private void ReadModuleList()
        {
            moduleList.Clear();
            if (string.IsNullOrEmpty(pngPath))
            {
                return;
            }
            var dirInfo = new DirectoryInfo(pngPath);
            var subDirs = dirInfo.GetDirectories();
            foreach (var dir in subDirs)
            {
                var dirName = dir.Name;
                moduleList.Add(dirName);
            }
        }

        private void DrawExportList()
        {
            GUILayout.Space(30);
            GUILayout.Label("选择导入");

            var index = 0;
            foreach (var moduleName in moduleList)
            {
                if (index == 0)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Space(10);
                }

                if (GUILayout.Button(moduleName, GUILayout.Width(150), GUILayout.Height(25)))
                {
                    OnClickExportModule(moduleName);
                }

                index++;
                if (index == 5)
                {
                    index = 0;
                    GUILayout.EndHorizontal();
                }
            }

            if (index > 0)
            {
                GUILayout.EndHorizontal();
            }
        }

        private void OnClickExportModule(string moduleName)
        {
            if (string.IsNullOrEmpty(pngPath))
            {
                EditorUtility.DisplayDialog("提示", "导入路径不正确", "ok");
                return;
            }

            EditorUtility.DisplayProgressBar("提示", "正在导入ui资源...", 1);

            var pngs = Directory.GetFiles(pngPath + "/" + moduleName, "*.png", SearchOption.AllDirectories);
            string unityModuleDirPath = unityResPath + "/" + moduleName;
            EditorHelper.EnsureDirection(unityModuleDirPath);
            var unitys = EditorHelper.GetAssetPathsWithSuffix(unityModuleDirPath, ".png");

            // 导入png资源
            for (var i = 0; i < pngs.Length; i++)
            {
                string pngPath = pngs[i].Replace("\\", "/");
                string destPath = unityModuleDirPath + "/" + Path.GetFileName(pngPath);

                if (File.Exists(destPath))
                {
                    var destMd5 = EditorHelper.GetFileMD5(destPath);
                    var sourceMd5 = EditorHelper.GetFileMD5(pngPath);
                    if (destMd5 != sourceMd5)
                    {
                        File.Delete(destPath);
                        File.Copy(pngPath, destPath);
                    }
                }
                else
                {
                    File.Copy(pngPath, destPath);
                }
            }

            // 删除unity中冗余的资源
            for (var i = 0; i < unitys.Count; i++)
            {
                var unityPath = unitys[i];
                var fileName = Path.GetFileName(unityPath);
                var checkPath = pngPath + "/" + moduleName + "/" + fileName;
                if (!File.Exists(checkPath))
                {
                    File.Delete(unityPath);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.ClearProgressBar();
            EditorUtility.DisplayDialog("提示", "导入完成", "ok");
        }
    }
}
