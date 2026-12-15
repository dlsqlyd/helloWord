using System.Collections.Generic;
using SP.Base;
using Qd.Proto;
using Google.Protobuf; 

namespace Slot.Data
{
    public static partial class DataCenter
    {
        public static EventContainer<RspGameMsg> GameMsgContainer => DataEvent.GameMsgContainer;
        public static EventContainer<RspBattleMsg> BattleMsgContainer => DataEvent.BattleMsgContainer;
        public static long ServerTime { get; private set; }
        public static LoginDataHub LoginData {get;private set;} 
        public static GmDataHub GmData {get;private set;} 
        //玩家信息模块
        public static RoleDataHub RoleData {get;private set;}
        public static AvatarDataHub AvatarData { get; private set; }
        //背包数据
        public static BagDataHub BagData {get;private set;}
        public static PlayerAdvanceDataHub PlayerAdvanceData { get; private set; }
        // 活动数据
        public static AllActivityDataHub AllActivityData;
        // 装备
        public static EquipDataHub EquipData {get;private set;}
        //技能
        public static SkillDataHub SkillData;
        public static DayTimeDataHub DayTimeData { get; private set; }
        public static RedPointDataHub RedPointData { get; private set; }
        public static MailDataHub MailData { get; private set; }
        //商店
        public static ShopDataHub ShopData { get; private set; } 
        // 月卡
        public static MonthCardDataHub MonthCardData { get; private set; }
        public static GiftDataHub GiftData { get; private set; }
        // 战令
        public static WarriorDataHub WarriorData { get; private set; }
        public static PopupGiftDataHub PopupGiftData;
        //---------业务层 
        //召唤
        public static SummonDataHub SummonData {get;private set;}
        // 英雄礼包活动
        public static HeroPackageDataHub HeroPackageDataHub { get; private set; }
        //首充
        public static FirstTopUpDataHub FirstTopUpData { get; private set; }
        //章节
        public static AdventureDataHub AdventureData { get; private set; }
        public static DungeonDataHub DungeonData { get; private set; }
        //天赋
        public static TalentDataHub TalentData { get; private set; }
        // 挂机
        public static HangUpDataHub HangUpData { get; private set; }
        // 随从
        public static PetDataHub PetData { get; private set; }
        // 世界boss
        public static WorldBossDataHub WorldBossData { get; private set; }
        public static ArenaDataHub ArenaData { get; private set; } 
        public static PlayerInfoDataHub PlayerInfoData;
        //贝壳
        public static SeashellDataHub SeashellData { get; private set; } 
        public static GemDataHub GemData { get; private set; }
        public static MapReputataionDataHub ReputationData { get; private set; }
        public static FashionDataHub FashionData { get; private set; }
        public static InvasionDataHub InvasionData { get; private set; }
        public static TitleDataHub TitleData { get; private set; }
         public static GeniusDataHub GeniusData { get; private set; }
        // 任务
        public static MainTaskDataHub MainTaskData { get; private set; }
        public static DailyTaskDataHub DailyTaskData { get; private set; }
        public static ActivitySevenDataHub ActivitySevenData { get; private set; }
        public static ActivitySevenLoginDataHub SevenLoginDataHub { get; private set; }
        public static ActivityGuardsDataHub GuardData { get; private set; }
        public static ActivitySecretDataHub ActivitySecretData;
        public static MountDataHub MountData { get; private set; }
        public static ActivitySummonStandardDataHub ActivitySummonStandardData { get; private set; }
        public static GuildDataHub GuildData { get; private set; }
        public static GuildPVPDataHub GuildPVPData { get; private set; }
        public static SoulGearDataHub SoulGearData { get; private set; }
        public static ActivityShadowDataHub ActivityShadowData;
        public static ActivityAgencyClueDataHub ActivityAgencyClueData { get; private set; }
        public static GiftLimitDataHub GiftLimitData { get; private set; }
        public static FossilDataHub FossilData { get; private set; }
        public static HuntingDataHub HuntingData { get; private set; }
        public static FunctionDataHub FunctionData { get; private set; }
        public static ActivityCastleDataHub ActivityCastleData { get; private set; }
        public static ToparenaDataHub ToparenaData { get; private set; }
        public static ActivityOptionalDataHub ActivityOptionalData { get; private set; }
        public static ActivityTurkeyDataHub ActivityTurkeyData { get; private set; }
        public static ActivityLuckyEggDataHub ActivityLuckyEggData { get; private set; }
        public static ActivityRebateDataHub ActivityRebateData { get; private set; }
        // 武器
        public static WeaponDataHub WeaponData { get; private set; }
        // 爬塔
        public static TowerDataHub TowerData { get; private set; }
        public static ChapterStoryDataHub ChapterStoryData { get; private set; }


