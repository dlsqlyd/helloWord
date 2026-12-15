using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

//无敌组件
namespace BGame.Battle
{
    public class InvincibleComponent : ComponentBase
    {
        public JInt DelayTime;    // 延时生效时间（毫秒），0表示立即生效
        public JInt EndTime;    // 组件添加时的世界时间
        public INVINCIBLE_STATE State; // 状态：Waiting / Active / Expired

        public override void Clear()
        {
            IsExecutable = true;
            DelayTime = 0;
            EndTime = 0;
            State = INVINCIBLE_STATE.Waiting;
        }

        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using (ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteInt32(DelayTime)
                    .WriteInt32(EndTime)
                    .WriteInt32((int)State)
                    .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====InvincibleComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
                    BattleLog.Log(log);
                    logstr += log + "\n";
                }
                return bytesStr;
            }
        }

        public override void Deserialize(byte[] bytes)
        {
            using (ByteBuffer buffer = new ByteBuffer(bytes))
            {
                this.IsExecutable = buffer.ReadBool();
                this.DelayTime = buffer.ReadInt32();
                this.EndTime = buffer.ReadInt32();
                this.State = (INVINCIBLE_STATE)buffer.ReadInt32();
            }
        }
        #endregion
    }
}
