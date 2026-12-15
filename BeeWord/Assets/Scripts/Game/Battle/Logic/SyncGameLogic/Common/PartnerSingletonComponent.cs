using System.Collections.Generic;

namespace BGame.Battle
{
    public class PartnerSingletonComponent : SingletonComponent
    {
        public MapList<int,PartnerData> AtkPartners = new MapList<int,PartnerData>();
        public MapList<int,PartnerData> DefPartners = new MapList<int,PartnerData>();
        public override void Clear()
        {
            AtkPartners.Clear();  
            DefPartners.Clear();  
        }

        #region 序列化内容
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteMap<int,PartnerData>(AtkPartners,(key)=>{ buffer.WriteInt32(key); },(data)=>{ data.Serialize(buffer); }) 
                    .WriteMap<int,PartnerData>(DefPartners,(key)=>{ buffer.WriteInt32(key); },(data)=>{ data.Serialize(buffer); }) 
                    .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====AutoIdSingletonComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.AtkPartners = buffer.ReadMap<int,PartnerData>(()=>{return buffer.ReadInt32();},()=>{ return new PartnerData().Deserialize(buffer); });
                this.DefPartners = buffer.ReadMap<int,PartnerData>(()=>{return buffer.ReadInt32();},()=>{ return new PartnerData().Deserialize(buffer); });
            }
        }
        #endregion
    }
}