using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using BGame.Battle.TrueSync;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    /// <summary>
    /// 用于处理移动方向的系统
    /// </summary>
    public class MoveSystem : SystemBase
    {
        [Preserve]
        public MoveSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(MoveComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("Move System Init");
        } 

        public override void FixedUpdate(int deltaTime)
        {
            long time = m_world.CurTime;
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
            JInt tick = 3;
            if (m_world.FrameCount % tick != 0) //降低检查频率
                return;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = list[i];
                if (entity.JumpCastSkillComponent != null || entity.RepelComponent != null)
                    continue;
                MoveComponent moveComponent = entity.MoveComponent;
                StatusComponent statusComp = entity.StatusComponent; 
                CampComponent campComp = entity.CampComponent;
                if(BattleUtils.IsPartner(campComp) || BattleUtils.IsHero(campComp))
                    continue;
                AttackComponent attackComp = entity.AttackComponent;
                if(attackComp != null && attackComp.LastAttackTime > m_world.CurTime)
                    continue;
                if (statusComp != null)
                {
                    bool stopMove = statusComp.GetStatus(BuffSpecialTag.Dizziness) 
                    || statusComp.GetStatus(BuffSpecialTag.Idle) 
                    || statusComp.GetHandStatus(HandSpecialTag.BeSprint)
                    || statusComp.GetStatus(BuffSpecialTag.Paralysis)
                    || statusComp.GetHandStatus(HandSpecialTag.BeSnag);
                    if(stopMove)
                        continue;
                }

                bool IsAutoWalk = false;
                if (entity.AutoWalkComponent != null)
                    IsAutoWalk = entity.AutoWalkComponent.IsAutoWalk;
                JoyComponent joyComponent = entity.JoyComponent;
                if (joyComponent != null && joyComponent.JoyDirX != 0)
                    IsAutoWalk = false;
                // if (entity.TrackComponent != null && entity.TrackComponent.BeginTime > 0)
                // {
                //     if (!entity.TrackComponent.IsCanJoyMove)
                //         continue;
                //     if (IsAutoWalk)
                //         continue;
                // }
                float delat = deltaTime;
                FP oldPosX = moveComponent.PosX;
                FP oldPosY = moveComponent.PosY;
                if (BattleUtils.IsMonster(campComp))
                {
                    AdjustDirY(entity);
                }

                if (moveComponent.IsExecutable && BattleUtils.IsMoving(moveComponent))
                {
                    FP stepX = moveComponent.DirX.AsFloat() * delat / 1000f * tick;
                    FP stepY = moveComponent.DirY.AsFloat() * delat / 1000f * tick;
                    moveComponent.PosX = (moveComponent.PosX + moveComponent.DirX.AsFloat() * delat / 1000f * tick).AsFloat();
                    moveComponent.PosY = (moveComponent.PosY + moveComponent.DirY.AsFloat() * delat / 1000f * tick).AsFloat();
                    ClampThrowBulletPosition(entity, moveComponent);
                    ClampTargetPointBulletPosition(entity, moveComponent, oldPosX, oldPosY, stepX, stepY);
                }
                // if (entity.ID == 3)
                // {
                //     BattleLog.Log("time =" + m_world.CurTime + " olds: " + oldPosX + "  newx:" + moveComponent.PosX);
                // }
            }
        }

        private void ClampThrowBulletPosition(EntityBase entity, MoveComponent moveComponent)
        {
            ThrowBulletComponent throwBulletComponent = entity.ThrowBulletComponent;
            if (throwBulletComponent == null || throwBulletComponent.IsStopped)
                return;

            FP offsetX = moveComponent.PosX - throwBulletComponent.OriginPosX;
            FP offsetY = moveComponent.PosY - throwBulletComponent.OriginPosY;
            FP maxDistance = throwBulletComponent.MaxDistance;
            if (maxDistance > 0 && offsetX * offsetX + offsetY * offsetY < maxDistance * maxDistance)
                return;

            TSVector2 direction = new TSVector2(moveComponent.DirX, moveComponent.DirY);
            if (direction.x != 0 || direction.y != 0)
            {
                direction.Normalize();
                moveComponent.PosX = throwBulletComponent.OriginPosX + direction.x * maxDistance;
                moveComponent.PosY = throwBulletComponent.OriginPosY + direction.y * maxDistance;
            }
            else
            {
                moveComponent.PosX = throwBulletComponent.OriginPosX;
                moveComponent.PosY = throwBulletComponent.OriginPosY;
            }
            if (throwBulletComponent.DestroyAtMaxDistance)
            {
                m_world.DestroyEntity(entity.ID);
                return;
            }
            BattleUtils.StopThrowBullet(moveComponent, throwBulletComponent);
        }

        //子弹类型9 目标死亡或消失后飞向缓存的目标点，本帧步长足以越过目标点时吸附到目标点
        private void ClampTargetPointBulletPosition(EntityBase entity, MoveComponent moveComponent, FP oldPosX,
            FP oldPosY, FP stepX, FP stepY)
        {
            TargetPointBulletComponent targetPointBulletComponent = entity.TargetPointBulletComponent;
            AdjustMVComponent adjustMVComponent = entity.AdjustMVComponent;
            if (targetPointBulletComponent == null || adjustMVComponent == null ||
                targetPointBulletComponent.IsAtTargetPos)
                return;
            //目标仍存活时由 AdjustMVSystem 追踪实时位置，命中交给碰撞判定
            if (m_world.TryGetEntity(adjustMVComponent.TargetEntityId, out EntityBase target) &&
                BattleUtils.IsLifeBody(target))
                return;
            FP toX = targetPointBulletComponent.TargetPosX - oldPosX;
            FP toY = targetPointBulletComponent.TargetPosY - oldPosY;
            if (toX * toX + toY * toY > stepX * stepX + stepY * stepY)
                return;
            moveComponent.PosX = targetPointBulletComponent.TargetPosX;
            moveComponent.PosY = targetPointBulletComponent.TargetPosY;
            targetPointBulletComponent.IsAtTargetPos = true;
        }

        //如果怪物和英雄的距离小于5 需要有y轴位移
        private void AdjustDirY(EntityBase entity)
        {
            EntityWorld entityWorld = m_world as EntityWorld;
            // Adventure 怪物向城墙方向修正移动。
            EntityBase wall = entityWorld.DefHeroEntity;
            if (wall != null)
            {
                MoveComponent survivalMove = entity.MoveComponent;
                FP speed = BattleCalcUtils.GetMoveSpeed(entity.AttrComponent);
                survivalMove.DirX = 0;
                survivalMove.DirY = wall.MoveComponent.PosY < survivalMove.PosY ? -speed : speed;
            }

            // EntityBase heroEntity = entityWorld.HeroEntity;
            // MoveComponent heroMove = heroEntity.MoveComponent;
            // MoveComponent move = entity.MoveComponent;
            // float disX = Math.Abs(move.PosX.AsFloat() - heroMove.PosX.AsFloat());
            // if (disX < 4)
            // {
            //     float disY = heroMove.PosY.AsFloat() - move.PosY.AsFloat();
            //     float disYAbs = Math.Abs(disY);
            //     move.DirY = disYAbs < 1 ? 0 : (disY / disYAbs * 0.5f) ;
            // }
        }
    }
}
