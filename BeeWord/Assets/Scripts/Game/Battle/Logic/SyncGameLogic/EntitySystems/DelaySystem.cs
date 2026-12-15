using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    /// <summary>
    /// 延时执行的控制系统
    /// </summary>
    public class DelaySystem : SystemBase
    {
        [Preserve]
        public DelaySystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(DelayComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("DelaySystem Init");
        } 

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.FrameCount % 3 != 0) //降低检查频率
                return;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = list[i];
                DelayComponent delayComponent = entity.DelayComponent;
                if (delayComponent.DelayState == DELAY_STATE.Init)
                {
                    delayComponent.DelayState = DELAY_STATE.Delaying;
                    foreach (var item in entity.comps)
                    {
                        if (item != null)
                            item.IsExecutable = false;
                    }
                }
                else if (delayComponent.DelayState == DELAY_STATE.Delaying)
                {
                    if (entity.World.CurTime >= delayComponent.DelayTime)
                    {
                        delayComponent.DelayState = DELAY_STATE.Finish;
                        foreach (var item in entity.comps)
                        {
                            if (item != null)
                                item.IsExecutable = true;
                        }
                    }
                }
            }
        } 
    }
}