using System.Collections.Generic;

namespace BGame.Battle
{
    public class ListenerData
    {
        public JInt BuffAutoId; //绑定添加的buff自增id （生命周期和buff一致）
        public JInt BuffId; //BUffId
        public JInt ListenCfgId; 
        public JLong LastTriggerTime;//上次生效时间
        public JInt TriggerEntityId; //触发者（针对最后一根稻草）
        public JInt RunCount; //执行次数 
        public List<int> TargetEntityIds = new List<int>();  // 触发后的效果 挂在了那些人身上
        public JInt AutoAdd;//累积数量
        public bool State;//是否激活 
        public void Serialize(ByteBuffer buffer)
        {
            buffer.WriteInt32(BuffAutoId);
            buffer.WriteInt32(BuffId);
            buffer.WriteInt32(ListenCfgId);
            buffer.WriteInt64(LastTriggerTime);
            buffer.WriteInt32(TriggerEntityId);
            buffer.WriteInt32(RunCount);
            buffer.WriteInt32(AutoAdd);
            buffer.WriteBool(State);
            buffer.WriteList<int>(TargetEntityIds,(id)=>
            {
                buffer.WriteInt32(id);
            });
        }

        public ListenerData Deserialize(ByteBuffer buffer)
        {
            this.BuffAutoId = buffer.ReadInt32();
            this.BuffId = buffer.ReadInt32();
            this.ListenCfgId = buffer.ReadInt32();
            this.LastTriggerTime = buffer.ReadInt64();
            this.TriggerEntityId = buffer.ReadInt32();
            this.RunCount = buffer.ReadInt32();
            this.AutoAdd = buffer.ReadInt32();
            this.State = buffer.ReadBool();
            this.TargetEntityIds = buffer.ReadList<int>(()=>
            {
                return buffer.ReadInt32();
            });
            return this;
        }

        public void Clear()
        {
            this.BuffAutoId = 0;//buffer.ReadInt32();
            this.BuffId = 0;//buffer.ReadInt32();
            this.ListenCfgId = 0;//buffer.ReadInt32();
            this.LastTriggerTime = 0;//buffer.ReadInt64();
            this.TriggerEntityId = 0;//buffer.ReadInt32();
            this.RunCount = 0;//buffer.ReadInt32();
            this.AutoAdd = 0;//buffer.ReadInt32();
            this.State = false;//buffer.ReadBool();
            this.TargetEntityIds.Clear();
        }
    }
}