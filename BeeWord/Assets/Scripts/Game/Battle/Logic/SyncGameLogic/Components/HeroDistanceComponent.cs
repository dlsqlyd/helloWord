using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

/*
主角距离感知组件
每帧判断所在单位与主角的距离是否小于阈值，结果供其他系统/表现层读取
*/
namespace BGame.Battle
{
    public class HeroDistanceComponent : ComponentBase
    {
        public FP Threshold;      //判定阈值，小于该值视为接近主角
        public bool IsNearHero;   //本帧结果：距离是否小于阈值
        public bool IsFirst = true;    //是否是首次
        public override void Clear()
        {
            IsExecutable = true;
            Threshold = BattleConst.HERO_NEAR_DISTANCE;
            IsNearHero = false;
            IsFirst = true;
        }
    }
}
