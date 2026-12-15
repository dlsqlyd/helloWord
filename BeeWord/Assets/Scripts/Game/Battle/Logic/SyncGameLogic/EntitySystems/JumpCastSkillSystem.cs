using System;
using System.Collections.Generic;
using BGame.Battle.TrueSync;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    /// <summary>
    /// 驱动施法位移
    /// </summary>
    public class JumpCastSkillSystem : SystemBase
    {
        [Preserve]
        public JumpCastSkillSystem()
        {
        }

        public override Type[] GetFilter()
        {
            return new Type[]
            {
                typeof(MoveComponent),
                typeof(JumpCastSkillComponent),
            };
        }

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;

            int tick = 3;
            bool updateMove = m_world.FrameCount % tick == 0;
            int moveDeltaTime = deltaTime * tick;

            List<EntityBase> list = GetEntityList();
            for (int i = list.Count - 1; i >= 0; i--)
            {
                EntityBase entity = list[i];
                JumpCastSkillComponent jumpCastSkill = entity.JumpCastSkillComponent;
                MoveComponent move = entity.MoveComponent;
                if (jumpCastSkill == null || move == null)
                    continue;

                if (jumpCastSkill.MoveParam == null && !updateMove)
                    continue;

                if (!BattleUtils.IsLifeBody(entity))
                {
                    entity.RemoveComp<JumpCastSkillComponent>();
                    continue;
                }

                if (jumpCastSkill.MoveParam != null)
                {
                    UpdateMoveParam(entity, move, jumpCastSkill);
                    continue;
                }

                switch (jumpCastSkill.State)
                {
                    case JumpCastSkillState.MovingToTarget:
                        if (MoveTowards(move, jumpCastSkill.Target.x, jumpCastSkill.Target.y, moveDeltaTime))
                        {
                            jumpCastSkill.State = JumpCastSkillState.WaitingAtTarget;
                            jumpCastSkill.EffectEndTime = SkillUtils.ExecuteMoveSkillEffects(entity, jumpCastSkill.SkillId);
                        }
                        break;
                    case JumpCastSkillState.WaitingAtTarget:
                        if (m_world.CurTime >= jumpCastSkill.EffectEndTime &&
                            !SkillUtils.HasPendingSkillEffects(entity, jumpCastSkill.SkillId))
                        {
                            jumpCastSkill.State = JumpCastSkillState.MovingBack;
                            BattleLog.Log($"time:{m_world.CurTime} 技能移动返回开始 skillId:{jumpCastSkill.SkillId} entityId:{entity.ID}");
                        }
                        break;
                    case JumpCastSkillState.MovingBack:
                        if (MoveTowards(move, jumpCastSkill.Origin.x, jumpCastSkill.Origin.y, moveDeltaTime))
                        {
                            BattleLog.Log($"time:{m_world.CurTime} 技能移动返回结束 skillId:{jumpCastSkill.SkillId} entityId:{entity.ID}");
                            entity.RemoveComp<JumpCastSkillComponent>();
                        }
                        break;
                    default:
                        entity.RemoveComp<JumpCastSkillComponent>();
                        break;
                }
            }
        }

        private void UpdateMoveParam(EntityBase entity, MoveComponent move, JumpCastSkillComponent jump)
        {
            List<List<int>> param = jump.MoveParam;
            long elapsed = m_world.CurTime - jump.StartTime;
            bool hasWaypoint = param[0][0] == 1 || param[0][0] == 2;
            if (hasWaypoint)
            {
                if (TryUpdatePhase(JumpCastSkillState.MovingToWaypoint, jump.Origin, jump.Waypoint, param[1][0]))
                    return;
                if (TryUpdatePhase(JumpCastSkillState.WaitingAtWaypoint, jump.Waypoint, jump.Waypoint, param[3][0]))
                    return;
            }
            int travelTime = param[hasWaypoint ? 4 : 1][0];
            if (TryUpdatePhase(JumpCastSkillState.MovingToTarget, jump.Waypoint, jump.Target, travelTime))
                return;

            // 同帧跨过落点时也要先释放技能
            if (jump.State != JumpCastSkillState.WaitingAtTarget && jump.State != JumpCastSkillState.MovingBack)
            {
                move.PosX = jump.Target.x;
                move.PosY = jump.Target.y;
                jump.State = JumpCastSkillState.WaitingAtTarget;
                SkillUtils.ExecuteMoveSkillEffects(entity, jump.SkillId);
            }

            if (TryUpdatePhase(JumpCastSkillState.WaitingAtTarget, jump.Target, jump.Target, param[param.Count - 2][0]))
                return;
            if (TryUpdatePhase(JumpCastSkillState.MovingBack, jump.Target, jump.Origin, param[param.Count - 1][0]))
                return;

            move.PosX = jump.Origin.x;
            move.PosY = jump.Origin.y;
            entity.RemoveComp<JumpCastSkillComponent>();

            bool TryUpdatePhase(JumpCastSkillState state, TSVector2 from, TSVector2 to, int duration)
            {
                // 扣除已过阶段，余下的是本段用时
                if (elapsed >= duration)
                {
                    elapsed -= duration;
                    return false;
                }

                jump.State = state;
                TSVector2 position = from;
                if (from != to)
                {
                    position += (to - from) * ((FP)elapsed / duration);
                    if (to.x != from.x)
                        move.LookDir = to.x < from.x ? LOOK_DIR.LookLeft : LOOK_DIR.LookRight;
                }
                move.PosX = position.x;
                move.PosY = position.y;
                return true;
            }
        }

        private bool MoveTowards(MoveComponent move, FP targetX, FP targetY, int deltaTime)
        {
            FP deltaX = targetX - move.PosX;
            FP deltaY = targetY - move.PosY;
            FP distance = FP.Sqrt(deltaX * deltaX + deltaY * deltaY);
            FP step = BattleConst.SKILL_MOVE_SPEED * (deltaTime / 1000f);
            if (distance <= step || distance == 0)
            {
                move.PosX = targetX;
                move.PosY = targetY;
                return true;
            }

            move.PosX += deltaX / distance * step;
            move.PosY += deltaY / distance * step;
            if (deltaX < 0)
                move.LookDir = LOOK_DIR.LookLeft;
            else if (deltaX > 0)
                move.LookDir = LOOK_DIR.LookRight;
            return false;
        }
    }
}
