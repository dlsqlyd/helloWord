using System;
using System.Collections.Generic;
using UnityEngine;
using Slot.Game;
using Slot.Config;
using SP.Framework;
using SP.Base;

namespace BGame.Battle.Client
{
    public class CommandManager
    {
        static CommandManager ins;
        public static CommandManager Instance
        {
            get
            {
                if (ins == null) ins = new CommandManager();
                return ins;
            }
        }
     
        private CommandManager()
        { 
        }

        public void DispatchCommand(EntityBase commandEntity, CommandData commandData)
        {
            // BattleLog.Log("DispatchCommand + CommandType =" + (int)commandData.CommandType );
            switch (commandData.CommandType)
            {
                case COMMAND_TYPE.SKILL_ATTACK: 
                    {
                        //要封装战斗类， 统一调用类的攻击函数
                        AttactCommand attactCommand = commandData as AttactCommand;
                        SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(attactCommand.SkillId);
                        PrefabComponent prefabComp = commandEntity.PrefabComponent; 
                        //只在编辑器使用
                        #if UNITY_EDITOR
                        // BattleLog.LogColor(Color.blue,$"---使用技能:{attactCommand.SkillId}");
                        CampComponent campComp = commandEntity.CampComponent;
                        // BattleLog.LogColor(Color.blue,$"---怪物ID:{campComp.CfgId},{campComp.Entity.name}");
                        #endif
                        //
                        SkillComponent skillComp = commandEntity.SkillComponent;
                        int frame = commandEntity.World.CurTime + commandEntity.ID + attactCommand.SkillId;
                        if (skillCfg.ActTrigger != null)
                        {
                            prefabComp.BattleObj?.Attack(skillCfg.ActTrigger[0]); 
                        }
                        else
                            prefabComp.BattleObj?.Attack("attack"); 
                        if (skillCfg.Sound != null)
                        {
                            BattleDataManager.Instance.PlaySKillSound(skillCfg.Sound); 
                        }
                        if(skillCfg.FxSelf != null)
                        {
                            //播放技能效果
                            // RETime.Instance.CreateSchedule(()=>
                            // {
                            int index = 0;
                            prefabComp.BattleObj?.PlaySimpleEffect(skillCfg.FxSelf[index].FxName,6,bindPos:skillCfg.FxSelf[index].Bind);
                            // },1f/60f * 4f); 
                        }
                        else
                        {
                            //播放自身的特效
                            CampComponent skillCampCom = commandEntity.CampComponent;
                            //RETime.Instance.CreateSchedule(()=>
                            //{
                            //默认1.8秒之后销毁
                            float atkDealy = 1.8f;
                            switch(skillCampCom.ObjectType)
                            {
                                case OBJECT_TYPE.Hero:
                                    string fxAttack;
                                    HeroCfg hero = ConfigCenter.HeroCfgColl.GetDataById(skillCampCom.CfgId);
                                    if (hero != null)
                                    {
                                        fxAttack = hero.FxAttack;
                                    }
                                    else
                                    {
                                        MonsterCfg monster = ConfigCenter.MonsterCfgColl.GetDataById(skillCampCom.CfgId);
                                        fxAttack = monster.FxAttack;
                                    }
                                    // prefabComp.BattleObj?.PlaySimpleEffect(fxAttack, atkDealy);
                                    break;
                                case OBJECT_TYPE.Monster:
                                    {
                                        MonsterCfg monster = ConfigCenter.MonsterCfgColl.GetDataById(skillCampCom.CfgId);
                                        // prefabComp.BattleObj?.PlaySimpleEffect(monster.FxAttack, atkDealy);
                                    }
                                    break;
                                case OBJECT_TYPE.Partner:
                                    {
                                        PartnerCfg partner = ConfigCenter.PartnerCfgColl.GetDataById(skillCampCom.CfgId);
                                        // prefabComp.BattleObj?.PlaySimpleEffect(partner.FxAttack, atkDealy);
                                    }
                                    break;
                            } 
                            //},0.25f); 
                        }

                        SkillEffectCfg effectCfg = BattleCfgManager.SkillEffectColl.GetDataById(skillCfg.SkillToEffect);
                        if (effectCfg != null && effectCfg.TargetType == (int)SelectTargetType.WallRange &&
                            effectCfg.TargetTypeParam != null && effectCfg.TargetTypeParam.Count > 0 &&
                            !string.IsNullOrEmpty(effectCfg.FxSpecial) &&
                            BattleGridUtils.TryGetBottomRangeBounds(effectCfg.TargetTypeParam[0], out var minX,
                                out var minY, out var maxX, out var maxY))
                        {
                            Vector3 effectPos = new Vector3(((minX + maxX) / 2f).AsFloat(),
                                ((minY + maxY) / 2f).AsFloat(),
                                BattleObjectLayer.LayerTrap - BattleObjectLayer.LayerMax);
                            ViewBornManager.Instance.CreateSpecialEffect(effectCfg.FxSpecial, effectPos);
                        }
                    }
                    break;
                case COMMAND_TYPE.SKILL_SING:
                    {
                        AttackSingCommand singCommand = commandData as AttackSingCommand;
                        PrefabComponent prefabComp = commandEntity.PrefabComponent;
                        if (prefabComp.BattleObj != null)
                        {
                            if(singCommand.IsBreak)
                                prefabComp.BattleObj?.SkillBreak();
                            else
                                prefabComp.BattleObj?.SkillSing();
                        } 
                    }
                    break;
                case COMMAND_TYPE.HURT:
                    PrefabComponent prefabComponentB = commandEntity.PrefabComponent;
                    HurtCommand hurtCommand = commandData as HurtCommand;
                    if (prefabComponentB.BattleObj != null)
                    {
                        if (hurtCommand.HurtType == HURT_TYPE.ABSORB || hurtCommand.HurtType == HURT_TYPE.PARRY || hurtCommand.HurtType == HURT_TYPE.BRKL)
                        {
                            GameEvent.BattleContainer.TriggerEvent(BattleEventType.DamageHurt, commandEntity.ID,
                                (long)hurtCommand.Hp, hurtCommand.HurtType, 0);
                            break;
                        }

                        string effectName = "";
                        string bindPos = "mid";
                        bool isNearAttack = false;
                        EntityBase atkEntity = BattleDataManager.Instance.GetEntity(BattleDataManager.Instance.GetWorld(), hurtCommand.AttackEntityId);
                        if(hurtCommand.SkillId != 0)
                        {
                            SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataById(hurtCommand.SkillId);
                            bool isSpecialBuff = false;
                            if (hurtCommand.BuffId != 0)
                            {
                                SkillStatusCfg buffCfg = ConfigCenter.SkillStatusCfgColl.GetDataById(hurtCommand.BuffId);
                                isSpecialBuff = BattleCalcUtils.IsDotHurt(buffCfg.SpecialTag) || buffCfg.EffectTrigger == (int)BUFF_TRIGGER_TYPE.Cycle;
                            }
                            if(skillCfg != null)
                            {
                                isNearAttack = skillCfg.AtkType == (int)ATTACK_TYPE.Near;
                                SkillEffectCfg effectCfg =
                                    ConfigCenter.SkillEffectCfgColl.GetDataById(skillCfg.SkillToEffect);
                                if (effectCfg != null && effectCfg.FxTarget != null)
                                {
                                    effectName = effectCfg.FxTarget[0].FxName;
                                    bindPos = effectCfg.FxTarget[0].Bind;
                                }
                            }
                            if (isSpecialBuff)
                                effectName = "";
                        } 
                        // 近战命中才把挂点按攻击者所在棋盘列分段 远程投射物仍用中心挂点
                        if (isNearAttack && BattleUtils.IsBuilding(commandEntity.CampComponent) &&
                            atkEntity?.MoveComponent != null)
                        {
                            bindPos = prefabComponentB.BattleObj.GetSegmentBindName(bindPos,
                                BattleGridUtils.GetColumnByWorldX(atkEntity.MoveComponent.PosX));
                        }
                        prefabComponentB.BattleObj?.Hurt(effectName,0.5f,bindPos);
                        // 按实际扣血播放 避免受击动画被攻击状态拦截时漏掉音效
                        var hurtSoundManager = ManagerCenter.SoundMgr;
                        if (hurtCommand.Hp < 0 && commandEntity.CampComponent != null &&
                            BattleUtils.IsMonster(commandEntity.CampComponent) &&
                            hurtSoundManager != null && !hurtSoundManager.BattleEffectStop)
                        {
                            hurtSoundManager.PlayEffect(SoundEffectConst.SimpleHurt);
                        }
                      
                    } 
                    GameEvent.BattleContainer.TriggerEvent(BattleEventType.DamageHurt, commandEntity.ID, (long)hurtCommand.Hp, hurtCommand.HurtType, (int)hurtCommand.ExtraNum);
                    break;
                case COMMAND_TYPE.SPECIAL_TAG:
                    prefabComponentB = commandEntity.PrefabComponent;
                    if (prefabComponentB.BattleObj != null)
                    {
                        SpecialTagCommand tagCommand = commandData as SpecialTagCommand;
                        prefabComponentB.BattleObj.SetStatusColor(tagCommand.StatusFlag);
                        int num = (int) BuffSpecialTag.Dizziness - 1;
                        if ((tagCommand.StatusFlag & 1 << num) > 0)
                            prefabComponentB.BattleObj?.Stun();
                        else
                            prefabComponentB.BattleObj?.ClearStun();
                        //护盾
                        num = (int) BuffSpecialTag.Shield - 1;
                        if ((tagCommand.StatusFlag & 1 << num) > 0)
                            prefabComponentB.BattleObj?.AddShield();
                        else
                            prefabComponentB.BattleObj?.RemoveShield();
                        //麻痹
                        num = (int) BuffSpecialTag.Paralysis - 1;
                        if ((tagCommand.StatusFlag & 1 << num) > 0)
                            prefabComponentB.BattleObj?.AddParalysis();
                        else
                            prefabComponentB.BattleObj?.RemoveParalysis();
                        //吸收护盾
                        // num = (int) BuffSpecialTag.SuckShield - 1;
                        // if ((tagCommand.StatusFlag & 1 << num) > 0)
                        //     prefabComponentB.BattleObj?.AddSuckShield();
                        // else
                        //     prefabComponentB.BattleObj?.RemoveSuckShield();
                    }
                    break;
                case COMMAND_TYPE.HEAL:
                    HealCommand healCommand = commandData as HealCommand;
                    GameEvent.BattleContainer.TriggerEvent(BattleEventType.HealHp, commandEntity.ID, (long)healCommand.AddHp);
                    BattleController.Instance.AddstatisticsHealData(commandEntity,healCommand.AddHp);
                    break;
                case COMMAND_TYPE.PLAY_EFFECT:
                    PlayEffect(commandEntity, commandData as PlayEffectCommand);
                    break;
                default:
                    break;
            }
        }

