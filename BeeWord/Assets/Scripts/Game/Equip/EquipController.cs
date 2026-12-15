using System;
using System.Collections.Generic;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using UnityEngine.Scripting;

namespace Slot.Game
{
    /// <summary>
    /// 可组合的英雄装备提示
    /// </summary>
    [Flags]
    public enum HeroEquipHint
    {
        None = 0, // 无提示
        Wear = 1, // 英雄的空部位可穿戴
        Better = 2, // 有更高品质或同品质更高等级的装备
        Upgrade = 4, // 已穿装备可强化
        Merge = 8 // 有装备可合成
    }

    /// <summary>
    /// 管理英雄装备请求与提示
    /// </summary>
    public class EquipController : BaseController<EquipController>
    {
        public const int HeroEquipFunctionId = 7; // 英雄装备功能 ID
        public const string EquipInfoUIPath = "prefabs/ui/equip/equip_info_ui.prefab"; // 装备详情
        public const string EquipStrengthenUIPath = "prefabs/ui/equip/equip_strengthen_ui.prefab"; // 强化预览
        public const string EquipResetUIPath = "prefabs/ui/equip/equip_reset_ui.prefab"; // 等级重置
        public const string EquipSynthesisUIPath = "prefabs/ui/equip/equip_synthesis_ui.prefab"; // 装备合成
        public const string EquipSuccessUIPath = "prefabs/ui/equip/equip_success_ui.prefab"; // 合成结果

        private int _heroEquipRedPointSchedule; // 同一帧的装备红点刷新共用一个调度

        /// <summary>
        /// 创建英雄装备控制器
        /// </summary>
        [Preserve]
        public EquipController() { }

        /// <summary>
        /// 清除当前角色的装备请求状态
        /// </summary>
        public override void ClearController()
        {
            DataCenter.EquipData.ClearHeroEquipRequest();
            if (_heroEquipRedPointSchedule != 0)
            {
                RETime.Instance.UnSchedule(_heroEquipRedPointSchedule);
                _heroEquipRedPointSchedule = 0;
            }
        }

        public bool IsHeroEquipOpen => GameUtils.CheckModuleIsOpen(HeroEquipFunctionId); // 英雄装备功能是否开放

        /// <summary>
        /// 查看装备，背包内翻页沿用部位筛选
        /// </summary>
        public void OpenEquipInfoUI(int heroId, long pkId, int bagPart = 0)
        {
            ManagerCenter.UiMgr.OpenUI<EquipInfoUI>(EquipInfoUIPath, heroId, pkId, bagPart);
        }

        /// <summary>
        /// 按展示的强化等级查看装备预览
        /// </summary>
        public void OpenEquipPreviewUI(int cfgId, int level = 1)
        {
            ManagerCenter.UiMgr.OpenUI<EquipInfoUI>(EquipInfoUIPath, cfgId, level);
        }

        /// <summary>
        /// 预览已穿装备的强化效果
        /// </summary>
        public void OpenEquipStrengthenUI(int heroId, long pkId)
        {
            ManagerCenter.UiMgr.OpenUI<EquipStrengthenUI>(EquipStrengthenUIPath, heroId, pkId);
        }

        /// <summary>
        /// 确认重置装备等级
        /// </summary>
        public void OpenEquipResetUI(long pkId)
        {
            ManagerCenter.UiMgr.OpenUI<EquipResetUI>(EquipResetUIPath, pkId);
        }

        /// <summary>
        /// 打开合成页，可带入本体
        /// </summary>
        public void OpenEquipSynthesisUI(long targetId = 0)
        {
            ManagerCenter.UiMgr.OpenUI<EquipSynthesisUI>(EquipSynthesisUIPath, targetId);
        }

        /// <summary>
        /// 显示本次合成结果
        /// </summary>
        public void OpenEquipSuccessUI(int cfgId, int level)
        {
            ManagerCenter.UiMgr.OpenUI<EquipSuccessUI>(EquipSuccessUIPath, cfgId, level);
        }

