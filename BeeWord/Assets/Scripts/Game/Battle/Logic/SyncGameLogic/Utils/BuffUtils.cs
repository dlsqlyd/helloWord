using System.Collections.Generic;
using System;
using BGame.Battle.TrueSync;
using Slot.Config;
using Slot.Game;
using Slot.Data;
using BGame.Battle.Client;
using SP.Base;

namespace BGame.Battle
{
    public static class BuffUtils
    {
        //检查实例身上是否有同一个的同一个的触发器 触发的bufs   
        public static void Clear()
        {
        }
       
        public static bool IsHaveSameListenerId(EntityBase entity, JInt listenerId) 
        { 
            BuffComponent buffComponent = entity.BuffComponent;
            JInt count = buffComponent.BuffDatas.Count;
            for (int i = 0; i < count; i++)
            {
                JInt buffId = buffComponent.BuffDatas.Keys[i]; 
                List<BuffData> buffDatas = buffComponent.BuffDatas[buffId];
                foreach(BuffData buffData in buffDatas)
                {
                    if (buffData.UseListenerId == listenerId)
                        return true;
                } 
            }
            return false;
        }

        //检查触发碰撞类buf
        public static void TriggerBuf(BuffData buffData, WorldBase world, EntityBase entityB,EntityBase triggerEntity) 
        { 
            if (!TryBeginBufTrigger(buffData, world, out SkillStatusCfg statusCfg))
                return;
            if (statusCfg.BuffGroup != 0)
            {
                EntityBase target = entityB ?? triggerEntity;
                if (!BattleUtils.IsLifeBody(target) || !TryApplyBuffGroup(statusCfg, buffData, target))
                    return;
                entityB = target;
            }
            if (entityB != null)
            {
                if (BattleUtils.IsLifeBody(entityB))
                {
                    TriggerBufChild(statusCfg, buffData, entityB);
                    DoBufEffect(statusCfg, buffData, entityB);
                } 
            }
            else
            {
                JInt size = buffData.TargetEntityIds.Count;
                for (int j = 0; j < size; j++)
                {
                    entityB = world.GetEntity(buffData.TargetEntityIds[j]);
                    if (BattleUtils.IsLifeBody(entityB))
                    {
                        TriggerBufChild(statusCfg, buffData, entityB);
                        bool isDead = DoBufEffect(statusCfg, buffData, entityB);
                        if (isDead)
                            break;
                    }
                }
            }
            CompleteBufTrigger(buffData, triggerEntity.World, entityB);
        }

        //统一读取配置并检查触发权重
        private static bool TryBeginBufTrigger(BuffData buffData, WorldBase world, out SkillStatusCfg statusCfg)
        {
            statusCfg = BattleCfgManager.SkillStatusColl.GetDataById(buffData.BuffCfgId);
            if (statusCfg != null)
                return CheckTriggerWeight(buffData, world);

            BattleLog.LogError($"Buff触发配置不存在 buffCfgId:{buffData.BuffCfgId}");
            return false;
        }

        //检查触发权重并统一维护触发次数
        private static bool CheckTriggerWeight(BuffData buffData, WorldBase world)
        {
            if (buffData.Weight == 0)
                return true;

            JInt weight = BattleCalcUtils.GetRandom(world, buffData.BuffAutoId, buffData.BuffCfgId);
            BattleLog.Log($"buff随机权重:{weight},配置权重:{buffData.Weight} 是否执行{(weight > buffData.Weight)}");
            if (weight <= buffData.Weight)
                return true;

            buffData.TriggerNum += 1;
            return false;
        }

        //统一处理Buff触发后的监听和次数累计
        private static void CompleteBufTrigger(BuffData buffData, WorldBase world, EntityBase targetEntity)
        {
            JLong cfgId = buffData.BuffCfgId;
            if (world.TryGetEntity(buffData.UseEntityId, out EntityBase attackEntity))
                ListenerUtils.CheckListener(ListenerType.UseBuffTrigger, attackEntity, targetEntity, ref cfgId);
            buffData.TriggerNum += 1;
        }

        private static bool IsNormalBuff(SkillStatusCfg statusCfg)
        {
            if (statusCfg.SpecialTag == null || statusCfg.SpecialTag.Count == 0)
                return true;
            foreach (var tag in statusCfg.SpecialTag)
            {
                BuffSpecialTag stag = (BuffSpecialTag)tag;
                if (stag == BuffSpecialTag.Poisoning || stag == BuffSpecialTag.Firing || stag == BuffSpecialTag.Bleed)
                    return false;
            }
            return true;
        }
        /// <summary>
        /// buff效果
        /// </summary> 
        private static bool DoBufEffect(SkillStatusCfg statusCfg, BuffData buffData, EntityBase beAtaEntity) 
        { 
            if (statusCfg.ScreenShake > 0)
            {
                GameEvent.BattleContainer.TriggerEvent<int>(BattleEventType.ShakeScreen, statusCfg.ScreenShake);
            }
            if(statusCfg.Effect == null)
                return false;  
            if(!beAtaEntity.World.TryGetEntity(buffData.UseEntityId,out var attackEntity))
                return false;
            //     return false;
            //记录上一次伤害
            JLong hurt = 0;
            JInt size = statusCfg.Effect.Count;
            for (int j = 0; j < size; j++)
            {
                // 描述：skillparam表id字段注解
                JInt Effect = statusCfg.Effect[j];
                List<int> EffectParam = statusCfg.EffectParam[j];
                switch (Effect)
                {
                    case 1://伤害 
                        //攻击者被眩晕之后什么都不能触发
                        StatusComponent statusComp = attackEntity.StatusComponent;
                        if (statusComp.GetStatus(BuffSpecialTag.Dizziness) || statusComp.GetStatus(BuffSpecialTag.Paralysis))
                            break;
                        JInt skillId = buffData.SkillId;
                        if (BattleUtils.IsNormalSkill(attackEntity, skillId))
                        {
                            AttackComponent attackComponent = attackEntity.AttackComponent;
                            if (attackComponent != null)
                                attackComponent.AtkTargetId = beAtaEntity.ID;
                            ListenerUtils.CheckListener(ListenerType.UseNormalAttack, attackEntity, beAtaEntity);
                        }
                        if (!IsInNoHurtStatus(beAtaEntity))
                        {
                            if (CheckMiss(attackEntity, beAtaEntity, skillId, buffData.BuffCfgId))
                            {
                                hurt = 0;
                                break;
                            }
                            HURT_TYPE hurtType = HURT_TYPE.NORMAL;
                            JLong appendHurt = 0;
                            hurt = DoAttackEffect(EffectParam, statusCfg, buffData, beAtaEntity, ref hurtType,ref appendHurt);
                            hurt = ExtraAttackHurt(attackEntity,beAtaEntity,hurt,statusCfg,buffData, ref hurtType,out bool isBreak);
                            if(isBreak)
                                break;
                            hurt = hurt * buffData.DamagePerMille / 1000;
                            SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillId);
                            if (attackEntity.SkillComponent != null && attackEntity.SkillComponent.MainSkills.ContainsKey(skillId) 
                                                                    && attackEntity.SkillComponent.MainSkills[skillId].IsNormal)
                            {
                                bool isInStatus = attackEntity.StatusComponent.GetStatus(BuffSpecialTag.NormalAtkStreng);
                                if (isInStatus)
                                {
                                    SkillStatusCfg statusCfg2 = BuffUtils.GetStatusFromSpecialTag(attackEntity, BuffSpecialTag.NormalAtkStreng);
                                    if (statusCfg2 != null)
                                    {
                                        hurt = hurt + (long)(hurt * statusCfg2.StatusDmg[0] / 1000f);
                                    }
                                }
                            }
                            HurtBlood(ref hurt,appendHurt, attackEntity, beAtaEntity, hurtType, skillId,buffData.BuffCfgId);
                            SuckBlood(ref hurt, attackEntity, beAtaEntity,skillId);
                            ReboundHurt(ref hurt, attackEntity, beAtaEntity);
                            //todo 如果没有special 认为是普通攻击 要做闪白 受击 顿帧
                            if (IsNormalBuff(statusCfg) && BattleUtils.IsHero(attackEntity.CampComponent))
                            {
                                if (beAtaEntity.PrefabComponent != null)
                                {
                                    BattleViewObject obj = beAtaEntity.PrefabComponent.BattleObj;
                                    if (!GameUtils.IsNull(obj))
                                        obj.HurtByAttacked();
                                }
                                if (BattleUtils.IsMonster(beAtaEntity.CampComponent))
                                {
                                    // if (skillCfg != null && skillCfg.HitStun > 0)
                                    // {
                                    //     float newSpeed = BattleCalcUtils.GetAtkSpeed(attackEntity.AttrComponent);
                                    //     float scale = newSpeed / attackEntity.SkillComponent.InitAtkSpeed;
                                    //     beAtaEntity.SkillComponent.StiffnessTime =
                                    //         skillCfg.HitStun / scale + beAtaEntity.World.CurTime;
                                    //     BattleLog.Log("time:"+ beAtaEntity.World.CurTime +  "++StiffnessTime time = " +  beAtaEntity.SkillComponent.StiffnessTime + 
                                    //                   "entityId = " + beAtaEntity.ID + " scale:" + scale + " HitStun:" + skillCfg.HitStun + " newSpeed:" + newSpeed + " InitAtkSpeed:" +  attackEntity.SkillComponent.InitAtkSpeed);
                                    //
                                    // }
                                    // if (beAtaEntity.World.Sim.SimBattleMode != BattleMode.PilingBattle)
                                    // {
                                    //     BattleUtils.CreateRepelComponent(beAtaEntity, 0, 40, -4);
                                    // }
                                }
                            }

                            // if (BattleUtils.IsHero( beAtaEntity.CampComponent) && beAtaEntity.World.Sim.SimBattleMode != BattleMode.ArenaSingle)
                            // {
                            //     BattleUtils.CreateInvincibleComponent(beAtaEntity);
                            // }
                        }
                        break;
                    case 2://技能回血
                        JLong addHp = AttrHPRecover(EffectParam, buffData, beAtaEntity);
                        AddHP(addHp,beAtaEntity);
                        break;
                    case 3://添加状态
                        AddSpecialBuff(EffectParam[0],buffData.SkillId, beAtaEntity);
                        break;
                    case 4://触发挂载器 
                        // List<int> trigger = statusCfg.Trigger;
                        JInt len = EffectParam.Count;
                        for (int k = 0; k < len; k++)
                        {
                            bool isTrigger = false; 
                            // if(trigger != null && EffectParam.Count == trigger.Count)
                            //     isTrigger = trigger[k] == 1;
                            ListenerUtils.AddListener(buffData.BuffAutoId,buffData.BuffCfgId ,EffectParam[k], beAtaEntity,isTrigger);
                        }
                        break;
                    case 5://召唤
                        CampComponent campComp = attackEntity.CampComponent;
                        MoveComponent moveComp = attackEntity.MoveComponent;
                        if ( attackEntity.MonsterComponent != null)
                        {
                            MonsterComponent monsterComp = attackEntity.MonsterComponent;
                            BornManager.Instance.CreateMonster(attackEntity.World as EntityWorld, campComp.CampType, EffectParam[0], moveComp.PosX, moveComp.PosY, monsterComp.LevelId);
                        }
                        break;
                    case 6://驱散状态
                        _RemoveSpecialBuff(EffectParam, beAtaEntity);
                        break;
                    case 7://设置某个技能的CD 
                        SetSkillCD(EffectParam,attackEntity,buffData.SkillId);
                        break;
                    case 8://放置陷阱
                        PlaceTrapAtPosition(EffectParam[0], attackEntity, beAtaEntity.MoveComponent.PosX, beAtaEntity.MoveComponent.PosY, buffData.SkillId);
                        break;
                    case 9://回复上一次的伤害血量百分比
                        float hpValPer = EffectParam[0]/1000f;
                        JLong addHP = (long)(hurt * hpValPer);
                        AddHP(addHP,attackEntity);
                        break;
                    case 10://重置某个技能一次，
                        {
                            // JInt skillGroup = EffectParam[0]; 
                            // JInt skilCount = EffectParam[1]; 
                            // SkillUtils.SetMainSKillNum(skillGroup,attackEntity,skilCount);
                        }
                        break;
                    case 11://击退
                        {
                            JInt repelGridPermille = EffectParam[0];
                            JInt repelSpd = 10;
                            FP repelDistance = BattleUtils.GridToWorld(repelGridPermille);
                            FP actualRepelSpd = BattleConst.SPRINT * repelSpd * 2;
                            JInt repelTime = (repelDistance * 1000f / actualRepelSpd).AsInt();
                            BattleUtils.CreateRepelComponent(beAtaEntity,0,repelTime,direc:(-1*repelSpd));
                        }
                        break;
                    case 12://基础血量回复 恢复百分比
                        JLong maxHP1 = BattleCalcUtils.GetAllAttrVal(beAtaEntity,AttributeType.Hp);
                        JLong addHP1 = (long)(maxHP1 * (EffectParam[0]/1000f));
                        AddHP(addHP1,  beAtaEntity);
                        break;
                    case 13://添加能量
                        break;
                    case 14://基础能量回复 
                        break;
                    case 15://设置下次攻击不使用能量
                        SetSkillNoPower(EffectParam[0],beAtaEntity);
                        break;
                    case 16://添加护盾
                        AddShield(EffectParam,beAtaEntity, buffData);
                        break;
                    case 17://直接扣除生命百分比
                        JLong maxHP = BattleCalcUtils.GetAllAttrVal(beAtaEntity,AttributeType.Hp);
                        JLong loseHP = (long)(maxHP * (EffectParam[0]/1000f));
                        AddHP(-loseHP,beAtaEntity);
                        break;
                    case 18://复制buff到目标
                        {
                            JInt newBuffId = EffectParam[0];
                            AddBuffToTarget(newBuffId,buffData.SkillId,attackEntity,beAtaEntity);
                        }
                        break;
                    case 19://冲刺并释放技能
                        {
                            JInt buffId = EffectParam[0];
                            JInt repelTime = EffectParam[1];
                            BattleUtils.CreateSprints(attackEntity,beAtaEntity,buffId,buffData.SkillId,repelTime);
                        }
                        break;
                    case 20://添加钩锁技能
                        {
                            JInt buffId = EffectParam[0];
                            JInt pullTime = EffectParam[1];
                            BattleUtils.CreatePull(attackEntity,beAtaEntity,buffId,buffData.SkillId,pullTime);
                        }
                        break;
                    case 21://添加吸收伤害的护盾（弃用）
                        break;
                    case 22://添加磁吸buff（注意磁吸只考虑了左右）
                        break;
                    case 23://专武扩展
                        JInt skillWeaponId = EffectParam[0];
                        SkillWeaponCfg skillWeaponCfg = BattleCfgManager.SkillWeaponColl.GetDataById(skillWeaponId);
                        SkillGrowCfg skillGrowCfg = BattleCfgManager.SkillGrowColl.GetDataById(skillWeaponCfg.SkillId);
                        SkillComponent skillComp = beAtaEntity.SkillComponent;
                        if (!skillComp.SkillWeaponMap.ContainsKey((skillGrowCfg.Skill1)))
                            skillComp.SkillWeaponMap.Add(skillGrowCfg.Skill1, new List<int>());
                        skillComp.SkillWeaponMap[skillGrowCfg.Skill1].Add(skillWeaponCfg.Id);
                        
                        break;
                    case 24://添加全局buff
                        break;
                    case 25://怪物分身
                        if (attackEntity.MonsterComponent != null && EffectParam.Count > 0)
                        {
                            CreateMonsterClone(attackEntity, EffectParam);
                            BattleUtils.AddVanishComponent(attackEntity);
                        }
                        break;
                    case 26://背刺  （隐身/2秒后出现在敌人背后并朝向敌人）
                        BattleUtils.AddVanishComponent(attackEntity, 0.5f, 2.0f);
                        attackEntity.World.Sim.battleTime.CreateSchedule(() =>
                        {
                            BattleUtils.JumpBack(attackEntity);
                        }, 2f);
                        break;
                    case 27://在cd过程中的技能 cd减少
                        foreach (var key in attackEntity.SkillComponent.MainSkills.Keys)
                        {
                            SkillData skillData = attackEntity.SkillComponent.MainSkills[key];
                            skillData.SkillUseCD -= EffectParam[0];
                        }
                        break;
                    case 10001://技能组ID映射改变
                    {
                        ChangeSkillGroupMap(EffectParam, buffData.SkillId, beAtaEntity);
                        break;
                    }
                    case 10003://普通连击（普通攻击连击率+上限）
                        if (EffectParam != null && EffectParam.Count >= 2 && BattleUtils.TryGetOrCreateNormalStrikeComponents(beAtaEntity, out NormalStrikeComponent normalStrikeComp))
                        {
                            normalStrikeComp.Probability = EffectParam[0];
                            normalStrikeComp.MaxCount = EffectParam[1];
                            normalStrikeComp.Count = 0;
                        }
                        break;
                    default:
                        break;
                }                
            }
            return true;
        }

