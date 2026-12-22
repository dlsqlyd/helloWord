
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathNode : MonoBehaviour
{
	public int mId = -1;
	[Tooltip("可通行的最低路点等级")]
    public int PathLevel;
	public int mGroupID = 0;
	[Min(1)]
	public int mValue = 1;
	[HideInInspector]
	public Vector3 mPosition => transform.position;
	[HideInInspector]
	public Quaternion mRotation = Quaternion.identity;
	[HideInInspector]
	public List<int> mLinkID = new List<int>();

	//logic property
	[HideInInspector]
	public bool mActive = true;
	public List<PathNode> mLink = new List<PathNode>();

	#region A*  param
	[HideInInspector]
	public float DistanceToTarget;
	[HideInInspector]
	public float Cost;
	[HideInInspector]

	public float F
	{
		get
		{
			if (DistanceToTarget != -1 && Cost != -1)
				return DistanceToTarget + Cost;
			else
				return -1;
		}
	}
	[HideInInspector]
	public PathNode Parent;
	#endregion

	public void Read(BinaryReader reader)
    {
        mId = reader.ReadInt32();
        mGroupID = reader.ReadInt32();
        mValue = reader.ReadInt32();
        transform.localPosition = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
        mRotation = new Quaternion(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
        mLinkID.Clear();
        int count = reader.ReadInt32();
        for (int i=0; i<count; i++) mLinkID.Add(reader.ReadInt32());
    }

    public void Write(BinaryWriter writer)
    {
        writer.Write(mId);
        writer.Write(mGroupID);
        writer.Write(mValue);
        var p = transform.localPosition;
        writer.Write(p.x); writer.Write(p.y); writer.Write(p.z);
        writer.Write(mRotation.x); writer.Write(mRotation.y); writer.Write(mRotation.z); writer.Write(mRotation.w);
        writer.Write(mLink.Count);
        foreach (var link in mLink) writer.Write(link.mId);
    }
}
