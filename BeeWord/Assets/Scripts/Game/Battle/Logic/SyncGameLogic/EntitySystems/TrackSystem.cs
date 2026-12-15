// using System;
// using System.Collections.Generic;
// using BGame.Battle.TrueSync;
// using UnityEngine.Scripting;
//
// namespace BGame.Battle
// {
//     /// <summary>
//     /// 轨道移动系统，按轨道关键帧插值移动实体，使用Catmull-Rom样条平滑拐点
//     /// </summary>
//     public class TrackSystem : SystemBase
//     {
//         [Preserve]
//         public TrackSystem()
//         {
//         }
//
//         public override Type[] GetFilter()
//         {
//             return new Type[] {
//                 typeof(TrackComponent),
//             };
//         }
//
//         public override void Init()
//         {
//             BattleLog.Log("TrackSystem Init");
//         }
//
//         public override void FixedUpdate(int deltaTime)
//         {
//             // if (m_world.FrameCount % 3 != 0)
//             //     return;
//
//             List<EntityBase> list = GetEntityList();
//             JInt count = list.Count;
//             for (int i = 0; i < count; i++)
//             {
//                 EntityBase entity = list[i];
//                 TrackComponent trackComp = entity.TrackComponent;
//                 if (!trackComp.IsExecutable || trackComp.IsFinished)
//                     continue;
//
//                 MoveComponent moveComp = entity.MoveComponent;
//                 List<TrackPoint> points = trackComp.TrackPoints;
//                 if (points == null || points.Count < 2)
//                     continue;
//                 float delta = BattleConst.OneAnimateFrameTime;
//                 if (trackComp.IsScaleBySpd && entity.SkillComponent != null && entity.AttrComponent != null)
//                 {
//                     float speed = BattleCalcUtils.GetAtkSpeed(entity.AttrComponent);
//                     float scaleA = speed / entity.SkillComponent.InitAtkSpeed;
//                     delta = BattleConst.OneAnimateFrameTime / scaleA;
//                 }
//                 JInt relativeFrame = (JInt)((m_world.CurTime - trackComp.BeginTime) / delta);
//                 int lastIndex = points.Count - 1;
//                 int dir = trackComp.BeginLookDir == LOOK_DIR.LookLeft ? -1 : 1;
//                 // 已到达或超过最后一个关键帧
//                 if (relativeFrame >= points[lastIndex].Frame)
//                 {
//                     if (!trackComp.IsCanJoyMove)
//                     {
//                         if (trackComp.World.Sim.SimBattleMode == BattleMode.PilingBattle &&
//                             BattleUtils.IsHero(entity.CampComponent))
//                         {
//                             moveComp.PosX = 0.1f;
//                         }
//                         else
//                             moveComp.PosX = trackComp.BeginX + points[lastIndex].X.AsFloat() * dir;
//                     }
//
//                     moveComp.PosY = trackComp.BeginY + points[lastIndex].Y.AsFloat();
//                     moveComp.IsExecutable = true;
//                     trackComp.Clear();
//                     if (BattleUtils.IsBullet(entity.CampComponent))
//                     {
//                         BattleUtils.SetEntityDead(entity);
//                     }
//                     continue;
//                 }
//                 
//                 // 还没开始
//                 if (relativeFrame < points[0].Frame)
//                     continue;
//
//                 // 找到当前所在区间
//                 int curIdx = trackComp.CurrentIndex;
//                 // 确保 curIdx 有效
//                 if (curIdx >= lastIndex)
//                     curIdx = 0;
//                 // 向前推进到正确区间
//                 while (curIdx < lastIndex - 1 && relativeFrame >= points[curIdx + 1].Frame)
//                     curIdx++;
//                 trackComp.CurrentIndex = curIdx;
//
//                 // 计算区间内进度 t
//                 JInt segStart = points[curIdx].Frame;
//                 JInt segEnd = points[curIdx + 1].Frame;
//                 float t;
//                 if (segEnd - segStart > 0)
//                     t = (relativeFrame - segStart) * 1f / (segEnd - segStart);
//                 else
//                     t = 0;
//
//                 // // 取4个控制点用于Catmull-Rom（边界扩展）
//                 FP p0x, p0y, p1x, p1y, p2x, p2y, p3x, p3y;
//
//                 p1x = points[curIdx].X;
//                 p1y = points[curIdx].Y;
//                 p2x = points[curIdx + 1].X;
//                 p2y = points[curIdx + 1].Y;
//
//                 // if (curIdx > 0)
//                 // {
//                 //     p0x = points[curIdx - 1].X;
//                 //     p0y = points[curIdx - 1].Y;
//                 // }
//                 // else
//                 // {
//                 //     // 首段：P0 = P1（复制首点）
//                 //     p0x = p1x;
//                 //     p0y = p1y;
//                 // }
//
//                 // if (curIdx + 2 < points.Count)
//                 // {
//                 //     p3x = points[curIdx + 2].X;
//                 //     p3y = points[curIdx + 2].Y;
//                 // }
//                 // else
//                 // {
//                 //     // 末段：P3 = P2（复制尾点）
//                 //     p3x = p2x;
//                 //     p3y = p2y;
//                 // }
//
//                 // // Catmull-Rom 样条插值
//                 // // q(t) = 0.5 * ((2*P1) + (-P0+P2)*t + (2*P0-5*P1+4*P2-P3)*t² + (-P0+3*P1-3*P2+P3)*t³)
//                 // FP t2 = t * t;
//                 // FP t3 = t2 * t;
//                 // FP half = (FP)0.5f;
//
//                 // FP posX = half * (
//                 //     2 * p1x +
//                 //     (-p0x + p2x) * t +
//                 //     (2 * p0x - 5 * p1x + 4 * p2x - p3x) * t2 +
//                 //     (-p0x + 3 * p1x - 3 * p2x + p3x) * t3
//                 // );
//
//                 // FP posY = half * (
//                 //     2 * p1y +
//                 //     (-p0y + p2y) * t +
//                 //     (2 * p0y - 5 * p1y + 4 * p2y - p3y) * t2 +
//                 //     (-p0y + 3 * p1y - 3 * p2y + p3y) * t3
//                 // );
//                 FP posX = p1x + (p2x - p1x) * t;
//                 FP posY = p1y + (p2y - p1y) * t;
//
//                 if (!trackComp.IsCanJoyMove)
//                 {
//                     if (trackComp.World.Sim.SimBattleMode == BattleMode.PilingBattle &&
//                         BattleUtils.IsHero(entity.CampComponent))
//                     {
//                         moveComp.PosX = 0.1f;
//                     }
//                     else
//                         moveComp.PosX = trackComp.BeginX + posX.AsFloat() * dir;
//                     moveComp.IsExecutable = false;
//                 }
//                 moveComp.PosY = trackComp.BeginY + posY.AsFloat();
//                 // BattleLog.LogError("==Track curIdx = " + curIdx + " / relativeFrame = " + relativeFrame + " / posx = " + moveComp.PosX.AsFloat() 
//                 //                                                             + " / posy = " + moveComp.PosY.AsFloat());
//                 
//             }
//         }
//     }
// }
