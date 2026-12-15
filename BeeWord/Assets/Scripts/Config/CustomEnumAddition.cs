/// <summary>
/// 补充CustomEnum
/// 策划表格不喜欢配枚举的地方
/// 由我们手写添加
/// </summary>

namespace Slot.Config
{
    public enum ActivityType
    {
        None = 0,
        /// <summary>赛季通行证</summary>
        SeasonBattlePass = 1,
        Seven = 2, // 七日活动
        /// <summary>英雄礼包</summary>
        HeroPackage = 3,
        /// <summary>首充</summary>
        FirstCharge = 4,
        Guards = 5, //矿脉争夺战
        ///// <summary>新人活动</summary>
        //NewSign = 6,
        GlyphsSummon = 6, // 图腾召唤达标活动
        PetSummon = 7, // 随从召唤达标活动
        Shadow = 8, //魔影地牢
        AgencyClue = 8, // 调查协会
        FossilSummon = 9, // 化石召唤达标活动
        Secret = 10, // 秘石召唤活动(心愿召唤)
        SummonStandard = 11, // 召唤达标活动(循环活动)
        Castle = 12, // 古堡争夺战活动
        Optional = 13, // 特惠自选礼包活动
        Turkey = 14, // 感恩节活动
        LuckyEgg = 15, // 累充活动
        Rebate = 16, // 超级返利活动
    }

    public enum ItemShowType
    {
        NormalItem = 1, // 普通道具
        PassSkillBook = 4, // 被动技能书
        PartnerFrag = 5, // 随从碎片
        RandomChest = 6, // 随机宝箱
        Gem = 7, // 宝石
        Shell = 8, // 贝壳
        Prestige = 9, // 声望
        FossilShadow = 10, // 化石碎片
        SelectPartner = 11,//自选随从
        SelectGem = 12,//自选化石
        Amulet = 1111, // 护符
    }

    public enum SkillType
    {
        Active = 1,//主动
        Passive = 2,//被动
    }

    public enum BattlePassType
    {
        None = 0,
        /// <summary>玩家等级</summary>
        Level = 1,
        /// <summary>玩家关卡</summary>
        Chapter = 2,
        /// <summary>爬塔</summary>
        Machine = 3,
        /// <summary>竞技场</summary>
        Arena = 4,
        /// <summary>古堡争夺战</summary>
        ActCastle = 5,
        /// <summary>祭坛</summary>
        Altar = 6,
        /// <summary>暗影地牢</summary>
        Shadow = 7,
    }

    // 装备品质
    public enum EquipQulity
    {
        General = 1, // 普通
        Excellent = 2, // 优秀
        Elite = 3, // 精英
        Epic = 4, // 史诗
        Say = 5, // 传说
        Myth = 6, // 神话
        GodForged = 7, // 神锻
        GodSend = 8, // 天赐
        Symphony = 9, // 幻彩
        Origin = 10, // 起源
        Origin1 = 11, // 起源1星
        Origin2 = 12, // 起源2星
        Origin3 = 13, // 起源3星
    }

    public enum BattleObjectState
    {
        Default,
        Idle,
        IdleSleep,
        SleepIdle,
        Walk,
        Hit,
        SkillSing,
        Attack,
        BeSprint,       //被冲刺
        Stun,
        Die,
        InSkill, //技能释放中 不能被任何动作替换
        InBorn, //出生状态中
    }

    public enum RechargeActType
    {
        /// <summary>广告特权卡</summary>
        AdCard = 1,
        /// <summary>月卡</summary>
        MonthCard = 2,
        /// <summary>玩家等级通行证</summary>
        LevelPass = 3,
        /// <summary>钻石礼包</summary>
        DiamondGift = 4,
        /// <summary>每日礼包</summary>
        DailyGift = 5,
        /// <summary>每周礼包</summary>
        WeekGift = 6,
        /// <summary>新人礼包</summary>
        NewSignGift = 7,
        /// <summary>首充礼包</summary>
        FirstRecharge = 11,
        /// <summary>玩家关卡通行证</summary>
        ChapterPass = 12,
        /// <summary>玩家爬塔通行证</summary>
        MachinePass = 13,
        /// <summary>玩家竞技场通行证</summary>
        ArenaPass = 14,
        ActAgencyOrder = 27, // 调查协会调查令
        Hunting = 29,   //狩猎特权。
        ActCastleOrder = 33, // 古堡争夺战
        /// <summary>祭坛通行证</summary>
        AltarPass = 37,
        /// <summary>暗影地牢通行证</summary>
        ShadowPass = 38,
    }

