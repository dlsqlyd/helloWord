using System;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Slot.Game;

namespace BGame.Battle
{
    /// <summary>
    /// 用于方战斗的计算公式
    /// </summary>
    public static class BattleCalcUtils
    {
        // 属性千分比倍率基数
        public const int AttributeRateBase = 1000;

         /// <summary>
        /// 战斗内通用随机值
        /// </summary> 
        public static JInt GetRandom(WorldBase world, long effectVal = 0,long effectVal1 = 0)
        {
            JLong curTime = world.CurTime;
            JLong frameCount = world.FrameCount;
            JLong randomBase = (long)((curTime + (curTime * effectVal) + frameCount + (frameCount * effectVal1) + effectVal + effectVal1) * Math.PI);
            //world.CurTime * buffData.BuffAutoId + world.FrameCount + buffData.BuffCfgId
            return (int)(randomBase % 1000);
        }

        //----------------------------------新的公式--------------------------------//
        //拿到所有模块的某个属性
        public static JLong GetAllAttrVal(EntityBase entity,AttributeType attribute,bool isBuff = true)
        {
            AttrComponent attrComp = entity.AttrComponent;
            if(attrComp == null)
                return 0;
            JLong val = AttrManager.GetAllAttrVal(attrComp,attribute,isBuff);
            // bool isInStatus = entity.StatusComponent.GetStatus(BuffSpecialTag.Greed);
            // if (isInStatus)
            // {
            //     SkillStatusCfg statusCfg = BuffUtils.GetStatusFromSpecialTag(entity, BuffSpecialTag.Greed);
            //     if (statusCfg == null)
            //         return val;
            //     int accNum = 0;
            //     if (entity.BondComponent.BondDatas.ContainsKey((int)BondType.Greed))
            //         accNum = entity.BondComponent.BondDatas[(int)BondType.Greed].AccumulateCount;
            //     accNum = accNum > 150 ? 150 : accNum;
            //     if (attribute == AttributeType.Hp)
            //     {
            //         val = val + (long)(val * statusCfg.StatusDmg[0] * accNum / 1000f);
            //     }
            //
            //     if (attribute == AttributeType.AdDmg)
            //     {
            //         val = val + (long)(val * statusCfg.StatusDmg[1] * accNum / 1000f);
            //     }
            //
            //     防御属性加成逻辑已废弃。
            //     if (attribute == AttributeType.AdDr)
            //     {
            //         val = val + (long)(val * statusCfg.StatusDmg[2] * accNum / 1000f);
            //     }
            // }
            return val;
        }

        public static JLong GetAttrVal(EntityBase entity,AttributeType attribute,bool isBuff = true)
        {
            if(!BattleUtils.IsLifeBodyEx(entity))
                return 0;
            AttrComponent attrComp = entity.AttrComponent;
            JLong allVal = 0;
            if(attrComp.AttrAllDatas.TryGetValue(attribute,out Attribute attr))
                allVal = attr.GetValue();
            return allVal;
        }

        public static JLong GetAllAttrPer(EntityBase entity,AttributeType attribute,bool isBuff = true)
        {
            if(!BattleUtils.IsLifeBodyEx(entity))
                return 0;
            AttrComponent attrComp = entity.AttrComponent;
            JLong allVal = 0;
            if(attrComp.AttrAllDatas.TryGetValue(attribute,out Attribute attr))
                allVal = attr.GetValue();
            return allVal;
        }

        public static JLong GetAllAttrAllPer(EntityBase entity,AttributeType attribute,bool isBuff = true)
        {
            if(!BattleUtils.IsLifeBodyEx(entity))
                return 0;
            AttrComponent attrComp = entity.AttrComponent;
            JLong allVal = 0;
            if(attrComp.AttrAllDatas.TryGetValue(attribute,out Attribute attr))
                allVal = attr.GetValue();;
            return allVal;
        }

