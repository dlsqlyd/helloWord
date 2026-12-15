using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    /// <summary>
    /// 用于处理移动方向的系统
    /// </summary>
    public class HeroSystem : SystemBase
    {
        [Preserve]
        public HeroSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(HeroComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("Move System Init");
        } 

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            if (count < 2)
                return;
            EntityBase entityA = list[0];
            EntityBase entityB = list[1];
            if (!BattleUtils.IsLifeBodyEx(entityA) || !BattleUtils.IsLifeBodyEx(entityB))
                return;  
           
            MoveComponent moveComponentA = entityA.MoveComponent;
            MoveComponent moveComponentB = entityB.MoveComponent;
            CollisionComponent collisionA = entityA.CollisionComponent;
            CollisionComponent collisionB = entityB.CollisionComponent;
            // TrackComponent trackComponentA = entityA.TrackComponent;
            // TrackComponent trackComponentB = entityB.TrackComponent;
            // JoyComponent joyA = entityA.JoyComponent;
            // JoyComponent joyB = entityB.JoyComponent;
            // if (trackComponentA != null &&trackComponentA.BeginTime > 0)
            //     return;
            // if (trackComponentB != null &&trackComponentB.BeginTime > 0)
            //     return;
            // float minDistance = collisionA.Radius.AsFloat() + collisionB.Radius.AsFloat() - 0.2f;
            // float dis = Math.Abs(moveComponentA.PosX.AsFloat() - moveComponentB.PosX.AsFloat());
            // if (dis < minDistance) {
            //     float overlap = minDistance - dis;
            //     float dir = (moveComponentA.PosX > moveComponentB.PosX) ? -1 : 1;
            //     float effsetXA = -1f * overlap * 0.05f * dir;
            //     float effsetXB = overlap * 0.05f * dir;
            //     if ((joyA == null || joyA.JoyDirX == 0))
            //     {
            //         moveComponentA.PosX += effsetXA;
            //         moveComponentA.IsInSliding = true;
            //     }
            //     if ((joyB == null || joyB.JoyDirX == 0))
            //     {
            //         moveComponentB.PosX += effsetXB;
            //         moveComponentB.IsInSliding = true;
            //     }
            // }
        } 
    }
}