    public enum HelpInfoType
    {
        Equip = 1,
        Talent = 2,
        Arena = 3, // 竞技场
        Weapon = 4, // 武器
        SkillUpgrade = 5, //技能养成
        SkillIll = 6, //技能图鉴
        WorldBoss = 7, // 世界boss
        SevenLogin = 8, // 七日签到
        SevenTask = 9, // 七日任务
        Guild = 10, // 联盟
        GuildBoss = 11, // 联盟boss
        Tower = 12, // 爬塔
    }

    /// <summary>
    /// 界面跳转类型
    /// </summary>
    public enum SkipUIType
    {
        //商店
        Shop = 1,
        //装备
        Equip = 2,
        //EquipStrengthen = 3,
        //打开工坊
        Workshop = 4,
        //深海探险。
        MainBattle = 5,
        RuinBoss = 6,
        //试练塔
        TowerBattle = 7,
        //挂机奖励
        HangUpReward = 8,
        //试练塔-宝石塔
        TowerBattle1 = 11,
        TowerBattle2 = 12,
        Partner = 13,
        //装备部件强化
        EquipSlotUP = 17,
        //任务支线
        TaskCase = 18,
        MainChapter = 20,
        Skill = 21,
        Task = 22,
        //声望商店
        Arena = 23,
        Glyphs = 24, // 图腾功能
        Guild = 30, // 公会跳转TODO
        HangUP = 33,
        TalentPass = 35,
        Forge = 40, // 祭坛升级界面
        TopArena = 46, // 巅峰竞技场
    }

    /// <summary>
    /// 装备穿戴部位类型
    /// </summary>
    public enum EquipSlotType
    {

        weapon = 1, // 武器
        helmet = 2, // 头盔
        clothing = 3, // 衣服
        pauldrons = 4, // 肩甲
        gloves = 5, // 护腕
        belt = 6,  //腰带
        pants = 7, // 裤子
        shoe = 8, // 鞋子
        necklace = 9, // 项链
        ring = 10, // 戒子

    }

    /// <summary>
    /// 装备大类
    /// </summary>
    public enum EquipType
    {
        /// <summary>板甲</summary>
        PlateArmor = 1,
        /// <summary>剑</summary>
        Sword = 2,
        /// <summary>盾</summary>
        Shield = 3,
        /// <summary>斧</summary>
        Axe = 4,
        /// <summary>匕首</summary>
        Knife = 5,
        /// <summary>手表</summary>
        Watch = 6,
        /// <summary>配重</summary>
        Weight = 7,
        /// <summary>配件</summary>
        Accessory = 8,
    }

    /// <summary>
    /// 装备细分类型
    /// </summary>
    public enum EquipSubType
    {
        /// <summary>面罩</summary>
        Mask = 1,
        /// <summary>气瓶</summary>
        AirTank = 2,
        /// <summary>衣服</summary>
        Cloth = 3,
        /// <summary>手套</summary>
        Glove = 4,
        /// <summary>鞋</summary>
        Shoes = 5,
        /// <summary>剑</summary>
        Sword = 6,
        /// <summary>盾</summary>
        Shield = 7,
        /// <summary>斧</summary>
        Axe = 8,
        /// <summary>匕首</summary>
        Knife = 9,
        /// <summary>手表</summary>
        Watch = 10,
        /// <summary>配重</summary>
        Weight = 11,
        /// <summary>配件</summary>
        Accessory = 12,
    }

    /// <summary>
    /// 职业类型
    /// </summary>
    public enum ProfessionType
    {
        /// <summary>战士</summary>
        Warrior = 1,
    }

    /// <summary>
    /// 礼包类型
    /// </summary>
    public enum PackageType
    {
        /// <summary>每日礼包</summary>
        Daily = 1,
        /// <summary>每周礼包</summary>
        Week = 2,
        /// <summary>新人礼包</summary>
        NewPlayer = 3,
    }