        /// 最终造成的伤害
        public static JLong GetHurt(EntityBase atkEntity,EntityBase beAtkEntity, List<int> effects, List<int> specialTag,int effectAdd,BuffData buffData,ref HURT_TYPE hurtType,ref JLong appendHurt, int hurtParam)
        {
            JInt origeEffct = effects[2];
            //伤害段数
            JInt effect = origeEffct + effectAdd;
            hurtType = HURT_TYPE.NORMAL;
            appendHurt = 0;
            JLong atkval = GetAllAttrVal(atkEntity, AttributeType.AdDmg);        //攻击力
            // 防御属性已废弃，伤害不再经过防御减免。
            atkval = (JLong)(Math.Max(atkval, 1) * (effect / 1000f));
            StatusComponent statusComp = atkEntity.StatusComponent;
            // if(specialTag != null)
            // {
            //     if(specialTag.Contains((int)BuffSpecialTag.Poisoning)
            //     || specialTag.Contains((int)BuffSpecialTag.Firing)
            //     || specialTag.Contains((int)BuffSpecialTag.Bleed))
            //     {
            //         
            //         if (IsDotHurt(specialTag))
            //             hurtType = HURT_TYPE.DOT;
            //         JLong stateHurt =  GetStateHurt(atkEntity,beAtkEntity,atkval,effect);
            //         //流血伤害
            //         if(specialTag.Contains((int)BuffSpecialTag.Bleed))
            //             ListenerUtils.CheckListener(ListenerType.BleedChangeHurt, beAtkEntity, atkEntity, ref stateHurt);
            //         return stateHurt;
            //     }
            // }
            //暴击计算
            JLong critPer = GetCritValue(atkEntity,beAtkEntity);
            SkillStatusCfg normalAtkExtraCritCfg = null;//普通攻击额外暴击
            if (buffData != null && BattleUtils.IsNormalSkill(atkEntity, buffData.SkillId))
            {
                SkillStatusCfg statusCfg = BuffUtils.GetStatusFromSpecialTag(atkEntity, BuffSpecialTag.NormalAtkExtraCrit);
                if (statusCfg?.StatusDmg != null && statusCfg.StatusDmg.Count >= 2)
                {
                    normalAtkExtraCritCfg = statusCfg;
                    critPer = Math.Max(Math.Min(critPer + statusCfg.StatusDmg[0], 1000), 0);
                }
            }
            JInt weight = GetRandom(atkEntity.World, atkEntity.ID * 17, beAtkEntity.ID * 111);
            bool isCritPer = weight <= critPer;
            JLong adDmgPer = GetAllAttrVal(atkEntity, AttributeType.AdDmgPer);   //自身增伤
            JLong beAdDmgResist = GetAllAttrVal(beAtkEntity, AttributeType.AdDmgResist); //敌人减伤
            //暴击计算
            float critPerval = 1;
            if (!isCritPer && atkEntity.StatusComponent.GetStatus(BuffSpecialTag.CirtFixed) && !beAtkEntity.AttackComponent.BeAtkHistory.ContainsKey(atkEntity.ID))
            {
                isCritPer = true;
            }
            //计算暴击伤害
            if(isCritPer)
            {
                hurtType = HURT_TYPE.CRIT;
                critPerval = normalAtkExtraCritCfg != null ? normalAtkExtraCritCfg.StatusDmg[1] / 1000f : CritDamagePer(atkEntity,beAtkEntity);
                ListenerUtils.CheckListener(ListenerType.SkillCirt, atkEntity, beAtkEntity);
                ListenerUtils.CheckListener(ListenerType.BeCirt, beAtkEntity, atkEntity);
            }

            JLong val = (long)(atkval * critPerval * Math.Max(1f + (adDmgPer - beAdDmgResist) / 1000f, 0.05f));
            
            //弃用的属性
            // if (hurtParam == 1)//神圣伤害
            // {
            //     JLong godDmgPer = GetAllAttrVal(atkEntity, AttributeType.GodAtkAdd);   //自身神圣增伤
            //     JLong beGodDmgResist = GetAllAttrVal(beAtkEntity, AttributeType.GodAtkReduce); //敌人神圣减伤
            //     val = (long)(val * Math.Max(1f + (godDmgPer - beGodDmgResist) / 1000f, 0.1f));
            // }
            // else if (hurtParam == 6)//电击伤害
            // {
            //     JLong ELEDmgPer = GetAllAttrVal(atkEntity, AttributeType.ELEAtkAdd);   //自身电击增伤
            //     JLong ELEGodDmgResist = GetAllAttrVal(beAtkEntity, AttributeType.ELEAtkReduce); //敌人电击减伤
            //     val = (long)(val * Math.Max(1f + (ELEDmgPer - ELEGodDmgResist) / 1000f, 0.1f));
            // }
            // else if (hurtParam == 7)//火焰伤害
            // {
            //     JLong fireDmgPer = GetAllAttrVal(atkEntity, AttributeType.FireAtkAdd);   //自身火焰增伤
            //     JLong fireGodDmgResist = GetAllAttrVal(beAtkEntity, AttributeType.FireAtkReduce); //敌人火焰减伤
            //     val = (long)(val * Math.Max(1f + (fireDmgPer - fireGodDmgResist) / 1000f, 0.1f));
            // }

            //职业属性加成
            val = GetProfessionHurt(atkEntity, beAtkEntity, val);

            if (isCritPer)
            {
                bool isInStatus = atkEntity.StatusComponent.GetStatus(BuffSpecialTag.CritStreng);
                if (isInStatus)
                {
                    SkillStatusCfg statusCfg2 =
                        BuffUtils.GetStatusFromSpecialTag(atkEntity, BuffSpecialTag.CritStreng);
                    if (statusCfg2 != null)
                    {
                        JLong atkNum = GetAllAttrVal(atkEntity, AttributeType.AdDmg);
                        JLong newval = (long)(atkNum * statusCfg2.StatusDmg[0] / 1000f);
                        BuffUtils.HurtBlood(ref newval, 0, atkEntity, beAtkEntity, HURT_TYPE.NORMAL,0,statusCfg2.Id,false);
                    }
                }
                
                isInStatus = beAtkEntity.StatusComponent.GetStatus(BuffSpecialTag.Focus);
                if (isInStatus)
                {
                    SkillStatusCfg statusCfg2 = BuffUtils.GetStatusFromSpecialTag(beAtkEntity, BuffSpecialTag.Focus);
                    if (statusCfg2 != null)
                    {
                        JLong atkNum = GetAllAttrVal(beAtkEntity, AttributeType.AdDmg);
                        JLong newval = (long)(atkNum * statusCfg2.StatusDmg[0] / 1000f);
                        BuffUtils.AddHP(newval, beAtkEntity);
                    }
                }
            }

            if (IsDotHurt(specialTag))
                hurtType = HURT_TYPE.DOT;
            return val;
        }

