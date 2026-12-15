using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    public class RestComponent : ComponentBase
    {
        //坐标
        public int RestTime; 
        public int RestDelayTime; 
        public int RMoveTime;
        public int IdleSleepTime;    //idle_sleep动画切换时间
        public override void Clear()
        {
            IsExecutable = true; 
            RestTime = 0;
            RestDelayTime = 0;
        }
        #region 序列化内容
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteInt32(RestTime)
                    .WriteInt32(RestDelayTime)
                    .WriteInt32(RMoveTime)
                    .Getbuffer();
                    
                if (isLog)
                {
                    string log = string.Format("====MoveComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
                    BattleLog.Log(log);
                    logstr += log + "\n";
                }
                return bytesStr;
            }
        }

        public override void Deserialize(byte[] bytes)
        {
            using(ByteBuffer buffer = new ByteBuffer(bytes))
            {
                this.IsExecutable = buffer.ReadBool();
                this.RestTime = buffer.ReadInt32();
                this.RestDelayTime = buffer.ReadInt32();
                this.RMoveTime = buffer.ReadInt32();
            }
        }
        #endregion
    }
}