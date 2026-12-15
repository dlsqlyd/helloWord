using Qd.Proto;
using Slot.Config;
using System.Collections.Generic;

namespace Slot.Data
{
    public class GemDataEntity
    {
        public int Id { get; private set; }
        public GemType GType { get; private set; }
        public ItemCfg ItemConfig { get; private set; }
        public GemCfg GemConfig { get; private set; }
        public int CostNum { get; private set; }    // 当前等级升级本体消耗
        //public Consume ItemCost { get; private set; }    // 当前等级升级道具消耗
        public int Count { get; private set; }  // 等级为1的材料数量
        public int Level { get; private set; }  // 该类宝石升到的等级
        public int MaxLevel { get; private set; }
        public int Slot { get; private set; }   // 槽位1-3，-1为未装备
        public int AttrId1 { get; private set; }
        public int AttrValue1 { get; private set; }
        public int AttrId2 { get; private set; }
        public int AttrValue2 { get; private set; }

        public GemDataEntity(int id, int count, int level, int slot)
        {
            Id = id;
            Count = count;
            Level = level;
            Slot = slot;

            ItemConfig = ConfigCenter.ItemCfgColl.GetDataById(Id);
            GemConfig = ConfigCenter.GemCfgColl.GetDataById(Id);
            GType = (GemType)GemConfig.GemType;
            MaxLevel = GemConfig.Cost.Count + 1;

            UpdateAttr();
            UpdateCost();
        }

        public void SetCount(int count)
        {
            Count = count;
        }

        public void SetLevel(int level)
        {
            Level = level;
            UpdateAttr();
            UpdateCost();
        }

        public void SetSlot(int slot)
        {
            Slot = slot;
        }

        private void UpdateAttr()
        {
            if(GemConfig == null)
                return;

            AttrId1 = GemConfig.Attribute1;
            AttrId2 = GemConfig.Attribute2;
            AttrValue1 = GemConfig.Num1.Count <= Level ? GemConfig.Num1[GemConfig.Num1.Count - 1] : GemConfig.Num1[Level - 1];
            AttrValue2 = GemConfig.Num2.Count <= Level ? GemConfig.Num2[GemConfig.Num2.Count - 1] : GemConfig.Num2[Level - 1];
        }

        private void UpdateCost()
        {
            if (Level >= MaxLevel)
            {
                //ItemCost = GemConfig.CostCoin[GemConfig.CostCoin.Count - 1][0];
                CostNum = GemConfig.Cost[GemConfig.Cost.Count - 1];
                return;
            }
            //ItemCost = GemConfig.CostCoin.Count <= Level ? GemConfig.CostCoin[GemConfig.CostCoin.Count - 1][0] : GemConfig.CostCoin[Level - 1][0];
            CostNum = GemConfig.Cost.Count <= Level ? GemConfig.Cost[GemConfig.Cost.Count - 1] : GemConfig.Cost[Level - 1];
        }
    }

    // 宝石护符
    public class GemAmuletEntity
    { 
        public int Id { get; private set; }
        public GemType GemType { get; private set; }
        public GemAmuletCfg Cfg { get; private set; }

        public int Quality { get; private set; } // 品质
        public int Level { get; private set; } // 等级
        public int Stage { get; private set; } // 阶级
        public bool IsMaxLevel { get; private set; } // 是否最大等级
        public bool IsMaxStage { get; private set; } // 是否最大阶级
        public bool IsWear { get; private set; } // 是否穿戴 todo
        public bool IsUnLock { get; private set; } // 是否解锁


        public GemAmuletEntity(GemAmuletCfg cfg)
        {
            Cfg = cfg;
            Id = cfg.Id;
            GemType = (GemType)cfg.AmuletType;
        }


        public void SetData(GemAmulet data)
        {
            if (data == null)
            {
                Level = 0;
                Stage = 0;
                IsWear = false;
                IsUnLock = false;
            }
            else
            {
                Level = data.Lv;
                Stage = data.Stage;
                IsWear = data.IsWear;
                IsUnLock = true;
            }

            Quality = Cfg.Quality[Stage];
            IsMaxStage = Stage >= Cfg.TireUp.Count - 1;
            IsMaxLevel = Level >= Cfg.LvCost.Count;
        }

        public void ResetWear()
        {
            IsWear = false;
        }

        public bool CheckCanUnLock()
        {
            if (IsUnLock) return false;
            int totalLevel = DataCenter.GemData.GetTotalLevel(GemType);
            return totalLevel >= Cfg.UnlockCondi;
        }

        // 是否可升阶
        public bool IsCanStage()
        {
            if (IsMaxStage) return false;
            var idx = Cfg.TireUp.FindIndex(i => i == Level);
            return idx == Stage;
        }

        public int GetAttrvalue()
        {
            return GetAttrvalue(Level);
        }

        public int GetAttrvalue(int level)
        {
            return Cfg.Num1[level - 1];
        }

        public List<int> GetSkillIds(int stage)
        {
            var skills = Cfg.AmuletSkill;
            if(stage >= skills.Count) stage = skills.Count - 1;
            return skills[stage];
        }

        public List<int> GetSkillIds()
        {
            return GetSkillIds(Stage);
        }

        public int GetUpLevelCost()
        {
            var costs = Cfg.LvCost;
            int idx = Level - 1;
            if (idx >= costs.Count) idx = costs.Count - 1;
            return costs[idx];
        }

        public int GetTireUpCost()
        {
            return Cfg.TireCost[Stage];
        }
    }

}