using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    public class MoveBoundComponent : ComponentBase
    {
        //x轴最小边界
        public FP MinX = -2.8;
        //x轴最大边界
        public FP MaxX = 2.8;

        public override void Clear()
        {
            IsExecutable = true;
            MinX = -13;
            MaxX = 13;
        }
        #region 序列化内容
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteFloat(MinX.AsFloat())
                    .WriteFloat(MaxX.AsFloat())
                    .Getbuffer();

                if (isLog)
                {
                    string log = string.Format("====MoveBoundComponent Serialize hash{0}", MD5Tool.GetHashMD5(bytesStr));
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
                this.MinX = buffer.ReadFloat();
                this.MaxX = buffer.ReadFloat();
            }
        }
        #endregion
    }
}
