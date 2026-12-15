using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Editor
{
    public class PrefabRefTextureCheckTool : EditorWindow
    {
        #region Field

        private const string PrefabDirectoryPath = "Assets/GameRes/prefabs";

        /// <summary>
        /// 预制体的图集引用信息字典
        /// key：预制体名称。value：图集引用信息
        /// </summary>
        private static readonly Dictionary<string, PrefabRefInfo> PrefabTextureRefInfoDic =
            new Dictionary<string, PrefabRefInfo>();

        /// <summary>
        /// 所有预制体的图集引用信息列表
        /// </summary>
        private static readonly List<PrefabRefInfo> AllPrefabRefInfoList = new List<PrefabRefInfo>();

        private float _scrollY;
        
        private static string targetTexGuid;

        #endregion
        
        #region Method

        [MenuItem("Assets/贴图引用信息", true)]
        private static bool JudgeTexture()
        {
            var selectObj = Selection.activeObject;
            if (selectObj is Texture texture)
            {
                return true;
            }
            return false;
        }

        [MenuItem("Assets/贴图引用信息", false)]
        private static void OpenWindow()
        {
            var targetTex = Selection.activeObject as Texture;
            if (targetTex == null)
            {
                return;
            }
            
            var texPath = AssetDatabase.GetAssetPath(targetTex);
            targetTexGuid = AssetDatabase.GUIDFromAssetPath(texPath).ToString();
            
            var window = GetWindow<PrefabRefTextureCheckTool>();
            window.titleContent = new GUIContent($"{targetTex.name} 引用信息");
            
            PrefabTextureRefInfoDic.Clear();
            AllPrefabRefInfoList.Clear();
            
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

            foreach (var prefabTextureRefInfo in AllPrefabRefInfoList)
            {
                EditorGUI.indentLevel = 0;

                var content = $"{prefabTextureRefInfo.PrefabName}";
                prefabTextureRefInfo.IsFoldOut = EditorGUILayout.Foldout(prefabTextureRefInfo.IsFoldOut, content);

                if (prefabTextureRefInfo.IsFoldOut)
                {
                    EditorGUILayout.ObjectField(prefabTextureRefInfo.Prefab, typeof(GameObject), false);
                    foreach (var refInfoItem in prefabTextureRefInfo.RefNodeDic)
                    {
                        EditorGUI.indentLevel = 1;

                        var atlasRefIsFoldout = prefabTextureRefInfo.AtlasFoldoutDic[refInfoItem.Key];
                        var contentLv2 = $"引用节点数量：{refInfoItem.Value.Count}";
                        atlasRefIsFoldout = EditorGUILayout.Foldout(atlasRefIsFoldout, contentLv2);
                        prefabTextureRefInfo.AtlasFoldoutDic[refInfoItem.Key] = atlasRefIsFoldout;

                        if (atlasRefIsFoldout)
                        {
                            foreach (var node in refInfoItem.Value)
                            {
                                EditorGUI.indentLevel = 3;

                                EditorGUILayout.Foldout(false, node.GetPath());
                            }
                        }
                    }
                }
            }
            
            GUILayout.EndScrollView();
        }

        #endregion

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

            AllPrefabRefInfoList.AddRange(PrefabTextureRefInfoDic.Values);
            AllPrefabRefInfoList.Sort((a, b) => a.PrefabName.CompareTo(b.PrefabName));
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
            
            if (nodeInfo.Node.TryGetComponent<Graphic>(out var graphic) && graphic != null)
            {
                RecordTextureRefInfo(graphic, prefab, nodeInfo);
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
        
        /// <summary>
        /// 记录图片引用信息
        /// </summary>
        /// <param name="graphic"></param>
        /// <param name="prefabName"></param>
        /// <param name="nodeInfo"></param>
        private static void RecordTextureRefInfo(Graphic graphic, GameObject prefab, NodeInfo nodeInfo)
        {
            var referencedTexture = graphic.mainTexture;
            if (referencedTexture == null)
            {
                return;
            }

            var texturePath = AssetDatabase.GetAssetPath(referencedTexture);
            var textureGuid = AssetDatabase.AssetPathToGUID(texturePath);

            if (!textureGuid.Equals(targetTexGuid))
            {
                return;
            }

            if (!PrefabTextureRefInfoDic.TryGetValue(prefab.name, out var refInfo))
            {
                refInfo = new PrefabRefInfo(prefab);
                PrefabTextureRefInfoDic[prefab.name] = refInfo;
            }

            refInfo.AddNode(PrefabRefCheckType.Texture, referencedTexture.name, nodeInfo);
        }

        #endregion
        
    }
}