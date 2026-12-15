using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Slot.Game;
using UnityEngine.Scripting;
using Slot.Config;
using System.Diagnostics;

namespace BGame.Battle
{
    public class AttackSystem : SystemBase
    {
        [Preserve]
        public AttackSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(AttackComponent),
                // AttackComponent 还承担受击历史记录；没有技能组件的城墙不是攻击单位。
                typeof(SkillComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("AttackSystem Init");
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
                //只要cd到了就执行
                AttackComponent attackComp = entity.AttackComponent;
                if (!attackComp.IsExecutable)
                    continue;
                MoveComponent moveComp = entity.MoveComponent;
                if (attackComp.AttackDis == -1)
                {
                    SkillComponent skillComp = entity.SkillComponent;                    
                    SkillCfg nextSkillCfg = SkillUtils.GetNextUseSkillCfg(entity);
                    if (nextSkillCfg == null)
                    {
                        // moveComp.IsStopMove = true;
                        // BattleLog.LogError("skill cfg == null, skillId =" + skillComp.NextUseSKill);
                        continue;
                    } 
                    // 保留原随机分布，将距离偏移缩小到约正负 0.2 格
                    float offsetX = (BattleCalcUtils.GetRandom(m_world, i * 17, i + 7 + skillComp.NextUseSKill) % 1000 - 500) * 0.4f;
                    attackComp.AttackDis = BattleUtils.GridToWorld(nextSkillCfg.AtkDistance + attackComp.OffAtkDis + offsetX);
                    attackComp.AttackRange = BattleUtils.GridToWorld(nextSkillCfg.AtkRange + attackComp.OffAtkDis + offsetX);
                }

                EntityBase beAttackEntity;
               
                if (!attackComp.IsCanfire)
                {
                    bool newFire = BattleUtils.IsCanFireOther(entity.World.m_entityList, entity, out beAttackEntity);
                    attackComp.IsCanfire = newFire;
                }
                else
                {
                    bool isStopFire = BattleUtils.IsStopFireOther(entity.World.m_entityList, entity);
                    if (isStopFire == attackComp.IsCanfire)
                    {
                        attackComp.IsCanfire = !isStopFire;
                    }
                }
                if (!BattleUtils.IsHero(entity.CampComponent))
                {
                    moveComp.IsStopMove = attackComp.IsCanfire;
                }
               
                //GM
                #if UNITY_EDITOR
                    CampComponent campComp1 = entity.CampComponent;
                    if(BattleUtils.IsHero(campComp1))
                    {
                        if(!BattleController.Instance.IsHeroAttack)
                            attackComp.IsCanfire = false;
                    }
                #endif
            }
        } 
    }
}
