using UnityEngine;

// 路点连接存入预制体，运行时无需物理碰撞检测。
public class GroupTool : MonoBehaviour
{
    private void OnEnable() => PathNodeManager.Instance.LoadWayPointsInScene(gameObject, true);

    private void OnDisable()
    {
        if (PathNodeManager.Instance.Root == transform) PathNodeManager.Instance.Clear();
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        var matrix = Gizmos.matrix;
        var color = Gizmos.color;
        Gizmos.matrix = transform.localToWorldMatrix;
        foreach (var n in GetComponentsInChildren<PathNode>(true))
        {
            var p = transform.InverseTransformPoint(n.mPosition);
            Gizmos.color = new Color(0.1f, .8f, 1, .6f);
            foreach (var next in n.mLink)
                if (next && n.mId < next.mId)
                    Gizmos.DrawLine(p, transform.InverseTransformPoint(next.mPosition));
            Gizmos.color = ((RectTransform)transform).rect.Contains(p) ? Color.yellow : Color.red;
            Gizmos.DrawWireSphere(p, 6);
        }
        Gizmos.matrix = matrix;
        Gizmos.color = color;
    }
#endif
}
