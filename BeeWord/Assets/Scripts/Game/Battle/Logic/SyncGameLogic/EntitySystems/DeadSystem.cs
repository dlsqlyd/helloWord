using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    /// <summary>
    /// 死亡系统（尸体系统）
    /// </summary>
    public class DeadSystem : SystemBase
    {
        [Preserve]
        public DeadSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(DeadComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("Dead System Init");
        } 

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.FrameCount % 3 != 0) //降低检查频率
                return;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int i = count - 1; i >= 0; i--)
            {
                EntityBase entity = list[i];
                DeadComponent deadComponent = entity.DeadComponent;
                if (deadComponent.IsExecutable && deadComponent.DeadTime < m_world.CurTime)
                {
                    m_world.RemoveEntity(entity);
                }
            }
        }  
    }
}