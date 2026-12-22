#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PathNode))]
public class PathNodeEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        var node = (PathNode)target;
        if (!GUILayout.Button("同步双向路点连线")) return;
        foreach (var other in node.transform.parent.GetComponentsInChildren<PathNode>(true))
        {
            if (other == node) continue;
            Undo.RecordObjects(new Object[] { node, other }, "同步路点");
            if (node.mLink.Contains(other) && node.mGroupID == other.mGroupID)
                PathNodeManager.Instance.ConnectNode(node, other);
            else PathNodeManager.Instance.DisConnectNode(node, other);
        }
    }
}
#endif
