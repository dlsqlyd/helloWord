using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Slot.Editor
{
    public class UIStateSpriteLegalityCheckTool : EditorWindow
    {
        #region Field

        private const string PrefabDirectoryPath = "Assets/GameRes/prefabs";

        private static readonly Dictionary<string, PrefabRefInfo> PrefabUIStateRefInfoDic = new Dictionary<string, PrefabRefInfo>();
        
        private float _scrollY;

        #endregion

        public static void OpenWindow()
        {
            var window = GetWindow<UIStateSpriteLegalityCheckTool>();
            window.titleContent = new GUIContent($"使用了UIState组件的界面");
            
            PrefabUIStateRefInfoDic.Clear();
            
            try
            {
                if (!CheckingPrefab())
                {
                    window.Close();
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                window.Close();
                EditorUtility.ClearProgressBar();
                throw;
            }
        }
        
        private void OnGUI()
        {
            _scrollY = GUILayout.BeginScrollView(new Vector2(0, _scrollY)).y;

            foreach (var prefabRefInfo in PrefabUIStateRefInfoDic.Values)
            {
                EditorGUI.indentLevel = 0;

                var content = $"{prefabRefInfo.PrefabName}";
                prefabRefInfo.IsFoldOut = EditorGUILayout.Foldout(prefabRefInfo.IsFoldOut, content);

                if (prefabRefInfo.IsFoldOut)
                {
                    EditorGUILayout.ObjectField(prefabRefInfo.Prefab, typeof(GameObject), false);
                    foreach (var nodePath in prefabRefInfo.UIStateNodeList)
                    {
                        EditorGUI.indentLevel = 1;

                        EditorGUILayout.Foldout(false, nodePath);
                    }
                }
            }
            
            GUILayout.EndScrollView();
        }

        #region Method

        /// <summary>
        /// 检查预制体引用
        /// </summary>
        /// <returns></returns>
        private static bool CheckingPrefab()
        {
            var allPrefabGuidArray = AssetDatabase.FindAssets("t:Prefab", new[] { PrefabDirectoryPath });
            var length = allPrefabGuidArray.Length;
            if (length <= 0)
            {
                return false;
            }

            for (var i = 0; i < length; i++)
            {
                var prefabPath = AssetDatabase.GUIDToAssetPath(allPrefabGuidArray[i]);

                var process = (i + 1f) / length;
                if (EditorUtility.DisplayCancelableProgressBar("检查预制体", prefabPath, process))
                {
                    EditorUtility.ClearProgressBar();
                    return false;
                }

                if (string.IsNullOrEmpty(prefabPath))
                {
                    continue;
                }

                var prefabGo = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefabGo == null)
                {
                    continue;
                }

                var prefabName = Path.GetFileName(prefabPath);
                var nodeInfo = new NodeInfo(prefabGo);
                CheckPrefabNode(prefabGo, nodeInfo);
            }

            // AllPrefabRefInfoList.AddRange(PrefabTextureRefInfoDic.Values);
            // AllPrefabRefInfoList.Sort((a, b) => a.PrefabName.CompareTo(b.PrefabName));
            EditorUtility.ClearProgressBar();
            return true;
        }
        
        /// <summary>
        /// 检查预制体节点
        /// </summary>
        /// <param name="prefabName"></param>
        /// <param name="nodeInfo"></param>
        private static void CheckPrefabNode(GameObject prefab, NodeInfo nodeInfo)
        {
            if (PrefabUtility.IsAnyPrefabInstanceRoot(nodeInfo.Node))
            {
                return;
            }
            
            if (nodeInfo.Node.TryGetComponent<UIState>(out var graphic) && graphic != null)
            {
                var hasImageModule = false;
                foreach (var module in graphic.states)
                {
                    foreach (var imageModule in module.imageModules)
                    {
                        var spriteAddress = imageModule.spriteAddressable;
                        var curSpriteAddress = GetSpriteAddressablePath(imageModule.sprite);

                        if (!string.Equals(spriteAddress, curSpriteAddress))
                        {
                            hasImageModule = true;
                            break;
                        }
                    }

                    if (hasImageModule)
                    {
                        break;
                    }
                }

                if (hasImageModule)
                {
                    RecordTextureRefInfo(graphic, prefab, nodeInfo);
                }
            }
            
            // 递归检查子节点
            for (var i = 0; i < nodeInfo.Node.transform.childCount; i++)
            {
                var childNode = nodeInfo.Node.transform.GetChild(i).gameObject;
                var childNodeInfo = new NodeInfo(childNode);
                childNodeInfo.SetPath(nodeInfo.GetPath());
                CheckPrefabNode(prefab, childNodeInfo);
            }
        }
        
        private static string GetSpriteAddressablePath(Sprite sprite)
        {
            var path = AssetDatabase.GetAssetPath(sprite);
            if (path.Contains("/bgs/")) //大图
            {
                return path.Replace("Assets/GameRes/", "");
            }
            else //图集
            {
                var directory = Path.GetDirectoryName(path);
                directory = directory.Replace("Assets/GameRes/", "") + ".spriteatlas";
                var file = Path.GetFileNameWithoutExtension(path);
                return $"{directory}[{file}]";
            }
        }
        
        /// <summary>
        /// 记录图片引用信息
        /// </summary>
        /// <param name="graphic"></param>
        /// <param name="prefabName"></param>
        /// <param name="nodeInfo"></param>
        private static void RecordTextureRefInfo(UIState graphic, GameObject prefab, NodeInfo nodeInfo)
        {
            if (!PrefabUIStateRefInfoDic.TryGetValue(prefab.name, out var refInfo))
            {
                refInfo = new PrefabRefInfo(prefab);
                PrefabUIStateRefInfoDic[prefab.name] = refInfo;
            }

            refInfo.AddNode(PrefabRefCheckType.UIState, string.Empty, nodeInfo);
        }

        #endregion
        
    }
}