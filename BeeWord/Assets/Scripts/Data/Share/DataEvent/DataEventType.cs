namespace Slot.Data
{
    /// <summary>
    /// 道具事件类型
    /// </summary>
    public enum ItemEventType
    {
        ItemNumChange = 0, // 物品数量改变
        GoldNumChange = 1, // 金币数量改变 
        DiamondNumChange = 2, // 钻石数量改变
        CultureNumChange = 3, // 培养液
        ExperimentNumChange = 4, // 基地后期升级道具。
        CellCultureNumChange = 5,// 细胞培养瓶
        DungeonItemNumChange = 6,// 挑战券
        TrainPoint = 7, // 训练点数
        Reserve1 = 8, // 召唤号角
        TopUpScoreNumChange = 9, // 充值积分数量改变
        TargetScoreNumChange = 10,// 目标积分数量改变
        HookNumChange = 11,// 细胞战争勋章数量改变
        SweepCard = 12, // 扫荡卡
        AdvancedSummonHorn = 13, // 高级召唤号角
        ArenaItemNumChange = 14,// 竞技场挑战券
        SummonHorn = 16, // 高级召唤号角
        SkillItemChange = 17, //  主线释放技能消耗的道具id
        Possesion = 18, //主线释放技能消耗的道具id 
        ReFine = 19,    //洗练
        SoulGearUP = 20, //龙魂升级
        MountUPLv = 28,     //坐骑升级
        MountUPStar = 29,   //坐骑升阶
        MountUnlock = 30,   //坐骑解锁契约
        GuildCoinId = 31, // 公会币
        GuildContribId = 32, //公会贡献
        GuildExpId = 33, //公会经验
        GuildPVPScoreId = 34, // 乱斗积分
        GuildPVPCoin = 35, // 乱斗勋章
        GuildPVPMatchItem = 36, // 公会乱斗匹配消耗道具
        FossilLevelUpID = 46, // 化石系统升级道具
        FossilSummonID = 47, // 化石系统召唤化石道具
        HuntingArrow = 90,  //狩猎箭矢
        Sacrifice = 91,     //祭品
        ActCastleScore = 93, // 古堡争夺战积分
        ActCastleTicket = 94, // 进入古堡的邀请函。每次挑战消耗1张
        SoulRefine = 97,    //龙魂洗练道具
        ActTurkeyScore = 98, // 积分(鸡腿) 用于商店购买商品(活动结束需要清空)
        ActTurkeyTicket = 99, // 挑战门票(南瓜饼) 用于挑战（活动结束不清空）
        ExcellentCellNumChange = 101, // 优秀细胞基质
        EliteCellNumChange = 102, // 精英细胞基质
        EpicCellNumChange = 103, // 史诗细胞基质
        LegendaryCellNumChange = 104, // 传说细胞基质
        AddExp = 105, // 增加经验道具
        GemSummonId = 106, //宝石召唤道具
        ActRebateScore = 107,// 超级返利积分
        ItemNumReduce = 9999, // 物品数量减少
        Partner100501 = 100501,
        Partner100502 = 100502,
        Partner100401 = 100401,
        Partner100301 = 100301,
        Partner100201 = 100201,
        Partner100503 = 100503,
        Partner100504 = 100504,
        Partner100402 = 100402,
        Partner100302 = 100302,
        Partner100202 = 100202,
        Partner100604 = 100604,
        Partner100603 = 100603,
        Partner100602 = 100602,
        Partner100601 = 100601,
        Partner100605 = 100605,
        Partner100606 = 100606,
        Spirit1 = 1000001,
        Spirit2 = 1000002,
        Spirit3 = 1000003,
        Spirit4 = 1000004,
        Spirit5 = 1000005,
        Spirit6 = 1000006,
        Spirit7 = 1000007,
        Spirit8 = 1000008,
        Spirit9 = 1000009,
        Spirit10 = 1000010,
        Spirit11 = 1000011,
        Spirit12 = 1000012,
        Spirit13 = 1000013,
        Spirit14 = 1000014,
        Spirit15 = 1000015,
        Spirit16 = 1000016,
        Spirit17 = 1000017,
        Spirit18 = 1000018,
        Spirit19 = 1000019,
        Spirit20 = 1000020,
        Spirit21 = 1000021,
        Spirit22 = 1000022,
        Spirit23 = 1000023,
        Spirit24 = 1000024,
        Spirit25 = 1000025,
        Spirit26 = 1000026,
        Spirit27 = 1000027,
        Spirit28 = 1000028,
        Spirit29 = 1000029,
        Spirit30 = 1000030,
        Spirit31 = 1000031,
        Spirit32 = 1000032,
        Spirit33 = 1000033,
        Spirit34 = 1000034,
        Spirit35 = 1000035,
        Spirit36 = 1000036,
    }

    public enum BagEventType
    {
        BagItemChange, // 物品改变
    }

    /// <summary>
    /// 支付事件类型，PayController触发
    /// </summary>
    public enum PayEventType
    {
        PayReward, // 支付成功，发放奖励
    }

    /// <summary>
    /// 服务器时间事件
    /// </summary>
    public enum ServerTimeEventType
    {
        ServerTimeUpdate, // 服务器时间更新
    }

    /// <summary>
    /// 时间事件
    /// </summary>
    public enum TimeEventType
    {
        Tick, // 每秒更新
        CrossDay, // 跨天
        CrossWeek, // 跨周
        CrossMonth, // 跨月（相对建号30天）
    }

    public enum GMEventDataType
    {
        UseLocalSkin, // 使用本地皮肤配置
    }

    /// <summary>
    /// 
    /// </summary>
    public enum MainHeroDataType
    {
        FormExtend, //编队扩展刷新
        FormSelect, //设置新的编队Index
        FormSetting,//修编编队信息
        HeroUpgrade,//英雄升级
        HeroUP,     //英雄上阵
        FreshData,  //刷新数据 
    }

    /// <summary>
    /// 主页事件
    /// </summary>
    public enum MainDataType
    {
        BaseCardRefresh,    //基地车刷新
        BaseCardUpLevel,    //基地车升级
        SyncCarHP,          //基地车同步血量
        RefreshExp, //刷新主页经验
        PlayerUP,   //主角升级的时候触发
        FirstPassLevel, //首通关卡
        ChapterChange, //章节改变
        HeroChange, // 角色职业切换(切换英雄Id)
    }

    public enum EquipEventType
    {
        BagEquipChange, // 背包装备改变
        SubmarineUpgrade,

        // 以下为新增
        OpenNewEquip, // 打开新装备界面
        SellEquip, // 出售装备
        SellEquipGetGold, // 出售装备获得的金币
        StrenghenEquip, // 强化装备
        IsForgEquip, // 打造装备中
        SlotUpgrade, //锻造台升级成功
        RewardEquip, // 奖励装备
        MachineEquip, // 装备加工
        RefineEquip, // 装备精炼
        CloseEquipUI, // 关闭获得装备界面
        Equiped, // 已经穿上装备
        PlayMachineHandAnim, // 播放spine动画 

        AddEquip, // 新增装备
        EquipBagDataChanged, // 装备背包有数据变化
        EquipMerged, // 装备合成完成，参数为本体实例 ID
        EquipResetCompleted, // 装备重置结算完成
    }


    public enum BattleHubEventType
    {
        WaveIndex,
        SyncCollecAttr, //同步贝壳数据
        SyncEquipAttr,  //同步装备
        SyncTalent,     //同步天赋
        BeHurt,         //受到伤害显示。
    }

    /// <summary>
    /// 活动汇总类型
    /// </summary>
    public enum AllActivityEventType
    {
        Refresh, //刷新
        CrossDay, // 跨天(从data层派发，确保data层数据更新过再更新到界面)
        ActivityEnd, // 活动结束， param1:活动类型
        RefreshLevelRedPoint, //刷新Level界面红点
        SeasonBattlePassSyncOptional, // 赛季通行证同步自选奖励
        TaskProgressChanged, // 活动任务数据更新
        GuardsRefreshTime, //矿脉攻略刷新倒计时
        EnableBlockRayCast, // 激活活动界面屏蔽按钮(包括页签和返回按钮)
        ActRoundChanged, // 活动轮次变化  param1:活动类型
        MemoryChangeCard, // 马戏团改变了牌状态
        RecoverChallengeFull, // 马戏团恢复挑战次数满了
        MasterScoreChanged, // 大师争霸赛活动积分变化
        ShadowEnergyOver, //魔影地牢第三层精力用完了
        ShadowDataChange, //魔影地牢数据改变
        WarriorCheckRewardGet, //通行证奖励领取
    }

    public enum MainSummonType
    {
        Refresh,    //界面刷新
        ShowHerosRewards, //显示英雄奖励
    }

    public enum FunctionOpenType
    {
        ShowFunction,
        NewFunctionUnLock, // 新功能解锁  param1：功能id
        CheckHolderQueue, // 检测是否还有待处理的功能开启弹窗
        UnlockCaseTriger,     //解锁条件触发
    }

    /// <summary>
    /// 头像事件
    /// </summary>
    public enum AvatarEventType
    {
        TimeEnd, // 头像有效期结束
    }

    /// <summary>
    /// 赛季事件
    /// </summary>
    public enum SeasonEventType
    {
        //挑战任务更新
        ChallengeTaskUpdate,
        //挑战成就更新
        ChallengeAchievementUpdate,
        //挑战补给更新
        ChallengeSupplyUpdate,
        //挑战福利更新
        ChallengeWelfareUpdate,
        //赛季征途更新
        JourneyUpdate,
        //赛季数据刷新
        DataReFresh,
        //赛季点赞刷新
        UpvoteFresh,
        //赛季奖杯更新
        CupsCountUpdate
    }

    public enum SkillEventType
    {
        SkillChange,
        GlyphChange,    //雕文
        PassSkillChange,//被动技能改变
        MainSkillChange,
        Summon,
        NewSkill
    }

    public enum WorldBossEventType
    {
        TeamInfoChange
    }
    public enum ShopEventType
    {
        //刷新特惠礼包cd
        RefreshGiftPackageCd,
        //关闭特惠礼包
        CloseGiftPackage,
        //更新商品购买次数
        UpdateGoodsBuyCount,
        //刷新商店
        RefreshShop
    }

    /// <summary>
    /// 弹窗礼包类型
    /// </summary>
    public enum PopupGiftEventType
    {
        RefreshCountDown, //刷新倒计时
        TriggerCondition, //触发弹窗条件，包括通关新关卡、跨天、倒计时结束
    }

    public enum TaskEventType
    {
        /// <summary>
        /// 任务进度改变
        /// </summary>
        TaskProgressChange,

        /// <summary>
        /// 累积任务进度
        /// </summary>
        AccrueProgress,
    }

    /// <summary>
    /// 主线任务事件类型
    /// </summary>
    public enum MainTaskEventType
    {
        DoTask, // 做任务
        RefreshRedPoint, // 刷新任务红点
        NewTask, // 新任务
        TaskNumRefresh, // 任务进度刷新
    }
    
    public enum DailyTaskEventType
    {
        DoTask, // 做任务
        RefreshRedPoint, // 刷新任务红点
        TaskNumRefresh, // 任务进度刷新
    }

    /// <summary>
    /// 称号任务事件类型
    /// </summary>
    public enum TitleTaskEventType
    {
        DoTask, // 做任务
        RefreshRedPoint, // 刷新任务红点
        NewTask, // 新任务
        TaskNumRefresh, // 任务进度刷新
    }

    /// <summary>
    /// 7日活动任务事件类型
    /// </summary>
    public enum ActivityEventType
    {
        DoTask, // 做任务
        RefreshRedPoint, // 刷新任务红点
        NewTask, // 新任务
        TaskNumRefresh, // 任务进度刷新
        DrawLoginGift, // 领取登录奖励
    }

    /// <summary>
    /// 调差协会活动任务事件类型
    /// </summary>
    public enum ActivityAgencyEventType
    {
        DoTask, // 做任务
        RefreshRedPoint, // 刷新任务红点
        NewTask, // 新任务
        TaskNumRefresh, // 任务进度刷新
    }

    /// <summary>
    /// 化石系统任务事件类型
    /// </summary>
    public enum FossilEventType
    {
        DoTask, // 做任务
        RefreshRedPoint, // 刷新任务红点
        NewTask, // 新任务
        TaskNumRefresh, // 任务进度刷新
    }

    public enum GemEventType
    {
        GemCountChange,
        GemLevelUp,
        GemEquip,
        GemTakeOff,
    }

    public enum PetEventType
    {
        PetUpgrade,
        PetUpStar
    }

    public enum MapReputationEventType
    {
        SyncData,
        ReputationLevelUp,
        ExpChange,
        BuyShopItem,
    }

    public enum GiftEventType
    {
        GiftLimit,              //限时礼包
    }

    /// <summary>
    /// 引导事件
    /// </summary>
    public enum GuideEventType
    {
       BattelStartGuide, // 开始战斗引导，从主界面开始
       BattleStart, // 战斗开始
       BattleLevelPassed, // 小关卡通关
       BattleExit, // 退出战斗界面
       NotForceGuide, // 主线任务的非强制引导
       NewFunctionUnLock, // 功能解锁
       StopMatchTips, // 停止三消交换提示
       MatchTipIndex, // 指定三消交换提示对象
       ResumeMatchTips, // 恢复三消自动交换提示
    }

    public enum HuntEventType
    {
        StatueTrigger,      //触发
        HuntingAuto,        //狩猎自动状态改变
    }

    // 龙魂事件
    public enum SoulEventType
    {
        PutRefine,      // 放入龙魂
    }

    // 冒险事件
    public enum AdventureEventType
    { 
        HangUpAddScore, // 挂机积分变化  param1:积分
    }

}
