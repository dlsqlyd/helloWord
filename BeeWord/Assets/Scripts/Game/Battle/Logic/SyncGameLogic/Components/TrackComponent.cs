// using System;
// using System.Collections;
// using System.Collections.Generic;
// using BGame.Battle.TrueSync;
//
// namespace BGame.Battle
// {
//     public struct TrackPoint
//     {
//         public JInt Frame;  // 相对帧号
//         public FP X;        // x坐标
//         public FP Y;        // y坐标
//     }
//
//     public class TrackComponent : ComponentBase
//     {
//         // 轨道关键帧数据
//         public List<TrackPoint> TrackPoints;
//
//         // 运行时状态
//         public JInt CurrentIndex;     // 当前所在区间索引
//         public JInt StartFrame;      // 轨道开始时的世界帧号
//         public bool IsFinished;      // 是否已到达终点
//         public JInt BeginTime;
//         public FP BeginX;
//         public FP BeginY;
//         public JInt AnimaCfgId;
//         public LOOK_DIR BeginLookDir = LOOK_DIR.LookLeft;
//         public bool IsCanJoyMove;
//         public bool IsScaleBySpd;
//
//         public override void Clear()
//         {
//             IsExecutable = true;
//             if (TrackPoints != null)
//                 TrackPoints.Clear();
//             else
//                 TrackPoints = new List<TrackPoint>();
//             CurrentIndex = 0;
//             StartFrame = 0;
//             IsFinished = true;
//             BeginTime = 0;
//             BeginX = 0;
//             BeginY = 0;
//             AnimaCfgId = 0;
//             IsCanJoyMove = true;
//             IsScaleBySpd = false;
//         }
//
//         #region 序列化与反序列化
//         public override byte[] Serialize(bool isLog, ref string logstr)
//         {
//             using (ByteBuffer buffer = new ByteBuffer())
//             {
//                 buffer.WriteBool(IsExecutable)
//                     .WriteInt32(CurrentIndex)
//                     .WriteInt32(StartFrame)
//                     .WriteBool(IsFinished);
//                 
//                 int count = TrackPoints != null ? TrackPoints.Count : 0;
//                 buffer.WriteInt32(count);
//                 for (int i = 0; i < count; i++)
//                 {
//                     TrackPoint p = TrackPoints[i];
//                     buffer.WriteInt32(p.Frame)
//                     .WriteFloat(p.X.AsFloat())
//                     .WriteFloat(p.Y.AsFloat());
//                 }
//
//                 byte[] bytesStr = buffer.Getbuffer();
//                 if (isLog)
//                 {
//                     string log = string.Format("====TrackComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
//                     BattleLog.Log(log);
//                     logstr += log + "\n";
//                 }
//                 return bytesStr;
//             }
//         }
//
//         public override void Deserialize(byte[] bytes)
//         {
//             using (ByteBuffer buffer = new ByteBuffer(bytes))
//             {
//                 this.IsExecutable = buffer.ReadBool();
//                 this.CurrentIndex = buffer.ReadInt32();
//                 this.StartFrame = buffer.ReadInt32();
//                 this.IsFinished = buffer.ReadBool();
//
//                 int count = buffer.ReadInt32();
//                 if (TrackPoints == null)
//                     TrackPoints = new List<TrackPoint>(count);
//                 else
//                     TrackPoints.Clear();
//                 for (int i = 0; i < count; i++)
//                 {
//                     TrackPoint p = new TrackPoint();
//                     p.Frame = buffer.ReadInt32();
//                     p.X = buffer.ReadFloat();
//                     p.Y = buffer.ReadFloat();
//                     TrackPoints.Add(p);
//                 }
//             }
//         }
//         #endregion
//     }
// }
