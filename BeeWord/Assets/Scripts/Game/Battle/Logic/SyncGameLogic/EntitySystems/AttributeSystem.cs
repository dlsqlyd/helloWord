using System;
using System.Collections.Generic;
using Slot.Config;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    public class AttributeSystem : SystemBase
    {
        [Preserve]
        public AttributeSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] 
            {
                typeof(AttrComponent), 
                typeof(BuffComponent), 
            };
        }

        public override void Init()
        {  
            BattleLog.Log("AttributeSystem Init");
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
                AttrComponent attrComp = entity.AttrComponent;
                if (!attrComp.IsExecutable)
                    continue;
                if (!attrComp.IsAttrDirty)
                    continue;
                //同步词条属性 同步移动速度 同步攻击速度 
                LifeComponent lifeComp = entity.LifeComponent;
                JLong oldMaxHp = lifeComp.LifeMaxHP;//BattleCalcUtils.GetAllAttrVal(entity, AttributeType.Hp);// 
                BuffComponent buffComp = entity.BuffComponent;
                AttrManager.Instance.RefreshAttr(buffComp, attrComp);
                JLong newMaxHp = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.Hp);
                // 血条变化
                 if (oldMaxHp != newMaxHp)
                 {
                     JLong addHP = newMaxHp - oldMaxHp;
                     lifeComp.LifeMaxHP = newMaxHp;
                     BuffUtils.AddHP(addHP, entity);
                 }
                MoveComponent moveComp = entity.MoveComponent;
                if (moveComp != null)
                {
                    CampComponent campComp = entity.CampComponent;
                    float speed = BattleCalcUtils.GetMoveSpeed(attrComp);
                    if (moveComp.DirX > 0)
                        moveComp.DirX = speed;
                    else if (moveComp.DirX < 0)
                        moveComp.DirX = -speed;
                    else
                    {
                        moveComp.DirX = campComp.CampType == CAMP_TYPE.CampAttack ? speed : -speed;
                    }
                }
                
                attrComp.IsAttrDirty = false;
            }
        } 
    }
}