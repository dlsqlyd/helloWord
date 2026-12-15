using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;
using Slot.Config;

namespace BGame.Battle
{
    public class TrapComponent : ComponentBase
    {
        public JInt UseEntityId;//陷阱释放者
        public JLong LastUseTrapTime;//上次触发时间
        public List<int> HistoryEntityIds = new List<int>(); //上次检测时 触发的单位id
        public Dictionary<int, int> HistoryEntityMap = new Dictionary<int, int>();
        public JInt FollowEntityId = -1;//跟踪类陷阱
        public TRAP_STATE TrapState = TRAP_STATE.Init;//
        public SkillTrapCfg SkillTrapCfg = null;
        public int CreateSkillId = 0;

        public override void Clear()
        {
            IsExecutable = true; 
            UseEntityId = 0;
            LastUseTrapTime = 0;
            HistoryEntityIds.Clear();
            HistoryEntityMap.Clear();
            TrapState = TRAP_STATE.Init;
            FollowEntityId = -1;
        }

        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteInt32(UseEntityId)
                .WriteInt64(LastUseTrapTime)
                .WriteInt32(FollowEntityId)
                .WriteList<int>(HistoryEntityIds, (id)=>
                {
                    buffer.WriteInt32(id); 
                }) 
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====TrapComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.UseEntityId = buffer.ReadInt32();
                this.LastUseTrapTime = buffer.ReadInt64(); 
                this.FollowEntityId = buffer.ReadInt32();
                this.HistoryEntityIds = buffer.ReadList<int>(()=>
                {
                    JInt id = buffer.ReadInt32();
                    HistoryEntityMap.Add(id, 1);
                    return id;
                }); 
            } 
        }
        #endregion
    } 
}