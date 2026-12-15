using System;
using System.Collections;
using System.Collections.Generic;

#if !SERVERMODE
using BGame.Battle.Client;
#endif

namespace BGame.Battle
{
    public class EntityWorld : GameWorldBase
    {
        //攻击方战车
        public EntityBase HeroEntity {get; set;} 
        //攻击方战车
        public EntityBase DefHeroEntity {get; set;} 
        public AutoIdSingletonComponent autoIdSingletonCom;  
        public override Type[] GameSystems()
        {
            return new Type[] {
                //逻辑层
                typeof(DelaySystem),
                typeof(LifeSystem),
                typeof(AttackSystem),
                typeof(ParabolaSystem),
                // typeof(TrackSystem),
                typeof(AdjustMVSystem),
                typeof(RepelSystem),
                // typeof(PartnerSystem),
                // typeof(PartnerLockSystem),
                typeof(MoveSystem),
                typeof(HeroDistanceSystem),
                typeof(JoySystem),
                typeof(AutoWalkSystem),
                typeof(CollisionSystem),
                typeof(MagnetSystem),
                typeof(SprintsSystem),
                typeof(PullSystem),
                typeof(HeroSystem),
                // typeof(MoveBoundSystem),
                typeof(ListenerSystem),
                typeof(TrapSystem),
                typeof(SkillSystem),
                typeof(JumpCastSkillSystem),
                // typeof(InvincibleSystem),
                typeof(VanishSystem),
                typeof(BuffSystem),
                typeof(AttributeSystem),
                typeof(StatusSystem),
                typeof(MonsterBuildSystem),
                typeof(DeadSystem),
                typeof(RestSystem),
            };
        }

        public override Type[] ClientSystem()
        { 
            return new Type[] {
                //表现层
#if !SERVERMODE
                typeof(PrefabSystem),
                typeof(ClientCommandSystem),
#endif
            };
        }

        public override Type[] GetRecordTypes()
        {
            return new Type[]
            {
                // typeof(LifeSpanComponent),
                // typeof(MoveComponent),
            };

        }

        public override Type[] GetRecordSingletonTypes()
        {
            if (Sim != null && Sim.SimBattleMode == BattleMode.PVELineMain)
                return new[] { typeof(MonsterGenerateSingletonComponent) };
            return new Type[] { };
        }

        //最简单
        public JInt HashWorld(bool isLog, ref string logStr)
        {
            JInt hash = 0;
            JInt count = m_entityList.Count;
            for (int i = 0; i < count; i++)
            {
                hash += m_entityList[i].ToHash(isLog, ref logStr);
            }
            return hash;
        }
        
        //相对详细
        public string HashWorldDetailString()
        {
            string hash = "";
            JInt count = m_entityList.Count;
            for (int i = 0; i < count; i++)
            {
                hash += m_entityList[i].ToHashDetailString();
            }
            return hash;
        }

        //最详细
        public string HashWorldString()
        {
            string hash = "";
            // JInt count = m_entityList.Count;
            // for (int i = 0; i < count; i++)
            // {
            //     hash += m_entityList[i].ToHashString();
            // }
            return hash;
        }

        public void SetAllMonsterDead()
        {
            for (int i = 0; i < m_entityList.Count; i++)
            {
                EntityBase entity = m_entityList[i];
                if (BattleUtils.IsLifeBody(entity) && BattleUtils.IsMonster(entity.CampComponent))
                {
                    BattleUtils.SetEntityDelayDead(entity);
                }
            }
        }
    }
}
