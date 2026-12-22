#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GroupTool))]
public class PathNodeCreateEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var root = ((GroupTool)target).gameObject;
        var nodes = root.GetComponentsInChildren<PathNode>(true);
        EditorGUILayout.LabelField($"路点数量  {nodes.Length}");
        if (GUILayout.Button("添加 UI 路点"))
        {
            var manager = new PathNodeManager();
            manager.LoadWayPointsInScene(root, true);
            var node = manager.CreateNode(root.transform.position, root.transform.rotation, 1);
            ((RectTransform)node.transform).sizeDelta = Vector2.one * 12;
            Undo.RegisterCreatedObjectUndo(node.gameObject, "添加路点");
            Selection.activeGameObject = node.gameObject;
        }
        if (GUILayout.Button("导出路点"))
        {
            var file = EditorUtility.SaveFilePanel("导出路点", "", "waypoint", "bytes");
            if (string.IsNullOrEmpty(file)) return;
            var manager = new PathNodeManager();
            manager.LoadWayPointsInScene(root, true);
            manager.Save(file);
        }
        if (GUILayout.Button("导入为独立路点组"))
        {
            var file = EditorUtility.OpenFilePanel("导入路点", "", "bytes");
            if (string.IsNullOrEmpty(file)) return;
            var manager = new PathNodeManager();
            manager.LoadBinary(file);
            var imported = manager.Root.gameObject;
            imported.transform.SetParent(root.transform.parent, false);
            imported.AddComponent<GroupTool>();
            Undo.RegisterCreatedObjectUndo(imported, "导入路点");
        }
    }
}
#endif