    public enum PackageRuleType
    {
        DailyGift = 1, // 新人礼包
        WeekGift = 2, // 日礼包
        NewPlayerGift = 3, // 弹窗礼包
        ActSevenGift = 4, // 7日活动礼包
        ActGlyphsSummonGift = 5, // 图腾召唤活动礼包
        ActPetSummonGift = 6, // 随从召唤活动礼包
        GuildPVPGift = 7, // 公会大乱斗礼包
        ActAgencyGift = 8, // 调查协会派对礼包 
        ActShadowGift = 17, // 魔影地牢活动礼包
        ActShadowEventGift = 18, // 魔影地牢活动事件礼包
        LimitGift = 19, //限时礼包
        ActFossilSummonGift = 20, // 化石召唤活动礼包
        ActSecretGift = 21, // 心愿召唤（秘石祈愿）活动礼包
        ActSummonStandard = 22, // 召唤达标活动礼包
        ActCastleGift = 23, // 古堡争夺战
        ActOptionalGift = 24, // 自选特惠活动礼包
        ActTurkeyGift = 25, // 感恩节活动礼包
    }

    // 魔影地牢活动商店类型
    public enum ActivityShadowShopType
    {
        EventGift,
        NormalGift
    }

    public enum ShopGoodsGetType
    {
        Free = 0, // 免费
        WatchAds = -1, // 看广告
        Diamond = -2, // 钻石
        Money = 999
    }

    /// <summary>
    /// 礼包同步类型（服务器定义的，与PackageType不是一个东西）
    /// </summary>
    public enum GiftSyncType
    {
        None = 0,
        /// <summary>每日礼包</summary>
        Daily = 1,
        /// <summary>每周礼包</summary>
        Week = 2,
        /// <summary>钻石礼包</summary>
        Diamond = 3,
        /// <summary>新人礼包</summary>
        NewPlayer = 4,
    }

    /// <summary>月卡类型</summary>
    public enum MonthCardType
    {
        /// <summary>普通</summary>
        Normal = 1,
        /// <summary>永久</summary>
        Forever = 2,
        /// <summary>可叠加</summary>
        Stackable = 3,
    }

    /// <summary>
    /// 商店类型
    /// </summary>
    public enum ShopType
    {
        //杂货商店
        Grocery = 1,
        // 公会商店
        Guild = 2,
        //竞技商店
        Arena = 3,
    }

    /// <summary>
    /// 商店商品支付方式
    /// </summary>
    public enum ShopPaymentMode
    {
        Ads = -1, //广告
        Free = 0, //免费
        Gold = 1, //金币
        Diamond = 2, //钻石
        RelicBadge = 4, // 遗迹徽章
        DungeonItem = 6, // 挑战券
        GuildContribId = 21, // 联盟贡献币
        ArenaCoin = 29, //竞技币
    }


    public enum FunctionType
    {
        // new
        None = 0,
        BattleSpeedx2 = 1, // 战斗2倍速
        BattleSpeedx3 = 2, // 战斗3倍速
        Chat = 3,       //发言
        FormationSlot1 = 4,//冒险布阵占位1
        FormationSlot2 = 5,//冒险布阵占位2
        // Arena = 4, // 竞技场
        // Weapon = 5, // 专武
        Arena = 999, // 竞技场
        Weapon = 998, // 专武
        // Equip = 6,      //装备
        WorldBoss = 7,  // 世界boss
        Title = 8,     // 称号
        Talent = 9, // 天赋
        Guild = 10, // 公会
        Tower = 11, // 爬塔
        AutoBattle = 6, // 自动战斗
        Shop = 13, // 商店
        Task = 14, // 任务
        Battle = 15, // 战斗
        HangUp = 16, // 挂机
        Skill = 17, // 技能
        Adventure = 18, // 冒险
        Pass1Skill = 36,
        Pass2Skill = 37,
        Pass3Skill = 38,
        MainSkill = 39,
        AutoSlot = 48, //自动锻造
        AutoSlot_2 = 49, //自动锻造_消耗两个秘银
        AutoSlot_3 = 50, //自动锻造_消耗三个秘银
        AutoSlot_4 = 51, //自动锻造_消耗四个秘银
        AutoSlot_5 = 52, //自动锻造_消耗五个秘银

