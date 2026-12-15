using System.Collections.Generic;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;

namespace Slot.Data
{
    /// <summary>
    /// 管理装备实例、英雄穿戴状态和装备属性
    /// </summary>
    public partial class EquipDataHub : BaseData
    {
        private readonly Dictionary<long, EquipEntity> _heroEquips = new Dictionary<long, EquipEntity>(); // 全部装备，含已穿戴的

        private readonly Dictionary<int, MapField<int, long>> _heroSlots = new Dictionary<int, MapField<int, long>>(); // 各英雄的部位与装备实例

        private readonly Dictionary<long, int> _equippedHeroIds = new Dictionary<long, int>(); // 装备实例对应的穿戴英雄

        private readonly Dictionary<int, MapField<int, long>> _heroAttributes = new Dictionary<int, MapField<int, long>>(); // 各英雄的装备属性快照

        private readonly MapField<int, long> _emptyAttributes = new MapField<int, long>(); // 无装备加成时的空属性

        private IMessage _pendingRequest; // 待结算的装备请求

        private int _upgradeFromLevel; // 发起强化时的等级

        private IReadOnlyList<Consume> _upgradeCost; // 本次强化的金币和卷轴消耗

        public bool HasPendingHeroEquipRequest => _pendingRequest != null; // 是否有待结算的装备请求

        /// <summary>
        /// 获取穿戴英雄 ID，未穿戴时返回 0
        /// </summary>
        public int GetEquippedHeroId(long pkId)
        {
            _equippedHeroIds.TryGetValue(pkId, out int heroId);
            return heroId;
        }

        /// <summary>
        /// 获取部位上的装备实例 ID，空位返回 0
        /// </summary>
        public long GetWornEquipId(int heroId, int part)
        {
            return _heroSlots.TryGetValue(heroId, out var slots) && slots.TryGetValue(part, out long pkId) ? pkId : 0;
        }

        /// <summary>
        /// 获取英雄的装备属性快照
        /// </summary>
        public IReadOnlyDictionary<int, long> GetHeroEquipAttributes(int heroId)
        {
            return _heroAttributes.TryGetValue(heroId, out var attributes) ? attributes : _emptyAttributes;
        }

        /// <summary>
        /// 按基础英雄 ID 从当前穿戴实例构建三消装备属性快照
        /// </summary>
        public MapField<int, long> BuildHeroEquipAttributes(int heroId)
        {
            var attributes = new MapField<int, long>();
            if (!_heroSlots.TryGetValue(heroId, out var slots) || slots.Count == 0)
                return attributes;

            var affixes = new List<HeroEquipAffix>();
            foreach (var slot in slots)
            {
                var equip = GetEquip(slot.Value);
                if (equip?.EquipCfg == null)
                    continue;

                foreach (var attr in equip.GetBaseAttrs())
                {
                    attributes.TryGetValue(attr.Key, out long value);
                    attributes[attr.Key] = value + attr.Value;
                }

                // 属性词条通过 Param1 指向普通属性，保留原始数值交给战斗公式处理
                equip.GetUnlockedHeroEquipAffixes(affixes);
                foreach (var affix in affixes)
                {
                    var special = ConfigCenter.AttributesSpecialCfgColl.GetDataById(affix.SpecialId);
                    if (special.SpecialType != 1)
                        continue;
                    attributes.TryGetValue(special.Param1, out long value);
                    attributes[special.Param1] = value + affix.Value;
                }
            }
            return attributes;
        }

        // 挑战响应可能早于最后一次换装 开战时复制阵容并按当前穿戴更新英雄装备
        public CampDigestDetail BuildMatchBattleCamp(CampDigestDetail source)
        {
            var camp = source.Clone();
            foreach (var hero in camp.Heroes.Values)
            {
                hero.EqPkIds.Clear();
                hero.EquipAttrs.Clear();
            }
            camp.HeroEquips.Clear();

            foreach (var pair in _heroSlots)
            {
                if (pair.Value.Count == 0)
                    continue;
                if (!camp.Heroes.TryGetValue(pair.Key, out var hero))
                {
                    hero = new Hero { Id = pair.Key };
                    camp.Heroes.Add(pair.Key, hero);
                }
                hero.EquipAttrs.Add(BuildHeroEquipAttributes(pair.Key));
                foreach (var slot in pair.Value)
                {
                    var equip = GetEquip(slot.Value);
                    if (equip == null)
                        continue;
                    hero.EqPkIds.Add(slot.Key, slot.Value);
                    camp.HeroEquips[slot.Value] = new Equip { CfgId = equip.CfgId, Lv = equip.StageLevel };
                }
            }
            return camp;
        }

        /// <summary>
        /// 登记新获得的装备实例
        /// </summary>
        public void AddEquip(long uid, Equip info)
        {
            if (_heroEquips.ContainsKey(uid))
                return;
            _heroEquips.Add(uid, new EquipEntity(uid, info));
            _bagSummaryDirty = true;
        }

