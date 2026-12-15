using System;
using System.Collections.Generic;
using System.IO;
using Spine.Unity;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class PrefabAtlasCheckEditorWindow : EditorWindow
{
    private const string prefabDirectoryPath = "Assets/GameRes/prefabs";
    private const string pictureDirectoryPath = "Assets/GameRes/newui";

    private static Dictionary<string, HashSet<string>> pictureDic = new Dictionary<string, HashSet<string>>(); // key-每个图片文件夹名字(图集名)，value-此文件夹包含的所有图片Guid
    private static Dictionary<string, PrefabEntity> prefabDic = new Dictionary<string, PrefabEntity>(); //key-预制体名称
    private static List<PrefabEntity> prefabs = new List<PrefabEntity>(); //排好序的所有预制体
    private static Dictionary<string, Texture> textureDic = new Dictionary<string, Texture>(); //key-path，value-Texture

    public static void OpenWindow()
    {
        var window = (PrefabAtlasCheckEditorWindow)GetWindow(typeof(PrefabAtlasCheckEditorWindow));
        window.titleContent = new GUIContent("预制体使用的图集");
        pictureDic.Clear();
        prefabDic.Clear();
        prefabs.Clear();
        textureDic.Clear();
        try
        {
            FillPictureDic();
            if (!FillPrefabDic())
            {
                window.Close();
            }
        }
        catch (Exception e)
        {
            Debug.LogError(e);
            window.Close();
            EditorUtility.ClearProgressBar();
        }
    }

    private static void FillPictureDic()
    {
        DirectoryInfo directory = new DirectoryInfo(pictureDirectoryPath);
        Fill(string.Empty, directory);

        void Fill(string pathName, DirectoryInfo directoryInfo)
        {
            var files = directoryInfo.GetFiles();
            var directoryName = pathName != string.Empty ? pathName + "/" + Path.GetFileName(directoryInfo.Name) : Path.GetFileName(directoryInfo.Name);
            foreach (var item in files)
            {
                if (!item.Name.EndsWith(".png"))
                    continue;
                if (item.DirectoryName == null)
                    continue;
                var filepath = "Assets" + item.FullName.Substring(Application.dataPath.Length);
                if (pictureDic.TryGetValue(directoryName, out var value))
                {
                    value.Add(AssetDatabase.GUIDFromAssetPath(filepath).ToString());
                }
                else
                {
                    value = new HashSet<string>();
                    value.Add(AssetDatabase.GUIDFromAssetPath(filepath).ToString());
                    pictureDic[directoryName] = value;
                }
            }

            var directories = directoryInfo.GetDirectories();
            foreach (var item in directories)
            {
                Fill(directoryName, item);
            }
        }
    }

    private static bool FillPrefabDic()
    {
        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { prefabDirectoryPath });
        int length = guids.Length;

        for (int i = 0; i < length; i++)
        {
            string prefabPath = AssetDatabase.GUIDToAssetPath(guids[i]);
            if (EditorUtility.DisplayCancelableProgressBar("Checking", prefabPath, (i + 1) / (float)length))
            {
                EditorUtility.ClearProgressBar();
                return false;
            }

            CheckSingleNode(Path.GetFileName(prefabPath), AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath));
        }

        prefabs.AddRange(prefabDic.Values);
        prefabs.Sort((a, b) => b.atlasDic.Count - a.atlasDic.Count);
        EditorUtility.ClearProgressBar();
        return true;
    }

    private static void CheckSingleNode(string prefabName, GameObject go)
    {
        if (go.GetComponent<Graphic>() != null)
        {
            var image = go.GetComponent<Graphic>();
            var texture = image.mainTexture;
            var guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(image.mainTexture));
            foreach (var pictureDicItem in pictureDic)
            {
                if (pictureDicItem.Value.Contains(guid))
                {
                    if (prefabDic.TryGetValue(prefabName, out var value))
                    {
                        value.Add(pictureDicItem.Key, go.name, texture);
                    }
                    else
                    {
                        var prefabEntity = new PrefabEntity(prefabName);
                        prefabEntity.Add(pictureDicItem.Key, go.name, texture);
                        prefabDic.Add(prefabName, prefabEntity);
                    }

                    break;
                }
            }
        }

        for (int i = 0; i < go.transform.childCount; i++)
        {
            CheckSingleNode(prefabName, go.transform.GetChild(i).gameObject);
        }
    }
    
    float scrollY = 0;

    private void OnGUI()
    {
        scrollY = GUILayout.BeginScrollView(new Vector2(0, scrollY)).y;

        foreach (var prefabEntity in prefabs)
        {
            EditorGUI.indentLevel = 0;
            prefabEntity.isFoldout = EditorGUILayout.Foldout(prefabEntity.isFoldout, "图集数量:  " + prefabEntity.atlasDic.Count + "    " + prefabEntity.selfName);
            if (prefabEntity.isFoldout)
            {
                foreach (var atlasDicItem in prefabEntity.atlasDic)
                {
                    EditorGUI.indentLevel = 1;
                    prefabEntity.atlasFoldout[atlasDicItem.Key] = EditorGUILayout.Foldout(prefabEntity.atlasFoldout[atlasDicItem.Key], atlasDicItem.Key);
                    if (prefabEntity.atlasFoldout[atlasDicItem.Key])
                    {
                        foreach (var nodeInfo in atlasDicItem.Value)
                        {
                            EditorGUI.indentLevel = 3;
                            nodeInfo.isFoldout = EditorGUILayout.Foldout(nodeInfo.isFoldout, nodeInfo.name);
                            if (nodeInfo.isFoldout)
                            {
                                var rect = GUILayoutUtility.GetRect(100, 100);
                                rect.x += 100;
                                rect.width = 100;
                                rect.height = 100;
                                EditorGUI.DrawTextureTransparent(rect, nodeInfo.texture);
                            }
                        }
                    }
                }
            }
        }

        GUILayout.EndScrollView();
    }

    class PrefabEntity
    {
        internal string selfName; //预制体名称
        internal bool isFoldout = false; //预制体是否展开查看包含的图集
        internal Dictionary<string, List<NodeEntity>> atlasDic = new Dictionary<string, List<NodeEntity>>(); //key-每个图片文件夹名字(图集名)，value-使用了此图集的节点名称
        internal Dictionary<string, bool> atlasFoldout = new Dictionary<string, bool>(); //key-每个图片文件夹名字(图集名),value-是否展开查看使用此图集的节点

        internal PrefabEntity(string selfName)
        {
            this.selfName = selfName;
        }

        internal void Add(string atlasName, string nodeName, Texture texture)
        {
            if (atlasDic.TryGetValue(atlasName, out var value))
            {
                value.Add(new NodeEntity(nodeName, texture));
            }
            else
            {
                value = new List<NodeEntity>();
                value.Add(new NodeEntity(nodeName, texture));
                atlasDic.Add(atlasName, value);
                atlasFoldout.Add(atlasName, false);
            }
        }
    }

    class NodeEntity
    {
        internal string name;
        internal Texture texture;
        internal bool isFoldout;

        public NodeEntity(string name, Texture texture)
        {
            this.name = name;
            this.texture = texture;
            isFoldout = false;
        }
    }
}