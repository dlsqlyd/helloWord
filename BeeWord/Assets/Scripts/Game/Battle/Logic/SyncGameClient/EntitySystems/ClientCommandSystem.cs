using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

/*
ClientCommandSystem  负责管理执行命令
*/
namespace BGame.Battle.Client
{
    public class ClientCommandSystem : SystemBase
    {
        public override Type[] GetFilter()
        {
            return new Type[] {
                typeof(LogicCommandComponent),
                typeof(PrefabComponent),
            };
        }

        public override void Init()
        {  
            BattleLog.Log("ClientCommandSystem System Init");
        }

        public override void FixedUpdate(int deltaTime)
        {
             if (m_world.FrameCount % 3 != 0) //降低检查频率
                return;
            List<EntityBase> list = GetEntityList();
            int count = list.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = list[i];
                LogicCommandComponent logicCommand = entity.LogicCommandComponent;
                if (!logicCommand.IsExecutable)
                    continue;
                List<CommandData> commandList = logicCommand.CommandList;
                int len = commandList.Count;
                for (int j = 0; j < len; j++)
                {
                    CommandData commandData = commandList[j];
                    CommandManager.Instance.DispatchCommand(entity, commandData);
                }
                BattleCache.PushCommand(commandList);
            }
        }
    }
}