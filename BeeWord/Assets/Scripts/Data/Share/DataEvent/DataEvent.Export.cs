using SP.Base;
using Slot.Config;

namespace Slot.Data
{
    /// <summary>
    /// 对外提供的事件
    /// </summary>
    public static partial class DataEvent
    {
        public static EventContainer<PopupGiftEventType> PopupGiftContainer = new EventContainer<PopupGiftEventType>();  // 弹窗礼包事件
        public static EventContainer<ItemEventType> ItemContainer = new EventContainer<ItemEventType>();  // 物品事件
        public static EventContainer<PayEventType> PayContainer = new EventContainer<PayEventType>();  // 支付事件
        public static EventContainer<FunctionType> ModuleContainer = new EventContainer<FunctionType>();  // 功能开始事件
        public static EventContainer<TimeEventType> TimeContainer = new EventContainer<TimeEventType>();  // 时间事件
        public static EventContainer<GMEventDataType> GMContainer = new EventContainer<GMEventDataType>(); // GMs事件
        public static EventContainer<RPListenerId> RedPointContainer = new EventContainer<RPListenerId>(); // 红点事件
        public static EventContainer<AllActivityEventType> AllActivityContainer = new EventContainer<AllActivityEventType>();  // 活动汇总事件 
        public static EventContainer<MainHeroDataType> MainHeroContainer = new EventContainer<MainHeroDataType>();
        public static EventContainer<MainDataType> MainContainer = new EventContainer<MainDataType>();
        public static EventContainer<MainSummonType> MainSummonContainer = new EventContainer<MainSummonType>();
        public static EventContainer<FunctionOpenType> FunctionOpenContainer = new EventContainer<FunctionOpenType>();
        public static EventContainer<AvatarEventType> AvatarContainer = new EventContainer<AvatarEventType>();  // 头像汇总事件
        public static EventContainer<ShopEventType> ShopContainer = new EventContainer<ShopEventType>(); // 商店事件
        public static EventContainer<GuideEventType> GuideContainer = new EventContainer<GuideEventType>(); // 引导
        public static EventContainer<SeasonEventType> SeasonContainer = new EventContainer<SeasonEventType>();  // 赛季汇总事件
        public static EventContainer<SkillEventType> SkillContainer = new EventContainer<SkillEventType>(); // 技能
        public static EventContainer<WorldBossEventType> WorldBossContainer = new EventContainer<WorldBossEventType>(); // 世界boss
        public static EventContainer<EquipEventType> EquipContainer = new EventContainer<EquipEventType>(); // 装备
        public static EventContainer<BattleHubEventType> BattleContainer = new EventContainer<BattleHubEventType>(); // 装备
        public static EventContainer<BagEventType> BagContainer = new EventContainer<BagEventType>(); // 背包
        public static EventContainer<MainTaskEventType> MainTaskContainer = new EventContainer<MainTaskEventType>();  // 主线任务事件
        public static EventContainer<GemEventType> GemContainer = new EventContainer<GemEventType>();   // 宝石
        public static EventContainer<PetEventType> PetContainer = new EventContainer<PetEventType>();   // 随从
        public static EventContainer<MapReputationEventType> MapReputationContainer = new EventContainer<MapReputationEventType>();   // 声望系统
        public static EventContainer<TitleTaskEventType> TitleTaskContainer = new EventContainer<TitleTaskEventType>();  // 称号任务事件
        public static EventContainer<ActivityEventType> ActivityTaskContainer = new EventContainer<ActivityEventType>();  // 7日活动任务事件
        public static EventContainer<GuildEventDataType> GuildContainer = new EventContainer<GuildEventDataType>();  // 公会事件
        public static EventContainer<GuildTaskEventType> GuildTaskContainer = new EventContainer<GuildTaskEventType>(); // 公会任务事件
        public static EventContainer<GuildTaskEventType> GuildDoTaskContainer = new EventContainer<GuildTaskEventType>();  // 公会任务事件
        public static EventContainer<GiftEventType> GiftLimitContainer = new EventContainer<GiftEventType>();  // 限时弹出礼包事件
        public static EventContainer<ActivityAgencyEventType> ActivityAgencyTaskContainer = new EventContainer<ActivityAgencyEventType>();  // 调查协会活动任务事件
        public static EventContainer<FossilEventType> FossilTaskContainer = new EventContainer<FossilEventType>();  // 化石系统任务事件
        public static EventContainer<HuntEventType> HuntContainer = new EventContainer<HuntEventType>();  // 狩猎事件
        public static EventContainer<SoulEventType> SoulContainer = new EventContainer<SoulEventType>();  // 龙魂事件

        public static EventContainer<AdventureEventType> AdventureContainer = new EventContainer<AdventureEventType>();  // 冒险事件
        public static EventContainer<DailyTaskEventType> DailyTaskContainer = new EventContainer<DailyTaskEventType>();  // 日常任务事件

        private static void RemoveExportListener()
        {
            ItemContainer.RemoveAllListeners();
            PayContainer.RemoveAllListeners();
            ModuleContainer.RemoveAllListeners();
            TimeContainer.RemoveAllListeners();
            GMContainer.RemoveAllListeners();
            RedPointContainer.RemoveAllListeners();
            AllActivityContainer.RemoveAllListeners();
            MainContainer.RemoveAllListeners();
            FunctionOpenContainer.RemoveAllListeners();
            ShopContainer.RemoveAllListeners();
            PopupGiftContainer.RemoveAllListeners();
            MainHeroContainer.RemoveAllListeners();
            GuideContainer.RemoveAllListeners();
            AvatarContainer.RemoveAllListeners();
            SeasonContainer.RemoveAllListeners();
            MainSummonContainer.RemoveAllListeners();
            SkillContainer.RemoveAllListeners();
            WorldBossContainer.RemoveAllListeners();
            BattleContainer.RemoveAllListeners();
            BattleContainer.RemoveAllListeners();
            MainTaskContainer.RemoveAllListeners();
            GemContainer.RemoveAllListeners();
            PetContainer.RemoveAllListeners();
            MapReputationContainer.RemoveAllListeners();
            TitleTaskContainer.RemoveAllListeners();
            ActivityTaskContainer.RemoveAllListeners();
            GuildContainer.RemoveAllListeners();
            GuildTaskContainer.RemoveAllListeners();
            GuildDoTaskContainer.RemoveAllListeners();
            GiftLimitContainer.RemoveAllListeners();
            ActivityAgencyTaskContainer.RemoveAllListeners();
            FossilTaskContainer.RemoveAllListeners();
            HuntContainer.RemoveAllListeners();
            SoulContainer.RemoveAllListeners();

            AdventureContainer.RemoveAllListeners();
            DailyTaskContainer.RemoveAllListeners();
        }
    }
}