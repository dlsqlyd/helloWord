import { CacheManager } from "../Module/Player/CacheManager";
import { LevelRules } from "./LevelRules";
import type { LevelConfig } from "./GameDataManager";

// 主线沿用原缓存，避免更新后重复提醒。
const hardKeys = {
    Main: "HardTenths",
    Puzzle: "PuzzleHardTenths",
    Calendar: "CalendarHardTenths",
};
type FeedbackMode = keyof typeof hardKeys;

export interface Highlights { iq?: number; seconds?: number; streak?: number }

export class LevelFeedback {
    private total = 0;
    private cleared = 0;
    private peak = 60;
    private previous = 60;
    private main = false;
    private level: LevelConfig;
    enabled = false;
    elapsed = 0;
    hard = false;

    static get streak() { return CacheManager.instance.getInt("MainStreak"); }
    static resetStreak() { CacheManager.instance.setInt("MainStreak", 0); }
    static isHard(id: number, difficulty: number, mode: FeedbackMode) {
        return id > LevelRules.FEEDBACK_AFTER && difficulty > 45 && difficulty > CacheManager.instance.getInt(hardKeys[mode]) / 10 + 5;
    }

    begin(level: LevelConfig, mode: FeedbackMode) {
        this.level = level;
        this.main = mode === "Main";
        this.enabled = level.id > LevelRules.FEEDBACK_AFTER;
        this.hard = false;
        this.elapsed = 0;
        if (!this.enabled) return;
        this.total = level.chairs.reduce((n,c) => n + c.dogs.filter(x => x > 0).length, 0);
        this.cleared = 0;
        this.peak = 60;
        this.previous = CacheManager.instance.getInt("PeakIQTenths", 600) / 10;
        this.hard = LevelFeedback.isHard(level.id, level.difficulty, mode);
        if (this.hard) CacheManager.instance.setInt(hardKeys[mode], Math.round(level.difficulty * 10));
    }

    eliminate(count: number) {
        if (!this.enabled) return 60;
        this.cleared = Math.min(this.total, this.cleared + count);
        const gain = 15 * Math.sqrt(this.level.difficulty - 10 || 0) * this.cleared / Math.max(1, this.total);
        const iq = Math.max(60, Math.round((60 + gain - 30 * this.elapsed / this.level.time) * 10) / 10);
        if (iq > this.peak) {
            this.peak = iq;
            if (iq > this.previous) CacheManager.instance.setInt("PeakIQTenths", Math.round(iq * 10));
        }
        return iq;
    }

    finish(win: boolean): Highlights {
        const records: Highlights = {};
        if (!this.enabled || !this.main) return records;
        const cache = CacheManager.instance;
        const streak = win ? LevelFeedback.streak + 1 : 0;
        cache.setInt("MainStreak", streak);
        if (!win) return records;
        if (this.peak > this.previous) records.iq = this.peak;
        if (streak > cache.getInt("BestMainStreak")) {
            cache.setInt("BestMainStreak", streak);
            records.streak = streak;
        }
        if (this.elapsed * 3 < this.level.time * 2) {
            const key = "FastestMs_" + this.level.id;
            cache.setInt(key, Math.min(cache.getInt(key, 2147483647), Math.round(this.elapsed * 1000)));
            records.seconds = Math.floor(this.elapsed);
        }
        return records;
    }
}