        /// <summary>
        /// 根据伤害来源职业，应用攻击方职业增伤与目标对应职业减伤。
        /// </summary>
        public static JLong GetProfessionHurt(EntityBase atkEntity, EntityBase beAtkEntity, JLong hurt)
        {
            if (!TryGetProfessionAttributeTypes(atkEntity.CampComponent.Profession, out AttributeType damageType, out AttributeType resistType))
                return hurt;

            JLong damageAdd = GetAllAttrVal(atkEntity, damageType);
            JLong damageResist = GetAllAttrVal(beAtkEntity, resistType);
            return (JLong)(hurt * (Math.Max(1000 + (damageAdd - damageResist), 100) / 1000f));
        }

        // 获取职业对应的增伤与减伤属性类型
        public static bool TryGetProfessionAttributeTypes(PROFESSION_TYPE profession, out AttributeType damageType, out AttributeType resistType)
        {
            switch (profession)
            {
                case PROFESSION_TYPE.Warrior:
                    damageType = AttributeType.WarriorDmg;
                    resistType = AttributeType.WarriorRes;
                    return true;
                case PROFESSION_TYPE.Mage:
                    damageType = AttributeType.MageDmg;
                    resistType = AttributeType.MageRes;
                    return true;
                case PROFESSION_TYPE.Shooter:
                    damageType = AttributeType.ShooterDmg;
                    resistType = AttributeType.ShooterRes;
                    return true;
                case PROFESSION_TYPE.Summon:
                    damageType = AttributeType.SummonDmg;
                    resistType = AttributeType.SummonRes;
                    return true;
                case PROFESSION_TYPE.Control:
                    damageType = AttributeType.ControlDmg;
                    resistType = AttributeType.ControlRes;
                    return true;
                default:
                    damageType = default;
                    resistType = default;
                    return false;
            }
        }

