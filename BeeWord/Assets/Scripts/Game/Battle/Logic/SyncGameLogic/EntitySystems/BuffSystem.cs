using System;
using System.Collections.Generic;
using Slot.Config;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    public class BuffSystem : SystemBase
    {
        [Preserve]
        public BuffSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(BuffComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("BuffSystem Init");
        } 

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
            if (m_world.FrameCount % 3 != 0) //降低检查频率
                return;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int r = count - 1; r >= 0; r--)
            {
                if(r >= list.Count)
                    continue;
                EntityBase entity = list[r];
                if (BattleUtils.IsBullet(entity.CampComponent))
                    continue;
                BuffComponent buffComp = entity.BuffComponent;
                if (!buffComp.IsExecutable)
                    continue;
                JInt size = buffComp.BuffDatas.Count;
                for (int j = 0; j < size; j++)
                {
                    if (j < buffComp.BuffDatas.Count)
                    {
                        JInt buffId = buffComp.BuffDatas.Keys[j];
                        List<BuffData> buffDatas = buffComp.BuffDatas[buffId];
                        for(int z = 0;z<buffDatas.Count;z++)
                        {
                            BuffData buffData = buffDatas[z];
                            DoBuff(buffData,entity);
                        }
                        // foreach(BuffData buffData in buffDatas)
                        // {
                        //     DoBuff(buffData,entity);
                        // } 
                    }
                }
                if (BattleUtils.IsLifeBody(entity))
                    BuffUtils.RemoveFinishBuffData(entity);
            }
        }

        private void DoBuff(BuffData buffData,EntityBase triggerEntity)
        {
            if (buffData.BuffState == BUFF_STATE.Init)
            {
                if (buffData.BeginBufTime < m_world.CurTime)
                {
                    buffData.BuffState = BUFF_STATE.Effecting;
                }
            }
            else if (buffData.BuffState == BUFF_STATE.Effecting) //需要二次判断距离
            {
                SkillStatusCfg statusCfg = BattleCfgManager.SkillStatusColl.GetDataById(buffData.BuffCfgId);
                if (statusCfg.EffectTrigger == (int)BUFF_TRIGGER_TYPE.AtOnce || statusCfg.EffectTrigger == (int)BUFF_TRIGGER_TYPE.ByCollision)
                {
                    if (buffData.TriggerNum == 0)
                    {
                        // && BuffUtils.IsInSecondDistance(triggerEntity, buffData, m_world))
                        BuffUtils.TriggerBuf(buffData, m_world, null, triggerEntity);
                    }
                }
                else if (statusCfg.EffectTrigger == (int)BUFF_TRIGGER_TYPE.Cycle)
                {  
                    if (buffData.LastUseBufTime + statusCfg.Interval < m_world.CurTime)
                    {
                        //记录上次触发时间
                        buffData.LastUseBufTime = m_world.CurTime;
                        BuffUtils.TriggerBuf(buffData, m_world,null,triggerEntity); 
                    }
                } 
                //时间到了移除
                if (!buffData.IsAlways && m_world.CurTime >=buffData.EndBufTime)
                {
                    buffData.BuffState = BUFF_STATE.Finish;
                }
            }
        } 
    }
}