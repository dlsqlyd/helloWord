namespace BGame.Battle
{
    /// <summary>
    /// 普通连击的触发配置、单次攻击计数与复用目标。
    /// </summary>
    public class NormalStrikeComponent : ComponentBase
    {
        public JInt Probability; //普通连击触发概率（千分比）
        public JInt MaxCount; //单次普通攻击的最大追加次数
        public JInt Count; //当前连击已追加次数
        public JInt ShootTargetEntityId; //生成状态对应的目标id

        public override void Clear()
        {
            IsExecutable = true;
            Probability = 0;
            MaxCount = 0;
            Count = 0;
            ShootTargetEntityId = 0;
        }

        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using (ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteInt32(Probability)
                    .WriteInt32(MaxCount)
                    .WriteInt32(Count)
                    .WriteInt32(ShootTargetEntityId)
                    .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====NormalStrikeComponent Serialize hash{0}, {1}",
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
                Probability = buffer.ReadInt32();
                MaxCount = buffer.ReadInt32();
                Count = buffer.ReadInt32();
                ShootTargetEntityId = buffer.ReadInt32();
            }
        }
    }
}
