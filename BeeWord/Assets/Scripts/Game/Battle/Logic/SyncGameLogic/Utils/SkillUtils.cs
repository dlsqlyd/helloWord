using System;
using System.Collections.Generic;
using System.Linq;
using BGame.Battle.TrueSync;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Base;

namespace BGame.Battle
{ 
    public static class SkillUtils
    {
        struct DisAndEntity 
        {
            public float dis;
            public EntityBase entity;
        }

        public static void Clear()
        { 
        }
        
        public static List<EntityBase> FindSkillTargetsByDis(List<EntityBase> entityList, EntityBase selfEntity, SelectTargetCampType selectCampType, float attackDis, bool ingoreDir)
        {
            int count = entityList.Count;
            List<EntityBase> targetList = new List<EntityBase>();
            CAMP_TYPE targetCamp = CAMP_TYPE.Default;
            CampComponent campSelfComponent = selfEntity.CampComponent;
            if (selectCampType == SelectTargetCampType.Enemy)
            {
                if (campSelfComponent.CampType == CAMP_TYPE.CampAttack)
                    targetCamp = CAMP_TYPE.CampDef;
                else
                    targetCamp = CAMP_TYPE.CampAttack;
            }
            else if (selectCampType == SelectTargetCampType.Friend)
            {
                targetCamp = campSelfComponent.CampType;
                targetList.Add(selfEntity);
            }
            else if (selectCampType == SelectTargetCampType.Self)
            {
                if (BattleUtils.IsLifeBody(selfEntity))
                    targetList.Add(selfEntity);
                return targetList;
            }

            float raduis = 1f;
            if (selfEntity.CollisionComponent != null)
            {
                raduis = selfEntity.CollisionComponent.Radius.AsFloat();
            }
            MoveComponent moveA = selfEntity.MoveComponent;
            float extradis = attackDis - raduis;
            extradis = extradis < 0 ? 0 : extradis;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = entityList[i];
                CampComponent campComponent = entity.CampComponent;
                if (campComponent == null)
                {
                    continue;
                }
                MoveComponent moveB = entity.MoveComponent;
                if (targetCamp == campComponent.CampType && (BattleUtils.IsHero(campComponent) || BattleUtils.IsMonster(campComponent) || BattleUtils.IsBuilding(campComponent)) && BattleUtils.IsLifeBody(entity))
                {
                    float offset = 0;
                    // if (BattleUtils.IsBoss(campComponent))
                    //     offset = 1.5f;
                    if (ingoreDir)
                    {
                        if (BattleUtils.IsCollision(selfEntity, entity, extradis + offset))
                            targetList.Add(entity);
                    }
                    else
                    {
                        if ((moveA.LookDir == LOOK_DIR.LookRight && moveB.PosX >= moveA.PosX) || (moveA.LookDir == LOOK_DIR.LookLeft && moveB.PosX <= moveA.PosX))
                        {
                            if (BattleUtils.IsCollision(selfEntity, entity, extradis + offset))
                                targetList.Add(entity);
                        }
                    }
                }
            }
            return targetList;
        }        

        /// <summary>
        /// 查找OR过滤技能攻击的目标
        /// </summary> 
        public static List<EntityBase> FindSkillTargets(List<EntityBase> entityList, EntityBase selfEntity, ref SkillTargetParam param, bool isFilterByDir = true)
        {  
            //按策划规则上面以上4种不包含英雄
            bool isContainBuilding = param.targetType == SelectTargetType.CityWallAndSummon;
            List<EntityBase> targetList = FindTargetsByCamp(entityList, selfEntity, param.campType, true, isContainBuilding);
            switch (param.targetType)
            {
                case SelectTargetType.All:
                case SelectTargetType.AllNoHeros:
                    break;
                case SelectTargetType.SkillAtkRange:                
                    targetList = FindTargetsRange(targetList, selfEntity, ref param);
                    break;
                case SelectTargetType.CurrentTarget:
                    targetList = FindLastAttackTarget(targetList, selfEntity);
                    break;
                case SelectTargetType.WallRange:
                    int wallRange = param.targetTypeParam != null && param.targetTypeParam.Count > 0 ? param.targetTypeParam[0] : 0;
                    targetList = FindTargetsByWallRange(targetList, wallRange);
                    break;
                case SelectTargetType.RectRange:
                    FilterWorldPositiveYRect(targetList, selfEntity.MoveComponent, param.targetTypeParam[0], param.targetTypeParam[1]);
                    break;
                case SelectTargetType.Hero:
                    targetList = FindTargetsByObject(targetList, OBJECT_TYPE.Hero);
                    break;
                case SelectTargetType.CityWallAndSummon:
                    List<EntityBase> cityWallList = FindTargetsByObject(targetList, OBJECT_TYPE.Building);
                    List<EntityBase> summonList = FindTargetsByObject(targetList, OBJECT_TYPE.Partner);
                    cityWallList.AddRange(summonList);
                    targetList = cityWallList;
                    break;
                case SelectTargetType.Mage:
                    targetList = FindTargetsByProfession(targetList, PROFESSION_TYPE.Mage);
                    break;
                case SelectTargetType.Summon:
                    targetList = FindTargetsByProfession(targetList, PROFESSION_TYPE.Summon);
                    break;
                case SelectTargetType.Huntsman:
                    targetList = FindTargetsByProfession(targetList, PROFESSION_TYPE.Shooter);
                    break;
                case SelectTargetType.Priest:
                    targetList = FindTargetsByProfession(targetList, PROFESSION_TYPE.Priest);
                    break;
                case SelectTargetType.Warrior:
                    targetList = FindTargetsByProfession(targetList, PROFESSION_TYPE.Warrior);
                    break;
                case SelectTargetType.MonsterAndBoss:
                    List<EntityBase> monsterList = FindTargetsByObject(targetList, OBJECT_TYPE.Monster);
                    targetList = FindTargetsByObject(targetList, OBJECT_TYPE.Monster);
                    targetList.AddRange(monsterList);
                    break;
                case SelectTargetType.AttendantAndHeros:
                    targetList = FindTargetsByObject(targetList, OBJECT_TYPE.Hero, OBJECT_TYPE.Partner);
                    break;
            }
            
            //朝向过滤
            // if (isFilterByDir && param.campType == SelectTargetCampType.Enemy)
            // {
            //     FilterByDir(targetList, selfEntity);
            // }

            //目标数量，0代表不塞选。
            JInt num = param.targetNumber; 
            if (num != 0 && targetList.Count > num)
            {
                if (param.numberType == (int)SelectNumberType.DistanceMin)//近距离选择
                    targetList = FindTargetsByDis(targetList, selfEntity, num, false);
                else if (param.numberType == (int)SelectNumberType.DistanceMax)//远距离选择
                    targetList = FindTargetsByDis(targetList, selfEntity, num, true);
                else if (param.numberType == (int)SelectNumberType.LifeMax)//最大生命值最高
                    targetList = FindTargetsByLife(targetList, num);
                else if (param.numberType == (int)SelectNumberType.Random)//纯随机选择
                    targetList = FindTargetsRandom(targetList, num);
                else if (param.numberType == (int)SelectNumberType.MaxUnitArea)//单位最密集的区域
                    targetList = FindTargetsByUnitArea(targetList, num);
            }
            //范围筛选
            // if(param.atkRange != 0 && targetList.Count > 0)
            //     targetList = FindTargetsRange(targetList,selfEntity,ref param);
            return targetList;
        }

        /// <summary>
        /// 判断技能当前是否有可选中目标 只读查询不改变任何战斗状态
        /// </summary> 
        public static bool HasSkillTarget(EntityBase attackEntity, int skillId)
        {
            //配置已经被清空
            if (attackEntity == null || BattleCfgManager.SkillColl == null || BattleCfgManager.SkillEffectColl == null)
                return false;

            SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillId);
            if (skillCfg == null)
                return false;

            skillCfg = CheckReplaceMap(attackEntity, skillCfg);
            if (skillCfg == null)
                return false;

            SkillEffectCfg effectCfg = BattleCfgManager.SkillEffectColl.GetDataById(skillCfg.SkillToEffect);
            if (effectCfg == null)
                return false;