        /// <summary>
        /// 补充奖励中尚未记录的英雄装备与属性
        /// </summary>
        public void AddEquipHero(Hero hero)
        {
            if (!_heroSlots.ContainsKey(hero.Id))
                SetHeroEquipment(hero.Id, hero);
        }

        /// <summary>
        /// 按实例 ID 查询装备详情
        /// </summary>
        public EquipEntity GetEquip(long pkId)
        {
            _heroEquips.TryGetValue(pkId, out var equip);
            return equip;
        }

        /// <summary>
        /// 应用登录装备快照并清除待结算请求
        /// </summary>
        public override void HandleSync(RspSync syncData)
        {
            ClearData();
            foreach (var pair in syncData.Bag.Equips)
                AddEquip(pair.Key, pair.Value);

            // 登录快照只下发已有穿戴的英雄 其他英雄按空槽读取
            if (syncData.HeroMgr != null)
            {
                foreach (var pair in syncData.HeroMgr.Heroes)
                    SetHeroEquipment(pair.Key, pair.Value);
            }
        }

        protected override void ClearData()
        {
            _heroEquips.Clear();
            _heroSlots.Clear();
            _equippedHeroIds.Clear();
            _heroAttributes.Clear();
            _mergeMaterialCounts.Clear();
            _bagSummaryDirty = true;
            ClearHeroEquipRequest();
        }

        private void SetHeroEquipment(int heroId, Hero hero)
        {
            _bagSummaryDirty = true;
            if (_heroSlots.TryGetValue(heroId, out var previous))
            {
                foreach (var slot in previous)
                    _equippedHeroIds.Remove(slot.Value);
            }

            _heroSlots[heroId] = hero.EqPkIds;
            _heroAttributes[heroId] = hero.EquipAttrs;
            foreach (var slot in hero.EqPkIds)
            {
                if (slot.Value != 0)
                    _equippedHeroIds[slot.Value] = heroId;
            }
        }

        /// <summary>
        /// 记录待结算请求及本次强化消耗
        /// </summary>
        public void TrackHeroEquipRequest(IMessage request)
        {
            if (request is ReqUpLvEquip upgrade)
            {
                // 强化响应只返回新等级，结算必须使用发请求时从旧等级读到的价格
                var equip = GetEquip(upgrade.EqPkId);
                _upgradeCost = equip.GetUpgradeConsume();
                _upgradeFromLevel = equip.StageLevel;
            }
            _pendingRequest = request;
        }

        /// <summary>
        /// 清除待结算的装备请求
        /// </summary>
        public void ClearHeroEquipRequest()
        {
            _pendingRequest = null;
            _upgradeCost = null;
            _upgradeFromLevel = 0;
        }

