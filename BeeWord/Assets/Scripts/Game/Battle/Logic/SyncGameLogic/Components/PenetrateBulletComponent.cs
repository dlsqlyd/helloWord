using System.Collections.Generic;

namespace BGame.Battle
{
    /// <summary>
    /// 穿透子弹首次命中前追踪首要目标，命中后沿当前方向开放路径碰撞
    /// </summary>
    public class PenetrateBulletComponent : ComponentBase
    {
        public JInt PrimaryTargetEntityId; //首要目标实体 ID

        public JInt MaxHitCount; //允许触发的总伤害次数

        public JInt HitCount; //当前已命中的不同单位数

        public bool IsPathMode; //首次命中或首要目标失效后沿当前方向飞行

        public List<int> CollEntityIds = new List<int>(); //生命周期内已命中的实体 ID

        public Dictionary<int, int> CollEntityMap = new Dictionary<int, int>(); //CollEntityIds 的运行时查重索引

        public override void Clear()
        {
            IsExecutable = true;
            PrimaryTargetEntityId = 0;
            MaxHitCount = 0;
            HitCount = 0;
            IsPathMode = false;
            CollEntityIds.Clear();
            CollEntityMap.Clear();
        }

        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using (ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteInt32(PrimaryTargetEntityId)
                    .WriteInt32(MaxHitCount)
                    .WriteInt32(HitCount)
                    .WriteBool(IsPathMode)
                    .WriteList<int>(CollEntityIds, id => buffer.WriteInt32(id))
                    .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====PenetrateBulletComponent Serialize hash{0}, {1}",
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
                PrimaryTargetEntityId = buffer.ReadInt32();
                MaxHitCount = buffer.ReadInt32();
                HitCount = buffer.ReadInt32();
                IsPathMode = buffer.ReadBool();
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
