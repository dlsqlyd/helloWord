using System.Collections.Generic;

namespace BGame.Battle
{
    public class PullComponent : ComponentBase
    {
        public JLong Time;       //击飞的冲击时间
        public List<int> TargetIds = new List<int>();    //目标ID
        public float PullSpeed = 0.5f * 5f; //钩中移动速度。
        public float PullPos = 2.5f;    //勾中目标与主角的距离
        public JInt SKillId;         //技能Id
        public JInt BuffId;          //击飞释放技能
        public List<int> IsUseBuff = new List<int>();//哪些敌人已经使用了技能
        public override void Clear()
        {
            Time = 0;
            TargetIds.Clear();
            PullSpeed = 0.5f;
            PullPos = 1.5f;
            SKillId = 0;
            BuffId = 0;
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
                    .WriteInt32(SKillId)
                    .WriteFloat(PullSpeed)
                    .WriteFloat(PullPos)
                    .WriteInt32(BuffId)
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
                this.Time = buffer.ReadInt32();
                this.TargetIds = buffer.ReadList<int>(()=>buffer.ReadInt32());
                this.SKillId = buffer.ReadInt32();
                this.PullSpeed = buffer.ReadInt32();
                this.PullPos = buffer.ReadFloat();
                this.BuffId = buffer.ReadInt32();
                this.IsUseBuff = buffer.ReadList<int>(()=>buffer.ReadInt32());
            }
        }
        #endregion
    }
}