        private static List<BaseData> dataHubList = new List<BaseData>();
        private static bool created = false;

        public static void Init()
        {
            CreateData();
            InitData();
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSync, HandleSync);
        }

        private static void CreateData()
        {
            if (created)
            {
                return;
            }
            LoginData = new LoginDataHub();
            dataHubList.Add(LoginData);
            GmData = new GmDataHub();
            dataHubList.Add(GmData);
            RoleData = new RoleDataHub();
            dataHubList.Add(RoleData);
            BagData = new BagDataHub();
            dataHubList.Add(BagData);
            PlayerAdvanceData = new PlayerAdvanceDataHub();
            dataHubList.Add(PlayerAdvanceData);
            AllActivityData = new AllActivityDataHub();
            dataHubList.Add(AllActivityData);
            //GuardData = new ActivityGuardsDataHub();
            //dataHubList.Add(GuardData);
            //SummonData = new SummonDataHub();
            //dataHubList.Add(SummonData);
            DayTimeData = new DayTimeDataHub();
            dataHubList.Add(DayTimeData);
            RedPointData = new RedPointDataHub();
            dataHubList.Add(RedPointData);
            //AvatarData = new AvatarDataHub();
            //dataHubList.Add(AvatarData); 
            MailData = new MailDataHub();
            dataHubList.Add(MailData);
            ShopData = new ShopDataHub();
            dataHubList.Add(ShopData); 
            //HeroPackageDataHub = new HeroPackageDataHub();
            //dataHubList.Add(HeroPackageDataHub);
            MonthCardData = new MonthCardDataHub();
            dataHubList.Add(MonthCardData);
            GiftData = new GiftDataHub();
            dataHubList.Add(GiftData);
            WarriorData = new WarriorDataHub();
            dataHubList.Add(WarriorData);
            FirstTopUpData = new FirstTopUpDataHub();
            dataHubList.Add(FirstTopUpData);
            //PopupGiftData = new PopupGiftDataHub();
            //dataHubList.Add(PopupGiftData); 
            AdventureData = new AdventureDataHub();
            dataHubList.Add(AdventureData);
            DungeonData = new DungeonDataHub();
            dataHubList.Add(DungeonData);
            TalentData = new TalentDataHub();
            dataHubList.Add(TalentData);
            HangUpData = new HangUpDataHub();
            dataHubList.Add(HangUpData);
            //PetData = new PetDataHub();
            //dataHubList.Add(PetData);
            SkillData = new SkillDataHub();
            dataHubList.Add(SkillData);
            EquipData = new EquipDataHub();
            dataHubList.Add(EquipData);
            //SeashellData = new SeashellDataHub();
            //dataHubList.Add(SeashellData);
            //GemData = new GemDataHub();
            //dataHubList.Add(GemData);
            //ReputationData = new MapReputataionDataHub();
            //dataHubList.Add(ReputationData);
            WorldBossData = new WorldBossDataHub();
            dataHubList.Add(WorldBossData);  
            ArenaData = new ArenaDataHub();
            dataHubList.Add(ArenaData);  
            PlayerInfoData = new PlayerInfoDataHub();
            dataHubList.Add(PlayerInfoData);
            //FashionData = new FashionDataHub();
            //dataHubList.Add(FashionData);
            //InvasionData = new InvasionDataHub();
            //dataHubList.Add(InvasionData);
            TitleData = new TitleDataHub();
            dataHubList.Add(TitleData);
            MainTaskData = new MainTaskDataHub();
            dataHubList.Add(MainTaskData);
            DailyTaskData = new DailyTaskDataHub();
            dataHubList.Add(DailyTaskData);
            ActivitySevenData = new ActivitySevenDataHub();
            dataHubList.Add(ActivitySevenData);
            SevenLoginDataHub = new ActivitySevenLoginDataHub();
            dataHubList.Add(SevenLoginDataHub);
            //MountData = new MountDataHub();
            //dataHubList.Add(MountData);
            ActivitySummonStandardData = new ActivitySummonStandardDataHub();
            dataHubList.Add(ActivitySummonStandardData);
            //GeniusData = new GeniusDataHub();
            //dataHubList.Add(GeniusData);
            GuildData = new GuildDataHub();
            dataHubList.Add(GuildData);
            ChapterStoryData = new ChapterStoryDataHub();
            dataHubList.Add(ChapterStoryData);
            //GuildPVPData = new GuildPVPDataHub();
            //dataHubList.Add(GuildPVPData);
            //ActivityShadowData = new ActivityShadowDataHub();
            //dataHubList.Add(ActivityShadowData);
            //SoulGearData = new SoulGearDataHub();
            //dataHubList.Add(SoulGearData);
            //ActivityAgencyClueData = new ActivityAgencyClueDataHub();
            //dataHubList.Add(ActivityAgencyClueData);
            //ActivitySecretData = new ActivitySecretDataHub();
            //dataHubList.Add(ActivitySecretData);
            //GiftLimitData = new GiftLimitDataHub();
            //dataHubList.Add(GiftLimitData);
            //FossilData = new FossilDataHub();
            //dataHubList.Add(FossilData);
            //HuntingData = new HuntingDataHub();
            //dataHubList.Add(HuntingData);
            //FunctionData = new FunctionDataHub();
            //dataHubList.Add(FunctionData);
            //ActivityCastleData = new ActivityCastleDataHub();
            //dataHubList.Add(ActivityCastleData);
            //ToparenaData = new ToparenaDataHub();
            //dataHubList.Add(ToparenaData);
            ActivityOptionalData = new ActivityOptionalDataHub();
            dataHubList.Add(ActivityOptionalData);
            //ActivityTurkeyData = new ActivityTurkeyDataHub();
            //dataHubList.Add(ActivityTurkeyData);
            //ActivityLuckyEggData = new ActivityLuckyEggDataHub();
            //dataHubList.Add(ActivityLuckyEggData);
            //ActivityRebateData = new ActivityRebateDataHub();
            //dataHubList.Add(ActivityRebateData);
            WeaponData = new WeaponDataHub();
            dataHubList.Add(WeaponData);
            TowerData = new TowerDataHub();
            dataHubList.Add(TowerData);
            created = true;
        }

        private static void InitData()
        {
            for (int i = 0; i < dataHubList.Count; i++)
            {
                dataHubList[i].Init();
            }
        }

        private static void HandleSync(IMessage message)
        {
            var syncData = message as RspSync;
            foreach (var data in dataHubList)
            {
                data.HandleSync(syncData);
            }
            foreach (var data in dataHubList)
            {
                data.AfterSync();
            } 
        }

        public static void UpdateServerTime(long serverTime)
        {
            ServerTime = serverTime;

            DataEvent.ServerTimeContainer.TriggerEvent(ServerTimeEventType.ServerTimeUpdate, serverTime);
        }

        public static void Clear()
        {
            ClearDataHub();
            ClearStaticData();

            ServerTime = 0;
        }

        private static void ClearDataHub()
        {
            for (int i = 0; i < dataHubList.Count; i++)
            {
                dataHubList[i].Clear();
            }
        }

        private static void ClearStaticData()
        {

        }

        public class LevelData
        {
        }
    }
}