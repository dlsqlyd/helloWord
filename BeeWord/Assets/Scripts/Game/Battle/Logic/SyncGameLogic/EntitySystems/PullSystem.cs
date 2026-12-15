using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    //钩住一个目标，并且给目标上一个buff
    public class PullSystem : SystemBase
    {
        [Preserve]
        public PullSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(MoveComponent),
                typeof(PullComponent)
            };
        }

        public override void Init()
        {  
            BattleLog.Log("PullSystem System Init");
        }

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
             if (m_world.FrameCount % 3 != 0) //降低检查频率
                return;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int i = count - 1; i >= 0; i--)
            {
                EntityBase entity = list[i];
                PullComponent pullComp = entity.PullComponent;
                if(!pullComp.IsExecutable)
                    continue;
                BattleUtils.SetHandStatus(entity, HandSpecialTag.BeSnag);
                MoveComponent moveComp = entity.MoveComponent;
                bool isFinish = false;
                for(int c = pullComp.TargetIds.Count - 1;c >= 0;c--)
                {
                    JInt targetId = pullComp.TargetIds[c];
                    if(entity.World.TryGetEntity(targetId,out EntityBase targetEntity))
                    {
                        if(!BattleUtils.IsLifeBody(targetEntity))
                            continue;
                        MoveComponent beMoveComp = targetEntity.MoveComponent;
                        beMoveComp.PosX = beMoveComp.PosX - pullComp.PullSpeed;
                        BuffComponent buffComp = targetEntity.BuffComponent;
                        bool isBuff = BuffUtils.BuffIsExist(buffComp,pullComp.BuffId);
                        bool isUse = pullComp.IsUseBuff.Contains(targetEntity.ID);
                        if(!isBuff && !isUse && beMoveComp.PosX < moveComp.PosX + pullComp.PullPos)
                        {
                            BuffUtils.AddBuffToTarget(pullComp.BuffId,pullComp.SKillId,entity,targetEntity);
                            pullComp.IsUseBuff.Add(targetEntity.ID);
                            BattleUtils.RemoveHandStatus(targetEntity, HandSpecialTag.BeSnag);
                            pullComp.TargetIds.RemoveAt(c);
                            isFinish = pullComp.TargetIds.Count == 0;
                        }
                    }
                }
                //时间到了移除
                if(entity.World.CurTime >= pullComp.Time || isFinish)
                {
                    entity.RemoveComp<PullComponent>();
                    List<EntityBase> entitys = entity.World.EntityList;
                    foreach(EntityBase entity1 in entitys)
                    {
                        if(BattleUtils.IsLifeBody(entity1))
                        {
                            BattleUtils.RemoveHandStatus(entity1, HandSpecialTag.BeSnag);
                        }
                    }
                }
            }
        }
    }
}