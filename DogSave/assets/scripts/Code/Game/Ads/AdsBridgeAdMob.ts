import { native, sys } from "cc";
import { Log } from "../../../Mono/Module/Log/Log";
import { AdMobConfig } from "./AdMobConfig";
import { AdsErrorKind, IAdsBridge, IAdsShowObserver } from "./IAdsBridge";

/**
 * AdMob 的 TS 桥接（Android）。
 *
 * 通道：和 `com.cocos.game.AdMobBridge` 共用频道 `"admob"`。
 *   · 下行 `native.bridge.sendToNative("admob", {action, ...})`
 *   · 上行 `native.bridge.onNative = (event, data) => ...`（**全局只能有一个**，这里独占）
 *
 * 这个类只做"翻译"：把 AdMob 的四个事件（loaded / failed / earned / closed）
 * 翻成 `IAdsBridge` 的语义，再加三个非激励格式的直通方法。所有业务策略
 * （CD、关卡条件、互斥）都在 `AdsManager` 里，不放这里。
 */
export class AdsBridgeAdMob implements IAdsBridge
{
    public readonly name: string = "admob";

    public get available(): boolean
    {
        return sys.isNative && sys.platform === sys.Platform.ANDROID;
    }

    /** 激励位只有一个，但接口要数组 */
    public readonly unitIds: readonly string[] = [AdMobConfig.REWARDED];

    // ---------------- 回调槽 ----------------

    /** 最近一次 `load()` 的结束回调（原生只回"这个格式加载好了"，不带 id） */
    private _pendingLoad: ((ok: boolean, kind: AdsErrorKind, rawCode: number) => void) = null;

    /** 正在播的激励视频观察者 */
    private _rewardObserver: IAdsShowObserver = null;

    /** 插屏关闭回调（showed=true 表示真的播出来了） */
    private _interstitialCb: ((showed: boolean) => void) = null;

    /** 开屏关闭回调 */
    private _appOpenCb: ((showed: boolean) => void) = null;

    private _inited: boolean = false;

    // =====================================================================
    // 生命周期
    // =====================================================================

    public init(): void
    {
        if (!this.available || this._inited) return;
        this._inited = true;

        try
        {
            // ⚠️ onNative 是全局单例，只能被一个人覆盖。整个工程里由这里独占，
            //    别的模块要收原生事件只能通过这里转发（目前没有别的模块需要）。
            native.bridge.onNative = (event: string, data: string) => this.onNative(event, data);

            this.send({
                action: "init",
                rewarded: AdMobConfig.REWARDED,
                interstitial: AdMobConfig.INTERSTITIAL,
                appopen: AdMobConfig.APP_OPEN,
                banner: AdMobConfig.BANNER,
            });
            Log.debug("[Ads] AdMob 桥接已初始化（测试广告位）");
        }
        catch (e)
        {
            Log.error("[Ads] AdMob 初始化失败: " + e);
        }
    }

    public destroy(): void
    {
        this._pendingLoad = null;
        this._rewardObserver = null;
        this._interstitialCb = null;
        this._appOpenCb = null;
        this._inited = false;
    }

    // =====================================================================
    // IAdsBridge：激励
    // =====================================================================

    public load(unitId: string, onDone: (ok: boolean, kind: AdsErrorKind, rawCode: number) => void): void
    {
        if (!this.available) return;
        this._pendingLoad = onDone;
        this.send({ action: "loadRewarded" });
    }

    public show(unitId: string, buttonId: string, observer: IAdsShowObserver): void
    {
        if (!this.available) return;
        this._rewardObserver = observer;
        this.send({ action: "showRewarded" });
    }

    // =====================================================================
    // 非激励格式
    // =====================================================================

    public loadInterstitial(): void
    {
        if (!this.available) return;
        this.send({ action: "loadInterstitial" });
    }

    /** 播插屏。`cb(showed)`：true = 真的播出来了，false = 没货/失败 */
    public showInterstitial(cb: (showed: boolean) => void): void
    {
        if (!this.available)
        {
            cb?.(false);
            return;
        }
        this._interstitialCb = cb;
        this.send({ action: "showInterstitial" });
    }

    public loadAppOpen(): void
    {
        if (!this.available) return;
        this.send({ action: "loadAppOpen" });
    }

    /**
     * 开屏一般由原生在 `onResume` 自动弹（见 AdMobBridge.onResume），
     * 这里保留手动入口，给"启动时先弹一次"这种需求用。
     */
    public showAppOpen(cb: (showed: boolean) => void): void
    {
        if (!this.available)
        {
            cb?.(false);
            return;
        }
        this._appOpenCb = cb;
        this.send({ action: "showAppOpen" });
    }

    public showBanner(): void
    {
        if (!this.available) return;
        this.send({ action: "showBanner" });
    }

    public hideBanner(): void
    {
        if (!this.available) return;
        this.send({ action: "hideBanner" });
    }

    // =====================================================================
    // 上行事件
    // =====================================================================

    private onNative(event: string, data: string): void
    {
        let obj: any = null;
        try
        {
            obj = (data == null || data.length === 0) ? {} : JSON.parse(data);
        }
        catch (e)
        {
            obj = {};
        }

        switch (event)
        {
            case "sdk_ready":
                Log.debug("[Ads] AdMob SDK 就绪");
                break;

            case "sdk_fail":
                Log.error("[Ads] AdMob SDK 初始化失败: " + (obj.msg || ""));
                break;

            // ---------------- 激励 ----------------
            case "rewarded_loaded":
                this.flushLoad(true, AdsErrorKind.None, 0);
                break;

            case "rewarded_failed":
                this.flushLoad(false, this.kindOf(obj), obj.code | 0);
                break;

            case "rewarded_earned":
                this._rewardObserver?.onEarnedReward();
                break;

            case "rewarded_closed":
            {
                const ob = this._rewardObserver;
                this._rewardObserver = null;
                // 原生这边 `onEarnedReward` 和 `onClosed` 是分开来的，closed 只表示"关掉了"，
                // 是否发奖励由 earned 决定 —— 所以这里传 true 不会误发（和 IAdsBridge 的约定一致）
                ob?.onClosed(true);
                break;
            }

            // ---------------- 插屏 ----------------
            case "interstitial_loaded":
                break;

            case "interstitial_closed":
            {
                const cb = this._interstitialCb;
                this._interstitialCb = null;
                cb?.(!!obj.showed);
                break;
            }

            // ---------------- 开屏 ----------------
            case "appopen_loaded":
                break;

            case "appopen_closed":
            {
                const cb = this._appOpenCb;
                this._appOpenCb = null;
                cb?.(!!obj.showed);
                break;
            }

            // ---------------- Banner ----------------
            case "banner_shown":
                Log.debug("[Ads] banner 已显示");
                break;

            case "banner_failed":
                Log.warning("[Ads] banner 失败: " + (obj.msg || ""));
                break;

            default:
                break;
        }
    }

    private flushLoad(ok: boolean, kind: AdsErrorKind, rawCode: number): void
    {
        const cb = this._pendingLoad;
        this._pendingLoad = null;
        cb?.(ok, kind, rawCode);
    }

    private kindOf(obj: any): AdsErrorKind
    {
        // AdMob 的 "no fill" 是 code 3
        return (obj != null && (obj.code | 0) === 3) ? AdsErrorKind.NoFill : AdsErrorKind.Other;
    }

    private send(payload: any): void
    {
        try
        {
            native.bridge.sendToNative("admob", JSON.stringify(payload));
        }
        catch (e)
        {
            Log.error("[Ads] 发送原生指令失败: " + JSON.stringify(payload) + " " + e);
        }
    }
}
