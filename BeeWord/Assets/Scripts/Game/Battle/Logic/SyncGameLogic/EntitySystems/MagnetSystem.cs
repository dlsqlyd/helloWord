using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Slot.Config;
using UnityEngine;

/*
磁吸系统，把周围的单位向自己的中心吸引
*/
namespace BGame.Battle
{
    public class MagnetSystem : SystemBase
    {
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(MagnetComponent)
            };
        }

        public override void Init()
        {  
            BattleLog.Log("MagnetSystem Init");
        }

        public override void Dispose()
        {
        }

        public override void BeforeFixedUpdate(int deltaTime) 
        {

        }

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
            // if (m_world.FrameCount % 3 != 0) //降低检查频率
            //     return;
            List<EntityBase> list = GetEntityList();
            int count = list.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = list[i];               
                MagnetComponent magnetComponent = entity.MagnetComponent;
                if (!magnetComponent.IsExecutable)
                    continue;
                if (magnetComponent.MagnetTime != -1 && magnetComponent.MagnetTime < m_world.CurTime)
                    continue;
                MoveComponent moveComponent = entity.MoveComponent;
                List<EntityBase> beAttackEnitys = null;
                if (magnetComponent.MagnetType == MAGENT_TYPE.AllCircle)
                    beAttackEnitys = SkillUtils.FindSkillTargetsByDis(m_world.EntityList, entity, SelectTargetCampType.Enemy, magnetComponent.MagnetRadius.AsFloat(), true);
                else
                    beAttackEnitys = SkillUtils.FindSkillTargetsByDis(m_world.EntityList, entity, SelectTargetCampType.Enemy, magnetComponent.MagnetRadius.AsFloat(), false);
                for (int j = 0; j < beAttackEnitys.Count; j++)
                {
                    EntityBase entityB = beAttackEnitys[j];
                    MoveComponent moveComponentB = entityB.MoveComponent;
                    float force = magnetComponent.MagnetForce.AsFloat();
                    Vector2 offset = new Vector2();
                    offset.x = moveComponent.PosX.AsFloat() - moveComponentB.PosX.AsFloat();
                    offset.y = moveComponent.PosY.AsFloat() - moveComponentB.PosY.AsFloat();
                    if (BattleUtils.IsBullet(entity.CampComponent))
                    {
                        EntityBase heroEntity = m_world.GetEntity(entity.LifeComponent.CreateEntityId);
                        if (heroEntity != null && BattleUtils.IsLifeBodyEx(heroEntity))
                        {
                            float dirxHero = heroEntity.MoveComponent.PosX.AsFloat() - moveComponentB.PosX.AsFloat();
                            if (dirxHero * offset.x  > 0)
                                continue;
                        }
                    }
                    offset.Normalize();
                    // if (entityB.TrackComponent != null && !BattleUtils.IsBoss(entityB))
                    //     entityB.TrackComponent.BeginX += offset.x * force;
                    // moveComponentB.PosX += offset.x * force;
                    // moveComponentB.PosY += offset.y * force;
                }
            }
        }

        public override void LateFixedUpdate(int deltaTime) 
        { 

        }
    }
}