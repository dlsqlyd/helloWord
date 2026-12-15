using System;
using System.Collections.Generic;
using UnityEngine.Scripting;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    /// <summary>
    /// 英雄自动走向最近怪物
    /// </summary>
    public class AutoWalkSystem : SystemBase
    {
        [Preserve]
        public AutoWalkSystem()
        {

        }

        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(AutoWalkComponent),
                typeof(MoveComponent),
            };
        }

        public override void Init()
        {
            BattleLog.Log("AutoWalk System Init");
        }

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
            JInt tick = 3;
            if (m_world.FrameCount % tick != 0)
                return;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = list[i];
                if (entity.JumpCastSkillComponent != null)
                    continue;
                if (!BattleUtils.IsLifeBody(entity))
                    continue;
                AutoWalkComponent autoWalkComp = entity.AutoWalkComponent;
                if (!autoWalkComp.IsExecutable || !autoWalkComp.IsAutoWalk)
                    continue;
                // TrackComponent trackComponent = entity.TrackComponent;
                // if (trackComponent != null && trackComponent.BeginTime > 0)
                //     continue;
                MoveComponent moveComp = entity.MoveComponent;
                AttackComponent attackComp = entity.AttackComponent;
                CampComponent campComp = entity.CampComponent;
                AttrComponent attrComp = entity.AttrComponent;
                RepelComponent repelComp = entity.RepelComponent;
                StatusComponent statusComp = entity.StatusComponent;
                bool stopMove = statusComp.GetStatus(BuffSpecialTag.Dizziness) 
                || statusComp.GetStatus(BuffSpecialTag.Idle)
                || statusComp.GetStatus(BuffSpecialTag.Paralysis)
                || statusComp.GetHandStatus(HandSpecialTag.BeSprint)
                || statusComp.GetHandStatus(HandSpecialTag.BeSnag) || repelComp != null;
                if (stopMove)
                {
                    moveComp.DirX = 0;
                    moveComp.DirY = 0;
                    continue;
                }
                // Adventure 英雄和城墙固定，怪物只向城墙移动。
                if (m_world.Sim.SimBattleMode == BattleMode.PVELineMain)
                {
                    if (BattleUtils.IsHero(campComp) || BattleUtils.IsBuilding(campComp))
                    {
                        moveComp.DirX = 0;
                        moveComp.DirY = 0;
                        continue;
                    }

                    if (BattleUtils.IsMonster(campComp))
                    {
                        if (attackComp != null && attackComp.IsCanfire)
                        {
                            moveComp.DirX = 0;
                            moveComp.DirY = 0;
                            continue;
                        }

                        EntityBase wall = (m_world as EntityWorld)?.DefHeroEntity;
                        if (wall != null && BattleUtils.IsLifeBody(wall))
                        {
                            autoWalkComp.TargetId = wall.ID;
                            FP survivalSpeed = BattleCalcUtils.GetMoveSpeed(attrComp);
                            moveComp.DirX = 0;
                            moveComp.DirY = wall.MoveComponent.PosY < moveComp.PosY ? -survivalSpeed : survivalSpeed;
                        }
                        continue;
                    }
                }
                //正在攻击范围内，停止自动行走
                if (attackComp != null && attackComp.IsCanfire)
                {
                    moveComp.DirX = 0;
                    continue;
                }

                //寻找最近的敌方活体
                EntityBase target = FindNearestEnemy(entity, campComp);
                if (target == null)
                {
                    autoWalkComp.TargetId = 0;
                    moveComp.DirX = 0;
                    continue;
                }

                autoWalkComp.TargetId = target.ID;
                //设置移动方向
                float speed = BattleCalcUtils.GetMoveSpeed(attrComp);
                if (entity.JoyComponent != null && entity.JoyComponent.JoyDirX != 0)
                {
                    float radius = 0;
                    if (entity.CollisionComponent != null)
                        radius = entity.CollisionComponent.Radius.AsFloat();
                    if (Math.Abs(target.MoveComponent.PosX.AsFloat() - moveComp.PosX.AsFloat()) >
                        entity.AttackComponent.AttackRange + radius)
                        continue;
                }
                if (target.MoveComponent.PosX > moveComp.PosX)
                {
                    moveComp.DirX = speed;
                    moveComp.LookDir = LOOK_DIR.LookRight;
                }
                else
                {
                    moveComp.DirX = -speed;
                    moveComp.LookDir = LOOK_DIR.LookLeft;
                }
            }
        }

        /// <summary>
        /// 寻找最近的敌方活体单位
        /// </summary>
        private EntityBase FindNearestEnemy(EntityBase self, CampComponent selfCamp)
        {
            EntityBase nearest = null;
            FP minDis = FP.MaxValue;
            List<EntityBase> allEntities = m_world.m_entityList;
            JInt count = allEntities.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase other = allEntities[i];
                if (other == self)
                    continue;
                if (!BattleUtils.IsLifeBody(other))
                    continue;
                CampComponent otherCamp = other.CampComponent;
                if (otherCamp == null || otherCamp.CampType == selfCamp.CampType)
                    continue;
                //只追踪怪物、英雄、随从
                if (!BattleUtils.IsMonster(otherCamp) && !BattleUtils.IsHero(otherCamp))
                    continue;
                FP dis = BattleUtils.Disance(self, other);
                if (dis < minDis)
                {
                    minDis = dis;
                    nearest = other;
                }
            }
            return nearest;
        }
    }
}
