using System;
using System.Collections.Generic;
using BGame.Battle.TrueSync;
using Slot.Config;
using BattleData;
using Slot.Data;
using Slot.Game;
using Qd.Proto;
using System.Diagnostics;
using System.Linq;
using Google.Protobuf.Collections;

namespace BGame.Battle
{
    /// <summary>
    /// 创建管理器
    /// </summary>
    public class BornManager
    {
        static BornManager ins;
        public static BornManager Instance
        {
            get
            {
                if (ins == null)
                    ins = new BornManager();
                return ins;
            }
        }

        //创建子弹
        public EntityBase CreateBullet(EntityWorld world, SkillEffectCfg skillEffectCfg, BulletCfg bulletCfg, int skillId, EntityBase entity, List<EntityBase> beAttackedEntities)
        {
            if (!ValidateBulletCreationParams(bulletCfg, beAttackedEntities))
                return null;
            
            MoveComponent moveComponent = entity.MoveComponent;
            // CollisionComponent collisionComp = entity.CollisionComponent;
            MoveComponent moveComp = world.componentPool.GetObject<MoveComponent>();
            AdjustMVComponent adjustMVComponent = null;
            TargetPointBulletComponent targetPointBulletComponent = null;
            CAMP_TYPE campType = entity.CampComponent.CampType;
            moveComp.PosX = moveComponent.PosX;
            // moveComp.PosY = moveComponent.PosY + collisionComp.OffsetY;
            moveComp.PosY = moveComponent.PosY;
            int dir = moveComponent.LookDir == LOOK_DIR.LookRight ? 1 : -1;
            if (bulletCfg.PointOffset != null)
            {
                moveComp.PosX = moveComponent.PosX + BattleUtils.GridToWorld(bulletCfg.PointOffset[0]) * dir;
                // moveComp.PosY = moveComponent.PosY + collisionComp.OffsetY + BattleUtils.GridToWorld(bulletCfg.PointOffset[1]);
                moveComp.PosY = moveComponent.PosY + BattleUtils.GridToWorld(bulletCfg.PointOffset[1]);
            }
            if (bulletCfg.TrackType == (int)BulletType.Bulldozer)
            {
                FP x1 = entity.MoveComponent.LookDir == LOOK_DIR.LookLeft ? -1 : 1;
                // FP y1 = moveComponent.PosY + collisionComp.OffsetY + BattleUtils.GridToWorld(bulletCfg.PointOffset[1]);
                FP y1 = moveComponent.PosY + BattleUtils.GridToWorld(bulletCfg.PointOffset[1]);
                TSVector2 vec = TSVector2.ClampMagnitude(new TSVector2(x1, y1), BattleUtils.GridToWorld(bulletCfg.FlyVec));
                moveComp.DirX = Convert.ToInt32((vec.x.AsFloat() * 10000)) / 10000f;
                moveComp.DirY = Convert.ToInt32((vec.y.AsFloat() * 10000)) / 10000f;
                moveComp.LookDir = entity.MoveComponent.LookDir;
            }
            else if (bulletCfg.TrackType == (int)BulletType.Line ||
                     bulletCfg.TrackType == (int)BulletType.Split ||
                     bulletCfg.TrackType == (int)BulletType.Throw ||
                     bulletCfg.TrackType == (int)BulletType.Penetrate ||
                     bulletCfg.TrackType == (int)BulletType.SplitPenetrate ||
                     bulletCfg.TrackType == (int)BulletType.LineAtTargetPoint)
            {
                EntityBase targetEntity = beAttackedEntities[0];
                MoveComponent atkedMoveComp = targetEntity.MoveComponent;
                CollisionComponent atkedCollisionComp = targetEntity.CollisionComponent;
                // FP x1 = atkedMoveComp.PosX - moveComponent.PosX;
                FP x1 = atkedMoveComp.PosX + atkedCollisionComp.OffsetX - moveComp.PosX;
                // FP y1 = (atkedMoveComp.PosY + atkedCollisionComp.OffsetY) - (moveComponent.PosY + collisionComp.OffsetY);
                FP y1 = atkedMoveComp.PosY + atkedCollisionComp.OffsetY - moveComp.PosY;
                TSVector2 vec = TSVector2.ClampMagnitude(new TSVector2(x1, y1), BattleUtils.GridToWorld(bulletCfg.FlyVec));
                moveComp.DirX = Convert.ToInt32((vec.x.AsFloat() * 10000)) / 10000f;
                moveComp.DirY = Convert.ToInt32((vec.y.AsFloat() * 10000)) / 10000f;
                BattleUtils.ApplyNormalStrikeBulletState(entity, skillId, targetEntity, moveComp);
                //Throw 只在出生时快照目标方向
                if (bulletCfg.TrackType != (int)BulletType.Throw)
                {
                    //有明确目标的母弹在首次命中前持续修正方向
                    //分裂后的子弹由独立创建路径生成且不会挂 AdjustMVComponent
                    adjustMVComponent = world.componentPool.GetObject<AdjustMVComponent>();
                    adjustMVComponent.TargetEntityId = targetEntity.ID;
                }
                //类型9 记录目标点初值 目标在首次采样前消失时仍能飞向目标位置
                if (bulletCfg.TrackType == (int)BulletType.LineAtTargetPoint)
                {
                    targetPointBulletComponent = world.componentPool.GetObject<TargetPointBulletComponent>();
                    targetPointBulletComponent.TargetPosX = atkedMoveComp.PosX + atkedCollisionComp.OffsetX;
                    targetPointBulletComponent.TargetPosY = atkedMoveComp.PosY + atkedCollisionComp.OffsetY;
                }
            }
            else if (bulletCfg.TrackType == (int)BulletType.GlobalScreen)
            {
                //速度为0 定时器走完就执行
            }
            CampComponent campComponent = world.componentPool.GetObject<CampComponent>();
            campComponent.CampType = campType;
            campComponent.CfgId = bulletCfg.Id;
            campComponent.ObjectType = OBJECT_TYPE.Bullet;
            campComponent.WeaponId = entity.CampComponent.WeaponId;

            CollisionComponent collisionComponent = world.componentPool.GetObject<CollisionComponent>();
            collisionComponent.CollType = CollisionType.Circle;
            collisionComponent.Radius = BattleUtils.GridToWorld(bulletCfg.CollisionRadius);

            BuffComponent buffComponent = world.componentPool.GetObject<BuffComponent>();
            BulldozerComponent bulldozerComponent = null;
            SplitBulletComponent splitBulletComponent = null;
            ThrowBulletComponent throwBulletComponent = null;
            PenetrateBulletComponent penetrateBulletComponent = null;
            MoveBoundComponent mBoundComp = world.componentPool.GetObject<MoveBoundComponent>();
            if (world.Sim.SimBattleMode == BattleMode.PilingBattle)
            {
                mBoundComp.MaxX = 5;
                mBoundComp.MinX = -5;
            }
            //Split 母弹除了携带分裂参数，还必须继续执行普通 Line 弹体的
            //Buff/目标载荷创建；这里不能放进下面互斥的 else-if 链
            if (bulletCfg.TrackType == (int)BulletType.Split)
            {
                if (bulletCfg.BulletParam == null || bulletCfg.BulletParam.Count < 4)
                {
                    BattleLog.LogError($"BulletCfg:{bulletCfg.Id} Split bulletParam 至少需要4个参数");
                }
                else if (bulletCfg.BulletParam[0] > 0)
                {
                    splitBulletComponent = world.componentPool.GetObject<SplitBulletComponent>();
                    splitBulletComponent.BulletCount = bulletCfg.BulletParam[0];
                    //防止配置错误
                    splitBulletComponent.PenetrationCount = Math.Max(bulletCfg.BulletParam[1], 0);
                    splitBulletComponent.DamagePerMille = Math.Max(bulletCfg.BulletParam[2], 0);
                    splitBulletComponent.ScalePerMille = Math.Max(bulletCfg.BulletParam[3], 0);
                }
            }
            else if (bulletCfg.TrackType == (int)BulletType.SplitPenetrate)
            {
                splitBulletComponent = world.componentPool.GetObject<SplitBulletComponent>();
                splitBulletComponent.BulletCount = bulletCfg.BulletParam[1];
                splitBulletComponent.PenetrationCount = Math.Max(bulletCfg.BulletParam[2], 0);
                splitBulletComponent.DamagePerMille = Math.Max(bulletCfg.BulletParam[3], 0);
                splitBulletComponent.ScalePerMille = Math.Max(bulletCfg.BulletParam[4], 0);
            }

            if (bulletCfg.TrackType == (int)BulletType.Throw)
            {
                throwBulletComponent = world.componentPool.GetObject<ThrowBulletComponent>();
                throwBulletComponent.OriginPosX = moveComp.PosX;
                throwBulletComponent.OriginPosY = moveComp.PosY;
                if (bulletCfg.BulletParam == null || bulletCfg.BulletParam.Count < 2)
                {
                    BattleLog.LogError($"BulletCfg:{bulletCfg.Id} Throw bulletParam 至少需要2个参数");
                    throwBulletComponent.IsStopped = true;
                    moveComp.DirX = 0;
                    moveComp.DirY = 0;
                }
                else
                {
                    int maxDistance = Math.Max(bulletCfg.BulletParam[0], 0);
                    throwBulletComponent.MaxDistance = BattleUtils.GridToWorld(maxDistance);
                    throwBulletComponent.MaxHitCount = Math.Max(bulletCfg.BulletParam[1], 0);
                    if (bulletCfg.BulletParam.Count < 3)
                        throwBulletComponent.DestroyAtMaxDistance = false;
                    else
                    {
                        int destroyAtMaxDistance = bulletCfg.BulletParam[2];
                        throwBulletComponent.DestroyAtMaxDistance = destroyAtMaxDistance != 0;
                    }
                    if (maxDistance <= 0)
                    {
                        BattleLog.LogError($"BulletCfg:{bulletCfg.Id} Throw 最大距离必须大于0");
                        throwBulletComponent.IsStopped = true;
                        moveComp.DirX = 0;
                        moveComp.DirY = 0;
                    }
                }
            }

            if (bulletCfg.TrackType == (int)BulletType.Penetrate ||
                bulletCfg.TrackType == (int)BulletType.SplitPenetrate)
            {
                penetrateBulletComponent = world.componentPool.GetObject<PenetrateBulletComponent>();
                penetrateBulletComponent.PrimaryTargetEntityId = beAttackedEntities[0].ID;
                penetrateBulletComponent.MaxHitCount = bulletCfg.BulletParam[0];
            }

            if (bulletCfg.TrackType == (int)BulletType.Bulldozer)
            {
                bulldozerComponent = world.componentPool.GetObject<BulldozerComponent>();
                bulldozerComponent.SkillEffectId = skillEffectCfg.Id;
                bulldozerComponent.UseEntityId = entity.ID;
                bulldozerComponent.SkillId = skillId;
            }
            else if (bulletCfg.TrackType == (int)BulletType.GlobalScreen)
            {
                JInt count = skillEffectCfg.StatusId.Count;
                for (int j = 0; j < count; j++)
                {
                    for (int k = 0; k < beAttackedEntities.Count; k++)
                    {
                        EntityBase entityB = beAttackedEntities[k];
                        BuffComponent buffComponentB = entityB.BuffComponent;
                        List<int> statusId = skillEffectCfg.StatusId;
                        List<int> effectDelay = skillEffectCfg.EffectDelay;
                        if (statusId.Count != effectDelay.Count)
                            BattleLog.LogError($"skillEffectCfg:{skillEffectCfg.Id} StatusId 和 EffectDelay 长度不一致！");
                        BuffData buffData = BuffUtils.CreateBuffData(statusId[j], effectDelay[j], skillId, entity, entityB);
                        BuffUtils.CompentAddBuff(buffComponentB, buffData, entity);
                    }
                }
            }
            else
            {
                JInt count = skillEffectCfg.StatusId.Count;
                for (int j = 0; j < count; j++)
                {
                    List<int> statusId = skillEffectCfg.StatusId;
                    List<int> effectDelay = skillEffectCfg.EffectDelay;
                    if (statusId.Count != effectDelay.Count)
                        BattleLog.LogError($"skillEffectCfg:{skillEffectCfg.Id} StatusId 和 EffectDelay 长度不一致！");
                    BuffData buffData = BuffUtils.CreateBuffData(statusId[j], effectDelay[j], skillId, entity, beAttackedEntities);
                    BuffUtils.CompentAddBuff(buffComponent, buffData, entity);
                }
            }
            LifeComponent lifeComponent = world.componentPool.GetObject<LifeComponent>();
            lifeComponent.LifeTime = world.CurTime + bulletCfg.LifeCycle; //5s后消失
            lifeComponent.CreateEntityId = entity.ID;

            EntityBase newEntity = world.CreateEntity("bullet" + bulletCfg.Id, moveComp, world.componentPool.GetObject<LogicCommandComponent>(), campComponent, lifeComponent, collisionComponent, buffComponent, mBoundComp);
            if (bulletCfg.Adsorption > 0)
                BuffUtils.AddMagnet(newEntity, bulletCfg);
            JInt AttackScale = 1;
            if (bulletCfg.ForwardTime > 0)
            {
                DelayComponent delayComponent = world.componentPool.GetObject<DelayComponent>();
                delayComponent.DelayTime = world.CurTime + bulletCfg.ForwardTime / AttackScale; //延时生成 
                newEntity.AddComp<DelayComponent>(delayComponent);
            }

            if (adjustMVComponent != null)
                newEntity.AddComp<AdjustMVComponent>(adjustMVComponent);
            if (bulldozerComponent != null)
                newEntity.AddComp<BulldozerComponent>(bulldozerComponent);
            if (splitBulletComponent != null)
                newEntity.AddComp<SplitBulletComponent>(splitBulletComponent);
            if (throwBulletComponent != null)
                newEntity.AddComp<ThrowBulletComponent>(throwBulletComponent);
            if (penetrateBulletComponent != null)
                newEntity.AddComp<PenetrateBulletComponent>(penetrateBulletComponent);
            if (targetPointBulletComponent != null)
                newEntity.AddComp<TargetPointBulletComponent>(targetPointBulletComponent);
            BattleLog.Log("time:"+ world.CurTime +  "++CreateBullet entity id = " + newEntity.ID + " cfgid = " + bulletCfg.Id + "createId = " + entity.ID + " SkillId = " + skillId);
            return newEntity;
        }

