namespace BGame.Battle
{
    /// <summary>
    /// 仅挂在可触发分裂的初始子弹上；分裂生成的子弹不再挂载此组件。
    /// </summary>
    public class SplitBulletComponent : ComponentBase
    {
        public JInt BulletCount;//生成的分裂子弹子弹数量
        public JInt PenetrationCount;//穿透次数
        public JInt DamagePerMille;//伤害千分比
        public JInt ScalePerMille;//缩放千分比
        public bool HasSplit;//是否已分裂

        public override void Clear()
        {
            IsExecutable = true;
            BulletCount = 0;
            PenetrationCount = 0;
            DamagePerMille = 0;
            ScalePerMille = 0;
            HasSplit = false;
        }

        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using (ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteInt32(BulletCount)
                    .WriteInt32(PenetrationCount)
                    .WriteInt32(DamagePerMille)
                    .WriteInt32(ScalePerMille)
                    .WriteBool(HasSplit)
                    .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====SplitBulletComponent Serialize hash{0}, {1}",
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
                BulletCount = buffer.ReadInt32();
                PenetrationCount = buffer.ReadInt32();
                DamagePerMille = buffer.ReadInt32();
                ScalePerMille = buffer.ReadInt32();
                HasSplit = buffer.ReadBool();
            }
        }
    }
}
