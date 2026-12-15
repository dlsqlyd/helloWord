using System.Collections.Generic;
using Slot.Config;

namespace Slot.Data
{
    public partial class EquipDataHub
    {
        public const int HeroEquipPartCount = 6; // 装备部位数，编号从 1 开始

        private readonly Dictionary<int, int> _mergeMaterialCounts = new Dictionary<int, int>(); // 各配置 ID 下的未穿戴件数
        private readonly long[] _bestBagEquipIds = new long[HeroEquipPartCount + 1]; // 各部位品质及等级最高的背包装备
        private bool _bagSummaryDirty = true; // 背包装备的材料数量与部位候选待重算
        private bool _hasMergeableEquip; // 是否有装备可合成

        /// <summary>
        /// 按部位循环翻页，强化页跳过满级装备
        /// </summary>
        public long GetAdjacentWornEquip(int heroId, long pkId, int offset, bool onlyUpgradeable = false)
        {
            int part = GetEquip(pkId).Part;
            for (int i = 1; i < HeroEquipPartCount; i++)
            {
                part = (part - 1 + offset + HeroEquipPartCount) % HeroEquipPartCount + 1;
                var equip = GetEquip(GetWornEquipId(heroId, part));
                if (equip?.EquipCfg == null) continue;
                if (!onlyUpgradeable || equip.GetUpgradeConsume().Count > 0)
                    return equip.PkId;
            }
            return pkId;
        }

        /// <summary>
        /// 判断背包装备能否穿到指定部位
        /// </summary>
        public bool CanWearHeroEquip(int heroId, int part, long pkId)
        {
            return ConfigCenter.HeroCfgColl.GetDataById(heroId) != null && GetEquippedHeroId(pkId) == 0
                && GetEquip(pkId)?.EquipCfg?.Type == part;
        }

        /// <summary>
        /// 获取部位推荐装备，评分相同时保留已穿装备
        /// </summary>
        public long GetBestHeroEquipId(int heroId, int part)
        {
            var heroCfg = ConfigCenter.HeroCfgColl.GetDataById(heroId);
            if (heroCfg == null)
                return 0;

            int heroClass = heroCfg.Class;
            long wornId = GetWornEquipId(heroId, part);
            long bestId = wornId;
            // 未解析的已穿装备要保留，整套穿戴请求漏传该实例会将其卸下
            if (wornId != 0 && GetEquip(wornId)?.EquipCfg == null)
                return wornId;

            foreach (var pair in _heroEquips)
            {
                if (GetEquippedHeroId(pair.Key) != 0)
                    continue;
                var cfg = pair.Value.EquipCfg;
                if (cfg == null || cfg.Type != part)
                    continue;

                if (bestId == 0)
                {
                    bestId = pair.Key;
                    continue;
                }

                int order = CompareHeroEquipRank(pair.Key, bestId, heroClass);
                if (order < 0 || (order == 0 && bestId != wornId && CompareHeroEquipId(pair.Key, bestId) < 0))
                    bestId = pair.Key;
            }
            return bestId;
        }

        /// <summary>
        /// 获取整套推荐装备，省略空部位
        /// </summary>
        public void GetRecommendedHeroEquips(int heroId, Dictionary<int, long> result)
        {
            result.Clear();
            for (int part = 1; part <= HeroEquipPartCount; part++)
            {
                long pkId = GetBestHeroEquipId(heroId, part);
                if (pkId != 0)
                    result.Add(part, pkId);
            }
        }

        private int CompareHeroEquipRank(long leftId, long rightId, int heroClass)
        {
            var left = _heroEquips[leftId];
            var right = _heroEquips[rightId];
            int order = CompareQualityAndLevel(left, right);
            if (order != 0) return order;
            return (right.Job == heroClass).CompareTo(left.Job == heroClass);
        }

        private int CompareQualityAndLevel(EquipEntity left, EquipEntity right)
        {
            int order = right.EquipCfg.Qlt.CompareTo(left.EquipCfg.Qlt);
            return order != 0 ? order : right.StageLevel.CompareTo(left.StageLevel);
        }

