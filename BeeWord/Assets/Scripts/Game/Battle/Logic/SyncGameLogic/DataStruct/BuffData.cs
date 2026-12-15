using System.Collections.Generic;

namespace BGame.Battle
{
    public struct RepeatBuffData //非均匀多端buf伤害
    {
         public JInt AtkEntityId;
        public JInt SkillId;
        public JInt SkillEffId;
        public JLong RunTime;
        public bool IsHaveRun;
        public JInt BufIndex;

        public RepeatBuffData(int atkEntityId, JInt skillId, JInt skillEffId, JInt index, JLong runTime)
        {
            this.AtkEntityId = atkEntityId;
            this.SkillId = skillId;
            this.SkillEffId = skillEffId;
            this.BufIndex = index;
            this.RunTime = runTime;
            this.IsHaveRun = false;
        }
    }

    public class BuffData
    {
        public JInt BuffAutoId;      //自增id 
        public JInt BuffCfgId; 
        public BUFF_STATE BuffState;
        public JLong BeginBufTime;   //开始生效时间 （延时效果） 
        public JLong EndBufTime;     //结束时间
        public bool IsAlways;       //不被移除
        public JLong LastUseBufTime; //上次生效时间
        public List<int> TargetEntityIds; //目标
        public JInt UseEntityId;     //释放者
        public JInt UseListenerId;   //触发器id  只有通过触发器触发的才有
        public JInt TriggerNum;      //否触发过次数 
        public JInt SkillId;         //buff触发的技能id（唯一id）
        public JInt StatusNum;       //buff层数
        public JInt Weight;          //buff权重
        public JInt TrapEntityId;       //陷阱EntityId，某些组件需要陷阱作为参数
        public JInt DamagePerMille = 1000; //伤害倍率，千分比；普通 Buff 默认为 1000
        public void Serialize(ByteBuffer buffer)
        {
            buffer.WriteInt32(BuffAutoId); 
            buffer.WriteInt32(BuffCfgId);
            buffer.WriteInt32((int)BuffState);
            buffer.WriteInt64(BeginBufTime); 
            buffer.WriteInt64(EndBufTime);
            buffer.WriteBool(IsAlways);
            buffer.WriteInt64(LastUseBufTime);
            buffer.WriteList<int>(TargetEntityIds,(ids)=>{ buffer.WriteInt32(ids);});
            buffer.WriteInt32(UseEntityId);
            buffer.WriteInt32(UseListenerId);
            buffer.WriteInt32(TriggerNum);
            buffer.WriteInt32(SkillId);
            buffer.WriteInt32(StatusNum);
            buffer.WriteInt32(Weight);
            buffer.WriteInt32(TrapEntityId);
            buffer.WriteInt32(DamagePerMille);
        }

        public BuffData Deserialize(ByteBuffer buffer)
        {
            this.BuffAutoId = buffer.ReadInt32();
            this.BuffCfgId = buffer.ReadInt32();
            this.BuffState = (BUFF_STATE)buffer.ReadInt32();
            this.BeginBufTime = buffer.ReadInt64(); 
            this.EndBufTime = buffer.ReadInt64();
            this.IsAlways = buffer.ReadBool();
            this.LastUseBufTime = buffer.ReadInt64();
            this.TargetEntityIds = buffer.ReadList<int>(()=>{ return buffer.ReadInt32();});
            this.UseEntityId = buffer.ReadInt32();
            this.UseListenerId = buffer.ReadInt32();
            this.TriggerNum = buffer.ReadInt32();
            this.SkillId = buffer.ReadInt32();
            this.StatusNum = buffer.ReadInt32();
            this.Weight = buffer.ReadInt32();
            this.TrapEntityId = buffer.ReadInt32();
            this.DamagePerMille = buffer.ReadInt32();
            return this;
        }

        public void Clear()
        {
            this.BuffAutoId = 0;//buffer.ReadInt32();
            this.BuffCfgId = 0;//buffer.ReadInt32();
            this.BuffState = BUFF_STATE.Init;//(BUFF_STATE)buffer.ReadInt32();
            this.BeginBufTime = 0;//buffer.ReadInt64(); 
            this.EndBufTime = 0;//buffer.ReadInt64();
            this.IsAlways = false;//buffer.ReadBool();
            this.LastUseBufTime = 0;//buffer.ReadInt64();
            this.TargetEntityIds = null;//buffer.ReadList<int>(()=>{ return buffer.ReadInt32();});
            this.UseEntityId = 0;//buffer.ReadInt32();
            this.UseListenerId = 0;//buffer.ReadInt32();
            this.TriggerNum = 0;//buffer.ReadInt32();
            this.SkillId = 0;//buffer.ReadInt32(); 
            this.StatusNum = 0;
            this.Weight = 0;
            this.TrapEntityId = 0;
            this.DamagePerMille = 1000;
        }
    }

    public struct BuffIconData
    {
        public JInt EntityId;
        public JInt CfgId;
        public JLong EndTime;
        public JLong StartTime;
        public JInt AddNum;  //添加次数
    } 
}
