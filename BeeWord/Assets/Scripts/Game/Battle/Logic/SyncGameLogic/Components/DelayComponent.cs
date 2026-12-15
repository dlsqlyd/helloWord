using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    //圆形
    public class DelayComponent : ComponentBase
    {
        public JInt DelayTime; //毫秒
        public DELAY_STATE DelayState = DELAY_STATE.Init;
        public override void Clear()
        {
            IsExecutable = true;
            DelayTime = 0;
            DelayState = DELAY_STATE.Init;
        }
        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteInt32(DelayTime) 
                .WriteInt32((int)DelayState) 
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====DelayComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.DelayTime = buffer.ReadInt32();
                this.DelayState = (DELAY_STATE)buffer.ReadInt32();
            }
        }
        #endregion
    }
}