        private int CompareHeroEquipId(long leftId, long rightId)
        {
            int order = _heroEquips[leftId].CfgId.CompareTo(_heroEquips[rightId].CfgId);
            return order != 0 ? order : leftId.CompareTo(rightId);
        }

        /// <summary>
        /// 按推荐顺序列出背包装备，未指定英雄时不按职业优先，部位为 0 时列出全部
        /// </summary>
        public void GetHeroEquipBag(int heroId, int part, List<long> result)
        {
            result.Clear();
            int heroClass = heroId == 0 ? 0 : ConfigCenter.HeroCfgColl.GetDataById(heroId).Class;
            foreach (var pair in _heroEquips)
            {
                if (GetEquippedHeroId(pair.Key) != 0)
                    continue;
                var cfg = pair.Value.EquipCfg;
                if (cfg != null && (part == 0 || part == cfg.Type))
                    result.Add(pair.Key);
            }
            result.Sort((left, right) =>
            {
                int order = CompareHeroEquipRank(left, right, heroClass);
                return order != 0 ? order : CompareHeroEquipId(left, right);
            });
        }

        /// <summary>
        /// 判断背包装备的品质或同品质等级是否更高
        /// </summary>
        public bool IsBetterHeroEquip(int heroId, long pkId)
        {
            var equip = GetEquip(pkId);
            if (equip?.EquipCfg == null || GetEquippedHeroId(pkId) != 0)
                return false;
            var worn = GetEquip(GetWornEquipId(heroId, equip.Part));
            return worn?.EquipCfg != null && CompareQualityAndLevel(equip, worn) < 0;
        }

        /// <summary>
        /// 判断背包中是否有指定部位的装备
        /// </summary>
        public bool HasHeroEquipForPart(int part)
        {
            RefreshBagSummary();
            return _bestBagEquipIds[part] != 0;
        }

        /// <summary>
        /// 判断指定部位是否有更优的背包装备
        /// </summary>
        public bool HasHeroEquipReplacement(int heroId, int part)
        {
            RefreshBagSummary();
            return IsBetterHeroEquip(heroId, _bestBagEquipIds[part]);
        }

        /// <summary>
        /// 判断已穿装备能否强化一级
        /// </summary>
        public bool CanUpgradeHeroEquip(long pkId)
        {
            var equip = GetEquip(pkId);
            if (equip == null || GetEquippedHeroId(pkId) == 0)
                return false;
            var cost = equip.GetUpgradeConsume();
            if (cost.Count == 0)
                return false;
            for (int i = 0; i < cost.Count; i++)
            {
                if (DataCenter.BagData.GetItemNum(cost[i].Id) < cost[i].Count)
                    return false;
            }
            return true;
        }

        /// <summary>
        /// 判断装备能否重置至一级
        /// </summary>
        public bool CanResetHeroEquip(long pkId)
        {
            return _heroEquips.TryGetValue(pkId, out var equip) && equip.StageLevel > 1;
        }

        /// <summary>
        /// 预估装备重置至一级返还的道具
        /// </summary>
        public bool GetHeroEquipResetReturns(long pkId, Dictionary<int, long> result)
        {
            result.Clear();
            var equip = GetEquip(pkId);
            if (equip?.EquipCfg == null)
                return false;
            equip.AddResetReturns(result);
            return true;
        }

        /// <summary>
        /// 判断可用材料是否足够提升本体品质
        /// </summary>
        public bool CanMergeHeroEquip(long pkId)
        {
            RefreshBagSummary();
            return HasMergeMaterials(GetEquip(pkId));
        }

        /// <summary>
        /// 判断是否有装备可合成升品
        /// </summary>
        public bool HasHeroEquipMergeHint()
        {
            RefreshBagSummary();
            return _hasMergeableEquip;
        }