        /// <summary>
        /// 获取英雄的穿戴、替换和强化提示
        /// </summary>
        public HeroEquipHint GetHeroEquipHint(int heroId)
        {
            if (!IsHeroEquipOpen || ConfigCenter.HeroCfgColl.GetDataById(heroId) == null)
                return HeroEquipHint.None;
            return GetEquipHintForHero(heroId);
        }

        /// <summary>
        /// 汇总英雄入口的穿戴、替换、强化和合成提示
        /// </summary>
        private HeroEquipHint GetHeroEquipEntryHint()
        {
            if (!IsHeroEquipOpen)
                return HeroEquipHint.None;
            var data = DataCenter.EquipData;
            var hint = data.HasHeroEquipMergeHint() ? HeroEquipHint.Merge : HeroEquipHint.None;
            foreach (var hero in ConfigCenter.HeroCfgColl.DataItems)
            {
                hint |= GetEquipHintForHero(hero.Id);
            }
            return hint;
        }

        /// <summary>
        /// 刷新英雄入口与合成入口的装备提示
        /// </summary>
        public void RefreshHeroEquipEntryRedPoint()
        {
            var hint = GetHeroEquipEntryHint();
            SetEquipTrigger(RPTrigerId.HeroEquipCanImprove, (hint & (HeroEquipHint.Wear | HeroEquipHint.Upgrade)) != 0);
            SetEquipTrigger(RPTrigerId.HeroEquipCanReplace, (hint & HeroEquipHint.Better) != 0);
            SetEquipTrigger(RPTrigerId.HeroEquipCanMerge, (hint & HeroEquipHint.Merge) != 0);
        }

        private void SetEquipTrigger(RPTrigerId trigger, bool active)
        {
            if (active)
                DataCenter.RedPointData.AddTriggerId(trigger);
            else
                DataCenter.RedPointData.RemoveTriggerId(trigger);
        }

        private HeroEquipHint GetEquipHintForHero(int heroId)
        {
            var data = DataCenter.EquipData;
            var hint = HeroEquipHint.None;
            for (int part = 1; part <= EquipDataHub.HeroEquipPartCount; part++)
            {
                long wornId = data.GetWornEquipId(heroId, part);
                if (wornId == 0)
                {
                    if (data.HasHeroEquipForPart(part))
                        hint |= HeroEquipHint.Wear;
                    continue;
                }
                if (data.HasHeroEquipReplacement(heroId, part))
                    hint |= HeroEquipHint.Better;
                if (data.CanUpgradeHeroEquip(wornId))
                    hint |= HeroEquipHint.Upgrade;
            }
            return hint;
        }

        /// <summary>
        /// 请求穿戴或替换指定部位的装备
        /// </summary>
        public bool TryWearHeroEquip(int heroId, int part, long pkId)
        {
            var equips = DataCenter.EquipData;
            if (!equips.CanWearHeroEquip(heroId, part, pkId))
            {
                int wearer = equips.GetEquippedHeroId(pkId);
                if (wearer != 0 && wearer != heroId)
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip25));
                return false;
            }