        Equip = 99999,
        /*   // old    
           Shop = 1,       //商店
           BossBattle = 60,     //巨兽入侵
           TowerBattle = 70,    //试练塔
           Inventory = 100,     // 仓库 
           TowerBattle1 = 110,  //试练塔1
           Partner = 13,   //随从
           Fossil = 14,     //化石系统
           Gemstone = 15,  //宝石
           Home = 16,  //家园
           EquipStrengthen = 17, // 装备强化
           BranchTask = 18,
           WeightWorkShop = 19, // 配置工坊
           Skill = 21, //精灵龙
           Totem = 24, //图腾
           Battlex2 = 25, // 2倍速
           Battlex3 = 26, // 3倍速
           Invasion = 27, // 巨兽入侵
           Fashion = 28, // 幻化
           Mount = 29,   //坐骑
           HangUp = 33, // 挂机
           AutoSalvage = 34, // 自动打捞/主线副本普通关卡自动战斗
           TalentPassSkill = 35,   //天赋被动

           Forge = 40, // 祭坛升级界面
           Shadow = 41, // 魔影地牢
           SoulGear = 42,  //龙魂
           Hunting = 43,   //狩猎
           MainAdventure = 44, // 主页历练
           MainTown = 45, // 主页主城
           TopArena = 46, // 巅峰竞技场
           Fish = 54, // 钓鱼
           Dig = 55, // 挖矿

           Guards = 1000, // 矿脉战斗，与Function表的id无关，主要用于不受function表控制的功能跳转*/
    }

    // gem宝石类型
    public enum GemType
    {
        Sun = 1,
        Moon,
        Star,
    }

    public enum ReputationShopLimitType
    {
        Forever = 1,
        Daily,
    }

    public enum ShopState
    {
        Lock,
        Solding,
        SoldOut,
    }

    public enum AttrValueType
    {
        Number = 1, //数值
        Thousandths = 2, //千分比
    }

    // 装备部位 和 Battle里面的BattleEquipParts一致
    public enum EquipParts
    {
        Weapon = 1, // 武器
        Helmet = 2, // 头盔
        Clothing = 3, // 衣服
        Gloves = 4, // 护手/护腕/手套
        Pants = 5, // 裤子
        Shoes = 6, // 鞋子


        //
        // // 后面本项目不使用
        // Necklace = 7, // 项链
        // Ring = 8, // 戒指
        // Brooch = 9, // 胸针
        // Belt = 10, // 腰带
        // Pauldrons = 11, // 肩甲
    }

    // 装备派系
    public enum EquipJob
    {
        Saint = 1, // 圣徒
        Shadow = 2, // 幽影
        Hunter = 3, // 猎人
    }

    // 装备产出类型
    public enum EquipFashionType
    {
        Normal = 1, // 普通掉落装备
        Reward = 2, // 通过活动产出投放的装备类型
    }

    public enum ShowAttrArrow
    {
        None, // 不显示箭头
        Up, // 向上的箭头
        Down // 向下的箭头
    }

    public enum CommonTipsType
    {
        NormalTip = 1,
        SellEquip = 2, // 卖装备
        ForgeQuickFinish = 3, // 锻造台使用钻石快速完成
        TalentPointReset = 4, // 天赋点重置
        ArenaChallenge = 5, // 竞技场挑战
        WearTitle = 6, // 穿戴称号




        // old
        InvasionSweepTips = 2, // 恶魔入侵扫荡按钮
        InvasionAdTips = 3, // 恶魔入侵看广告提示
        TowerSweep = 4, // 试练塔扫荡
        SummonRefresh = 5, //召唤刷新
        GemAmuletWearedTip = 6, // 宝石护符二次弹窗提示
        GemSelectHopeIdTip = 7, // 宝石未选心愿宝石
        GemSummonRefreshTip = 8, // 宝石未召唤直接刷新
    }

    // 任务类型
    public enum MainTaskType
    {
        PassChapterTask = 1, // 主线冒险通过X-X
        CombineEquipment = 2, // 合成装备X次
        CombineEquipmentByQlt = 3, //合成N品质装备X次
        KillMonsterTask = 4, // 击败X个怪物
        UpgradeEquipment = 5, //升级装备X次
        UpgradeEquipmentByQlt = 6, //升级N品质装备X次
        CharacterLevelTask = 7, // 角色阶级达到X
        // CostPowerTask = 3, // 消耗X点体力
        // CostForgeCoinTask = 4, // 消耗X个扭蛋币
        // SellEquipTask = 5, // 出售x件装备
        // SellEquipGetGoldTask = 6, // 通过出售装备获得X金币
        // CharacterLevelTask = 7, // 角色达到X级
        // SummonSkillTimesTask = 8, // 召唤技能X次
        // SkillUpgradeTimesTask = 9, // 技能升级X次
        // SummonWeaponTimesTask = 10, // 召唤专武X次
        // ForgeLevelTask = 11, // 扭蛋机等级达到X级
        // GetHangUpRewardTask = 12, //领取挂机奖励X次
        // TalentTreeUpgradeTask = 13, // 果树属性培育X次
        // GuildDonateTask = 14, // 联盟捐献X次
        // GuildBossChallengeTask = 15, // 公会boss挑战X次
        // ArenaChallengeTimesTask = 16, // 竞技场挑战X次
        // TowerChallengeTimesTask = 17, // 巴别塔挑战或扫荡X次
        // WorldBossChallengeTimesTask = 18, // 世界Boss挑战X次
    }

