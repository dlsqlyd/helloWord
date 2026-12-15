using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    //隐身系统 - 隐身后实体完全消失，所有组件暂停
    public class VanishSystem : SystemBase
    {
        [Preserve]
        public VanishSystem()
        {
        }

        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(VanishComponent),
            };
        }

        public override void Init()
        {
            BattleLog.Log("VanishSystem Init");
        }

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
            if (m_world.FrameCount % 6 != 0)
                return;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int r = count - 1; r >= 0; r--)
            {
                EntityBase entity = list[r];
                VanishComponent vanishComp = entity.VanishComponent;
                if (vanishComp == null || !vanishComp.IsExecutable)
                    continue;

                JInt curTime = m_world.CurTime;

                if (vanishComp.State == VANISH_STATE.Waiting)
                {
                    if (curTime >= vanishComp.DelayTime)
                    {
                        vanishComp.State = VANISH_STATE.Active;
                        SetEntityCompsExecutable(entity, false);
                    }
                }
                else if (vanishComp.State == VANISH_STATE.Active)
                {
                    if (vanishComp.EndTime > 0 &&curTime >= vanishComp.EndTime)
                    {
                        vanishComp.State = VANISH_STATE.Expired;
                        SetEntityCompsExecutable(entity, true);
                    }
                }
                else if (vanishComp.State == VANISH_STATE.Expired)
                {
                    vanishComp.EndTime = 0;
                    vanishComp.DelayTime = 0;
                    entity.RemoveComp<VanishComponent>();
                }
            }
        }

        private void SetEntityCompsExecutable(EntityBase entity, bool executable)
        {
            for (int i = 0; i < entity.comps.Length; i++)
            {
                ComponentBase comp = entity.comps[i];
                if (comp == null)
                    continue;
                if (comp is VanishComponent)
                    continue;
                comp.IsExecutable = executable;
            }
            if (entity.PrefabComponent != null)
                entity.PrefabComponent.IsExecutable = true;
            // if (entity.TrackComponent != null)
            //     entity.TrackComponent.IsExecutable = true;
        }
    }
}