        //在指定坐标放置配置的陷阱
        private static void PlaceTrapAtPosition(int trapId, EntityBase attackEntity, FP posX, FP posY, JInt skillId)
        {
            BornManager.Instance.CreateTrap(attackEntity.World as EntityWorld, attackEntity.CampComponent.CampType,
                trapId, posX, posY, attackEntity.World.CurTime, attackEntity.ID, attackEntity.ID, skillId);
        }

        //在指定坐标触发Buff中的位置型效果
        public static void TriggerBufAtPoint(BuffData buffData, WorldBase world, FP posX, FP posY)
        {
            if (!TryBeginBufTrigger(buffData, world, out SkillStatusCfg statusCfg))
                return;

            DoBufEffectAtPoint(statusCfg, buffData, world, posX, posY);
            CompleteBufTrigger(buffData, world, null);
        }

        //执行不依赖目标实体的位置型效果
        private static void DoBufEffectAtPoint(SkillStatusCfg statusCfg, BuffData buffData, WorldBase world,
            FP posX, FP posY)
        {
            if (statusCfg.ScreenShake > 0)
                GameEvent.BattleContainer.TriggerEvent<int>(BattleEventType.ShakeScreen, statusCfg.ScreenShake);

            if (statusCfg.Effect == null)
                return;
            if (!world.TryGetEntity(buffData.UseEntityId, out EntityBase attackEntity))
            {
                BattleLog.LogError($"指定坐标触发Buff时释放者不存在 buffCfgId:{buffData.BuffCfgId} useEntityId:{buffData.UseEntityId}");
                return;
            }

            JInt count = statusCfg.Effect.Count;
            for (int i = 0; i < count; i++)
            {
                if (statusCfg.Effect[i] != 8)//8 放置陷阱 当前唯一的位置型效果
                {
                    BattleLog.LogWarning($"BuffCfg:{buffData.BuffCfgId} 效果{statusCfg.Effect[i]}需要存活目标 指定坐标触发时跳过");
                    continue;
                }
                if (statusCfg.EffectParam == null || i >= statusCfg.EffectParam.Count ||
                    statusCfg.EffectParam[i] == null || statusCfg.EffectParam[i].Count == 0)
                {
                    BattleLog.LogError($"指定坐标触发Buff效果参数为空 buffCfgId:{buffData.BuffCfgId} effectIndex:{i}");
                    continue;
                }
                PlaceTrapAtPosition(statusCfg.EffectParam[i][0], attackEntity, posX, posY, buffData.SkillId);
            }
        }

        /// <summary>
        /// 执行连击判定
        /// </summary>
        /// <param name="attackEntity"></param>
        /// <param name="skillId"></param>
        public static void ExecuteNormalStrike(EntityBase attackEntity, int skillId)
        {
            if (!BattleUtils.CanTriggerNormalStrike(attackEntity, skillId,
                    out NormalStrikeComponent normalStrikeComp))
                return;

            int probabilityRoll = BattleCalcUtils.GetRandom(attackEntity.World, attackEntity.ID + skillId,
                normalStrikeComp.Count + 1);
            if (probabilityRoll >= normalStrikeComp.Probability)
            {
                normalStrikeComp.Count = normalStrikeComp.MaxCount;
                return;
            }

            normalStrikeComp.Count++;
            EntityWorld world = attackEntity.World as EntityWorld;
            if (world == null)
                return;

            int attackEntityId = attackEntity.ID;
            float delayTime = BattleConst.NormalStrikeDelayFrames / (float)BattleConst.USE_FRAME_SPEED;
            world.Sim.battleTime.CreateSchedule(() =>
            {
                if (world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue() ||
                    !world.TryGetEntity(attackEntityId, out EntityBase atkEntity) ||
                    !BattleUtils.TryBeginNormalStrikeFollowup(atkEntity, skillId))
                    return;
                try
                {
                    SkillUtils.NoCheckAttackSkill(world.EntityList, atkEntity, skillId);
                }
                finally
                {
                    BattleUtils.EndNormalStrikeFollowup(atkEntity);
                }
                ExecuteNormalStrike(atkEntity, skillId);
            }, delayTime);
        }

        public static void AddMagnet(EntityBase entity, BulletCfg cfg)
        {
            if (entity.World.Sim.SimBattleMode == BattleMode.PilingBattle)
                return;
            MagnetComponent magnetComp = entity.World.componentPool.GetObject<MagnetComponent>();
            magnetComp.MagnetRadius = entity.CollisionComponent.Radius;
            magnetComp.MagnetForce = cfg.Adsorption / 8f;
            magnetComp.MagnetTime = entity.World.CurTime + 100000;
            magnetComp.MagnetType = MAGENT_TYPE.AllCircle;
            entity.AddComp(magnetComp);
        }

        private static void ChangeSkillGroupMap(List<int> effectParam, int triggerSkillId, EntityBase entity)
        {
            // EffectParam: [旧技能组Id, 新技能组Id]，对应 SkillCfg.Skill 字段。
            if (effectParam == null || effectParam.Count != 2 || entity == null || entity.SkillComponent == null)
                return;

            int oldSkillGroupId = effectParam[0];
            int newSkillGroupId = effectParam[1];
            if (oldSkillGroupId <= 0 || newSkillGroupId <= 0)
                return;

            if (!TryGetSkillReplaceCfg(entity.SkillComponent, triggerSkillId, oldSkillGroupId, newSkillGroupId,
                    out SkillCfg oldSkillCfg, out SkillCfg newSkillCfg))
            {
                BattleLog.LogError("Skill replace cfg is null, triggerSkillId = " + triggerSkillId +
                                   " oldSkillGroupId = " + oldSkillGroupId +
                                   " newSkillGroupId = " + newSkillGroupId);
                return;
            }

            MapList<int, int> skillReplaceMap = entity.SkillComponent.SkillReplaceMap;
            if (skillReplaceMap.ContainsKey(oldSkillCfg.Id))
                skillReplaceMap[oldSkillCfg.Id] = newSkillCfg.Id;
            else
                skillReplaceMap.Add(oldSkillCfg.Id, newSkillCfg.Id);
            
            SkillUtils.RefreshAttackRangeByReplaceMap(entity.SkillComponent);
        }

        private static void RemoveSkillGroupMap(List<int> effectParam, int triggerSkillId, EntityBase entity)
        {
            if (effectParam == null || effectParam.Count != 2 || entity == null || entity.SkillComponent == null)
                return;

            int oldSkillGroupId = effectParam[0];
            int newSkillGroupId = effectParam[1];
            if (!TryGetSkillReplaceCfg(entity.SkillComponent, triggerSkillId, oldSkillGroupId, newSkillGroupId,
                    out SkillCfg oldSkillCfg, out SkillCfg newSkillCfg))
                return;

            MapList<int, int> skillReplaceMap = entity.SkillComponent.SkillReplaceMap;
            if (skillReplaceMap.TryGetValue(oldSkillCfg.Id, out int currentReplaceSkillId) &&
                currentReplaceSkillId == newSkillCfg.Id)
            {
                skillReplaceMap.Remove(oldSkillCfg.Id);
                
                SkillUtils.RefreshAttackRangeByReplaceMap(entity.SkillComponent);
            }
        }