        private bool ValidateBulletCreationParams(BulletCfg bulletCfg, List<EntityBase> beAttackedEntities)
        {
            if (bulletCfg == null)
            {
                BattleLog.LogError("CreateBullet BulletCfg 不存在");
                return false;
            }

            switch ((BulletType)bulletCfg.TrackType)
            {
                case BulletType.Penetrate:
                    if (bulletCfg.BulletParam == null || bulletCfg.BulletParam.Count < 1 ||
                        bulletCfg.BulletParam[0] <= 0)
                    {
                        BattleLog.LogError($"BulletCfg:{bulletCfg.Id} Penetrate bulletParam[0] 必须是正整数伤害次数");
                        return false;
                    }
                    break;
                case BulletType.SplitPenetrate:
                    if (bulletCfg.BulletParam == null || bulletCfg.BulletParam.Count < 5 ||
                        bulletCfg.BulletParam[0] <= 0 || bulletCfg.BulletParam[1] <= 0)
                    {
                        BattleLog.LogError($"BulletCfg:{bulletCfg.Id} SplitPenetrate bulletParam 需要[母弹命中次数,子弹数量,额外穿透次数,伤害千分比,缩放千分比]且前两项大于0");
                        return false;
                    }
                    break;
                default:
                    return true;
            }

            if (beAttackedEntities == null || beAttackedEntities.Count == 0 ||
                beAttackedEntities[0] == null || beAttackedEntities[0].MoveComponent == null ||
                beAttackedEntities[0].CollisionComponent == null)
            {
                BattleLog.LogError($"BulletCfg:{bulletCfg.Id} 穿透子弹首要目标不存在或缺少移动和碰撞组件");
                return false;
            }
            return true;
        }

