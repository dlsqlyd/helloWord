using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using UnityEngine.Scripting;
using Slot.Config;

namespace BGame.Battle
{
    /// <summary>
    /// 休息的系统 休息的时间内 怪物往回走/主角随从原地休息 （并且出现篝火）
    /// </summary>
    public class RestSystem : SystemBase
    {
        [Preserve]
        public RestSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(MoveComponent),
                typeof(RestComponent)
            };
        }

        public override void Init()
        {  
            BattleLog.Log("RestSystem System Init");
        } 

        public override void FixedUpdate(int deltaTime)
        {
            JInt tick = 3;
            if (m_world.FrameCount % tick != 0) //降低检查频率
                return; 
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int i = count - 1; i >= 0; i--)
            {
                EntityBase entity = list[i];
                MoveComponent moveComponent = entity.MoveComponent;
                RestComponent restComponent = entity.RestComponent;
                CampComponent campComp = entity.CampComponent;
                if ((int)m_world.CurTime < restComponent.RestDelayTime)
                {
                    continue;
                }

                if ((int)m_world.CurTime >= restComponent.RestTime)
                {
                    entity.RemoveComp<RestComponent>(); 
                    JInt campCount = entity.comps.Length;
                    for (int j = 0; j < campCount; j++) 
                    {
                        if(entity.comps[j] == null)
                            continue;
                        entity.comps[j].IsExecutable = true;
                    }
                    m_world.IsInRest = false;
                    if (BattleUtils.IsMonster(campComp))
                        moveComponent.LookDir = LOOK_DIR.LookLeft;
                    continue;
                }
                if (BattleUtils.IsMonster(campComp))
                {
                    if ((int)m_world.CurTime < restComponent.RMoveTime)
                    {
                        moveComponent.LookDir = LOOK_DIR.LookRight;
                        moveComponent.PosX = (moveComponent.PosX + moveComponent.DirX.AsFloat() * deltaTime / -500f * tick).AsFloat();
                        moveComponent.PosY = (moveComponent.PosY + moveComponent.DirY.AsFloat() * deltaTime / -500f * tick).AsFloat();
                    }
                }
                else if (BattleUtils.IsBullet(campComp))
                {
                    moveComponent.PosX = (moveComponent.PosX + moveComponent.DirX.AsFloat() * deltaTime / 500f * tick).AsFloat();
                    moveComponent.PosY = (moveComponent.PosY + moveComponent.DirY.AsFloat() * deltaTime / 500f * tick).AsFloat();
                }
                else if (BattleUtils.IsHero(campComp) || BattleUtils.IsPartner(campComp))
                {
                    moveComponent.LookDir = LOOK_DIR.LookRight;
                    //回血
                    LifeComponent lifeComponent = entity.LifeComponent;
                    JLong maxHP = BattleCalcUtils.GetAllAttrVal(lifeComponent.Entity, AttributeType.Hp);
                    JLong add = (long)((maxHP - lifeComponent.LifeHP) * BattleConst.USE_ONE_FRAME_TIME / 800f);
                    if (lifeComponent.LifeHP < maxHP)
                    {
                        BuffUtils.AddHP(add, entity);
                    }

                    //切换动画
                    if((int)entity.World.CurTime >= restComponent.IdleSleepTime && BattleUtils.IsHero(campComp))
                    {
                        restComponent.IdleSleepTime = int.MaxValue;
                        if (entity.PrefabComponent == null || entity.PrefabComponent.BattleObj == null)
                            continue;
                        entity.PrefabComponent.BattleObj?.IdleSleep();
                    }
                }
            }
        } 
    }
}