        private static bool TryGetSkillReplaceCfg(SkillComponent skillComponent, int triggerSkillId,
            int oldSkillGroupId, int newSkillGroupId, out SkillCfg oldSkillCfg, out SkillCfg newSkillCfg)
        {
            oldSkillCfg = GetOwnedSkillCfgByGroup(skillComponent, oldSkillGroupId);
            newSkillCfg = null;
            if (oldSkillCfg == null)
                return false;

            SkillCfg triggerSkillCfg = BattleCfgManager.SkillColl.GetDataById(triggerSkillId);
            if (triggerSkillCfg == null)
                return false;

            int triggerSkillLevel = triggerSkillCfg.SkillLevel;
            newSkillCfg = BattleCfgManager.SkillColl.GetDataBySkillSkillLevel(
                newSkillGroupId, triggerSkillLevel);
            return newSkillCfg != null;
        }

        private static SkillCfg GetOwnedSkillCfgByGroup(SkillComponent skillComponent, int skillGroupId)
        {
            SkillCfg result = null;
            FindOwnedSkillCfgByGroup(skillComponent.MainSkills, skillGroupId, ref result);
            FindOwnedSkillCfgByGroup(skillComponent.PassSkills, skillGroupId, ref result);
            return result;
        }

        private static void FindOwnedSkillCfgByGroup(MapList<int, SkillData> skills, int skillGroupId,
            ref SkillCfg result)
        {
            for (int i = 0; i < skills.Keys.Count; i++)
            {
                SkillData skillData = skills[skills.Keys[i]];
                SkillCfg ownedSkillCfg = BattleCfgManager.SkillColl.GetDataById(skillData.SkillId);
                if (ownedSkillCfg == null || ownedSkillCfg.Skill != skillGroupId)
                    continue;

                if (result == null || ownedSkillCfg.SkillLevel > result.SkillLevel ||
                    ownedSkillCfg.SkillLevel == result.SkillLevel && ownedSkillCfg.Id > result.Id)
                {
                    result = ownedSkillCfg;
                }
            }
        }

        //添加护盾
        private static void AddShield(List<int> effectParam,EntityBase entity,BuffData buffData)
        {
            LifeComponent lifeComp = entity.LifeComponent;
            float per = effectParam[1] / 1000f;
            switch(effectParam[0])
            {
                case 1:
                    JLong maxHP = BattleCalcUtils.GetAllAttrVal(entity,AttributeType.Hp);
                    JLong shieldVal = (long)(maxHP * per);
                    lifeComp.LifeShield = GetShield(entity,buffData, shieldVal);
                    break;
                case 2:
                    JLong adDmg = BattleCalcUtils.GetAllAttrVal(entity,AttributeType.AdDmg);
                    shieldVal = (long)(adDmg * per);
                    lifeComp.LifeShield = GetShield(entity,buffData, shieldVal);
                    break;
            }
        }

        //魂装数据护盾增强
        private static JLong GetShield(EntityBase entity,BuffData buffData,long shieldVal)
        {
            return shieldVal;
        }

        //设置技能下次不需要能量
        public static void SetSkillNoPower(int skillId,EntityBase entity)
        {
            SkillComponent skillComp = entity.SkillComponent;
            if(skillComp.MainSkills.TryGetValue(skillId,out var mainSkillData))
            {
                SkillUtils.SetMainSkillData(skillComp,skillId,ref mainSkillData);
            }
        }

        public static void ChangeBuffTime(EntityBase entity,int id,int time)
        {
            BuffComponent buffComp = entity.BuffComponent;
            if(buffComp.BuffDatas.TryGetValue(id,out List<BuffData> buffDatas))
            {
                foreach(BuffData buffData in buffDatas)
                    buffData.EndBufTime = buffData.EndBufTime + time;
            }
        }

        //修改当前主动技能CD
        private static void SetSkillCD(List<int> effectParam,EntityBase entity,int useSkillId)
        {
            JInt skillGrouId = effectParam[0];
            JInt skillCD = effectParam[1];
            SkillComponent skillComp = entity.SkillComponent;
            foreach(int cfgId in skillComp.MainSkills.Keys)
            {
                SkillData skillData = skillComp.MainSkills[cfgId];
                SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(cfgId);
                if(skillCfg.Skill == skillGrouId)
                {
                    skillData.SkillUseCD += skillCD;
                    break;
                }
            }
        }

        public static void AddHP(long hp,EntityBase entity)
        {
            var lifeComp = entity.LifeComponent;
            if (lifeComp.LifeHP == lifeComp.LifeMaxHP)
                return;
            lifeComp.LifeHP += hp;
            JLong maxHP = BattleCalcUtils.GetAllAttrVal(entity,AttributeType.Hp);
            if(lifeComp.LifeHP > maxHP)
                lifeComp.LifeHP = maxHP;
            lifeComp.LifeMaxHP = maxHP;
            if(hp > 0)
                CommandUtils.CreateHealCommand(entity.ID,entity,hp);
            //统计回血量
            if (hp > 0 && entity.BattleStatComponent != null)
            {
                entity.BattleStatComponent.TotalHealAmount += hp;
                BattleLog.Log("time =" + entity.World.CurTime + "entity.ID: " + entity.ID + "  addhp:" + hp + " totalHp:" + entity.BattleStatComponent.TotalHealAmount);
            }

            ListenerUtils.CheckListener(ListenerType.HPLowAddAttr,entity,null);
            ListenerUtils.CheckListener(ListenerType.HPHeight, entity, null);
        }

        //是否是无敌或者眩晕状态
        private static bool IsInNoHurtStatus(EntityBase beAtkEntity)
        {
            if(!BattleUtils.IsLifeBody(beAtkEntity))
                return false;
            // 检查无敌组件
            InvincibleComponent invComp = beAtkEntity.InvincibleComponent;
            if (invComp != null && invComp.State == INVINCIBLE_STATE.Active)
                return true;
            StatusComponent statusComp = beAtkEntity.StatusComponent;
            return statusComp.GetStatus(BuffSpecialTag.NoHurt);
        }