        /// <summary>
        /// 创建分裂后的无目标直线子弹该子弹不挂 AdjustMVComponent 和
        /// SplitBulletComponent，只沿生成方向移动、碰撞敌人且不能再次分裂
        /// </summary>
        public EntityBase CreateSplitBullet(EntityWorld world, BulletCfg bulletCfg, EntityBase sourceBullet,
            TSVector2 direction, int penetrationCount, int damagePerMille, int scalePerMille,
            int ignoredTargetEntityId)
        {
            int safeScalePerMille = Math.Max(scalePerMille, 0);
            FP scale = safeScalePerMille / 1000f;

            CollisionComponent sourceCollision = sourceBullet.CollisionComponent;
            CollisionComponent collisionComponent = world.componentPool.GetObject<CollisionComponent>();
            collisionComponent.CollType = CollisionType.Circle;
            collisionComponent.Radius = sourceCollision.Radius * scale;
            collisionComponent.RemainingHitCount = Math.Max(penetrationCount, 0) + 1;
            collisionComponent.BulletScalePerMille = safeScalePerMille;
            //母弹已经命中的目标只加入碰撞去重，不消耗分裂子弹的命中次数
            if (ignoredTargetEntityId > 0)
            {
                collisionComponent.CollEntityIds.Add(ignoredTargetEntityId);
                collisionComponent.CollEntityMap.Add(ignoredTargetEntityId, 1);
            }

            MoveComponent moveComponent = world.componentPool.GetObject<MoveComponent>();
            //分裂子弹直接从母弹命中位置生成，不执行配置或碰撞半径发射点偏移
            moveComponent.PosX = sourceBullet.MoveComponent.PosX;
            moveComponent.PosY = sourceBullet.MoveComponent.PosY;
            moveComponent.DirX = direction.x;
            moveComponent.DirY = direction.y;
            moveComponent.LookDir = direction.x >= 0 ? LOOK_DIR.LookRight : LOOK_DIR.LookLeft;

            CampComponent sourceCamp = sourceBullet.CampComponent;
            CampComponent campComponent = world.componentPool.GetObject<CampComponent>();
            campComponent.CampType = sourceCamp.CampType;
            campComponent.CfgId = sourceCamp.CfgId;
            campComponent.ObjectType = OBJECT_TYPE.Bullet;
            campComponent.WeaponId = sourceCamp.WeaponId;

            LifeComponent lifeComponent = world.componentPool.GetObject<LifeComponent>();
            lifeComponent.LifeTime = world.CurTime + bulletCfg.LifeCycle;
            lifeComponent.CreateEntityId = sourceBullet.LifeComponent.CreateEntityId;

            BuffComponent buffComponent = world.componentPool.GetObject<BuffComponent>();
            MoveBoundComponent moveBoundComponent = world.componentPool.GetObject<MoveBoundComponent>();
            if (sourceBullet.MoveBoundComponent != null)
            {
                moveBoundComponent.MinX = sourceBullet.MoveBoundComponent.MinX;
                moveBoundComponent.MaxX = sourceBullet.MoveBoundComponent.MaxX;
            }

            EntityBase splitBullet = world.CreateEntity("splitBullet" + bulletCfg.Id, moveComponent,
                world.componentPool.GetObject<LogicCommandComponent>(), campComponent, lifeComponent,
                collisionComponent, buffComponent, moveBoundComponent);
            CopySplitBulletBuffs(sourceBullet.BuffComponent, splitBullet, damagePerMille);
            BattleLog.Log("time:" + world.CurTime + "++CreateSplitBullet entity id = " + splitBullet.ID +
                          " cfgid = " + bulletCfg.Id + " sourceBulletId = " + sourceBullet.ID);
            return splitBullet;
        }

