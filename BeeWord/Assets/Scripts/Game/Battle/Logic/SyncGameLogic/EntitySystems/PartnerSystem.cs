using System;
using System.Collections.Generic;
using Slot.Game;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    public class PartnerSystem : SystemBase
    { 
        private PartnerSingletonComponent partnerSingleton;
        [Preserve]
        public PartnerSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(HeroComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("PartnerSystem System Init");
            partnerSingleton = m_world.GetSingletonComp<PartnerSingletonComponent>(); 
        } 

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.FrameCount % 10 != 0) //降低检查频率
                return; 
            //攻击方
            List<int> atkPartnerKeys = partnerSingleton.AtkPartners.Keys;
            for(int i=0;i<atkPartnerKeys.Count;i++)
            {
                JInt key = atkPartnerKeys[i];
                PartnerData partnerData = partnerSingleton.AtkPartners[key];
                switch(partnerData.State)
                {
                    case PartnerState.Reset:
                        {
                            partnerData.EndTime = this.m_world.CurTime;
                            EntityBase entity = this.m_world.GetEntity(partnerData.EntityId);
                            BattleDataManager.Instance.CreatPartner(m_world as EntityWorld, partnerData.CfgId,partnerData.Lv,partnerData.Star, partnerData.BuffLv, entity,partnerData.IsUserMonster);
                            partnerData.State = PartnerState.Battle;
                            if (m_world.IsClient)
                                GameEvent.BattleContainer.TriggerEvent(BattleEventType.Partner,partnerData.State,partnerData.CfgId);
                        }
                        break;
                    case PartnerState.Revive:
                    case PartnerState.Summon:
                        if(this.m_world.CurTime >= partnerData.EndTime)
                        {
                            EntityBase entity = this.m_world.GetEntity(partnerData.EntityId);
                            BattleDataManager.Instance.CreatPartner(m_world as EntityWorld, partnerData.CfgId,partnerData.Lv,partnerData.Star, partnerData.BuffLv, entity, partnerData.IsUserMonster);
                            partnerData.State = PartnerState.Battle;
                            if (m_world.IsClient)
                                GameEvent.BattleContainer.TriggerEvent(BattleEventType.Partner,partnerData.State,partnerData.CfgId);
                        }
                        break; 
                }
            }
            //防御方
            List<int>defPartnerKeys = partnerSingleton.DefPartners.Keys;
            BattleMode battleMode = (m_world as EntityWorld).Sim.SimBattleMode;
            for (int i = 0; i < defPartnerKeys.Count; i++)
            {
                JInt key = defPartnerKeys[i];
                PartnerData partnerData = partnerSingleton.DefPartners[key];
                switch (partnerData.State)
                {
                    case PartnerState.Reset:
                        {
                            partnerData.EndTime = this.m_world.CurTime;
                            EntityBase entity = this.m_world.GetEntity(partnerData.EntityId);
                            BattleDataManager.Instance.CreatPartner(m_world as EntityWorld, partnerData.CfgId, partnerData.Lv, partnerData.Star, partnerData.BuffLv, entity, partnerData.IsUserMonster);
                            partnerData.State = PartnerState.Battle;
                            if (m_world.IsClient)
                                GameEvent.BattleContainer.TriggerEvent(BattleEventType.Partner, partnerData.State, partnerData.CfgId);
                        }
                        break;
                    case PartnerState.Revive:
                    case PartnerState.Summon:
                        if (this.m_world.CurTime >= partnerData.EndTime)
                        {
                            EntityBase entity = this.m_world.GetEntity(partnerData.EntityId);
                            BattleDataManager.Instance.CreatPartner(m_world as EntityWorld, partnerData.CfgId, partnerData.Lv, partnerData.Star, partnerData.BuffLv, entity, partnerData.IsUserMonster);
                            partnerData.State = PartnerState.Battle;
                            if (m_world.IsClient)
                                GameEvent.BattleContainer.TriggerEvent(BattleEventType.Partner, partnerData.State, partnerData.CfgId);
                        }
                        break;
                }
            }
        }
    }
}