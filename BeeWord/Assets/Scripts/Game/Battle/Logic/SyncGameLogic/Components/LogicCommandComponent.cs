using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

/*
和ViewCommondComponent匹配
LogicCommondComponent 负责存储命令
ViewCommondComponent  负责执行命令
*/
namespace BGame.Battle
{
    /// <summary>
    /// 逻辑与渲染交互，暂时不需要序列化
    /// </summary>
    public class LogicCommandComponent : ComponentBase
    {
        public List<CommandData> CommandList = new List<CommandData>(); 
        public override void Clear()
        {
            IsExecutable = true; 
            CommandList.Clear();
        }
    }
}