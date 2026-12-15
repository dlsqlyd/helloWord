using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;
using System.Linq;

namespace BGame.Battle
{
    public class AttackComponent : ComponentBase
    {         
        public FP AttackDis = -1; //警戒范围 以自身为中心的半径
        public FP AttackRange = 0;//可以攻击的范围
        public bool IsCanfire = false; //有怪物进入攻击范围触发
        public MapList<int, int> AtkCountMap = new MapList<int, int>(); //连续攻击记录（用于累伤逻辑）
        //public List<int> AtkCountKeys = new List<int>(); 
        public JInt AtkTargetId;
        public FP OffAtkDis = 0; //攻击范围偏移值（保证怪物不重叠）
        public JLong LastAttackTime; //攻击后站桩结束时间
        public Dictionary<int, int> BeAtkHistory = new Dictionary<int, int>(); //被攻击记录（用于判断是否被首次攻击）
        public override void Clear()
        {
            IsExecutable = true;
            AttackDis = -1;
            AttackRange = 0;
            IsCanfire = false;
            AtkCountMap.Clear();
            BeAtkHistory.Clear(); 
            AtkTargetId = 0;
            LastAttackTime = 0;
        }

        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
          
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteFloat(AttackDis.AsFloat())
                .WriteFloat(AttackRange.AsFloat())
                .WriteBool(IsCanfire)
                .WriteMap<int, int>(AtkCountMap,(key)=>{buffer.WriteInt32(key);},(value)=>{buffer.WriteInt32(value);}) 
                .WriteInt32(AtkTargetId)
                .WriteInt64(LastAttackTime)
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====AttackComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.AttackDis = buffer.ReadFloat();
                this.AttackRange = buffer.ReadFloat();
                this.IsCanfire = buffer.ReadBool();
                this.AtkCountMap = buffer.ReadMap(()=>{ return buffer.ReadInt32(); },()=>{ return buffer.ReadInt32(); }); 
                this.AtkTargetId = buffer.ReadInt32();
                this.LastAttackTime = buffer.ReadInt64();
            }
        }
        #endregion
    }
}