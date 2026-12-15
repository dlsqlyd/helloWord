namespace BGame.Battle
{
    public class CloneComponent : ComponentBase
    {
        //<装备的位置，装备ID>
        public int mainEntityID;
        public int logicId;
        public int skinId = -1;
        public float modeScale = 1;
        public override void Clear()
        {
            mainEntityID = 0;
            logicId = 0;
            skinId = -1;
            modeScale = 1;
        }
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteInt32(mainEntityID)
                    .WriteInt32(logicId)                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====LifeComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.mainEntityID = buffer.ReadInt32();
                this.logicId = buffer.ReadInt32();            }
        }
    }

    
}