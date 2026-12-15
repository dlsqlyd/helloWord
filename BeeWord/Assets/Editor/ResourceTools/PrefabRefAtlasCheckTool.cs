using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Editor
{
    internal enum PrefabRefCheckType
    {
        None,
        
        /// <summary>
        /// 图集
        /// </summary>
        Atlas,
        
        /// <summary>
        /// 贴图
        /// </summary>
        Texture,
        
        /// <summary>
        /// UIState组件
        /// </summary>
        UIState,
    }
    
    /// <summary>
    /// 检查预制体引用的图集情况（排除公共图集）
    /// </summary>
    public class PrefabRefAtlasCheckTool : EditorWindow
    {
        #region Field

        private const string AtlasDirectoryPath = "Assets/GameRes/ui/img";
        
        private const string PrefabDirectoryPath = "Assets/GameRes/prefabs";

        private const string TextureFileExt = ".png";
        
        /// <summary>
        /// 图集白名单，这些是公共图集，不参与收集
        /// </summary>
        private static readonly List<string> AtlasWhiteList = new List<string>
        {
            "common",
            "common_big",
            "common_equip",
            // "language",
            "debug",
        };

        /// <summary>
        /// 图集字典
        /// key：图集名称。value：图集包含的图片
        /// </summary>
        private static readonly Dictionary<string, HashSet<string>> AtlasDic = new Dictionary<string, HashSet<string>>();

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

        private static object temp;

        #endregion

        public static void OpenWindow(bool isLan)
        {
            var window = GetWindow<PrefabRefAtlasCheckTool>();
            window.titleContent = new GUIContent("预制体图集引用信息");
            
            AtlasDic.Clear();
            PrefabTextureRefInfoDic.Clear();
            AllPrefabRefInfoList.Clear();

            try
            {
                CollectSprite(isLan);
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

                var contentLv0 = $"图集数量：{prefabTextureRefInfo.RefInfoDic.Count}    {prefabTextureRefInfo.PrefabName}";
                prefabTextureRefInfo.IsFoldOut = EditorGUILayout.Foldout(prefabTextureRefInfo.IsFoldOut, contentLv0);

                if (prefabTextureRefInfo.IsFoldOut)
                {
                    EditorGUILayout.ObjectField(prefabTextureRefInfo.Prefab, typeof(GameObject), false);

                    foreach (var atlasRefInfoItem in prefabTextureRefInfo.RefInfoDic)
                    {
                        EditorGUI.indentLevel = 1;
                        
                        var atlasRefIsFoldout = prefabTextureRefInfo.AtlasFoldoutDic[atlasRefInfoItem.Key];
                        var contentLv1 = $"图集：     {atlasRefInfoItem.Key}";
                        atlasRefIsFoldout = EditorGUILayout.Foldout(atlasRefIsFoldout, contentLv1);
                        prefabTextureRefInfo.AtlasFoldoutDic[atlasRefInfoItem.Key] = atlasRefIsFoldout;

                        if (atlasRefIsFoldout)
                        {
                            foreach (var texRefInfoItem in atlasRefInfoItem.Value)
                            {
                                EditorGUI.indentLevel = 2;

                                var texRefIsFoldout = prefabTextureRefInfo.TexFoldoutDic[texRefInfoItem.Key];
                                var contentLv2 = $"贴图：     {texRefInfoItem.Key.name}";
                                texRefIsFoldout = EditorGUILayout.Foldout(texRefIsFoldout, contentLv2);
                                prefabTextureRefInfo.TexFoldoutDic[texRefInfoItem.Key] = texRefIsFoldout;

                                if (texRefIsFoldout)
                                {
                                    EditorGUILayout.ObjectField(texRefInfoItem.Key, typeof(Texture), false);

                                    foreach (var nodePath in texRefInfoItem.Value)
                                    {
                                        EditorGUI.indentLevel = 3;
                                        
                                        EditorGUILayout.Foldout(false, nodePath);
                                    }
                                }
                            }
                        }
                    }
                    
                    
                    // foreach (var refInfoItem in prefabTextureRefInfo.RefNodeDic)
                    // {
                    //     EditorGUI.indentLevel = 1;
                    //
                    //     var atlasRefIsFoldout = prefabTextureRefInfo.AtlasFoldoutDic[refInfoItem.Key];
                    //     var contentLv2 = $"引用节点数量：{refInfoItem.Value.Count}     {refInfoItem.Key}";
                    //     atlasRefIsFoldout = EditorGUILayout.Foldout(atlasRefIsFoldout, contentLv2);
                    //     prefabTextureRefInfo.AtlasFoldoutDic[refInfoItem.Key] = atlasRefIsFoldout;
                    //
                    //     if (atlasRefIsFoldout)
                    //     {
                    //         foreach (var node in refInfoItem.Value)
                    //         {
                    //             EditorGUI.indentLevel = 2;
                    //
                    //             var nodeIsFoldout = node.IsFoldout;
                    //             nodeIsFoldout = EditorGUILayout.Foldout(nodeIsFoldout, node.GetPath());
                    //             node.IsFoldout = nodeIsFoldout;
                    //             if (nodeIsFoldout)
                    //             {
                    //                 EditorGUILayout.ObjectField(node.ReferencedTex, typeof(Texture), false);
                    //             }
                    //         }
                    //     }
                    // }
                }
            }
            
            GUILayout.EndScrollView();
        }

        #region Method

        /// <summary>
        /// 搜集所有图集图片
        /// </summary>
        private static void CollectSprite(bool isLan)
        {
            // 图集根目录
            var atlasRootDirectoryInfo = new DirectoryInfo(AtlasDirectoryPath);
            
            FindSprite(atlasRootDirectoryInfo, string.Empty, isLan);
        }

        /// <summary>
        /// 查找所有图集图片
        /// </summary>
        /// <param name="directoryInfo"></param>
        /// <param name="atlasRootPath"></param>
        private static void FindSprite(DirectoryInfo directoryInfo, string atlasRootPath, bool isLan)
        {
            if (CheckIsWhiteList(directoryInfo.Name))
            {
                return;
            }
        
            // 图集路径
            var fileName = Path.GetFileName(directoryInfo.Name);
            var atlasPath = string.IsNullOrEmpty(atlasRootPath) ? fileName : $"{atlasRootPath}/{fileName}";
                // Debug.LogError(directoryInfo.Name + "/ " + fileName + "  / " + atlasPath);
            if (!isLan || (isLan && atlasPath.Contains("language")))
            {
                var allFiles = directoryInfo.GetFiles();
                foreach (var fileInfo in allFiles)
                {
                    if (!fileInfo.Name.EndsWith(TextureFileExt))
                    {
                        continue;
                    }
                    if (fileInfo.DirectoryName == null)
                    {
                        continue;
                    }

                    var spritePath = $"Assets{fileInfo.FullName.Substring(Application.dataPath.Length)}";
                    if (!AtlasDic.TryGetValue(atlasPath, out var spriteCol))
                    {
                        spriteCol = new HashSet<string>();
                        AtlasDic[atlasPath] = spriteCol;
                    }

                    var spriteGuid = AssetDatabase.GUIDFromAssetPath(spritePath).ToString();
                    spriteCol.Add(spriteGuid);
                }
            }

            // 递归查找所有子文件夹
            var directories = directoryInfo.GetDirectories();
            foreach (var directory in directories)
            {
                FindSprite(directory, atlasPath, isLan);
            }
        }
        
        /// <summary>
        /// 检查图集或目录是否在白名单中
        /// </summary>
        /// <param name="checkName"></param>
        /// <returns></returns>
        private static bool CheckIsWhiteList(string checkName)
        {
            return AtlasWhiteList.Contains(checkName);
        }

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
            AllPrefabRefInfoList.Sort((a, b) => b.RefInfoDic.Count - a.RefInfoDic.Count);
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

            foreach (var atlasCollection in AtlasDic)
            {
                if (!atlasCollection.Value.Contains(textureGuid))
                {
                    continue;
                }

                if (!PrefabTextureRefInfoDic.TryGetValue(prefab.name, out var refInfo))
                {
                    refInfo = new PrefabRefInfo(prefab);
                    PrefabTextureRefInfoDic[prefab.name] = refInfo;
                }

                nodeInfo.SetTex(referencedTexture);
                refInfo.AddNode(PrefabRefCheckType.Atlas, atlasCollection.Key, nodeInfo);
                break;
            }
        }

        #endregion
        
    }
    
    /// <summary>
    /// 预制体引用的图集信息
    /// </summary>
    internal class PrefabRefInfo
    {
        #region Field

        internal GameObject Prefab;

        internal string PrefabName;

        internal bool IsFoldOut;

        /// <summary>
        /// key：图集名称
        /// value：引用了该图集的节点列表
        /// </summary>
        internal readonly Dictionary<string, List<NodeInfo>> RefNodeDic = new Dictionary<string, List<NodeInfo>>();

        /// <summary>
        /// 图集引用信息字典
        /// key：图集名称
        /// value：图集中的图片的引用信息。key：图片名称；value：引用了该图片的节点列表
        /// </summary>
        internal readonly Dictionary<string, Dictionary<Texture, List<string>>> RefInfoDic =
            new Dictionary<string, Dictionary<Texture, List<string>>>();

        /// <summary>
        /// 用于编辑器ui展示
        /// key：图集名称
        /// value：引用了该图集的节点列表是否展开显示
        /// </summary>
        internal readonly Dictionary<string, bool> AtlasFoldoutDic = new Dictionary<string, bool>();
        
        /// <summary>
        /// 用于编辑器ui展示
        /// key：贴图
        /// value：引用了该贴图的节点列表是否展开显示
        /// </summary>
        internal readonly Dictionary<Texture, bool> TexFoldoutDic = new Dictionary<Texture, bool>();

        /// <summary>
        /// 使用了UIState组件的节点路径
        /// </summary>
        internal readonly List<string> UIStateNodeList = new List<string>();

        #endregion

        internal PrefabRefInfo(GameObject prefab)
        {
            Prefab = prefab;
            PrefabName = prefab.name;
        }

        #region Methof

        private void AddAtlasRefInfo(string atlas, NodeInfo node)
        {
            if (!RefInfoDic.TryGetValue(atlas, out var texRefIndoDic))
            {
                texRefIndoDic = new Dictionary<Texture, List<string>>();
                RefInfoDic[atlas] = texRefIndoDic;
                AtlasFoldoutDic[atlas] = false;
            }

            if (!texRefIndoDic.TryGetValue(node.ReferencedTex, out var referencedNodeList))
            {
                referencedNodeList = new List<string>();
                texRefIndoDic[node.ReferencedTex] = referencedNodeList;
                TexFoldoutDic[node.ReferencedTex] = false;
            }
            referencedNodeList.Add(node.GetPath());
        }

        private void AddTextureRefInfo(string atlas, NodeInfo node)
        {
            if (!RefNodeDic.TryGetValue(atlas, out var nodeList))
            {
                nodeList = new List<NodeInfo>();
                RefNodeDic[atlas] = nodeList;
                AtlasFoldoutDic[atlas] = false;
            }
            nodeList.Add(node);
        }

        private void AddUIStateRefInfo(NodeInfo node)
        {
            var nodePath = node.GetPath();
            if (UIStateNodeList.Contains(nodePath))
            {
                return;
            }
            UIStateNodeList.Add(nodePath);
        }

        #endregion

        #region Interface

        internal void AddNode(PrefabRefCheckType checkType, string atlas, NodeInfo node)
        {
            switch (checkType)
            {
                case PrefabRefCheckType.Atlas:
                    AddAtlasRefInfo(atlas, node);
                    break;
                case PrefabRefCheckType.Texture:
                    AddTextureRefInfo(atlas, node);
                    break;
                case PrefabRefCheckType.UIState:
                    AddUIStateRefInfo(node);
                    break;
            }
        }

        #endregion
            
    }
    
    /// <summary>
    /// 节点信息
    /// </summary>
    internal class NodeInfo
    {
        #region Field

        internal GameObject Node { get; private set; }

        internal Texture ReferencedTex;

        internal string Path { get; private set; }

        internal bool IsFoldout;

        #endregion

        internal NodeInfo(GameObject node)
        {
            Node = node;
            Path = string.Empty;
        }

        internal void SetPath(string path)
        {
            Path = path;
        }
        
        internal void SetTex(Texture texture)
        {
            ReferencedTex = texture;
        }

        internal string GetPath()
        {
            return string.IsNullOrEmpty(Path) ? $"{Node.name}" : $"{Path}/{Node.name}";
        }
            
    }
}