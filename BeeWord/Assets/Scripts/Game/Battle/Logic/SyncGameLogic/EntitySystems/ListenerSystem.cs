using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Slot.Config;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    public class ListenerSystem : SystemBase
    {
        [Preserve]
        public ListenerSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(ListenerComponent),
                typeof(HeroComponent)
            };
        }

        public override void Init()
        {  
            BattleLog.Log("ListenerSystem Init");
        } 

        public override void FixedUpdate(int deltaTime)
        { 
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
            if (m_world.FrameCount % 60 != 0) //降低检查频率
                return; 
            List<EntityBase> list = GetEntityList();
            ListenerUtils.SetHeroList(list);
            JInt count = list.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = list[i];
                ListenerComponent listenerComponent = entity.ListenerComponent;
                if (!listenerComponent.IsExecutable)
                    continue;
                JInt size = listenerComponent.ListenerDatas.Count;
                for (int j = 0; j < size; j++)
                {
                    ListenerData data = listenerComponent.ListenerDatas[j];
                    SkillTriggerCfg cfg = BattleCfgManager.SkillTriggerColl.GetDataById(data.ListenCfgId);
                    // if (cfg.ClassPassive == 1) // 只检查职业被动
                    ListenerUtils.CheckListener((ListenerType)cfg.CondType, entity, null);
                }
            }
        } 
    }
}