        public static bool IsDotHurt(List<int> specialTag)
        {
            if (specialTag == null)
                return false;
            foreach(int i in specialTag)
            {
                if (i == (int)BuffSpecialTag.Poisoning || i == (int)BuffSpecialTag.Firing || i == (int)BuffSpecialTag.Bleed)
                    return true;
            }
            return false;
        }
    

        //获取命中率
        public static JLong GetHitValue(EntityBase entity,EntityBase BeEntity)
        {
            JLong Hit = GetAllAttrVal(entity,AttributeType.Hit);
            JLong miss = GetAllAttrVal(BeEntity,AttributeType.Miss);
            JLong hitValPer = Math.Max(Hit - miss, 50);
            return hitValPer;
        }
        
        //主动技能冷却缩短
        public static JInt GetSkillCDTime(EntityBase entity,long skillTime)
        {
            JLong time = GetAllAttrVal(entity,AttributeType.GeneralSpeed);
            JInt skillTimeCd = (int)(skillTime / Math.Max(1f + time/1000f,0.5f));
            return skillTimeCd;
        }

        /// 暴击率千分比
        public static JLong GetCritValue(EntityBase entity,EntityBase beEntity)
        {  
            JLong adCritVal = GetAllAttrVal(entity,AttributeType.AdCrit);
            JLong adCritResVal = GetAllAttrVal(beEntity,AttributeType.AdCritRes);
            return Math.Max(adCritVal-adCritResVal,0);
        }

     
        //暴击倍率计算
        public static float CritDamagePer(EntityBase atkEntity,EntityBase beAtkEntity)
        {
            JLong critDmg = GetAllAttrVal(atkEntity, AttributeType.CritDmg);
            JLong critDmgRes = GetAllAttrVal(beAtkEntity, AttributeType.CritDmgRes);
            return Math.Max(1.5f+((critDmg - critDmgRes)/1000f),1.5f);
        }

        //移动速度
        public static float GetMoveSpeed(EntityBase entity)
        { 
            float speed = BattleUtils.GridToWorld(GetAllAttrVal(entity,AttributeType.MoveSpd)).AsFloat();
            return speed;
        }

        public static float GetMoveSpeed(AttrComponent attrComp)
        { 
            float speed = BattleUtils.GridToWorld(AttrManager.GetAllAttrVal(attrComp,AttributeType.MoveSpd)).AsFloat();
            return speed;
        }
        
        public static float GetAtkSpeed(AttrComponent attrComp)
        { 
            float speed = AttrManager.GetAllAttrVal(attrComp,AttributeType.AtkSpeed) / 1000f;
            return speed;
        }

        /// <summary>
        /// 获取相对初始攻速的安全倍率。
        /// ID 创建或配置缺失时初始攻速可能为 0，直接相除会产生 NaN/Infinity，
        /// 随后同时污染技能 CD 和 Spine 动画时间，因此非法值统一回退为正常倍率 1。
        /// </summary>
        public static float GetAtkSpeedScale(AttrComponent attrComp, float initAtkSpeed)
        {
            if (attrComp == null || initAtkSpeed <= 0 ||
                float.IsNaN(initAtkSpeed) || float.IsInfinity(initAtkSpeed))
                return 1f;

            float currentAtkSpeed = GetAtkSpeed(attrComp);
            float scale = currentAtkSpeed / initAtkSpeed;
            if (scale <= 0 || float.IsNaN(scale) || float.IsInfinity(scale))
                return 1f;
            return scale;
        }

        //技能回血
        public static JLong GetSkillHP(EntityBase entity,long val,int effect)
        {
            JLong healEffect = GetAllAttrVal(entity,AttributeType.HealEffect);
            JLong addHP = (long)(val * (effect/1000f) * Math.Max(1f+healEffect/1000f,0));
            return addHP;
        }
        
