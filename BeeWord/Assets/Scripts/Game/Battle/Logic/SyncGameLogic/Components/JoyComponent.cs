namespace BGame.Battle
{
    public class JoyComponent : ComponentBase
    { 
        public JInt JoyDirX;
        public override void Clear()
        {
            IsExecutable = true;
        }
        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteInt32(JoyDirX)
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
                this.JoyDirX = buffer.ReadInt32();
            }
        }
        #endregion
    }
}