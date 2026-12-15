namespace Slot.Data
{
    public enum RedPointType
    {
        Red = 1, // 红点
        Green = 2, // 绿点
        NewPoint = 3, //new标记
        Number = 4 // 数字
    }

    public enum RPLiftType //生命周期
    {
        RealTime = 1, // 实时刷新
        OneLogin = 2, // 当前登陆展示过 就不在展示
        Oneday = 3, //当天展示过 就不在展示
    }


    public enum RPRemoveType
    {
        ByData = 1, // 数据层移除
        ByShow = 2, // 点击后移除
        ByShowNever = 3, // 点击后移除并且当前登录周期永不触发
    }

    //todo 预制体里已经映射了枚举类型，定义时不能插入，只能递增，否则会影响映射关系
    public enum RPListenerId
    {
        None = 0,
        MainUIRoleBtn = 10, // 主页角色入口按钮
        MainUIAdventureBtn = 11, // 主页冒险入口按钮
        RoleUIEquipBtn = 20, // 角色界面装备页签按钮
        RoleUIEquipForgeBtn = 21, // 角色装备界面锻造台升级按钮
        RoleUITalentBtn = 30, // 角色界面天赋页签按钮
        RoleUITalentTreeSubBtn = 31, // 天赋界面果树培育页签
        RoleUITalentPointSubBtn = 32, // 天赋界面天赋养成页签
        RoleUIWeaponBtn = 40, // 角色界面武器页签按钮
        RoleUIWeaponMainTab = 41, // 武器界面页签
        RoleUIWeaponOneKeyCombineBtn = 42, // 武器界面一键合成按钮
        RoleUIWeaponSummonTab = 43, // 武器界面召唤页签
        RoleUIWeaponSummonOneBtn = 44, // 武器召唤界面单次召唤按钮
        RoleUIWeaponSummonTenBtn = 45, // 武器召唤界面多次召唤按钮
        RoleUIWeaponSummonAdBtn = 46, // 武器召唤界面广告召唤按钮

        MainUIInstanceBtn = 50, // 主界面副本入口按钮
        InstanceUIArenaBtn = 51, // 副本界面竞技场入口
        InstanceUIWorldBossBtn = 52, // 副本界面世界boss入口
        InstanceUITowerBtn = 53, // 副本界面爬塔入口
        ArenaUIChallengeBtn = 61, // 竞技场主界面挑战按钮
        ArenaUIRewardBtn = 62, // 竞技场奖励入口按钮
        ArenaRewardUIAchievementTag = 63, // 竞技场成就奖励页签
        WorldBossUIChallengeBtn = 71, // 世界boss挑战按钮
        SettingAvatarBtn = 80, //设置界面头像
        SettingMailBtn = 81, //设置界面邮件
        SettingCustomerService = 82, //设置界面客服
        FirstTopUpBtn = 90, //首充按钮
        TitleEnterBtn = 101, // 主界面称号按钮
        TitleMainUITaskBtn = 102, // 称号界面任务按钮
        MainUIShopBtn = 110, // 主页商店入口按钮
        ShopMainUIGiftBtn = 111, // 商店主界面礼包入口按钮
        ShopGiftDailyTag = 112, // 商店礼包界面每日礼包页签
        ShopGiftWeeklyTag = 113, // 商店礼包界面每周礼包页签
        ShopMainUINormalBtn = 114, // 商店主界面普通商店入口按钮
        ShopGroceryTag = 115, // 商店杂货界面页签
        ShopMonthCardTag = 116, // 商店月卡界面页签
        ShopPassLevelTag = 117, // 商店成长通行证界面页签
        ShopPassChapterTag = 118, // 商店冒险通行证界面页签
        ShopPassMachineTag = 119, // 商店扭蛋机通行证界面页签
        ShopPassArenaTag = 120, // 商店竞技通行证界面页签
        ShopMainPassBtn = 121, // 商店主界面通行证入口按钮
        MainUIGuildBtn = 131, // 主界面联盟入口按钮
        GuildMainUIItemDonateBtn = 132, // 联盟主界面道具捐献按钮
        GuildMainUIBossEnterBtn = 133, // 联盟主界面boss入口按钮
        GuildBossUIChallengeBtn = 134, // 联盟boss界面挑战按钮
        GuildMainUIManagerBtn = 135, // 联盟主界面管理入口按钮
        GuildManagerUIApplyTab = 136, // 联盟管理界面审核页签
        GuildMainUIDonateEnterBtn = 137, // 联盟捐献入口按钮
        TowerUIChallengeBtn = 141, // 副本挑战界面挑战按钮

        MainUISkillBtn = 160, // 主界面技能养成入口
        TagSkillBagBtn = 161, // 技能界面 技能背包标签
        TagSkillIllBtn = 162, // 技能界面 图鉴标签
        TagSkillSummonBtn = 163, // 技能界面 召唤标签
        SkillSummonFreeBtn = 164, // 技能召唤 免费按钮
        SkillSummonAdsBtn = 165, // 技能召唤 广告按钮
        SkillSummonTenBtn = 166, // 技能召唤 十连抽按钮
        SkillSummonRewardBtn = 167, // 技能召唤 奖励按钮
        SkillUpgradeAllBtn = 168, // 技能界面 一键升级按钮
        
        DailyTaskBtn = 180, // 主界面每日任务入口按钮
        
        HangUpBtn = 190, // 主界面挂机入口按钮
        
        MainUIPlayerAdvanceBtn = 200, // 主界面进阶升阶按钮
        PlayerAdvanceUIBtn = 201, // 营地按钮
        PlayerAdvanceCanUseBtn = 202, //可使用魔核按钮


        MainUIActivityBtn = 800, // 主页活动入口按钮
        ActivitySevenLoginBtn = 801, // 七日签到按钮
        ActivitySevenTaskBtn = 802, // 七日活动任务按钮
        ActivityNewPlayerGift = 803, // 新人特惠礼包按钮
        // ActivitySevenTaskNormalTag = 804, // 七日活动任务普通页签
        // ActivitySevenTaskBraveTag = 805, // 七日活动任务付费页签
        // ActivitySevenTaskDay1Tag = 806, // 七日活动任务第一天页签
        // ActivitySevenTaskDay2Tag = 807, // 七日活动任务第二天页签
        // ActivitySevenTaskDay3Tag = 808, // 七日活动任务第三天页签
        // ActivitySevenTaskDay4Tag = 809, // 七日活动任务第四天页签
        // ActivitySevenTaskDay5Tag = 810, // 七日活动任务第五天页签
        // ActivitySevenTaskDay6Tag = 811, // 七日活动任务第六天页签
        // ActivitySevenTaskDay7Tag = 812, // 七日活动任务第七天页签

        MainUIHeroEquipBtn = 813, // 主页英雄装备入口
        MainUIHeroEquipUp = 814, // 主页英雄装备替换提示
        HeroEquipMergeBtn = 815, // 英雄装备合成入口
    }


    public enum RPTrigerId
    {
        ForgeCanUpgrade = 20, // 锻造台可升级
        TalentTreeAttrCanUp = 30, // 天赋属性可养成
        TalentPointCanAdd = 31, // 天赋点可养成
        WeaponCanOneKeyCombine = 41, // 武器可一键合成
        WeaponSummonHaveCanFree = 42, // 武器召唤可免费召唤
        WeaponSummonHaveCanAd = 43, // 武器召唤有广告召唤次数
        WeaponSummonCanTen = 44, // 武器召唤召唤道具足够进行十连召唤
        HaveNewWeapon = 45, // 有新专武获得
        ArenaCanChallenge = 51, // 竞技场有门票可挑战
        ArenaCanReceiveReward = 52, // 竞技场有成就奖励
        WorldBossCanFreeChallenge = 61, // 世界boss有免费次数可挑战
        HasUnreadMail = 70, // 有未读或未领取奖励邮件
        GameServiceTriger = 71,//客服触发红点
        AvatarNew = 72,  // 有新头像
        TitleHaveNewTitle = 81, // 获得新称号
        TitleTaskCanReward = 82, // 称号有任务可领取
        FirstTopUpCanReceive = 90, //首充,有奖励可领取
        MonthCardReward = 101, // 月卡界面领奖
        GroceryShopAdsReward = 102, //杂货商店有广告领取
        BossShopAdsReward = 103, //商店有广告领取
        NewPlayAdsReward = 104, //新手礼包有广告领取
        DayGiftAdsReward = 105, //每日礼包有广告领取
        WeeklyGiftAdsReward = 106, //商店有广告领取
        ShopPassLevelReward = 107, // 成长通行证有奖励可领取
        ShopPassChapterReward = 108, // 冒险通行证有奖励可领取
        ShopPassMachineReward = 109, // 扭蛋机通行证有奖励可领取
        ShopPassArenaReward = 110, // 竞技通行证有奖励可领取
        GuildCanDonate = 121, // 联盟玩家有道具可捐献时
        GuildCanRewardDonate = 122, // 联盟玩家有可领取的捐献进度
        GuildBossCanChallenge = 123, // 玩家有可挑战联盟Boss次数时
        GuildHaveNewApplyCheck = 124, // 联盟内有需要审核的入盟申请
        TowerCanChallenge = 131, // 副本可挑战(包括广告次数)

        SkillCanUpgrade = 161, //有技能可以升级
        SkillIllCanUpgrade = 162, //有图鉴可以升级
        SkillSummonCanAds = 163, //技能召唤 有广告次数
        SkillSummonCanFree = 164, //技能召唤 有免费次数
        SkillSummonCanTen = 165, //技能召唤 可以十连抽
        SkillSummonCanReward = 166, //技能召唤 有奖励
        
        DailyTaskCanReceive = 180, // 每日任务有奖励可领取
        DailyTaskCanProgressReceive = 181, // 每日任务有进度奖励可领取
        
        HangupCanReceive = 190, // 主界面挂机有奖励可领取

        PlayerAdvanceCanStage = 201, // 角色可进阶
        PlayerAdvanceCanUseItem = 202, // 角色可使用魔核道具
        PlayerAdvanceExpLimit = 203, // 角色经验球数量已经超过限制



        ActivitySevenLoginCanReceive = 801, // 七日签到有奖励可领取
        ActivitySevenTaskCanReceive = 802, // 七日活动任务可领取任务奖励
        ActivitySevenTaskGiftCanReceive = 803, // 七日活动任务可领取免费礼包奖励
        ActivityNewPlayerGift = 804, // 新人特惠礼包，每次登录显示
        ActivitySevenTaskScoreCanReceive = 805, // 七日活动任务积分奖励可领取
        ActivitySevenTaskDayCanReceive = 806, // 七日活动任务天数页签可领
        // ActivitySevenTaskDay1CanReceive = 806, // 七日活动任务第一天页签可领
        // ActivitySevenTaskDay2CanReceive = 807, // 七日活动任务第二天页签可领
        // ActivitySevenTaskDay3CanReceive = 808, // 七日活动任务第三天页签可领
        // ActivitySevenTaskDay4CanReceive = 809, // 七日活动任务第四天页签可领
        // ActivitySevenTaskDay5CanReceive = 810, // 七日活动任务第五天页签可领
        // ActivitySevenTaskDay6CanReceive = 811, // 七日活动任务第六天页签可领
        // ActivitySevenTaskDay7CanReceive = 812, // 七日活动任务第七天页签可领


        // --------------------------old 
        SeasonPassCanReceive = 1001, // 赛季通行证可领取
        MainHeroCanUp = 1002, //英雄入口可以升级
        HeroCanUp = 1003,  //英雄界面可升级
        NewbieBenefitsCanReceive = 1005, // 新手福利可领取
        DailyTaskComplete = 1006, // 有完成的每日任务
        DailyTaskCanWatchAd = 1007, // 每日任务可观看广告
        SeasonChallengeTask = 1008, //赛季挑战任务
        SeasonChallengeAchievement = 1009, //赛季挑战成就
        SeasonChallengeSupply = 10010, //赛季挑战补给
        SeasonChallengeWelfare = 10011, //赛季挑战福利
        FirstTopUpFirstLogin = 10014, //首充,当天首次登录
        SeasonRankListHal = 10016, //赛季殿堂有人可以点赞
        seasonJourneyOneKey = 10017, //赛季征途一键获取
        MainSummonCulture10 = 10019, //10连满了之后出现红点
        MainSummonBox1Triger = 10034,//召唤宝箱1
        MainSummonBox2Triger = 10035,//召唤宝箱2
        CellBattleHasChallengeTimes = 10036, // 细胞战争有挑战次数
        NewSign = 10037, // 七日签到
        MainTaskCanDraw = 10038, // 任务可领取
        NewGiftFirstLogin = 10039, //新人礼包每日登录
        CooperaBattleMsg = 10040,  //合作模式聊天红点

        EquipSlotCanStrengthen = 10041, // 装备槽可强化
        HasEquipAttrUp = 10042, // 有装备属性更好
        EquipBagFull = 10043, // 装备背包已满
        HangUpHasQuickTimes = 10044, // 有快速挂机次数
        HangUpCanDrawReward = 10045, // 可领取挂机奖励
        PartnerCanUpStar = 10046, // 随从可升星
        PartnerCanUpLv = 10047, // 随从可升级
        HasTaskComplete = 10048, // 有任务可领奖
        HasTaskCanReceive = 10049, // 有任务可接取
        HasNewOfferTask = 10050, // 有新的悬赏任务
        WarriorPlayer = 10057,
        PartnerCanUnlock = 10058, // 随从可解锁
        // PartnerCanBattle = 10059, // 随从可出战
        // PartnerNormalSummon = 10060, // 随从普通召唤
        PartnerAdvanceSummonFree = 10060, // 随从召唤按钮
        PartnerAdvanceSummon = 10061, // 随从高级召唤
        PartnerBookCanReward = 10062, // 随从图鉴可领奖
        DungeonTowerRefresh = 11000, // 可挑战试练塔
        WorkShop1CanUse,//工坊1可打造物品
        WorkShop2CanUse,//工坊1可打造物品
        SkillCanUnlock,//技能可解锁
        GemLevelUp, // 有宝石可升级
        GemTab1LevelUp, // 有类型1宝石可升级
        GemTab2LevelUp, // 有类型2宝石可升级
        GemTab3LevelUp, // 有类型3宝石可升级
        GemTab1CanEquip, // 有类型1宝石可装备
        GemTab2CanEquip, // 有类型2宝石可装备
        GemTab3CanEquip, // 有类型3宝石可装备
        SubmarineCanUpLv, // 潜水艇可升级
        SubmarineUpLvCanAdsSpeedUp, // 潜水艇升级可广告加速
        PassiveSkillGroup,  //被动技能红点
        TalentSkill,    //天赋共鸣红点
        Talent,   //天赋红点
        SKills,     //精灵龙红点。
        AutoSKill,//自动释放技能红点
        RefreshEquipTag,

        PlayerLevelPass,
        MainLevelPass, // 主线关卡通行证
        TowerPass, // 爬塔通行证
        ArenaPass, // 竞技场通行证
        AltarPass, // 祭坛通行证
        ShadowPass, // 暗影地牢通行证

        FashionNewBegin, // 时装部位红点起始
        FashionNewWeaponPart, // 时装部位1有新装备红点
        FashionNewHelmetPart,
        FashionNewClothingPart,
        FashionNewPauldronsPart,
        FashionNewGlovesPart,
        FashionNewBeltPart,
        FashionNewPantsPart,
        FashionNewShoesPart, // 时装部位8有新装备红点

        InvasionCanChallenge, // 巨兽入侵可挑战
        InvasionCanGetReward, // 巨兽入侵有奖励可领取

        //TitleTaskCanReward, // 进阶有可领取的奖励
        TitleCanAdvanced, // 可进阶

        ActSevenTaskReward, // 7日活动任务可领奖
        ActSevenScoreReward, // 7日活动积分可领奖
        ActSevenFreeGiftReward, // 7日活动礼包可领奖

        //技能
        FirstGetGlyphs, //首次获得
        GlyphsEmbed,    //图腾有镶嵌但是未镶嵌
        GlyphOption,    //图腾有可唤醒，可跃升，可升级
        GlyphAdSummon,    //图腾广告召唤
        Glyph10Summon,  //图特10连
        PassSkill,  //图特10连

        SubmarineUpLvCanItemSpeedUp, // 潜水艇升级可道具加速

        ActSevenLogGet,    //7日活动可以领取

        ActGruadsShowRed, // 猎龙争霸赛有红点可显示

        GuildCheckIn = 20000, //公会可以建设
        GuildApplication = 20001, //公会有新的申请人
        GuildBoss = 202, //公会可以挑战boss
        GuildLeagueApply = 203, //公会可以进行报名
        GuildLeagueTask = 204, //公会可以进行任务
        GuildTaskCanGetReward = 205, // 公会任务可领奖
        GuildBossCanReward = 212, // 公会boss有可领取的奖励
        GuildPVPFreeGiftReward = 213, // 公会乱斗礼包可免费领奖

        ActGlyphsSummonCanReward = 300,  // 图腾召唤活动有奖励可领取
        ActGlyphsSummonHaveFreeGift = 301,  // 图腾召唤活动有免费礼包可领取
        ActPetSummonCanReward = 305,  // 随从召唤活动有奖励可领取
        ActPetSummonHaveFreeGift = 306,  // 随从召唤活动有免费礼包可领取

        MountUP = 307,      //升级
        MountUnlock = 309,  //解锁

        RoleGenius = 321,  // 主角天赋

        MainSpd2 = 322,     //2倍速
        MainSpd3 = 323,     //3倍速

        MainBattleCost2 = 325, // 战斗消耗2倍
        MainBattleCost3 = 326, // 战斗消耗3倍
        MainBattleCost4 = 327, // 战斗消耗4倍
        MainBattleCost5 = 328, // 战斗消耗5倍



        ActAgencyOrderReward = 350, // 调查协会调查令奖励可领取
        ActAgencyTaskReward = 351, // 调查协会任务奖励可领取
        ActAgencyGift = 352, // 调查协会派对礼包出现后，玩家每次登录

        ShadowExplore = 360, //体力够探索1次
        ShadowNextLevel = 361, //可以解锁下一层了
        ShadowBox = 362, //有开启的宝箱
        ShadowGift = 363, //有免费礼包可领取
        ShadowDefeat = 364, //被别人击败

        SoulGearEquip = 365,    //龙魂强化
        GiftLimit = 366,   //限时礼包
        SoulGearGuide = 637, //龙魂图鉴

        FossilCanCultivate = 640, // 化石可养成
        FossilCanFreeSummon = 641, // 化石可免费召唤
        FossilCanTenSummon = 642, // 化石可十连抽召唤

        FuntionPrew = 643,  //功能预览红点


        ActFossilSummonCanReward = 645,  // 随从召唤活动有奖励可领取
        ActFossilSummonHaveFreeGift = 646,  // 随从召唤活动有免费礼包可领取

        HuntingGuild = 647,//狩猎图鉴
        HuntingSvip = 648,//狩猎特权卡
        HuntingBag = 649,//狩猎仓库
        HuntingStatueUnlock = 650,//狩猎雕像
        HuntingStatueLvReward = 651,//狩猎雕像升级奖励


        ActSecretNotChoose = 701, // 秘石召唤活动未选择自选奖励
        ActSecretSummonOne = 702, // 秘石召唤活动可以祈愿一次
        ActSecretSummonTen = 703, // 秘石召唤活动可以祈愿十次
        ActSecretFreeGiftReward = 704, // 秘石召唤活动有免费礼包奖励领取

        TitleMainBtn = 705, //称号红点
        ActCastleHaveChallenge = 710, // 古堡争夺战有挑战次数
        ActCastleOrderReward = 711, // 古堡争夺战有战令奖励可领取

        ToparenaChallenge = 720, //巅峰竞技场免费挑战次数
        ToparenaNewStage = 721, //巅峰竞技场新的阶段
        ActOptionalCanBuy = 722, // 自选特惠礼包活动可以购买

        ActTurkeyFreeChallenge = 725, // 感恩节活动有免费挑战次数
        ActTurkeyCanActiveBuff = 726, // 感恩节活动可激活buff
        
        GlyphContractCanUp = 730,    // 图腾契约可升级

        ActLuckyEggCanReward = 735, // 累充活动可领奖

        GlyphDeilyFreeSummon = 740,  //图腾免费召唤
        FossilCanDeilyFreeSummon = 741, // 化石免费召唤(不看广告)

        GemAdSummon = 742,  //宝石广告召唤
        GemAmuletCanCulitivate = 745, // 宝石护符可养成

        ActRebateSign = 750, //超级返利签到
        HeroEquipCanImprove = 751, // 英雄装备可穿戴或强化
        HeroEquipCanReplace = 752, // 英雄有更好的装备可替换
        HeroEquipCanMerge = 753, // 有装备可合成
    }

    public enum WearFashionActionType
    {
        PutOn = 1, //穿上
        TakeOff = 2 //脱下
    }

    public enum GuildModifyType
    {
        Name = 1, //名字
        Notice = 2, //公告
        Icon = 3, //头像
        Type = 4, //类型
    }
}
