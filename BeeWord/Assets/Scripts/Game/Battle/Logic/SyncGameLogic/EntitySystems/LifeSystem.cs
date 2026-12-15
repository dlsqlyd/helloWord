using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Slot.Config;
using Slot.Game;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    /// <summary>
    /// 存活检测系统，怪物在死亡之后可以触发技能修改属性。
    /// </summary>
    public class LifeSystem : SystemBase
    {
        [Preserve]
        public LifeSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(LifeComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("LifeSystem Init");
        } 

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.FrameCount % 3 != 0) //降低检查频率
                return;
            EntityWorld entityWorld = m_world as EntityWorld;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int i = count - 1; i >= 0; i--)
            {
                EntityBase entity = list[i];
                LifeComponent lifeComponent = entity.LifeComponent;
                if (!lifeComponent.IsExecutable)
                    continue;
                if (lifeComponent.LifeTime > 0 && lifeComponent.LifeTime < entity.World.CurTime)//时长限制
                {
                    m_world.RemoveEntity(entity);
                }
                // Adventure 生存战怪物血量等于 0 时也进入死亡逻辑。
                else if (lifeComponent.LifeHP < 0)
                {
                    CampComponent campComp = entity.CampComponent;
                    if(BattleUtils.IsBullet(campComp))
                        continue;
                    JInt lastId = lifeComponent.LastAttackId;
                    if(lastId != 0 &&  m_world.TryGetEntity(lastId,out var attackerEntity))
                    {
                        lifeComponent.LastAttackId = 0;
                    } 
                    if (BattleUtils.IsMonster(campComp) && m_world.IsClient)
                    {
                        MonsterComponent monsterComp = entity.MonsterComponent;
                    }
                    //有区别
                    LogicCommandComponent logicCommand = entity.LogicCommandComponent;
                    if (logicCommand != null && entityWorld.IsClient)
                    {
                        List<CommandData> commandList = logicCommand.CommandList;
                        JInt len = commandList.Count;
                        for (int j = 0; j < len; j++)
                        {
                            CommandData commandData = commandList[j];
                            BGame.Battle.Client.CommandManager.Instance.DispatchCommand(entity, commandData);
                        }
                        commandList.Clear();
                    }
                    CloneComponent clone = entity.CloneComponent;
                    if (clone != null  && clone.logicId > 0)
                    {
                        switch (clone.logicId)
                        {
                            case 1: //唤醒主英雄
                                EntityBase mainEntity = m_world.GetEntity(clone.mainEntityID);
                                VanishComponent vanish = mainEntity.VanishComponent;
                                if (vanish != null)
                                    vanish.EndTime = m_world.CurTime - 1;
                                for (int k = 0; k < list.Count; k++)
                                {
                                    if (list[k].CloneComponent != null &&
                                        list[k].CloneComponent.mainEntityID == clone.mainEntityID)
                                    {
                                        list[k].LifeComponent.LifeHP = -1;
                                    }
                                }

                                break;
                        }
                    }
                    if(BattleUtils.IsHero(campComp))
                    {
                       
                        BattleUtils.SetHeroDead(entity);
                    }
                    else
                    {
                        BattleUtils.SetEntityDelayDead(entity);
                    }

                   
                }
                //每秒检测回复生命
                if(this.m_world.CurTime >= lifeComponent.LastRestoreHPTime)
                    RestoreHP(lifeComponent);
            }
        } 
        
        //每秒检测回复生命
        private void RestoreHP(LifeComponent lifeComponent)
        {
        }
    }
}
