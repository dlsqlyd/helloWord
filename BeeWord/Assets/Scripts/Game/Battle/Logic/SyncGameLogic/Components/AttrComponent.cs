using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;
using SP.Base;

namespace BGame.Battle
{
    public class AttrComponent : ComponentBase
    {  
        public MapList<AttributeType, Attribute> BaseAttrs => BaseMap;
        public MapList<AttributeType, Attribute> BuffAttrs => BuffMap;
        public MapList<AttributeType, Attribute> SkillsMapAttrs => SkillsMap;
        public MapList<AttributeType, Attribute> AttrAllDatas => AttrAllData;
        //基础属性
        private MapList<AttributeType, Attribute> BaseMap = new MapList<AttributeType, Attribute>();
        //增长属性(Buff附带的属性,注意这个属性是动态的，buff不存在对应的属性也没了)
        private MapList<AttributeType, Attribute> BuffMap = new MapList<AttributeType, Attribute>();  
        private MapList<AttributeType, Attribute> SkillsMap = new MapList<AttributeType, Attribute>();          //(精灵龙属性)开出来的技能属性
        private MapList<AttributeType,Attribute> AttrAllData = new MapList<AttributeType, Attribute>();         //合并计算其他模块的数据
        public bool IsAttrDirty;
        public override void Clear()
        {
            IsExecutable = true; 
            IsAttrDirty = true;
            BattleCache.PushAttriData(BaseMap);
            BattleCache.PushAttriData(BuffMap);
            BattleCache.PushAttriData(SkillsMap);
            BattleCache.PushAttriData(AttrAllData);
        }

        public void ClearBase()
        {
            BattleCache.PushAttriData(BaseMap);
        }
        
        
        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        { 
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)  
                .WriteMap<AttributeType, Attribute>(BaseMap,(key)=>{buffer.WriteInt32((int)key);},(value)=>{value.Serialize(buffer);})
                .WriteMap<AttributeType, Attribute>(BuffMap,(key)=>{buffer.WriteInt32((int)key);},(value)=>{value.Serialize(buffer);})
                .WriteMap<AttributeType, Attribute>(SkillsMap,(key)=>{buffer.WriteInt32((int)key);},(value)=>{value.Serialize(buffer);})
                .WriteMap<AttributeType, Attribute>(AttrAllData,(key)=>{buffer.WriteInt32((int)key);},(value)=>{value.Serialize(buffer);})
                .WriteBool(IsAttrDirty)
                .Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====AttrComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
                    BattleLog.Log(log);
                    logstr += log + "\n";
                }
                return bytesStr;
            }
        } 

        public override string ToHashString()
        {
            string str = "BaseAttrs:";
            foreach (var item in BaseAttrs.GetMap())
            {
                str += string.Format("{0}/{1}-", (int)item.Key, item.Value.GetValue());
            }

            str += ".  BuffAttrs:";
            foreach (var item in BuffAttrs.GetMap())
            {
                str += string.Format("{0}/{1}-", (int)item.Key, item.Value.GetValue());
            }

            str += ".  SkillsMapAttrs:";
            foreach (var item in SkillsMapAttrs.GetMap())
            {
                str += string.Format("{0}/{1}-", (int)item.Key, item.Value.GetValue());
            }
            str += ".  AttrAllDatas:";
            foreach (var item in AttrAllDatas.GetMap())
            {
                str += string.Format("{0}/{1}-", (int)item.Key, item.Value.GetValue());
            }

            return str;
        }
        
        public override void Deserialize(byte[] bytes)
        {
            using(ByteBuffer buffer = new ByteBuffer(bytes))
            {
                this.IsExecutable = buffer.ReadBool(); 
                this.BaseMap = buffer.ReadMap<AttributeType, Attribute>(()=> { return (AttributeType)buffer.ReadInt32();},
                ()=> {  return BattleCache.GetAttribute().Deserialize(buffer); });
                this.BuffMap = buffer.ReadMap<AttributeType, Attribute>(()=> { return (AttributeType)buffer.ReadInt32();},
                ()=> {  return BattleCache.GetAttribute().Deserialize(buffer); });
                this.SkillsMap = buffer.ReadMap<AttributeType, Attribute>(()=> { return (AttributeType)buffer.ReadInt32();},
                ()=> {  return BattleCache.GetAttribute().Deserialize(buffer); });
                this.AttrAllData = buffer.ReadMap<AttributeType, Attribute>(()=> { return (AttributeType)buffer.ReadInt32();},
                ()=> {  return BattleCache.GetAttribute().Deserialize(buffer); });
                this.IsAttrDirty = buffer.ReadBool();
            }
        }
        #endregion
    } 
}