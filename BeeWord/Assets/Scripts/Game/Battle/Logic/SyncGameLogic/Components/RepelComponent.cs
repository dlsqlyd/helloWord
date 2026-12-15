using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

//击退系统
namespace BGame.Battle
{
    public class RepelComponent : ComponentBase
    { 
        //击退位移持续时间
        public JLong RepelEndTime;  
        public JInt SkillId;
        public JInt RepelSpd = 1; //击退加速度
        public FP RepelDirX;
        public FP RepelDirY;
        public override void Clear()
        {
            IsExecutable = true; 
            RepelEndTime = 0; 
            SkillId = 0;
            RepelSpd = 1;
            RepelDirX = 0;
            RepelDirY = 0;
        }

        #region 序列化内容
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteInt64(RepelEndTime) 
                    .WriteInt32(SkillId)
                    .WriteInt32(RepelSpd)
                    .WriteFloat(RepelDirX.AsFloat())
                    .WriteFloat(RepelDirY.AsFloat())
                    .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====RepelComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.RepelEndTime = buffer.ReadInt64(); 
                this.SkillId = buffer.ReadInt32();
                this.RepelSpd = buffer.ReadInt32();
                this.RepelDirX = buffer.ReadFloat();
                this.RepelDirY = buffer.ReadFloat();
            }
        }
        #endregion
    }
}