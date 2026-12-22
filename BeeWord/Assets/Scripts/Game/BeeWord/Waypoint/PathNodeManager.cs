using System.Collections.Generic;
using System.IO;
using UnityEngine;

// ne_unity House 路点管理器的 UI 版本。对外使用世界坐标，节点存储在同一个 RectTransform 下。
public class PathNodeManager
{
    public static PathNodeManager Instance { get; } = new PathNodeManager();
    public readonly Dictionary<int,List<PathNode>> mDicNodes = new();
    public readonly List<PathNode> mListNodes = new();
    public Transform Root { get; private set; }
    public int MaxPathLevel = int.MaxValue;
    private int nextId;
    public void Clear()
    {
        Root = null;
        mListNodes.Clear();
        mDicNodes.Clear();
        nextId = 0;
    }

    public void LoadWayPointsInScene(GameObject parentObj, bool isForce)
    {
        if (!isForce && Root == parentObj.transform && mListNodes.Count > 0) return;
        Clear();
        Root = parentObj.transform;
        mListNodes.AddRange(parentObj.GetComponentsInChildren<PathNode>(true));
        FilterByPathLv();
    }

    public void FilterByPathLv()
    {
        mDicNodes.Clear();
        foreach (var node in mListNodes)
        {
            if (!node) continue;
            nextId = Mathf.Max(nextId, node.mId + 1);
            if (node.PathLevel > MaxPathLevel) continue;
            if (!mDicNodes.TryGetValue(node.mGroupID, out var group))
                mDicNodes.Add(node.mGroupID, group = new List<PathNode>());
            group.Add(node);
        }
    }

    public List<PathNode> GetPathByGroupID(int id) => mDicNodes.TryGetValue(id, out var group) ? group : null;
    public static int SortPathNodeCompare(PathNode a, PathNode b) => a.mId.CompareTo(b.mId);
    public static int SortIntCompare(int a, int b) => a.CompareTo(b);
    public List<PathNode> GetAdjacentNodes(int groupID, PathNode center) => center.mLink;
    public PathNode RandomNode(int id)
    {
        var group = GetPathByGroupID(id);
        return group == null || group.Count == 0 ? null : group[Random.Range(0, group.Count)];
    }

    public PathNode CreateNode(Vector3 position, Quaternion rotation, int group, int value = 1)
    {
        var go = new GameObject($"node{group}_{nextId}", typeof(RectTransform));
        go.transform.SetParent(Root, false);
        if (Root) go.layer = Root.gameObject.layer;
        go.transform.SetPositionAndRotation(position, rotation);
        var node = go.AddComponent<PathNode>();
        node.mId = nextId++;
        node.mGroupID = group;
        node.mRotation = rotation;
        node.mValue = value;
        mListNodes.Add(node);
        FilterByPathLv();
        return node;
    }

    public void ConnectNode(PathNode a, PathNode b)
    {
        if (!a || !b || a == b || a.mGroupID != b.mGroupID) return;
        if (!a.mLink.Contains(b)) a.mLink.Add(b);
        if (!b.mLink.Contains(a)) b.mLink.Add(a);
        if (!a.mLinkID.Contains(b.mId)) a.mLinkID.Add(b.mId);
        if (!b.mLinkID.Contains(a.mId)) b.mLinkID.Add(a.mId);
    }

    public void DisConnectNode(PathNode a, PathNode b)
    {
        a.mLink.Remove(b);
        b.mLink.Remove(a);
        a.mLinkID.Remove(b.mId);
        b.mLinkID.Remove(a.mId);
    }

    public void RemoveNode(PathNode node)
    {
        foreach (var other in mListNodes)
            if (other && other != node) DisConnectNode(node, other);
        mListNodes.Remove(node);
        FilterByPathLv();
    }

    public void Save(string path)
    {
        using var writer = new BinaryWriter(File.Create(path));
        writer.Write(mListNodes.Count);
        foreach (var node in mListNodes) node.Write(writer);
    }

    public void LoadBinary(string path)
    {
        using var reader = new BinaryReader(File.OpenRead(path));
        var count = reader.ReadInt32();
        var nodes = new Dictionary<int, PathNode>();
        var root = new GameObject("waypoint", typeof(RectTransform));
        try
        {
            for (int i = 0; i < count; i++)
            {
                var node = new GameObject("node", typeof(RectTransform)).AddComponent<PathNode>();
                node.transform.SetParent(root.transform, false);
                node.Read(reader);
                node.name = $"node{node.mGroupID}_{node.mId}";
                nodes.Add(node.mId, node);
            }
            foreach (var node in nodes.Values)
                foreach (int id in node.mLinkID) node.mLink.Add(nodes[id]);
            LoadWayPointsInScene(root, true);
        }
        catch
        {
            if (Application.isPlaying) Object.Destroy(root); else Object.DestroyImmediate(root);
            throw;
        }
    }

    private bool Available(PathNode node, int group) =>
        node && node.mGroupID == group && node.mActive && node.isActiveAndEnabled && node.PathLevel <= MaxPathLevel;

    private PathNode Nearest(int group, Vector3 position)
    {
        PathNode best = null;
        float min = float.PositiveInfinity;
        var list = GetPathByGroupID(group);
        if (list == null) return null;
        foreach (var node in list)
        {
            if (!Available(node, group)) continue;
            float d = (node.mPosition - position).sqrMagnitude;
            if (d >= min) continue;
            best = node;
            min = d;
        }
        return best;
    }

    // A*：对角边按真实长度计费，已入队节点仍允许更短路线更新。
    public List<PathNode> FindPath(int groupID, Vector3 startPos, Vector3 endPos, int maxLen = -1, bool varyRoute = false)
    {
        var start = Nearest(groupID, startPos);
        var end = Nearest(groupID, endPos);
        if (!start || !end) return null;
        var open = new List<PathNode> { start };
        var closed = new HashSet<PathNode>();
        start.Parent = null;
        start.Cost = 0;
        start.DistanceToTarget = Vector3.Distance(start.mPosition, end.mPosition);
        while (open.Count > 0)
        {
            var current = open[0];
            foreach (var node in open)
                if (node.F < current.F) current = node;
            open.Remove(current);
            closed.Add(current);
            if (current == end || (maxLen > 0 && closed.Count >= maxLen))
            {
                var path = new List<PathNode>();
                for (var n = current; n; n = n.Parent) path.Add(n);
                path.Reverse();
                return path;
            }
            foreach (var n in current.mLink)
            {
                if (!Available(n, groupID) || closed.Contains(n)) continue;
                float cost = current.Cost + Vector3.Distance(n.mPosition,current.mPosition) * Mathf.Max(1,n.mValue);
                // 各次飞行独立扰动边权，保持沿合法连线行进。
                if (varyRoute) cost = current.Cost + (cost - current.Cost) * Random.Range(1f, 2.4f);
                if (!open.Contains(n)) open.Add(n);
                else if (cost >= n.Cost) continue;
                n.Parent = current;
                n.Cost = cost;
                n.DistanceToTarget = Vector3.Distance(n.mPosition, end.mPosition);
            }
        }
        return null;
    }
}
