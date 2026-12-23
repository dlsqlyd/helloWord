/** 主线关卡配置。AFTER 表示通关后解锁，FROM / START 表示包含该关。 */
export const LevelRules = {
    /** 主线通过该关后启用成绩、IQ、连胜及困难提示。通关礼包从第一关开始累计。 */
    FEEDBACK_AFTER: 5,
    /** 从该关起，狗狗全部归位后加速飞回房子。此前的关卡也暂停倒计时。 */
    FINAL_DELIVERY_FROM: 4,
    /** 收尾阶段的引擎播放倍率。 */
    FINAL_DELIVERY_SPEED: 1.5,

    /** 通关第几关后，主线开始出现偷狗贼。 */
    THIEF_AFTER: 25,
    /** 偷狗贼刷新判定间隔（秒）。 */
    THIEF_INTERVAL: 20,
    /** 单个偷狗贼最多寻找目标的秒数，超时后步行离场。 */
    THIEF_SEARCH_SECONDS: 30,
    /** 从屏外入场算起，首次尝试偷狗的秒数。 */
    THIEF_FIRST_CHECK: 5,
    /** 相邻两次偷狗判定之间的秒数。 */
    THIEF_CHECK_INTERVAL: 6,
    /** 每轮判定前停下思考的概率，仅控制动画。 */
    THIEF_THINK_CHANCE: 0.3,
    /** 第一阶段：首次决定出手的概率，与思考动画独立。 */
    THIEF_STEAL_CHANCE: 0.1,
    /** 每轮增加的出手概率，最多 100%。 */
    THIEF_CHANCE_STEP: 0.08,
    /** 第二阶段：出手后，每只末端落单狗独立入选的概率。 */
    THIEF_LONE_CHANCE: 0.1,
    /** 第二阶段：末端狗紧邻同色狗时独立入选的概率。 */
    THIEF_PAIRED_CHANCE: 0.05,
    /** 过道巡逻速度（棋盘像素/秒）。 */
    THIEF_WALK_SPEED: 192,
    /** 本关首次出现概率。 */
    THIEF_FIRST_CHANCE: 0.18,
    /** 本关已出现过偷狗贼后的概率。 */
    THIEF_REPEAT_CHANCE: 0.08,

    /** 通关指定主线关卡后解锁每日挑战。 */
    DAILY_AFTER: 10,

    /** 通关指定主线关卡后解锁拼图活动。 */
    PUZZLE_AFTER: 20,

    /** 通关该主线关卡时，在结算界面弹出好评引导。 */
    RATE_POPUP_LEVEL: 4,

    /** 从该关起，结算时尝试展示插屏广告。通关上一关后，每次进入玩法界面时预加载。 */
    INTERSTITIAL_FROM_LEVEL: 6,

    /** 从该关起，关卡中可以生成水晶。 */
    CRYSTAL_START_LEVEL: 10,

    /** 从该关起，普通狗有概率携带炸弹。 */
    BOMB_MIN_LEVEL: 20,
    /** 从第 15 关起，普通狗可携带加时闹钟。 */
    TIME_BONUS_MIN_LEVEL: 15,

    /** 在该关之前，前两扇门初始开放。从该关起，默认只开放第一扇门。 */
    LOCK_START_LEVEL: 2,

    /** 关卡编号为该值的整数倍时，前两扇门初始开放。例如设为 5 时，第 5、10、15 关等适用。请填正整数。 */
    LOCK_INTERVAL: 5,
} as const;
