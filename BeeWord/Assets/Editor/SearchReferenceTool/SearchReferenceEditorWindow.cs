using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class SearchReferenceEditorWindow : EditorWindow
{
    [MenuItem("Assets/查找包含此Object的预制体", true)]
    private static bool Judge()
    {
        var path = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (path.EndsWith(".cs") || path.EndsWith(".prefab"))
            return true;
        return false;
    }

    [MenuItem("Assets/查找包含此Object的预制体", false)]
    private static void Execute()
    {
        searchObject = Selection.activeObject;
        FindPrefabs();
        GetWindow(typeof(SearchReferenceEditorWindow), false, "Searching", true);
    }

    private static Object searchObject;
    private static List<Object> resultList = new List<Object>();
    private static string findPath = "Assets/GameRes/prefabs";

    private static void FindPrefabs()
    {
        resultList.Clear();
        if (searchObject == null)
        {
            return;
        }

        string assetPath = AssetDatabase.GetAssetPath(searchObject);
        string assetGuid = AssetDatabase.AssetPathToGUID(assetPath);

        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { findPath });
        int length = guids.Length;

        for (int i = 0; i < length; i++)
        {
            string filePath = AssetDatabase.GUIDToAssetPath(guids[i]);
            EditorUtility.DisplayCancelableProgressBar("Checking", filePath, (i + 1) / (float)length);
            string content = File.ReadAllText(filePath);
            if (content.Contains(assetGuid))
            {
                resultList.Add(AssetDatabase.LoadAssetAtPath<GameObject>(filePath));
            }
        }

        EditorUtility.ClearProgressBar();
    }

    private void OnGUI()
    {
        EditorGUILayout.BeginVertical();
        EditorGUILayout.ObjectField(searchObject, typeof(Object), true, GUILayout.Width(200));
        foreach (var obj in resultList)
        {
            EditorGUILayout.ObjectField(obj, typeof(Object), true, GUILayout.Width(300));
        }

        EditorGUILayout.EndVertical();
    }
}