        ///每秒生命回复
        public static JInt GetRestoreHP(EntityBase entity)
        { 
            JLong hpRecover = (long)(GetAllAttrVal(entity,AttributeType.HealEffect) / 1000f);
            return (int)hpRecover;
        }

        //流血、中毒、燃烧伤害
        public static JLong GetStateHurt(EntityBase entity,EntityBase beEntity,long adDmg,int buffHurt)
        {
            // "max（∑攻击,1）*（buff伤害/1000）
            // *max（（1+（自身竞技场增伤-目标竞技场减伤）/1000），0.25）
            // *max（1+（自身最终增伤-目标最终减伤）/1000，0.25）"
            JLong adDmgPer = GetAllAttrVal(entity, AttributeType.AdDmgPer);
            JLong adDmgResist = GetAllAttrVal(beEntity, AttributeType.AdDmgResist);
            JLong val = (long)(Math.Max(adDmg, 1) * buffHurt/1000f
            * Math.Max((1f+ (adDmgPer - adDmgResist)/1000f),0.25f));
            return val;
        }

        //获取关卡英雄战力
        public static JLong GetLevelPower(EntityBase entity)
        {
            if (entity == null || entity.HeroComponent == null)
                return 0;

            PROFESSION_TYPE profession = entity.CampComponent == null ? PROFESSION_TYPE.Default : entity.CampComponent.Profession;
            return GetLevelPower(entity.AttrComponent, entity.HeroComponent.Quality, profession, AttributeRateBase);
        }

        // 使用基础属性和HeroMerge倍率计算关卡战力
        public static JLong GetLevelPower(AttrComponent attrComponent, int boardQuality, PROFESSION_TYPE profession, int attributeRate)
        {
            return GetLevelPower(attrComponent, boardQuality, profession, attributeRate, 0, 0);
        }

        // 使用基础属性、HeroMerge倍率和星级攻击倍率计算关卡战力
        // 英雄自身品质当前默认是0，棋盘品质由HeroMerge提供
        public static JLong GetLevelPower(AttrComponent attrComponent, int boardQuality, PROFESSION_TYPE profession,
            int attributeRate, int star, int starRate, int heroQuality = 0)
        {
            if (attrComponent == null || attributeRate <= 0)
                return 0;

            ConstCfg powerAttributes1Cfg = BattleCfgManager.ConstColl?.GetDataById((int)ConstCfgId.powerAttributes1);
            ConstCfg powerAttributes2Cfg = BattleCfgManager.ConstColl?.GetDataById((int)ConstCfgId.powerAttributes2);
            ConstCfg powerAttributes3Cfg = BattleCfgManager.ConstColl?.GetDataById((int)ConstCfgId.powerAttributes3);
            List<int> powerAttributes1 = powerAttributes1Cfg?.ValueList;
            List<int> powerAttributes2 = powerAttributes2Cfg?.ValueList;
            List<int> powerAttributes3 = powerAttributes3Cfg?.ValueList;
            const int powerAttributes2Count = 8;
            int boardQualityIndex = boardQuality - 1;

            if (powerAttributes1 == null || heroQuality < 0 || heroQuality >= powerAttributes1.Count ||
                powerAttributes2 == null || powerAttributes2.Count < powerAttributes2Count ||
                powerAttributes3 == null || boardQualityIndex < 0 || boardQualityIndex >= powerAttributes3.Count)
            {
                BattleLog.LogError("GetLevelPower config is invalid");
                return 0;
            }

            long atkValue = GetLevelPowerAttribute(attrComponent, AttributeType.AdDmg, attributeRate);
            atkValue = ApplyHeroStarAttackRate(atkValue, AttributeType.AdDmg, star, starRate);
            long atkSpeedValue = GetLevelPowerAttribute(attrComponent, AttributeType.AtkSpeed, attributeRate);
            long hitValue = GetLevelPowerAttribute(attrComponent, AttributeType.Hit);
            long generalSpeedValue = GetLevelPowerAttribute(attrComponent, AttributeType.GeneralSpeed);
            long adCritValue = GetLevelPowerAttribute(attrComponent, AttributeType.AdCrit);
            long critDmgValue = GetLevelPowerAttribute(attrComponent, AttributeType.CritDmg);
            long adDmgPerValue = GetLevelPowerAttribute(attrComponent, AttributeType.AdDmgPer);
            long professionDmgValue = GetLevelPowerProfessionDmg(attrComponent, profession);

            try
            {
                decimal atkSpeedPer = 1 + atkSpeedValue / 1000m * powerAttributes2[1] / 1000m;
                decimal attrPer = 1m + hitValue / 1000m * powerAttributes2[2] / 1000m +
                                  generalSpeedValue / 1000m * powerAttributes2[3] / 1000m +
                                  adCritValue / 1000m * powerAttributes2[4] / 1000m +
                                  critDmgValue / 1000m * powerAttributes2[5] / 1000m +
                                  adDmgPerValue / 1000m * powerAttributes2[6] / 1000m +
                                  professionDmgValue / 1000m * powerAttributes2[7] / 1000m;
                // 每一段分别向上取整，避免后续倍率吞掉前一段的小数进位
                long basePower = (long)decimal.Ceiling(powerAttributes2[0] / 1000m * atkValue * atkSpeedPer);
                long specialPower = (long)decimal.Ceiling(basePower * attrPer);
                decimal qualityPer = powerAttributes3[boardQualityIndex] / 1000m + powerAttributes1[heroQuality] / 1000m;
                return (JLong)(long)decimal.Ceiling(specialPower * qualityPer);
            }
            catch (OverflowException exception)
            {
                BattleLog.LogError($"GetLevelPower overflow: {exception}");
                return 0;
            }
        }

