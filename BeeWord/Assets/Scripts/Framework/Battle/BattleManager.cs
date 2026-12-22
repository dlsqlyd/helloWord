using System;
using SP.Base;
// using Qd.Proto;
// using Google.Protobuf;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace SP.Framework
{
    //public class BattleManager : IManager, IUpdateable, ICleanable
    //{ 
    //    // public long LogicFrame { get; private set; }//当前执行了多少帧
    //    // private float frameLength = 0.01666f;          // 每帧长度 
    //    // private float totalLogicTime = 0;           // 累计逻辑帧运行的时间
    //    // private float nextLogicTime = 0;            // 下一个逻辑帧的时间 
    //    // public ApplicationVoidCallback s_OnApplicationUpdate;
    //    //战斗请求数组
    //    public List<BattleReq> Reqs { get; private set;} = new List<BattleReq>();
    //    public void Init(Action<RspBattleMsg, IMessage> onReveiveMsg)
    //    { 
    //    }

    //    public void ClearReqs()
    //    {
    //        if(Reqs != null)
    //            Reqs.Clear();
    //    } 

    //    // //战斗主循环
    //    public async UniTask Update()
    //    {
    //        // float deltaTime = UnityEngine.Time.deltaTime;
    //        // totalLogicTime = totalLogicTime + deltaTime;
    //        // while (totalLogicTime > nextLogicTime)
    //        // {
    //        //     // 逻辑帧更新
    //        //     LogicFrame++;
    //        //     nextLogicTime += frameLength;
    //        //     if (s_OnApplicationUpdate != null)
    //        //     {
    //        //         s_OnApplicationUpdate(frameLength);
    //        //     }
    //        // }
    //    } 

    //    /// <summary>
    //    /// 战斗结束之后的Clear
    //    /// </summary>
    //    public void Clear()
    //    {
    //        ClearReqs();
    //        Reqs = null;
    //    }
    //}
    //public delegate void ApplicationVoidCallback(float interval);
}