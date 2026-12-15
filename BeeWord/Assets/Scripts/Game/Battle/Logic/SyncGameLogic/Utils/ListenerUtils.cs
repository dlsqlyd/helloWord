using System.Collections.Generic; 
using Slot.Config; 

namespace BGame.Battle
{
    public static class ListenerUtils
    {
        private static JInt NO_EXCEL = -1;
        public static void Clear()
        {
         
        }

        public static void SetHeroList(List<EntityBase> heroList)
        {
          
        }
        //添加触发器
        public static void AddListener(int buffAutoId,int buffId, JInt listenerId, EntityBase beAttackedEntity,bool isTrigger = false)
        {
            ListenerComponent listenerComponent = beAttackedEntity.ListenerComponent;
            SkillTriggerCfg cfg = BattleCfgManager.SkillTriggerColl.GetDataById(listenerId);
            if (cfg == null)
            {
                BattleLog.LogError("===AddListener=== but cfg null listenerId = " + listenerId);
                return;
            }
            ListenerData data = BattleCache.GetListenerData();
            data.BuffAutoId = buffAutoId;
            data.BuffId = buffId;
            data.ListenCfgId = listenerId;
            data.LastTriggerTime = 0;//上次生效时间
            data.TriggerEntityId = 0; //触发者（针对最后一根稻草）
            listenerComponent.ListenerDatas.Add(data);
            if (isTrigger)
            { 
                CheckListener((ListenerType)cfg.CondType, beAttackedEntity, null);
            }
        }

        //移除触发器
        public static void RemoveListener(int buffAutoId, ListenerComponent listenerComponent)
        {
            List<ListenerData> listenerDatas = listenerComponent.ListenerDatas;
            JInt count = listenerDatas.Count;
            for (int i = count - 1; i >= 0; i--)
            {
                if(i >= listenerDatas.Count)
                    continue;
                ListenerData data = listenerDatas[i];
                if (data.BuffAutoId == buffAutoId)
                {
                    RemoveListenerEffect(listenerComponent.World, data);
                    listenerDatas.Remove(data);
                    BattleCache.PushListenerData(data);
                }
            }
        }

        public static bool CheckListener(ListenerType listenerType, EntityBase selfEntity, EntityBase triggerEntity)
        {
            JLong param = 0;
            JLong param1 = 0;
            return CheckListener(listenerType,selfEntity,triggerEntity,ref param,ref param1);
        }

        public static bool CheckHurtDamage(EntityBase selfEntity, EntityBase triggerEntity, int skillId,
            int damageBuffId)
        {
            SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillId);
            int skillGroupId = skillCfg != null ? skillCfg.Skill : 0;
            JLong param = 0;
            JLong param1 = 0;
            return CheckListener(ListenerType.HurtDamage, selfEntity, triggerEntity,
                ref param, ref param1, skillId, skillGroupId, damageBuffId);
        }

        public static bool CheckListener(ListenerType listenerType, EntityBase selfEntity, EntityBase triggerEntity,ref JLong param)
        { 
            JLong param1 = 0;
            return CheckListener(listenerType,selfEntity,triggerEntity,ref param,ref param1);
        }


        //检查是否触发 触发器 （到处打点）
        public static bool CheckListener(ListenerType listenerType, EntityBase selfEntity, EntityBase triggerEntity,ref JLong param,ref JLong param1)
        {
            return CheckListener(listenerType, selfEntity, triggerEntity, ref param, ref param1, 0, 0, 0);
        }

