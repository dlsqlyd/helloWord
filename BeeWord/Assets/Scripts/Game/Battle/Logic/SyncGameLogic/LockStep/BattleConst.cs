using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    public class BattleConst
    {
        public const bool BATTLE_DEBUG = true;      //战斗日志
        public const byte CLIENT_SIMULATION_ID = 1;
        public static readonly JInt FRAME_SPEED = 60; //每秒X帧
        public static JInt USE_FRAME_SPEED = 60;     //使用时候的帧率
        public static readonly JInt ONE_FRAME_TIME = 17; //每帧所用时间毫秒
        public static JInt USE_ONE_FRAME_TIME = 17;      //使用时候每帧的毫秒
        public static readonly float GRAVITY_NUM = 400f; //重力常量
        public static readonly JInt RUN_MSG_COMMADN_TIME = 18; //前端产生指令 到 执行该指令的间隔帧数
        public static readonly JInt GLOBAL_BUFF_FLAG = 100; //全局buf标记
        public static readonly JInt CARRY_OFF_BUFF_FLAG = 101; //自己移除需要移除所有单位上自己添加的这个buf
        public static readonly JInt BUFF_DUPLICATE =  1; //判断是否重复Buff
        public static float[] MONSTER_POS = new float[]{4f, 2f};    //怪物点位
        public static float[] HERO_POS =   new float[]{-2.5f, 1f};     //英雄点位
        public static float[] DEF_HERO_POS =   new float[]{4f, 1f};     //英雄点位
        public static float SPRINT = 1.2f;              //击退倍率
        public static float CHANGE_CHAPTER_TIME = 1f;   //章节切换时间
        public static float ROLE_CAMERA_POSX = 1.8f;       //人物离摄像头记录
        public static float PARTNER_POS = 1.5f;  //随从间隔位置 
        public static float PARTNER1_POSY = 3.35f;//近战随从Y点位
        public static float PARTNER2_POSY = 3.35f;//远程随从Y点位
        public static JInt MAX_PARTNER_NUM = 2;  //随从最大数量 
        public static float GAME_SCALE = 1f;  //游戏主角，怪物，随从，整体缩放
        public static float MONSTER_CREATE_OFFEC_X = 1f;  //怪物创建偏移X
        public static float INIT_GAME_SPEED = 1f;  //初始化游戏速度
        public static JInt IDLE_SLEEP_TIME = 5000;   //idle_sleep动画切换时间
        public static int OneAnimateFrameTime = 42;// 动画配置按24帧逻辑制作，一帧42ms
        public static int ANIMATOR_FRAME_SPEED = 24;// animator 动画每秒X帧
        public static readonly float BOSS_DIE_TIME_SCALE = 0.3f; //boss死亡慢放timescale
        public static readonly float WIN_OBJ_SHOW_DELAY = 0.6f; //胜利结算界面延迟出现时间
        public static readonly float BOSS_DIE_DELAY = 0.6f; //boss死亡慢放时间
        public static float HERO_NEAR_DISTANCE = 8f; //接近主角判定距离
        
        public static readonly FP[] ADVENTURE_HERO_POS_X = { -1.4f, 1.4f, -2.9f, 0f, 2.9f };
        public static readonly FP[] ADVENTURE_HERO_POS_Y = { -8.4f, -8.4f, -9.75f, -9.75f, -9.75f };
        public static readonly FP ADVENTURE_WALL_POS_X = 0f;
        public static readonly FP ADVENTURE_WALL_POS_Y = -10.9f;
        public static readonly FP ADVENTURE_WALL_WIDTH = 33f;
        public static readonly FP ADVENTURE_WALL_HEIGHT = 7f;
        public static readonly FP[] ADVENTURE_MONSTER_SPAWN_X = { -2.8f, -1.8f, 0f, 1.8f, 2.8f };
        public static readonly FP[] ADVENTURE_MONSTER_SPAWN_Y = { 7.2f, 8.1f, 7.6f, 8.5f, 7.8f, 8.3f, 7.4f, 8.7f };
        public const int AdventureFormationSlotCount = 5;//角色上阵数量
        
        
        public const int RepeatBulletIntervalFrames = 7;//连续子弹创建间隔帧数
        
        public const int HeroMergeSkillSlotCount = 4;
        
        public const int NormalStrikeDelayFrames = 7; // 连击间隔帧数
        public static readonly FP GRID_WORLD_SIZE = 1.5; // 格子和世界单位换算：1格=GRID_WORLD_SIZE世界单位
        public static readonly FP SKILL_MOVE_SPEED = 20f;//位移型技能往返速度

        // 玩家基础属性Id
        public static List<int> BaseAttrIds = new List<int> { 20, 30/*, 10*/ }; // 攻击、攻击速度、生命
        public static List<int> OtherAttrIds = new List<int> { 50, 60, 80, 100, 120, }; //命中、CD缩减、暴击、暴伤、增伤、（职业）伤害加成另外增加
    }

    public enum LOOK_DIR
    {
        Default = 0,
        LookLeft = 1, //左
        LookRight = 2, //右
    }


    public enum CAMP_TYPE {
        Default = 0,
        CampAttack = 1,
        CampDef = 2,
        Neutrality = 3, //中立
    } 

    public enum ATTACK_TYPE {
        Default = 0,
        Near = 1, //近战
        Far = 2, //远攻
    }

    public enum PROFESSION_TYPE {
        Default = 0,
        Warrior = 1, //战士
        Mage = 2, //法师
        Shooter = 3, //射手
        Summon = 4,//召唤
        Control = 5,//控制
        Priest = 9, //牧师
        Spore = 11,//孢子
    }

    public enum OBJECT_TYPE {
        Default = 0,
        Partner = 1, //随从
        Hero = 2, //英雄
        Monster = 3, //怪物
        Building = 4, //建筑
        Bullet = 5, //子弹
        Trap = 6, //陷阱
        Item = 7,//道具
    }

    public enum FIGHT_TYPE
    {
        Normal = 0,
        Arena = 1,
    }


    public enum MONSTER_TYPE {
        Default = 0, //
        Normal = 1, //普通怪
        Elite = 2, //精英怪
        Boss = 3, //怪物boss
    }

    // 目标选择类型
    public enum BulletType
    {
        Line = 1,//直线 （提前选定符合条件的子弹）
        Parabola = 2, //抛物线
        Bulldozer = 3, //贴着地面 且碰撞后一直不消失的子弹，不管目标多个 只有一个子弹实例 （在碰撞的时候判断是否符合条件）
        GlobalScreen = 4,//全屏幕子弹（在延时组件判断可执行后 生效）
        Split = 5,//分裂子弹(行为模式和line一致，但是命中后会分裂)
        Throw = 6,//投掷子弹（朝目标方向持续前进，到达指定最大距离后停止）
        Penetrate = 7,//穿透子弹(首要目标没有死亡，就只对首要目标造成伤害；首要目标死亡，就飞行路径上的碰撞造成伤害；伤害次数配置在bulletParam中)
        SplitPenetrate = 8,//穿透分裂子弹(参数 母弹总命中次数, 子弹数量, 子弹额外穿透次数, 子弹伤害千分比, 子弹缩放千分比)
        LineAtTargetPoint = 9,//目标点子弹 （沿用直线子弹追踪与命中 目标死亡或消失后飞向目标点并在该点触发buff）
    }

    public enum FIELD_TYPE {
        Default = 0,
        Sky = 1, //空中
        Land = 2, //陆地
        All = 3, //两栖
    }

    public enum DELAY_STATE {
        Init = 0, //初始化
        Delaying = 1, //延时生效中
        Finish = 2, //延时完成

    }

    public enum BUFF_STATE {
        Init = 0, //初始化
        Effecting = 1, //生效中
        Finish = 2, //完成
    }

    public enum INVINCIBLE_STATE {
        Waiting = 0, //等待生效
        Active = 1, //生效中
        Expired = 2, //已过期
    }

    public enum VANISH_STATE {
        Waiting = 0, //等待生效
        Active = 1, //隐身中
        Expired = 2, //已过期
    }

    public enum BUFF_TRIGGER_TYPE {
        AtOnce = 1, //一次性触发
        Cycle = 2, //周期性触发
        ByCollision = 3, //碰撞触发 
    }

    public enum TRAP_TRIGGER_TYPE {
        AtOnce = 1, //一次性触发
        Cycle = 2, //周期性触发
        Coll = 3, //碰撞触发
    }

    public enum BUFF_TYPE {
        Add = 1, //增益
        Del = 2, //减益
    }

    public enum AttributeCalcType
    {
        Add = 1,
        Sub = 2
    }

    public enum AttributeValueType
    {
        ValGrow = 1, // 基础成长
        ValBasePer = 2, // 基础百分比加成
        ValAdd = 3, // 值加成
        ValTotalPer = 4, // 总值百分比加成
        ValBase = 5, // 基础值
        ValInherit = 6, // 继承值
    }


    public enum AttributeType
    {
        Hp = 1, // 生命
        AdDmg = 2,  // 攻击
        // AdDr = 3,   // 防御（已废弃）
        AtkSpeed = 3,    //攻击速度
        Miss = 4,   //闪避
        Hit = 5,    //命中
        GeneralSpeed = 6, //影响“主动技能”冷却时间
        MoveSpd = 7, // 移动速度
        AdCrit = 8, // 暴击
        AdCritRes = 9, // 抗暴击
        CritDmg = 10, // 暴伤倍率
        CritDmgRes = 11, // 暴伤抵抗
        AdDmgPer = 12, // 最终增伤
        AdDmgResist = 13, // 最终减伤
        WarriorDmg = 14,//战士伤害加成
        WarriorRes = 15,//战士伤害减免
        MageDmg = 16,//法师伤害加成
        MageRes = 17,//法师伤害减免
        ShooterDmg = 18,//射手伤害加成
        ShooterRes = 19,//射手伤害减免
        SummonDmg = 20,//召唤伤害加成
        SummonRes = 21,//召唤伤害减免
        ControlDmg = 22,//控制伤害加成
        ControlRes = 23,//控制伤害减免

        // GodAtkAdd = 23,      //神圣伤害增伤
        // GodAtkReduce = 24,   //神圣伤害减伤
        // ELEAtkAdd = 25,      //电击伤害增伤
        // ELEAtkReduce = 26,   //电击伤害减伤
        // FireAtkAdd = 27,      //火焰伤害增伤
        // FireAtkReduce = 28,   //火焰伤害减伤
        HealEffect = 33,    //治疗效果
        DizzStreng = 35,    //眩晕强度
        SaintStreng = 36,    //圣徒增伤
        ShadowStreng = 37,    //幽影增伤
        HunterStreng = 38,    //猎人增伤
    }
    
    public enum BuffSpecialTag
    {
        None = 0,
        // SkillFaction = 1, //派系伤害加强 // ImmuneAdDmg = 1,    // 免疫物理伤害
        // DecCD = 2, //技能cd减少  // ImmuneMpDmg = 2,    // 免疫魔法伤害
        ImmuneCtrl = 3,     // 免疫控制
        Poisoning = 4,      // 中毒
        Firing = 5,         // 灼烧
        Bleed = 6,          //流血
        Dizziness = 7,      // 眩晕
        DmgDec = 8, //持续伤害减弱 // DecSpeed = 8,       //减速
        Idle = 9,           //站立停止不动
        ReboundHurt = 11,   //反弹伤害
        NoHurt = 12,        //无敌P
        Shield = 13,        //护盾
        Miss = 14,          //闪避
        Parry = 15,         //招架或者格挡
        Paralysis = 16,         //麻痹,会立即让人暂停任何行为和攻击
        NormalStrike = 17, //普通连击(普通攻击连率+上限)
        BleedStreng = 19, //流血强化 // SuckShield = 19,     //暴怒
        Focus = 20, //专注 // Greed = 20,     //羁绊贪婪
        DmgAdd = 21, //持续伤害强化 // Rage = 21, //羁绊暴怒
        // BingEating = 22,     //羁绊暴食
        Beheaded = 23,     //斩杀状体 （生命高于多少 额外收到额外伤害）
        CirtFixed = 24, //必然暴击
        NormalAtkExtraCrit = 25, //普通攻击额外暴击(额外暴击率, 固定暴伤倍率)
        DecSpeed = 26,       //减速
        // DizzDmg = 25, //眩晕时额外伤害 
        // FixMonster = 26, //专治小怪
        // FixBoss = 27, //专治boss 
        FatalDamage = 28, // 致命伤害
        NormalAtkStreng = 29, // 普通攻击强化
        CritStreng = 30, //暴击强化

    }

    public enum HandSpecialTag
    {
        None = 0,
        BeSprint = 1,   //被冲刺锁定
        BeSnag = 2,     //被钩住
    }

    public enum SelectTargetCampType
    {
        None = 0,
        Friend = 1, //友方
        Enemy = 2, // 敌方
        Self = 3, // 自己
    }

    public enum SelectNumberType
    {
        Random = 1,//随机
        DistanceMin = 2,//近距离目标
        DistanceMax = 3,//远距离目标
        LifeMax = 4,//血量最高
        MaxUnitArea = 5,//单位最密集的区域
    }

    // 目标选择类型
    public enum SelectTargetType
    {
        All = 1,
        SkillAtkRange = 2,//技能攻击范围内的目标
        CurrentTarget = 3, //当前攻击选中目标
        WallRange = 4,//城墙范围内(targetTypeParam中配置n)
        RectRange = 5,//世界 Y 正向矩形，targetTypeParam 配置 [Y 向纵深, X 向全宽]，1000 表示一格
        Hero = 6,
        CityWallAndSummon = 7,//城墙+召唤物
        Mage = 8, //法师
        Summon = 9,//召唤师
        Huntsman = 10, //猎人
        Priest = 11, //牧师
        Warrior = 12, //战士
        AnyOneEnemy = 13, //敌方指定目标
        AnyOneFriend = 14,//友方指定目标
        MonsterAndBoss = 15,//小怪+Boss
        AllNoHeros = 16,//全部但是不包含英雄
        AttendantAndHeros = 17,//英雄和随从
        //HeroSlefTeam = 18,//选取英雄，但是只选取我这个teamId的英雄
        SkillSelectTarget = 18,//技能选中目标
    } 
    
    //技能类型
    public enum SkillType
    {
        NormalAttack = 1, // 主动技能
        PassiveSkill = 2, // 被动技能
    }

    public enum ListenerType 
    {
        /*对自己监听*/
        SelfTarget = 0,
        SelfDamage = 1, //受到伤害时
        HurtDamage = 2,//造成伤害时
        DeathBlow = 5,//致命一击
        UseNormalSkill = 6,//释放主动技能时
        KillMonster = 7, //击杀一个敌方触发
        UseNormalAttack = 8,//使用普通攻击后(打到目标 不管伤害有没有触发)
        /*对目标监听*/
        OtherTarget = 20,
        TargetInFire = 21, //攻击目标处于灼烧状态
        TargetInPoison = 22, //攻击目标处于中毒状态
        TargetInBleed = 23, //攻击目标处于流血状态
        /*对全局监听*/
        AnyOneTarget = 40,
        //
        HPUnder = 105,          //HP低于多少的时候触发
        SkillCirt = 106,        //指定技能暴击时候触发
        KillTarget = 114,           //击杀目标时候触发
        BeCirt = 115,           //被暴击的时候触发
        HPHeight = 116,         //生命高于多少的时候触发
        //直接触发没有buff
        DamageReboundHurt = 502,//受到伤害的时候反弹伤害
        HPLowAddAttr = 503,      //生命降低多少%，增加%属性
        UseBuffExtraHurt = 505, //某个buff在造成伤害之前额外，额外提升伤害
        HPUnderHurtReduce = 506,//HP低于某个百分比伤害降低百分比
        UseBuffTrigger = 507, //使用某个buff的时候触发buff 
        HPHeightHurt = 509,      //对生命值高于x%以上的目标，造成的伤害提高x%
        LowHeightHurt = 510,    //对生命值低于x%以上的目标，造成的伤害提高x%
        SkillCDToHurt = 511,    //冷却缩减1%，提升角色x%最终伤害
        BleedChangeHurt = 514,//受到流血伤害增加x%，x%可以是是负数
        AttackBleedChangeHurt = 515,//目标处于流血状态时候，造成伤害提升x%
    }

    public enum CollisionType 
    {
        Circle = 1,
        Rect = 2,
    }
    
    /// <summary>
    /// 特殊状态增加伤害类型
    /// </summary>
    public enum SpecialStateDmg
    {
        AddDamage = 1,//增加伤害
        Critical = 2,//必定暴击
    }

    public enum BattleMode //战斗模式
    {
        None = 0,
        PVELineMain = 1,     //PVE  (主线)
        BattleTest = 2,     //战斗技能测试场景
        ArenaSingle = 3,  //竞技场单人pvp 
        PilingBattle = 4, //主界面打桩
        WorldBoss = 5, //世界boss
        TowerBattle = 6, //爬塔
        GuildBoss = 7, //公会boss
    } 

    public enum GMMonsterGeneraState
    {
        Normal = 0,   //正常刷画怪
        NoMonster = 1,   //无怪
        OnlyBoss = 2, //仅大怪
    }  

    // 装备部位  和Slot.Config的EquipParts枚举一一对应
    public enum BattleEquipParts
    {
        Weapon = 1, // 武器
        Helmet = 2, // 头盔
        Clothing = 3, // 衣服
        Pauldrons = 4, // 肩甲
        Gloves = 5, // 护手/护腕
        Belt = 6, // 腰带
        Pants = 7, // 裤子
        Shoes = 8, // 鞋子
        Necklace = 9, // 项链
        Ring = 10, // 戒指
    }


    //装备的部位
    public enum EquipType
    {
        None = 0,
        PlateArmour,
        Sword,
        Shield,
        Axe,
        Dagger,
        Necklace,
        Ring,
        Trinket,
    } 

    public enum BattleCaseType
    {
        Fail = 0,
        Sucess,
        //其他条件1
        OtherCase1,
    }

    public enum TrapSelectCampType
    {
        Friend = 1, //友方
        Enemy = 2, // 敌方
        All = 3, // 敌我双方
    }

    public enum TRAP_STATE
    {
        Init = 0, //初始化
        Effecting = 1, //生效中
        Finish = 2, //完成
    }

        public enum MAGENT_TYPE
    {
        AllCircle = 1, //全圆范围
        HalfCircle = 2, //半圆范围
    }


    // 技能派系
    public enum BondType
    {
        None = 0, //所有
        Greed = 1, //贪婪
        Rage = 2,  //暴怒
        Arrogance = 3, //傲慢
        Jealousy = 4, //嫉妒
        BingeEating = 5, //暴食
    }

    //专武修改技能效果
    public enum SkillWeaponWrapId
    {
        ChangeHurtPer = 1, //1：修改技能造成伤害 参数：千分比加成（buff伤害*（1+参数））
        ChangeEffId = 2,  //2：技能额外效果（技能释放\生效时）参数：效果id（skilleffect表id）
        ChangeBuffTime = 3, //3：修改技能buff持续时间参数1：指定buff id（为0则该技能所有buff都生效）参数2：千分比加成（buff时间*（1+参数））
    }
    

    public enum HeroMergeSkillSlot
    {
        NormalAttack = 0,
        ActiveSkill = 1,
        PassiveSkill1 = 2,
        PassiveSkill2 = 3,
    }
}
