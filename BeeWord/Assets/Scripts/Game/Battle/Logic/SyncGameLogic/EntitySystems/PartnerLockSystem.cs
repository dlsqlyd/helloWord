using System;
using System.Collections.Generic;
using Slot.Config;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    public class PartnerLockSystem : SystemBase
    {  
        private PartnerSingletonComponent partnerSingleton;
        [Preserve]
        public PartnerLockSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(AttackComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("PartnerAttackSystem System Init"); 
            partnerSingleton = m_world.GetSingletonComp<PartnerSingletonComponent>(); 
        } 

        public override void FixedUpdate(int deltaTime)
        {
            //随从大于>1
           
            
        }
    }
}