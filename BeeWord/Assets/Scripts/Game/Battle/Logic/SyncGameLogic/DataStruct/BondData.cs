namespace BGame.Battle
{
    public class BondData
    {
        public JInt SkillId;          //关联的skill配置id（Skill表Id）
        public JInt AccumulateCount; //累计值
        // public JInt Level; //等级

        public BondData()
        {
        }

        public BondData(int skillId)
        {
            this.SkillId = skillId;
        }

        public void Serialize(ByteBuffer buffer)
        {
            buffer.WriteInt32(SkillId);
            buffer.WriteInt32(AccumulateCount);
            // buffer.WriteInt32(Level);
        }

        public BondData Deserialize(ByteBuffer buffer)
        {
            this.SkillId = buffer.ReadInt32();
            this.AccumulateCount = buffer.ReadInt32();
            // this.Level = buffer.ReadInt32();
            return this;
        }

        public void Clear()
        {
            this.SkillId = 0;
            this.AccumulateCount = 0;
            // this.Level = 0;
        }
    }
}
