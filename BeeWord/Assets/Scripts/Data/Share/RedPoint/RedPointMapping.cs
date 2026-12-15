/// <summary>
/// Author: ydli
/// Created: 2023/04/24
/// Desc: 红点映射关系表 暂时有程序维护
/// </summary>
using System.Collections.Generic;
using System;
using UnityEngine;
using SP.Base;

namespace Slot.Data
{
    public class RPMappingCfgData
    {
        public RPListenerId ListenerId;

        public RPTrigerId TrigerId;

        public RPRemoveType RPRemoveType;

        public bool IsCoverNum;

        public RPMappingCfgData(RPListenerId listenerId, RPTrigerId trigerId, RPRemoveType rpRemoveType, bool isCoverNum)
        {
            ListenerId = listenerId;
            TrigerId = trigerId;
            RPRemoveType = rpRemoveType;
            IsCoverNum = isCoverNum;
        }
    }

    public class RedPointMapping
    {
        private static RedPointMapping instance;

        public static RedPointMapping Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new RedPointMapping();
                }
                return instance;
            }
        }

        private Dictionary<int, List<RPMappingCfgData>> TriggrtMaps; //trigger Id => RPMappingCfgData

        public readonly RPMappingCfgData[] MapConfigs = new RPMappingCfgData[]
        {
            //装备
            new RPMappingCfgData(RPListenerId.MainUIHeroEquipBtn, RPTrigerId.HeroEquipCanImprove, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIHeroEquipUp, RPTrigerId.HeroEquipCanReplace, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIHeroEquipBtn, RPTrigerId.HeroEquipCanMerge, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.HeroEquipMergeBtn, RPTrigerId.HeroEquipCanMerge, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn, RPTrigerId.ForgeCanUpgrade, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIEquipBtn, RPTrigerId.ForgeCanUpgrade, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIEquipForgeBtn, RPTrigerId.ForgeCanUpgrade, RPRemoveType.ByData, true),
            //天赋
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn, RPTrigerId.TalentPointCanAdd, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn, RPTrigerId.TalentTreeAttrCanUp, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUITalentBtn, RPTrigerId.TalentTreeAttrCanUp, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUITalentBtn, RPTrigerId.TalentPointCanAdd, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUITalentTreeSubBtn, RPTrigerId.TalentTreeAttrCanUp, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUITalentPointSubBtn, RPTrigerId.TalentPointCanAdd, RPRemoveType.ByData, true),
            // 武器
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn, RPTrigerId.WeaponCanOneKeyCombine, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn, RPTrigerId.WeaponSummonHaveCanFree, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn, RPTrigerId.WeaponSummonHaveCanAd, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn, RPTrigerId.WeaponSummonCanTen, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn, RPTrigerId.HaveNewWeapon, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIWeaponBtn, RPTrigerId.WeaponCanOneKeyCombine, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIWeaponBtn, RPTrigerId.WeaponSummonHaveCanFree, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIWeaponBtn, RPTrigerId.WeaponSummonHaveCanAd, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIWeaponBtn, RPTrigerId.WeaponSummonCanTen, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIWeaponBtn, RPTrigerId.HaveNewWeapon, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIWeaponMainTab, RPTrigerId.WeaponCanOneKeyCombine, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIWeaponMainTab, RPTrigerId.HaveNewWeapon, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIWeaponOneKeyCombineBtn, RPTrigerId.WeaponCanOneKeyCombine, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIWeaponSummonTab, RPTrigerId.WeaponSummonHaveCanFree, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIWeaponSummonTab, RPTrigerId.WeaponSummonHaveCanAd, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIWeaponSummonTab, RPTrigerId.WeaponSummonCanTen, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIWeaponSummonOneBtn, RPTrigerId.WeaponSummonHaveCanFree, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIWeaponSummonTenBtn, RPTrigerId.WeaponSummonCanTen, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.RoleUIWeaponSummonAdBtn, RPTrigerId.WeaponSummonHaveCanAd, RPRemoveType.ByData, true),

            // 竞技场
            new RPMappingCfgData(RPListenerId.MainUIInstanceBtn, RPTrigerId.ArenaCanChallenge, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIInstanceBtn, RPTrigerId.ArenaCanReceiveReward, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.InstanceUIArenaBtn, RPTrigerId.ArenaCanChallenge, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.InstanceUIArenaBtn, RPTrigerId.ArenaCanReceiveReward, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ArenaUIChallengeBtn, RPTrigerId.ArenaCanChallenge, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ArenaUIRewardBtn, RPTrigerId.ArenaCanReceiveReward, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ArenaRewardUIAchievementTag, RPTrigerId.ArenaCanReceiveReward, RPRemoveType.ByData, true),

             // 世界boss
            new RPMappingCfgData(RPListenerId.MainUIInstanceBtn, RPTrigerId.WorldBossCanFreeChallenge, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.InstanceUIWorldBossBtn, RPTrigerId.WorldBossCanFreeChallenge, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.WorldBossUIChallengeBtn, RPTrigerId.WorldBossCanFreeChallenge, RPRemoveType.ByData, true),

            //设置
            new RPMappingCfgData(RPListenerId.SettingAvatarBtn, RPTrigerId.AvatarNew, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.SettingMailBtn, RPTrigerId.HasUnreadMail, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.SettingCustomerService, RPTrigerId.GameServiceTriger, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.FirstTopUpBtn, RPTrigerId.FirstTopUpCanReceive, RPRemoveType.ByData, true),
            // 称号
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn, RPTrigerId.TitleHaveNewTitle, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn, RPTrigerId.TitleTaskCanReward, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.TitleEnterBtn,       RPTrigerId.TitleHaveNewTitle,           RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.TitleMainUITaskBtn,       RPTrigerId.TitleTaskCanReward,           RPRemoveType.ByData, true),

            //商店
            new RPMappingCfgData(RPListenerId.MainUIShopBtn,       RPTrigerId.DayGiftAdsReward,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIShopBtn,       RPTrigerId.WeeklyGiftAdsReward,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIShopBtn,       RPTrigerId.GroceryShopAdsReward,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIShopBtn,       RPTrigerId.MonthCardReward,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIShopBtn,       RPTrigerId.ShopPassLevelReward,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIShopBtn,       RPTrigerId.ShopPassChapterReward,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIShopBtn,       RPTrigerId.ShopPassMachineReward,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIShopBtn,       RPTrigerId.ShopPassArenaReward,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ShopMainUIGiftBtn,       RPTrigerId.DayGiftAdsReward,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ShopMainUIGiftBtn,       RPTrigerId.WeeklyGiftAdsReward,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ShopGiftDailyTag,         RPTrigerId.DayGiftAdsReward,      RPRemoveType.ByShow, true),
            new RPMappingCfgData(RPListenerId.ShopGiftWeeklyTag,      RPTrigerId.WeeklyGiftAdsReward,   RPRemoveType.ByShow, true),
            new RPMappingCfgData(RPListenerId.ShopGroceryTag,         RPTrigerId.GroceryShopAdsReward, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ShopMainUINormalBtn,         RPTrigerId.GroceryShopAdsReward, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ShopMonthCardTag,         RPTrigerId.MonthCardReward, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ShopMainPassBtn,       RPTrigerId.ShopPassLevelReward,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ShopMainPassBtn,       RPTrigerId.ShopPassChapterReward,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ShopMainPassBtn,       RPTrigerId.ShopPassMachineReward,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ShopMainPassBtn,       RPTrigerId.ShopPassArenaReward,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ShopPassLevelTag,       RPTrigerId.ShopPassLevelReward,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ShopPassArenaTag,       RPTrigerId.ShopPassArenaReward,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ShopPassChapterTag,       RPTrigerId.ShopPassChapterReward,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ShopPassMachineTag,       RPTrigerId.ShopPassMachineReward,   RPRemoveType.ByData, true),

            // 联盟
            new RPMappingCfgData(RPListenerId.MainUIGuildBtn,       RPTrigerId.GuildCanDonate,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIGuildBtn,       RPTrigerId.GuildCanRewardDonate,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIGuildBtn,       RPTrigerId.GuildBossCanChallenge,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIGuildBtn,       RPTrigerId.GuildHaveNewApplyCheck,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.GuildMainUIDonateEnterBtn,         RPTrigerId.GuildCanDonate,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.GuildMainUIDonateEnterBtn,       RPTrigerId.GuildCanRewardDonate,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.GuildMainUIItemDonateBtn,         RPTrigerId.GuildCanDonate,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.GuildMainUIBossEnterBtn,      RPTrigerId.GuildBossCanChallenge,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.GuildBossUIChallengeBtn,         RPTrigerId.GuildBossCanChallenge, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.GuildMainUIManagerBtn,         RPTrigerId.GuildHaveNewApplyCheck, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.GuildManagerUIApplyTab,         RPTrigerId.GuildHaveNewApplyCheck, RPRemoveType.ByData, true),

            // 爬塔
            new RPMappingCfgData(RPListenerId.MainUIInstanceBtn, RPTrigerId.TowerCanChallenge, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.InstanceUITowerBtn, RPTrigerId.TowerCanChallenge, RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.TowerUIChallengeBtn, RPTrigerId.TowerCanChallenge, RPRemoveType.ByData, true),

            //活动
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn,       RPTrigerId.ActivitySevenLoginCanReceive,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn,       RPTrigerId.ActivitySevenTaskCanReceive,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn,       RPTrigerId.ActivityNewPlayerGift,   RPRemoveType.ByShow, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn,       RPTrigerId.ActivitySevenTaskScoreCanReceive,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn,       RPTrigerId.ActivitySevenTaskGiftCanReceive,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn,       RPTrigerId.ActivitySevenTaskDayCanReceive,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIActivityBtn,       RPTrigerId.ActivitySevenLoginCanReceive,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIActivityBtn,       RPTrigerId.ActivitySevenTaskCanReceive,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIActivityBtn,       RPTrigerId.ActivityNewPlayerGift,   RPRemoveType.ByShow, true),
            new RPMappingCfgData(RPListenerId.MainUIActivityBtn,       RPTrigerId.ActivitySevenTaskScoreCanReceive,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIActivityBtn,       RPTrigerId.ActivitySevenTaskGiftCanReceive,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIActivityBtn,       RPTrigerId.ActivitySevenTaskDayCanReceive,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ActivitySevenLoginBtn,       RPTrigerId.ActivitySevenLoginCanReceive,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ActivitySevenTaskBtn,       RPTrigerId.ActivitySevenTaskCanReceive,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ActivitySevenTaskBtn,       RPTrigerId.ActivitySevenTaskScoreCanReceive,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ActivitySevenTaskBtn,       RPTrigerId.ActivitySevenTaskDayCanReceive,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ActivitySevenTaskBtn,       RPTrigerId.ActivitySevenTaskGiftCanReceive,   RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.ActivityNewPlayerGift,       RPTrigerId.ActivityNewPlayerGift,   RPRemoveType.ByShow, true),

            //技能
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn,       RPTrigerId.SkillCanUpgrade,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn,       RPTrigerId.SkillIllCanUpgrade,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn,       RPTrigerId.SkillSummonCanAds,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn,       RPTrigerId.SkillSummonCanFree,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn,       RPTrigerId.SkillSummonCanTen,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn,       RPTrigerId.SkillSummonCanReward,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUISkillBtn,       RPTrigerId.SkillCanUpgrade,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUISkillBtn,       RPTrigerId.SkillIllCanUpgrade,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUISkillBtn,       RPTrigerId.SkillSummonCanAds,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUISkillBtn,       RPTrigerId.SkillSummonCanFree,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUISkillBtn,       RPTrigerId.SkillSummonCanTen,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUISkillBtn,       RPTrigerId.SkillSummonCanReward,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.TagSkillBagBtn,       RPTrigerId.SkillCanUpgrade,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.SkillUpgradeAllBtn,       RPTrigerId.SkillCanUpgrade,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.TagSkillIllBtn,       RPTrigerId.SkillIllCanUpgrade,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.TagSkillSummonBtn,       RPTrigerId.SkillSummonCanAds,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.TagSkillSummonBtn,       RPTrigerId.SkillSummonCanFree,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.TagSkillSummonBtn,       RPTrigerId.SkillSummonCanTen,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.TagSkillSummonBtn,       RPTrigerId.SkillSummonCanReward,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.SkillSummonAdsBtn,       RPTrigerId.SkillSummonCanAds,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.SkillSummonFreeBtn,       RPTrigerId.SkillSummonCanFree,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.SkillSummonTenBtn,       RPTrigerId.SkillSummonCanTen,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.SkillSummonRewardBtn,       RPTrigerId.SkillSummonCanReward,      RPRemoveType.ByData, true),
            
            //任务
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn,       RPTrigerId.DailyTaskCanReceive,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIRoleBtn,       RPTrigerId.DailyTaskCanProgressReceive,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.DailyTaskBtn,       RPTrigerId.DailyTaskCanReceive,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.DailyTaskBtn,       RPTrigerId.DailyTaskCanProgressReceive,      RPRemoveType.ByData, true),
            
            new RPMappingCfgData(RPListenerId.HangUpBtn,       RPTrigerId.HangupCanReceive,      RPRemoveType.ByData, true),
            
            new RPMappingCfgData(RPListenerId.MainUIPlayerAdvanceBtn,       RPTrigerId.PlayerAdvanceCanStage,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIPlayerAdvanceBtn,       RPTrigerId.PlayerAdvanceCanUseItem,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.MainUIPlayerAdvanceBtn,       RPTrigerId.PlayerAdvanceExpLimit,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.PlayerAdvanceUIBtn,       RPTrigerId.PlayerAdvanceCanStage,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.PlayerAdvanceUIBtn,       RPTrigerId.PlayerAdvanceCanUseItem,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.PlayerAdvanceUIBtn,       RPTrigerId.PlayerAdvanceExpLimit,      RPRemoveType.ByData, true),
            new RPMappingCfgData(RPListenerId.PlayerAdvanceCanUseBtn,       RPTrigerId.PlayerAdvanceCanUseItem,      RPRemoveType.ByData, true),
        };


        public RedPointType GetRedTypeByListenerId(RPListenerId listenerId)
        {
            return RedPointType.Red;
        }

        public List<RPMappingCfgData> GetMapConfigsByTriggerId(RPTrigerId _triggerID)
        {
            if (TriggrtMaps == null)
            {
                TriggrtMaps = new Dictionary<int, List<RPMappingCfgData>>();
                foreach (var data in MapConfigs)
                {
                    int triggerId = (int)data.TrigerId;
                    List<RPMappingCfgData> list = null;
                    if (TriggrtMaps.ContainsKey(triggerId))
                    {
                        list = TriggrtMaps[triggerId];
                    }
                    else
                    {
                        list = new List<RPMappingCfgData>();
                        TriggrtMaps.Add(triggerId, list);
                    }
                    list.Add(data);
                }
            }
            int triggerID = (int)_triggerID;
            if (!TriggrtMaps.ContainsKey(triggerID))
            {
                RELog.LogWarning(" GetMapConfigsByTriggerId error triggerID = " + triggerID);
                return null;
            }
            return TriggrtMaps[triggerID];
        }
    }
}
