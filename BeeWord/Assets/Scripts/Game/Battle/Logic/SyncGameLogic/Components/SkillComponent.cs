using System;
using System.Collections;
using System.Collections.Generic;
using Slot.Config;

namespace BGame.Battle
{
    public class SkillComponent : ComponentBase
    {
        public MapList<int,SkillData> MainSkills = new MapList<int, SkillData>();           //记录主动技能 cfgId (第一个技能必然是普攻)
        public MapList<int,SkillData> PassSkills = new MapList<int, SkillData>();           //记录被动技能 cfgId
        public MapList<int, int> SkillReplaceMap = new MapList<int, int>();                 //旧 SkillCfg.Id 到新 SkillCfg.Id 的映射
        public List<RepeatBuffData> RepeatBuffs = new List<RepeatBuffData>();
        public Dictionary<int, List<int>> SkillWeaponMap = new Dictionary<int,  List<int>>(); //skill表组id字段和SkillWeaponCfg id的映射
        public Dictionary<int, int> haveSkillIds = new Dictionary<int, int>(); 
        
        public JInt PublicCD;        //下次公共CD可以在什么时候用
        public bool AutoUse;        //是否自动使用技能
        public JInt NextUseSKill;    //自动使用技能下标
        public JLong NextAutoUseTime;
        public JInt SingSkillId;     //技能吟唱id
        public JInt SingCDTime;      //吟唱技能CD
        public JLong SingEndTime;     //技能吟唱结束时间
        public JInt RandomIdx;
        public float InitAtkSpeed;//初始化时候的攻击速度（用于动作加速表现）
        public float StiffnessTime; //僵直时间 僵直期间不能攻击
        
        public override void Clear()
        {
            IsExecutable = true;
            PublicCD = 0;
            BattleCache.PushSkillData(MainSkills);
            BattleCache.PushSkillData(PassSkills);
            SkillReplaceMap.Clear();
            RepeatBuffs.Clear();
            AutoUse = false;
            NextUseSKill = 0;
            NextAutoUseTime = 0;
            SingSkillId = 0;
            SingCDTime = 0;
            SingEndTime = 0;
            InitAtkSpeed = 0;
            SkillWeaponMap.Clear();
            haveSkillIds.Clear();
        }

        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            { 
                buffer.WriteBool(IsExecutable)
                .WriteMap<int,SkillData>(MainSkills, (key) => { buffer.WriteInt32(key);}, (value) => { value.Serialize(buffer);})
                .WriteMap<int,SkillData>(PassSkills, (key) => { buffer.WriteInt32(key);}, (value) => { value.Serialize(buffer);})
                .WriteMap<int,int>(SkillReplaceMap, (key) => { buffer.WriteInt32(key);}, (value) => { buffer.WriteInt32(value);})
                .WriteInt32(PublicCD)
                .WriteBool(AutoUse)
                .WriteInt32(NextUseSKill)
                .WriteInt64(NextAutoUseTime)
                .WriteInt32(SingSkillId)
                .WriteInt32(SingCDTime)
                .WriteInt64(SingEndTime);
                byte[] bytesStr = buffer.Getbuffer();
                if (isLog)
                {
                    string log = string.Format("====SkillComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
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
                this.MainSkills = buffer.ReadMap<int,SkillData>(()=>{ return buffer.ReadInt32();},()=>
                {   return BattleCache.GetSkillData().Deserialize(buffer); });
                this.PassSkills = buffer.ReadMap<int,SkillData>(()=>{ return buffer.ReadInt32();},()=>
                {   return BattleCache.GetSkillData().Deserialize(buffer); });
                this.SkillReplaceMap = buffer.ReadMap<int,int>(()=>{ return buffer.ReadInt32();},()=>{ return buffer.ReadInt32(); });
                this.PublicCD = buffer.ReadInt32();
                this.AutoUse = buffer.ReadBool();
                this.NextUseSKill = buffer.ReadInt32();
                this.NextAutoUseTime = buffer.ReadInt64();
                this.SingSkillId = buffer.ReadInt32();
                this.SingCDTime = buffer.ReadInt32();
                this.SingEndTime = buffer.ReadInt64();
            }
        }
        #endregion
    } 
}
