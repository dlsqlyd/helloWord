#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
namespace Slot.Game
{
    /// <summary>
    /// 战斗事件类型
    /// </summary>
    public enum BattleEventType
    {
        //新的战斗 
        HeroPlayAnima,  //英雄播放动画
        DamageHurt, //造成伤害
        DamageParry,    //伤害招架
        DamageMiss,     //伤害miss
        CreateEntityEvent,
        RemoveEntityEvent,
        HealHp, // 回复血量
        BuffAdd, //buff添加
        BuffRemove, //buff移除 
        UseMainSkill, //使用主动技能
        SingSkillProgress, //吟唱技能进度 
        SkillRefreshAll,//主动技全部刷新
        CameraMove,     //相机跟随移动
        BattleBgMove,   //背景移动
        InitLogicGame, //初始化战斗逻辑
        BeginGame, //开始游戏
        MonsterDrop,    //怪物掉落东西
        EntityInitObj,  //实体entity添加hp
        EntityRemoveObj,//实体entity添加hp
        UILateUpdate,   //ui在LateUpdate更新
        HeroDead,       //英雄死亡 
        BattleEnd,      //战斗结束
        ClickMonster,   //战斗中点击怪物触发
        HideEffects, //隐藏特效  
        CreateHero,//初始化英雄
        Partner,
        PartnerUP,
        PauseFrame,//顿帧
        RecoverFrame,//顿帧
        StopGame,//暂停游戏
        PlayGame,//运行游戏（和暂停游戏配对）
        BattleRest,//战斗休息  
        BattleDoing,//战斗继续（和战斗休息 ）
        RecoverMp, //回复能量
        ShakeScreen,//屏幕震动
        RefreshChapterPro, //刷洗章节进度
        PickUpItem,//拾取道具
        SkillUpGradeStar,     //技能升星成功
        SkillActiveRelation, //技能激活羁绊
        SkillSelectDirty, //技能选择 导致装配技能变动
        OpenTransDoor, //打开传送门并走进去
        GoOutTransDoor, //走出传送门
        SlowFrameEvent, //缓帧
        SelectSkill, //选择任何技能触发
        SelectSkillEffectEnd, //选择任何技能后特效结束触发
        BossUseSkill, //boss释放技能
        ClearBattleScene, //清理战场
        BossWarning, //boss/精英怪来袭警告
        ShowNewChapter, //章节切换展示
        ClearBattleView, //切换战斗时清理血条、飘字等表现对象
        FormationHeroAdded, //逻辑帧成功上阵英雄后通知战斗UI刷新站位
    }

    /// <summary>
    /// 支付事件类型
    /// </summary>
    public enum PayEventType
    {
        DisableClick, // 屏蔽支付点击
        EnableClick, // 取消屏蔽支付点击
        PayReward, // 支付成功，发放奖励
    }

    /// <summary>
    /// 主界面事件
    /// </summary>
    public enum MainUIType
    {
        SwitchTag, // 切换主界面功能页签  param1   param2
        ChangedTag, // 真实切换了页签 param1:（切换的页签类型）
    }

    /// <summary>
    /// 设置界面事件类型
    /// </summary>
    public enum SettingEventType
    {
        CloseNewMailBtn, //关闭新邮件提示按钮
        RefreshMailRedPoint, //刷新邮件红点
        RefreshHeadRedPoint, //刷新头像红点
        RefreshCustomRedPoint, //刷新客服红点
        RefreshChatRedPoint, //刷新聊天红点
    }

    public enum AutoSettingEventType
    {
        ChapterSetAutoBattleChange, // 主线关卡自动战斗设置状态改变
        EquipPowerUpSetAutoBattleChange, // 装备战力提升时是否停止自动战斗设置状态改变
        ChangeBattleSpeed, // 改变战斗速度
    }

    public enum CooperaType
    {
        CooperaDialogChange, //界面改变
        SweepReFresh, //扫荡刷新
    }

    public enum GeneralType
    {
        MapClick, //地图点击
        StartWearSkill,//进入技能装备操作
        EndWearSkill,//结束技能装备操作
        SkillClick,//点击技能使用
        StartBattle,//开始战斗
        MapChange,//切换地图
        WorkShopSelect,//工坊选择等级
        ResetBattle,//隐藏战斗中的血条层
        StartResetBattle,
    }

    public enum GemGameEventType
    {
        EquipingGem,
        EquipingGemEnd,
    }
    
        /// <summary>
    /// 活动事件
    /// </summary>
    public enum ActivityGameEventType
    {
        LotteryPlayBoxAnim, // 抽奖百宝袋动画
        MemoryChangedCard, //马戏团改变牌的状态
        ShadowFlagDefeated, //标记的敌人已经被击败
    }

    public enum Bag
    {
        InventryMainUI,
    }

    /// <summary>
    /// 公会事件
    /// </summary>
    public enum GuildEventType
    {
        NewApplyStateChange = 1, // 新申请列表状态改变
        ChangeLogo, // 更换旗帜、图案
        ContributedSuccess, //捐献成功后表现
        Refused, // 被盟主拒绝加入
    }

    /// <summary>
    /// 冒险界面事件
    /// </summary>
    public enum AdventureEventType
    {
        StartBattle,//开始战斗
        FormationChanged, // 冒险阵容变更
    }
}

#endif  // [disabled]
