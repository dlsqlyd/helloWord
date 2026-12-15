using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System;
using System.Reflection;


namespace Slot.Editor
{
    public static class MajiaTools
    {
        public static void CollectScriptFileName()
        {
            _CollectScriptFileName("Assets/Scripts/Game", "Game");
            _CollectScriptFileName("Assets/Scripts/Data", "Data");        
        }

        private static void _CollectScriptFileName(string scriptPath, string keyName)
        {
            var scriptTemps = EditorHelper.GetAssetPathsWithSuffix(scriptPath, ".cs");
            string col = "";
            foreach (var path in scriptTemps)
            {
                string fileName = Path.GetFileName(path);
                col += fileName + "\n";
            }
            string filtFile =  string.Format("Assets/StreamingAssets/{0}.txt", keyName);
            File.WriteAllText(filtFile, col);
        }

        public static void ReplaceScriptFileName()
        {
            Dictionary<string, string> filterMap = ReadFilter();
            // Dictionary<string, long> oldLocalId = ReadLocalFileId();
            Debug.Log("begin replace");
            _ReplaceScriptFileName("Assets/Scripts/Game", filterMap);
            _ReplaceScriptFileName("Assets/Scripts/Data", filterMap);
            Dictionary<string, string> tempfilterMap = new Dictionary<string, string>();
            foreach(var item in filterMap)
            {
                if (!item.Key.Equals(item.Value))
                    tempfilterMap.Add(item.Key.Replace(".cs", ""), item.Value.Replace(".cs", ""));
            }
            _ReplaceScriptText("Assets/Scripts/Game", tempfilterMap);
            _ReplaceScriptText("Assets/Scripts/Data", tempfilterMap);
            // Dictionary<string, long> newLocalId = ReadLocalFileId();

            // Dictionary<long, long> oldToNewLocalId = new Dictionary<long, long>();
            // foreach (var item in oldLocalId)
            // {
            //     long tempKey = (long)item.Value;
            //     long tempValue = (long)newLocalId[item.Key];
            //     if (tempKey != tempValue)
            //         oldToNewLocalId.Add(tempKey, tempValue);
            // }
            // ReplaceFileId(oldToNewLocalId);
            Debug.Log("end replace");
        }

        private static void ReplaceFileId(Dictionary<long, long>  oldToNewLocalId)
        {
            var prefabs = EditorHelper.GetAssetPathsWithSuffix("Assets/GameRes/prefabs/ui", ".prefab");
            foreach (var path in prefabs)
            {
                var templateStr = File.ReadAllText(path);
                foreach (var item in oldToNewLocalId)
                {
                    templateStr.Replace(string.Format("{fileID: {0}}", item.Key), string.Format("{fileID: {0}}", item.Value));
                }
                File.WriteAllText(path, templateStr);
            }
        }


        private static void _ReplaceScriptText(string scriptPath, Dictionary<string, string> filterMap)
        {
            Debug.Log("!!!Replace Script Text scriptPath = " + scriptPath);
            var scriptTemps = EditorHelper.GetAssetPathsWithSuffix(scriptPath, ".cs");
             
            string col = "";
            foreach (var path in scriptTemps)
            {
                var templateStr = _ReplaceOneScriptText(path, filterMap);          
                File.WriteAllText(path, templateStr);
            }
        }

        private static string _ReplaceOneScriptText(string oneScriptPath, Dictionary<string, string> filterMap)
        {
            var allLine = File.ReadAllText(oneScriptPath);
            string fileName = Path.GetFileName(oneScriptPath);     
            foreach (var item in filterMap)
            {
                allLine = allLine.Replace(item.Key, item.Value);
            }
            return allLine;

        }
        private static void _ReplaceScriptFileName(string scriptPath, Dictionary<string, string> filterMap)
        {
            Debug.Log("+++Replace Script file name scriptPath = " + scriptPath);
            var scriptTemps = EditorHelper.GetAssetPathsWithSuffix(scriptPath, ".cs");
            foreach (var path in scriptTemps)
            {
                string fileName = Path.GetFileName(path);
                if (filterMap.ContainsKey(fileName) && !fileName.Equals(filterMap[fileName]))
                {
                    File.Move(path, path.Replace(fileName, filterMap[fileName]));
                    File.Move(path + ".meta", path.Replace(fileName, filterMap[fileName]) + ".meta");
                    File.Delete(path);
                    File.Delete(path + ".meta");
                }
            }
        }

        private static  Dictionary<string, string> ReadFilter()
        {
            string filePath = "Assets/StreamingAssets/FilterClass.txt";
            var allLine = File.ReadAllLines(filePath);
            Dictionary<string, string> filterMap = new Dictionary<string, string>();

            Dictionary<string, string> tempMap = new Dictionary<string, string>();

            foreach (string templine in allLine)
            {
                string[] keys = templine.Split(',');
                if (keys.Length >= 2)
                {
                    filterMap.Add(keys[0].Trim(), keys[1].Trim());
                    tempMap.Add(keys[1].Trim(), keys[0].Trim());
                }
            }
            tempMap.Clear();
            return filterMap;
        }

        private static Dictionary<string, long> ReadLocalFileId()
        {
            var dDll = new Dictionary<string, long>();
            var monoBehaviours = Resources.FindObjectsOfTypeAll<MonoScript>();
            foreach (var m in monoBehaviours)
            {
                if (m == null || m.GetClass() == null)
                    continue;
                var path = AssetDatabase.GetAssetPath(m);
                string fileName = Path.GetFileName(path);
                if (path.StartsWith("Assets/Scripts/Game") || path.StartsWith("Assets/Scripts/Data"))//dll所在目录 过滤条件等
                {
                    string guid;
                    long fid;
                    AssetDatabase.TryGetGUIDAndLocalFileIdentifier(m, out guid, out fid);
                    if (fid != 11500000)
                        dDll.Add(fileName, fid);
                }
            }
            return dDll;
        }
    }
}