            var loadout = GetCurrentHeroLoadout(heroId);
            loadout[part] = pkId;
            return TrySendHeroLoadout(heroId, loadout);
        }

        /// <summary>
        /// 请求卸下指定部位的装备
        /// </summary>
        public bool TryRemoveHeroEquip(int heroId, int part)
        {
            var loadout = GetCurrentHeroLoadout(heroId);
            if (!loadout.Remove(part))
                return false;

            return TrySendHeroLoadout(heroId, loadout);
        }

        /// <summary>
        /// 请求一键穿戴推荐装备
        /// </summary>
        public bool TryWearRecommendedHeroEquips(int heroId)
        {
            var loadout = new Dictionary<int, long>();
            DataCenter.EquipData.GetRecommendedHeroEquips(heroId, loadout);
            return TrySendHeroLoadout(heroId, loadout);
        }

        /// <summary>
        /// 请求卸下英雄的全部装备
        /// </summary>
        public bool TryRemoveAllHeroEquips(int heroId)
        {
            return TrySendHeroLoadout(heroId, new Dictionary<int, long>());
        }

        private Dictionary<int, long> GetCurrentHeroLoadout(int heroId)
        {
            var loadout = new Dictionary<int, long>(EquipDataHub.HeroEquipPartCount);
            for (int part = 1; part <= EquipDataHub.HeroEquipPartCount; part++)
            {
                long pkId = DataCenter.EquipData.GetWornEquipId(heroId, part);
                if (pkId != 0)
                    loadout.Add(part, pkId);
            }
            return loadout;
        }

        private bool TrySendHeroLoadout(int heroId, Dictionary<int, long> loadout)
        {
            // 服务端按整套覆盖，单部位操作也需要发送其余保留的装备
            var request = new ReqWearEquipHero { HeroId = heroId };
            bool changed = false;
            for (int part = 1; part <= EquipDataHub.HeroEquipPartCount; part++)
            {
                loadout.TryGetValue(part, out long pkId);
                if (pkId != 0)
                    request.EqPkIds.Add(pkId);
                if (pkId != DataCenter.EquipData.GetWornEquipId(heroId, part))
                    changed = true;
            }
            return changed && TrySendHeroEquipRequest(ReqGameMsg.ReqWearEquipHero, request);
        }

        /// <summary>
        /// 请求将已穿装备强化一级
        /// </summary>
        public bool TryUpgradeHeroEquip(long pkId)
        {
            if (!DataCenter.EquipData.CanUpgradeHeroEquip(pkId))
            {
                if (!DataCenter.EquipData.HasPendingHeroEquipRequest)
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip18));
                return false;
            }

            var request = new ReqUpLvEquip { EqPkId = pkId };
            return TrySendHeroEquipRequest(ReqGameMsg.ReqUpLvEquip, request);
        }

        /// <summary>
        /// 请求将装备重置至一级
        /// </summary>
        public bool TryResetHeroEquip(long pkId)
        {
            if (!DataCenter.EquipData.CanResetHeroEquip(pkId))
                return false;

            var request = new ReqResetEquip { EqPkId = pkId };
            return TrySendHeroEquipRequest(ReqGameMsg.ReqResetEquip, request);
        }

        /// <summary>
        /// 请求消耗所选材料提升装备品质
        /// </summary>
        public bool TryMergeHeroEquip(long pkId, IReadOnlyList<long> materialIds)
        {
            if (!DataCenter.EquipData.CanMergeHeroEquip(pkId, materialIds))
            {
                if (!DataCenter.EquipData.HasPendingHeroEquipRequest)
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip22));
                return false;
            }

            var upgrade = new UpQltEquip { EqPkId = pkId };
            upgrade.MaterialEqPkIds.AddRange(materialIds);
            var request = new ReqUpQltEquip();
            request.EquipUp.Add(upgrade);
            return TrySendHeroEquipRequest(ReqGameMsg.ReqUpQltEquip, request);
        }

        /// <summary>
        /// 请求批量提升装备品质
        /// </summary>
        public bool TryMergeHeroEquips(IReadOnlyList<UpQltEquip> upgrades)
        {
            if (upgrades.Count == 0)
                return false;

            var request = new ReqUpQltEquip();
            var usedIds = new HashSet<long>();
            foreach (var upgrade in upgrades)
            {
                if (!usedIds.Add(upgrade.EqPkId) || !DataCenter.EquipData.CanMergeHeroEquip(upgrade.EqPkId, upgrade.MaterialEqPkIds))
                    return false;

                foreach (long materialId in upgrade.MaterialEqPkIds)
                {
                    if (!usedIds.Add(materialId))
                        return false;
                }
                // 请求可能在网络队列等待，复制本次选择以隔离后续编辑
                request.EquipUp.Add(upgrade.Clone());
            }
            return TrySendHeroEquipRequest(ReqGameMsg.ReqUpQltEquip, request);
        }

        private bool TrySendHeroEquipRequest(ReqGameMsg reqId, IMessage message)
        {
            // 穿脱与养成会共用实例，等待快照更新后再构造下一次操作
            if (!IsHeroEquipOpen || DataCenter.EquipData.HasPendingHeroEquipRequest || !ManagerCenter.NetMgr.IsConnect)
                return false;

            DataCenter.EquipData.TrackHeroEquipRequest(message);
            ManagerCenter.NetMgr.Send(reqId, message);
            return true;
        }

        /// <summary>
        /// 注册装备响应监听
        /// </summary>
        public override void InitEventListener()
        {
            DataEvent.EquipContainer.AddListener(EquipEventType.EquipBagDataChanged, QueueHeroEquipRedPointRefresh);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleRedPointItemChange);
            DataEvent.FunctionOpenContainer.AddListener<int>(FunctionOpenType.NewFunctionUnLock, HandleRedPointFunctionUnlock);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleRedPointLevelSettled);
            DataEvent.EquipContainer.AddListener(EquipEventType.Equiped, ShowWearSuccess);
            DataEvent.EquipContainer.AddListener<MapField<int, long>>(EquipEventType.EquipResetCompleted, ShowResetRewards);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearEquipHero, HandleWearHeroEquip);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvEquip, HandleUpgradeHeroEquip);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpQltEquip, HandleMergeHeroEquip);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspResetEquip, HandleResetHeroEquip);
        }

        /// <summary>
        /// 移除装备响应监听
        /// </summary>
        public override void RemoveEventListener()
        {
            DataEvent.EquipContainer.RemoveListener(EquipEventType.EquipBagDataChanged, QueueHeroEquipRedPointRefresh);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleRedPointItemChange);
            DataEvent.FunctionOpenContainer.RemoveListener<int>(FunctionOpenType.NewFunctionUnLock, HandleRedPointFunctionUnlock);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleMainLevel, HandleRedPointLevelSettled);
            DataEvent.EquipContainer.RemoveListener(EquipEventType.Equiped, ShowWearSuccess);
            DataEvent.EquipContainer.RemoveListener<MapField<int, long>>(EquipEventType.EquipResetCompleted, ShowResetRewards);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearEquipHero, HandleWearHeroEquip);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvEquip, HandleUpgradeHeroEquip);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpQltEquip, HandleMergeHeroEquip);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspResetEquip, HandleResetHeroEquip);
        }

        private void QueueHeroEquipRedPointRefresh()
        {
            if (_heroEquipRedPointSchedule != 0)
                return;

            _heroEquipRedPointSchedule = RETime.Instance.CreateSchedule(() =>
            {
                _heroEquipRedPointSchedule = 0;
                RefreshHeroEquipEntryRedPoint();
            }, 0f);
        }

        private void HandleRedPointItemChange(int itemId)
        {
            QueueHeroEquipRedPointRefresh();
        }

        private void HandleRedPointFunctionUnlock(int functionId)
        {
            if (functionId == HeroEquipFunctionId)
                QueueHeroEquipRedPointRefresh();
        }

        private void HandleRedPointLevelSettled(IMessage message)
        {
            if (((RspSettleMainLevel)message).Status == 0)
                QueueHeroEquipRedPointRefresh();
        }

        private void ShowWearSuccess()
        {
            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipTip26));
        }

        private void ShowResetRewards(MapField<int, long> returnItems)
        {
            var rewards = new List<RewardData>(returnItems.Count);
            foreach (var item in returnItems)
            {
                if (item.Value > 0)
                    rewards.Add(new RewardData(RewardType.Item, item.Key, item.Value));
            }


            GameUtils.ShowRewards(rewards);
        }

        private void HandleWearHeroEquip(IMessage message)
        {
            ShowHeroEquipError(RspGameMsg.RspWearEquipHero, ((RspWearEquipHero)message).Status);
        }

        private void HandleUpgradeHeroEquip(IMessage message)
        {
            ShowHeroEquipError(RspGameMsg.RspUpLvEquip, ((RspUpLvEquip)message).Status);
        }

        private void HandleMergeHeroEquip(IMessage message)
        {
            ShowHeroEquipError(RspGameMsg.RspUpQltEquip, ((RspUpQltEquip)message).Status);
        }

        private void HandleResetHeroEquip(IMessage message)
        {
            ShowHeroEquipError(RspGameMsg.RspResetEquip, ((RspResetEquip)message).Status);
        }

        private void ShowHeroEquipError(RspGameMsg rspId, int status)
        {
            if (status != 0)
                GameUtils.ShowServerCode(rspId, status);
        }
    }
}