    public enum DailyTaskType
    {
        SoldEquipTimesTask = 1, // 出售X件装备备
        ArenaChallengeTimesTask = 2, // 竞技场挑战X次---
        WorldBossChallengeTimesTask = 3, // 世界Boss挑战X次---
        GuildDonateTask = 4, // 联盟捐献1次---
        TowerChallengeTimesTask = 5, // 巴别塔挑战或扫荡X次
        MainChapterKillTask = 6, // 主线冒险击败X只怪物
        SummonSkillTimesTask = 7, // 召唤技能X次---
        SummonWeaponTimesTask = 8, // 召唤专武X次---
        GetHangUpRewardTask = 9, // 领取挂机奖励X次---
        CostPowerTask = 10, // 消耗X点体力---
        ShopBuyTimesTask = 11, // 任意商店购买商品X次
    }

    // 称号任务类型
    public enum TitleTaskType
    {
        CharacterLevelTask = 1, // 角色等级提升至X级
        ForgeLevelTask = 2, // 扭蛋机升至X级
        AnyNumSkillLevelTask = 3, // 任意N个技能达到x级
        OneSkillBookLevelTask = 4, // 任意技能图鉴达到x级
        OneWeaponLevelTask = 5, // 任意专武达到x级
        PassChapterTask = 6, // 冒险通过第X章
        TalentTreeLevelTask = 7, // 果树达到x级
        WeaponTotalLevelTask = 8, // 专武总等级达到x级
    }

    // 7日活动任务类型
    public enum ActivityTaskType
    {
        TotalLoginTask = 1, // 累计登录X天
        CharacterLevelTask = 2, // 角色达到X级-------
        PassChapterTask = 3, // 主线冒险通过X-X------
        CostPowerTask = 4, // 消耗X点体力------
        SummonSkillTimesTask = 5, // 抽取技能X次-------
        SkillUpgradeTimesTask = 6, // 技能升级X次------
        WorldBossChallengeTimesTask = 7, // 世界boss挑战X次
        SummonWeaponTimesTask = 8, // 订购专武X次
        WeaponAllLevelTask = 9, // 专武总等级达到X级
        CostForgeCoinTask = 10, // 消耗X个扭蛋币
        ForgeLevelTask = 11, // 扭蛋机升至X级-------
        GetHangUpRewardTask = 12, //领取挂机奖励X次
        TalentTreeLevelTask = 13, // 果树达到x级
        GuildDonateTask = 14, // 公会捐献X次
        GuildBossChallengeTask = 15, // 公会boss挑战X次
        ArenaChallengeTimesTask = 16, // 竞技场挑战X次
        TowerChallengeTimesTask = 17, // 巴别塔挑战或扫荡X次
    }

    // 调查协会任务类型
    public enum ActivityAgencyTaskType
    {
        CostItem17Num = 1, // 消耗X个古龙之核道具 itemId = 17
        KillMonsterTask = 2, // 在主线副本击败x个怪物
        SellEquipTask = 3, // 出售x件装备（分解多少件装备）
        EquipStrengthTimesTask = 4, // 装备强化X次
        ArenaChallengeTimesTask = 5, // 竞技场战斗X次
        TowerChallengeTimesTask = 6, // 试炼塔挑战(扫荡)X次
        InvasionChallengeTimesTask = 7, // 巨兽入侵挑战(扫荡)X次
        ActShadowCostPower = 8, // 参与魔影地牢，消耗X点体力
        SummonPetTimesTask = 9, // 召唤随从X次
        PetUpgradeTimesTask = 10, // 随从升级多少次
        PetUpStarTimesTask = 11, // 随从升星多少次
        SummonGlysTimesTask = 12,  // 图腾抽取X次
        MountUpgradeTimesTask = 13, // 坐骑升级X次
        BuildGuildTimesTask = 14, // 建设公会X次
        BuyShopTimesTask = 15, // 在商店内购买任意商品X次
    }

