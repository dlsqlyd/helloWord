using System.Collections.Generic;
using System;
using BGame.Battle;

/*
服务器执行逻辑端 测试代码
1、调用Init()初始化游戏世界
2、每帧调用Update （interval 每帧间隔时间前端目前是0.05）
*/
namespace Slot.Game
{
    public class ServerGameStart
    {
        private Simulation curSim;


        public void Init()
        {
            curSim = CreateClientSimulation();
        }

        
        public void Update(float interval)
        {
            curSim?.Run(interval, out JInt isWin);
        }


        private Simulation CreateClientSimulation()
        {
            Simulation sim = new Simulation(BattleConst.CLIENT_SIMULATION_ID, false, BattleMode.PVELineMain);
            EntityWorld entityWorld = new EntityWorld();
            entityWorld.Init(true, sim);
            sim.SetEntityWorld(entityWorld);
            entityWorld.IsStart = true;
            return sim;
        }
    }
}