            JInt offAtkDis = attackEntity.AttackComponent.OffAtkDis.AsInt();
            SkillTargetParam param = new SkillTargetParam(effectCfg, skillCfg.AtkRange + offAtkDis);
            List<EntityBase> targets = FindSkillTargets(attackEntity.World.EntityList, attackEntity, ref param);
            return targets.Count > 0;
        }

        private static List<EntityBase> FindLastAttackTarget(List<EntityBase> targetList, EntityBase selfEntity)
        {
            AttackComponent attackComponent = selfEntity.AttackComponent;
            if (attackComponent == null || attackComponent.AtkTargetId <= 0)
            {
                targetList.Clear();
                return targetList;
            }

            for (int i = targetList.Count - 1; i >= 0; i--)
            {
                if (targetList[i].ID != attackComponent.AtkTargetId)
                    targetList.RemoveAt(i);
            }

            return targetList;
        }

        // 棋盘底部向前配置格数的矩形范围
        private static List<EntityBase> FindTargetsByWallRange(List<EntityBase> targetList, JInt rangeGridPermille)
        {
            if (!BattleGridUtils.TryGetBottomRangeBounds(rangeGridPermille, out FP minX, out FP minY,
                    out FP maxX, out FP maxY))
            {
                targetList.Clear();
                return targetList;
            }

            for (int i = targetList.Count - 1; i >= 0; i--)
            {
                EntityBase entity = targetList[i];
                MoveComponent moveComponent = entity.MoveComponent;
                if (moveComponent == null)
                {
                    targetList.RemoveAt(i);
                    continue;
                }

                CollisionComponent collisionComponent = entity.CollisionComponent;
                FP radius = 0;
                FP centerX = moveComponent.PosX;
                FP centerY = moveComponent.PosY;
                if (collisionComponent != null)
                {
                    radius = collisionComponent.Radius;
                    centerX += collisionComponent.OffsetX;
                    centerY += collisionComponent.OffsetY;
                }
                bool overlapsGridWidth = centerX + radius >= minX && centerX - radius <= maxX;
                bool overlapsGridRange = centerY + radius >= minY && centerY - radius <= maxY;
                if (overlapsGridWidth && overlapsGridRange)
                    continue;

                targetList.RemoveAt(i);
            }

            return targetList;
        }

        private static void FilterWorldPositiveYRect(List<EntityBase> targets, MoveComponent origin, int lengthPermille, int widthPermille)
        {
            FP length = BattleUtils.GridToWorld(lengthPermille);
            FP halfWidth = BattleUtils.GridToWorld(widthPermille) / 2;
            int kept = 0;
            for (int i = 0; i < targets.Count; i++)
            {
                EntityBase target = targets[i];
                MoveComponent move = target.MoveComponent;
                FP x = move.PosX - origin.PosX;
                FP y = move.PosY - origin.PosY;
                FP radius = FP.Zero;
                CollisionComponent collision = target.CollisionComponent;
                if (collision != null)
                {
                    x += collision.OffsetX;
                    y += collision.OffsetY;
                    radius = collision.Radius;
                }

                // 用矩形最近点判断碰撞圆相交，避免误选矩形角外的目标
                FP dx = x - TSMath.Clamp(x, -halfWidth, halfWidth);
                FP dy = y - TSMath.Clamp(y, FP.Zero, length);
                if (dx * dx + dy * dy <= radius * radius)
                    targets[kept++] = target;
            }
            targets.RemoveRange(kept, targets.Count - kept);
        }

        private static List<EntityBase> FilterByDir(List<EntityBase> targetList, EntityBase selfEntity)
        {
            MoveComponent baseMoveComp = selfEntity.MoveComponent;
            LOOK_DIR dir = baseMoveComp.LookDir;
         
            float selfPosx = baseMoveComp.PosX.AsFloat();
            for(int i = targetList.Count - 1; i >= 0; i--)
            {
                EntityBase entity = targetList[i];
                MoveComponent moveComp = entity.MoveComponent;
              
                if ((dir == LOOK_DIR.LookLeft && entity.MoveComponent.PosX - 0.5f <= baseMoveComp.PosX) || (dir == LOOK_DIR.LookRight && entity.MoveComponent.PosX + 0.5f >= baseMoveComp.PosX))
                    continue;
                targetList.RemoveAt(i);
            }
            return targetList;
        }

        //本人的攻击范围 从自己开始算
        private static List<EntityBase> FindTargetsRange(List<EntityBase> targetList,EntityBase selfEntity,ref SkillTargetParam param)
        {
            float atkRange = BattleUtils.GridToWorld(param.atkRange).AsFloat();
            for(int i = targetList.Count - 1; i >= 0; i--)
            {
                EntityBase entity = targetList[i];
                if (BattleUtils.IsCollision(entity, selfEntity, atkRange))
                    continue;
                targetList.RemoveAt(i);
            }
            return targetList;
        }

        /// <summary>
        /// 找到的数量大于技能的目标数量，通过距离进行排序
        /// </summary>
        private static List<EntityBase> FindTargetsRandom(List<EntityBase> entityList, JInt num)
        {
            JInt count = entityList.Count;
            List<EntityBase> targetList = new List<EntityBase>();
            WorldBase world = entityList[0].World;
            JInt frameCount = world.FrameCount;
            JInt curTime = world.CurTime;
            //获得权重
            JInt weight = BattleCalcUtils.GetRandom(world, curTime + frameCount);
            JInt randomIndex = (weight + count * 9 + targetList.Count * 7 + entityList[0].ID) % count;
            for (int i = 0; i < num; i++)
            {
                JInt index = (randomIndex + i) % count;
                targetList.Add(entityList[index]);
            }           
            return targetList;
        } 
        

        /// <summary>
        /// 按照最大血量排序寻找目标
        /// </summary>
        /// <param name="entityList"></param>
        /// <param name="num"></param>
        /// <param name="isDescending">是否降序</param>
        /// <returns></returns>
        private static List<EntityBase> FindTargetsByLife(List<EntityBase> entityList, JInt num, bool isDescending = true)
        {
            entityList.Sort((a, b) =>
            {
                long lifeA = a.LifeComponent == null ? long.MinValue : a.LifeComponent.LifeMaxHP;
                long lifeB = b.LifeComponent == null ? long.MinValue : b.LifeComponent.LifeMaxHP;
                int lifeCompare = isDescending ? lifeB.CompareTo(lifeA) : lifeA.CompareTo(lifeB);
                if (lifeCompare != 0)
                    return lifeCompare;
                return a.ID.CompareTo(b.ID);
            });

            int count = Math.Min(num, entityList.Count);
            List<EntityBase> targetList = new List<EntityBase>(count);
            for (int i = 0; i < count; i++)
            {
                targetList.Add(entityList[i]);
            }
            return targetList;
        }

        /// <summary>
        /// 按目标所在格选择单位最多或最少的区域
        /// </summary>
        private static List<EntityBase> FindTargetsByUnitArea(List<EntityBase> entityList, JInt num, bool isSparseArea = false)
        {
            int[] cellUnitCounts = new int[BattleGridUtils.CellCount];
            Dictionary<int, int> entityCellIds = new Dictionary<int, int>(entityList.Count);
            List<EntityBase> gridEntityList = new List<EntityBase>(entityList.Count);
            for (int i = 0; i < entityList.Count; i++)
            {
                EntityBase entity = entityList[i];
                MoveComponent moveComponent = entity.MoveComponent;
                if (moveComponent == null || !BattleGridUtils.TryWorldToCell(moveComponent.PosX, moveComponent.PosY, out BattleGridCoord cell))
                    continue;

                int cellId = BattleGridUtils.GetCellId(cell);
                entityCellIds[entity.ID] = cellId;
                cellUnitCounts[cellId]++;
                gridEntityList.Add(entity);
            }

            gridEntityList.Sort((a, b) =>
            {
                int unitCountCompare = cellUnitCounts[entityCellIds[b.ID]].CompareTo(cellUnitCounts[entityCellIds[a.ID]]);
                if (isSparseArea)
                    unitCountCompare = -unitCountCompare;
                if (unitCountCompare != 0)
                    return unitCountCompare;
                return a.ID.CompareTo(b.ID);
            });

            return gridEntityList.GetRange(0, Math.Min(num, gridEntityList.Count));
        }


        /// <summary>
        /// 找到的数量大于技能的目标数量，通过距离进行排序
        /// </summary>
        private static List<EntityBase> FindTargetsByDis(List<EntityBase> entityList, EntityBase selfEntity, JInt num, bool isDescending = true)
        {
            JInt count = entityList.Count;
            List<DisAndEntity> list = new List<DisAndEntity>(count);
            List<EntityBase> targetList = new List<EntityBase>(num);
            for (int i = 0; i < count; i++)
            {
                float dis = BattleUtils.Disance(entityList[i], selfEntity).AsFloat();
                DisAndEntity disAndEntity = new DisAndEntity();
                disAndEntity.dis = dis;
                disAndEntity.entity = entityList[i];
                list.Add(disAndEntity);
            }
            entityList.Clear();
            if (isDescending)//远距离优先
            {
                list.Sort((a, b) => {
                    if (b.dis == a.dis)
                        return b.entity.ID -  a.entity.ID;
                    else if (b.dis < a.dis)
                        return -1;
                    return 1;
                });
            }
            else//近距离优先
            {
                list.Sort((a, b) => {
                    if (b.dis == a.dis)
                        return b.entity.ID -  a.entity.ID;
                    else if (b.dis > a.dis)
                        return -1;
                    return 1;
                });
            }
            for (int i = 0; i < num; i++)
            {
                targetList.Add(list[i].entity);
            }
            return targetList;
        } 

        public static List<EntityBase> FindTargetsByCamp(List<EntityBase> entityList, EntityBase selfEntity,
            SelectTargetCampType selectCampType, bool IsContainHero, bool isContainBuilding = false)
        {
            List<EntityBase> targetList = new List<EntityBase>();
            CAMP_TYPE targetCamp = CAMP_TYPE.Default; 
            CampComponent campComponent = selfEntity.CampComponent;
            if (selectCampType == SelectTargetCampType.Enemy)
            {
                if (campComponent.CampType == CAMP_TYPE.CampAttack)
                    targetCamp = CAMP_TYPE.CampDef;
                else
                    targetCamp = CAMP_TYPE.CampAttack;
                targetList = FindTargetsByCamp2(entityList, targetCamp, IsContainHero, isContainBuilding);
            }
            else if (selectCampType == SelectTargetCampType.Friend)
            {
                targetCamp = campComponent.CampType;
                targetList = FindTargetsByCamp2(entityList, targetCamp, IsContainHero, isContainBuilding);
            }
            else if (selectCampType == SelectTargetCampType.Self) 
            {
                if (BattleUtils.IsLifeBodyEx(selfEntity))
                    targetList.Add(selfEntity);
            }
            return targetList;
            
        }

        //对方所有
        private static List<EntityBase> FindTargetsByCamp2(List<EntityBase> entityList, CAMP_TYPE targetCamp,
            bool isContainHero, bool isContainBuilding)
        {
            JInt count = entityList.Count;
            List<EntityBase> targetList = new List<EntityBase>();
            for (int i = 0; i < count; i++) 
            {
                EntityBase entity = entityList[i]; 
                DeadComponent deadComp = entity.DeadComponent;
                if(deadComp != null)
                    continue;
                CampComponent campComp = entity.CampComponent;
                if(campComp == null || targetCamp != campComp.CampType)
                    continue;
                if (!BattleUtils.IsLifeBodyEx(entity))
                    continue;
                if (BattleUtils.IsMonster(campComp) || BattleUtils.IsPartner(campComp) ||
                    (isContainHero && BattleUtils.IsHero(campComp)) ||
                    (isContainBuilding && BattleUtils.IsBuilding(campComp)))
                {
                    targetList.Add(entity);
                }
            }
            return targetList;
        } 
        
         //对方所有 指定目标类型
        private static List<EntityBase> FindTargetsByObject(List<EntityBase> entityList,OBJECT_TYPE targetObjectType, OBJECT_TYPE senconfObjectType = OBJECT_TYPE.Default)
        {
            JInt count = entityList.Count;
            List<EntityBase> targetList = new List<EntityBase>();
            for (int i = 0; i < count; i++) 
            {
                EntityBase entity = entityList[i];
                CampComponent campComponent = entity.CampComponent;
                if (senconfObjectType == OBJECT_TYPE.Default)
                {
                    if (targetObjectType == campComponent.ObjectType)
                    {
                        targetList.Add(entity);
                    }
                }
                else
                {
                    if (targetObjectType == campComponent.ObjectType || targetObjectType == campComponent.ObjectType)
                    {
                        targetList.Add(entity);
                    }
                }
            }
            return targetList;
        }

         //对方所有 指定职业类型
        private static List<EntityBase> FindTargetsByProfession(List<EntityBase> entityList, PROFESSION_TYPE targetProfession)
        {
            JInt count = entityList.Count;
            List<EntityBase> targetList = new List<EntityBase>();
            for (int i = 0; i < count; i++) 
            {
                EntityBase entity = entityList[i];
                CampComponent campComponent = entity.CampComponent;
                if (targetProfession == campComponent.Profession)
                {
                    targetList.Add(entity);
                }
            }
            return targetList;
        } 

        /// <summary>
        /// 被动技能(只执行出生被动)
        /// </summary> 
        public static void DoPassiveSkill(List<EntityBase> list, EntityBase attackEntity, SkillCfg skillCfg) 
        {
            if(skillCfg == null || skillCfg.InnateSkill == null)
                return;
            BattleLog.Log("time:"+ attackEntity.World.CurTime + "++DoAttackSkill entity id:" + attackEntity.ID + " use skill id:" + skillCfg.Id);
            JInt count = skillCfg.InnateSkill.Count;
            for (int i = 0; i < count; i++)
            {
                SkillEffectCfg effectCfg = BattleCfgManager.SkillEffectColl.GetDataById(skillCfg.InnateSkill[i]);
                JInt OffAtkDis = attackEntity.AttackComponent.OffAtkDis.AsInt();
                SkillTargetParam param = new SkillTargetParam(effectCfg,skillCfg.AtkRange + OffAtkDis);
                List<EntityBase> beAttackEnitys = SkillUtils.FindSkillTargets(list, attackEntity, ref param);
                JInt len = beAttackEnitys.Count;
                for (int j = 0; j < len; j++)
                {   
                    AddBuffEffect(attackEntity, effectCfg, beAttackEnitys[j],skillCfg.Id);
                }

                if (beAttackEnitys.Count <= 0)
                {
                    RecordGlobalBuff(attackEntity, skillCfg);
                }
            }
        }  

        public static void DoSkillEffect(int skillEffectId,SkillCfg skillCfg,EntityBase attackEntity)
        {
            SkillEffectCfg effectCfg = BattleCfgManager.SkillEffectColl.GetDataById(skillEffectId);
            JInt OffAtkDis = attackEntity.AttackComponent.OffAtkDis.AsInt();
            SkillTargetParam param = new SkillTargetParam(effectCfg,skillCfg.AtkRange + OffAtkDis);
            var word = attackEntity.World;
            List<EntityBase> beAttackEnitys = SkillUtils.FindSkillTargets(word.EntityList, attackEntity, ref param);
            JInt len = beAttackEnitys.Count;
            for (int j = 0; j < len; j++)
            {   
                AddBuffEffect(attackEntity, effectCfg, beAttackEnitys[j],skillCfg.Id);
            }
        }

        //useEntityId: buff或者技能释放者
        public static void RemoveBuffBySkill(List<EntityBase> list, SkillCfg skillCfg, JInt useEntityId) 
        {
            if (skillCfg.PassiveEffect != null)
            {
                JInt count = skillCfg.PassiveEffect.Count;
                for (int i = 0; i < count; i++)
                {
                    SkillEffectCfg effectCfg = BattleCfgManager.SkillEffectColl.GetDataById(skillCfg.PassiveEffect[i]);
                    for (int j = 0; j < list.Count; j++)
                    {
                        EntityBase entity = list[j];
                        CampComponent campComp = entity.CampComponent;
                        if (campComp == null)
                            continue;
                        if (BattleUtils.IsHero(campComp) || BattleUtils.IsMonster(campComp) ||
                            BattleUtils.IsPartner(campComp))
                        {
                            RemoveBuffEffect(entity, effectCfg, useEntityId);
                        }
                    }
                }
            }

            if (skillCfg.InnateSkill != null)
            {
                int count = skillCfg.InnateSkill.Count;
                for (int i = 0; i < count; i++)
                {
                    SkillEffectCfg effectCfg = BattleCfgManager.SkillEffectColl.GetDataById(skillCfg.InnateSkill[i]);
                    for (int j = 0; j < list.Count; j++)
                    {
                        EntityBase entity = list[j];
                        CampComponent campComp = entity.CampComponent;
                        if (campComp == null)
                            continue;
                        if (BattleUtils.IsHero(campComp) || BattleUtils.IsMonster(campComp) ||
                            BattleUtils.IsPartner(campComp))
                        {
                            RemoveBuffEffect(entity, effectCfg, useEntityId);
                        }
                    }
                }
            }
        }   

        public static void AddBuffEffect(EntityBase attack, SkillEffectCfg skillEffectCfg, EntityBase beAttackEnity,int skillId) 
        {
            JInt count = skillEffectCfg.StatusId.Count;
            for (int j = 0; j < count; j++)
            {
                BuffComponent buffComp = beAttackEnity.BuffComponent;
                if(buffComp == null)
                    continue;
                #if UNITY_EDITOR
                    if(skillEffectCfg.StatusId.Count != skillEffectCfg.EffectDelay.Count)
                        BattleLog.LogError($"SkillEffectCfg StatusId != skillEffectCfg.EffectDelay:{skillEffectCfg.Id}");
                #endif
                BuffData buffData = BuffUtils.CreateBuffData(skillEffectCfg.StatusId[j], skillEffectCfg.EffectDelay[j],skillId ,attack, beAttackEnity);
                BuffUtils.CompentAddBuff(buffComp,buffData,attack);
            }
        }

        public static void RemoveBuffEffect(EntityBase entity, SkillEffectCfg skillEffectCfg, int useEntityId = 0) 
        {
            JInt count = skillEffectCfg.StatusId.Count;
            for (int c = 0; c < count; c++)
            {
                BuffComponent buffComp = entity.BuffComponent;
                if(buffComp == null)
                    continue;
                JInt buffId = skillEffectCfg.StatusId[c]; 
                JInt size = buffComp.BuffDatas.Count;
                for (int j = size - 1; j >= 0; j--)
                {
                    JInt skillId = buffComp.BuffDatas.Keys[j];
                    List<BuffData> buffDatas = buffComp.BuffDatas.GetValue(skillId);
                    foreach(BuffData buffData in buffDatas)
                    { 
                        bool isFixUser = useEntityId == 0 ? true : buffData.UseEntityId == useEntityId;
                        if (buffData.BuffCfgId == buffId && isFixUser)
                        {
                            buffData.BuffState = BUFF_STATE.Finish;
                        }
                    } 
                }
                //移除复制的buff,某些buff是复制的需要特殊移除
                SkillStatusCfg statusCfg = BattleCfgManager.SkillStatusColl.GetDataById(buffId);
                if(statusCfg != null && statusCfg.Effect != null)
                {
                    for(int q=0;q< statusCfg.Effect.Count;q++)
                    {
                        int effect = statusCfg.Effect[q];
                        if (effect != 18)
                            continue;
                        int copyBuffId = statusCfg.EffectParam[q][0];
                        if (!buffComp.BuffDatas.ContainsKey(copyBuffId))
                            continue;
                        List<BuffData> buffDatas = buffComp.BuffDatas.GetValue(copyBuffId);
                        foreach (BuffData buffData in buffDatas)
                        {
                            bool isFixUser = useEntityId == 0 ? true : buffData.UseEntityId == useEntityId;
                            if (buffData.BuffCfgId == copyBuffId && isFixUser)
                            {
                                buffData.BuffState = BUFF_STATE.Finish;
                            }
                        }
                    }
                }
            }
        }

        public static bool IsStopAttack(EntityBase entityBase)
        {
            return entityBase.StatusComponent.GetStatus(BuffSpecialTag.Dizziness) || entityBase.StatusComponent.GetStatus(BuffSpecialTag.Paralysis);
        }

        //主动技能使用-
        public static bool DoAttackSkill(List<EntityBase> list, EntityBase attackEntity, SkillCfg skillCfg,bool isByBtn = false)
        { 
            if(!BattleUtils.IsLifeBody(attackEntity) || skillCfg == null)
                return false;
            LifeComponent lifeComp = attackEntity.LifeComponent;
            if (!lifeComp.IsExecutable)
                return false;
            if (attackEntity.JumpCastSkillComponent != null)
                return false;
            SkillComponent skillComp = attackEntity.SkillComponent;
          
            SkillData skillData = GetMainSkillData(attackEntity, skillCfg.Id);
            if(skillData == null)
            {
                RELog.LogWarning($"战斗Log:没有从主体{attackEntity.name},取到本次释放的技能，本次释放技能已经被修改跳过本次技能，技能id:{skillCfg.Id}");
                return false;
            }
            if(skillComp.PublicCD >= attackEntity.World.CurTime)
            {
                // BattleLog.LogWarning("技能公共CD,未冷却。");
                return false;
            }
            bool isState = IsStopAttack(attackEntity);
            if(isState)
            {
                BattleLog.LogWarning("眩晕或者麻痹");
                return false;
            }

            SkillCfg releaseSkillCfg = CheckReplaceMap(attackEntity, skillCfg);
            if (releaseSkillCfg == null)
                return false;
            // 位移技能必须在扣除 CD 前确认存在合法目标
            if (releaseSkillCfg.IsMove == 1 && !HasSkillTarget(attackEntity, skillCfg.Id))
                return false;

            skillData = SetMainSkillCD(skillComp,skillCfg);
           
            float scaleA = BattleCalcUtils.GetAtkSpeedScale(
                attackEntity.AttrComponent, skillComp.InitAtkSpeed);
           
            
            //公共CD计算
            // if (!skillData.IsNormal || !BattleUtils.IsHero(attackEntity.CampComponent))
            {
                if (skillCfg.CommonCd > 0)
                {
                    skillComp.PublicCD = (JInt)(attackEntity.World.CurTime + skillCfg.CommonCd / scaleA);
                }
                else if (skillCfg.SkillCd.Count > 0)
                {
                    int index = skillComp.RandomIdx % skillCfg.SkillCd.Count;
                    skillComp.PublicCD = (JInt)(attackEntity.World.CurTime + skillCfg.SkillCd[index] / scaleA);
                }
            }

            if (skillData.IsNormal)
            {
                skillComp.RandomIdx++;
                BattleUtils.ResetNormalStrikeAttackState(attackEntity);
            }
         
            //判断是否吟唱技能,如果是需要等待技能吟唱完成才能释放。
            CampComponent campComp = attackEntity.CampComponent;
            AttackComponent attackComp = attackEntity.AttackComponent;
            // 技能槽、使用次数和 CD 归属原技能；实际释放时重新解析技能组替换。
            NoCheckAttackSkill(list,attackEntity,skillCfg);
            if (skillData.IsNormal)
                BuffUtils.ExecuteNormalStrike(attackEntity, skillCfg.Id);
            //释放技能后站桩 CastingTime 时长
            float scale = BattleCalcUtils.GetAtkSpeedScale(
                attackEntity.AttrComponent, skillComp.InitAtkSpeed);
            if (skillData.IsNormal && BattleUtils.IsHero(campComp))
            {
                int index = skillComp.RandomIdx % skillCfg.SkillCd.Count;
                attackComp.LastAttackTime = (JLong)(skillComp.World.CurTime + skillCfg.SkillCd[index] / scale);
            }
            else
            {
                int castingTime = (int)(skillCfg.CastingTime / scale);
                attackComp.LastAttackTime = attackEntity.World.CurTime + castingTime;
            }
            //主动技能被使用
            if (BattleUtils.IsHero(campComp) && !skillData.IsNormal)
                GameEvent.BattleContainer.TriggerEvent<int, int>(BattleEventType.UseMainSkill,attackEntity.ID, skillCfg.Id);

            //同步技能,并且普通技能不同步
            BattleMode battleMode = (attackEntity.World as EntityWorld).Sim.SimBattleMode;
            return true;
        } 

        public static void NoCheckAttackSkill(List<EntityBase> list, EntityBase attackEntity,int skillId)
        {
            SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillId);
            NoCheckAttackSkill(list,attackEntity,skillCfg);
        }

        //根据攻击目标调整朝向
        private static void CheckLookDir(List<EntityBase> list, EntityBase attackEntity)
        {
            if (attackEntity == null || attackEntity.CampComponent == null || 
                !BattleUtils.IsHero(attackEntity.CampComponent) || attackEntity.MoveComponent == null || 
                list == null || list.Count <= 0)
                return;

            MoveComponent selfMoveComponent = attackEntity.MoveComponent;
            CAMP_TYPE selfCamp = attackEntity.CampComponent.CampType;
            bool hasTargetOnLeft = false;
            bool hasTargetOnRight = false;
            for (int i = 0; i < list.Count; i++)
            {
                EntityBase target = list[i];
                if (target.CampComponent == null || target.MoveComponent == null ||
                    target.CampComponent.CampType == selfCamp)
                    continue;

                if (target.MoveComponent.PosX < selfMoveComponent.PosX)
                    hasTargetOnLeft = true;
                else if (target.MoveComponent.PosX > selfMoveComponent.PosX)
                    hasTargetOnRight = true;
            }

            // 多目标分别位于两侧时保持当前朝向，避免同一次释放中来回翻转。
            if (hasTargetOnLeft == hasTargetOnRight)
                return;

            selfMoveComponent.LookDir = hasTargetOnLeft ? LOOK_DIR.LookLeft : LOOK_DIR.LookRight;
        }

        private static void NoCheckAttackSkill(List<EntityBase> list, EntityBase attackEntity, SkillCfg skillCfg)
        {
            skillCfg = CheckReplaceMap(attackEntity, skillCfg);
            if (skillCfg == null)
                return;

            SkillEffectCfg effectCfg = BattleCfgManager.SkillEffectColl.GetDataById(skillCfg.SkillToEffect);
            if (effectCfg == null)
            {
                BattleLog.LogError("SkillEffectCfg is null, SkillId = " + skillCfg.Id +
                                   " SkillEffectId = " + skillCfg.SkillToEffect);
                return;
            }

            if (skillCfg.IsMove == 1)
            {
                ExecuteSkillMove(list, attackEntity, skillCfg, effectCfg);
                return;
            }

            ExecuteSkillEffects(list, attackEntity, skillCfg, effectCfg);
        }

        // 起步时锁定落点
        private static void ExecuteSkillMove(List<EntityBase> list, EntityBase attackEntity,
            SkillCfg skillCfg, SkillEffectCfg effectCfg)
        {
            MoveComponent move = attackEntity.MoveComponent;
            if (move == null || attackEntity.JumpCastSkillComponent != null)
                return;

            List<List<int>> param = skillCfg.MoveParam;
            if (param?.Count == 0)
                param = null;
            int type = param == null ? 0 : param[0][0];
            if (param != null && (type < 1 || type > 4))
            {
                BattleLog.LogError($"未知的 MoveParam 类型 skillId={skillCfg.Id} type={type}");
                return;
            }

            TSVector2 origin = new TSVector2(move.PosX, move.PosY);
            TSVector2 waypoint = origin;
            // 1、2 型经中继格，1、3 型落在固定格
            bool hasWaypoint = type == 1 || type == 2;
            if (hasWaypoint && !TryGetMoveGridCenter(skillCfg.Id, param[2], out waypoint))
                return;

            TSVector2 target;
            if (type == 1 || type == 3)
            {
                if (!TryGetMoveGridCenter(skillCfg.Id, param[type == 1 ? 5 : 2], out target))
                    return;
            }
            else if (!TryGetSkillMoveTarget(list, attackEntity, skillCfg, effectCfg, out target))
                return;

            JumpCastSkillComponent jump = attackEntity.World.componentPool.GetObject<JumpCastSkillComponent>();
            jump.SkillId = skillCfg.Id;
            jump.State = hasWaypoint ? JumpCastSkillState.MovingToWaypoint : JumpCastSkillState.MovingToTarget;
            jump.Origin = origin;
            jump.Waypoint = waypoint;
            jump.Target = target;
            jump.MoveParam = param;
            jump.StartTime = attackEntity.World.CurTime;
            move.DirX = 0;
            move.DirY = 0;
            attackEntity.AddComp(jump);
            BattleLog.Log($"time:{jump.StartTime} SkillMoveBegin skillId:{skillCfg.Id} entityId:{attackEntity.ID} " +
                          $"type:{type} targetPos:({target.x},{target.y})");
        }

        private static bool TryGetMoveGridCenter(int skillId, List<int> grid, out TSVector2 center)
        {
            // 配置按千分格填列、行，棋盘接口接收行、列
            var coord = new BattleGridCoord(grid[1] / 1000, grid[0] / 1000);
            if (BattleGridUtils.TryGetCellCenter(coord, out center.x, out center.y) &&
                grid[0] % 1000 == 0 && grid[1] % 1000 == 0)
                return true;

            BattleLog.LogError($"MoveParam 格子无效 skillId={skillId} grid=[{grid[0]},{grid[1]}]");
            return false;
        }

        private static bool TryGetSkillMoveTarget(List<EntityBase> list, EntityBase attackEntity,
            SkillCfg skillCfg, SkillEffectCfg effectCfg, out TSVector2 target)
        {
            target = default;
            JInt offAtkDis = attackEntity.AttackComponent.OffAtkDis.AsInt();
            SkillTargetParam param = new SkillTargetParam(effectCfg, skillCfg.AtkRange + offAtkDis);
            List<EntityBase> targets = FindSkillTargets(list, attackEntity, ref param);
            if (BattleUtils.TryGetNormalStrikeFollowupTarget(attackEntity, out EntityBase normalStrikeTarget))
            {
                targets.Clear();
                targets.Add(normalStrikeTarget);
            }

            for (int i = 0; i < targets.Count; i++)
            {
                MoveComponent move = targets[i].MoveComponent;
                if (!BattleUtils.IsLifeBodyEx(targets[i]) || move == null)
                    return false;
                target.x += move.PosX;
                target.y += move.PosY;
            }
            if (targets.Count > 1)
            {
                target.x /= targets.Count;
                target.y /= targets.Count;
            }
            return targets.Count > 0;
        }

        /// <summary>
        /// 去程到达后执行主动技能、武器追加效果以及 passiveEffect
        /// 返回全部释放动作可以结束的最早逻辑时间
        /// </summary>
        public static JLong ExecuteMoveSkillEffects(EntityBase attackEntity, int skillId)
        {
            SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillId);
            if (skillCfg == null)
            {
                BattleLog.LogError("Move SkillCfg is null, SkillId = " + skillId);
                return attackEntity.World.CurTime;
            }

            SkillEffectCfg effectCfg = BattleCfgManager.SkillEffectColl.GetDataById(skillCfg.SkillToEffect);
            if (effectCfg == null)
            {
                BattleLog.LogError("Move SkillEffectCfg is null, SkillId = " + skillId + " SkillEffectId = " + skillCfg.SkillToEffect);
                return attackEntity.World.CurTime;
            }

            ExecuteSkillEffects(attackEntity.World.EntityList, attackEntity, skillCfg, effectCfg);
            return GetSkillEffectReleaseEndTime(attackEntity, skillCfg);
        }

        /// <summary>
        /// 在当前位置执行主动技能效果、武器追加效果和 passiveEffect
        /// </summary>
        private static void ExecuteSkillEffects(List<EntityBase> list, EntityBase attackEntity,
            SkillCfg skillCfg, SkillEffectCfg effectCfg)
        {
            CampComponent casterCamp = attackEntity.CampComponent;
            BattleLog.Log(true, "#00BFFF", $"[技能释放] time:{attackEntity.World.CurTime} 释放者EntityId:{attackEntity.ID} 释放者CfgId:{casterCamp.CfgId} 类型:{casterCamp.ObjectType} 阵营:{casterCamp.CampType} SkillId:{skillCfg.Id}");

            CommandUtils.CreateAttackCommand(attackEntity, skillCfg.Id);
            List<EntityBase> attackTargets = _NoCheckAttackSkill(list, attackEntity, skillCfg, effectCfg);
            ScheduleRepeatBullets(attackEntity, skillCfg, effectCfg, attackTargets);
            SkillWeaponCfg skillWeaponCfg = DoSkillWeaponEff(attackEntity, skillCfg.Skill,
                SkillWeaponWrapId.ChangeEffId, out List<int> cfgParams);
            if (skillWeaponCfg != null)
            {
                for (int i = 0; i < cfgParams.Count; i++)
                {
                    SkillEffectCfg effectCfg2 =
                        BattleCfgManager.SkillEffectColl.GetDataById(cfgParams[i]);
                    _NoCheckAttackSkill(list, attackEntity, skillCfg, effectCfg2, true);
                }
            }

            SkillAnimationCfg skillAnimationCfg =
                BattleCfgManager.SkillAnimationColl.GetDataById(skillCfg.Skill);
            if (skillAnimationCfg != null)
                BattleUtils.AddTrackMove(attackEntity, skillAnimationCfg);

            if (skillCfg.SkillType == (int)SkillType.NormalAttack && skillCfg.PassiveEffect != null)
            {
                ListenerUtils.CheckListener(ListenerType.UseNormalSkill, attackEntity, attackEntity);
                for (int i = 0; i < skillCfg.PassiveEffect.Count; i++)
                {
                    JInt passiveEffectId = skillCfg.PassiveEffect[i];
                    DoSkillEffect(passiveEffectId, skillCfg, attackEntity);
                }
            }
        }

        /// <summary>
        /// 计算技能动作、延迟效果和连发子弹全部释放完成的最早逻辑时间
        /// </summary>
        private static JLong GetSkillEffectReleaseEndTime(EntityBase attackEntity, SkillCfg skillCfg)
        {
            JLong endTime = attackEntity.World.CurTime + skillCfg.ActionDuration;
            SkillComponent skillComponent = attackEntity.SkillComponent;
            if (skillComponent != null)
            {
                for (int i = 0; i < skillComponent.RepeatBuffs.Count; i++)
                {
                    RepeatBuffData repeatBuff = skillComponent.RepeatBuffs[i];
                    if (repeatBuff.SkillId == skillCfg.Id && repeatBuff.RunTime > endTime)
                        endTime = repeatBuff.RunTime;
                }
            }

            if (IsRepeatBulletSkill(skillCfg) && skillCfg.AtkNum > 1)
            {
                JLong lastBulletTime = attackEntity.World.CurTime + (skillCfg.AtkNum - 1) * BattleConst.RepeatBulletIntervalFrames * 1000 / BattleConst.USE_FRAME_SPEED;
                if (lastBulletTime > endTime)
                    endTime = lastBulletTime;
            }

            return endTime;
        }

        /// <summary>
        /// 检查指定技能是否仍有待处理的 RepeatBuff 效果
        /// </summary>
        public static bool HasPendingSkillEffects(EntityBase attackEntity, int skillId)
        {
            SkillComponent skillComponent = attackEntity.SkillComponent;
            if (skillComponent == null)
                return false;

            for (int i = 0; i < skillComponent.RepeatBuffs.Count; i++)
            {
                if (skillComponent.RepeatBuffs[i].SkillId == skillId)
                    return true;
            }

            return false;
        }

        //检查技能替换
        private static SkillCfg CheckReplaceMap(EntityBase attackEntity, SkillCfg skillCfg)
        {
            if (skillCfg == null || attackEntity == null || attackEntity.SkillComponent == null ||
                !attackEntity.SkillComponent.SkillReplaceMap.TryGetValue(skillCfg.Id, out int replaceSkillId))
            {
                return skillCfg;
            }

            SkillCfg replaceSkillCfg = BattleCfgManager.SkillColl.GetDataById(replaceSkillId);
            return replaceSkillCfg ?? skillCfg;
        }

        /// <summary>
        /// 取得实体下一次实际会释放的技能配置 已包含SkillReplaceMap的技能替换        
        /// </summary>
        public static SkillCfg GetNextUseSkillCfg(EntityBase entity)
        {
            if (entity == null || entity.SkillComponent == null)
                return null;

            SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(entity.SkillComponent.NextUseSKill);
            return CheckReplaceMap(entity, skillCfg);
        }

        /// <summary>
        /// 按替换后的技能刷新警戒距离和命中范围        
        /// </summary>
        public static void RefreshAttackRangeByReplaceMap(SkillComponent skillComp)
        {
            if (skillComp == null || skillComp.Entity == null)
                return;

            AttackComponent attackComp = skillComp.Entity.AttackComponent;
            if (attackComp == null)
                return;

            SkillCfg skillCfg = GetNextUseSkillCfg(skillComp.Entity);
            if (skillCfg == null)
            {
                // 没有可释放技能的单位（如NextUseSkill为0的克隆体）保留原有射程 不能被重置成配置值
                BattleLog.LogError($"技能替换后刷新射程失败 entityId={skillComp.Entity.ID} nextUseSkill={skillComp.NextUseSKill}");
                return;
            }

            attackComp.AttackDis = BattleUtils.GridToWorld(skillCfg.AtkDistance + attackComp.OffAtkDis);
            attackComp.AttackRange = BattleUtils.GridToWorld(skillCfg.AtkRange + attackComp.OffAtkDis);
        }

        //不会检测资源消耗，直接使用
        private static List<EntityBase> _NoCheckAttackSkill(List<EntityBase> list, EntityBase attackEntity, SkillCfg skillCfg, SkillEffectCfg effectCfg, bool isForceNearAtk = false)
        {
            JInt OffAtkDis = attackEntity.AttackComponent.OffAtkDis.AsInt();
            SkillTargetParam param = new SkillTargetParam(effectCfg,skillCfg.AtkRange + OffAtkDis);
            //选中目标
            List<EntityBase> beAttackEnitys = FindSkillTargets(list, attackEntity, ref param);
            if (BattleUtils.TryGetNormalStrikeFollowupTarget(attackEntity, out EntityBase normalStrikeTarget))
            {
                beAttackEnitys.Clear();
                beAttackEnitys.Add(normalStrikeTarget);
            }
            if (beAttackEnitys.Count > 0)
                CheckLookDir(beAttackEnitys, attackEntity);
            else
            {
                List<EntityBase> targetList = new List<EntityBase>();
                for (int i = 0; i < list.Count; i++) 
                {
                    EntityBase entity = list[i];
                    if ((BattleUtils.IsMonster(entity.CampComponent) || BattleUtils.IsHero(entity.CampComponent)) && BattleUtils.IsLifeBody(entity))
                    {
                        if (entity.CampComponent.CampType != attackEntity.CampComponent.CampType)
                            targetList.Add(entity);
                    }
                }
                beAttackEnitys = FindTargetsRange(targetList,attackEntity,ref param);
                CheckLookDir(beAttackEnitys, attackEntity);
            }

            if (isForceNearAtk)
            {
                AddRepeatBuf(attackEntity, effectCfg, skillCfg.Id);
            }
            else
            {
                if (skillCfg.AtkType == (int)ATTACK_TYPE.Far)
                {
                    CreateBullets(attackEntity, skillCfg, effectCfg, beAttackEnitys);
                }
                else
                {
                    AddRepeatBuf(attackEntity, effectCfg, skillCfg.Id);
                }
            }
            

            string str = "";
            for (int i = 0; i < beAttackEnitys.Count; i++)
            {
                str = str + beAttackEnitys[i].ID + ",";
            }

            BattleLog.Log("time:" + attackEntity.World .CurTime  + " CheckAttackSkill skillid :" +skillCfg.Id + " attack: " + attackEntity.ID +" select beattacker : " + str );
            return beAttackEnitys;
        }

        private static bool IsRepeatBulletSkill(SkillCfg skillCfg)
        {
            return skillCfg != null && skillCfg.AtkNum > 1 &&
                   skillCfg.AtkType == (int)ATTACK_TYPE.Far && skillCfg.BulletId > 0;
        }

        /// <summary>
        /// 为远程子弹技能调度 AtkNum - 1 次后续发射，首发由当前技能释放流程立即创建。
        /// </summary>
        private static void ScheduleRepeatBullets(EntityBase attackEntity, SkillCfg skillCfg,
            SkillEffectCfg effectCfg, List<EntityBase> attackTargets)
        {
            if (!IsRepeatBulletSkill(skillCfg) || attackTargets == null || attackTargets.Count <= 0)
                return;

            BulletCfg bulletCfg = BattleCfgManager.BulletColl.GetDataById(skillCfg.BulletId);
            if (bulletCfg == null)
                return;

            SkillAnimationCfg animationCfg = BattleCfgManager.SkillAnimationColl.GetDataById(skillCfg.Skill);
            if (animationCfg != null && animationCfg.BulletFrame != null &&
                animationCfg.BulletWaveTime != null &&
                animationCfg.BulletWaveTime.Count > 0)
            {
                BattleLog.LogError("Repeat bullet skill ignores BulletWaveTime, SkillId = " + skillCfg.Id);
            }

            EntityWorld world = attackEntity.World as EntityWorld;
            if (world == null || world.Sim == null || world.Sim.battleTime == null)
                return;

            int attackEntityId = attackEntity.ID;
            float repeatInterval = BattleConst.RepeatBulletIntervalFrames /
                                   (float)BattleConst.USE_FRAME_SPEED;
            for (int i = 1; i < skillCfg.AtkNum; i++)
            {
                float delayTime = repeatInterval * i;
                world.Sim.battleTime.CreateSchedule(() =>
                {
                    CreateRepeatBullet(world, attackEntityId, skillCfg, effectCfg);
                }, delayTime);
            }
        }

        /// <summary>
        /// 到点后重新获取施法者和当前合法目标，只创建本次连发对应的子弹。
        /// </summary>
        private static void CreateRepeatBullet(EntityWorld world, int attackEntityId, SkillCfg skillCfg,
            SkillEffectCfg effectCfg)
        {
            if (!world.TryGetEntity(attackEntityId, out EntityBase attackEntity))
                return;

            LifeComponent lifeComponent = attackEntity.LifeComponent;
            if (!BattleUtils.IsLifeBody(attackEntity) || lifeComponent == null ||
                !lifeComponent.IsExecutable || lifeComponent.LifeHP < 0)
                return;

            JInt offAtkDis = attackEntity.AttackComponent.OffAtkDis.AsInt();
            SkillTargetParam param = new SkillTargetParam(effectCfg, skillCfg.AtkRange + offAtkDis);
            List<EntityBase> beAttackEntities = FindSkillTargets(world.m_entityList, attackEntity, ref param);
            if (beAttackEntities.Count <= 0)
                return;

            CheckLookDir(beAttackEntities, attackEntity);
            CreateBullets(attackEntity, skillCfg, effectCfg, beAttackEntities);
        }

        private static void AddRepeatBuf(EntityBase attack, SkillEffectCfg skillEffectCfg, JInt skillId)
        {
            // BattleLog.LogError("----AddRepeatBuf skillEffectCfg id = " + skillEffectCfg.Id);
            JInt count = skillEffectCfg.StatusId.Count;
            SkillComponent skillComp = attack.SkillComponent;
            if(skillComp == null)
                return;
            for (int j = 0; j < count; j++)
            {
                JInt time = attack.World.CurTime + (int)skillEffectCfg.EffectDelay[j];
                time = time - 60 > 0 ? time - 60 : time; //逻辑上的异步 会导致实际效果晚几帧，所以这里提前一下
                RepeatBuffData rbData = new RepeatBuffData(attack.ID, skillId, skillEffectCfg.Id, j, time);
                skillComp.RepeatBuffs.Add(rbData);
            }
        }

        private static void CreateBullets(EntityBase attack, SkillCfg skillCfg, SkillEffectCfg effectCfg, List<EntityBase> beAttackEnitys) 
        { 
            JInt count = beAttackEnitys.Count;
            if (count <= 0)
                return;
            EntityWorld world = attack.World as EntityWorld;
            BulletCfg bulletCfg = BattleCfgManager.BulletColl.GetDataById(skillCfg.BulletId);
            if (bulletCfg == null)
            {
                BattleLog.LogError("----Skill System CreateBullets cfg is null, BulletId = " + skillCfg.BulletId + " skillCfg Id:"+skillCfg.Id);
                return;
            }
            bool forceSingleWave = IsRepeatBulletSkill(skillCfg);
            if (bulletCfg.TrackType == (int)BulletType.Bulldozer)
            {
                //根据子弹类型创建， 推土机子弹不管目标多少都只创建一个
                CreateBulletExtra(world, effectCfg, attack, bulletCfg, skillCfg, beAttackEnitys, forceSingleWave);
            }
            else if (bulletCfg.TrackType == (int)BulletType.GlobalScreen)
            {
                CreateBulletExtra(world, effectCfg, attack, bulletCfg, skillCfg, beAttackEnitys, forceSingleWave);
            }
            else if (bulletCfg.TrackType == (int)BulletType.Split)
            {
                //分裂类型只创建一发母弹，母弹命中后再按 bulletParam 生成分裂子弹。
                //目标列表可能包含多个单位，但母弹沿用 Line 的单目标初始射击方向。
                List<EntityBase> list = new List<EntityBase> { beAttackEnitys[0] };
                CreateBulletExtra(world, effectCfg, attack, bulletCfg, skillCfg, list, forceSingleWave);
            }
            else
            {
                for (int i = 0; i < count; i++)
                {
                    List<EntityBase> list = new List<EntityBase>();
                    list.Add(beAttackEnitys[i]);
                    if (bulletCfg.TrackType == (int)BulletType.Parabola)
                    {
                      
                        CreateBulletExtra(world, effectCfg, attack, bulletCfg, skillCfg, list, forceSingleWave);
                    }
                    else
                    {
                       
                        CreateBulletExtra(world, effectCfg, attack, bulletCfg, skillCfg, list, forceSingleWave);
                    }
                }
            }
            

        }

        private static void CreateBulletExtra(EntityWorld world, SkillEffectCfg effectCfg, EntityBase attack,
            BulletCfg bulletCfg, SkillCfg skillCfg, List<EntityBase> beAttackEnitys, bool forceSingleWave)
        {
            //忽略动画多波配置，每次连发触发只创建一波
            if (forceSingleWave)
            {
                _CreateBulletExtra(world, effectCfg, attack, bulletCfg, skillCfg, beAttackEnitys, 0);
                return;
            }
            SkillAnimationCfg skillAnimationcfg = BattleCfgManager.SkillAnimationColl.GetDataById(skillCfg.Skill);
            //延时逻辑
            if (skillAnimationcfg != null && skillAnimationcfg.BulletFrame != null)
            {
                if (skillAnimationcfg.BulletWaveTime == null)
                {
                    int count = skillAnimationcfg.BulletFrame.Count;
                    for (int i = 0; i < count; i++)
                    {
                        _CreateBulletExtra(world, effectCfg, attack, bulletCfg, skillCfg, beAttackEnitys, i);
                    }
                }
                else
                {
                    int count1 = skillAnimationcfg.BulletWaveTime.Count;
                    for (int j = 0; j < count1; j++)
                    {
                        float delayTime = skillAnimationcfg.BulletWaveTime[j] / 1000f;
                        world.Sim.battleTime.CreateSchedule(() =>
                        {
                            int count = skillAnimationcfg.BulletFrame.Count;
                            for (int i = 0; i < count; i++)
                            {
                                _CreateBulletExtra(world, effectCfg, attack, bulletCfg, skillCfg, beAttackEnitys, i);
                            }
                        }, delayTime);
                    }
                   
                }
            }
            else
            {
                _CreateBulletExtra(world, effectCfg, attack, bulletCfg, skillCfg, beAttackEnitys, 0);
            }
        }
        
        private static void _CreateBulletExtra(EntityWorld world, SkillEffectCfg effectCfg, EntityBase attack,
            BulletCfg bulletCfg, SkillCfg skillCfg, List<EntityBase> beAttackEnitys, int index)
        {
            EntityBase bulletEntity = null;
            if (bulletCfg.TrackType == (int)BulletType.Bulldozer)
            {
                //根据子弹类型创建，推土机子弹不管目标多少都只创建一个
                bulletEntity =
                    BornManager.Instance.CreateBullet(world, effectCfg, bulletCfg, skillCfg.Id, attack, beAttackEnitys);
            }
            else if (bulletCfg.TrackType == (int)BulletType.GlobalScreen)
            {
                bulletEntity = BornManager.Instance.CreateBullet(world, effectCfg, bulletCfg, skillCfg.Id,
                    attack, beAttackEnitys);
            }
            else if (bulletCfg.TrackType == (int)BulletType.Parabola)
            {
                bulletEntity =
                    BornManager.Instance.CreateParabolaBullet(world, effectCfg, bulletCfg, attack, beAttackEnitys, skillCfg.Id);
            }
            else
            {
                bulletEntity = BornManager.Instance.CreateBullet(world, effectCfg, bulletCfg,
                    skillCfg.Id, attack, beAttackEnitys);
            }
          
            SkillAnimationCfg skillAnimationcfg = BattleCfgManager.SkillAnimationColl.GetDataById(skillCfg.Skill);
            if (skillAnimationcfg != null && skillAnimationcfg.BulletFrame != null && bulletEntity != null)
            {
                // if (bulletEntity.TrackComponent == null)
                // {
                //     TrackComponent trackComponent = bulletEntity.World.componentPool.GetObject<TrackComponent>();
                //     bulletEntity.AddComp(trackComponent);
                // }
                // BattleUtils.AddTrackMove(bulletEntity, skillAnimationcfg, true, index);
            }
            if (bulletCfg.TrapId > 0 && bulletEntity != null)
            {
                MoveComponent moveComponent2 = bulletEntity.MoveComponent;
                CampComponent campComponent2 = bulletEntity.CampComponent;
                int heroEntityId = bulletEntity.LifeComponent.CreateEntityId;
                if (bulletCfg.TrapDelay > 0)
                {
                    bulletEntity.World.Sim.battleTime.CreateSchedule(() => {
                        if (bulletEntity != null && BattleUtils.IsLifeBodyEx(bulletEntity))
                        {
                            BornManager.Instance.CreateTrap(bulletEntity.World as EntityWorld, campComponent2.CampType, bulletCfg.TrapId, moveComponent2.PosX, moveComponent2.PosY, bulletEntity.World.CurTime, heroEntityId, bulletEntity.ID, skillCfg.Id);
                        }
                    }, bulletCfg.TrapDelay / 1000f);
                }
                else
                {
                    BornManager.Instance.CreateTrap(bulletEntity.World as EntityWorld, campComponent2.CampType, bulletCfg.TrapId, moveComponent2.PosX, moveComponent2.PosY, bulletEntity.World.CurTime, heroEntityId, bulletEntity.ID, skillCfg.Id);
                }
          
            }
        }

        private static SkillData SetMainSkillCD(SkillComponent skillComp,SkillCfg skillCfg)
        {
            JInt skillId = skillCfg.Id;
            if(skillComp.MainSkills.TryGetValue(skillCfg.Id,out var skillData))
            {  
                JLong curTime = skillComp.World.CurTime;
                //当前还有CD正在计算时间
                // if(skillData.SkillUseCD > curTime)
                // { 
                //     SetMainSkillData(skillComp,skillId,ref skillData);
                //     return skillData;
                // }
                //这里计算的是最大使用时间 
                if (skillData.IsNormal)
                {
                    float scale = BattleCalcUtils.GetAtkSpeedScale(
                        skillComp.Entity.AttrComponent, skillComp.InitAtkSpeed);
                    int len = skillCfg.SkillCd.Count;
                    int idx = (skillComp.RandomIdx + 1) % len;
                    int cd = skillCfg.SkillCd[idx];
                    skillData.SkillUseCD = skillComp.World.CurTime + (int)(cd/scale);
                }
                else
                    skillData.SkillUseCD = GetMainSkillUseCD(skillData,skillComp);
                skillData.UseIndex += 1;
                SetMainSkillData(skillComp,skillId,ref skillData);
            }
            else
            {
                BattleLog.LogError("错误的主动技能。"+skillCfg.Id);
            } 
            return skillData;
        }

        //计算技能使用时间
        public static JLong GetMainSkillUseCD(SkillData mainSkill,SkillComponent skillComp)
        { 
            JInt skillId = mainSkill.SkillId;
            //因除了英雄，其他怪物和随从都是主动释放技能，所以他的普攻CD，是在这里处理的
            JLong cfgSkillCD = mainSkill.SkillCD;
            JLong skillCD = cfgSkillCD;
            skillCD = BattleCalcUtils.GetSkillCDTime(skillComp.Entity,skillCD);
            // bool isDecCD = skillComp.Entity.StatusComponent.GetStatus(BuffSpecialTag.DecCD);
            // if (isDecCD)
            // {
            //     SkillStatusCfg statusCfg2 = BuffUtils.GetStatusFromSpecialTag(skillComp.Entity, BuffSpecialTag.DecCD);
            //     if (statusCfg2 != null)
            //     {
            //         skillCD -= statusCfg2.StatusDmg[0];
            //     }
            // }
            return skillComp.World.CurTime + skillCD;
        }

        //获取技能的详细信息
        public static SkillData GetMainSkillData(EntityBase entity,int id)
        { 
            SkillComponent skillComp = entity.SkillComponent;
            return GetMainSkillData(skillComp,id);
        }

        public static SkillData GetMainSkillData(SkillComponent skillComp,int id)
        {  
            if(skillComp.MainSkills.TryGetValue(id,out var skillData))
                return skillData;
            return skillData;
        }


        public static void AddMainSKill(SkillComponent skillComp,int id, bool isNormal, bool defaultAuto = false)
        {
            SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(id);
            if(skillCfg == null)
            {
                BattleLog.LogError("=====AddMainSKill skillCfg is null skillId = " + id);
                return;
            }
            JInt groupId = skillCfg.Skill;
            int cd = skillCfg.SkillCd == null ? 0 : skillCfg.SkillCd[0];
            SkillData skillData = BattleCache.GetSkillData().Init(skillCfg.Id, cd, 0, groupId, isNormal);
            skillData.IsAuto = defaultAuto;
            skillComp.MainSkills.Add(skillCfg.Id,skillData);
        }

        public static void AddPassSkill(SkillComponent skillComp,int id,int groupId)
        {
            SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(id);
            int cd = skillCfg.SkillCd == null ? 0 : skillCfg.SkillCd[0];
            SkillData skillData = BattleCache.GetSkillData().Init(skillCfg.Id, cd, 0, groupId, false);
            skillComp.PassSkills.Add(skillCfg.Id,skillData);
        }

        //移除所有技能
        public static void RemoveAllSkill(SkillComponent skillComp)
        {
            if(skillComp == null)
                return;
            var world = skillComp.World;
            foreach(int skillId in skillComp.MainSkills.Keys)
            {
                SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillId);
                SkillUtils.RemoveBuffBySkill(world.EntityList,skillCfg,skillComp.Entity.ID);
            }
            skillComp.MainSkills.Clear();
            foreach(int skillId in skillComp.PassSkills.Keys)
            {
                SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillId);
                SkillUtils.RemoveBuffBySkill(world.EntityList,skillCfg,skillComp.Entity.ID);
            }
            skillComp.PassSkills.Clear();
        }


        public static void SetMainSkillData(SkillComponent skillComp,int skillId,ref SkillData skillData)
        {
            skillComp.MainSkills[skillId] = skillData;
        }

        // //刷新被动技能
        // public static void RefreshPassSkill(EntityBase entity,List<SkillEntity> skills)
        // {
        //     if(!BattleUtils.IsLifeBodyEx(entity))
        //         return;
        //     SkillComponent skillComp = entity.SkillComponent; 
        //     JInt count = skillComp.PassSkills.Keys.Count;
        //     for(int i=count-1;i>=0;i--)
        //     {
        //         JInt skillId = skillComp.PassSkills.Keys[i];
        //         SkillData skillData = skillComp.PassSkills[skillId];
        //         RemovePassSkill(skillComp,skillId);
        //     }  
        //     BuffUtils.RemoveFinishBuffData(entity);
        //     SetPassSkill(skillComp,skills);
        //     // SetEffectSkill(skillComp,DataCenter.SkillData.data.EffectSkill,DataCenter.SkillData.data.Skills);
        // } 

        // public static void SetPassSkill(SkillComponent skillComp, List<SkillEntity> passSKill)
        // {
        //     foreach(var skillData in passSKill)
        //     {
        //         SkillCfg skillCfg = DataCenter.SkillData.GetSkillCfg(skillData.SkillGrowId, skillData.GetSkillLv());
        //         if(skillCfg != null)
        //         {
        //             var entitys = skillComp.World.EntityList; 
        //             DoPassiveSkill(entitys, skillComp.Entity, skillCfg);
        //             //添加到被动记录 
        //             AddPassSkill(skillComp,skillCfg.Id, skillData.SkillGrowId);
        //         }
        //     }
        // }

        // public static void RemovePassSkill(SkillComponent skillComp,int skillId)
        // { 
        //     var world = skillComp.World;
        //     SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillId);
        //     SkillUtils.RemoveBuffBySkill(world.EntityList,skillCfg,skillComp.Entity.ID);
        //     BattleCache.PushSkillData(skillComp.PassSkills[skillId]);
        //     skillComp.PassSkills.Remove(skillId);
        // } 

        //获取下一次使用的技能
        public static JInt GetNextUseSkill(EntityBase entity)
        {
            if(!BattleUtils.IsLifeBody(entity))
                return 0;
            //配置表已经被清空
            if (BattleCfgManager.SkillColl == null)
                return 0;
            SkillComponent skillComp = entity.SkillComponent;
            List<SkillData> useSkills = new List<SkillData>();
            useSkills.Clear();
            LifeComponent lifeComp = skillComp.Entity.LifeComponent;
            int normalSkillId = 0;            
            bool autoUse = skillComp.AutoUse ;
            foreach(int key in skillComp.MainSkills.Keys)
            {
                SkillData skillData = skillComp.MainSkills[key];
                SkillCfg cfg = BattleCfgManager.SkillColl.GetDataById(skillData.SkillId);
                if (skillData.IsNormal)
                    normalSkillId = skillData.SkillId;
                else if (autoUse)
                    useSkills.Add(skillData);
            }
            if(useSkills.Count > 1)
            {
                useSkills.Sort((a,b)=>
                {
                    if (a.UseIndex == b.UseIndex)
                    {
                        if (a.SoltIdx == b.SoltIdx)
                            return a.SkillId - b.SkillId;
                        return (int)(a.SoltIdx - b.SoltIdx);
                    }
                    return (int)(a.UseIndex - b.UseIndex);
                });
            }
            //按理说必须大于0
            if (useSkills.Count > 0)
            {
                if (useSkills[0].SkillUseCD <= skillComp.World.CurTime)
                    return useSkills[0].SkillId;
                return normalSkillId;
            }
            // BattleLog.LogError("GetNextUseSkill == null, skillId = 0 ");
            return normalSkillId;
        }

        //组装技能
        public static void DoPackageSkill(EntityBase heroEntity)
        {
            SkillComponent skillComp = heroEntity.SkillComponent;
            for (int i = 0; i < skillComp.MainSkills.Keys.Count; i++)
            {
                SkillData skillData  = skillComp.MainSkills[skillComp.MainSkills.Keys[i]];
                SkillCfg cfg = BattleCfgManager.SkillColl.GetDataById(skillData.SkillId);
                DoPassiveSkill(skillComp.World.EntityList, skillComp.Entity, cfg);
            }

            for (int i = 0; i < skillComp.PassSkills.Keys.Count; i++)
            {
                SkillData skillData  = skillComp.PassSkills[skillComp.PassSkills.Keys[i]];
                SkillCfg cfg = BattleCfgManager.SkillColl.GetDataById(skillData.SkillId);
                DoPassiveSkill(skillComp.World.EntityList, skillComp.Entity, cfg);
            }
        }

        public static void ReDoPackageSkill(EntityBase entity, List<int> skillIds)
        {
            SkillComponent skillComp = entity.SkillComponent;
            List<int> removeSkillIds = new List<int>();
            List<int> addSkillIds = new List<int>();
            Dictionary<int, int> oldSkillCd = new Dictionary<int, int>();
            foreach (var item in skillIds)
            {
                
                if (!skillComp.haveSkillIds.ContainsKey(item))
                {
                    addSkillIds.Add(item);
                }
            }
            
            foreach (var item in skillComp.haveSkillIds)
            {
                bool isHave = false;
                foreach (var item2 in skillIds)
                {
                    if (item.Key == item2)
                    {
                        isHave = true;
                        break;
                    }
                }

                if (!isHave)
                    removeSkillIds.Add(item.Key);
            }
            addSkillIds.Sort((a, b) =>
            {
                return b-a;
            });
            for (int i = 0; i < removeSkillIds.Count; i++)
            {
                int skillId = removeSkillIds[i];
                skillComp.haveSkillIds.Remove(removeSkillIds[i]);
                if (skillComp.MainSkills.ContainsKey(skillId))
                {
                    SkillData skillData = skillComp.MainSkills[skillId];
                    SkillCfg cfg = BattleCfgManager.SkillColl.GetDataById(skillData.SkillId);
                    RemoveBuffBySkill(skillComp.World.EntityList, cfg, entity.ID);
                    oldSkillCd.Add(skillData.SkillId, skillData.SkillCD);
                    skillComp.MainSkills.Remove(skillId);
                }
                
                if (skillComp.PassSkills.ContainsKey(skillId))
                {
                    SkillData skillData = skillComp.PassSkills[skillId];
                    SkillCfg cfg = BattleCfgManager.SkillColl.GetDataById(skillData.SkillId);
                    RemoveBuffBySkill(skillComp.World.EntityList, cfg, entity.ID);
                    oldSkillCd.Add(skillData.SkillId, skillData.SkillCD);
                    skillComp.PassSkills.Remove(skillId);
                }
            }

            int defaultUseCount = 0;
            foreach (var key in skillComp.MainSkills.Keys)
            {
                SkillData skillData = skillComp.MainSkills[key];
                if (defaultUseCount > skillData.UseIndex)
                {
                    defaultUseCount = skillData.UseIndex;
                }
            }
            for (int i = 0; i < addSkillIds.Count; i++)
            {
                int skillid = addSkillIds[i];
                SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(skillid);
                if (skillCfg == null)
                {
                    BGame.Battle.BattleLog.LogError(" /skillid:" + skillid);
                    continue;
                }
                skillComp.haveSkillIds.Add(skillCfg.Id, 1);
                int cd = skillCfg.SkillCd == null ? 0 : skillCfg.SkillCd[0];
                SkillData skillData = BattleCache.GetSkillData().Init(skillCfg.Id, cd, 0, skillCfg.Id, false);
                skillData.UseIndex = defaultUseCount;
                if (skillCfg.SkillType == (int)SkillType.NormalAttack) //主动技能
                    skillComp.MainSkills.Add(skillCfg.Id, skillData);
                else
                    skillComp.PassSkills.Add(skillCfg.Id, skillData);
                DoPassiveSkill(skillComp.World.EntityList, skillComp.Entity, skillCfg);
            }
            
            //排序
            for (int i = 0; i < skillIds.Count; i++)
            {
                int skillId = skillIds[i];
                if (skillComp.MainSkills.ContainsKey(skillId))
                {
                    SkillData skillData = skillComp.MainSkills[skillId];
                    skillData.SoltIdx = i;
                }
            }
        }

        private static void RecordGlobalBuff(EntityBase entity, SkillCfg cfg)
        {
            if (cfg.InnateSkill == null)
                return;
            GlobalBuffSingletonComponent globalBuff = entity.World.GetSingletonComp<GlobalBuffSingletonComponent>();
            //如果是全局buff
            for (int i = 0; i < cfg.InnateSkill.Count; i++)
            {
                SkillEffectCfg skillEffectCfg =
                    BattleCfgManager.SkillEffectColl.GetDataById(cfg.InnateSkill[i]);
                for (int j = 0; j < skillEffectCfg.StatusId.Count; j++)
                {
                    SkillStatusCfg skillStatusCfg =
                        BattleCfgManager.SkillStatusColl.GetDataById(skillEffectCfg.StatusId[j]);
                    if (skillStatusCfg.GlobalFlag > 0)
                    {
                        if ((SelectTargetCampType)skillEffectCfg.SkillObj == SelectTargetCampType.Enemy && !globalBuff.DefGlobalBuffDatas.ContainsKey(skillStatusCfg.Id))
                            globalBuff.DefGlobalBuffDatas.Add(skillStatusCfg.Id, 1);
                        else if ((SelectTargetCampType)skillEffectCfg.SkillObj != SelectTargetCampType.Enemy && !globalBuff.AtkGlobalBuffDatas.ContainsKey(skillStatusCfg.Id))
                            globalBuff.AtkGlobalBuffDatas.Add(skillStatusCfg.Id, 1);
                    }
                }
            }
        }

        private static void DeleteGlobalBuff(EntityBase entity, SkillCfg cfg)
        {
            if (cfg.InnateSkill == null)
                return;
            GlobalBuffSingletonComponent globalBuff = entity.World.GetSingletonComp<GlobalBuffSingletonComponent>();
            //如果是全局buff
            for (int i = 0; i < cfg.InnateSkill.Count; i++)
            {
                SkillEffectCfg skillEffectCfg =
                    BattleCfgManager.SkillEffectColl.GetDataById(cfg.InnateSkill[i]);
                for (int j = 0; j < skillEffectCfg.StatusId.Count; j++)
                {
                    SkillStatusCfg skillStatusCfg =
                        BattleCfgManager.SkillStatusColl.GetDataById(skillEffectCfg.StatusId[j]);
                    if (skillStatusCfg.GlobalFlag > 0)
                    {
                        if ((SelectTargetCampType)skillEffectCfg.SkillObj == SelectTargetCampType.Enemy)
                            globalBuff.DefGlobalBuffDatas.Remove(skillStatusCfg.Id);
                        else
                            globalBuff.AtkGlobalBuffDatas.Remove(skillStatusCfg.Id);
                    }
                }
            }
        }
        
        //自我净化 剔除非永久buff/恢复满血
        public static void DoCleanSelf(EntityBase entity)
        {
            var list = entity.BuffComponent.BuffDatas;
             JInt len = list.Count;
             for (int i = 0; i < len; i++)
             {
                 JInt buffId = list.Keys[i];
                 List<BuffData> buffDatas = list[buffId];
                 SkillStatusCfg cfg = BattleCfgManager.SkillStatusColl.GetDataById(buffId);
                 foreach(BuffData buffData in buffDatas)
                 { 
                     if (cfg.Duration != -1)
                     {
                         buffData.BuffState = BUFF_STATE.Finish;
                     }
                 } 
             }
        }
        
        public static SkillWeaponCfg DoSkillWeaponEff(EntityBase entity, int skillGroupId, SkillWeaponWrapId wrapId, out List<int> cfgParams)
        {
            SkillComponent skillComponent = entity.SkillComponent;
            cfgParams = null;
            if (skillComponent == null)
                return null;
            if (!skillComponent.SkillWeaponMap.ContainsKey(skillGroupId))
                return null;
            List<int> ids = skillComponent.SkillWeaponMap[skillGroupId];
            SkillWeaponCfg cfg = null;
            for (int j = 0; j < ids.Count; j++)
            {
                cfg = BattleCfgManager.SkillWeaponColl.GetDataById(ids[j]);
                for (int i = 0; i < cfg.Effect.Count; i++)
                {
                    if (cfg.Effect[i] == (int)wrapId)
                    {
                        if (cfgParams != null)
                            cfgParams = CombineWeaponEff(wrapId, cfgParams, cfg.EffectParam[i]);
                        else
                            cfgParams = cfg.EffectParam[i];
                        break;
                    }
                }
            }

            if (cfgParams == null)
                return null;
          
            return cfg;
        }

        public static List<int> CombineWeaponEff(SkillWeaponWrapId wrapId, List<int> cfgParamsA,  List<int> cfgParamsB)
        {
            List<int> ret = new List<int>();
            switch (wrapId)
            {
                case SkillWeaponWrapId.ChangeHurtPer:
                    ret.Add(cfgParamsA[0] + cfgParamsB[0]);
                    break;
                case SkillWeaponWrapId.ChangeBuffTime:
                    if (cfgParamsA[0] == 0 && cfgParamsB[0] == 0)
                    {
                        ret.Add(0);
                        ret.Add(cfgParamsA[1] + cfgParamsB[1]);
                    }
                    break;
                case SkillWeaponWrapId.ChangeEffId:
                    ret.Add(cfgParamsA[0]);
                    ret.Add(cfgParamsB[0]);
                    break;
            }
            return ret;
        }


        /// <summary>
        /// 按 HeroMerge 固定槽位注册英雄技能：普攻、主动、被动1、被动2。
        /// SkillGroup 与 SpriteSkillLv 按相同下标配对，槽位类型不依赖 SkillCfg.SkillType。
        /// </summary>
        public static bool SetHeroMergeSkills(SkillComponent skillComp, int heroId, int quality)
        {
            if (skillComp == null || skillComp.World == null || skillComp.Entity == null)
            {
                BattleLog.LogError($"SetHeroMergeSkills invalid SkillComponent, heroId={heroId}, quality={quality}");
                return false;
            }

            if (heroId <= 0 || quality <= 0)
            {
                BattleLog.LogError($"SetHeroMergeSkills invalid params, heroId={heroId}, quality={quality}");
                return false;
            }

            if (BattleCfgManager.HeroMergeColl == null || BattleCfgManager.SkillColl == null)
            {
                BattleLog.LogError("SetHeroMergeSkills battle configs are not initialized");
                return false;
            }

            int mergeCfgId = heroId * 100 + quality;
            HeroMergeCfg mergeCfg = BattleCfgManager.HeroMergeColl.GetDataById(mergeCfgId);
            if (mergeCfg == null)
            {
                BattleLog.LogError($"SetHeroMergeSkills HeroMergeCfg is null, heroId={heroId}, quality={quality}, cfgId={mergeCfgId}");
                return false;
            }

            if (mergeCfg.SkillGroup == null || mergeCfg.SpriteSkillLv == null ||
                mergeCfg.SkillGroup.Count != BattleConst.HeroMergeSkillSlotCount ||
                mergeCfg.SpriteSkillLv.Count != BattleConst.HeroMergeSkillSlotCount)
            {
                BattleLog.LogError($"SetHeroMergeSkills invalid slot count, HeroMergeCfg.Id={mergeCfg.Id}");
                return false;
            }

            SkillCfg[] skillCfgs = new SkillCfg[BattleConst.HeroMergeSkillSlotCount];
            for (int i = 0; i < BattleConst.HeroMergeSkillSlotCount; i++)
            {
                HeroMergeSkillSlot slot = (HeroMergeSkillSlot)i;
                int skillGroup = mergeCfg.SkillGroup[i];
                int skillLevel = mergeCfg.SpriteSkillLv[i];
                if (skillGroup == 0 && skillLevel == 0)
                {
                    continue;
                }

                if (skillGroup <= 0 || skillLevel <= 0)
                {
                    BattleLog.LogError($"SetHeroMergeSkills invalid slot, HeroMergeCfg.Id={mergeCfg.Id}, slot={slot}, skillGroup={skillGroup}, skillLevel={skillLevel}");
                    return false;
                }

                SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataBySkillSkillLevel(skillGroup, skillLevel);
                if (skillCfg == null)
                {
                    BattleLog.LogError($"SetHeroMergeSkills SkillCfg is null, HeroMergeCfg.Id={mergeCfg.Id}, slot={slot}, skillGroup={skillGroup}, skillLevel={skillLevel}");
                    return false;
                }

                if (skillComp.MainSkills.ContainsKey(skillCfg.Id) || skillComp.PassSkills.ContainsKey(skillCfg.Id))
                {
                    BattleLog.LogError($"SetHeroMergeSkills duplicate SkillCfg, HeroMergeCfg.Id={mergeCfg.Id}, slot={slot}, skillId={skillCfg.Id}");
                    return false;
                }

                for (int previousIndex = 0; previousIndex < i; previousIndex++)
                {
                    if (skillCfgs[previousIndex] != null && skillCfgs[previousIndex].Id == skillCfg.Id)
                    {
                        BattleLog.LogError($"SetHeroMergeSkills duplicate slot SkillCfg, HeroMergeCfg.Id={mergeCfg.Id}, slot={slot}, skillId={skillCfg.Id}");
                        return false;
                    }
                }

                skillCfgs[i] = skillCfg;
            }

            for (int i = 0; i < skillCfgs.Length; i++)
            {
                HeroMergeSkillSlot slot = (HeroMergeSkillSlot)i;
                SkillCfg skillCfg = skillCfgs[i];
                if (skillCfg == null)
                {
                    continue;
                }

                switch (slot)
                {
                    case HeroMergeSkillSlot.NormalAttack:
                        AddMainSKill(skillComp, skillCfg.Id, true);
                        skillComp.MainSkills[skillCfg.Id].SoltIdx = i;
                        break;
                    case HeroMergeSkillSlot.ActiveSkill:
                        AddMainSKill(skillComp, skillCfg.Id, false);
                        skillComp.MainSkills[skillCfg.Id].SoltIdx = i;
                        break;
                    case HeroMergeSkillSlot.PassiveSkill1:
                    case HeroMergeSkillSlot.PassiveSkill2:
                        AddPassSkill(skillComp, skillCfg.Id, skillCfg.Skill);
                        skillComp.PassSkills[skillCfg.Id].SoltIdx = i;
                        break;
                }
            }

            return true;
        }
    } 
}
