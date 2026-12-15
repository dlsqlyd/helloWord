using System.Collections.Generic;
using System.Linq;
using Slot.Config;
using UnityEngine;

namespace Slot.Data
{
    public class SkillEntity
    {
        public int SkillGrowId{get;private set;}   //skillGrow表唯一id
        public int SkillLv{get;private set;} = 0;       //现在使用的Lv （没有激活是0， 激活就是1）
        public int Num {get;private set;} //当前拥有的技能碎片
        public SkillGrowCfg skillGrowCfg {get;private set;}
        public string SkillName;
        private Dictionary<int,GlyphsEntity> GlyphsEntitys{get;set;}   //图腾 图特技能group + 图腾
        public bool IsUnlock()
        {
            return SkillLv >= 1;
        }

        public int GetSkillLv()
        {
            return SkillLv < 1 ? 1 : SkillLv;
        }

        public int GetStarLv()
        {
            int starLv = 1;
            int count = skillGrowCfg.SkillUnlock.Count;
            for (int j = 0; j < count; j++)
            {
                if (SkillLv >= skillGrowCfg.SkillUnlock[j])
                {
                    starLv = j + 1;
                }
            }
            starLv = starLv > count-1 ? count-1 : starLv;
            return starLv;
        }

        public SkillEntity(int groupId, int lv, int num)
        {
            this.SkillGrowId = groupId;
            this.SkillLv = lv;
            this.Num = num;
            skillGrowCfg = ConfigCenter.SkillGrowCfgColl.GetDataById(SkillGrowId);
            int skillId = skillGrowCfg.Skill1;
            
            int starLv = 1;
            int count = skillGrowCfg.SkillUnlock.Count;
            for (int j = 0; j < count; j++)
            {
                if (SkillLv >= skillGrowCfg.SkillUnlock[j])
                {
                    starLv = j + 1;
                }
            }

            starLv = starLv > count-1 ? count-1 : starLv;
            SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillId, starLv);
            if (skillCfg == null)
            {
                Debug.LogError("===SkillLanguageCfg is null : skillId = " + skillId + " / starLv = " + starLv);
            }
            SkillLanguageCfg cfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
            SkillName = cfg.SkillName;
        }
        
        public void UpdateData(int lv, int num)
        {
            this.SkillLv = lv;
            this.Num = num;
        }

        public void SetSkillGrowId(int id)
        {
            SkillGrowId = id;
        }
        
        public void SetSkillLv(int lv)
        {
            SkillLv = lv;
        }

        public void AddNum(int num)
        {
            if (SkillLv == 0 && Num == 0 && num >= 1) //激活需要扣除
            {
                SkillLv++;
                Num--;
            }
            Num += num;
        }
        
        public bool IsCanUpgrade()
        {
            int need = GetUpgradeCost();
            if (Num >= need)
                return true;
            return false;
        }
        
        public int GetUpgradeCost()
        {
            if (IsMaxLevel())
                return skillGrowCfg.AttributeLvCost[skillGrowCfg.AttributeLvCost.Count - 1];
            int need = skillGrowCfg.AttributeLvCost[SkillLv];
            return need;
        }

        public bool IsMaxLevel()
        {
            return SkillLv >= skillGrowCfg.AttributeLvCost.Count;
        }

    }
}