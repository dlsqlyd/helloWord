using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    /// <summary>
    /// 普通连击后续子弹创建期间复用的出生位置与方向。
    /// </summary>
    public class NormalStrikeBulletComponent : ComponentBase
    {
        public TSVector2 Position;//子弹出生位置
        public TSVector2 Direction;//子弹发射方向
        public bool IsFollowup;//是否正在创建普通连击的后续子弹

        public override void Clear()
        {
            IsExecutable = true;
            Position = TSVector2.zero;
            Direction = TSVector2.zero;
            IsFollowup = false;
        }

        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using (ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteFloat(Position.x.AsFloat())
                    .WriteFloat(Position.y.AsFloat())
                    .WriteFloat(Direction.x.AsFloat())
                    .WriteFloat(Direction.y.AsFloat())
                    .WriteBool(IsFollowup)
                    .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====NormalStrikeBulletComponent Serialize hash{0}, {1}",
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
                Position = new TSVector2(buffer.ReadFloat(), buffer.ReadFloat());
                Direction = new TSVector2(buffer.ReadFloat(), buffer.ReadFloat());
                IsFollowup = buffer.ReadBool();
            }
        }
    }
}
