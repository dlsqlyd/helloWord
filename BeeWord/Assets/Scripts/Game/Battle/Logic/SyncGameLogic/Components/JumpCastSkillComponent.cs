using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    public enum JumpCastSkillState
    {
        None = 0,              // 无位移
        MovingToTarget = 1,    // 前往技能落点
        WaitingAtTarget = 2,   // 已释放技能，等待回程
        MovingBack = 3,        // 返回施法起点
        MovingToWaypoint = 4,  // 前往中间格
        WaitingAtWaypoint = 5, // 中间格停留
    }

    public class JumpCastSkillComponent : ComponentBase
    {
        public JInt SkillId; // 施法技能
        public JumpCastSkillState State; // 当前位移阶段
        public TSVector2 Origin; // 施法起点
        public TSVector2 Waypoint; // 下砸起点
        public TSVector2 Target; // 施法时确定的落点
        public List<List<int>> MoveParam; // 技能表参数，空表示按移速往返
        public long StartTime; // 起步时刻
        public JLong EffectEndTime; // 按移速往返时的效果结束时刻

        public override void Clear()
        {
            IsExecutable = true;
            SkillId = 0;
            State = JumpCastSkillState.None;
            Origin = Waypoint = Target = default;
            MoveParam = null;
            StartTime = 0;
            EffectEndTime = 0;
        }

        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using (ByteBuffer buffer = new ByteBuffer())
            {
                bool usesMoveParam = MoveParam != null;
                buffer.WriteBool(IsExecutable).WriteInt32(SkillId);                
                buffer.WriteByte((byte)State).WriteBool(usesMoveParam).WriteUInt16(0);
                if (usesMoveParam)
                {
                    buffer.WriteInt64(Origin.x.RawValue).WriteInt64(Origin.y.RawValue)
                        .WriteInt64(Target.x.RawValue).WriteInt64(Target.y.RawValue)
                        .WriteInt64(Waypoint.x.RawValue).WriteInt64(Waypoint.y.RawValue)
                        .WriteInt64(StartTime);
                }
                else
                {
                    buffer.WriteFloat(Origin.x.AsFloat()).WriteFloat(Origin.y.AsFloat())
                        .WriteFloat(Target.x.AsFloat()).WriteFloat(Target.y.AsFloat())
                        .WriteInt64(EffectEndTime);
                }
                byte[] bytes = buffer.Getbuffer();
                if (isLog)
                {
                    string log = $"====JumpCastSkillComponent Serialize hash{MD5Tool.GetHashMD5(bytes)}, {ToHashString()}";
                    BattleLog.Log(log);
                    logstr += log + "\n";
                }
                return bytes;
            }
        }

        public override void Deserialize(byte[] bytes)
        {
            using (ByteBuffer buffer = new ByteBuffer(bytes))
            {
                IsExecutable = buffer.ReadBool();
                SkillId = buffer.ReadInt32();
                byte state = buffer.ReadByte();
                bool usesMoveParam = buffer.ReadBool();
                buffer.ReadUInt16();
                State = (JumpCastSkillState)state;                
                if (!usesMoveParam && (state == 4 || state == 5))
                {
                    State = state == 4 ? JumpCastSkillState.MovingToTarget : JumpCastSkillState.WaitingAtTarget;
                    usesMoveParam = true;
                }

                if (usesMoveParam)
                {
                    Origin = new TSVector2(FP.FromRaw(buffer.ReadInt64()), FP.FromRaw(buffer.ReadInt64()));
                    Target = new TSVector2(FP.FromRaw(buffer.ReadInt64()), FP.FromRaw(buffer.ReadInt64()));
                    Waypoint = new TSVector2(FP.FromRaw(buffer.ReadInt64()), FP.FromRaw(buffer.ReadInt64()));
                    StartTime = buffer.ReadInt64();
                    MoveParam = BattleCfgManager.SkillColl.GetDataById(SkillId).MoveParam;
                }
                else
                {
                    Origin = new TSVector2(buffer.ReadFloat(), buffer.ReadFloat());
                    Target = new TSVector2(buffer.ReadFloat(), buffer.ReadFloat());
                    EffectEndTime = buffer.ReadInt64();
                    MoveParam = null;
                }
            }
        }
    }
}
