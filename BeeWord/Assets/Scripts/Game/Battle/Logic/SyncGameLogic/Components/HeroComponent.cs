using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    //无任何逻辑 主要作用就是过滤英雄
    public class HeroComponent : ComponentBase
    {  
        public JInt RoleId;
        public JInt Quality; // 英雄品质
        public JInt Star; // 英雄星级
        public override void Clear()
        {
            IsExecutable = true; 
            RoleId = 0;
            Quality = 0;
            Star = 0;
        }
        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteInt32(RoleId)
                .WriteInt32(Quality)
                .WriteInt32(Star)
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====HeroComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.RoleId = buffer.ReadInt32();
                this.Quality = buffer.ReadInt32();
                this.Star = buffer.ReadInt32();
            }
        }
        #endregion
    }
}