    // 任务状态
    public enum TaskState
    {
        NoGet, // 未领取
        Undone, // 未完成
        Got, // 已经领取
    }

    // 任务检查类型
    public enum MainTaskCheckType
    {
        Type1 = 0, // 不累计计算任务进度，每次获得任务时候才开始计算
        Type2 = 1, // 记录进度，可以提前完成
        Type3 = 2, // 获取当前值进行比较
    }

    //手指展示类型
    public enum GuideFingerType
    {
        None = 0, // 不显示手指
        Click = 1, // 点击
        HorizontalSwipe = 2, // 左右滑动
        VerticalSwipeToFirstSlot = 3, // 上下滑动到第一个槽位
        VerticalSwipeToSecondSlot = 4, // 上下滑动到第二个槽位
        VerticalSwipeToThirdSlot = 5, // 上下滑动到第三个槽位
        VerticalSwipe = 6, // 上下滑动 支持上到下和下到上
        DotweenSwipe = 999, // 滑动受到DOTween控制
    }

    public enum GuideGroupType
    {
        EnterGame = 1, // 首次进入游戏的强制引导
        FirstWearEquip = 2, // 首次穿戴装备
        ChallengeBoss = 3, // 即将挑战boss关卡(1-3)
        PassedBossWin = 4, // boss打过了
        PetFunctionUnLock = 5, // 随从功能解锁
        RoleUPLv = 6,       //主角升级
        OpenUI = 7,         //界面打开的时候判断是否触发过
    }


    public enum GuildJoinType //公会加入类型
    {
        Direct = 0, //直接加入
        Apply = 1, //申请加入
    }

    public enum GuildApplyType //申请加入公会类型
    {
        Apply = 1, // 申请
        Revoke = 2, // 撤回
    }

    public enum GuildDonationType //公会签到类型(捐献类型)
    {
        Item = 1, // 道具捐献
        Diamond = 2, // 2钻石捐赠
    }

    public enum GuildSeasonState //公会赛季状态
    {
        Battle = 1, //战斗期
        Settle = 2, //结算期
        Off = 3, //修赛期
    }

    public enum GuildPVPState //公会乱斗状态
    {
        Over = 1, //结束
        SignUp = 2, //报名期
        Battle = 3, //战斗期
        Result = 4, //结算期
        Lock = 5, //功能未解锁（等待期）
    }


    public enum OnlineType //公会在线离线状态
    {
        Online = 0, //在线
        Offline = 1, //离线
    }

    public enum GuildPos //公会职位
    {
        President = 1, //会长
        VicePresident = 2, //副会长
        Member = 4, //普通成员
    }

    public enum GuildContributionType
    {
        Day, //今日贡献
        Week, //本周贡献
    }

    /// <summary>
    /// 公会事件
    /// </summary>
    public enum GuildEventDataType
    {
        RefreshSeasonTime, // 刷新倒计时
        SeasonEnd, // 赛季结束
        SeasonSettle, //赛季进入结算
        RemoveSelfHelp, // 移除自己的帮助数据
        GuildPVPSignUpSuccess, // 公会乱斗报名成功
    }

    /// <summary>
    /// 公会任务事件类型
    /// </summary>
    public enum GuildTaskEventType
    {
        DoTask, // 做任务
        NewTask, // 新任务
        TaskNumRefresh, // 任务进度刷新
    }

    // 任务类型
    public enum GuildTaskType
    {
        ArenaTask = 1, // 进行X次竞技场挑战
        ArenaWinTask = 2, // 竞技场挑战胜利x次
        SummonArtifactTask = 3, // 召唤x次神器
        TowerTask = 4, // 元素塔挑战x次
        GetElvesTask = 5, // 孵化精灵X次
        ElvesFusionTask = 6, // 合成精灵X次
        StrengthEquipTask = 7, // 强化X件装备
        WingTask = 8, // 强化翅膀x次
        RefreshArtifactTask = 9, // 神器刷新X次
        UpgradeArtifactTask = 10, // 神器升级X次
        StoneRefiningTask = 11, // 秘石炼造X次
        StoneUpStarTask = 12, // 秘石升星X次
        DigGemCountTask = 13, // 寻宝X次
        GemorbPureTimeTask = 14, // 宝珠净化X次；免费净化和消耗道具净化都记录进度，接取任务时才开始计算
        StarSignSummonTask = 15, // 观星X次;广告观星和消耗道具观星都记录进度，接取任务时才开始计算
        StarSignUpStarTask = 16, // 星座卡升星X次  任务判定条件：接取任务时才开始计算
    }

