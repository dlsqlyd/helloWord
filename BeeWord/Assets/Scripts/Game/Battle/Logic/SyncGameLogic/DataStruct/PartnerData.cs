namespace BGame.Battle
{
    public class PartnerData
    {
        public int CfgId;
        public JInt Lv;
        public JInt Star;
        public JInt BuffLv;
        public PartnerState State;
        public JLong EndTime;        //召唤活着复活时间
        public CAMP_TYPE CampType;
        public int EntityId;
        public bool IsUserMonster = false;

        public void Serialize(ByteBuffer byteBuffer)
        {
            byteBuffer.WriteInt32(CfgId);
            byteBuffer.WriteInt32(Lv);
            byteBuffer.WriteInt32(Star);
            byteBuffer.WriteInt32(BuffLv);
            byteBuffer.WriteInt32((int)State);
            byteBuffer.WriteInt64(EndTime);
            byteBuffer.WriteInt32(EntityId);
        }

        public PartnerData Deserialize(ByteBuffer byteBuffer)
        {
            this.CfgId = byteBuffer.ReadInt32();
            this.Lv = byteBuffer.ReadInt32();
            this.Star = byteBuffer.ReadInt32();
            this.BuffLv = byteBuffer.ReadInt32();
            this.State = (PartnerState)byteBuffer.ReadInt32();
            this.EndTime = byteBuffer.ReadInt64();
            this.EntityId = byteBuffer.ReadInt32();
            return this;
        }
    }

    public enum PartnerState
    {
        Summon = 0, //召唤中
        Battle,     //战斗中
        Revive,     //复活时间
        Reset,      //重置随从  
    }
}