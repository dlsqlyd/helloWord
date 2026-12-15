using System;

namespace BGame.Battle
{
    public class BattleStatComponent : ComponentBase
    {
        public JLong TotalDamageDealt;      //累计造成伤害
        public JLong TotalDamageReceived;   //累计受到伤害
        public JLong TotalHealAmount;       //累计回血量
        public JLong TotalShieldAbsorbed;   //累计护盾吸收
        public JInt KillCount;              //击杀数

        public override void Clear()
        {
            IsExecutable = true;
            TotalDamageDealt = 0;
            TotalDamageReceived = 0;
            TotalHealAmount = 0;
            TotalShieldAbsorbed = 0;
            KillCount = 0;
        }

        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using (ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteInt64(TotalDamageDealt)
                .WriteInt64(TotalDamageReceived)
                .WriteInt64(TotalHealAmount)
                .WriteInt64(TotalShieldAbsorbed)
                .WriteInt32(KillCount)
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====BattleStatComponent Serialize hash{0}", MD5Tool.GetHashMD5(bytesStr));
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
                this.TotalDamageDealt = buffer.ReadInt64();
                this.TotalDamageReceived = buffer.ReadInt64();
                this.TotalHealAmount = buffer.ReadInt64();
                this.TotalShieldAbsorbed = buffer.ReadInt64();
                this.KillCount = buffer.ReadInt32();
            }
        }
        #endregion
    }
}
