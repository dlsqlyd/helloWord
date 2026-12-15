using System.Collections.Generic;

namespace BGame.Battle
{
    public class SprintsComponent : ComponentBase
    { 
        public JLong Time;       //击飞的冲击时间
        public List<int> TargetIds = new List<int>();    //目标ID
        public float TargetDis = 1.5f; //我与目标的距离
        public JInt BuffId;          //击飞释放技能
        public JInt SKillId;         //技能Id
        public float RepelSpd = 6f;//击飞速度
        public List<int> IsUseBuff = new List<int>();//哪些敌人已经使用了技能
        public override void Clear()
        {
            Time = 0;
            TargetIds.Clear();
            TargetDis =  1.5f;
            BuffId = 0;
            SKillId = 0;
            RepelSpd = 6f;
            IsUseBuff.Clear();
        }

        #region 序列化内容
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteInt64(Time)
                    .WriteList(TargetIds,(key)=>buffer.WriteInt32(key))
                    .WriteFloat(TargetDis)
                    .WriteInt32(BuffId)
                    .WriteInt32(SKillId)
                    .WriteFloat(RepelSpd)
                    .WriteList(IsUseBuff,(key)=>buffer.WriteInt32(key))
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
                this.Time = buffer.ReadInt64();
                this.TargetIds = buffer.ReadList<int>(()=>buffer.ReadInt32());
                this.TargetDis = buffer.ReadFloat();
                this.BuffId = buffer.ReadInt32();
                this.SKillId = buffer.ReadInt32();
                this.RepelSpd = buffer.ReadFloat();
                this.IsUseBuff = buffer.ReadList<int>(()=>buffer.ReadInt32());
            }
        }
        #endregion
    }
}