        private static bool CheckListener(ListenerType listenerType, EntityBase selfEntity, EntityBase triggerEntity,
            ref JLong param, ref JLong param1, int triggerSkillId, int triggerSkillGroupId, int damageBuffId)
        {
            if (!BattleUtils.IsLifeBody(selfEntity))
                return false;
            //子弹没有这个组件
            ListenerComponent listenerComp = selfEntity.ListenerComponent; 
            if(listenerComp == null)
                return false;
            List<ListenerData> listenerDatas = listenerComp.ListenerDatas;
            JInt count = listenerDatas.Count; 
            bool isTriger = false;
            for (int i = 0; i < count; i++)
            {
                //后台报错越界。
                if (i >= listenerDatas.Count)
                    break;
                ListenerData data = listenerDatas[i];
                SkillTriggerCfg cfg = BattleCfgManager.SkillTriggerColl.GetDataById(data.ListenCfgId);
                if (cfg.CondType != (int)listenerType)
                    continue;
                if (!IsHurtDamageSkillMatch(listenerType, cfg, triggerSkillGroupId))
                    continue;
                data.AutoAdd+=1;
                JInt curNum = GetAccumulateNum(data, cfg, selfEntity,triggerEntity,ref param,ref param1);
                JInt number = GetTriggerThreshold(listenerType, cfg);
                if (curNum < number)
                {
                    RemoveListenerEffect(selfEntity.World, data);
                }
                // -1表示不限制触发间隔
                else if (cfg.OccurCD == -1 || data.LastTriggerTime + cfg.OccurCD < selfEntity.World.CurTime)
                {
                    if (cfg.CountTrigger != 0 && data.RunCount >= cfg.CountTrigger)//最大次数检测
                        continue;
                    JInt flag = (selfEntity.World.CurTime + (triggerEntity != null ? triggerEntity.ID : selfEntity.ID)) % 1000;
                    if (cfg.OccurProb == 0 || flag < cfg.OccurProb)
                    {
                        data.LastTriggerTime = selfEntity.World.CurTime;
                        if (triggerEntity != null)
                            data.TriggerEntityId = triggerEntity.ID;
                        data.RunCount++;
                        DoListenerEffect(triggerEntity, selfEntity, cfg, data, triggerSkillId, triggerSkillGroupId,
                            damageBuffId);
                        isTriger = true;
                    }
                }
            }
            return isTriger;
        }

        private static bool IsHurtDamageSkillMatch(ListenerType listenerType, SkillTriggerCfg cfg,
            int triggerSkillGroupId)
        {
            if (listenerType != ListenerType.HurtDamage || cfg.Number == null || cfg.Number.Count == 0)
                return true;
            return cfg.Number.Contains(triggerSkillGroupId);
        }

        private static JInt GetTriggerThreshold(ListenerType listenerType, SkillTriggerCfg cfg)
        {
            if (listenerType == ListenerType.HurtDamage || cfg.Number == null || cfg.Number.Count == 0)
                return 0;
            return cfg.Number[0];
        }

