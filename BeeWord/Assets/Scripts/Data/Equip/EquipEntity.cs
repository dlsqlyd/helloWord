using System.Collections.Generic;
using Qd.Proto;
using Slot.Config;

namespace Slot.Data
{
    /// <summary>
    /// 英雄装备实例
    /// </summary>
    public class EquipEntity
    {
        private Dictionary<int, long> _baseAttrs; // 按需缓存的基础属性

        public long PkId { get; } // 装备实例 ID

        public int CfgId { get; private set; } // 当前品阶的配置 ID

        public int StageLevel { get; private set; } // 强化等级

        public EquipCfg EquipCfg { get; private set; } // 装备配置，可能为空

        public string Icon => EquipCfg?.Icon; // 装备图标名

        public int Part => EquipCfg?.Type ?? 0; // 部位编号

        public int Quality => DataUtils.GetHeroEquipColor(EquipCfg); // 品质底框颜色

        public int QualityRank => (EquipCfg?.Qlt ?? 0) % 10; // 同品质下的品阶

        public int MergeMaterialCount => EquipCfg != null && EquipCfg.Break != 0 ? EquipCfg.BreakQitCost : 0; // 升品所需材料件数

        public int Job => EquipCfg?.Class ?? 0; // 推荐职业编号

        public bool IsMaxLevel => EquipCfg != null && StageLevel >= EquipCfg.BaseAttHeroValue.Count; // 是否已满级

        /// <summary>
        /// 预览一级装备
        /// </summary>
        public EquipEntity(int cfgId) : this(cfgId, 1) { }

        /// <summary>
        /// 预览指定强化等级的装备
        /// </summary>
        public EquipEntity(int cfgId, int level)
        {
            SetHeroEquipInfo(cfgId, System.Math.Max(1, level));
        }

        /// <summary>
        /// 从服务器快照创建装备实例
        /// </summary>
        public EquipEntity(long pkId, Equip info)
        {
            PkId = pkId;
            SetEquipInfo(info);
        }

        /// <summary>
        /// 按服务器快照更新装备等级与属性
        /// </summary>
        public void SetEquipInfo(Equip info)
        {
            SetHeroEquipInfo(info.CfgId, info.Lv);
        }

        private void SetHeroEquipInfo(int cfgId, int level)
        {
            CfgId = cfgId;
            StageLevel = level;
            EquipCfg = ConfigCenter.EquipCfgColl.GetDataById(CfgId);
            if (_baseAttrs != null)
                SetBaseAttrs();
        }

        private void SetBaseAttrs()
        {
            _baseAttrs.Clear();
            if (EquipCfg != null && StageLevel >= 1 && StageLevel <= EquipCfg.BaseAttHeroValue.Count)
                _baseAttrs[EquipCfg.BaseAttHero] = EquipCfg.BaseAttHeroValue[StageLevel - 1];
        }

        /// <summary>
        /// 获取当前等级的基础属性
        /// </summary>
        public IReadOnlyDictionary<int, long> GetBaseAttrs()
        {
            // 只看背包时用不到基础属性
            if (_baseAttrs == null)
            {
                _baseAttrs = new Dictionary<int, long>(1);
                SetBaseAttrs();
            }
            return _baseAttrs;
        }

        /// <summary>
        /// 升一级所需的道具
        /// </summary>
        public IReadOnlyList<Consume> GetUpgradeConsume()
        {
            if (EquipCfg == null || IsMaxLevel)
                return System.Array.Empty<Consume>();
            return EquipCfg.UpgradeCost[StageLevel - 1];
        }

        /// <summary>
        /// 把历次强化消耗加到返还清单
        /// </summary>
        internal void AddResetReturns(Dictionary<int, long> result)
        {
            for (int level = 1; level < StageLevel; level++)
            {
                var costs = EquipCfg.UpgradeCost[level - 1];
                foreach (var item in costs)
                {
                    result.TryGetValue(item.Id, out long total);
                    result[item.Id] = total + item.Count;
                }
            }
        }

        /// <summary>
        /// 列出已解锁的词条，可只取本次升品解锁的词条
        /// </summary>
        public void GetUnlockedHeroEquipAffixes(List<HeroEquipAffix> result, bool currentQualityOnly = false)
        {
            result.Clear();
            if (EquipCfg == null)
                return;
            foreach (var row in EquipCfg.AttSpecial)
            {
                bool unlocked = currentQualityOnly ? row[0] == EquipCfg.Qlt : row[0] <= EquipCfg.Qlt;
                if (unlocked)
                    result.Add(new HeroEquipAffix(row[0], row[1], row[2]));
            }
        }

        /// <summary>
        /// 本次升品解锁的词条
        /// </summary>
        public bool TryGetHeroEquipAffix(out HeroEquipAffix affix)
        {
            affix = default;
            if (EquipCfg == null) return false;
            foreach (var row in EquipCfg.AttSpecial)
            {
                if (row[0] != EquipCfg.Qlt) continue;
                affix = new HeroEquipAffix(row[0], row[1], row[2]);
                return true;
            }
            return false;
        }
    }

    /// <summary>
    /// 英雄装备的品质词条
    /// </summary>
    public readonly struct HeroEquipAffix
    {
        public readonly int UnlockQuality; // 词条解锁品阶
        public readonly int SpecialId; // AttributesSpecial 表主键
        public readonly int Value; // 词条加成值

        /// <summary>
        /// 按配置创建品质词条
        /// </summary>
        public HeroEquipAffix(int unlockQuality, int specialId, int value)
        {
            UnlockQuality = unlockQuality;
            SpecialId = specialId;
            Value = value;
        }
    }
}
