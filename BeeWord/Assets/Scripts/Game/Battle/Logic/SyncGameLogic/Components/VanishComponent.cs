using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

//隐身组件 - 隐身后实体完全消失，不能攻击、移动、被攻击、被碰撞，所有逻辑暂停
namespace BGame.Battle
{
    public class VanishComponent : ComponentBase
    {
        public JInt DelayTime;    // 延时生效时间（毫秒），0表示立即生效
        public JInt EndTime;      // 隐身结束的世界时间
        public VANISH_STATE State;

        public override void Clear()
        {
            IsExecutable = true;
            DelayTime = 0;
            EndTime = 0;
            State = VANISH_STATE.Waiting;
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
                    string log = string.Format("====VanishComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.State = (VANISH_STATE)buffer.ReadInt32();
            }
        }
        #endregion
    }
}
