using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BGame.Battle.TrueSync;
using Slot.Config;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    /// <summary>
    /// 碰撞系统计算物体是否碰撞。
    /// </summary>
    public class CollisionSystem : SystemBase
    {
        [Preserve]
        public CollisionSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(CollisionComponent),
                typeof(MoveComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("CollisionSystem Init");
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
                CollisionComponent collisionComp = entity.CollisionComponent;
                if (!collisionComp.IsExecutable)
                    continue;
                BuffComponent buffComp = entity.BuffComponent;
                MoveComponent moveComponent = entity.MoveComponent;
                CampComponent campComp = entity.CampComponent;
                if (BattleUtils.IsTrap(campComp))
                {
                    TrapCollisionCheck(entity, list);
                    continue;
                }

                if (BattleUtils.IsBullet(campComp))
                {
                    BulletCfg bulletCfg = BattleCfgManager.BulletColl.GetDataById(campComp.CfgId);
                    if (bulletCfg.TrackType == (int)BulletType.Bulldozer) 
                    {
                        BulldozerCollisionCheck(entity, list);
                        continue;
                    }
                    else if (bulletCfg.TrackType == (int)BulletType.Throw)
                    {
                        ThrowBulletCollisionCheck(entity, list);
                        continue;
                    }
                    //类型 8 的分裂子弹沿用母弹配置，但只有母弹挂穿透组件
                    else if (bulletCfg.TrackType == (int)BulletType.Penetrate ||
                             (bulletCfg.TrackType == (int)BulletType.SplitPenetrate &&
                              entity.PenetrateBulletComponent != null))
                    {
                        PenetrateBulletCollisionCheck(entity, list);
                        continue;
                    }
                    else if (bulletCfg.TrackType == (int)BulletType.Parabola)
                    {
                        ParabolaComponent parabolaComponent = entity.ParabolaComponent;
                        if (parabolaComponent.FlyTime / 1000f >= parabolaComponent.TotleTime.AsFloat() / 2f)
                        {
                            ParabolaCollisionCheck(entity, list);
                            continue;
                        }
                    }
                    else if (bulletCfg.TrackType == (int)BulletType.LineAtTargetPoint)
                    {
                        TargetPointBulletCollisionCheck(entity);
                        continue;
                    }
                    if (collisionComp.RemainingHitCount > 0)
                    {
                        SplitChildBulletCollisionCheck(entity, list);
                        continue;
                    }
                } 
                //子弹
                if(BattleUtils.IsBullet(campComp) && BattleUtils.IsMoving(moveComponent))
                {
                    JInt len = buffComp.BuffDatas.Count;
                    for (int j = 0; j < len; j++)
                    {
                        JInt buffId = buffComp.BuffDatas.Keys[j];
                        List<BuffData> buffDatas =  buffComp.BuffDatas[buffId];
                        for(int x = 0;x<buffDatas.Count;x++)
                        {
                            BuffData buffData = buffDatas[x];
                            SkillStatusCfg statusCfg = BattleCfgManager.SkillStatusColl.GetDataById(buffData.BuffCfgId);
                            //判断是否触发
                            // if (statusCfg.EffectTrigger != (int)BUFF_TRIGGER_TYPE.ByCollision)
                            //     continue;
                            List<int> targetEntityIds = buffData.TargetEntityIds;
                            JInt size = targetEntityIds.Count;
                            for (int k = 0; k < size; k++)
                            {
                                JInt targetEntityId = targetEntityIds[k]; 
                                if(!entity.World.TryGetEntity(targetEntityId, out var entityB))
                                {
                                    BattleUtils.SetEntityDead(entity);
                                    continue; 
                                }
                                if(BattleUtils.IsLifeBody(entityB))
                                {

                                    if (!BattleUtils.IsCollision(entity, entityB))
                                        continue; 
                                    SplitBulletComponent splitBulletComponent = entity.SplitBulletComponent;
                                    if (splitBulletComponent != null && !splitBulletComponent.HasSplit)
                                    {
                                        BattleUtils.CreateSplitSpecialFxCommands(entityB, entity.CampComponent.CfgId);
                                        CreateSplitBullets(entity, entityB, splitBulletComponent);
                                    }
                                    BulletAllTrigger(buffComp,entityB,entity);
                                    BattleUtils.SetEntityDead(entity);
                                }
                                else
                                {
                                    //死亡目标保留期内仍可作为弹体的飞行终点，但不再触发 Buff 或伤害。
                                    if (BattleUtils.IsCollision(entity, entityB))
                                        BattleUtils.SetEntityDead(entity);
                                } 
                            } 
                        } 
                    }
                }
                //冲刺系统碰撞处理
                CheckAllSprints(entity);
                //选定勾中的目标
                CheckAllPull(entity);
            }
        }

        //钩住目标
        private void CheckAllPull(EntityBase entity)
        {
            PullComponent pullComp = entity.PullComponent;
            if(pullComp == null || pullComp.TargetIds.Count != 0)
                return;
            SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(pullComp.SKillId);
            float range = BattleUtils.GridToWorld(skillCfg.AtkRange).AsFloat();
            List<EntityBase> othersEntitys = BattleUtils.IsCollisions(entity.World.EntityList,entity,range);
            pullComp.TargetIds.Clear();
            if(othersEntitys != null)
            {
                for(int c = 0;c<othersEntitys.Count;c++)
                {
                    EntityBase targetEntity = othersEntitys[c];
                    if(!BattleUtils.IsLifeBody(targetEntity) || targetEntity.ID == entity.ID)
                        continue;
                    CampComponent campComp = targetEntity.CampComponent;
                    //只有英雄，怪物，随从才能被选中
                    if(BattleUtils.IsHero(campComp) || BattleUtils.IsMonster(campComp)|| BattleUtils.IsPartner(campComp))
                    {
                        BattleUtils.SetHandStatus(targetEntity, HandSpecialTag.BeSnag);
                        pullComp.TargetIds.Add(targetEntity.ID);
                    }
                }
            }
        }

        //冲刺系统碰撞处理
        private void CheckAllSprints(EntityBase entity)
        {
            SprintsComponent sprintsComp = entity.SprintsComponent;
            if(sprintsComp == null)
                return;
            sprintsComp.TargetIds.Clear();
            AttackComponent attackComp = entity.AttackComponent;
            List<EntityBase> othersEntitys = BattleUtils.IsCollisions(entity.World.EntityList,entity,attackComp.AttackDis.AsFloat());
            if(othersEntitys != null)
            {
                for(int c = 0;c<othersEntitys.Count;c++)
                {
                    EntityBase targetEntity = othersEntitys[c];
                    if(!BattleUtils.IsLifeBody(targetEntity) || targetEntity.ID == entity.ID)
                        continue;
                    //相同的不能被击退
                    CampComponent campComp = targetEntity.CampComponent;
                    if(campComp.CampType == entity.CampComponent.CampType)
                        continue;
                    //只有英雄，怪物，随从才能被选中
                    if(BattleUtils.IsHero(campComp) || BattleUtils.IsMonster(campComp)|| BattleUtils.IsPartner(campComp))
                    {
                        BattleUtils.SetHandStatus(targetEntity, HandSpecialTag.BeSprint);
                        sprintsComp.TargetIds.Add(targetEntity.ID);
                    } 
                }
            }
        }

        private void BulletAllTrigger(BuffComponent buffComp,EntityBase entityB,EntityBase entity,
            bool isChangeTarget = false, bool isCopyBuff = false)
        {
            //触发所有技能
            for(int q = 0; q<buffComp.BuffDatas.Count ;q++)
            {
                JInt tempBuffId = buffComp.BuffDatas.Keys[q];
                List<BuffData> tempBuffDatas = buffComp.BuffDatas[tempBuffId];
                int buffCount = tempBuffDatas.Count;
                for(int o = 0;o<buffCount;o++)
                {
                    BuffData tempBuffData = isCopyBuff
                        ? BuffUtils.CloneBulletBuffData(tempBuffDatas[o], entity, 1000)
                        : tempBuffDatas[0];
                    //SkillStatusCfg skillStatusCfg = BattleCfgManager.SkillStatusColl.GetDataById(tempBuffData.BuffCfgId);
                    // if(skillStatusCfg.EffectTrigger == (int)BUFF_TRIGGER_TYPE.ByCollision)
                    //     continue; 
                    if (!isCopyBuff)
                        tempBuffDatas.RemoveAt(0);
                    BuffComponent beAttackBuff = entityB.BuffComponent;
                    if (isChangeTarget)
                    {
                        tempBuffData.TargetEntityIds.Clear();
                        tempBuffData.TargetEntityIds.Add(entityB.ID);
                    }
                    bool isAdded = BuffUtils.CompentAddBuff(beAttackBuff,tempBuffData,entity);
                    if (isCopyBuff && !isAdded)
                        BattleCache.PushBuffData(tempBuffData);
                } 
            }
        }

        private void CreateSplitBullets(EntityBase sourceBullet, EntityBase hitEntity,
            SplitBulletComponent splitBulletComponent)
        {
            splitBulletComponent.HasSplit = true;
            int bulletCount = splitBulletComponent.BulletCount;
            if (bulletCount <= 0)
                return;

            BulletCfg bulletCfg = BattleCfgManager.BulletColl.GetDataById(sourceBullet.CampComponent.CfgId);
            if (bulletCfg == null)
                return;

            int spreadAngle = bulletCount == 1 ? 0 : 45;
            FP angleStep = bulletCount > 1 ? (FP)spreadAngle / (bulletCount - 1) : 0;
            TSVector2 sourceDirection = new TSVector2(sourceBullet.MoveComponent.DirX,
                sourceBullet.MoveComponent.DirY);
            if (sourceDirection.x == 0 && sourceDirection.y == 0)
            {
                sourceDirection = sourceBullet.MoveComponent.LookDir == LOOK_DIR.LookLeft
                    ? new TSVector2(-1, 0)
                    : new TSVector2(1, 0);
            }
            sourceDirection.Normalize();
            FP speed = BattleUtils.GridToWorld(bulletCfg.FlyVec);

            for (int i = 0; i < bulletCount; i++)
            {
                FP offsetAngle = bulletCount == 1 ? 0 : -spreadAngle / 2f + angleStep * i;
                FP radians = offsetAngle * FP.Deg2Rad;
                FP cos = FP.Cos(radians);
                FP sin = FP.Sin(radians);
                TSVector2 direction = new TSVector2(
                    sourceDirection.x * cos - sourceDirection.y * sin,
                    sourceDirection.x * sin + sourceDirection.y * cos) * speed;
                BornManager.Instance.CreateSplitBullet(m_world as EntityWorld, bulletCfg, sourceBullet,
                    direction, splitBulletComponent.PenetrationCount,
                    splitBulletComponent.DamagePerMille, splitBulletComponent.ScalePerMille,
                    hitEntity.ID);
            }
        }

        private void SplitChildBulletCollisionCheck(EntityBase bullet, List<EntityBase> list)
        {
            CollisionComponent collisionComponent = bullet.CollisionComponent;
            CampComponent bulletCamp = bullet.CampComponent;
            for (int i = list.Count - 1; i >= 0 && collisionComponent.RemainingHitCount > 0; i--)
            {
                EntityBase target = list[i];
                if (target.ID == bullet.ID || target.CampComponent == null ||
                    target.CampComponent.CampType == bulletCamp.CampType ||
                    collisionComponent.CollEntityMap.ContainsKey(target.ID) ||
                    !BattleUtils.IsLifeBody(target) || !BattleUtils.IsCollision(bullet, target))
                    continue;

                collisionComponent.CollEntityIds.Add(target.ID);
                collisionComponent.CollEntityMap.Add(target.ID, 1);
                BulletAllTrigger(bullet.BuffComponent, target, bullet, true, true);
                collisionComponent.RemainingHitCount--;
                //穿透次数控制子弹能命中多少个不同目标，但一次碰撞检查只结算一个目标
                //避免同一位置重叠的多个单位在同一逻辑帧同时吞掉穿透次数
                break;
            }

            if (collisionComponent.RemainingHitCount <= 0)
                m_world.DestroyEntity(bullet.ID);
        }

        private void ThrowBulletCollisionCheck(EntityBase bullet, List<EntityBase> list)
        {
            ThrowBulletComponent throwBulletComponent = bullet.ThrowBulletComponent;
            CollisionComponent collisionComponent = bullet.CollisionComponent;
            CampComponent bulletCamp = bullet.CampComponent;
            if (throwBulletComponent == null || !throwBulletComponent.IsExecutable)
                return;
            if (throwBulletComponent.MaxDistance <= 0)
            {
                throwBulletComponent.IsExecutable = false;
                collisionComponent.IsExecutable = false;
                return;
            }

            for (int i = list.Count - 1; i >= 0; i--)
            {
                EntityBase target = list[i];
                if (target.ID == bullet.ID || target.CampComponent == null ||
                    target.CampComponent.CampType == bulletCamp.CampType ||
                    throwBulletComponent.CollEntityMap.ContainsKey(target.ID) ||
                    !BattleUtils.IsLifeBody(target) || !BattleUtils.IsCollision(bullet, target))
                    continue;

                throwBulletComponent.CollEntityIds.Add(target.ID);
                throwBulletComponent.CollEntityMap.Add(target.ID, 1);
                BulletAllTrigger(bullet.BuffComponent, target, bullet, true, true);
                throwBulletComponent.HitCount++;
                if (throwBulletComponent.MaxHitCount > 0 && throwBulletComponent.HitCount >= throwBulletComponent.MaxHitCount)
                {
                    BattleUtils.StopThrowBullet(bullet.MoveComponent, throwBulletComponent);
                    break;
                }
            }

            //到达距离终点或命中数量上限后，保留弹体表现直到 LifeCycle 结束
            if (throwBulletComponent.IsStopped)
            {
                throwBulletComponent.IsExecutable = false;
                collisionComponent.IsExecutable = false;
            }
        }

        private void TargetPointBulletCollisionCheck(EntityBase bullet)
        {
            TargetPointBulletComponent targetPointBulletComponent = bullet.TargetPointBulletComponent;
            AdjustMVComponent adjustMVComponent = bullet.AdjustMVComponent;
            //目标存活时与直线子弹一致 碰撞即把载荷挂到目标身上并销毁子弹
            if (m_world.TryGetEntity(adjustMVComponent.TargetEntityId, out EntityBase target) && BattleUtils.IsLifeBody(target))
            {
                if (BattleUtils.IsCollision(bullet, target))
                {
                    BulletAllTrigger(bullet.BuffComponent, target, bullet);
                    BattleUtils.SetEntityDead(bullet);
                }
                return;
            }
            //目标死亡或消失 抵达吸附到的目标点后在目标点触发载荷
            if (!targetPointBulletComponent.IsAtTargetPos)
                return;
            TriggerBulletBuffsAtTargetPoint(bullet);
            BattleUtils.SetEntityDead(bullet);
        }

        //目标点触发载荷 触发后清空载荷 避免子弹被移除前重复触发
        private void TriggerBulletBuffsAtTargetPoint(EntityBase bullet)
        {
            BuffComponent buffComp = bullet.BuffComponent;
            for (int i = 0; i < buffComp.BuffDatas.Count; i++)
            {
                List<BuffData> buffDatas = buffComp.BuffDatas[buffComp.BuffDatas.Keys[i]];
                for (int j = 0; j < buffDatas.Count; j++)
                {
                    BuffData buffData = buffDatas[j];
                    BuffUtils.TriggerBufAtPoint(buffData, bullet.World, bullet.MoveComponent.PosX,
                        bullet.MoveComponent.PosY);
                    BattleCache.PushBuffData(buffData);
                }
                buffDatas.Clear();
            }
        }

        private void PenetrateBulletCollisionCheck(EntityBase bullet, List<EntityBase> list)
        {
            PenetrateBulletComponent penetrateBulletComponent = bullet.PenetrateBulletComponent;
            if (penetrateBulletComponent == null || !penetrateBulletComponent.IsExecutable)
                return;

            if (penetrateBulletComponent.MaxHitCount <= 0 ||
                penetrateBulletComponent.HitCount >= penetrateBulletComponent.MaxHitCount)
            {
                m_world.DestroyEntity(bullet.ID);
                return;
            }

            if (!penetrateBulletComponent.IsPathMode &&
                (!m_world.TryGetEntity(penetrateBulletComponent.PrimaryTargetEntityId, out EntityBase primary) ||
                 primary.DeadComponent != null || primary.LifeComponent == null ||
                 primary.LifeComponent.LifeHP < 0))
            {
                penetrateBulletComponent.IsPathMode = true;
                if (bullet.AdjustMVComponent != null)
                    bullet.AdjustMVComponent.IsExecutable = false;
            }

            CampComponent bulletCamp = bullet.CampComponent;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                EntityBase target = list[i];
                if (!penetrateBulletComponent.IsPathMode &&
                    target.ID != penetrateBulletComponent.PrimaryTargetEntityId)
                    continue;
                if (target.ID == bullet.ID || target.CampComponent == null ||
                    target.CampComponent.CampType == bulletCamp.CampType ||
                    penetrateBulletComponent.CollEntityMap.ContainsKey(target.ID) ||
                    !BattleUtils.IsLifeBody(target) || target.LifeComponent == null ||
                    target.LifeComponent.LifeHP < 0 || !BattleUtils.IsCollision(bullet, target))
                    continue;

                penetrateBulletComponent.CollEntityIds.Add(target.ID);
                penetrateBulletComponent.CollEntityMap.Add(target.ID, 1);
                SplitBulletComponent splitBulletComponent = bullet.SplitBulletComponent;
                if (penetrateBulletComponent.HitCount + 1 >= penetrateBulletComponent.MaxHitCount &&
                    splitBulletComponent != null && !splitBulletComponent.HasSplit)
                {
                    BattleUtils.CreateSplitSpecialFxCommands(target, bulletCamp.CfgId);
                    CreateSplitBullets(bullet, target, splitBulletComponent);
                }
                BulletAllTrigger(bullet.BuffComponent, target, bullet, true, true);
                penetrateBulletComponent.HitCount++;
                if (penetrateBulletComponent.HitCount == 1)
                {
                    penetrateBulletComponent.IsPathMode = true;
                    if (bullet.AdjustMVComponent != null)
                        bullet.AdjustMVComponent.IsExecutable = false;
                }
                if (penetrateBulletComponent.HitCount >= penetrateBulletComponent.MaxHitCount)
                {
                    m_world.DestroyEntity(bullet.ID);
                    break;
                }
            }
        }

        public void TrapCollisionCheck(EntityBase entityA, List<EntityBase> list) 
        { 
            JInt count = list.Count;
            for (int j = count - 1; j >= 0; j--)
            {
                EntityBase entityB = list[j];
                CampComponent campComponentB = entityB.CampComponent;
                CampComponent campComponentA = entityA.CampComponent;
                TrapComponent trapComponent = entityA.TrapComponent;
                if (BattleUtils.IsMonster(campComponentB) || BattleUtils.IsPartner(campComponentB) || BattleUtils.IsHero(campComponentB) )
                {
                    SkillTrapCfg skillTrapCfg = trapComponent.SkillTrapCfg;
                    bool isExpect = IsExpectCamp((TrapSelectCampType)skillTrapCfg.TrapObj, campComponentA, campComponentB);
                    if (trapComponent.TrapState == TRAP_STATE.Init)
                        trapComponent.TrapState = TRAP_STATE.Effecting;
                    if (isExpect && trapComponent.TrapState == TRAP_STATE.Effecting && !trapComponent.HistoryEntityMap.ContainsKey(entityB.ID) && BattleUtils.IsLifeBody(entityB)
                    && BattleUtils.IsCollision(entityA, entityB))
                    {
                        trapComponent.HistoryEntityIds.Add(entityB.ID);
                        trapComponent.HistoryEntityMap.Add(entityB.ID, 1);
                    }
                }
            }
        }

        private bool IsExpectCamp(TrapSelectCampType rule, CampComponent campComponentA, CampComponent campComponentB)
        {
            bool ret = false;
            switch (rule)
            {
                case TrapSelectCampType.Enemy:
                    ret = campComponentA.CampType != campComponentB.CampType;
                    break;
                case TrapSelectCampType.Friend:
                    ret = campComponentA.CampType == campComponentB.CampType;
                    break;
                case TrapSelectCampType.All:
                    ret = true;
                    break;
                default:
                    break;
            }
            return ret;
        }


        public void BulldozerCollisionCheck(EntityBase entity, List<EntityBase> list) 
        { 
            JInt count = list.Count;
            CampComponent campSelf = entity.CampComponent;
            BulldozerComponent bulldozerComp = entity.BulldozerComponent;
            if (!m_world.GetEntityIsExist(bulldozerComp.UseEntityId))
                return;
            EntityBase attacker = m_world.GetEntity(bulldozerComp.UseEntityId);
            for (int j = count - 1; j >= 0; j--)
            {
                EntityBase entityB = list[j];
                CampComponent campComp = entityB.CampComponent;
                if (campSelf.CampType != campComp.CampType)
                {
                    if (!bulldozerComp.CollEntityMap.ContainsKey(entityB.ID) && BattleUtils.IsLifeBody(entityB) && BattleUtils.IsCollision(entity, entityB))
                    {
                        bulldozerComp.CollEntityIds.Add(entityB.ID);
                        bulldozerComp.CollEntityMap.Add(entityB.ID, 1);
                        SkillEffectCfg skillEffectCfg = BattleCfgManager.SkillEffectColl.GetDataById(bulldozerComp.SkillEffectId);
                        if (skillEffectCfg.StatusId == null)
                            continue;
                        SkillTargetParam param = new SkillTargetParam(skillEffectCfg,0);
                        List<EntityBase> beAttackEnitys = SkillUtils.FindSkillTargets(new List<EntityBase>{entityB}, entity, ref param, false);
                        if (beAttackEnitys.Count > 0 && beAttackEnitys[0].ID == entityB.ID)
                        {
                            JInt len = skillEffectCfg.StatusId.Count;
                            for (int i = 0; i < len; i++)
                            {
                                BuffData buffData = BuffUtils.CreateBuffData(skillEffectCfg.StatusId[i], 0, bulldozerComp.SkillId, attacker, entityB);
                                buffData.BuffState = BUFF_STATE.Effecting;
                                BuffUtils.TriggerBuf(buffData, m_world, entityB,attacker);
                                // BuffComponent buffComp = entityB.BuffComponent;
                                // BuffUtils.CompentAddBuff(buffComp,buffData,attacker);
                                BuffComponent beAttackBuff = entityB.BuffComponent;
                                BuffUtils.CompentAddBuff(beAttackBuff,buffData,attacker);
                            }
                        }
                    }
                }
            }
            for (int i = bulldozerComp.CollEntityIds.Count - 1; i >= 0; i--)
            {
                if (!m_world.GetEntityIsExist(bulldozerComp.CollEntityIds[i]))
                {
                    int id = bulldozerComp.CollEntityIds[i];
                    bulldozerComp.CollEntityIds.RemoveAt(i);
                    bulldozerComp.CollEntityMap.Remove(id);
                    continue;
                }
                EntityBase beAttacker = m_world.GetEntity(bulldozerComp.CollEntityIds[i]);
                if (!BattleUtils.IsLifeBody(beAttacker) || !BattleUtils.IsCollision(entity, beAttacker))
                {
                    int id = bulldozerComp.CollEntityIds[i];
                    bulldozerComp.CollEntityIds.RemoveAt(i);
                    bulldozerComp.CollEntityMap.Remove(beAttacker.ID);
                }
            }
        }
        
         public void ParabolaCollisionCheck(EntityBase entity, List<EntityBase> list) 
        { 
            JInt count = list.Count;
            CampComponent campSelf = entity.CampComponent;
            ParabolaComponent parabolaComponent = entity.ParabolaComponent;
            for (int j = count - 1; j >= 0; j--)
            {
                EntityBase entityB = list[j];
                CampComponent campComp = entityB.CampComponent;
                if (campSelf.CampType != campComp.CampType)
                {
                    if (BattleUtils.IsLifeBody(entityB) && BattleUtils.IsCollision(entity, entityB))
                    {
                        BulletAllTrigger(entity.BuffComponent,entityB,entity,true);
                        BattleUtils.SetEntityDead(entity);
                    }
                }
            }
            
        }
    }
}
