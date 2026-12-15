using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BGame.Battle.TrueSync;
using Slot.Config;
using Slot.Game;
using SP.Framework;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    /// <summary>
    /// 击退系统 处理击退逻辑
    /// </summary>
    public class RepelSystem : SystemBase
    {
        [Preserve]
        public RepelSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(MoveComponent),
                typeof(RepelComponent)
            };
        }

        public override void Init()
        {  
            BattleLog.Log("Move System Init");
        } 

        public override void FixedUpdate(int deltaTime)
        {
            JInt tick = 1;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int i = count - 1; i >= 0; i--)
            {
                EntityBase entity = list[i];
                RepelComponent repelComp = entity.RepelComponent;
                MoveComponent moveComponent = entity.MoveComponent;
                if (repelComp.RepelEndTime < m_world.CurTime)
                {
                    RepelFinish(entity,moveComponent);
                    continue;
                } 
                //如果带有技能id那么需要检测是否遇到怪。
                JInt skillId = repelComp.SkillId;
                if(skillId != 0)
                {
                    AttackComponent attackComp = entity.AttackComponent;
                    //进入敌人范围移除击退
                    if(attackComp.IsCanfire)
                    { 
                        RepelFinish(entity,moveComponent); 
                        if (m_world.IsClient)
                            GameEvent.BattleContainer.TriggerEvent(BattleEventType.HideEffects, false);
                        continue;
                    }
                }

                if (repelComp.IsExecutable)
                {
                    FP repelDistance = BattleConst.SPRINT * repelComp.RepelSpd * deltaTime / 1000f * tick;
                    moveComponent.PosX = (moveComponent.PosX + repelDistance * repelComp.RepelDirX).AsFloat();
                    moveComponent.PosY = (moveComponent.PosY + repelDistance * repelComp.RepelDirY).AsFloat();
                }
            }
        }

        /// <summary>
        /// 击退完成
        /// </summary>
        private void RepelFinish(EntityBase entity, MoveComponent moveComp)
        {
            entity.RemoveComp<RepelComponent>(); 
        } 
    }
}