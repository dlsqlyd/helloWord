using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    public class JoySystem : SystemBase
    {  
        private float PartnerSpd = 2f;
        private float MaxDistance = 5f;
        private float NearSpeed = 4f;
        
        [Preserve]
        public JoySystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] 
            {
                //筛选随从
                typeof(JoyComponent),
            };
        }
        
        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
            // JInt tick = 3;
            //  if (m_world.FrameCount % tick != 0) //降低检查频率
            //     return;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = list[i];
                if (entity.JumpCastSkillComponent != null)
                    continue; 
                if(!BattleUtils.IsLifeBody(entity))
                    continue; 
                JoyComponent joyComp = entity.JoyComponent;
                MoveComponent moveComp = entity.MoveComponent;
                AttrComponent attrComp = entity.AttrComponent;
                StatusComponent statusComp = entity.StatusComponent;
                RepelComponent repelComp = entity.RepelComponent;
                AutoWalkComponent autoWalkComp = entity.AutoWalkComponent;
                bool stopMove = statusComp.GetStatus(BuffSpecialTag.Dizziness) 
                                || statusComp.GetStatus(BuffSpecialTag.Idle)
                                || statusComp.GetStatus(BuffSpecialTag.Paralysis)
                                || statusComp.GetHandStatus(HandSpecialTag.BeSprint)
                                || statusComp.GetHandStatus(HandSpecialTag.BeSnag) || repelComp != null;
                if(stopMove)
                    continue;
                // if (entity.TrackComponent != null && !entity.TrackComponent.IsCanJoyMove)
                //     continue;
                float speed = BattleCalcUtils.GetMoveSpeed(attrComp);
                if (joyComp.JoyDirX > 0)
                {
                    moveComp.DirX = speed;
                    moveComp.LookDir = LOOK_DIR.LookRight;
                }
                else if (joyComp.JoyDirX < 0)
                {
                    moveComp.DirX = -speed;
                    moveComp.LookDir = LOOK_DIR.LookLeft;
                }
                else if (!autoWalkComp.IsAutoWalk)
                {
                    moveComp.DirX = 0;
                }
            }
        }
    }
}