        protected override void InitEventListener()
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearEquipHero, HandleWearHeroEquipment);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvEquip, HandleUpgradeHeroEquipment);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspResetEquip, HandleResetHeroEquipment);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpQltEquip, HandleMergeHeroEquipment);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearEquipHero, HandleWearHeroEquipment);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvEquip, HandleUpgradeHeroEquipment);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspResetEquip, HandleResetHeroEquipment);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpQltEquip, HandleMergeHeroEquipment);
        }

        private T GetPendingRequest<T>(int status) where T : class, IMessage
        {
            var request = _pendingRequest as T;
            if (request != null && status != 0)
            {
                ClearHeroEquipRequest();
                return null;
            }
            return request;
        }

        private void HandleWearHeroEquipment(IMessage message)
        {
            var rsp = (RspWearEquipHero)message;
            var request = GetPendingRequest<ReqWearEquipHero>(rsp.Status);
            if (request == null || request.HeroId != rsp.One.Id)
                return;

            // 同一英雄可以连续换装，忽略上一次不同整套选择的迟到回包
            int count = 0;
            bool equipped = false;
            foreach (var slot in rsp.One.EqPkIds)
            {
                if (slot.Value == 0)
                    continue;
                if (!request.EqPkIds.Contains(slot.Value))
                    return;
                if (GetWornEquipId(request.HeroId, slot.Key) != slot.Value)
                    equipped = true;
                count++;
            }
            if (count != request.EqPkIds.Count)
                return;

            SetHeroEquipment(request.HeroId, rsp.One);
            FinishHeroEquipmentChange(true);
            if (equipped)
                DataEvent.EquipContainer.TriggerEvent(EquipEventType.Equiped);
        }

        private void HandleUpgradeHeroEquipment(IMessage message)
        {
            var rsp = (RspUpLvEquip)message;
            var request = GetPendingRequest<ReqUpLvEquip>(rsp.Status);
            if (request == null || request.EqPkId != rsp.EqPkId || rsp.One.Lv != _upgradeFromLevel + 1)
                return;

            var equip = GetEquip(rsp.EqPkId);
            equip.SetEquipInfo(rsp.One);
            bool attributesChanged = SetHeroEquipmentAttributes(rsp.HeroEquipAttrs);
            for (int i = 0; i < _upgradeCost.Count; i++)
            {
                var item = _upgradeCost[i];
                DataCenter.BagData.ReduceItem(item.Id, item.Count);
            }
            RecordUpgradeTask(equip);
            FinishHeroEquipmentChange(attributesChanged);
        }

        private void HandleResetHeroEquipment(IMessage message)
        {
            var rsp = (RspResetEquip)message;
            var request = GetPendingRequest<ReqResetEquip>(rsp.Status);
            if (request == null || request.EqPkId != rsp.EqPkId)
                return;
            GetEquip(rsp.EqPkId).SetEquipInfo(rsp.One);
            _bagSummaryDirty = true;
            bool attributesChanged = SetHeroEquipmentAttributes(rsp.HeroEquipAttrs);
            AddReturnedItems(rsp.ReturnItems);
            FinishHeroEquipmentChange(attributesChanged);
            DataEvent.EquipContainer.TriggerEvent(EquipEventType.EquipResetCompleted, rsp.ReturnItems);
        }

        private void HandleMergeHeroEquipment(IMessage message)
        {
            var rsp = (RspUpQltEquip)message;
            var request = GetPendingRequest<ReqUpQltEquip>(rsp.Status);
            if (request == null || !MatchesMergeRequest(request, rsp))
                return;

            foreach (var pair in rsp.Equips)
                GetEquip(pair.Key).SetEquipInfo(pair.Value);
            foreach (long pkId in rsp.ConsumedEqPkIds)
                _heroEquips.Remove(pkId);
            _bagSummaryDirty = true;
            bool attributesChanged = SetHeroEquipmentAttributes(rsp.HeroEquipAttrs);
            AddReturnedItems(rsp.ReturnItems);
            RecordMergeTask(rsp.Equips);
            FinishHeroEquipmentChange(attributesChanged);
            foreach (long pkId in rsp.Equips.Keys)
                DataEvent.EquipContainer.TriggerEvent(EquipEventType.EquipMerged, pkId);
        }

        private bool MatchesMergeRequest(ReqUpQltEquip request, RspUpQltEquip rsp)
        {
            // 按服务器实际成功的本体核对材料，允许批量结算返回本次请求的子集
            var materials = new HashSet<long>();
            int targets = 0;
            foreach (var upgrade in request.EquipUp)
            {
                if (!rsp.Equips.ContainsKey(upgrade.EqPkId))
                    continue;
                targets++;
                foreach (long pkId in upgrade.MaterialEqPkIds)
                    materials.Add(pkId);
            }
            return targets != 0 && targets == rsp.Equips.Count && materials.SetEquals(rsp.ConsumedEqPkIds);
        }

        private bool SetHeroEquipmentAttributes(MapField<int, HeroEquipAttrs> updates)
        {
            bool changed = false;
            foreach (var pair in updates)
            {
                var previous = _heroAttributes.TryGetValue(pair.Key, out var attrs) ? attrs : _emptyAttributes;
                if (!previous.Equals(pair.Value.Attrs))
                    changed = true;
                _heroAttributes[pair.Key] = pair.Value.Attrs;
            }
            return changed;
        }

        private void RecordUpgradeTask(EquipEntity equip)
        {
            var task = DataCenter.MainTaskData.curTask;
            if (task == null)
                return;
            if (task.type == MainTaskType.UpgradeEquipment ||
                (task.type == MainTaskType.UpgradeEquipmentByQlt && equip.Quality == task.qlt))
                DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, task.type, 1);
        }

        private void RecordMergeTask(MapField<long, Equip> results)
        {
            var task = DataCenter.MainTaskData.curTask;
            if (task == null)
                return;
            int count = 0;
            if (task.type == MainTaskType.CombineEquipment)
                count = results.Count;
            else if (task.type == MainTaskType.CombineEquipmentByQlt)
            {
                // 任务统计合成产物的颜色，蓝色的三个品阶均计入蓝装
                foreach (long pkId in results.Keys)
                {
                    if (GetEquip(pkId).Quality == task.qlt)
                        count++;
                }
            }
            if (count > 0)
                DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask, task.type, count);
        }

        private void AddReturnedItems(MapField<int, long> items)
        {
            foreach (var pair in items)
                DataCenter.BagData.AddItem(pair.Key, pair.Value);
        }

        private void FinishHeroEquipmentChange(bool refreshPower)
        {
            ClearHeroEquipRequest();
            if (refreshPower)
                DataCenter.RoleData.SendSyncCampDigest();
            DataEvent.EquipContainer.TriggerEvent(EquipEventType.EquipBagDataChanged);
        }
    }
}