        // 获取关卡战力属性值
        private static long GetLevelPowerAttribute(AttrComponent attrComponent, AttributeType attributeType)
        {
            return AttrManager.GetAllAttrVal(attrComponent, attributeType, false);
        }

        // 按HeroMerge千分比缩放生命、攻击和攻击速度
        private static long GetLevelPowerAttribute(AttrComponent attrComponent, AttributeType attributeType,
            int attributeRate)
        {
            long attributeValue = GetLevelPowerAttribute(attrComponent, attributeType);
            return ApplyHeroMergeAttributeRate(attributeValue, attributeType, attributeRate);
        }

        public static bool IsBaseAttribute(AttributeType attributeType)
        {
            return attributeType == AttributeType.Hp ||
                   attributeType == AttributeType.AdDmg ||
                   attributeType == AttributeType.AtkSpeed;
        }

        // 按HeroMerge倍率缩放指定属性类型
        public static long ApplyHeroMergeAttributeRate(long attributeValue, AttributeType attributeType, int attributeRate)
        {
            if (!IsBaseAttribute(attributeType))
                return attributeValue;

            return ScaleAttributeByRate(attributeValue, attributeRate);
        }

        // 按HeroMerge倍率缩放指定AttributeId
        public static long ApplyHeroMergeAttributeRate(long attributeValue, int attributeId, int attributeRate)
        {
            if (attributeId % 10 != 0 || !IsBaseAttribute((AttributeType)(attributeId / 10)))
                return attributeValue;

            return ScaleAttributeByRate(attributeValue, attributeRate);
        }

        // 按英雄星级倍率缩放攻击力
        public static long ApplyHeroStarAttackRate(long attributeValue, AttributeType attributeType, int star,
            int starRate)
        {
            if (attributeType != AttributeType.AdDmg || star <= 0 || starRate <= 0)
                return attributeValue;

            long totalRate = AttributeRateBase + (long)star * starRate;
            return ScaleAttributeByRate(attributeValue, totalRate);
        }

        // 按英雄星级倍率缩放指定AttributeId的攻击力
        public static long ApplyHeroStarAttackRate(long attributeValue, int attributeId, int star, int starRate)
        {
            if (attributeId != (int)AttributeType.AdDmg * 10)
                return attributeValue;

            return ApplyHeroStarAttackRate(attributeValue, AttributeType.AdDmg, star, starRate);
        }

