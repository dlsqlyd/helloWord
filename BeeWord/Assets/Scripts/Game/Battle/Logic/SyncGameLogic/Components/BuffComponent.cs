using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    public class BuffComponent : ComponentBase
    {
        //目前查询和遍历 都比较多  考虑是否还需要一个字典结构
        public MapList<int,List<BuffData>> BuffDatas = new MapList<int,List<BuffData>>();
        public List<TriggerData> TriggerDatas = new List<TriggerData>(); 
        public override void Clear()
        {
            IsExecutable = true;
            BattleCache.PushBuffData(BuffDatas);
            BattleCache.PushTriggerData(TriggerDatas);
        }

        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
           
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteMap<int,List<BuffData>>(BuffDatas,(key)=>{ buffer.WriteInt32(key); },
                (buffData)=>
                {
                    buffer.WriteList<BuffData>(buffData,(data) =>{ data.Serialize(buffer);  }); 
                })
                .WriteList<TriggerData>(TriggerDatas,(triggerData)=>
                {
                    buffer.WriteInt32(triggerData.BuffAutoId);
                    buffer.WriteInt32(triggerData.BuffCfgId); 
                    buffer.WriteInt32(triggerData.AttrId); 
                    buffer.WriteInt32((int)triggerData.AddType); 
                    // buffer.WriteInt64(triggerData.AttrValue); 
                    buffer.WriteInt32((int)triggerData.SpecialTag);
                    buffer.WriteBool(triggerData.IsModify);
                    // buffer.WriteInt64(triggerData.TempAttrValue); 
                }) 
                .Getbuffer();
                if (isLog)
                {
                    JInt hash = MD5Tool.GetHashMD5(bytesStr);
                    string log = string.Format("====buffcomponent Serialize hash{0}, {1}", hash, ToHashString());
                    BattleLog.Log(log);
                    log = string.Format("====buffcomponent Serialize hash{0}, BuffDatas.size {1}, trigger size {2}", hash, BuffDatas.Count, TriggerDatas.Count);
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
                this.BuffDatas = buffer.ReadMap<int,List<BuffData>>(()=> buffer.ReadInt32(),
                ()=>
                {
                    List<BuffData> buffDatas = buffer.ReadList<BuffData>(()=> { return BattleCache.GetBuffData().Deserialize(buffer);}); //new BuffData().Deserialize(buffer); }); 
                    return buffDatas;
                });
                this.TriggerDatas = buffer.ReadList<TriggerData>(()=>
                {
                    TriggerData triggerData = BattleCache.GetTriggerData();
                    triggerData.BuffAutoId = buffer.ReadInt32();
                    triggerData.BuffCfgId = buffer.ReadInt32();
                    triggerData.AttrId = buffer.ReadInt32();
                    triggerData.AddType = (AttributeCalcType)buffer.ReadInt32();
                    // triggerData.AttrValue = buffer.ReadInt64();
                    triggerData.SpecialTag = (BuffSpecialTag)buffer.ReadInt32();
                    triggerData.IsModify = buffer.ReadBool();
                    // triggerData.TempAttrValue = buffer.ReadInt64();
                    return triggerData;
                }); 
            }
        }
        #endregion
    } 
}