        private static bool CheckMiss(EntityBase attackEntity, EntityBase beAttackedEntity, int skillId, int buffId)
        {

            //被攻击者要有闪避率才进行计算
            if (BattleCalcUtils.GetAllAttrVal(beAttackedEntity, AttributeType.Miss) <= 0)
                return false;
            JInt weight = BattleCalcUtils.GetRandom(attackEntity.World, buffId + beAttackedEntity.ID);
            JLong hitValue = BattleCalcUtils.GetHitValue(attackEntity, beAttackedEntity);
            if (weight <= hitValue)
                return false;

            if (attackEntity.World.IsClient)
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.DamageMiss, beAttackedEntity.ID);
            CommandUtils.CreateHurtCommand(attackEntity.ID, beAttackedEntity, HURT_TYPE.MISS, 0, skillId, buffId);
            return true;
        }

        //伤害扣血
        public static void HurtBlood(ref JLong hurtNum,long appendHurt, EntityBase attackEntity, EntityBase beAttackedEntity, HURT_TYPE hurtType,int skillId,int buffId, bool isCheckSlefLis = true)
        {
            if(!BattleUtils.IsLifeBody(beAttackedEntity))
                return; 
            bool isBleed = beAttackedEntity.StatusComponent.GetStatus(BuffSpecialTag.Bleed);
            bool isBleedStreng = attackEntity.StatusComponent.GetStatus(BuffSpecialTag.BleedStreng);
            if (isBleed && isBleedStreng && isCheckSlefLis)
            {
                SkillStatusCfg statusCfg2 = BuffUtils.GetStatusFromSpecialTag(attackEntity, BuffSpecialTag.BleedStreng);
                if (statusCfg2 != null)
                {
                    long adDmg = BattleCalcUtils.GetAllAttrVal(attackEntity, AttributeType.AdDmg);
                    JLong newHurt = (long)(adDmg * statusCfg2.StatusDmg[0] / 1000f);
                    HurtBlood(ref newHurt, 0, attackEntity, beAttackedEntity, HURT_TYPE.NORMAL,0,statusCfg2.Id,false);

                }
            }
            // bool isBeheaded = attackEntity.StatusComponent.GetStatus(BuffSpecialTag.Beheaded);
            // if (isBeheaded)
            // {
            //     SkillStatusCfg statusCfg2 = BuffUtils.GetStatusFromSpecialTag(attackEntity, BuffSpecialTag.Beheaded);
            //     if (statusCfg2 != null)
            //     {
            //         long total = BattleCalcUtils.GetAllAttrVal(beAttackedEntity, AttributeType.Hp);
            //         float percent = beAttackedEntity.LifeComponent.LifeHP * 1.0f / total;
            //         if (percent * 1000 > statusCfg2.StatusDmg[0])
            //             hurtNum += (long)(hurtNum * statusCfg2.StatusDmg[1] / 1000f);
            //     }
            // }
            // bool isDizzDmg = attackEntity.StatusComponent.GetStatus(BuffSpecialTag.DizzDmg);
            // bool inInDizz = beAttackedEntity.StatusComponent.GetStatus(BuffSpecialTag.Dizziness);
            // if (isDizzDmg && inInDizz)
            // {
            //     SkillStatusCfg statusCfg2 = BuffUtils.GetStatusFromSpecialTag(attackEntity, BuffSpecialTag.DizzDmg);
            //     if (statusCfg2 != null)
            //     {
            //         long total = BattleCalcUtils.GetAllAttrVal(attackEntity, AttributeType.Hp);
            //         hurtNum += (long)(hurtNum * statusCfg2.StatusDmg[0] / 1000f);
            //     }
            // }
            // bool isFaction = attackEntity.StatusComponent.GetStatus(BuffSpecialTag.SkillFaction);
            // SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillId);
            // if (isFaction && skillCfg != null)
            // {
            //     SkillStatusCfg statusCfg2 = BuffUtils.GetStatusFromSpecialTag(attackEntity, BuffSpecialTag.SkillFaction);
            //     if (statusCfg2 != null && statusCfg2.StatusDmg[0] == skillCfg.SkillGroup)
            //     {
            //         long adDmg = BattleCalcUtils.GetAllAttrVal(attackEntity, AttributeType.AdDmg);
            //         hurtNum += (long)(adDmg * statusCfg2.StatusDmg[1] / 1000f);
            //     }
            // }
            bool isDmgDec = beAttackedEntity.StatusComponent.GetStatus(BuffSpecialTag.DmgDec);
            if (isDmgDec)
            {
                SkillStatusCfg statusCfg3 = BattleCfgManager.SkillStatusColl.GetDataById(buffId);
                if (statusCfg3 != null && statusCfg3.SpecialTag != null)
                {
                    BuffSpecialTag specialTag = (BuffSpecialTag)statusCfg3.SpecialTag[0];
                    if (specialTag == BuffSpecialTag.Poisoning || specialTag == BuffSpecialTag.Firing ||
                        specialTag == BuffSpecialTag.Bleed)
                    {
                        SkillStatusCfg statusCfg2 =
                            BuffUtils.GetStatusFromSpecialTag(beAttackedEntity, BuffSpecialTag.DmgDec);
                        if (statusCfg2 != null)
                        {
                            hurtNum -= (long)(hurtNum * statusCfg2.StatusDmg[0] / 1000f);
                        }
                    }
                }
            }
            bool isDmgadd = beAttackedEntity.StatusComponent.GetStatus(BuffSpecialTag.DmgAdd);
            if (isDmgadd)
            {
                SkillStatusCfg statusCfg3 = BattleCfgManager.SkillStatusColl.GetDataById(buffId);
                if (statusCfg3 != null && statusCfg3.SpecialTag != null)
                {
                    BuffSpecialTag specialTag = (BuffSpecialTag)statusCfg3.SpecialTag[0];
                    if (specialTag == BuffSpecialTag.Poisoning || specialTag == BuffSpecialTag.Firing ||
                        specialTag == BuffSpecialTag.Bleed)
                    {
                        SkillStatusCfg statusCfg2 =
                            BuffUtils.GetStatusFromSpecialTag(beAttackedEntity, BuffSpecialTag.DmgAdd);
                        if (statusCfg2 != null)
                        {
                            hurtNum += (long)(hurtNum * statusCfg2.StatusDmg[0] / 1000f);
                        }
                    }
                }
            }
            LifeComponent lifeComp = beAttackedEntity.LifeComponent;
            if (hurtNum >= lifeComp.LifeHP)
            {
                if (ListenerUtils.CheckListener(ListenerType.DeathBlow, lifeComp.Entity, attackEntity))
                { 
                    BattleLog.LogError("触发致命一击无敌效果");
                    return;
                }
            }
            if (attackEntity.World.Sim.SimBattleMode == BattleMode.BattleTest || attackEntity.World.Sim.SimBattleMode == BattleMode.PilingBattle)
                hurtNum = 2;
            //记录当前攻击的是谁
            MoveComponent moveComp = attackEntity.MoveComponent;
            //改变朝向
            // TrackComponent trackComponent = attackEntity.TrackComponent;
            // if (trackComponent != null && trackComponent.BeginTime > 0)
            // {}
            // else
            // {
            //     float speed = BattleCalcUtils.GetMoveSpeed(attackEntity.AttrComponent);
            //     if (beAttackedEntity.MoveComponent.PosX > attackEntity.MoveComponent.PosX)
            //     {
            //         moveComp.DirX = speed;
            //         moveComp.LookDir = LOOK_DIR.LookRight;
            //     }
            //     else
            //     {
            //         moveComp.DirX = -speed;
            //         moveComp.LookDir = LOOK_DIR.LookLeft;
            //     }
            // }
            AttackComponent attackComp = attackEntity.AttackComponent;
            if (attackComp != null)
                attackComp.AtkTargetId = beAttackedEntity.ID;
            lifeComp.LastAttackId = attackEntity.ID;
            //伤害之前的触发器
            JLong tempBuffId = buffId;
            ListenerUtils.CheckListener(ListenerType.HPUnderHurtReduce,beAttackedEntity, attackEntity, ref hurtNum);
            ListenerUtils.CheckListener(ListenerType.HPHeightHurt,attackEntity,beAttackedEntity , ref hurtNum);
            ListenerUtils.CheckListener(ListenerType.LowHeightHurt,attackEntity,beAttackedEntity, ref hurtNum);
            ListenerUtils.CheckListener(ListenerType.UseBuffExtraHurt,attackEntity, beAttackedEntity ,ref tempBuffId,ref hurtNum);
            ListenerUtils.CheckListener(ListenerType.AttackBleedChangeHurt, attackEntity, beAttackedEntity, ref hurtNum);
            //------------------------>
            //先扣除护盾
            bool isUseShield = HurtShield(attackEntity , beAttackedEntity, lifeComp,hurtNum, skillId, buffId);
            if (!isUseShield)
                CommandUtils.CreateHurtCommand(attackEntity.ID, beAttackedEntity, hurtType , hurtNum * -1,skillId,buffId, (int)appendHurt);
            //统计伤害
            if(hurtNum > 0)
            {
                if(attackEntity.BattleStatComponent != null)
                    attackEntity.BattleStatComponent.TotalDamageDealt += hurtNum;
                if(beAttackedEntity.BattleStatComponent != null)
                    beAttackedEntity.BattleStatComponent.TotalDamageReceived += hurtNum;
            }
            //------------------------> 
            ListenerUtils.CheckListener(ListenerType.HPUnder,beAttackedEntity,null);
            ListenerUtils.CheckListener(ListenerType.HPHeight, beAttackedEntity, null);
            ListenerUtils.CheckListener(ListenerType.HPLowAddAttr,beAttackedEntity,null);
            //检测触发器
            SkillStatusCfg statusCfg = BattleCfgManager.SkillStatusColl.GetDataById(buffId);
            if (statusCfg != null && statusCfg.EffectTrigger != (int)BUFF_TRIGGER_TYPE.Cycle)
            {
                if (isCheckSlefLis)
                    ListenerUtils.CheckListener(ListenerType.SelfDamage, beAttackedEntity, attackEntity);
                ListenerUtils.CheckHurtDamage(attackEntity, beAttackedEntity, skillId, buffId);
            }
            else
            {
#if BEEWORD_DH_ONLINE
                if(statusCfg == null)
                    DH.Log.ULogClient.ReportError("Battle", "战斗错误上报", "buffId is Null:"+ buffId);
#endif
            }
            // ListenerUtils.CheckListener(ListenerType.DamageReboundHurt, beAttackedEntity, attackEntity, ref hurtNum);
            
            //目标被击杀的时候触发
            if (lifeComp.LifeHP <= 0)
            {
                if (BattleUtils.IsBoss(beAttackedEntity))
                {
#if !SERVERMODE
                    GameEvent.BattleContainer.TriggerEvent(BattleEventType.SlowFrameEvent);
#endif            
                }
                //统计击杀
                if(attackEntity.BattleStatComponent != null)
                    attackEntity.BattleStatComponent.KillCount++;
                ListenerUtils.CheckListener(ListenerType.KillTarget, attackEntity, beAttackedEntity);
                if (BattleUtils.IsMonster(beAttackedEntity.CampComponent))
                {
                    ListenerUtils.CheckListener(ListenerType.KillMonster, attackEntity, beAttackedEntity);
                }
            }
            //状态触发器
            StatusComponent statusComponent = beAttackedEntity.StatusComponent;
            if(statusComponent != null) 
            {
                if (statusComponent.GetStatus(BuffSpecialTag.Firing))
                    ListenerUtils.CheckListener(ListenerType.TargetInFire, attackEntity, beAttackedEntity);
                if (statusComponent.GetStatus(BuffSpecialTag.Poisoning))
                    ListenerUtils.CheckListener(ListenerType.TargetInPoison, attackEntity, beAttackedEntity);
                if (statusComponent.GetStatus(BuffSpecialTag.Bleed))
                    ListenerUtils.CheckListener(ListenerType.TargetInBleed, attackEntity, beAttackedEntity); 
            } 

            // bool isInStatus2 = attackEntity.StatusComponent.GetStatus(BuffSpecialTag.BingEating);
            // if (isInStatus2)
            // {
            //     SkillStatusCfg statusCfg2 = BuffUtils.GetStatusFromSpecialTag(attackEntity, BuffSpecialTag.BingEating);
            //     if (statusCfg2 != null)
            //     {
            //         long tempNum = hurtNum * statusCfg2.StatusDmg[0] / 1000;
            //         long addHP = BattleCalcUtils.GetSkillHP(attackEntity, tempNum, 1000);
            //         AddHP(addHP, attackEntity);
            //     }
            // }
            //发送事件谁受到了伤害
            if (attackEntity.World.IsClient)
                DataEvent.BattleContainer.TriggerEvent(BattleHubEventType.BeHurt,beAttackedEntity.ID);
        }
        
        //伤害护盾计算
        private static bool HurtShield(EntityBase attackEntity, EntityBase beAttackedEntity, LifeComponent lifeComp,long hurtNum, int skillId,int buffId)
        {
            //先扣除护盾
            JLong shieldHurt = 0;
            bool isUseShield = false;
            if(lifeComp.LifeShield > 0)
            {
                StatusComponent statusComp = lifeComp.Entity.StatusComponent;
                if(lifeComp.LifeShield >= hurtNum)
                {
                    lifeComp.LifeShield -= hurtNum;
                }
                else
                {
                    shieldHurt = hurtNum - lifeComp.LifeShield;
                    lifeComp.LifeShield = 0;
                    RemoveStateBuff(BuffSpecialTag.Shield,lifeComp.Entity);
                }
                lifeComp.LifeHP -= shieldHurt;
                //统计护盾吸收
                JLong shieldAbsorbed = hurtNum - shieldHurt;
                if(shieldAbsorbed > 0 && beAttackedEntity.BattleStatComponent != null)
                    beAttackedEntity.BattleStatComponent.TotalShieldAbsorbed += shieldAbsorbed;
                CommandUtils.CreateHurtCommand(attackEntity.ID, lifeComp.Entity, HURT_TYPE.ABSORB , hurtNum, 0);
                isUseShield = true;
            }
            else
            {
                lifeComp.LifeHP -= hurtNum;
                isUseShield = false;
            }
            BattleLog.Log("time:"+ attackEntity.World.CurTime + " isUseShield:" + isUseShield + "  " + attackEntity.ID +" attack " + beAttackedEntity.ID + "  hurt:" + hurtNum + "  remain hp:" + lifeComp.LifeHP + " skillid:" + skillId + " buffid:" + buffId);

            return isUseShield;
        }

        public static void RemoveStateBuff(BuffSpecialTag buffSpecial,EntityBase entity,bool isRmoveBuff = true)
        {
            BuffComponent buffComp = entity.BuffComponent;
            for(int i=0;i<buffComp.TriggerDatas.Count;i++)
            {
                TriggerData triggerData = buffComp.TriggerDatas[i];
                if(triggerData.SpecialTag != buffSpecial)
                    continue;
                JInt buffId = triggerData.BuffCfgId;
                if(buffComp.BuffDatas.TryGetValue(buffId,out var buffs))
                {
                    foreach(var buff in buffs)
                    {
                        if(isRmoveBuff)
                            buff.BuffState = BUFF_STATE.Finish;
                    }
                }
            }
        }

        //吸血量						
        private static void SuckBlood(ref JLong hurtNum, EntityBase attackEntity, EntityBase beAttackedEntity,int skillId)
        { 
        } 

        //攻击时 伤害反弹 （对英雄的反弹伤害计算到战车上）
        private static void ReboundHurt(ref JLong hurt, EntityBase attackEntity, EntityBase beAttackedEntity)
        {
            StatusComponent statusComp = beAttackedEntity.StatusComponent;
            if (!statusComp.GetStatus(BuffSpecialTag.ReboundHurt))
                return;
            BuffComponent buffComp = beAttackedEntity.BuffComponent;
            JInt size = buffComp.TriggerDatas.Count;
            for (int j = 0; j < size; j++)
            {
                TriggerData triggerData = buffComp.TriggerDatas[j];
                if (triggerData.SpecialTag == BuffSpecialTag.ReboundHurt)
                {
                    SkillStatusCfg statusCfg = BattleCfgManager.SkillStatusColl.GetDataById(triggerData.BuffCfgId);
                    JLong nowHurt = hurt * statusCfg.StatusDmg[0] / 1000;
                    //最低反弹1点。
                    if(nowHurt <= 0)
                        nowHurt = 1;
                    HurtBlood(ref nowHurt,0, beAttackedEntity, attackEntity, HURT_TYPE.NORMAL,0,statusCfg.Id,false);
                }
            }
            
        }
        
        //攻击时 伤害反弹 （对英雄的反弹伤害计算到战车上）
        public static SkillStatusCfg GetStatusFromSpecialTag(EntityBase entity, BuffSpecialTag tag)
        {
            StatusComponent statusComp = entity.StatusComponent;
            if (!statusComp.GetStatus(tag))
                return null;
            BuffComponent buffComp = entity.BuffComponent;
            if (buffComp == null)
                return null;
            JInt size = buffComp.TriggerDatas.Count;
            for (int j = 0; j < size; j++)
            {
                TriggerData triggerData = buffComp.TriggerDatas[j];
                if (triggerData.SpecialTag == tag)
                {
                    SkillStatusCfg statusCfg = BattleCfgManager.SkillStatusColl.GetDataById(triggerData.BuffCfgId);
                    return statusCfg;
                }
            }

            return null;
        }

        /// 攻击伤害计算
        private static JLong DoAttackEffect(List<int> effectParam, SkillStatusCfg statusCfg, BuffData buffData, EntityBase beAttackedEntity, ref HURT_TYPE hurtType,ref JLong appendHurt) 
        {
            EntityBase atkEntity = beAttackedEntity.World.GetEntity(buffData.UseEntityId);
            JLong hurt = 0;  
            StatusComponent defStatusComp = beAttackedEntity.StatusComponent;
            switch (effectParam[0]) // 描述：skillparam表因子1/因子2/因子3字段注解
            {
                
                // case 1://神圣伤害  						
                //     hurt = BattleCalcUtils.GetHurt(atkEntity,beAttackedEntity,effectParam,statusCfg.SpecialTag, 0 , buffData, ref hurtType,ref appendHurt, effectParam[0]);
                //     break;
                // case 6://电击伤害  						
                //     hurt = BattleCalcUtils.GetHurt(atkEntity,beAttackedEntity,effectParam,statusCfg.SpecialTag, 0 , buffData, ref hurtType,ref appendHurt, effectParam[0]);
                //     break;
                // case 7://火焰伤害  						
                //     hurt = BattleCalcUtils.GetHurt(atkEntity,beAttackedEntity,effectParam,statusCfg.SpecialTag, 0 , buffData, ref hurtType,ref appendHurt, effectParam[0]);
                //     break;
                
                case 1:
                case 6:
                case 7://弃用神圣伤害、电击伤害、火焰伤害加成和减免，走正常伤害逻辑
                    hurt = BattleCalcUtils.GetHurt(atkEntity,beAttackedEntity,effectParam,statusCfg.SpecialTag, 0 , buffData, ref hurtType,ref appendHurt, effectParam[0]);
                    break;
                case 2://属性伤害
                    {
                        AttrComponent atkComp = atkEntity.AttrComponent;
                        int attrId = effectParam[1];
                        AttributeType attributeType = (AttributeType)(attrId/10); 
                        float attrval = AttrManager.GetAllAttrVal(atkComp,attributeType);
                        float basePer = effectParam[2]/1000f;
                        hurt = (long)(basePer * attrval);
                        hurt = BattleCalcUtils.GetProfessionHurt(atkEntity, beAttackedEntity, hurt);
                    }
                    break;
                case 3://真实伤害
                    {
                        long attackNum = long.MaxValue;
                        switch (effectParam[1]) // 真实物理伤害/真实魔法伤害/真实值伤害
                        {
                            case 1:// 真实物理伤害
                                attackNum = BattleCalcUtils.GetAllAttrVal(atkEntity,AttributeType.AdDmg);
                                hurt = (long)(attackNum * (effectParam[2] / 1000f));
                                hurt = BattleCalcUtils.GetProfessionHurt(atkEntity, beAttackedEntity, hurt);
                                break;
                            case 3://真实值伤害 (配置多少就是多少)
                                hurt =  effectParam[2];
                                hurt = BattleCalcUtils.GetProfessionHurt(atkEntity, beAttackedEntity, hurt);
                                break;
                        } 
                    }
                    break;
                case 4://最大生命伤害
                    if (atkEntity.World.Sim.SimBattleMode == BattleMode.GuildBoss && BattleUtils.IsHero(atkEntity.CampComponent))
                    {
                        hurt = 1;
                    }
                    else
                    {
                        switch (effectParam[1]) // 真实物理伤害/真实魔法伤害/真实值伤害
                        {
                            case 1: // 目标最大生命值
                                JLong hpNum = BattleCalcUtils.GetAllAttrVal(beAttackedEntity, AttributeType.Hp);
                                hurt = (long)(hpNum * (effectParam[2] / 1000f));
                                break;
                            case 2: // 释放者最大生命值
                                hpNum = BattleCalcUtils.GetAllAttrVal(atkEntity, AttributeType.Hp);
                                hurt = (long)(hpNum * (effectParam[2] / 1000f));
                                break;
                            case 3: //目标当前生命值
                                hpNum = beAttackedEntity.LifeComponent.LifeHP;
                                hurt = (long)(hpNum * (effectParam[2] / 1000f));
                                break;
                        }
                        if (effectParam.Count >= 4)
                        {
                            hurt = BattleCalcUtils.GetProfessionHurt(atkEntity, beAttackedEntity, hurt);
                            JLong maxHurt = (long)(BattleCalcUtils.GetAllAttrVal(atkEntity, AttributeType.AdDmg) *
                                                   (effectParam[3] / 1000f));
                            if (hurt > maxHurt)
                                hurt = maxHurt;
                        }
                    }

                    break;
                case 5://将能量转化为百分比+系数伤害
                    { 
                    }
                    break;
                default:
                    break;
            }   
            //伤害低于1就等于1
            // if(hurt < 1.0f)
            //     hurt = 1; 
            // if(hurt > BattleConst.MAX_HURT)
            //     hurt = BattleConst.MAX_HURT;
            return hurt;  
        }

        /// <summary>
        /// 技能回血
        /// </summary>
        private static JLong AttrHPRecover(List<int> EffectParam, BuffData buffData, EntityBase beAttackedEntity) 
        {
            EntityBase attackEntity = beAttackedEntity.World.GetEntity(buffData.UseEntityId);
            JInt effect = EffectParam[1];
            
            if(buffData != null && buffData.SkillId != 0)
            {
                SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(buffData.SkillId);
                List<SoulGearSkillData> soulGearDatas = null, gemAmuletSkillDatas = null;

                effect = BattleControllerSoulGear.Instance.GetRecoverHPEffect(buffData.BuffCfgId, effect, soulGearDatas, gemAmuletSkillDatas);
            }

            JLong attackNum = 0;
            switch (EffectParam[0]) // 描述：skillparam表因子1/因子2/因子3字段注解
            {
                //自身物理攻击力
                case 1:
                case 2:
                    attackNum = BattleCalcUtils.GetAllAttrVal(attackEntity,AttributeType.AdDmg);
                    break;
                case 3://目标最大生命值
                    attackNum = BattleCalcUtils.GetAllAttrVal(beAttackedEntity,AttributeType.Hp);
                    break;
                case 4://技能释放着最大生命值
                    attackNum = BattleCalcUtils.GetAllAttrVal(attackEntity,AttributeType.Hp);
                    break;
                default:
                    break;
            }
            JLong addHP = 0;
            if(BattleUtils.IsLifeBodyEx(beAttackedEntity))
                addHP = BattleCalcUtils.GetSkillHP(beAttackedEntity, attackNum,effect);
            return addHP;
        }


        private static void AddSpecialBuff(int skillEffectId,int skillId, EntityBase attackEntity)
        {
            SkillEffectCfg effectCfg = BattleCfgManager.SkillEffectColl.GetDataById(skillEffectId);
            SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillId);
            JInt OffAtkDis = attackEntity.AttackComponent.OffAtkDis.AsInt();
            SkillTargetParam param = new SkillTargetParam(effectCfg,skillCfg.AtkRange + OffAtkDis);
            List<EntityBase> beAttackEnitys = SkillUtils.FindSkillTargets(attackEntity.World.m_entityList, attackEntity, ref param);
            JInt count = beAttackEnitys.Count;
            for (int i = 0; i < count; i++)
            {
                JInt size = effectCfg.StatusId.Count;
                EntityBase beAttackedEntity = beAttackEnitys[i]; 
                for (int j = 0; j < size; j++)
                {
                    BuffData buffData = CreateBuffData(effectCfg.StatusId[j], effectCfg.EffectDelay[j],skillId ,attackEntity, beAttackEnitys);
                    BuffComponent buffCom = beAttackedEntity.BuffComponent;
                    BuffUtils.CompentAddBuff(buffCom,buffData,attackEntity);
                }
            }    
        }

        /// <summary>
        /// 添加buff到目标
        /// </summary> 
        public static void AddBuffToTarget(int buffId,int skillId,EntityBase entity,EntityBase beAttackedEntity)
        {
            BuffData buffData = CreateBuffData(buffId, 0 ,skillId ,entity ,beAttackedEntity);
            BuffComponent buffCom = beAttackedEntity.BuffComponent;
            BuffUtils.CompentAddBuff(buffCom,buffData,entity);
        } 

        private static void _RemoveSpecialBuff(List<int> EffectParam, EntityBase beAttackedEntity)
        {
            BuffComponent buffComponent = beAttackedEntity.BuffComponent;
            JInt count = buffComponent.BuffDatas.Count;
            JInt RemoveTargetNum = EffectParam[1];
            JInt removeNum = 0;
            JInt removeBufType = 0;
            switch (EffectParam[0]) // 描述：skillparam表因子1/因子2/因子3字段注解
            {
                case 1://移除减益buf
                    removeBufType = (int)BUFF_TYPE.Del;				
                    break;
                case 2://移除增益buf	
                    removeBufType = (int)BUFF_TYPE.Add;				
          
                    break;
            } 
            for (int i = 0; i < count; i++)
            {
                if (removeNum >= RemoveTargetNum)
                    break;
                JInt buffId = buffComponent.BuffDatas.Keys[i];
                SkillStatusCfg statusCfg = BattleCfgManager.SkillStatusColl.GetDataById(buffId);
                if (statusCfg.BuffType == removeBufType)
                {
                    removeNum++;
                    List<BuffData> buffDatas = buffComponent.BuffDatas[buffId];
                    foreach(BuffData buffData in buffDatas)
                        buffData.BuffState = BUFF_STATE.Finish;
                }                       
            }
        }

        //触发属性改变
        private static void TriggerBufChild(SkillStatusCfg statusCfg, BuffData buffData, EntityBase entityB) 
        { 
            BuffComponent buffComp = entityB.BuffComponent;
            JInt count = 0;
            if (statusCfg.Attrib != null)
                count = statusCfg.Attrib.Count;
            bool isDirty = false;
            for (int i = 0; i < count; i++)
            {
                Slot.Config.Attribute attr = statusCfg.Attrib[i];
                buffComp.TriggerDatas.Add(CreateTriggerData(buffData, attr));
                isDirty = true;
            }
            //有改变就标记
            if(isDirty)
                entityB.AttrComponent.IsAttrDirty = true;
            //
            isDirty = false;
            count = 0;
            if (statusCfg.SpecialTag != null)
                count = statusCfg.SpecialTag.Count;
            for (int i = 0; i < count; i++)
            {
                BuffSpecialTag specialTag = (BuffSpecialTag)statusCfg.SpecialTag[i];
                buffComp.TriggerDatas.Add(CreateTriggerDataByTag(buffData, specialTag));
                
                isDirty = true;
            }
            //有改变就标记
            if (isDirty)
                entityB.StatusComponent.IsStatusDirty = true;
        }

        public static TriggerData CreateTriggerData(int buffautoId,int buffCfgId)
        {
            TriggerData data = BattleCache.GetTriggerData();
            data.BuffAutoId = buffautoId; //生成的buf自增id   按自增ID移除 
            data.BuffCfgId = buffCfgId; //生成的buf配置表id  
            return data;
        }

        private static TriggerData CreateTriggerDataByTag(BuffData buffData, BuffSpecialTag specialTag) 
        { 
            TriggerData data = BattleCache.GetTriggerData();
            data.BuffAutoId = buffData.BuffAutoId; //生成的buf自增id   按自增ID移除 
            data.BuffCfgId = buffData.BuffCfgId; //生成的buf配置表id 
            data.SpecialTag = specialTag;
            return data;
        }

        private static TriggerData CreateTriggerData( BuffData buffData, Slot.Config.Attribute attr) 
        { 
            TriggerData data = BattleCache.GetTriggerData();
            data.BuffAutoId = buffData.BuffAutoId; //生成的buf自增id   按自增ID移除 
            data.BuffCfgId = buffData.BuffCfgId; //生成的buf配置表id 
            data.AttrId = attr.Id;
            data.AddType = AttributeCalcType.Add;
            data.AttrValue = attr.Count;
            data.SpecialTag = BuffSpecialTag.None;
            return data;
        }

        /// <summary>
        /// 创建buff
        /// </summary> 
        public static BuffData CreateBuffData(int bufCfgId, JInt bufDelayTime,int skillId, EntityBase entity, List<EntityBase> beAttackedEntities) 
        {
            BuffData buffData = CreateBuffData(bufCfgId, bufDelayTime, entity,skillId);
            buffData.TargetEntityIds = new List<int>();
            for (int i = 0; i < beAttackedEntities.Count; i++)
            {
                EntityBase beAttackedEntiy = beAttackedEntities[i];
                buffData.TargetEntityIds.Add(beAttackedEntiy.ID); 
            }
            buffData.SkillId = skillId;
            return buffData;
        }
        
        /// <summary>
        /// 创建buff
        /// </summary> 
        public static BuffData CreateBuffData(int bufCfgId, JInt bufDelayTime,int skillId, EntityBase entity, EntityBase beAttackedEntiy) 
        {
            BuffData buffData = CreateBuffData(bufCfgId, bufDelayTime, entity,skillId);
            buffData.TargetEntityIds = new List<int>();
            buffData.TargetEntityIds.Add(beAttackedEntiy.ID);
            buffData.SkillId = skillId;
            return buffData;
        }

        /// <summary>
        /// 为分裂子弹复制独立的 Buff 载荷，并在载荷层记录伤害倍率。
        /// </summary>
        public static BuffData CloneBulletBuffData(BuffData source, EntityBase bulletEntity, int damagePerMille)
        {
            BuffData clone = CreateInitBuffData(bulletEntity);
            clone.BuffCfgId = source.BuffCfgId;
            clone.BuffState = source.BuffState;
            clone.BeginBufTime = source.BeginBufTime;
            clone.EndBufTime = source.EndBufTime;
            clone.IsAlways = source.IsAlways;
            clone.LastUseBufTime = source.LastUseBufTime;
            clone.TargetEntityIds = new List<int>();
            clone.UseEntityId = source.UseEntityId;
            clone.UseListenerId = source.UseListenerId;
            clone.TriggerNum = 0;
            clone.SkillId = source.SkillId;
            clone.StatusNum = source.StatusNum;
            clone.Weight = source.Weight;
            clone.TrapEntityId = source.TrapEntityId;
            int safeDamagePerMille = Math.Max(damagePerMille, 0);
            clone.DamagePerMille = (int)((long)source.DamagePerMille * safeDamagePerMille / 1000);
            return clone;
        }
        
        //最终计算
        private static BuffData CreateBuffData(int bufCfgId, float bufDelayTime, EntityBase entity, int skillId) 
        {
            SkillStatusCfg SkillStatusCfg = BattleCfgManager.SkillStatusColl.GetDataById(bufCfgId);
            if(SkillStatusCfg == null)
                BattleLog.LogError($"配置SkillStatusCfg Id:{bufCfgId} 未找到。");
            SkillComponent skillComp = entity.SkillComponent;
            BuffData buffData = CreateInitBuffData(entity);
            buffData.BuffCfgId = bufCfgId;
            buffData.BeginBufTime = entity.World.CurTime + (int)bufDelayTime;
            //设置结束时间
            int addTime = SkillStatusCfg.Duration;
            if (skillId != 0)
            {
                SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillId);
                SkillWeaponCfg skillWeaponCfg = SkillUtils.DoSkillWeaponEff(entity, skillCfg.Skill,
                    SkillWeaponWrapId.ChangeBuffTime, out List<int> cfgParams);
                if (skillWeaponCfg != null && (cfgParams[0] == 0 || cfgParams[0] == bufCfgId))
                {
                    addTime = (int)(addTime * (1 + cfgParams[0] / 1000f));
                }
            }

            int count = SkillStatusCfg.SpecialTag == null ? 0 : SkillStatusCfg.SpecialTag.Count;
            bool isHaveDizz = false;
            for (int i = 0; i < count; i++)
            {
                BuffSpecialTag specialTag = (BuffSpecialTag)SkillStatusCfg.SpecialTag[i];
                if (specialTag == BuffSpecialTag.Dizziness)
                {
                    isHaveDizz = true;
                    break;
                }
            }

            if (isHaveDizz)
            {
                long dizzStreng = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.DizzStreng);
                addTime = (int)(addTime * Math.Max((1 - dizzStreng/1000f), 0));
            }
            buffData.EndBufTime = buffData.BeginBufTime + addTime;
            //时间等于-1 && 触发类型是碰撞
            buffData.IsAlways = SkillStatusCfg.Duration == -1;
            buffData.UseEntityId = entity.ID;
            buffData.BuffState = BUFF_STATE.Init;
            buffData.StatusNum = SkillStatusCfg.StatusNum;
            buffData.Weight = SkillStatusCfg.Weight;
            buffData.SkillId = skillId;
            #if UNITY_EDITOR
            // BattleLog.Log($"====create buff frame: {entity.World.FrameCount}, buffId :{buffData.BuffCfgId }" ); 
            #endif
            return buffData;
        }

        private  static BuffData CreateInitBuffData(EntityBase entity) 
        {
            AutoIdSingletonComponent AutoSignleton = (entity.World as EntityWorld).autoIdSingletonCom; 
            AutoSignleton.BufGenerateId++;
            BuffData buffData = BattleCache.GetBuffData();// new BuffData();
            buffData.BuffAutoId = AutoSignleton.BufGenerateId;
            buffData.DamagePerMille = 1000;
            return buffData;
        }

        private static void _RemoveTriigerDataByAutoId(int buffAutoId, EntityBase entity)
        {
            AttrComponent attrComp = entity.AttrComponent;
            BuffComponent buffComp = entity.BuffComponent;
            bool isDirty = false;
            //移除对应的词条
            JInt len = buffComp.TriggerDatas.Count;
            for (int i = len - 1; i >= 0; i--)
            {
                TriggerData triggerData = buffComp.TriggerDatas[i];
                if (triggerData.BuffAutoId == buffAutoId)
                {
                    BattleCache.PushTriggerData(buffComp.TriggerDatas[i]);
                    buffComp.TriggerDatas.RemoveAt(i); 
                    isDirty = true;
                }
            }
                
            if (isDirty)
            { 
                if (attrComp != null)
                    attrComp.IsAttrDirty = true;
                StatusComponent statusComp = entity.StatusComponent;
                if (statusComp != null)
                    statusComp.IsStatusDirty = true;
            }

        }


        //限定只移除全局buf（自己身上有的，别人身上也有的并且是自己添加的buf）
        private static void _RemoveFinishBuffDataByOtherEntityId(int useEntityId, EntityBase entity)
        {
            BuffComponent buffComponent = entity.BuffComponent;
            //移除对应的词条
            JInt len = buffComponent.BuffDatas.Count;
            for (int i = 0; i < len; i++)
            {
                JInt buffId = buffComponent.BuffDatas.Keys[i];
                List<BuffData> buffDatas = buffComponent.BuffDatas[buffId];
                SkillStatusCfg cfg = BattleCfgManager.SkillStatusColl.GetDataById(buffId);
                foreach(BuffData buffData in buffDatas)
                { 
                    if (buffData.UseEntityId == useEntityId && cfg.GlobalFlag == BattleConst.GLOBAL_BUFF_FLAG)
                    {
                        buffData.BuffState = BUFF_STATE.Finish;
                        //BuffState = finish 也会移除词条， 但是这里直接提前移除 会保证属性少刷新一次
                        _RemoveTriigerDataByAutoId(buffData.BuffAutoId, entity);
                    }
                } 
            }
        }

        //自己移除需要移除所有单位上自己添加的这个buf(自己身上没有 但是别人身上有的并且是自己添加的buf)
        public static void RemoveFinishBuffDataByCarryOffBuf(EntityBase useEntity)
        {
            JInt count = useEntity.World.m_entityList.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase entityB = useEntity.World.m_entityList[i];
                if (!BattleUtils.IsLifeBody(entityB))
                    continue;
                CampComponent campComp = entityB.CampComponent;
                if (!BattleUtils.IsHero(campComp) && !BattleUtils.IsMonster(campComp) && !BattleUtils.IsPartner(campComp))
                    continue;
                BuffComponent buffComp = entityB.BuffComponent;
                //移除对应的词条
                JInt len = buffComp.BuffDatas.Count;
                for (int j = 0; j < len; j++)
                {
                    JInt buffId = buffComp.BuffDatas.Keys[j];
                    List<BuffData> buffDatas = buffComp.BuffDatas[buffId];
                    SkillStatusCfg cfg = BattleCfgManager.SkillStatusColl.GetDataById(buffId);
                    foreach(BuffData buffData in buffDatas)
                    { 
                        if (buffData.UseEntityId == useEntity.ID && cfg.GlobalFlag == BattleConst.CARRY_OFF_BUFF_FLAG)
                        {
                            buffData.BuffState = BUFF_STATE.Finish;
                            //BuffState = finish 也会移除词条， 但是这里直接提前移除 会保证属性少刷新一次
                            _RemoveTriigerDataByAutoId(buffData.BuffAutoId, entityB);
                        }
                    } 
                }    
            }                   
        }

        public static void RemoveFinishBuffData(EntityBase entity, bool isClearAll = false)
        {
            BuffComponent buffComponent = entity.BuffComponent;
            ListenerComponent listenerComponent = entity.ListenerComponent;
            JInt size = buffComponent.BuffDatas.Count;
            for (int j = size - 1; j >= 0; j--)
            {
                JInt buffId = buffComponent.BuffDatas.Keys[j];
                List<BuffData> buffDatas = buffComponent.BuffDatas[buffId];
                for(int c = buffDatas.Count - 1;c>=0;c--)
                {
                    BuffData buffData = buffDatas[c];
                    JInt buffCfgId = buffData.BuffCfgId;
                    JInt buffAutoId = buffData.BuffAutoId;
                    JInt buffSkillId = buffData.SkillId;
                    if (buffData.BuffState == BUFF_STATE.Finish || isClearAll)
                    { 
                        BuffUtils.CompentRemoveBuff(buffComponent,buffData);
                        if(listenerComponent != null)
                            ListenerUtils.RemoveListener(buffAutoId, listenerComponent);
                        //发送buff被移除的事件给UI,只统计英雄的
                        CampComponent camp = entity.CampComponent;
                        if (entity.World.IsClient)
                        {
                            if (BattleUtils.IsHero(camp) || BattleUtils.IsMonster(camp) || BattleUtils.IsPartner(camp))
                                BattleDataManager.Instance.SendRemoveBuffIcon(entity.ID, buffCfgId);
                        }
                        //移除技能上面的减少CD Buff
                            RemoveBuffSkillCD(entity,buffCfgId);
                        SkillStatusCfg cfg = BattleCfgManager.SkillStatusColl.GetDataById(buffCfgId);
                        //判断是否是全局buff
                        if (cfg.GlobalFlag == BattleConst.GLOBAL_BUFF_FLAG || cfg.GlobalFlag == BattleConst.CARRY_OFF_BUFF_FLAG)
                        {
                            JInt count = entity.World.m_entityList.Count;
                            for (int i = 0; i < count; i++)
                            {
                                EntityBase entityB = entity.World.m_entityList[i];
                                if (!BattleUtils.IsLifeBody(entityB))
                                    continue;
                                if (entity.ID == entityB.ID)
                                {
                                    _RemoveTriigerDataByAutoId(buffAutoId, entityB);
                                    continue;
                                }
                                CampComponent campComp = entityB.CampComponent;
                                if (!BattleUtils.IsHero(campComp) && !BattleUtils.IsMonster(campComp) && !BattleUtils.IsPartner(campComp))
                                    continue;
                                ////移除对应的词条(包含其他单位被这个buf 添加的词条)
                                _RemoveTriigerDataByAutoId(buffAutoId, entityB);
                                if (isClearAll)
                                    _RemoveFinishBuffDataByOtherEntityId(entity.ID, entityB);
                            }
                        }
                        else    
                        {
                            _RemoveTriigerDataByAutoId(buffAutoId, entity);
                        }
                    }
                } 
            }           
        }

        private static void RemoveBuffSkillCD(EntityBase entity,int buffId)
        {
            
        }

        /// <summary>
        /// 判断buff是否存在
        /// </summary> 
        public static bool BuffIsExist(BuffComponent buffCom,int buffId)
        {
            if(buffCom.BuffDatas.TryGetValue(buffId,out var datas))
                return datas.Count > 0;
            return false; 
        } 

        public static JInt BuffIsCount(BuffComponent buffCom,int buffId)
        {
            if(buffCom.BuffDatas.TryGetValue(buffId,out var buffDatas))
                return buffDatas.Count;
            return 0;
        } 

        private static void BuffTimeFresh(int buffCfgId,BuffComponent buffCom,BuffData buffData)
        {
            if(buffCom.BuffDatas.TryGetValue(buffCfgId,out var buffDatas))
            {
                for(int i=0; i < buffDatas.Count;i++)
                {
                    BuffData otherBuffData = buffDatas[i];
                    otherBuffData.EndBufTime = buffData.EndBufTime;
                }
            }
        }

        public static void AddGlobalBuff(EntityBase attack, EntityBase beAttacked)
        {
            CAMP_TYPE campType = beAttacked.CampComponent.CampType;
            GlobalBuffSingletonComponent globalBuff = attack.World.GetSingletonComp<GlobalBuffSingletonComponent>();
            if (campType == CAMP_TYPE.CampAttack)
            {
                foreach (var item in globalBuff.AtkGlobalBuffDatas.Keys)
                {
                    int buffCfgId = item;
                    BuffData buffData = CreateBuffData(buffCfgId, 0, 0, attack, beAttacked);
                    BuffUtils.CompentAddBuff(beAttacked.BuffComponent, buffData, beAttacked);
                }
            }
            else if (campType == CAMP_TYPE.CampDef )
            {
                foreach (var item in globalBuff.DefGlobalBuffDatas.Keys)
                {
                    int buffCfgId = item;
                    BuffData buffData = CreateBuffData(buffCfgId, 0, 0, attack, beAttacked);
                    BuffUtils.CompentAddBuff(beAttacked.BuffComponent, buffData, beAttacked);

                }
            }
        }

        private static readonly AttributeType[] CloneInheritAttrTypes = new AttributeType[]
        {
            AttributeType.Hp,
            AttributeType.AdDmg,
            AttributeType.AtkSpeed,
            AttributeType.Miss,
            AttributeType.Hit,
            AttributeType.GeneralSpeed,
            AttributeType.AdCrit,
            AttributeType.AdCritRes,
            AttributeType.CritDmg,
            AttributeType.CritDmgRes,
            AttributeType.AdDmgPer,
            AttributeType.AdDmgResist,
            // AttributeType.GodAtkAdd,
            // AttributeType.GodAtkReduce,
            // AttributeType.ELEAtkAdd,
            // AttributeType.ELEAtkReduce,
            // AttributeType.FireAtkAdd,
            // AttributeType.FireAtkReduce,
            AttributeType.HealEffect,
        };

        private static void CreateMonsterClone(EntityBase mainEntity, List<int> effparams)
        {
            int cloneCount = effparams[1];
            float percent = effparams[0] / 1000f;
            int skinRandom = effparams[2];
            if (mainEntity == null || cloneCount <= 0)
                return;
            if (!BattleUtils.IsLifeBody(mainEntity))
                return;
            if (mainEntity.MonsterComponent == null)
                return;
            EntityWorld world = mainEntity.World as EntityWorld;
            if (world == null)
                return;

            MonsterComponent monsterComp = mainEntity.MonsterComponent;
            CampComponent campComp = mainEntity.CampComponent;
            MoveComponent moveComp = mainEntity.MoveComponent;
            float targetX = moveComp.PosX.AsFloat();
            if (targetX >= mainEntity.MoveBoundComponent.MaxX - 5)
                targetX = mainEntity.MoveBoundComponent.MaxX.AsFloat() - 8f;
            if (targetX <= mainEntity.MoveBoundComponent.MinX + 5)
                targetX = mainEntity.MoveBoundComponent.MinX.AsFloat() + 8f;
            for (int i = 0; i < cloneCount; i++)
            {
                float offsetX = BattleCalcUtils.GetRandom(world, i * 17, i + 7) % 40 / 20f - 1f;
                offsetX = offsetX + (i - cloneCount / 2f) * 12; 
                CloneComponent cloneComp = world.componentPool.GetObject<CloneComponent>();
                cloneComp.mainEntityID = mainEntity.ID;
                cloneComp.logicId = 0;
                cloneComp.skinId = ((int)offsetX) % skinRandom;
                cloneComp.skinId = cloneComp.skinId == 0 ? skinRandom : cloneComp.skinId;
                cloneComp.modeScale = 0.5f;
                if (i == 0)
                    cloneComp.logicId = 1;
                EntityBase cloneEntity = BornManager.Instance.CreateMonster(
                    world, campComp.CampType, campComp.CfgId, targetX + offsetX, moveComp.PosY,
                    monsterComp.LevelId, MONSTER_TYPE.Normal, cloneComp);
                if (cloneEntity == null)
                    continue;
                cloneEntity.CollisionComponent.Radius = cloneEntity.CollisionComponent.Radius * cloneComp.modeScale;
                cloneEntity.CollisionComponent.OffsetX = cloneEntity.CollisionComponent.OffsetX * cloneComp.modeScale;
                cloneEntity.CollisionComponent.OffsetY = cloneEntity.CollisionComponent.OffsetY * cloneComp.modeScale;
                MoveComponent MoveComponent = cloneEntity.MoveComponent;
                if (MoveComponent.PosX >= cloneEntity.MoveBoundComponent.MaxX)
                    MoveComponent.PosX = cloneEntity.MoveBoundComponent.MaxX - 3 -(MoveComponent.PosX - cloneEntity.MoveBoundComponent.MaxX) - i;
                if (MoveComponent.PosX <= cloneEntity.MoveBoundComponent.MinX)
                    MoveComponent.PosX = cloneEntity.MoveBoundComponent.MinX + 3 + (cloneEntity.MoveBoundComponent.MinX - MoveComponent.PosX) + i;
                cloneEntity.SkillComponent.NextUseSKill = 0;
                cloneEntity.AttackComponent.AttackRange = 2 + Math.Abs(offsetX);
                cloneEntity.AttackComponent.AttackDis = 2 + Math.Abs(offsetX);
                cloneEntity.SkillComponent.AutoUse = false;
                cloneEntity.CampComponent.IsCopy = true;
                InheritCloneAttrs(mainEntity, cloneEntity, percent);
                Attribute Attribute = cloneEntity.AttrComponent.BaseAttrs[AttributeType.MoveSpd];
                Attribute.Clear();
            }
        }

        private static void InheritCloneAttrs(EntityBase mainEntity, EntityBase cloneEntity, float percent)
        {
            if (mainEntity == null || cloneEntity == null)
                return;
            AttrComponent cloneAttrComp = cloneEntity.AttrComponent;
            if (cloneAttrComp == null)
                return;

            for (int i = 0; i < CloneInheritAttrTypes.Length; i++)
            {
                AttributeType attrType = CloneInheritAttrTypes[i];
                JLong targetVal = (JLong)(BattleCalcUtils.GetAllAttrVal(mainEntity, attrType) * percent);
                JLong cloneVal = BattleCalcUtils.GetAllAttrVal(cloneEntity, attrType);
                JLong diffVal = targetVal - cloneVal;
                if (diffVal == 0)
                    continue;
                if (diffVal > 0)
                    AttrManager.Instance.BaseModify(cloneAttrComp, attrType, AttributeCalcType.Add, AttributeValueType.ValAdd, diffVal);
                else
                    AttrManager.Instance.BaseModify(cloneAttrComp, attrType, AttributeCalcType.Sub, AttributeValueType.ValAdd, -diffVal);
            }

            LifeComponent cloneLifeComp = cloneEntity.LifeComponent;
            cloneLifeComp.LifeHP = BattleCalcUtils.GetAllAttrVal(cloneEntity, AttributeType.Hp);
            cloneLifeComp.LifeMaxHP = cloneLifeComp.LifeHP;
        }

        //全局buff处理(已经在对面身上的暂时不移除)
        public static void RemoveGlobalBuff(EntityBase attack, int buffId)
        {
            CAMP_TYPE campType = attack.CampComponent.CampType == CAMP_TYPE.CampAttack ? CAMP_TYPE.CampDef : CAMP_TYPE.CampAttack;
            GlobalBuffSingletonComponent globalBuff = attack.World.GetSingletonComp<GlobalBuffSingletonComponent>();
            SkillStatusCfg cfg = BattleCfgManager.SkillStatusColl.GetDataById(buffId);
            if(cfg.GlobalFlag == BattleConst.GLOBAL_BUFF_FLAG)
            {
                if (campType == CAMP_TYPE.CampAttack && !globalBuff.AtkGlobalBuffDatas.ContainsKey(buffId))
                {
                    globalBuff.AtkGlobalBuffDatas.Remove(buffId);
                }
                else if (campType == CAMP_TYPE.CampDef && !globalBuff.DefGlobalBuffDatas.ContainsKey(buffId))
                {
                    globalBuff.DefGlobalBuffDatas.Remove(buffId);
                }
            }   
        }

        // 生效时只与目标身上已经生效的同组Buff比较
        private static bool TryApplyBuffGroup(SkillStatusCfg cfg, BuffData incoming, EntityBase target)
        {
            BuffComponent buffs = target.BuffComponent;
            if (HasBuffEffect(buffs, incoming.BuffAutoId))
                return true;

            BuffData winner = incoming;
            int winnerLevel = cfg.BuffGroupLevel;
            foreach (int id in buffs.BuffDatas.Keys)
            {
                SkillStatusCfg otherCfg = BattleCfgManager.SkillStatusColl.GetDataById(id);
                if (otherCfg.BuffGroup != cfg.BuffGroup)
                    continue;

                foreach (BuffData other in buffs.BuffDatas[id])
                {
                    if (other == incoming || !HasBuffEffect(buffs, other.BuffAutoId))
                        continue;
                    BuffData loser = other;
                    if (other.BuffState != BUFF_STATE.Finish && (other.IsAlways || other.EndBufTime > target.World.CurTime)
                        && otherCfg.BuffGroupLevel >= winnerLevel)
                    {
                        loser = winner;
                        winner = other;
                        winnerLevel = otherCfg.BuffGroupLevel;
                    }

                    loser.BuffState = BUFF_STATE.Finish;
                    RemoveBuffEffects(buffs, loser);
                }
            }

            if (winner != incoming)
                return false;
            incoming.BuffState = BUFF_STATE.Effecting;            
            if ((cfg.Attrib == null || cfg.Attrib.Count == 0) && (cfg.SpecialTag == null || cfg.SpecialTag.Count == 0))
                buffs.TriggerDatas.Add(CreateTriggerData(incoming.BuffAutoId, incoming.BuffCfgId));
            return true;
        }

        private static bool HasBuffEffect(BuffComponent buffs, int buffAutoId)
        {
            foreach (TriggerData effect in buffs.TriggerDatas)
            {
                if (effect.BuffAutoId == buffAutoId)
                    return true;
            }
            return false;
        }

        //组件添加buff
        public static bool CompentAddBuff(BuffComponent buffCom,BuffData buffData,EntityBase attack)
        {
            // bool isLifeAtk = !BattleUtils.IsLifeBodyEx(attack);
            int entityId = buffCom.Entity == null ? 0 : buffCom.Entity.ID;
            int time = buffCom.World == null ? 0 : buffCom.World.CurTime;
            BattleLog.Log("time:"+ time + " CompentAddBuff entityId:" + entityId + "  buff id " + buffData.BuffAutoId +" buff cfgid : " + buffData.BuffCfgId + " attackID：" + attack.ID);
            if (buffCom == null || buffData == null)
            {
                RELog.LogWarning("这个是容错Log,看到请注意提醒程序看看,buffCom:" + (buffCom == null) + ",buffData:"+(buffData == null));
                return false;
            }
            JInt buffCfgId = buffData.BuffCfgId;
            SkillStatusCfg statusCfg = BattleCfgManager.SkillStatusColl.GetDataById(buffCfgId);            
            bool grouped = statusCfg.BuffGroup != 0;
            if (!grouped && statusCfg.StatusDuplicate == BattleConst.BUFF_DUPLICATE && BuffIsExist(buffCom, buffCfgId))
                return false;
            // buff持续时间修改
            if (buffData.SkillId > 0)
            {
                SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(buffData.SkillId);
                if (skillCfg != null)
                {
                    JInt addLayerVal = 0;
                    JInt addWeightVal = 0;
                    //计算buff时间
                    JLong result = buffData.EndBufTime - buffData.BeginBufTime;

                    //计算层数
                    buffData.StatusNum = addLayerVal > 0 ? addLayerVal : buffData.StatusNum;
                    //修改权重
                    buffData.Weight = addWeightVal > 0 ? addWeightVal : buffData.Weight;
                }
            }

            //判断buff重复数量
            if (!grouped && buffData.StatusNum > 0)
            {
                JInt buffCount = BuffIsCount(buffCom,buffCfgId);
                if(buffCount >= buffData.StatusNum)
                {
                    BuffTimeFresh(buffCfgId,buffCom,buffData);
                    if (buffCom.Entity.World.IsClient)
                        BattleDataManager.Instance.SendAddBuffIcon(buffCom.Entity.ID, buffData.BuffCfgId,buffData.BeginBufTime, buffData.EndBufTime,0);
                    return false;
                }
            }
            if(!buffCom.BuffDatas.TryGetValue(buffCfgId,out var buffDatas))
            {
                buffDatas = new List<BuffData>();
                buffCom.BuffDatas.Add(buffCfgId,buffDatas);
            }
            else if (!grouped)
            {
                BuffTimeFresh(buffCfgId,buffCom,buffData);
            }
            buffDatas.Add(buffData);
            //buff添加的时候触发
            JLong cfgId = buffData.BuffCfgId;
            //发送buff创建的事件给UI
            EntityBase beAttackedEntiy = buffCom.Entity;
            if(beAttackedEntiy == null)
                return false;
            if(beAttackedEntiy != null)
            {
                CampComponent camp = beAttackedEntiy.CampComponent;
                if (beAttackedEntiy.World.IsClient)
                {
                    if (BattleUtils.IsHero(camp) || BattleUtils.IsMonster(camp) || BattleUtils.IsPartner(camp))
                        BattleDataManager.Instance.SendAddBuffIcon(beAttackedEntiy.ID, buffData.BuffCfgId, buffData.BeginBufTime, buffData.EndBufTime, 1);
                }
            } 
            //全局buff处理
            CAMP_TYPE campType = beAttackedEntiy.CampComponent.CampType;
            if(statusCfg.GlobalFlag == BattleConst.GLOBAL_BUFF_FLAG)
            {
                GlobalBuffSingletonComponent globalBuff = attack.World.GetSingletonComp<GlobalBuffSingletonComponent>();
                if (campType == CAMP_TYPE.CampAttack && !globalBuff.AtkGlobalBuffDatas.ContainsKey(buffCfgId))
                {
                    globalBuff.AtkGlobalBuffDatas.Add(buffCfgId, 1);
                }
                else if (campType == CAMP_TYPE.CampDef && !globalBuff.DefGlobalBuffDatas.ContainsKey(buffCfgId))
                {
                    globalBuff.DefGlobalBuffDatas.Add(buffCfgId, 1);
                }
            }
            return true;
        } 
        
        /// <summary>
        /// 组件移除buff
        /// </summary> 
        public static void CompentRemoveBuff(BuffComponent buffCom, BuffData buffData)
        {
            BattleLog.Log("time:"+ buffCom.World.CurTime + " CompentRemoveBuff entityId:" + buffCom.Entity.ID + "  buff id " + buffData.BuffAutoId +" buff cfgid : " + buffData.BuffCfgId );

            RemoveBuffEffects(buffCom, buffData);
            if (buffCom.BuffDatas.TryGetValue(buffData.BuffCfgId,out var buffDatas))
            {
                buffDatas.Remove(buffData);
                BattleCache.PushBuffData(buffData);
            }
        }

        private static void RemoveBuffEffects(BuffComponent buffCom, BuffData buff)
        {
            SkillStatusCfg cfg = BattleCfgManager.SkillStatusColl.GetDataById(buff.BuffCfgId);
            if (cfg == null)
                return;
            if (cfg.BuffGroup != 0)
            {
                if (!HasBuffEffect(buffCom, buff.BuffAutoId))
                    return;
                _RemoveTriigerDataByAutoId(buff.BuffAutoId, buffCom.Entity);
            }
            if (cfg.Effect == null)
                return;
            JInt count = cfg.Effect.Count;
            for (int i = 0; i < count; i++)
            {
                JInt effect = cfg.Effect[i];
                switch (effect)
                {
                    case 22:
                        buffCom.Entity.RemoveComp<MagnetComponent>();
                        break;
                    case 10001:
                        RemoveSkillGroupMap(cfg.EffectParam[i], buff.SkillId, buffCom.Entity);
                        break;
                }
            }
          
        }

         //额外增加伤害
        private static JLong ExtraAttackHurt(EntityBase attackEntity, EntityBase beAttackedEntity, JLong newHurt, SkillStatusCfg statusCfg,BuffData buffData, ref HURT_TYPE hurtType,out bool isBreak)
        {
            isBreak = false;
            if (buffData.SkillId != 0)
            {
                SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(buffData.SkillId);
                SkillWeaponCfg skillWeaponCfg = SkillUtils.DoSkillWeaponEff(attackEntity, skillCfg.Skill, SkillWeaponWrapId.ChangeHurtPer, out List<int> cfgParams);
                if (skillWeaponCfg != null)
                {
                    newHurt = (JLong)(newHurt * (1 + cfgParams[0] / 1000f));
                }
            }
            // bool isInStatus = attackEntity.StatusComponent.GetStatus(BuffSpecialTag.Rage);
            // if (isInStatus)
            // {
            //     SkillStatusCfg statusCfg2 = BuffUtils.GetStatusFromSpecialTag(attackEntity, BuffSpecialTag.Rage);
            //     if (statusCfg2 != null)
            //     {
            //         JLong hurt = (long)(newHurt * statusCfg2.StatusDmg[0] / 1000f);
            //         HurtBlood(ref hurt, 0, attackEntity, beAttackedEntity, HURT_TYPE.NORMAL,0,statusCfg.Id,false);
            //     }
            // }
            //
            // isInStatus = attackEntity.StatusComponent.GetStatus(BuffSpecialTag.FixMonster);
            // if (isInStatus)
            // {
            //     SkillStatusCfg statusCfg2 = BuffUtils.GetStatusFromSpecialTag(attackEntity, BuffSpecialTag.FixMonster);
            //     if (statusCfg2 != null && BattleUtils.IsMonster(beAttackedEntity.CampComponent) && !BattleUtils.IsBoss(beAttackedEntity))
            //     {
            //         JLong hurt = (long)(newHurt * statusCfg2.StatusDmg[0] / 1000f);
            //         newHurt = newHurt + hurt;
            //     }
            // }
            
            // isInStatus = attackEntity.StatusComponent.GetStatus(BuffSpecialTag.FixBoss);
            // if (isInStatus)
            // {
            //     SkillStatusCfg statusCfg2 = BuffUtils.GetStatusFromSpecialTag(attackEntity, BuffSpecialTag.FixBoss);
            //     if (statusCfg2 != null && BattleUtils.IsBoss(beAttackedEntity))
            //     {
            //         JLong hurt = (long)(newHurt * statusCfg2.StatusDmg[0] / 1000f);
            //         newHurt = newHurt + hurt;
            //     }
            // }
            //
            bool isInStatus = attackEntity.StatusComponent.GetStatus(BuffSpecialTag.FatalDamage);
            if (isInStatus)
            {
                SkillStatusCfg statusCfg2 = BuffUtils.GetStatusFromSpecialTag(attackEntity, BuffSpecialTag.FatalDamage);
                if (statusCfg2 != null)
                {
                    long total = BattleCalcUtils.GetAllAttrVal(beAttackedEntity, AttributeType.Hp);
                    float percent = beAttackedEntity.LifeComponent.LifeHP * 1.0f / total;
                    if (percent * 1000 < statusCfg2.StatusDmg[0])
                    {
                        JLong hurt = (long)(newHurt * statusCfg2.StatusDmg[1] / 1000f);
                        newHurt = newHurt + hurt;
                    }
                }
            }
            
            return newHurt;
        }

        //计算一个buff的所有状态伤害
        private static JLong CalcBuffStateHurt(EntityBase entity,EntityBase beEntity,BuffSpecialTag specialTag,BuffData buffData,bool isRemove = true)
        { 
            BuffComponent buffComp = beEntity.BuffComponent;
            List<int> buffIds = buffComp.BuffDatas.Keys;
            JLong hurt = 0;
            for(int i=0;i<buffIds.Count;i++)
            {
                JInt buffId = buffIds[i];
                List<BuffData> buffDatas = buffComp.BuffDatas[buffId];
                if(buffDatas.Count == 0)
                    continue;
                List<int> effects = new List<int>() { 1, 1, 0 };
                for (int c = 0;c<buffDatas.Count;c++)
                {
                    BuffData data = buffDatas[c];
                    SkillStatusCfg tempCfg = BattleCfgManager.SkillStatusColl.GetDataById(data.BuffCfgId);
                    if(tempCfg.SpecialTag == null)
                        continue;
                    BuffSpecialTag state = (BuffSpecialTag)tempCfg.SpecialTag[0];
                    if(state == specialTag)
                    {
                        JLong resultTime = data.EndBufTime - data.BeginBufTime;
                        JInt interval = tempCfg.Interval;
                        JInt effect = (int)(1f * resultTime/interval);
                        effect = effect * tempCfg.EffectParam[0][2];
                        effects[2] = effect;
                        HURT_TYPE hurtType = HURT_TYPE.NORMAL;
                        JLong appendHurt = 0;
                        hurt += BattleCalcUtils.GetHurt(entity,beEntity,effects,tempCfg.SpecialTag,0, buffData, ref hurtType,ref appendHurt, tempCfg.EffectParam[0][0]);
                        //立即结束流血效果
                        if(isRemove)
                            data.BuffState = BUFF_STATE.Finish;
                    }
                }
            }
            return hurt;
        }

        private static void ClearBuffState(EntityBase entity, BuffSpecialTag specialTag)
        {
            BuffComponent buffComp = entity.BuffComponent;
            List<int> buffIds = buffComp.BuffDatas.Keys;
            for (int i = 0; i < buffIds.Count; i++)
            {
                JInt buffId = buffIds[i];
                List<BuffData> buffDatas = buffComp.BuffDatas[buffId];
                if (buffDatas.Count == 0)
                    continue;
                for (int c = 0; c < buffDatas.Count; c++)
                {
                    BuffData data = buffDatas[c];
                    SkillStatusCfg tempCfg = BattleCfgManager.SkillStatusColl.GetDataById(data.BuffCfgId);
                    if (tempCfg.SpecialTag == null || data.BuffState == BUFF_STATE.Finish)
                        continue;
                    BuffSpecialTag state = (BuffSpecialTag)tempCfg.SpecialTag[0];
                    if (state == specialTag)
                        data.BuffState = BUFF_STATE.Finish;
                }
            }
        }

        //获取当前buff状态的层数
        private static JInt GetBuffStateCount(EntityBase entity,BuffSpecialTag specialTag)
        {
            JInt buffIndex = 0;
            BuffComponent buffComp = entity.BuffComponent;
            List<int> buffIds = buffComp.BuffDatas.Keys;
            for(int i=0;i<buffIds.Count;i++)
            {
                JInt buffId = buffIds[i];
                List<BuffData> buffDatas = buffComp.BuffDatas[buffId];
                if(buffDatas.Count == 0)
                    continue;
                for(int c = 0;c<buffDatas.Count;c++)
                {
                    BuffData data = buffDatas[c];
                    SkillStatusCfg tempCfg = BattleCfgManager.SkillStatusColl.GetDataById(data.BuffCfgId);
                    if(tempCfg.SpecialTag == null || data.BuffState == BUFF_STATE.Finish)
                        continue;
                    BuffSpecialTag state = (BuffSpecialTag)tempCfg.SpecialTag[0];
                    if(state == specialTag)
                        buffIndex+=1;
                }
            }
            return buffIndex;
        }

        public static bool IsInSecondDistance(EntityBase entity, BuffData buffData, WorldBase world)
        {
            if (buffData.TrapEntityId > 0)
                return true;
            SkillStatusCfg statusCfg = BattleCfgManager.SkillStatusColl.GetDataById(buffData.BuffCfgId);
            if (statusCfg.EffectTrigger != (int)BUFF_TRIGGER_TYPE.AtOnce)
                return true;
            SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(buffData.SkillId);
            if (skillCfg == null)
                return true;
            EntityBase attackEntity = world.GetEntity(buffData.UseEntityId);
            if (!BattleUtils.IsLifeBody(attackEntity))
                return true;
            AttackComponent atkComp = attackEntity.AttackComponent;
            float raduis = 1f;
            if (attackEntity.CollisionComponent != null)
            {
                raduis = attackEntity.CollisionComponent.Radius.AsFloat();
            }
            float extradis = atkComp.AttackRange.AsFloat() + BattleUtils.GridToWorld(atkComp.OffAtkDis).AsFloat();
            if (entity.ID == attackEntity.ID)
                return true;
            if (!BattleUtils.IsCollision(entity, attackEntity, extradis > raduis ? extradis - raduis : 0f))
            {
                return false;
            }
            return true;
        }
    }
}
