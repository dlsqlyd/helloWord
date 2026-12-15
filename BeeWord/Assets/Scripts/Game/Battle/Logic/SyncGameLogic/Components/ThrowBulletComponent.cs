using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    /// <summary>
    /// 投掷子弹：沿出生时快照的方向前进，并在达到最大距离或命中数量上限后停止
    /// </summary>
    public class ThrowBulletComponent : ComponentBase
    {
        public FP OriginPosX; //弹体出生点X
        public FP OriginPosY; //弹体出生点Y
        public FP MaxDistance; //最大投掷距离
        public bool DestroyAtMaxDistance; //达到最大投掷距离时是否销毁
        public JInt MaxHitCount; //最多穿过的不同单位数;0 表示无限
        public JInt HitCount; //当前已命中的不同单位数
        public bool IsStopped; //已达到最大距离或命中数量上限
        public List<int> CollEntityIds = new List<int>(); //生命周期内已命中的实体 ID
        public Dictionary<int, int> CollEntityMap = new Dictionary<int, int>(); //CollEntityIds 的运行时查重索引

        public override void Clear()
        {
            IsExecutable = true;
            OriginPosX = 0;
            OriginPosY = 0;
            MaxDistance = 0;
            DestroyAtMaxDistance = false;
            MaxHitCount = 0;
            HitCount = 0;
            IsStopped = false;
            CollEntityIds.Clear();
            CollEntityMap.Clear();
        }

        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using (ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteFloat(OriginPosX.AsFloat())
                    .WriteFloat(OriginPosY.AsFloat())
                    .WriteFloat(MaxDistance.AsFloat())
                    .WriteBool(DestroyAtMaxDistance)
                    .WriteInt32(MaxHitCount)
                    .WriteInt32(HitCount)
                    .WriteBool(IsStopped)
                    .WriteList<int>(CollEntityIds, id => buffer.WriteInt32(id))
                    .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====ThrowBulletComponent Serialize hash{0}, {1}",
                        MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                IsExecutable = buffer.ReadBool();
                OriginPosX = buffer.ReadFloat();
                OriginPosY = buffer.ReadFloat();
                MaxDistance = buffer.ReadFloat();
                DestroyAtMaxDistance = buffer.ReadBool();
                MaxHitCount = buffer.ReadInt32();
                HitCount = buffer.ReadInt32();
                IsStopped = buffer.ReadBool();
                CollEntityMap.Clear();
                CollEntityIds = buffer.ReadList<int>(() =>
                {
                    JInt id = buffer.ReadInt32();
                    CollEntityMap.Add(id, 1);
                    return id;
                });
            }
        }
    }
}