        private void PlayEffect(EntityBase commandEntity, PlayEffectCommand playEffectCommand)
        {
            if (commandEntity == null || playEffectCommand == null ||
                string.IsNullOrEmpty(playEffectCommand.EffectName))
                return;
            if (commandEntity.World?.Sim?.battleTime == null)
                return;

            string effectName = playEffectCommand.EffectName;
            string bindPosition = string.IsNullOrEmpty(playEffectCommand.BindPosition) ? "mid" : playEffectCommand.BindPosition;
            int targetEntityId = playEffectCommand.TargetEntityId;
            float delay = Math.Max(playEffectCommand.DelayMilliseconds, 0) / 1000f;
            float duration = Math.Max(playEffectCommand.DurationMilliseconds, 0) / 1000f;
            var world = commandEntity.World;
            EntityBase expectedEntity = commandEntity;
            world.Sim.battleTime.CreateSchedule(() =>
            {
                if (!world.TryGetEntity(targetEntityId, out EntityBase targetEntity) ||
                    !ReferenceEquals(targetEntity, expectedEntity))
                    return;
                PrefabComponent targetPrefabComponent = targetEntity.PrefabComponent;
                BattleViewObject battleObject = targetPrefabComponent?.BattleObj;
                if (battleObject == null)
                    return;
                battleObject.PlaySimpleEffect(effectName, duration, bindPosition);
            }, delay);
        }
    }
}
