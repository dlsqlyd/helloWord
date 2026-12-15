using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BGame.Battle.TrueSync;
using Slot.Config;
using UnityEngine.Scripting;

//由于被攻击单位在移动 需要不断矫正有明确目标的子弹方向
namespace BGame.Battle
{
    public class AdjustMVSystem : SystemBase
    {
        [Preserve]
        public AdjustMVSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(AdjustMVComponent),
                typeof(MoveComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("AdjustMVSystem Init");
        } 

        public override void FixedUpdate(int deltaTime)
        {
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
                AdjustMVComponent adjustMVComponent = entity.AdjustMVComponent;
                if (!adjustMVComponent.IsExecutable)
                    continue;
                CampComponent campComponent = entity.CampComponent;
                if (campComponent.ObjectType != OBJECT_TYPE.Bullet)
                    continue;
                BulletCfg bulletCfg = BattleCfgManager.BulletColl.GetDataById(campComponent.CfgId);
                if (bulletCfg.TrackType != (int)BulletType.Line &&
                    bulletCfg.TrackType != (int)BulletType.Split &&
                    bulletCfg.TrackType != (int)BulletType.Penetrate &&
                    bulletCfg.TrackType != (int)BulletType.SplitPenetrate &&
                    bulletCfg.TrackType != (int)BulletType.LineAtTargetPoint)
                    continue;
                MoveComponent moveComponent = entity.MoveComponent;
                CollisionComponent collisionComp = entity.CollisionComponent;
                TargetPointBulletComponent targetPointBulletComponent = entity.TargetPointBulletComponent;
                if (!TryGetTrackingTargetPoint(adjustMVComponent, targetPointBulletComponent, out FP targetPosX, out FP targetPosY))
                    continue;
                SetDirectionByPoint(moveComponent, collisionComp, targetPosX, targetPosY, bulletCfg);
            }
        }

        //获取实时目标中心或类型9缓存的目标点
        private bool TryGetTrackingTargetPoint(AdjustMVComponent adjustMVComponent, TargetPointBulletComponent targetPointBulletComponent, 
            out FP targetPosX, out FP targetPosY)
        {
            if (m_world.TryGetEntity(adjustMVComponent.TargetEntityId, out EntityBase targetEntity) &&
                (targetPointBulletComponent == null || BattleUtils.IsLifeBody(targetEntity)))
            {
                MoveComponent targetMoveComponent = targetEntity.MoveComponent;
                CollisionComponent targetCollisionComponent = targetEntity.CollisionComponent;
                targetPosX = targetMoveComponent.PosX + targetCollisionComponent.OffsetX;
                targetPosY = targetMoveComponent.PosY + targetCollisionComponent.OffsetY;
                if (targetPointBulletComponent != null)
                {
                    targetPointBulletComponent.TargetPosX = targetPosX;
                    targetPointBulletComponent.TargetPosY = targetPosY;
                }
                return true;
            }

            if (targetPointBulletComponent != null)
            {
                targetPosX = targetPointBulletComponent.TargetPosX;
                targetPosY = targetPointBulletComponent.TargetPosY;
                return true;
            }

            targetPosX = 0;
            targetPosY = 0;
            return false;
        }

        //按目标点修正子弹方向，方向长度按配置飞行速度裁剪
        private void SetDirectionByPoint(MoveComponent moveComponent, CollisionComponent collisionComp,
            FP targetPosX, FP targetPosY, BulletCfg bulletCfg)
        {
            FP x1 = targetPosX - (moveComponent.PosX + collisionComp.OffsetX);
            FP y1 = targetPosY - (moveComponent.PosY + collisionComp.OffsetY);
            TSVector2 vec = TSVector2.ClampMagnitude(new TSVector2(x1, y1), BattleUtils.GridToWorld(bulletCfg.FlyVec));
            moveComponent.DirX = Convert.ToInt32(vec.x.AsFloat() * 10000) / 10000f;
            moveComponent.DirY = Convert.ToInt32(vec.y.AsFloat() * 10000) / 10000f;
        }
    }
}