        //检查是否触发 触发器 （到处打点）
        public static void CheckListener(ListenerType listenerType, CAMP_TYPE campType, EntityBase triggerEntity,ref JLong param,ref JLong param1)
        {
            List<EntityBase> HeroList = triggerEntity.World.EntityList;
            JInt count = HeroList.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = HeroList[i];
                CampComponent campComponent = entity.CampComponent;
                if (!BattleUtils.IsHero(campComponent) && !BattleUtils.IsMonster(campComponent))
                    continue;
                if (campComponent.CampType != campType)
                    continue;
                CheckListener(listenerType, entity, triggerEntity,ref param,ref param1);
            }
        }

        //获取执行的数据
        private static JInt GetAccumulateNum(ListenerData data, SkillTriggerCfg cfg, EntityBase selfEntity,EntityBase trigEntity,ref JLong param,ref JLong param1)
        {
            JInt num = NO_EXCEL;
            CampComponent campComp = selfEntity.CampComponent;
            CAMP_TYPE campType = campComp.CampType;
            ListenerType listenerType = (ListenerType)cfg.CondType;
            switch (listenerType)
            {        
                case ListenerType.HPUnder:
                    num = HPUnder(selfEntity,cfg.Number[0]);
                    break;
                case ListenerType.SkillCirt:
                    num = CheckSkillCirt(selfEntity,cfg);
                    break;
                case ListenerType.HPHeight:
                    num = HPHeight(selfEntity, cfg.Number[0]);
                    break;
                //
                #region 直接触发并且修改数据，不会触发任何buff
             
                case ListenerType.DamageReboundHurt:
                    num = ReboundHurt(selfEntity,trigEntity,cfg,param);
                    break;
                case ListenerType.HPLowAddAttr:
                    num = HPLowAddAttr(selfEntity,cfg,data);
                    break; 
                case ListenerType.UseBuffExtraHurt:
                    num = UseBuffExtraHurt(trigEntity,cfg,ref param,ref param1);
                    break;
                case ListenerType.HPUnderHurtReduce:
                    num = HPUnderHurtReduce(selfEntity,cfg,ref param);
                    break;
                case ListenerType.UseBuffTrigger:
                    num = UseBuffTrigger(selfEntity,trigEntity,cfg,param);
                    break;
                case ListenerType.HPHeightHurt:
                    num = HPHeightHurt(trigEntity,cfg,ref param);
                    break;
                case ListenerType.LowHeightHurt:
                    num = LowHeightHurt(trigEntity,cfg,ref param);
                    break;
                case ListenerType.SkillCDToHurt:
                    num = SkillCDToHurt(selfEntity, cfg, data);
                    break;
                case ListenerType.BleedChangeHurt:
                    num = BleedChangeHurt(selfEntity, cfg, ref param);
                    break;
                case ListenerType.AttackBleedChangeHurt:
                    num = AttackBleedChangeHurt(trigEntity, cfg, ref param);
                    break;
                #endregion
                default:
                    num = data.AutoAdd;
                    break;
            }
            return num;
        }

        private static JInt AttackBleedChangeHurt(EntityBase tiggerEntity, SkillTriggerCfg cfg, ref JLong param)
        {
            float hurtPer = cfg.Number[0] / 1000f;
            bool isBleed = tiggerEntity.StatusComponent.GetStatus(BuffSpecialTag.Bleed);
            if(isBleed)
            {
                param = (long)(param * hurtPer)+ param;
            }
            return NO_EXCEL;
        }

        private static JInt BleedChangeHurt(EntityBase selfEntity, SkillTriggerCfg cfg, ref JLong param)
        {
            float downHurtPer = cfg.Number[0] / 1000f;
            JLong cacl =(long)(param * downHurtPer);
            param = param + cacl;
            return NO_EXCEL;
        }

        private static JInt HPHeight(EntityBase entity, float number)
        {
            float hpPer = number / 1000f;
            LifeComponent lifeComp = entity.LifeComponent;
            double nowHP = lifeComp.LifeHP;
            double maxHP = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.Hp);//lifeComp.LifeMaxHP;
            double hpVal = nowHP / maxHP;
            if (hpVal > hpPer)
                return int.MaxValue;
            return NO_EXCEL;
        }

        private static JInt SkillCDToHurt(EntityBase selfEntity, SkillTriggerCfg cfg, ListenerData data)
        {
            //提高角色x%最终增伤
            float addHurt = cfg.Number[0];
            float cd = BattleCalcUtils.GetAllAttrVal(selfEntity, AttributeType.GeneralSpeed) / 10f;
            float addNum =(cd / 1f);
            JInt result = (int)(addNum * addHurt);
            AddListenerAttr(selfEntity, data,((int)AttributeType.AdDmgPer * 10) + 1, result);
            return NO_EXCEL;
        }

        //添加监听器属性
        private static void AddListenerAttr(EntityBase entity, ListenerData data, JInt attrId,int addVal)
        {
            AttrComponent attrComp = entity.AttrComponent;
            BuffComponent buffComp = entity.BuffComponent;
            TriggerData triggerData = buffComp.TriggerDatas.Find(p => p.AttrId == attrId);
            if (triggerData == null)
            {
                triggerData = BuffUtils.CreateTriggerData(data.BuffAutoId, data.BuffId);
                triggerData.AttrId = attrId;
                triggerData.AddType = AttributeCalcType.Add;
                buffComp.TriggerDatas.Add(triggerData);
            }
            triggerData.TempAttrValue = addVal;
            attrComp.IsAttrDirty = true;
        }

        private static JInt LowHeightHurt(EntityBase targetEntity,SkillTriggerCfg cfg,ref JLong param)
        {
            float valPer = cfg.Number[0] / 1000f;
            float hurtValPer = cfg.Number[1] / 1000f;
            float maxHP = BattleCalcUtils.GetAllAttrVal(targetEntity, AttributeType.Hp);
            LifeComponent lifeComp = targetEntity.LifeComponent;
            float resultHP = lifeComp.LifeHP / maxHP;
            if(resultHP < valPer)
            {
                param = param + (long)(param * hurtValPer);
            }
            return NO_EXCEL;
        }

        private static JInt UseBuffTrigger(EntityBase entity,EntityBase beAttackedEntity,SkillTriggerCfg cfg,long param)
        {
            JInt buffId = cfg.Number[0];
            for(int i=1;i<cfg.Number.Count;i++)
            {
                JInt useBuffId = cfg.Number[i];
                if(useBuffId == param)
                    BuffUtils.AddBuffToTarget(buffId,0,beAttackedEntity,entity);
            }
            return NO_EXCEL;
        }

        private static JInt HPHeightHurt(EntityBase targetEntity,SkillTriggerCfg cfg,ref JLong param)
        {
            float valPer = cfg.Number[0] / 1000f;
            float hurtValPer = cfg.Number[1] / 1000f;
            float maxHP = BattleCalcUtils.GetAllAttrVal(targetEntity, AttributeType.Hp);
            LifeComponent lifeComp = targetEntity.LifeComponent;
            float resultHP = lifeComp.LifeHP / maxHP;
            if(resultHP > valPer)
            {
                param = param + (long)(param * hurtValPer);
            }
            return NO_EXCEL;
        }

        private static JInt HPUnderHurtReduce(EntityBase targetEntity,SkillTriggerCfg cfg,ref JLong param)
        {
            float valPer = cfg.Number[0] / 1000f;
            float hurtValPer = cfg.Number[1] / 1000f;
            float maxHP = BattleCalcUtils.GetAllAttrVal(targetEntity, AttributeType.Hp);
            LifeComponent lifeComp = targetEntity.LifeComponent;
            float resultHP = lifeComp.LifeHP / maxHP;
            if(resultHP < valPer)
            {
                param = param - (long)(param * hurtValPer);
            }
            return NO_EXCEL;
        }

        private static JInt UseBuffExtraHurt(EntityBase targetEntity,SkillTriggerCfg cfg,ref JLong param,ref JLong param1)
        {
            JInt valPer = cfg.Number[cfg.Number.Count - 1];
            for(int i=0;i<=cfg.Number.Count-1;i++)
            {
                if(param == cfg.Number[i])
                    param1 =  param1 + (long)(param1 * (valPer * 1f / 1000f));
            } 
            return NO_EXCEL;
        }

        private static JInt HPLowAddAttr(EntityBase atkEntity,SkillTriggerCfg cfg,ListenerData data)
        { 
            if(cfg.Number == null)
                return NO_EXCEL;
            JLong maxHP = BattleCalcUtils.GetAllAttrVal(atkEntity, AttributeType.Hp);
            LifeComponent lifeComp = atkEntity.LifeComponent;
            float resultHP = maxHP - lifeComp.LifeHP;
            float resultPer = resultHP/maxHP * 100f;
            float lowPer = (resultPer / cfg.Number[0])*10f;

            AttrComponent attrComp = atkEntity.AttrComponent;
            BuffComponent buffComp = atkEntity.BuffComponent;  
            for(int i = 1;i<cfg.Number.Count;i+=2)
            {
                JInt attrId = cfg.Number[i];
                float valBasePer = cfg.Number[i+1];
                TriggerData triggerData = buffComp.TriggerDatas.Find(p=>p.AttrId == attrId);
                if(triggerData == null)
                {
                    triggerData = BuffUtils.CreateTriggerData(data.BuffAutoId,data.BuffId);
                    triggerData.AttrId = attrId;
                    triggerData.AddType = AttributeCalcType.Add;
                    buffComp.TriggerDatas.Add(triggerData);
                } 
                JInt allAttrPer =  (int)(lowPer * valBasePer);
                triggerData.AttrValue = allAttrPer;
            } 
            attrComp.IsAttrDirty = true;
            return NO_EXCEL;
        }
        
        /// <summary>
        /// 反弹伤害
        /// </summary> 
        private static JInt ReboundHurt(EntityBase atkEntity,EntityBase beAtkedEntity,SkillTriggerCfg cfg,long hurtNum)
        {
            float valPer = cfg.Number[0];
            float per = cfg.Number[1]/1000f;
            JInt weight = BattleCalcUtils.GetRandom(atkEntity.World, atkEntity.ID,cfg.Id);
            if(weight <= valPer)
            {
                LifeComponent lifeComp = beAtkedEntity.LifeComponent;
                JLong hurt = (int)(hurtNum * per);
                lifeComp.LifeHP -= hurt;
                CommandUtils.CreateHurtCommand(atkEntity.ID, beAtkedEntity, HURT_TYPE.NORMAL, hurt * -1);
            } 
            return NO_EXCEL;
        }

        private static JInt MPRecoverHP(EntityBase selfEntity,SkillTriggerCfg cfg,long param)
        {
            float valPer = cfg.Number[0];
            float valBase = cfg.Number[1]/1000f;
            float perData = (param * 1f)/valPer;
            JLong maxHP = BattleCalcUtils.GetAllAttrVal(selfEntity, AttributeType.Hp);
            JLong allHP = (long)(perData * valBase * maxHP); 
            BuffUtils.AddHP(allHP,selfEntity);
            return NO_EXCEL;
        }
 
        /// 暴击之后触发 
        private static JInt CheckSkillCirt(EntityBase selfEntity,SkillTriggerCfg cfg)
        {
            JInt num = NO_EXCEL;
            JInt buffId = cfg.Number == null ? 0 : cfg.Number[0];
            SkillComponent skillComp = selfEntity.SkillComponent;
            if(buffId == 0)
                num = int.MaxValue;
            return num;
        }

        private static JInt HPUnder(EntityBase entity,float number)
        {
            float hpPer = number / 1000f; 
            LifeComponent lifeComp = entity.LifeComponent;
            double nowHP = lifeComp.LifeHP;
            double maxHP = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.Hp);//lifeComp.LifeMaxHP;
            double hpVal = nowHP / maxHP;
            if(hpVal < hpPer)
                return int.MaxValue;
            return NO_EXCEL;
        } 
        
        //移除之前施加的buf（所有目标的）
        public static void RemoveListenerEffect(WorldBase world, ListenerData data)
        {
            JInt len = data.TargetEntityIds.Count;
            for (int j = 0; j < len; j++)
            { 
                if(!world.TryGetEntity(data.TargetEntityIds[j],out EntityBase entity ))
                    continue; 
                if (!BattleUtils.IsLifeBody(entity))
                    continue;
                BuffComponent buffComp = entity.BuffComponent;
                var BuffDatas = buffComp.BuffDatas;
                List<int> buffKeys = BuffDatas.Keys;
                JInt count = buffKeys.Count;
                for (int i = 0; i < count; i++)
                {
                    JInt buffId = buffKeys[i];
                    List<BuffData> buffDatas = BuffDatas[buffId];
                    foreach(BuffData buffData in buffDatas)
                    {
                        if (buffData.UseListenerId == data.ListenCfgId)
                            buffData.BuffState = BUFF_STATE.Finish;
                    } 
                }
                //立即移除
                BuffUtils.RemoveFinishBuffData(entity);
            }
            data.State = false;
            data.TargetEntityIds.Clear();
        }

        public static bool DoListenerEffect(EntityBase triggerEntity, EntityBase selfEntity, SkillTriggerCfg cfg,
            ListenerData data, int triggerSkillId = 0, int triggerSkillGroupId = 0, int damageBuffId = 0)
        { 
            List<EntityBase> newList = new List<EntityBase>();
            SelectTargetType selectType = (SelectTargetType)cfg.ObjParam;
            SelectTargetCampType selectTarget = (SelectTargetCampType)cfg.Obj;
            if(selectTarget == SelectTargetCampType.Self)
            {
                newList.Add(selfEntity);
            }
            else
            {
                switch (selectType)
                {
                    case SelectTargetType.AnyOneEnemy:
                        if (triggerEntity != null && triggerEntity.ID != selfEntity.ID)
                            newList.Add(triggerEntity);
                        break;
                    case SelectTargetType.AnyOneFriend:
                        newList.Add(selfEntity);
                        break;
                    default:
                        SkillTargetParam param = new SkillTargetParam(cfg,0);
                        newList = SkillUtils.FindSkillTargets(selfEntity.World.m_entityList, selfEntity,ref param);
                        break;
                }
            } 

            JInt count = 0;
            if (cfg.StatusId != null)
                count = cfg.StatusId.Count;
            bool isOk = false;
            for (int i = 0; i < count; i++)
            { 
                JInt len = newList.Count;
                for (int j = 0; j < len; j++)
                {   
                    EntityBase targetEntity = newList[j];
                    if (!BattleUtils.IsLifeBody(targetEntity))
                         continue;
                    if (cfg.Overlay != 1 && BuffUtils.IsHaveSameListenerId(targetEntity, cfg.Id)) //Overlay = 1: 可以叠加， 否者不可以叠加
                        continue;
                    BuffData buffData = BuffUtils.CreateBuffData(cfg.StatusId[i], 0, 0, selfEntity, targetEntity);
                    buffData.UseListenerId = cfg.Id; 
                    BuffComponent buffCom = targetEntity.BuffComponent;
                    int hurtEntityId = triggerEntity != null ? triggerEntity.ID : 0;
                    int listenerEntityCfgId = selfEntity.CampComponent != null ? selfEntity.CampComponent.CfgId : 0;
                    int hurtEntityCfgId = triggerEntity != null && triggerEntity.CampComponent != null ? triggerEntity.CampComponent.CfgId : 0;
                    int buffTargetEntityCfgId = targetEntity.CampComponent != null ? targetEntity.CampComponent.CfgId : 0;
                    BattleLog.Log("[ListenerType]:" + (ListenerType)cfg.CondType +
                                  " time:" + selfEntity.World.CurTime +
                                  " sourceBuffId:" + data.BuffId +
                                  " sourceBuffAutoId:" + data.BuffAutoId +
                                  " listenerCfgId:" + cfg.Id +
                                  " applyBuffId:" + cfg.StatusId[i] +
                                  " damageBuffId:" + damageBuffId +
                                  " sourceSkillId:" + triggerSkillId +
                                  " sourceSkillGroupId:" + triggerSkillGroupId +
                                  " listenerEntityId:" + selfEntity.ID +
                                  " listenerEntityCfgId:" + listenerEntityCfgId +
                                  " hurtEntityId:" + hurtEntityId +
                                  " hurtEntityCfgId:" + hurtEntityCfgId +
                                  " buffTargetEntityId:" + targetEntity.ID +
                                  " buffTargetEntityCfgId:" + buffTargetEntityCfgId);
                    bool ret = BuffUtils.CompentAddBuff(buffCom, buffData, selfEntity);
                    if (ret)
                        isOk = ret;
                    data.TargetEntityIds.Add(targetEntity.ID);
                    JInt newNum = data.TargetEntityIds.Count;
                    if (newNum > 30) //防止目标太多
                    {
                        for (int k = newNum - 1; k >= 0; k--)
                        {
                            if (!targetEntity.World.GetEntityIsExist( data.TargetEntityIds[k]))
                                data.TargetEntityIds.RemoveAt(k);
                        }
                    }
                }
            }
            data.State = true;
            return isOk;
        }
    }
}