using System;
using System.Collections.Generic;
using System.IO;
using Google.Protobuf;
using Slot.Config;
using BattleData;
using Qd.Proto;
using System.Linq;

namespace BGame.Battle
{
    /// <summary>
    /*
    1、自动从玩家操作 提取成AI 生成111——2-3——4_4.json
    a、大于4分半钟的且最后30s都有操作行为
    b、根据品质数量生成ID
    c、剔除对方操作和整容，只保留己方操作和整容
    */
    /// </summary>
    public class UnitTestGenerateBehaviour : ISimulativeBehaviour
    {
        public Simulation Sim { set; get; }
        public bool IsOperateOk = false; //是否最后30s有操作行为
        public JInt ExpectLasthash; //测试模式下使用
        public UnitTestGenerateBehaviour()
        {
        }

        public void Quit()
        {
            IsOperateOk = false;
        }

        public void Start()
        {
        }

        public void Update()
        {
        }   
    }
}
