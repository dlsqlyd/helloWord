
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using BGame.Battle.Client;
#if !SERVERMODE
    using Slot.Game;
#endif

namespace BGame.Battle
{
    /// <summary>
    /// 模拟器
    /// 可以存在多个Id
    /// </summary>
    public class Simulation
    {
        EntityWorld m_EntityWorld;        
        public IReadOnlyDictionary<int, Qd.Proto.Hero> FormationHeroes { get; set; }
        public BattleMode SimBattleMode = BattleMode.PVELineMain;
        List<ISimulativeBehaviour> m_Behaviours;
        byte m_SimulationId;
        public JInt IsBattleEnd;
        public bool IsPlaybacklMode; //true：不用快照 不用回滚，不用缓存消息，用于裁判或者回放模式
        public JInt RollBackFrameId; //回退的逻辑帧率
        public JInt ChaseFrameId;//回退后 需要快速追上的逻辑帧率
        public bool IsWaitingValid = false;
        public JInt IsWaitingWin = 0;
        public BattleMode WaitingMode = BattleMode.PVELineMain;
        public BattleTime battleTime;
        // 销毁中和已销毁分开记录
        public bool IsDisposed { get; private set; }
        public bool IsTearingDown { get; private set; }

        public Simulation(byte id, bool isPlaybacklMode, BattleMode battleMode)
        {
            SimBattleMode = battleMode;
            m_SimulationId = id;
            IsBattleEnd = BattleUtils.GetBoolFalseValue();
            IsPlaybacklMode = isPlaybacklMode;
            RollBackFrameId = 0;
            ChaseFrameId = 0;
            m_Behaviours = new List<ISimulativeBehaviour>();
            battleTime = new BattleTime();
            battleTime.Init();
        }

        public void Dispose()
        {
            if (IsDisposed)
                return;

            IsTearingDown = true;
            m_Behaviours?.Clear();
            m_Behaviours = null;
            m_EntityWorld?.Dispose();
            m_EntityWorld = null;
            FormationHeroes = null;
            // 表现回收期间可能创建延时任务，统一在 World 释放后清理。
            battleTime?.UnScheduleAll();
            IsDisposed = true;
        }
        public void SetEntityWorld(EntityWorld world)
        {
            m_EntityWorld = world;
        }
        public EntityWorld GetEntityWorld() { return m_EntityWorld; }
        public byte GetSimulationId() { return m_SimulationId; }
        public void Start()
        {
            foreach (ISimulativeBehaviour beh in m_Behaviours)
                beh.Start();
        }

        public void Quit()
        {
            if (m_Behaviours == null)
                return;
            foreach (ISimulativeBehaviour beh in m_Behaviours)
            {
                if(beh != null)
                    beh.Quit();
            }
        }
        
        public T GetBehaviour<T>()where T:ISimulativeBehaviour
        {
            foreach(ISimulativeBehaviour beh in m_Behaviours)
            {
                if (beh.GetType() == typeof(T)) return (T)beh;
            }
            return default(T);
        }
        public bool ContainBehaviour(ISimulativeBehaviour beh)
        {
            foreach(ISimulativeBehaviour item in m_Behaviours)
            {
                if (item == beh) return true;
                if (item.GetType() == beh.GetType()) return true;
            }
            return false;
        }
        public Simulation AddBehaviour(ISimulativeBehaviour beh)
        {
            if (!ContainBehaviour(beh))
            {
                m_Behaviours.Add(beh);
                beh.Sim = this;
            }
            return this;
        }
        public void RemoveBehaviour(ISimulativeBehaviour beh)
        {
            if (ContainBehaviour(beh))
            {
                m_Behaviours.Remove(beh);
                beh.Sim = null;
            }              
        }

        public bool Run(float interval, out JInt isWin)
        {
            isWin = BattleUtils.GetBoolFalseValue();
            // 已销毁的战斗不再执行逻辑帧
            if (IsDisposed || m_EntityWorld == null)
                return false;
            if (IsBattleEnd == BattleUtils.GetBoolTrueValue())
            {
                // if (m_EntityWorld.IsClient)
                // {
                //     // BattleDataManager.Instance.IsBattleEnd(m_EntityWorld, SimBattleMode, out isWin);
                //     m_EntityWorld.OptimisticFixedLoop((int)(interval * 1000));
                // }
                return true;
            }

            return RunLogic(interval, out isWin);
        }

        private bool RunLogic(float interval, out JInt isWin)
        {
            isWin = BattleUtils.GetBoolFalseValue();
            // if (!m_EntityWorld.IsValid)
            // {
            //     BattleLog.LogError("====waiting valid");
            //     return false;
            // }

            if (!m_EntityWorld.IsStart)
                return false;
            IsBattleEnd = BattleDataManager.Instance.IsBattleEnd(m_EntityWorld, SimBattleMode, out isWin);
            if (IsBattleEnd == BattleUtils.GetBoolTrueValue())
            {
                long hp = m_EntityWorld.HeroEntity.LifeComponent.LifeHP;
                if (hp <= 0)
                {
                    PrefabComponent prefabComp = m_EntityWorld.HeroEntity.PrefabComponent;
                    if(prefabComp != null)
                        prefabComp.BattleObj?.Dead(true);
                }
                return false;
            }
            battleTime.UpdateTime(interval);
            m_EntityWorld.OptimisticFixedLoop((int)(interval * 1000));
            if (m_Behaviours != null)
            {
                for (int i = 0; i < m_Behaviours.Count; ++i)
                    m_Behaviours[i].Update();
            }  
            return true;
        }

        public void SetaBattleEnd(bool isEnd)
        {
            IsBattleEnd = BattleUtils.GetBoolTrueValue();
        }
    }
}

