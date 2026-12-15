using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    public class DeadComponent : ComponentBase
    {
        public JLong DeadTime;   //尸体回收倒计时 （死亡后 伤害计算可能还会用到， 所以不能立即移除 得保留数据 AttrComponent和 CampComponent）
        public JLong  BeginDeadTime; 
        public override void Clear()
        {
            IsExecutable = true;
            DeadTime = 0;
            BeginDeadTime = 0;
        }
        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteInt64(DeadTime)  
                .WriteInt64(BeginDeadTime)  
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====DeadComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.DeadTime = buffer.ReadInt64(); 
                this.BeginDeadTime = buffer.ReadInt64(); 
            }
        }
        #endregion
    }
}