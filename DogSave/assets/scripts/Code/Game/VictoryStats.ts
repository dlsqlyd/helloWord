import { CacheManager } from "../Module/Player/CacheManager";

export type Grade = "Plus" | "S" | "A";
export interface Goal {
    target: number;
    count: number;
    items: number[];
}

export function grade(value: number, standard: number, time: boolean): Grade {
    if (value * 3 < standard * 2) return "Plus";
    if (time ? value * 5 < standard * 4 : value < standard) return "S";
    return "A";
}

// 以主线累计胜场为唯一进度。10、22、37、52…胜时结算本轮礼包。
export class WinRewards {
    private static goal(total: number): Goal {
        const cache = CacheManager.instance;
        const target = total < 10 ? 10 : total < 22 ? 12 : 15;
        const count = total < 10 ? total : total < 22 ? total - 10 : (total - 22) % 15;
        const key = "WinGiftPair";
        let pair = cache.getInt(key);
        const ids = [1, 3, 4, 5];
        // 旧礼包中只替换已下线的加时道具，保留另一件和原有进度。
        if (Math.floor(pair / 10) === 2 || pair % 10 === 2) {
            const other = pair % 10 === 2 ? Math.floor(pair / 10) : pair % 10;
            const pool = ids.filter(id => id !== other);
            const replacement = pool[Math.floor(Math.random() * pool.length)];
            pair = pair % 10 === 2 ? other * 10 + replacement : replacement * 10 + other;
            cache.setInt(key, pair);
        }
        if (!pair) {
            const first = ids.splice(Math.floor(Math.random() * ids.length), 1)[0];
            pair = first * 10 + ids[Math.floor(Math.random() * ids.length)];
            cache.setInt(key, pair);
        }
        return { target, count, items: [Math.floor(pair / 10), pair % 10] };
    }

    static advance(): Goal {
        const cache = CacheManager.instance;
        const total = cache.getInt("GiftWins");
        const goal = this.goal(total);
        cache.setInt("GiftWins", total + 1);
        goal.count++;
        return goal;
    }

    // 结算动画结束时发放。进程中途退出则在下次读取库存后补发。
    static claim(add: (id: number) => void): Goal | null {
        const cache = CacheManager.instance;
        const wins = cache.getInt("GiftWins");
        if (!wins || cache.getInt("GiftClaimed") >= wins) return null;
        const goal = this.goal(wins - 1);
        if (goal.count + 1 !== goal.target) return null;
        for (const id of goal.items) add(id);
        cache.setInt("GiftClaimed", wins);
        cache.setInt("WinGiftPair", 0);
        return this.goal(wins);
    }
}