    // 任务状态
    public enum GuildTaskState
    {
        NotDone, // 未完成
        CanGet, // 未领取
        Got, // 已经领取
    }

    public enum GuildMainTabType
    {
        None,
        Guild,
        Boss,
        League,
        PVP
    }

    public enum GuildPVPMatchType
    {
        Free = 1,
        UseItem = 2
    }

    /// <summary>调查协会调查令奖励领取状态</summary>
    public enum ActAgencyRewardState
    {
        NotArrive,
        CanGet,
        GotNormal,
        GotVip  // 领取完所有奖励（包括付费奖励）
    }


    /// <summary>
    /// 做任务的类型
    /// </summary>
    public enum DoTaskType
    {
        ForgeTask = 1, // 锻造装备X次
        ArenaTask = 2, // 挑战竞技场X次
        TowerWorldBossTask = 3, // 挑战世界Boss X次
        NormalShopBuy = 4, // 杂货商店内购买商品X次(包含广告商品；批量购买需要批量计算)
        ElvesFusionTask = 5, // 合成精灵X次
        StoneRefiningTask = 6, // 秘石炼造X次
        DigGemCountTask = 7, // 寻宝X次
        ScarletPassTask = 8, // 通关猩红回廊X次(通关=通过所有层)
        ScarletOpenBoxTask = 9, // 开启猩红回廊宝箱X个(领取宝箱之后才计数)
        UpgradeArtifactTask = 10, // 神器升级X次
        TowerTask = 11, // 元素塔挑战x次/?禁忌尖塔？？
        BuildGuildTask = 12, // 建设公会X次
        RefreshArtifactTask = 13, // 神器刷新X次
    }

    public enum MarkEnum
    {
        Pvp,
        Pve,
        FlagPvp,
        FlagPve,
    }

    // 被动属性生效任务类型
    public enum FossilTaskType
    {
        TowerChallengeTask = 1, // 每参与1次试炼塔(挑战、扫荡)
        ArenaChallengeTask = 2, // 每参与1次竞技场(不论输赢)
        GuildBossChallengeTask = 3, // 每挑战1次公会Boss
        MainChapterBossChallengeTask = 4, // 每挑战1次主线Boss(不论输赢)
        ShadowChallengeTask = 5, // 每参与1次魔影地牢战斗后（不论输赢 包括协助挑战）
        InvasionChallengeTask = 6, // 每挑战1次巨兽入侵（不论输赢 包括扫荡）
        GuildPVPChallengeTask = 7, // 每挑战1次公会乱斗(不论输赢)
    }

    // 召唤道具使用类型
    public enum SummonUseType
    {
        Free = 1, // 免费抽卡
        Ad = 2, // 广告抽卡
        Item = 3, // 道具抽卡
        Diamond = 4, // 钻石抽卡
    }

    // 抽卡召唤类型
    public enum SummonType
    {
        SummonOne = 1,
        SummonTen = 2,
        SummonAd = 3,
        SummonFree = 4,


        // New  对应SummonGacha配置表id
        Skill = 101, // 技能召唤
        Weapon = 301 // 武器召唤
    }

    //雕像解锁类型枚举
    public enum HuntStatueUnlockType
    {
        None = 0,
        Lv = 1,          //玩家等级达到X
        MainLevel = 2,    //通过主线关卡XX-XX
        ArenaFight = 3,   //竞技场战斗X次
        TowerFight = 4, //试炼塔战斗X次
        Hunting = 5,    //累计狩猎X次
        StatueLv = 6,   //雕像总等级达到X级
        StatueItem = 7, //使用X个x雕像碎片
    }

    // 随从界面子页签类型
    public enum PetTagType
    {
        Main,
        Summon,
        Book
    }

    // 召唤达标活动子类型
    public enum ActSummonSubType
    {
        Fossil = 15, // 对应的是活动配置表ID
        Glyphs = 16,
        Pet = 17
    }


    // 古堡争夺战古堡类型,对应配置表id
    public enum ActivityCastleType
    {
        Master = 1, // 大师古堡
        Hero = 2, // 英雄古堡
        Legend = 3, // 传奇古堡
        Dominate = 4, // 主宰古堡
        Supreme = 5, // 至尊古堡
    }

