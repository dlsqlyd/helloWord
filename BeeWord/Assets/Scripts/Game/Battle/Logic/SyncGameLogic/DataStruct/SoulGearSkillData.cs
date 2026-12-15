using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Slot.Config;

namespace BGame.Battle
{
    //魂装技能
    public class SoulGearSkillData
    {
        public JInt BindSkillGroupId;    //绑定的技能GroupId
        public int []ChangeBuffId;        //修改的buffId
        public int []BuffHurtEffect;      //修改的buff伤害系数
        public int []BuffRecoverHPEffect; //修改buff回血系数
        public int []BuffShieldVal;       //修改护盾强度
        public int []AddSkillEffect;    //额外增加的技能效果
        public int []BuffDuration;      //buff持续时间修改
        public JInt BuffLayer;         //buff层数修改
        public JInt BuffWeight;          //buff概率修改
        public JInt SkillEnergy;         //修改技能消耗能量
        public JInt SkillCD;             //修改技能CD
        private SoulGearSkillCfg cfg; 
        public SoulGearSkillData(SoulGearSkillCfg cfg) 
        {
            this.cfg = cfg; 
            BindSkillGroupId = cfg.SkillId;
            ChangeBuffId = cfg.BuffId != null ? cfg.BuffId.ToArray() : null;
            BuffHurtEffect = cfg.BuffHarm != null ? cfg.BuffHarm.ToArray() : null;
            BuffRecoverHPEffect = cfg.BuffRegeneration != null ? cfg.BuffRegeneration.ToArray() : null;
            BuffShieldVal = cfg.BuffShield != null ? cfg.BuffShield.ToArray() : null;
            AddSkillEffect = cfg.EffectId != null ? cfg.EffectId.ToArray() : null;
            BuffDuration = cfg.BuffDuration != null ? cfg.BuffDuration.ToArray() : null;
            BuffLayer = cfg.BuffNum;
            BuffWeight = cfg.BuffWeight;
            SkillEnergy = cfg.SkillEnergy;
            SkillCD  = cfg.SkillCd;
        } 

        //判断是否对这个buff生效
        public bool IsHaveBuff(int buffId)
        {
            if (ChangeBuffId == null)
                return true;
            return ChangeBuffId.Contains(buffId);
        }
    }
}
