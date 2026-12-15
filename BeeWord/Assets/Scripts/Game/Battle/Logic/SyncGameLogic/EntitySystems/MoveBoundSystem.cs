using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    /// <summary>
    /// 限制单位x轴移动边界
    /// </summary>
    public class MoveBoundSystem : SystemBase
    {
        [Preserve]
        public MoveBoundSystem()
        {

        }

        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(MoveComponent),
                typeof(MoveBoundComponent),
            };
        }

        public override void Init()
        {
            BattleLog.Log("MoveBound System Init");
        }

        public override void FixedUpdate(int deltaTime)
        {
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = list[i];
                MoveComponent moveComp = entity.MoveComponent;
                MoveBoundComponent boundComp = entity.MoveBoundComponent;
                if (!boundComp.IsExecutable)
                    continue;
                if (moveComp.PosX < boundComp.MinX)
                    moveComp.PosX = boundComp.MinX;
                if (moveComp.PosX > boundComp.MaxX)
                    moveComp.PosX = boundComp.MaxX;
            }
        }
    }
}