    public enum ActCastleJoinServerCode // 加入古堡服务器返回的状态码
    {
        Guard = 4, // 挑战守卫
        Match = 5 // 匹配玩家
    }

    public enum ToparenaRewadType //巅峰竞技场奖励界面类型
    {
        Daily = 1, // 日常奖励
        Season = 2, // 赛季奖励
    }

    /// <summary>
    /// 普通商店类型，用于区分NormalShopCfg配置
    /// </summary>
    public enum NormalShopType
    {
        None,

        /// <summary>
        /// 猩红商店 == 1
        /// </summary>
        ScarletShop,

        /// <summary>
        /// 感恩节活动商店 == 2
        /// </summary>
        TurkeyShop,
        /// <summary>
        /// 超级返利活动商店 == 3
        /// </summary>
        RebateShop
    }

    // 随从界面子页签类型
    public enum GemUITagType
    {
        Main,
        Summon,
        Amulet // 护符
    }



    public enum PlayerType //玩家本玩家、其他玩家
    {
        Self,
        Others,
        Reward, // 奖励
    }

    public enum BottomPageTag
    {
        TagRoleDefault = 0,
        TagRoleEquip = 1, // 角色界面装备页签
        TagRoleTalent = 2, // 角色天赋页签
        TagRoleWeapon = 3, // 角色武器页签


        SkillDefault = 10,
        SkillMain = 11, //技能主界面
        SkillBook = 12, //技能图鉴
        SkillSummon = 13, //技能召唤

        ShopDefault = 20,
        ShopPass = 21, // 商店通行证
        ShopMain = 22, // 商店页签
        ShopGift = 23, // 商店礼包
        ShopMonthCard = 24, // 商店月卡

        ActivityDefault = 30,
        ActivitySevenLogin = 31, //七日登录
        ActivitySevenTask = 32, //七日目标
        ActivityNewPlayerGift = 33, //新人特惠礼包

        GuildManagerDefault = 40,
        GuildManagerApply = 41, // 联盟管理审核
        GuildManagerLog = 42, // 联盟日志
        GuildManagerMember = 43, // 联盟成员

        TalentDefault = 50,
        TalentTree = 51, // 天赋树
        TalentPoint = 52, // 天赋点

        WeaponDefault = 60,
        WeaponMain = 61, // 专武
        WeaponSummon = 62, // 专武抽卡
    }

    public enum FlyIconType
    {
        Exp = 1,
        Gold = 2,
        Medal = 3
    }

    // 装备词条类型
    public enum EquipWordType
    {
        ExtAttr = 1, // 属性加成
        Skill = 2, // 技能效果
        BaseAttrAdd = 3, // 基础属性加成
    }

    // 技能派系
    public enum SkillFactionType
    {
        All = 0, //所有
        Greed = 1, //贪婪
        Rage = 2,  //暴怒
        Arrogance = 3, //傲慢
        Jealousy = 4, //嫉妒
        BingeEating = 5, //暴食
    }


    public enum SkillGaChaTyp
    {
        Free = 1, //1-使用免费次数
        Ads = 2, //2-使用广告次数
        Item = 3, //3-道具抽
        Diamond = 4, //3-钻石抽

    }

    public enum BattleSkillRefreshTyp
    {
        Free = 1, //1-使用免费次数
        Item = 2, //3-道具抽
        Ads = 3, //2-使用广告次数
        FixSkill = 4, //指定技能（GM使用）
    }

    // 竞技场阵容类型
    public enum ArenaFormModeType
    {
        Default_Mode = 0,//进攻阵容
        ATK_Mode = 1,//进攻阵容
        DEF_Mode = 2,//防御整容
    }

    // 阵容界面类型
    public enum FormationUIType
    {
        Arena, // 竞技场
        WorldBoss, // 世界boss
        GuildBoss, // 公会boss
        Adventure, // 冒险
    }

    // 竞技场阵容类型
    public enum BuyPowerType
    {
        ByItem = 0,//道具购买
        ByDiamond = 1,//钻石购买
        GoShop = 2,//去商店购买
    }

    public enum PlayerInfoType
    {
        Normal,
        Guild, // 公会
    }

    // 爬塔技能刷新类型
    public enum TowerRefreshSkillType
    {
        Free = 0, // 免费次数
        Ad = 1, // 广告
        Item = 2, // 道具
    }

}