        // 按千分比倍率缩放属性值
        private static long ScaleAttributeByRate(long attributeValue, long attributeRate)
        {
            if (attributeRate <= 0 || attributeRate == AttributeRateBase)
                return attributeValue;

            long quotient = attributeValue / AttributeRateBase;
            long remainder = attributeValue % AttributeRateBase;
            return quotient * attributeRate + remainder * attributeRate / AttributeRateBase;
        }

        //获取关卡战力使用的职业伤害加成
        private static long GetLevelPowerProfessionDmg(AttrComponent attrComponent, PROFESSION_TYPE profession)
        {
            return TryGetProfessionAttributeTypes(profession, out AttributeType damageType, out _)
                ? GetLevelPowerAttribute(attrComponent, damageType)
                : 0;
        }

        //获取当前entity战力
        public static JLong GetPower(EntityBase entity)
        { 
            JLong hp = GetAllAttrVal(entity,AttributeType.Hp,false);
            JLong atk = GetAllAttrVal(entity,AttributeType.AdDmg,false);

            JLong miss = GetAllAttrVal(entity,AttributeType.Miss,false);
            JLong hit = GetAllAttrVal(entity,AttributeType.Hit,false);
            JLong speed = GetAllAttrVal(entity,AttributeType.GeneralSpeed,false);
            JLong adCrit = GetAllAttrVal(entity,AttributeType.AdCrit,false);
            JLong adCritRes = GetAllAttrVal(entity,AttributeType.AdCritRes,false);
            JLong adDmgPer = GetAllAttrVal(entity,AttributeType.AdDmgPer,false);
            JLong adDmgResist = GetAllAttrVal(entity,AttributeType.AdDmgResist,false);
            JLong healEffect = GetAllAttrVal(entity,AttributeType.HealEffect,false);

            // 战力属性第二部分
            JLong critDmgRes = GetAllAttrVal(entity,AttributeType.CritDmgRes,false);
            JLong critDmg = GetAllAttrVal(entity,AttributeType.CritDmg,false);

            double powerV1 = hp + atk * 50;
            double powerV2 = (miss + hit + speed + adCrit + adCritRes + adDmgPer + adDmgResist +
                             healEffect) / 333.3d;
            double powerV3 = (critDmgRes + critDmg) / 1000d;
            double powerTotal = powerV1 * (1 + powerV2 + powerV3);
            JLong power = (long)powerTotal;

            return power;
        }

        public static JLong GetPower(IDictionary<int, long> value, bool recalAttr = true)
        {
            if (value == null)
                return 0;

            if (recalAttr)
            {
                RecalculatelAttrs(value);
            }

            value.TryGetValue((int)AttributeType.Hp * 10, out var hp);
            value.TryGetValue((int)AttributeType.AdDmg * 10, out var atk);

            value.TryGetValue((int)AttributeType.Miss * 10, out var miss);
            value.TryGetValue((int)AttributeType.Hit * 10, out var hit);
            value.TryGetValue((int)AttributeType.GeneralSpeed * 10, out var speed);
            value.TryGetValue((int)AttributeType.AdCrit * 10, out var adCrit);
            value.TryGetValue((int)AttributeType.AdCritRes * 10, out var adCritRes);
            value.TryGetValue((int)AttributeType.AdDmgPer * 10, out var adDmgPer);
            value.TryGetValue((int)AttributeType.AdDmgResist * 10, out var adDmgResist);
            value.TryGetValue((int)AttributeType.HealEffect * 10, out var healEffect);

            // 战力属性第二部分
            value.TryGetValue((int)AttributeType.CritDmgRes * 10, out var critDmgRes);
            value.TryGetValue((int)AttributeType.CritDmg * 10, out var critDmg);

            double powerV1 = hp + atk * 50;
            double powerV2 = (miss + hit + speed + adCrit + adCritRes + adDmgPer + adDmgResist +
                                healEffect) / 333.3d;
            double powerV3 = (critDmgRes + critDmg) / 1000d;
            double powerTotal = powerV1 * (1 + powerV2 + powerV3);
            JLong power = (long)powerTotal;
            return power;
        }