        private static void CopySplitBulletBuffs(BuffComponent sourceBuffComponent, EntityBase splitBullet,
            int damagePerMille)
        {
            BuffComponent targetBuffComponent = splitBullet.BuffComponent;
            for (int i = 0; i < sourceBuffComponent.BuffDatas.Count; i++)
            {
                JInt buffCfgId = sourceBuffComponent.BuffDatas.Keys[i];
                List<BuffData> sourceBuffDatas = sourceBuffComponent.BuffDatas[buffCfgId];
                List<BuffData> targetBuffDatas = new List<BuffData>(sourceBuffDatas.Count);
                for (int j = 0; j < sourceBuffDatas.Count; j++)
                {
                    targetBuffDatas.Add(BuffUtils.CloneBulletBuffData(sourceBuffDatas[j], splitBullet,
                        damagePerMille));
                }
                targetBuffComponent.BuffDatas.Add(buffCfgId, targetBuffDatas);
            }
        }

        /// <summary>
        /// 创建抛物线子弹
        /// </summary> 
        public EntityBase CreateParabolaBullet(EntityWorld world, SkillEffectCfg skillEffectCfg, BulletCfg bulletCfg, EntityBase launchEntity, List<EntityBase> beAttackedEntities, int skillId)
        {
            EntityBase entity = CreateBullet(world, skillEffectCfg, bulletCfg, skillId, launchEntity, beAttackedEntities);
            CAMP_TYPE campType = entity.CampComponent.CampType;
            MoveComponent moveComponent = entity.MoveComponent;
            MoveComponent attackedMoveCom = beAttackedEntities[0].MoveComponent;
            FP x1 = attackedMoveCom.PosX - moveComponent.PosX;
            FP y1 = attackedMoveCom.PosY - moveComponent.PosY;

            ParabolaComponent parabolaComponent = world.componentPool.GetObject<ParabolaComponent>();
            parabolaComponent.OriginPosX = moveComponent.PosX;
            parabolaComponent.OriginPosY = moveComponent.PosY;

            FP v0 = -10;
            if (campType == CAMP_TYPE.CampAttack)
                v0 = BattleUtils.GridToWorld(bulletCfg.FlyVec);
            else
                v0 = BattleUtils.GridToWorld(bulletCfg.FlyVec * -1);
            BattleUtils.GetParabolaParma(out FP time, out FP angle, x1, y1, v0, bulletCfg.ParabolaHeight == 0);//0:高抛线， 1:低抛线 
            parabolaComponent.FlyTime = 0;
            parabolaComponent.TotleTime = time.AsFloat();
            parabolaComponent.Angle0 = angle.AsFloat();
            parabolaComponent.V0 = v0.AsFloat();
            entity.AddComp(parabolaComponent);
            return entity;
        }

        public void CreateTrap(EntityWorld world, CAMP_TYPE campType, JInt trapId, FP posX, FP posY, JInt curTime, JInt useEntityId, JInt followEntityId, JInt createSkillId)
        {
            SkillTrapCfg trap = BattleCfgManager.SkillTrapColl.GetDataById(trapId);
            if (trap == null)
            {
                BattleLog.LogError("CreateTrap SkillTrapCfg is null, trapId = " + trapId);
                return;
            }
            bool useRadius = trap.CollisionRadius > 0;
            List<int> collisionRect = trap.CollisionRect;
            if (!useRadius && (collisionRect == null || collisionRect.Count != 2 || collisionRect[0] <= 0 || collisionRect[1] <= 0))
            {
                BattleLog.LogError("CreateTrap collision shape is invalid, trapId = " + trapId);
                return;
            }
            FP radius = useRadius ? BattleUtils.GridToWorld(trap.CollisionRadius) : FP.Zero;
            FP width = useRadius ? FP.Zero : BattleUtils.GridToWorld(collisionRect[0]);
            FP height = useRadius ? FP.Zero : BattleUtils.GridToWorld(collisionRect[1]);
            if (trap.IsInScenes == 1)
            {
                // 按碰撞形状的半径或半宽高收紧中心点范围
                FP halfWidth = useRadius ? radius : width / 2;
                FP halfHeight = useRadius ? radius : height / 2;
                FP minX = BattleGridUtils.MinX + halfWidth;
                FP maxX = BattleGridUtils.MaxX - halfWidth;
                FP minY = BattleGridUtils.MinY + halfHeight;
                FP maxY = BattleGridUtils.MaxY - halfHeight;
                if (minX > maxX || minY > maxY)
                {
                    BattleLog.LogError("CreateTrap collision shape exceeds battle grid, trapId = " + trapId);
                    return;
                }
                posX = TSMath.Clamp(posX, minX, maxX);
                posY = TSMath.Clamp(posY, minY, maxY);
            }
            MoveComponent moveComp = world.componentPool.GetObject<MoveComponent>();
            moveComp.PosX = posX;
            moveComp.PosY = posY;
            moveComp.DirY = 0;
            moveComp.DirX = 0;
            CollisionComponent collisionComponent = world.componentPool.GetObject<CollisionComponent>();
            if (useRadius)
            {
                // 同时配置两种范围时优先使用圆形
                collisionComponent.CollType = CollisionType.Circle;
                collisionComponent.Radius = radius;
            }
            else
            {
                collisionComponent.CollType = CollisionType.Rect;
                collisionComponent.Width = width;
                collisionComponent.Height = height;
            }

            CampComponent campComponent = world.componentPool.GetObject<CampComponent>();
            campComponent.CampType = campType;
            campComponent.CfgId = trapId;
            campComponent.ObjectType = OBJECT_TYPE.Trap;

            TrapComponent trapComponent = world.componentPool.GetObject<TrapComponent>();
            trapComponent.LastUseTrapTime = trap.TriggerTiming == 1 ? 0 : curTime;//上次触发时间
            trapComponent.UseEntityId = useEntityId;
            if (trap.TrapFollow > 0)
                trapComponent.FollowEntityId = followEntityId;
            trapComponent.SkillTrapCfg = trap;
            trapComponent.CreateSkillId = createSkillId;
            //
            LifeComponent lifeComponent = world.componentPool.GetObject<LifeComponent>();
            JInt time = trap.Duration;
            time = time <= 0 ? BattleConst.ONE_FRAME_TIME * 4 : time;
            lifeComponent.LifeTime = curTime + time; //s后消失
            LogicCommandComponent logicCommand = world.componentPool.GetObject<LogicCommandComponent>();
            EntityBase entity = world.CreateEntity("trap", moveComp, trapComponent, lifeComponent, logicCommand, campComponent, collisionComponent);
            BattleLog.Log("time:"+ world.CurTime + "++CreateTrap entity id = " + entity.ID + " cfgid = " + trapId);
        }

