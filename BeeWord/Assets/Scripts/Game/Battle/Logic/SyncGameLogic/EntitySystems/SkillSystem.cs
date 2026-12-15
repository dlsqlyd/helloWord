using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BGame.Battle.Client;
using Slot.Config;
using Slot.Game;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    public class SkillSystem : SystemBase
    {
        [Preserve]
        public SkillSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(SkillComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("Skill System Init");
        } 

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            if (m_world.FrameCount % 3 != 0) //降低检查频率
                return;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = list[i];
                SkillComponent skillComp = entity.SkillComponent;
                StatusComponent statusComp = entity.StatusComponent; 
                if (!skillComp.IsExecutable)
                    continue; 
                DoRepeatBuff(entity, skillComp);
                //检测技能冷却
                // CheckSkillTime(skillComp); 
                //眩晕，麻痹，被冲锋
                JLong curTime = entity.World.CurTime; 
                if (skillComp.StiffnessTime > curTime)
                    continue;
                bool isInterrupt = statusComp.GetStatus(BuffSpecialTag.Dizziness) 
                || statusComp.GetStatus(BuffSpecialTag.Paralysis) 
                || statusComp.GetHandStatus(HandSpecialTag.BeSprint)
                || statusComp.GetHandStatus(HandSpecialTag.BeSnag);
               
                if(skillComp.PublicCD >= curTime)
                    continue;
                //等待吟唱完成,如果当前时间小于设定时间那么继续吟唱
                CheckSingSkill(skillComp,list,isInterrupt);
                if (isInterrupt)
                    continue;
                CampComponent campComp = entity.CampComponent; 
                AttackComponent attackComp = entity.AttackComponent;
                if (BattleUtils.IsHero(campComp))
                {

                    if (attackComp.IsCanfire)
                        AutoSkill(skillComp);
                }
                else
                {
                    //判断是否在攻击范围
                    if (attackComp.IsCanfire)
                    { 
                        //自动释放，并且不再吟唱状态就放下一个技能
                        if(skillComp.AutoUse && skillComp.SingSkillId == 0)
                            AutoSkill(skillComp); 
                    } 
                }

            }
        }

        private void DoRepeatBuff(EntityBase attackEntity, SkillComponent skillComp)
        {
            var list = skillComp.RepeatBuffs;
            JInt count = list.Count;
            if (count <= 0)
                return;
            long time = attackEntity.World.CurTime;
            for (int i = count - 1; i >= 0; i--)
            {
                RepeatBuffData rbData = list[i];
                if (rbData.RunTime > m_world.CurTime)
                    continue;
                SkillEffectCfg effectCfg = BattleCfgManager.SkillEffectColl.GetDataById(rbData.SkillEffId);
                SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(rbData.SkillId);
                JInt OffAtkDis = attackEntity.AttackComponent.OffAtkDis.AsInt();
                SkillTargetParam param = new SkillTargetParam(effectCfg, skillCfg.AtkRange + OffAtkDis);
                //选中目标
                List<EntityBase> beAttackEnitys = SkillUtils.FindSkillTargets(m_world.m_entityList, attackEntity, ref param);
                string str = "";
                for (int j = 0; j < beAttackEnitys.Count; j++)
                {
                    str = str + beAttackEnitys[j].ID + ",";
                }
                BattleLog.Log("time:" + time + " DoRepeatBuff " + attackEntity.ID +" select beattacker : " + str );

                for (int j = 0; j < beAttackEnitys.Count; j++)
                {
                    EntityBase beAttackEnity = beAttackEnitys[j];
                    BuffComponent buffComp = beAttackEnity.BuffComponent;
                    if(buffComp == null)
                        continue;
                    BuffData buffData = BuffUtils.CreateBuffData(effectCfg.StatusId[rbData.BufIndex], 0, rbData.SkillId , attackEntity, beAttackEnity);
                    BuffUtils.CompentAddBuff(buffComp,buffData,attackEntity);
                }
                list.Remove(rbData);
            }
        }
        //自动释放技能 
        private bool AutoSkill(SkillComponent skillComp)
        { 
            bool success = false;
            //数量为0就不释放
            JInt count = skillComp.MainSkills.Keys.Count;
            if(count == 0 || skillComp.PublicCD > skillComp.World.CurTime)
                return success;
            //遥感期间不允许释放
            JoyComponent joyComponent = skillComp.Entity.JoyComponent;
            if (joyComponent != null && joyComponent.JoyDirX != 0)
                return success;
            //冲刺期间不允许释放
            StatusComponent statusComp = skillComp.Entity.StatusComponent;
            if(statusComp.GetHandStatus(HandSpecialTag.BeSprint))
                return success;
   //          if (skillComp.Entity.TrackComponent != null &&skillComp.Entity.TrackComponent.BeginTime > 0)
			// {
			// 	return success;
			// }
            if(skillComp.NextUseSKill != 0)
            {
                if (!skillComp.MainSkills.ContainsKey(skillComp.NextUseSKill))
                {
                    skillComp.NextUseSKill = SkillUtils.GetNextUseSkill(skillComp.Entity);
                }

                SkillData skillData = skillComp.MainSkills[skillComp.NextUseSKill];
                if (skillData.SkillUseCD > skillComp.World.CurTime)
                    return success;
                if (BattleUtils.IsHero(skillComp.Entity.CampComponent) && skillData.IsNormal)
                {
                    skillComp.NextUseSKill = SkillUtils.GetNextUseSkill(skillComp.Entity);
                    skillData = skillComp.MainSkills[skillComp.NextUseSKill];
                }

                SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillComp.NextUseSKill);
                bool isReleased = SkillUtils.DoAttackSkill(skillComp.World.EntityList,skillComp.Entity,skillCfg);
                if (!isReleased)
                    return success;
#if !SERVERMODE
                if (m_world.IsClient)
                {
                    if (BattleUtils.IsHero(skillComp.Entity.CampComponent))
                        GameEvent.BattleContainer.TriggerEvent(BattleEventType.SkillRefreshAll);
                    else if (BattleUtils.IsBoss(skillComp.Entity))
                    {
                        if (!skillData.IsNormal)
                        {
                            GameEvent.BattleContainer.TriggerEvent(BattleEventType.BossUseSkill);
                        }
                    }
                }
#endif
                skillComp.Entity.MoveComponent.DirX = 0;
            }
            skillComp.NextUseSKill = SkillUtils.GetNextUseSkill(skillComp.Entity);
            if(skillComp.NextUseSKill != 0)
            {
                AttackComponent attackComp = skillComp.Entity.AttackComponent;                
                SkillCfg nextSkillCfg = SkillUtils.GetNextUseSkillCfg(skillComp.Entity);
                attackComp.AttackDis = BattleUtils.GridToWorld(nextSkillCfg.AtkDistance + attackComp.OffAtkDis);
                attackComp.AttackRange = BattleUtils.GridToWorld(nextSkillCfg.AtkRange + attackComp.OffAtkDis);
            }
            if (skillComp.World.Sim.SimBattleMode == BattleMode.PilingBattle &&
                BattleUtils.IsHero(skillComp.Entity.CampComponent))
            {
                skillComp.Entity.MoveComponent.PosX = 0.1f;
            }
            success = true;
            return success;
        }

        /// <summary>
        /// 技能吟唱
        /// </summary> 
        private void CheckSingSkill(SkillComponent skillComp,List<EntityBase> list,bool isInterrupt)
        {
            JLong curTime = skillComp.Entity.World.CurTime;
            if(skillComp.SingSkillId != 0)
            {
                if(isInterrupt)
                {
                    //打断了。
                    skillComp.SingSkillId = 0;
                    skillComp.SingEndTime = 0;
                    if (m_world.IsClient)
                        GameEvent.BattleContainer.TriggerEvent(BattleEventType.SingSkillProgress,0f);
                    CommandUtils.CreateSignalCommand(skillComp.Entity, true);
                }
                else
                {
                    if(curTime < skillComp.SingEndTime)
                    {
                        float progress = ((skillComp.SingEndTime - curTime) * 1f) / (skillComp.SingCDTime *1f);
                        if (m_world.IsClient)
                            GameEvent.BattleContainer.TriggerEvent(BattleEventType.SingSkillProgress,progress);
                        return;
                    }
                    SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillComp.SingSkillId);
                    int cd = skillCfg.SkillCd == null ? 0 : skillCfg.SkillCd[0];
                    skillComp.NextAutoUseTime = skillComp.World.CurTime + cd;
                    //释放
                    SkillUtils.NoCheckAttackSkill(list,skillComp.Entity,skillComp.SingSkillId);
                    skillComp.SingSkillId = 0;
                    skillComp.SingEndTime = 0;
                    if (m_world.IsClient)
                        GameEvent.BattleContainer.TriggerEvent(BattleEventType.SingSkillProgress,0f);
                } 
            } 
        }

        // /// <summary>
        // /// 检测技能冷却时间
        // /// </summary> 
        // private void CheckSkillTime(SkillComponent skillComp)
        // {
        //     //计算技能的时间
        //     JLong curTime = skillComp.Entity.World.CurTime;
        //     List<int> skillIds = skillComp.MainSkills.Keys;
        //     for(int s=0;s<skillIds.Count;s++)
        //     {
        //         JInt skillId = skillIds[s];
        //         SkillData mainSkill = SkillUtils.GetMainSkillData(skillComp,skillId);
        //         //技能没有冷却
        //         if(curTime < mainSkill.SkillUseCD)
        //             continue;
        //         if(mainSkill.NowNum < mainSkill.MaxUseNum)
        //         {
        //             mainSkill.NowNum += 1;
        //             //重新计算时间
        //             if(mainSkill.NowNum < mainSkill.MaxUseNum)
        //                 mainSkill.SkillUseCD = SkillUtils.GetMainSkillUseCD(mainSkill,skillComp);
        //             SkillUtils.SetMainSkillData(skillComp,skillId,ref mainSkill);
        //         }
        //     }
        // } 
    }
}
