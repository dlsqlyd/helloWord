/** 主线关卡配置。AFTER 表示通关后解锁，FROM / START 表示包含该关。 */
export const LevelRules = {
    /** 通关第几关后，主线开始出现偷狗贼。 */
    THIEF_AFTER: 30,
    /** 偷狗贼刷新判定间隔（秒）。 */
    THIEF_INTERVAL: 10,
    /** 单个偷狗贼最多寻找目标的秒数，超时后步行离场。 */
    THIEF_SEARCH_SECONDS: 20,
    /** 本关首次出现概率。 */
    THIEF_FIRST_CHANCE: 0.2,
    /** 本关已出现过偷狗贼后的概率。 */
    THIEF_REPEAT_CHANCE: 0.1,

    /** 通关指定主线关卡后解锁每日挑战。 */
    DAILY_AFTER: 10,

    /** 通关指定主线关卡后解锁拼图活动。 */
    PUZZLE_AFTER: 20,

    /** 通关该主线关卡时，在结算界面弹出好评引导。 */
    RATE_POPUP_LEVEL: 4,

    /** 从该关起，结算时尝试展示插屏广告。通关上一关后，每次进入玩法界面时预加载。 */
    INTERSTITIAL_FROM_LEVEL: 6,

    /** 从该关起，关卡中可以生成水晶。 */
    CRYSTAL_START_LEVEL: 20,

    /** 从该关起，普通狗有概率携带炸弹。 */
    BOMB_MIN_LEVEL: 30,

    /** 在该关之前，前两扇门初始开放。从该关起，默认只开放第一扇门。 */
    LOCK_START_LEVEL: 2,

    /** 关卡编号为该值的整数倍时，前两扇门初始开放。例如设为 5 时，第 5、10、15 关等适用。请填正整数。 */
    LOCK_INTERVAL: 5,
} as const;