        //获取额外属性的战力
        public static JLong GetExtraAttrs(IDictionary<int, long> value)
        {
            if(value == null)
                return 0;

            value.TryGetValue((int)AttributeType.Hp * 10 + 1,out var hp);
            value.TryGetValue((int)AttributeType.AdDmg * 10 + 1,out var atk);

            value.TryGetValue((int)AttributeType.Miss * 10 + 1,out var miss);
            value.TryGetValue((int)AttributeType.Hit * 10 + 1,out var hit);
            value.TryGetValue((int)AttributeType.GeneralSpeed * 10 + 1,out var speed);
            value.TryGetValue((int)AttributeType.AdCrit * 10 + 1,out var adCrit);
            value.TryGetValue((int)AttributeType.AdCritRes * 10 + 1,out var adCritRes);
            value.TryGetValue((int)AttributeType.AdDmgPer * 10 + 1,out var adDmgPer);
            value.TryGetValue((int)AttributeType.AdDmgResist * 10 + 1,out var adDmgResist);
            value.TryGetValue((int)AttributeType.HealEffect * 10 + 1,out var healEffect); 

            // 战力属性第二部分
            value.TryGetValue((int)AttributeType.CritDmgRes * 10 + 1,out var critDmgRes); 
            value.TryGetValue((int)AttributeType.CritDmg * 10 + 1,out var critDmg); 

            double powerV1 = hp + atk * 50;
            double powerV2 = (miss + hit + speed + adCrit + adCritRes + adDmgPer + adDmgResist +
                                healEffect) / 333.3d;
            double powerV3 = (critDmgRes + critDmg) / 1000d;
            double powerTotal = powerV1 * (1 + powerV2 + powerV3);
            JLong power = (long)powerTotal;
            return power;
        }

        // 重新计算属性
        public static void RecalculatelAttrs(IDictionary<int, long> attrs)
        {
            JInt start = (int)AttributeType.Hp;
            JInt end = (int)AttributeType.HealEffect;
            for (int attrType = start; attrType <= end; attrType++)
            {
                JInt id = attrType * 10;
                JInt id1 = attrType * 10 + 1;
                JInt id2 = attrType * 10 + 2;
                JInt id3 = attrType * 10 + 3;
                JInt id4 = attrType * 10 + 4;

                if (attrs.ContainsKey(id))
                {
                    attrs.TryGetValue(id1, out long id1Value);
                    attrs.TryGetValue(id2, out long id2Value);
                    attrs.TryGetValue(id3, out long id3Value);
                    attrs.TryGetValue(id4, out long id4Value);

                    // 如果属性计算公式有变化，这个地方需要同步改变
                    JLong val = (long)((id1Value * (1 + id2Value / 1000d) + id4Value * (1 + id2Value / 1000d)) * (1 + id3Value / 1000d));
                    attrs[id] = val;
                }
            }
        }

        // 获取所有属性  key:AttributeType   attrId = key*10
        public static Dictionary<int, long> GetAllAttrDic(EntityBase entity)
        {
            Dictionary<int, long> dic = new Dictionary<int, long>();
            JInt start = (int)AttributeType.Hp;
            JInt end = (int)AttributeType.HealEffect;
            for (int typ = start; typ <= end; typ++)
            {
                AttributeType attrType = (AttributeType)typ;
                //JLong baseVal = BattleCalcUtils.GetAttrVal(entity, attrType);
                //JLong baseValPer = BattleCalcUtils.GetAllAttrPer(entity, attrType);
                //JLong baseValAllPer = BattleCalcUtils.GetAllAttrAllPer(entity, attrType);
                JLong val = BattleCalcUtils.GetAllAttrVal(entity, attrType);
                JInt id = ((int)(attrType)) * 10;
                //JInt id1 = ((int)(attrType)) * 10 + 1;
                //JInt id2 = ((int)(attrType)) * 10 + 2;
                //JInt id3 = ((int)(attrType)) * 10 + 3;

                dic.Add(id, val);
                //dic.Add(id1, baseVal);
                //dic.Add(id2, baseValPer);
                //dic.Add(id3, baseValAllPer);
            }
            return dic;
        }
    }
}