        private void RefreshBagSummary()
        {
            if (!_bagSummaryDirty)
                return;

            // 入口和英雄切换共用这次扫描，替换提示只比较品质和等级
            _mergeMaterialCounts.Clear();
            System.Array.Clear(_bestBagEquipIds, 0, _bestBagEquipIds.Length);
            foreach (var pair in _heroEquips)
            {
                var equip = pair.Value;
                if (equip.EquipCfg == null || GetEquippedHeroId(pair.Key) != 0)
                    continue;
                int cfgId = equip.CfgId;
                _mergeMaterialCounts.TryGetValue(cfgId, out int count);
                _mergeMaterialCounts[cfgId] = count + 1;
                long bestId = _bestBagEquipIds[equip.Part];
                if (bestId == 0 || CompareQualityAndLevel(equip, _heroEquips[bestId]) < 0)
                    _bestBagEquipIds[equip.Part] = pair.Key;
            }
            _hasMergeableEquip = false;
            foreach (var equip in _heroEquips.Values)
            {
                if (HasMergeMaterials(equip))
                {
                    _hasMergeableEquip = true;
                    break;
                }
            }
            _bagSummaryDirty = false;
        }

        private bool HasMergeMaterials(EquipEntity equip)
        {
            int required = equip?.MergeMaterialCount ?? 0;
            if (required == 0 || !_mergeMaterialCounts.TryGetValue(equip.CfgId, out int count))
                return false;
            if (GetEquippedHeroId(equip.PkId) == 0)
                count--;
            return count >= required;
        }

        /// <summary>
        /// 校验所选材料能否用于本次合成
        /// </summary>
        public bool CanMergeHeroEquip(long pkId, IReadOnlyList<long> materialIds)
        {
            var equip = GetEquip(pkId);
            int required = equip?.MergeMaterialCount ?? 0;
            if (required == 0 || materialIds.Count != required)
                return false;
            for (int i = 0; i < materialIds.Count; i++)
            {
                long materialId = materialIds[i];
                if (materialId == pkId || GetEquippedHeroId(materialId) != 0 ||
                    !_heroEquips.TryGetValue(materialId, out var material) || material.CfgId != equip.CfgId)
                    return false;

                // 一次只消耗一至三件，直接检查已选实例可避免临时集合
                for (int j = 0; j < i; j++)
                {
                    if (materialIds[j] == materialId)
                        return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 预估合成材料返还的强化道具
        /// </summary>
        public bool GetHeroEquipMergeReturns(long pkId, IReadOnlyList<long> materialIds, Dictionary<int, long> result)
        {
            result.Clear();
            if (!CanMergeHeroEquip(pkId, materialIds))
                return false;
            for (int i = 0; i < materialIds.Count; i++)
                GetEquip(materialIds[i]).AddResetReturns(result);
            return true;
        }

        /// <summary>
        /// 按部位列出合成本体，优先列出已穿装备
        /// </summary>
        public void GetHeroEquipMergeTargets(int part, List<long> result)
        {
            result.Clear();
            foreach (var pair in _heroEquips)
            {
                var cfg = pair.Value.EquipCfg;
                if (cfg != null && (part == 0 || cfg.Type == part))
                    result.Add(pair.Key);
            }
            result.Sort(CompareHeroEquipMergeTargets);
        }

        private int CompareHeroEquipMergeTargets(long leftId, long rightId)
        {
            int order = (GetEquippedHeroId(rightId) != 0).CompareTo(GetEquippedHeroId(leftId) != 0);
            if (order != 0) return order;
            order = CompareQualityAndLevel(_heroEquips[leftId], _heroEquips[rightId]);
            return order != 0 ? order : CompareHeroEquipId(leftId, rightId);
        }

        /// <summary>
        /// 列出同名同品质的材料装备，未穿装备优先
        /// </summary>
        public void GetHeroEquipMergeMaterials(long pkId, List<long> result)
        {
            result.Clear();
            var equip = GetEquip(pkId);
            if (equip == null || equip.MergeMaterialCount == 0)
                return;
            foreach (var pair in _heroEquips)
            {
                if (pair.Key != pkId && pair.Value.CfgId == equip.CfgId)
                    result.Add(pair.Key);
            }
            result.Sort(CompareHeroEquipMergeMaterials);
        }

        private int CompareHeroEquipMergeMaterials(long leftId, long rightId)
        {
            int order = (GetEquippedHeroId(leftId) != 0).CompareTo(GetEquippedHeroId(rightId) != 0);
            if (order != 0) return order;
            order = _heroEquips[leftId].StageLevel.CompareTo(_heroEquips[rightId].StageLevel);
            return order != 0 ? order : leftId.CompareTo(rightId);
        }
    }
}
