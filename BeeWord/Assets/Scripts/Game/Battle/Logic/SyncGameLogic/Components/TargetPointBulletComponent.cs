using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    /// <summary>
    /// 目标点子弹（类型9）在目标死亡或消失后仍飞向目标最后一次可见位置，并在该点触发载荷
    /// </summary>
    public class TargetPointBulletComponent : ComponentBase
    {
        public FP TargetPosX; //目标最后一次可见位置X 目标消失后作为飞行终点

        public FP TargetPosY; //目标最后一次可见位置Y 目标消失后作为飞行终点

        public bool IsAtTargetPos; //是否已抵达目标点

        public override void Clear()
        {
            IsExecutable = true;
            TargetPosX = 0;
            TargetPosY = 0;
            IsAtTargetPos = false;
        }

        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using (ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                    .WriteFloat(TargetPosX.AsFloat())
                    .WriteFloat(TargetPosY.AsFloat())
                    .WriteBool(IsAtTargetPos)
                    .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====TargetPointBulletComponent Serialize hash{0}, {1}",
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
                TargetPosX = buffer.ReadFloat();
                TargetPosY = buffer.ReadFloat();
                IsAtTargetPos = buffer.ReadBool();
            }
        }
    }
}
