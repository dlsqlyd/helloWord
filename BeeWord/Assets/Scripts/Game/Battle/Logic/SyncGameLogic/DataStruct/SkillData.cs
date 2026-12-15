
using System.Collections.Generic;
using DH.UIFramework.Proxy.Targets;
using Slot.Config;
using Slot.Game;

namespace BGame.Battle
{  
    //技能寻找目标的参数
    public struct SkillTargetParam 
    {
        public SelectTargetCampType campType;
        public SelectTargetType targetType;
        public JInt targetNumber;
        public JInt numberType;
        public JInt atkRange;
        public List<int> targetTypeParam;
        public SkillTargetParam(SkillEffectCfg cfg,int atkRange)
        {
            this.campType = (SelectTargetCampType)cfg.SkillObj;
            this.targetType = (SelectTargetType)cfg.TargetType;
            this.targetNumber = cfg.TargetNumber;
            this.numberType = cfg.NumberType;
            this.atkRange = atkRange;
            this.targetTypeParam = cfg.TargetTypeParam;
        }
        public SkillTargetParam(SkillTriggerCfg cfg,int atkRange)
        {
            this.campType = (SelectTargetCampType)cfg.Obj;
            this.targetType =(SelectTargetType)cfg.ObjParam;
            this.targetNumber = cfg.TargetNumber;
            this.numberType = 0;//按距离优先
            this.atkRange = atkRange;
            this.targetTypeParam = null;
        }
    }

    public struct MainSKillBuffCD
    {
        public JInt SkillId;
        public JInt SKillCD;
        public JInt SkillUseCD;
        public JInt Index;
        public JInt RemoveBuffId;
        public MainSKillBuffCD Deserialize(ByteBuffer buffer)
        {
            this.SkillId = buffer.ReadInt32();
            this.SKillCD = buffer.ReadInt32();
            this.SkillUseCD = buffer.ReadInt32();
            this.Index = buffer.ReadInt32();
            this.RemoveBuffId = buffer.ReadInt32();
            return this;
        }
        public void Serialize(ByteBuffer buffer)
        {
            buffer.WriteInt32(SkillId);  
            buffer.WriteInt32(SKillCD); 
            buffer.WriteInt32(SkillUseCD); 
            buffer.WriteInt32(Index);
            buffer.WriteInt32(RemoveBuffId);
        }
    } 

    /// <summary>
    /// 技能结构体
    /// 
    /// </summary>
    public class SkillData
    {
        public JInt SkillId;                         //技能唯一Id
        public JInt SkillGroupId;                    //技能分组id
        public JInt SkillCD;                         //配置技能CD  
        public JLong SkillUseCD;                     //技能使用的冷却CD 
        public bool IsAuto;                         //是否能自动释放
        public JInt UseIndex;                          //技能使用次数
        public bool IsNormal;                    //  是否普通攻击
        public JInt SoltIdx;                      //插槽排序 释放技能顺序
        public SkillData()
        {}
        
        public SkillData Init(int skillId,int skillCD,int skillUseCD,int skillGroupId, bool isNormal, int StarLv = 0)
        {
            this.SkillId = skillId;
            this.SkillCD = skillCD;
            this.SkillUseCD = skillUseCD;
            this.UseIndex = 0;
            this.SkillGroupId = skillGroupId;
            this.IsAuto = false;
            IsNormal = isNormal;
            return this;
        }

        public SkillData Deserialize(ByteBuffer buffer)
        {
            this.SkillId = buffer.ReadInt32();  
            this.SkillCD = buffer.ReadInt32();
            this.SkillUseCD = buffer.ReadInt64(); 
            
            this.UseIndex = buffer.ReadInt32();
            this.SkillGroupId = buffer.ReadInt32();
            this.IsAuto = buffer.ReadBool();
            return this;
        }
        public void Serialize(ByteBuffer buffer)
        {
            buffer.WriteInt32(SkillId);  
            buffer.WriteInt32(SkillCD);
            buffer.WriteInt64(SkillUseCD);
            buffer.WriteInt32(UseIndex);
            buffer.WriteInt32(SkillGroupId);
            buffer.WriteBool(IsAuto);
        }

        public void Clear()
        {
            this.SkillId = 0;//buffer.ReadInt32();  
            this.SkillCD = 0;//buffer.ReadInt32();
            this.SkillUseCD = 0;//buffer.ReadInt64(); 
            this.UseIndex = 0;//buffer.ReadInt32();
            this.SkillGroupId = 0;//buffer.ReadInt32();
            this.IsAuto = false;//buffer.ReadBool();
        }
    } 
}
