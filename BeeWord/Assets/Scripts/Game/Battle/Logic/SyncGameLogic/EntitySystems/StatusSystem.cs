using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Slot.Config;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    /// <summary>
    /// 状态检测和修改系统
    /// </summary>
    public class StatusSystem : SystemBase
    {
        [Preserve]
        public StatusSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(StatusComponent),
                typeof(BuffComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("StatusSystem Init");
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
                StatusComponent statusComp = entity.StatusComponent;
                if (!statusComp.IsExecutable)
                    continue;
                if (!statusComp.IsStatusDirty)
                    continue;
                bool isNowShield = statusComp.GetStatus(BuffSpecialTag.Shield);
                //同步词条属性 特殊状态
                BuffComponent buffComponent = entity.BuffComponent;
                JInt size = buffComponent.TriggerDatas.Count;
                statusComp.ClearAllStatus();
                for (int j = 0; j < size; j++)
                {
                    TriggerData triggerData = buffComponent.TriggerDatas[j];
                    if (triggerData.SpecialTag != BuffSpecialTag.None)
                    {
                        statusComp.SetStatus(triggerData.SpecialTag, true);
                    }
                } 
                CommandUtils.CreateSpecialTagCommand(entity, statusComp.StatusFlag);
                statusComp.IsStatusDirty = false;
                //上次是有护盾的
                if(isNowShield)
                    CheckShield(statusComp);
            }
        }

        private void CheckShield(StatusComponent statusComp)
        {
            //获取现在护盾状态
            bool isNowShield = statusComp.GetStatus(BuffSpecialTag.Shield);
            if(!isNowShield)
            {
                LifeComponent lifeComp = statusComp.Entity.LifeComponent;
                lifeComp.LifeShield = 0;
            } 
        }
    }
}