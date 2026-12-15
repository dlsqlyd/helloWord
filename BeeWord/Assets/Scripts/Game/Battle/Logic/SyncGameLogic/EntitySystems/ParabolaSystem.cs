using System;
using System.Collections.Generic;
using System.Linq;
using BGame.Battle.TrueSync;
using UnityEngine.Scripting;

namespace BGame.Battle
{
    /// <summary>
    /// 计算抛物线的系统
    /// </summary>
    public class ParabolaSystem : SystemBase
    {
        [Preserve]
        public ParabolaSystem()
        {
            
        }
        
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(ParabolaComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("ParabolaSystem Init");
        } 

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
             if (m_world.FrameCount % 3 != 0) //降低检查频率
                return;
            List<EntityBase> list = GetEntityList();
            JInt count = list.Count;
            for (int i = 0; i < count; i++)
            {
                //  BattleLog.Log("+++++Move System FixedUpdate  entityId = " + list[i].ID);
                EntityBase entity = list[i];
                MoveComponent moveComponent = entity.MoveComponent;
                ParabolaComponent parabolaComponent = entity.ParabolaComponent;
                if (parabolaComponent.IsExecutable)
                {
                    parabolaComponent.FlyTime += deltaTime;
                    FP flyTime = parabolaComponent.FlyTime / 1000f;
                    FP x = parabolaComponent.V0 * FP.Cos(parabolaComponent.Angle0) * flyTime;
                    FP y = parabolaComponent.V0 * FP.Sin(parabolaComponent.Angle0) * flyTime - flyTime * flyTime * BattleConst.GRAVITY_NUM / 2f;
                    moveComponent.DirX = (x - (moveComponent.PosX - parabolaComponent.OriginPosX)).AsFloat();
                    moveComponent.DirY = (y - (moveComponent.PosY - parabolaComponent.OriginPosY)).AsFloat();
                    // BattleLog.Log("+++++Parabola System deltaTime = " + flyTime + " / x = " + x.AsFloat() + " / y = " + y.AsFloat());
                    moveComponent.PosX = (x + parabolaComponent.OriginPosX).AsFloat();
                    moveComponent.PosY = (y + parabolaComponent.OriginPosY).AsFloat();
                    moveComponent.IsExecutable = false; //moveComponent 计算 由于有一次中间数据生成 会有精度丢失
                    if (parabolaComponent.FlyTime / 1000f >= parabolaComponent.TotleTime.AsFloat() + 0.1f)
                    {
                        BattleUtils.SetEntityDead(entity);
                    }
                }
            }
        } 
    }
}