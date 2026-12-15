using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    public class AutoWalkComponent : ComponentBase
    {
        //当前追踪的目标ID
        public JInt TargetId;
        public bool IsAutoWalk;

        public override void Clear()
        {
            IsExecutable = true;
            TargetId = 0;
            IsAutoWalk = true;
        }
        #region 序列化内容
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteInt32(TargetId)
                    .Getbuffer();

                if (isLog)
                {
                    string log = string.Format("====AutoWalkComponent Serialize hash{0}", MD5Tool.GetHashMD5(bytesStr));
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
                this.TargetId = buffer.ReadInt32();
            }
        }
        #endregion
    }
}
