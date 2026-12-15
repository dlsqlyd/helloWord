using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    public class InvincibleSystem : SystemBase
    {
        [Preserve]
        public InvincibleSystem()
        {
        }

        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(InvincibleComponent),
            };
        }

        public override void Init()
        {
            BattleLog.Log("InvincibleSystem Init");
        }

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
            if (m_world.FrameCount % 3 != 0)
                return;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int r = count - 1; r >= 0; r--)
            {
                EntityBase entity = list[r];
                InvincibleComponent invComp = entity.InvincibleComponent;
                if (invComp == null || !invComp.IsExecutable)
                    continue;

                JInt curTime = m_world.CurTime;

                if (invComp.State == INVINCIBLE_STATE.Waiting)
                {
                    if (curTime >= invComp.DelayTime)
                    {
                        invComp.State = INVINCIBLE_STATE.Active;
                    }
                }
                else if (invComp.State == INVINCIBLE_STATE.Active)
                {
                    if (curTime >= invComp.EndTime)
                    {
                        invComp.State = INVINCIBLE_STATE.Expired;
                    }
                }
                else if (invComp.State == INVINCIBLE_STATE.Expired)
                {
                    invComp.EndTime = 0;
                    invComp.DelayTime = 0;
                    entity.RemoveComp<InvincibleComponent>(); 
                }
            }
        }
    }
}