        /// <summary>
        /// 创建英雄
        /// </summary> 
        public EntityBase CreateHero(EntityWorld world, CAMP_TYPE campType, int heroId, int heroLv, int roleId, MapField<int, long> extraAttrs, bool isAutoBattle, int quality, int star, IReadOnlyDictionary<int, long> equipAttrs = null)
        {
            HeroCfg hero = BattleCfgManager.HeroColl.GetDataById(heroId);
            if (hero == null)
            {
                BattleLog.LogError("++CreateHero HeroCfg is null and id = " + heroId);
                return null;
            }

            int heroMergeCfgId = heroId * 100 + quality;
            HeroMergeCfg heroMergeCfg = BattleCfgManager.HeroMergeColl?.GetDataById(heroMergeCfgId);
            if (heroMergeCfg == null)
            {
                BattleLog.LogError("++CreateHero HeroMergeCfg is null and id = " + heroMergeCfgId);
                return null;
            }

            if (heroMergeCfg.AttributeRate <= 0)
            {
                BattleLog.LogError("++CreateHero HeroMergeCfg AttributeRate is invalid and id = " + heroMergeCfgId + " / attributeRate = " + heroMergeCfg.AttributeRate);
                return null;
            }

            int normalizedStar = Math.Max(0, star);
            int starRate = 0;
            if (normalizedStar > 0)
            {
                ConstCfg starRateCfg = BattleCfgManager.ConstColl?.GetDataById((int)ConstCfgId.starRate);
                if (starRateCfg == null || starRateCfg.Value <= 0)
                {
                    BattleLog.LogError("++CreateHero starRate config is invalid and id = " + (int)ConstCfgId.starRate);
                    return null;
                }
                starRate = starRateCfg.Value;
            }

            TemplateCfg template = null;
            if (extraAttrs == null || extraAttrs.Count <= 0)
            {
                template = BattleCfgManager.TemplateColl.GetDataById(hero.AttrbTemp + heroLv); // 局外等级
                if (template == null)
                {
                    BattleLog.LogError("++CreateHero TemplateCfg is null and id = " + (hero.AttrbTemp + heroLv));
                    return null;
                }
            }

            AttrComponent attrComp = world.componentPool.GetObject<AttrComponent>();
            if (template != null)
                AttrManager.Instance.AddBaseAttr(template, attrComp);
            else
                AttrManager.Instance.AddBaseAttr(extraAttrs, attrComp);
            // 装备为本英雄的属性增量 与原有基础属性一起参与局内品质和星级倍率
            if (equipAttrs != null)
                AttrManager.Instance.AddBaseAttr(equipAttrs, attrComp);
            ApplyHeroMergeAttributeRate(attrComp, heroMergeCfg.AttributeRate);
            ApplyHeroStarAttackRate(attrComp, normalizedStar, starRate);
            // AttrManager.Instance.BaseModify(attrComp, AttributeType.Hp, AttributeCalcType.Add, AttributeValueType.ValBase, 1000000);
            // AttrManager.Instance.BaseModify(attrComp, AttributeType.AdDmg, AttributeCalcType.Add, AttributeValueType.ValBase, 1000000);


            MoveComponent moveComp = world.componentPool.GetObject<MoveComponent>();

            if (campType == CAMP_TYPE.CampAttack)
            {
                moveComp.PosX = BattleConst.HERO_POS[0];
                moveComp.PosY = BattleConst.HERO_POS[1] + BattleUtils.GridToWorld(hero.CollisionRadius);
            }
            else
            {
                moveComp.PosX = BattleConst.HERO_POS[0];
                moveComp.PosY = BattleConst.HERO_POS[1] + BattleUtils.GridToWorld(hero.CollisionRadius);
            }
            // moveComp.OffSetY = -BattleUtils.GridToWorld(hero.CollisionRadius);
            float speed = BattleCalcUtils.GetMoveSpeed(attrComp);
            moveComp.DirY = 0;
            moveComp.DirX = campType == CAMP_TYPE.CampAttack ? speed : -speed; //从属性读取移动速度
            moveComp.LookDir = campType == CAMP_TYPE.CampAttack ? LOOK_DIR.LookRight : LOOK_DIR.LookLeft;
            CollisionComponent collisionComp = new CollisionComponent();
            collisionComp.CollType = CollisionType.Circle;
            // collisionComp.OffsetY = BattleUtils.GridToWorld(hero.CollisionRadius);
            CampComponent campComp = world.componentPool.GetObject<CampComponent>();
            campComp.CampType = campType;
            campComp.ObjectType = OBJECT_TYPE.Hero;
            LevelComponent levelComp = world.componentPool.GetObject<LevelComponent>();
            levelComp.Lv = heroLv;
            //计算攻击距离和类型
            AttackComponent attackComp = world.componentPool.GetObject<AttackComponent>();
            LifeComponent lifeComp = world.componentPool.GetObject<LifeComponent>();
            BuffComponent buffComp = world.componentPool.GetObject<BuffComponent>();
            LogicCommandComponent logicCommand = world.componentPool.GetObject<LogicCommandComponent>();
            StatusComponent statusComp = world.componentPool.GetObject<StatusComponent>();
            ListenerComponent listenerComp = world.componentPool.GetObject<ListenerComponent>();
            HeroComponent heroComp = world.componentPool.GetObject<HeroComponent>();
            JoyComponent joyComp = world.componentPool.GetObject<JoyComponent>();
            BondComponent bondComp = world.componentPool.GetObject<BondComponent>();
            heroComp.RoleId = roleId;
            heroComp.Quality = quality;
            heroComp.Star = normalizedStar;
            SkillComponent skillComp = world.componentPool.GetObject<SkillComponent>();
            skillComp.InitAtkSpeed =  BattleCalcUtils.GetAtkSpeed(attrComp);
            skillComp.SkillWeaponMap.Clear();
            BattleLog.Log("skillComp.SkillWeaponMap count=" + skillComp.SkillWeaponMap.Count);
            
            skillComp.AutoUse = isAutoBattle;
            MoveBoundComponent mBoundComp = world.componentPool.GetObject<MoveBoundComponent>();
            AutoWalkComponent autoWalkComp = world.componentPool.GetObject<AutoWalkComponent>();
            autoWalkComp.IsAutoWalk = true;//isAutoBattle;
            // TrackComponent trackComponent = world.componentPool.GetObject<TrackComponent>();
            // trackComponent.Clear();
            if (world.Sim.SimBattleMode == BattleMode.PilingBattle)
            {
                mBoundComp.MaxX = 5;
                mBoundComp.MinX = -5;
            }
            collisionComp.Radius = BattleUtils.GridToWorld(hero.CollisionRadius);
            campComp.CfgId = hero.Id;
            campComp.Profession = (PROFESSION_TYPE)hero.Class;
            BattleStatComponent battleStatComponent = world.componentPool.GetObject<BattleStatComponent>();
            EntityBase entity = world.CreateEntity("hero", moveComp, lifeComp, collisionComp, skillComp, levelComp, logicCommand, statusComp, listenerComp, campComp, 
                attackComp, attrComp, buffComp, heroComp, joyComp, mBoundComp, autoWalkComp, bondComp, battleStatComponent);
            if (!SkillUtils.SetHeroMergeSkills(skillComp, heroId, quality))
            {
                world.RemoveEntity(entity);
                return null;
            }

            BattleLog.Log("++CreateHero entity id = " + entity.ID + " / heroId" + heroId);
            long AdDmg = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.AdDmg);
            long AtkSpeed = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.AtkSpeed);
            long MoveSpd = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.MoveSpd);
            string str = "";
            byte[] hash = entity.AttrComponent.Serialize(true, ref str);
            int hashStr = MD5Tool.GetHashMD5(hash);
            BattleLog.Log("id="+entity.ID + " AdDmg="+AdDmg+" AtkSpeed="+AtkSpeed+" MoveSpd="+MoveSpd+" hashStr="+hashStr);

            
            SkillUtils.DoPackageSkill(entity);
            lifeComp.LifeHP = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.Hp);   //从属性读取初始化血量
            if (skillComp.MainSkills.Count > 0)
            {
                skillComp.NextUseSKill = SkillUtils.GetNextUseSkill(entity);
            }
            ScaleHpAttr(world, entity);
            lifeComp.LifeMaxHP = lifeComp.LifeHP;
            
            AdDmg = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.AdDmg);
            AtkSpeed = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.AtkSpeed);
            MoveSpd = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.MoveSpd);
            str = "";
            hash = entity.AttrComponent.Serialize(true, ref str);
            hashStr = MD5Tool.GetHashMD5(hash);
            BattleLog.Log("id(with skill)="+entity.ID + " AdDmg="+AdDmg+" AtkSpeed="+AtkSpeed+" MoveSpd="+MoveSpd+" hashStr="+hashStr);
            return entity;
        }

        // HeroMerge倍率只在创建英雄时固化到基础属性最终值
        private void ApplyHeroMergeAttributeRate(AttrComponent attrComp, int attributeRate)
        {
            if (attrComp == null || attributeRate == BattleCalcUtils.AttributeRateBase)
                return;

            List<AttributeType> attributeTypes = attrComp.BaseAttrs.Keys;
            for (int i = 0; i < attributeTypes.Count; i++)
            {
                AttributeType attributeType = attributeTypes[i];
                if (!BattleCalcUtils.IsBaseAttribute(attributeType))
                    continue;

                Attribute attribute = attrComp.BaseAttrs[attributeType];
                JLong finalValue = attribute.CalcAttribute();
                JLong scaledValue = BattleCalcUtils.ApplyHeroMergeAttributeRate(finalValue, attributeType, attributeRate);
                attribute.Clear();
                attribute.Modify(attributeType, AttributeCalcType.Add, AttributeValueType.ValBase, scaledValue);
            }
        }

        // 星级攻击倍率只在创建英雄时固化到攻击力基础属性最终值
        private void ApplyHeroStarAttackRate(AttrComponent attrComp, int star, int starRate)
        {
            if (attrComp == null || star <= 0 || starRate <= 0)
                return;

            List<AttributeType> attributeTypes = attrComp.BaseAttrs.Keys;
            for (int i = 0; i < attributeTypes.Count; i++)
            {
                AttributeType attributeType = attributeTypes[i];
                if (attributeType != AttributeType.AdDmg)
                    continue;

                Attribute attribute = attrComp.BaseAttrs[attributeType];
                JLong finalValue = attribute.CalcAttribute();
                JLong scaledValue = BattleCalcUtils.ApplyHeroStarAttackRate(finalValue, attributeType, star, starRate);
                attribute.Clear();
                attribute.Modify(attributeType, AttributeCalcType.Add, AttributeValueType.ValBase, scaledValue);
                return;
            }
        }
        

        public void UpgradeHero(EntityBase entity, JInt heroLv)
        {
            if (!BattleUtils.IsLifeBody(entity))
            {
                BattleLog.LogWarning("UpgradeHero but entity is null and heroId");
                return;
            }
            LevelComponent levelComp = entity.LevelComponent;
            levelComp.Lv = heroLv;
            CampComponent campComp = entity.CampComponent;
            HeroCfg hero = BattleCfgManager.HeroColl.GetDataById(campComp.CfgId);
            AttrComponent attrComp = entity.AttrComponent;
            attrComp.ClearBase();
            attrComp.IsAttrDirty = true;
            TemplateCfg template = BattleCfgManager.TemplateColl.GetDataById(hero.AttrbTemp + heroLv); //局外等级
            AttrManager.Instance.AddBaseAttr(template, attrComp);
            MoveComponent moveComp = entity.MoveComponent;
            float speed = BattleCalcUtils.GetMoveSpeed(entity);
            moveComp.DirY = 0;
            moveComp.DirX = campComp.CampType == CAMP_TYPE.CampAttack ? speed : -speed; //从属性读取移动速度
        }

        public void RemoveHero(EntityWorld world, int entityId)
        {
            EntityBase entity = BattleDataManager.Instance.GetEntity(world, entityId);
            if (!BattleUtils.IsLifeBody(entity))
            {
                BattleLog.LogError("RemoveHero but entity is null and heroId");
                return;
            }
            //trigger
            BuffUtils.RemoveFinishBuffData(entity, true);
            BattleUtils.SetEntityDelayDead(entity);
            BuffUtils.RemoveFinishBuffDataByCarryOffBuf(entity);
        }
        
        /// <summary>
        /// 创建怪物
        /// </summary> 
        public EntityBase CreateMonster(EntityWorld world, CAMP_TYPE campType, int monsterId, FP posX, FP posY, JInt levelId, MONSTER_TYPE monsterType = MONSTER_TYPE.Default, CloneComponent cloneComp = null)
        {
            // try
            {
                MonsterCfg monster = BattleCfgManager.MonsterColl.GetDataById(monsterId);
                if (monster == null)
                {
                    BGame.Battle.BattleLog.LogError("   monsterId = " + monsterId);
                    return null;
                }

                TemplateCfg template = BattleCfgManager.TemplateColl.GetDataById(monster.AttrbTemp);
                if (template == null)
                {
                    BGame.Battle.BattleLog.LogError("   monster templateId = " + monster.AttrbTemp);
                    return null;
                }
                AttrComponent attrComp = world.componentPool.GetObject<AttrComponent>();
                AttrManager.Instance.AddBaseAttr(template, attrComp);
                MonsterComponent monsterComponent = world.componentPool.GetObject<MonsterComponent>();
                monsterComponent.LevelId = levelId;
                if (monsterType == MONSTER_TYPE.Default)
                    monsterComponent.MonsterType = (MONSTER_TYPE)monster.Qlt;
                else
                    monsterComponent.MonsterType = monsterType;

                MoveComponent moveComp = world.componentPool.GetObject<MoveComponent>();
                moveComp.PosX = posX;
                moveComp.PosY = posY;
                // moveComp.PosY = posY + BattleUtils.GridToWorld(monster.CollisionRadius);
                // moveComp.OffSetY = -BattleUtils.GridToWorld(monster.CollisionRadius);

                float speed = BattleCalcUtils.GetMoveSpeed(attrComp);
                moveComp.DirY = 0; //从属性读取移动速度
                FP heroPos = world.HeroEntity == null ? 0 : world.HeroEntity.MoveComponent.PosX;
                moveComp.DirX =heroPos > posX ? speed : -speed;
                moveComp.LookDir =  moveComp.DirX > 0 ? LOOK_DIR.LookRight : LOOK_DIR.LookLeft;
                CollisionComponent collisionComp = world.componentPool.GetObject<CollisionComponent>();
                collisionComp.CollType = CollisionType.Circle;
                collisionComp.Radius = BattleUtils.GridToWorld(monster.CollisionRadius);
                if (monster.CollisionOffset != null && monster.CollisionOffset.Count == 2)
                {
                    collisionComp.OffsetX = BattleUtils.GridToWorld(monster.CollisionOffset[0]);
                    collisionComp.OffsetY = BattleUtils.GridToWorld(monster.CollisionOffset[1]);
                }
                else
                {
                    //BattleLog.LogError("CreateMonster CollisionOffset invalid monsterId = " + monsterId);
                    collisionComp.OffsetX = 0;
                    collisionComp.OffsetY = 0;
                }
                LevelComponent levelComp = world.componentPool.GetObject<LevelComponent>();
                levelComp.Lv = monster.MonsterLv;
                CampComponent campComp = world.componentPool.GetObject<CampComponent>();
                campComp.CampType = campType;
                campComp.CfgId = monster.Id;
                campComp.ObjectType = OBJECT_TYPE.Monster;
                SkillComponent skillComp = world.componentPool.GetObject<SkillComponent>();
                skillComp.AutoUse = true;
                skillComp.InitAtkSpeed =  BattleCalcUtils.GetAtkSpeed(attrComp);
                if (world.Sim.SimBattleMode == BattleMode.PilingBattle)
                    skillComp.AutoUse = false;
                LifeComponent lifeComp = world.componentPool.GetObject<LifeComponent>();
                BuffComponent buffComponent = world.componentPool.GetObject<BuffComponent>();
                LogicCommandComponent logicCommand = world.componentPool.GetObject<LogicCommandComponent>();
                StatusComponent statusComponent = world.componentPool.GetObject<StatusComponent>();
                ListenerComponent listenerComponent = world.componentPool.GetObject<ListenerComponent>();
                AttackComponent attackComp = world.componentPool.GetObject<AttackComponent>();
                MoveBoundComponent mBoundComp = world.componentPool.GetObject<MoveBoundComponent>();
                AutoWalkComponent autoWalkComp = world.componentPool.GetObject<AutoWalkComponent>();
                autoWalkComp.IsAutoWalk = true;
                if (world.Sim.SimBattleMode == BattleMode.PilingBattle)
                {
                    mBoundComp.MaxX = 5;
                    mBoundComp.MinX = -5;
                }

                HeroDistanceComponent disComp = null;
                if (monsterComponent.MonsterType == MONSTER_TYPE.Boss ||
                    monsterComponent.MonsterType == MONSTER_TYPE.Elite)
                {
                    disComp = world.componentPool.GetObject<HeroDistanceComponent>();
                    disComp.Threshold = BattleConst.HERO_NEAR_DISTANCE;
                }
                // TrackComponent trackComponent = world.componentPool.GetObject<TrackComponent>();
                // trackComponent.Clear();
                EntityBase entity = world.CreateEntity("monster", monsterComponent, moveComp, skillComp, logicCommand, statusComponent, 
                    listenerComponent, campComp, collisionComp, attackComp, attrComp, buffComponent, lifeComp, levelComp, mBoundComp, autoWalkComp, cloneComp, disComp);
                // moveComp.OffSetX = (entity.ID % 6) / 10f - 0.3f;
                SetEntitySkill(skillComp, monster.SkillGroup, monster.SpriteSkillLv);
                attackComp.OffAtkDis = (entity.ID % 5) * 60; //保证偏移值在0.1 - 0.3
                lifeComp.LifeHP = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.Hp);//从属性读取初始化血量
                BattleLog.Log("++CreateMonster entity id = " + entity.ID + "  /  hp = " + lifeComp.LifeHP);
                if (skillComp.MainSkills.Count > 0)
                    skillComp.NextUseSKill = SkillUtils.GetNextUseSkill(entity);
                if (world.HeroEntity != null)
                    BuffUtils.AddGlobalBuff(world.HeroEntity, entity);
                lifeComp.LifeMaxHP = lifeComp.LifeHP;
                return entity;
            }
            // catch (Exception e)
            // {
            //     //日志上报
            //     BattleMode battleMode = world.Sim.SimBattleMode;
            //     string msg = "monsterId:" + monsterId + ",战斗模式:" + battleMode.ToString() + ",Msg:" + e.Message;
            //     DH.Log.ULogClient.ReportError("BattleReport", "BattleReport", msg);
            // }
            return null;
        }

        // 创建 Adventure 生存战城墙，只挂受击链需要的现有组件
        public EntityBase CreateAdventureWall(EntityWorld world, long maxHp)
        {
            MoveComponent moveComp = world.componentPool.GetObject<MoveComponent>();
            moveComp.PosX = BattleConst.ADVENTURE_WALL_POS_X;
            moveComp.PosY = BattleConst.ADVENTURE_WALL_POS_Y;
            moveComp.DirX = 0;
            moveComp.DirY = 0;

            CollisionComponent collisionComp = world.componentPool.GetObject<CollisionComponent>();
            // 碰撞范围覆盖五名英雄站位
            collisionComp.CollType = CollisionType.Rect;
            collisionComp.Width = BattleConst.ADVENTURE_WALL_WIDTH;
            collisionComp.Height = BattleConst.ADVENTURE_WALL_HEIGHT;

            CampComponent campComp = world.componentPool.GetObject<CampComponent>();
            campComp.CampType = CAMP_TYPE.CampAttack;
            campComp.CfgId = 0;
            campComp.ObjectType = OBJECT_TYPE.Building;

            AttrComponent attrComp = world.componentPool.GetObject<AttrComponent>();
            LifeComponent lifeComp = world.componentPool.GetObject<LifeComponent>();
            lifeComp.LifeHP = maxHp;
            lifeComp.LifeMaxHP = maxHp;

            LogicCommandComponent logicCommand = world.componentPool.GetObject<LogicCommandComponent>();
            // 伤害计算和受击表现都会记录 BeAtkHistory，城墙也必须具备受击组件
            AttackComponent attackComp = world.componentPool.GetObject<AttackComponent>();
            BuffComponent buffComp = world.componentPool.GetObject<BuffComponent>();
            StatusComponent statusComp = world.componentPool.GetObject<StatusComponent>();
            ListenerComponent listenerComp = world.componentPool.GetObject<ListenerComponent>();

            return world.CreateEntity("adventure_wall", moveComp, collisionComp, campComp, attrComp, lifeComp,
                logicCommand, attackComp, buffComp, statusComp, listenerComp);
        }

        private void SetEntitySkill(SkillComponent skillComp, List<int> skills, List<int> skillLvs, int count = -1)
        {
            if (count == -1)
                count = skills.Count;
            //部分随从就2个技能
            if (count > skills.Count)
                count = skills.Count;
            for (int i = 0; i < count; i++)
            {
                JInt skill = skills[i];
                JInt lv = skillLvs[i];
                SkillCfg cfg = BattleCfgManager.SkillColl.GetDataBySkillSkillLevel(skill, lv);
                switch ((SkillType)cfg.SkillType)
                {
                    case SkillType.NormalAttack:
                        SkillUtils.AddMainSKill(skillComp, cfg.Id, i == 0);
                        SkillUtils.DoPassiveSkill( skillComp.World.EntityList, skillComp.Entity, cfg);
                        break;
                    case SkillType.PassiveSkill:
                        var list = skillComp.World.EntityList;
                        SkillUtils.DoPassiveSkill(list, skillComp.Entity, cfg);
                        SkillUtils.AddPassSkill(skillComp, cfg.Id, cfg.Skill);
                        break;
                }
            }
        }

        //升级随从
        public void UpGradePartner(EntityWorld world, int id, int lv, int star, int buffLv)
        {
            
        }

        public void ScaleHpAttr(EntityWorld world, EntityBase mainEntity)
        {
            
        }

        private void PetAttrCal(EntityWorld world, int partnerId, AttrComponent attrComp, EntityBase mainEntity, bool isUseMonster = false)
        {
        }

        //创建随从
        public EntityBase CreatePartner(EntityWorld world, int partnerId, int lv, int star, int buffLv, EntityBase mainEntity = null, bool isUseMonster = false)
        {
            return null;
        }

        #region  创建英雄相关
        /// <summary>
        /// 根据阵容快照创建英雄并通知表现层
        /// </summary>
        public EntityBase CreateMainHero(EntityWorld world, CAMP_TYPE campType, int heroId, int heroLv, int roleId, MapField<int, long> extraAttrs, bool isAuto, int quality, int star, IReadOnlyDictionary<int, long> equipAttrs = null)
        {
            EntityBase entity = CreateHero(world, campType, heroId, heroLv, roleId, extraAttrs,
                isAuto, quality, star, equipAttrs);
            if (entity == null)
                return null;
            //同步最大HP
            //刷新所有技能
            if (entity.World.IsClient)
            {
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.SkillRefreshAll);
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.CreateHero);
            }
            return entity;
        }

        public void OnRefreshAllSkill(EntityWorld world)
        {
           
        }


        #endregion  创建英雄相关
    }
}
