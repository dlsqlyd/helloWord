using System;
using System.Collections.Generic;
using BGame.Battle.TrueSync;
using Slot.Game;

namespace BGame.Battle
{
    public class HeroDistanceSystem : SystemBase
    {
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(HeroDistanceComponent)
            };
        }

        public override void Init()
        {
            BattleLog.Log("HeroDistanceSystem Init");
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
            if (m_world.FrameCount % 5 != 0) //降低检查频率
                return;
            EntityWorld world = m_world as EntityWorld;
            EntityBase hero = world.HeroEntity;
            if (hero == null || hero.MoveComponent == null)
                return;

            List<EntityBase> list = GetEntityList();
            int count = list.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = list[i];
                if (entity.ID == hero.ID)
                    continue;
                HeroDistanceComponent distComp = entity.HeroDistanceComponent;
                if (!distComp.IsExecutable || !distComp.IsFirst)
                    continue;
                FP dis = BattleUtils.Disance(entity, hero);
                distComp.IsNearHero = dis < distComp.Threshold;
                if (distComp.IsNearHero)
                {
                    distComp.IsFirst = false;
#if !SERVERMODE
                if (m_world.IsClient)
                    GameEvent.BattleContainer.TriggerEvent<int, MONSTER_TYPE>(BattleEventType.BossWarning, entity.CampComponent.CfgId, entity.MonsterComponent.MonsterType);
#endif
                }
            }
        }

        public override void LateFixedUpdate(int deltaTime)
        {
        }
    }
}
