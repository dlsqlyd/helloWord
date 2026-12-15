using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Slot.Config;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    /// <summary>
    /// 用于处理移动方向的系统
    /// </summary>
    public class TrapSystem : SystemBase
    {
        [Preserve]
        public TrapSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(TrapComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("Trap System Init");
        } 

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
            if (m_world.FrameCount % 3 != 0) //降低检查频率
                return; 
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = list[i];
                TrapComponent trapComponent = entity.TrapComponent;
                if (!trapComponent.IsExecutable || trapComponent.TrapState != TRAP_STATE.Effecting)
                    continue;
                CampComponent campComponent = entity.CampComponent;
                SkillTrapCfg trap = BattleCfgManager.SkillTrapColl.GetDataById(campComponent.CfgId);
                 if (trap.EffectTrigger == (int)TRAP_TRIGGER_TYPE.AtOnce || trap.EffectTrigger == (int)TRAP_TRIGGER_TYPE.Coll)
                {
                    bool isRun = DoTrapEffect(trapComponent, trap);
                    if (isRun)
                    {
                        trapComponent.TrapState = TRAP_STATE.Finish;
                        LifeComponent lifeComponent =  entity.LifeComponent;
                        lifeComponent.LifeTime = m_world.CurTime;
                        BattleLog.Log("time:"+ m_world.CurTime + "++removeTrap entity id = " + entity.ID + " cfgid = " + campComponent.CfgId);

                    }
                }
                else if (trap.EffectTrigger == (int)TRAP_TRIGGER_TYPE.Cycle)
                {
                    if (trapComponent.LastUseTrapTime + trap.Interval <= m_world.CurTime)
                    {
                        trapComponent.LastUseTrapTime = m_world.CurTime;
                        DoTrapEffect(trapComponent, trap);
                    }
                }

                 if (trapComponent.FollowEntityId > -1 && m_world.GetEntityIsExist(trapComponent.FollowEntityId))
                {
                    EntityBase follower = m_world.GetEntity(trapComponent.FollowEntityId );
                    MoveComponent followerMove = follower.MoveComponent;
                    CollisionComponent followerColl = follower.CollisionComponent;
                    MoveComponent move = entity.MoveComponent;
                    CollisionComponent coll = entity.CollisionComponent;
                    if (followerMove != null)
                    {
                        move.PosX = followerMove.PosX;
                        move.PosY = followerMove.PosY;
                    }
                }
            }
        }

        private bool DoTrapEffect(TrapComponent trapComponent, SkillTrapCfg trap)
        {
            bool isOk = false;
            JInt len = trapComponent.HistoryEntityIds.Count;
            for (int j = 0; j < len; j++)
            {
                if (!m_world.GetEntityIsExist(trapComponent.HistoryEntityIds[j]))
                    continue;
                EntityBase hurtEntity = m_world.GetEntity(trapComponent.HistoryEntityIds[j]);
                _DoTrapEffect(trapComponent, hurtEntity, trap);
                isOk = true;
            }
            trapComponent.HistoryEntityIds.Clear();
            trapComponent.HistoryEntityMap.Clear();
            return isOk;
        }

        private void _DoTrapEffect(TrapComponent trapComponent, EntityBase hurtEntity, SkillTrapCfg trap) 
        {
            JInt count = trap.StatusId.Count;
            if (!m_world.GetEntityIsExist(trapComponent.UseEntityId))
            {
                BattleLog.LogError("_DoTrapEffect error not exit entitiId = " + trapComponent.UseEntityId);
                return;
            }
            EntityBase attack = m_world.GetEntity(trapComponent.UseEntityId);
            for (int i = 0; i < count; i++)
            {
                if (!BattleUtils.IsLifeBody(hurtEntity))
                    continue;
                BuffData buffData = BuffUtils.CreateBuffData(trap.StatusId[i], 0, trapComponent.CreateSkillId, attack, hurtEntity);
                buffData.TrapEntityId = trapComponent.Entity.ID;
                BuffComponent buffCom = hurtEntity.BuffComponent;
                BuffUtils.CompentAddBuff(buffCom,buffData,attack);
            }
        } 
    }
}