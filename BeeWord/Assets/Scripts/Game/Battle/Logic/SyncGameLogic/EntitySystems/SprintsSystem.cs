using System;
using System.Collections.Generic;
using Slot.Config;
using Slot.Game;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    /// <summary>
    /// 击飞系统，冲锋会带着敌人跑
    /// </summary>
    public class SprintsSystem : SystemBase
    {
        [Preserve]
        public SprintsSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(MoveComponent),
                typeof(SprintsComponent)
            };
        }

        public override void Init()
        {  
            BattleLog.Log("SprintsSystem System Init");
        } 

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
             if (m_world.FrameCount % 2 != 0) //降低检查频率
                return;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int i = count - 1; i >= 0; i--)
            {
                if(i >= list.Count)
                    continue;
                EntityBase entity = list[i];
                SprintsComponent sprintsComp = entity.SprintsComponent;
                if(!sprintsComp.IsExecutable)
                    continue;
                //给自己设置冲锋标志
                BattleUtils.SetHandStatus(entity, HandSpecialTag.BeSprint);
                MoveComponent moveComp = entity.MoveComponent;
                //设置自己的移动位置
                if (sprintsComp.IsExecutable && (moveComp.DirX != 0 || moveComp.DirY != 0))
                    moveComp.PosX = (moveComp.PosX + sprintsComp.RepelSpd * moveComp.DirX * deltaTime / 1000f).AsFloat();
                
                for(int q = sprintsComp.TargetIds.Count - 1;q>=0;q--)
                {
                    JInt targetId = sprintsComp.TargetIds[q];
                    if(entity.World.TryGetEntity(targetId,out EntityBase targetEntity))
                    {
                        //如果目标是英雄，判读目标是否冲锋状态
                        HeroComponent beHeroComp = targetEntity.HeroComponent;
                        SprintsComponent beSprintsComp = targetEntity.SprintsComponent;
                        JInt buffId = sprintsComp.BuffId;
                        JInt skillId = sprintsComp.SKillId;
                        if(beHeroComp != null && beSprintsComp != null)
                        {
                            //双方都在冲锋时：谁后发起冲锋谁的优先级更高（将先发起冲锋的顶退）
                            if(sprintsComp.Time < beSprintsComp.Time)
                            {
                                targetEntity.RemoveComp<SprintsComponent>();
                                //立即结束
                                sprintsComp.Time = 0;
                            }
                            else
                            {
                                entity.RemoveComp<SprintsComponent>();
                                targetEntity.SprintsComponent.Time = 0;
                                continue;
                            }
                        }
                        else
                        {
                            MoveComponent beMoveComp = targetEntity.MoveComponent;
                            CollisionComponent beCollisionComp = targetEntity.CollisionComponent;
                            CollisionComponent collisionComp = entity.CollisionComponent;
                            if(targetEntity.CampComponent.CampType == CAMP_TYPE.CampAttack)
                                beMoveComp.PosX = moveComp.PosX + collisionComp.OffsetX - (beCollisionComp.Radius + collisionComp.Radius) - beCollisionComp.OffsetX;
                            else
                                beMoveComp.PosX = moveComp.PosX + collisionComp.OffsetX + (beCollisionComp.Radius + collisionComp.Radius) - beCollisionComp.OffsetX;
                        }
                        
                        BuffComponent buffComp = targetEntity.BuffComponent;
                        bool isBuff = BuffUtils.BuffIsExist(buffComp,buffId);
                        bool isUse = sprintsComp.IsUseBuff.Contains(targetEntity.ID);
                        if(!isBuff && !isUse)
                        {
                            BuffUtils.AddBuffToTarget(buffId,skillId,entity,targetEntity);
                            sprintsComp.IsUseBuff.Add(targetEntity.ID);
                        }
                    }
                }

                //时间到了移除
                if(entity.World.CurTime >= sprintsComp.Time)
                {
                    for(int q = 0;q<sprintsComp.IsUseBuff.Count;q++)
                    {
                        JInt entityId = sprintsComp.IsUseBuff[q];
                        if(entity.World.TryGetEntity(entityId,out EntityBase beEntity))
                        {
                            if(!BattleUtils.IsLifeBody(beEntity))
                                continue;
                            JInt time =  50;
                            JInt dirx = -10;
                            BattleUtils.CreateRepelComponent(beEntity,0,time,dirx);
                        }
                    } 
                    entity.RemoveComp<SprintsComponent>();
                    List<EntityBase> entitys = entity.World.EntityList;
                    foreach(EntityBase entity1 in entitys)
                    {
                        if(BattleUtils.IsBullet(entity1.CampComponent))
                            continue;
                        if(BattleUtils.IsLifeBody(entity1))
                        {
                            BattleUtils.RemoveHandStatus(entity1, HandSpecialTag.BeSprint);
                        }
                    } 
                }
            }
        }
    }
}
