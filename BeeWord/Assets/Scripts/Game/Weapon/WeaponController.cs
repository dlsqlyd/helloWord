using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class WeaponController : BaseController<WeaponController>
    {
        [Preserve]
        public WeaponController() { }

        public const string WeaponMainUIPath = "prefabs/ui/weapon/weapon_main_ui.prefab";
        public const string WeaponUpgradeUIPath = "prefabs/ui/weapon/weapon_upgrade_ui.prefab";
        public const string WeaponDetailUIPath = "prefabs/ui/weapon/weapon_detail_ui.prefab";
        public const string WeaponCombineUIPath = "prefabs/ui/weapon/weapon_combine_ui.prefab";
        public const string WeaponKissRateUIPath = "prefabs/ui/weapon/weapon_kiss_rate_ui.prefab";
        public const string WeaponSummonResultUIPath = "prefabs/ui/weapon/weapon_summon_result_ui.prefab";
        public const string WeaponLevelAttrTipsUIPath = "prefabs/ui/weapon/weapon_level_attr_tips_ui.prefab";

        public const string IS_OPEN_MORE_WEAPON_GACHA_TIME = "is_open_more_weapon_gacha_time";
        public bool IsOpenMoreWeaponGaChaTime => DataUtils.GetLocalPrivateIntData(IS_OPEN_MORE_WEAPON_GACHA_TIME, 0) == 1; // 是否启动50连抽


        public override void InitController()
        {
            base.InitController();
        }

        public void OpenWeaponMainUI(BottomPageTag pageTag = BottomPageTag.WeaponMain)
        {
            ManagerCenter.UiMgr.OpenUI<WeaponMainUI>(WeaponMainUIPath, pageTag);
        }


        // 升级界面
        public void OpenWeaponUpgradeUI(List<WeaponEntity> weapons, int idx = 0)
        {
            ManagerCenter.UiMgr.OpenUI<WeaponUpgradeUI>(WeaponUpgradeUIPath, weapons, idx);
        }

        // 武器详情界面
        public void OpenWeaponDetailUI(WeaponEntity weapon, bool preview = true,bool isShowFirstAttr = false, bool isShowLevel = true)
        {
            ManagerCenter.UiMgr.OpenUI<WeaponDetailUI>(WeaponDetailUIPath, weapon, preview, isShowFirstAttr,isShowLevel);
        }

        // 武器组合界面
        public void OpenWeaponCombineUI(int curWeaponId)
        {
            ManagerCenter.UiMgr.OpenUI<WeaponCombineUI>(WeaponCombineUIPath, curWeaponId);
        }

        public void OpenWeaponKissRateUI(int curLevel)
        {
            ManagerCenter.UiMgr.OpenUI<WeaponKissRateUI>(WeaponKissRateUIPath, curLevel);
        }

        // 召唤结果界面
        public void OpenSummonResultUI(List<RewardData> rewards, SummonType summonType)
        {
            ManagerCenter.UiMgr.OpenUI<WeaponSummonResultUI>(WeaponSummonResultUIPath, rewards, summonType);
        }

        // 总等级提示界面
        public void OpenWeaponLevelAttrTipsUI(RectTransform rt, int curCfgId, int nextCfgId, TipsAlignType tipsAlignType = TipsAlignType.BottomRight)
        {
            ManagerCenter.UiMgr.OpenUI<WeaponLevelAttrTipsUI>(WeaponLevelAttrTipsUIPath, rt, tipsAlignType, curCfgId, nextCfgId);
        }


        // 武器数据同步
        public void SendWeaponSync()
        {
            ReqWeaponSync data = new ReqWeaponSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWeaponSync, data);
        }

        // 武器穿戴
        public void SendWeaponSelect(int roleId, int weaponId)
        {
            ReqWeaponSelect data = new ReqWeaponSelect();
            data.CharacterId = roleId;
            data.Id = weaponId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWeaponSelect, data);
        }

        // 武器升级
        public void SendWeaponLvUp(int weaponId)
        {
            ReqWeaponLvUp data = new ReqWeaponLvUp();
            data.Id = weaponId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWeaponLvUp, data);
        }

        /// <summary>
        /// 武器合成 typ 1单独合成 2 一键合成   当前武器id(单独合成有效)   目标合成数量(单独合成有效)  角色id(一键合成有效)
        /// </summary>
        public void SendWeaponCombine(int typ, int weaponId, int combineNum, int roleId)
        {
            ReqWeaponCombine data = new ReqWeaponCombine();
            data.Id = weaponId;
            data.Num = combineNum;
            data.CharacterId = roleId;
            data.Typ = typ;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWeaponCombine, data);
        }

        // 武器召唤
        public void SendWeaponGaCha(SummonUseType useType, int summonTimes)
        {
            ReqWeaponGaCha data = new ReqWeaponGaCha();
            data.GaChaTyp = (int)useType;
            data.GaChaTimes = summonTimes;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWeaponGaCha, data);
        }

        // 武器抽卡升级奖励
        public void SendWeaponGaChaLvReward(List<int> lvs)
        {
            ReqWeaponGaChaLvReward data = new ReqWeaponGaChaLvReward();
            data.Lv.AddRange(lvs);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWeaponGaChaLvReward, data);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponSelect, HandleRspWeaponSelect);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponLvUp, HandleRspWeaponLvUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponCombine, HandleRspWeaponCombine);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponGaCha, HandleRspWeaponGaCha);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponGaChaLvReward, HandleRspWeaponGaChaLvReward);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponSelect, HandleRspWeaponSelect);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponLvUp, HandleRspWeaponLvUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponCombine, HandleRspWeaponCombine);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponGaCha, HandleRspWeaponGaCha);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponGaChaLvReward, HandleRspWeaponGaChaLvReward);
        }

        private void HandleRspWeaponSelect(IMessage message)
        {
            var data = message as RspWeaponSelect;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspWeaponSelect, data.Status);
                return;
            }
        }

        private void HandleRspWeaponLvUp(IMessage message)
        {
            var data = message as RspWeaponLvUp;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspWeaponLvUp, data.Status);
                return;
            }
        }

        private void HandleRspWeaponCombine(IMessage message)
        {
            var data = message as RspWeaponCombine;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspWeaponCombine, data.Status);
                return;
            }

            int typ = data.Typ;
            if (typ == 2) // 一键合成,需要显示合成武器的奖励弹窗
            {
                var results = data.CombineResult;
                List<RewardData> rewards = new List<RewardData>();
                foreach (var item in results)
                {
                    int weaponId = item.Key;
                    int num = item.Value;
                    RewardData reward = new RewardData(RewardType.Weapon, weaponId, num);
                    rewards.Add(reward);
                }

                GameUtils.ShowRewards(rewards);
            }
        }

        private void HandleRspWeaponGaCha(IMessage message)
        {
            var data = message as RspWeaponGaCha;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspWeaponGaCha, data.Status);
                return;
            }
        }

        private void HandleRspWeaponGaChaLvReward(IMessage message)
        {
            var data = message as RspWeaponGaChaLvReward;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspWeaponGaChaLvReward, data.Status);
                return;
            }

            GameUtils.ShowServerRewards(data.Rewards);
        }
    }
}