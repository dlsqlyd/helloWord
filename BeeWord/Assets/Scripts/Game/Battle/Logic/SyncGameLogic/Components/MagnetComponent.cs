using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;


/*
磁吸组件
把周围的单位向自己的中心吸引
*/
namespace BGame.Battle
{
    public class MagnetComponent : ComponentBase
    {
        public FP MagnetRadius; //磁吸半径
        public FP MagnetForce; //磁吸力量
        public long MagnetTime; //持续时长
        public MAGENT_TYPE MagnetType;
        public override void Clear()
        {
            IsExecutable = true;
            MagnetRadius = 0;
            MagnetForce = 0;
            MagnetTime = 0;
            MagnetType = MAGENT_TYPE.AllCircle;
        }
    } 
}