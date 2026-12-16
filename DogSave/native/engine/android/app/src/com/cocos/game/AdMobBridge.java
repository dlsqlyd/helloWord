package com.cocos.game;

import android.app.Activity;
import android.os.Handler;
import android.os.SystemClock;
import android.view.SurfaceView;
import android.os.Looper;
import android.util.Log;
import android.view.Gravity;
import android.view.View;
import android.widget.FrameLayout;

import com.cocos.lib.CocosHelper;
import com.cocos.lib.JsbBridge;
import com.cocos.lib.JsbBridgeWrapper;

import com.google.android.gms.ads.AdError;
import com.google.android.gms.ads.AdRequest;
import com.google.android.gms.ads.AdSize;
import com.google.android.gms.ads.AdView;
import com.google.android.gms.ads.FullScreenContentCallback;
import com.google.android.gms.ads.LoadAdError;
import com.google.android.gms.ads.MobileAds;
import com.google.android.gms.ads.appopen.AppOpenAd;
import com.google.android.gms.ads.interstitial.InterstitialAd;
import com.google.android.gms.ads.interstitial.InterstitialAdLoadCallback;
import com.google.android.gms.ads.rewarded.RewardedAd;
import com.google.android.gms.ads.rewarded.RewardedAdLoadCallback;

import org.json.JSONObject;

/**
 * AdMob 桥接（Android）。四种格式：开屏 App Open / 插屏 Interstitial / 激励 Rewarded / Banner。
 *
 * ---------------- 和 JS 的通道 ----------------
 * JS → 原生：`native.bridge.sendToNative("admob", json)`，json 里 `{"action": "...", ...}`
 * 原生 → JS：`JsbBridge.sendToScript("admob", json)`，json 里 `{"event": "...", ...}`
 * 收发都在同一个频道 "admob" 上，由 TS 侧的 `AdsBridgeAdMob` 独占分发。
 *
 * ---------------- 广告互斥（重要，是合规要求） ----------------
 * Banner 和全屏广告**不能同时可见**。所以：
 *   · 任何全屏广告 `show` 之前 → `enterFullScreen()`：先藏 banner；
 *   · 全屏广告关闭之后       → `exitFullScreen()`：再把 banner 放回来（如果业务要求常驻）。
 * 同时全屏广告之间也互斥（激励正在播的时候不许弹插屏），用 `sFullScreenShowing` 挡。
 *
 * ---------------- 生命周期 ----------------
 * 每次真实的后台返回都尝试开屏。全屏广告导致的暂停不触发下一条广告。
 *
 * 所有 AdMob 调用都切到 UI 线程；所有回调都切回引擎线程再发事件。
 */
public class AdMobBridge {

    private static final String TAG = "AdMobBridge";
    private static final String CHANNEL = "admob";

    /** onResume 之后延迟这么久再弹，等窗口拿到焦点、SurfaceView 恢复干净 */
    private static final long APP_OPEN_RESUME_DELAY_MS = 800L;

    private static volatile AppActivity sActivity;
    private static boolean sResumed;
    private static boolean sGameThreadReady;
    private static int sResumeGeneration;
    private static boolean sInitializing;
    private static long sAppOpenLoadedAt;
    private static final long APP_OPEN_MAX_AGE_MS = 4 * 60 * 60 * 1000L;
    private static final long RESUME_WINDOW_MS = 3000L;
    private static final Handler sMainHandler = new Handler(Looper.getMainLooper());
    private static final JsbBridgeWrapper.OnScriptEventListener LISTENER = json -> {
        final AppActivity owner = sActivity;
        sMainHandler.post(() -> {
            if (owner != null && owner == sActivity) handle(json);
        });
    };

    // 广告位 id（由 JS 侧 init 传进来，集中放在 AdMobConfig.ts，改 id 不用重新编 Java）
    private static String sRewardedId = "";
    private static String[] sInterstitialIds;
    private static boolean sInterstitialRequested;
    private static boolean sBannerLoading, sBannerReady, sBannerShowPending, sBannerImpressed;
    private static final String COUNT_KEY = "interstitialShown";

    private static int slotIndex(long shown) {
        return shown == 0 ? 0 : shown < 5 ? 1 : 2;
    }

    // 所有状态和计时都在 Android 主线程。主动播放可以提前执行等待中的重试。
    private static final class Retry implements Runnable {
        private static final long[] DELAYS = {30000L, 60000L, 60000L};
        private final Runnable load;
        private int attempts;
        private boolean waiting, exhausted;

        Retry(Runnable load) { this.load = load; }

        void request() {
            if (!waiting && !exhausted) load.run();
        }

        void now() {
            sMainHandler.removeCallbacks(this);
            waiting = false;
            load.run();
        }

        void failed() {
            if (waiting || exhausted) return;
            if (attempts >= DELAYS.length) {
                exhausted = true;
                return;
            }
            waiting = true;
            sMainHandler.postDelayed(this, DELAYS[attempts++]);
        }

        @Override public void run() {
            waiting = false;
            request();
        }

        void reset() {
            sMainHandler.removeCallbacks(this);
            attempts = 0;
            waiting = exhausted = false;
        }
    }

    private static final Retry SDK = new Retry(AdMobBridge::initSdk);
    private static final Retry REWARD = new Retry(AdMobBridge::loadRewarded);
    private static final Retry INTER = new Retry(AdMobBridge::loadInterstitial);
    private static final Retry OPEN = new Retry(AdMobBridge::loadAppOpen);
    private static final Retry BANNER = new Retry(AdMobBridge::showBanner);
    private static String sAppOpenId = "";
    private static String sBannerId = "";

    private static RewardedAd sRewarded;
    private static InterstitialAd sInterstitial;
    private static AppOpenAd sAppOpen;
    private static AdView sBanner;

    private static boolean sSdkInited = false;
    private static boolean sLoadingRewarded = false;
    private static boolean sLoadingInterstitial = false;
    private static boolean sLoadingAppOpen = false;

    /** 业务上是否希望 banner 常驻（hideBanner 之后置 false，全屏广告期间只是临时隐藏） */
    private static boolean sBannerWanted = false;
    /** 当前是否有全屏广告正在展示 */
    private static boolean sFullScreenShowing = false;
    private static boolean sWasInBackground;
    private static Runnable sPendingAppOpen;

    // =====================================================================
    // 生命周期
    // =====================================================================

    /** AppActivity.onCreate 调一次。注册 JS 频道。 */
    public static void attach(AppActivity activity) {
        if (sActivity == activity) return;
        if (sActivity != null) detach(sActivity);
        sActivity = activity;
        JsbBridgeWrapper.getInstance().addScriptEventListener(CHANNEL, LISTENER);
    }

    public static void detach(AppActivity activity) {
        if (activity != sActivity) return;
        JsbBridgeWrapper.getInstance().removeScriptEventListener(CHANNEL, LISTENER);
        cancelPendingAppOpen("activity_destroyed");
        failPendingBanner("activity_destroyed");
        sResumed = sFullScreenShowing = sBannerWanted = false;
        sInterstitialRequested = sBannerLoading = sBannerReady = sBannerImpressed = false;
        SDK.reset();
        REWARD.reset();
        INTER.reset();
        OPEN.reset();
        BANNER.reset();
        sWasInBackground = false;
        sRewarded = null;
        sInterstitial = null;
        sAppOpen = null;
        sLoadingRewarded = sLoadingInterstitial = sLoadingAppOpen = false;
        sInitializing = sSdkInited = false;
        sAppOpenId = "";
        sActivity = null;
        if (sBanner != null) {
            sBanner.destroy();
            sBanner = null;
        }
    }

    public static void onResume(AppActivity activity) {
        if (activity != sActivity) return;
        sResumed = true;
        sGameThreadReady = false;
        final int generation = ++sResumeGeneration;
        // 窗口拿到焦点时游戏线程可能仍在恢复，先确认本轮能执行 Cocos 任务。
        CocosHelper.runOnGameThread(() -> sMainHandler.post(() -> {
            if (sResumed && activity == sActivity && generation == sResumeGeneration) {
                sGameThreadReady = true;
            }
        }));
        boolean fromBackground = sWasInBackground;
        sWasInBackground = false;
        if (sBanner != null) sBanner.resume();
        if (sFullScreenShowing) return;

        // 即使 SDK 还在初始化，也给本次回前台留出等待素材的窗口。
        if (fromBackground) scheduleAppOpenShow();
    }

    public static void onPause(AppActivity activity) {
        if (activity != sActivity) return;
        sResumed = false;
        cancelPendingAppOpen("paused");
        if (sBanner != null) sBanner.pause();
    }

    public static void onStop(AppActivity activity) {
        if (activity != sActivity) return;
        sWasInBackground = !sFullScreenShowing;
    }

    private static boolean canPresent() {
        if (!sResumed || sFullScreenShowing || sActivity == null || sActivity.isFinishing()
                || sActivity.isDestroyed() || !sActivity.hasWindowFocus()) return false;
        SurfaceView surface = sActivity.getSurfaceView();
        return surface != null && surface.isShown() && surface.getHolder().getSurface().isValid();
    }

    private static void scheduleAppOpenShow() {
        cancelPendingAppOpen("superseded");
        FirebaseBridge.adShow(FirebaseBridge.AD_TYPE_APP_OPEN);
        if (!sResumed || sFullScreenShowing) {
            FirebaseBridge.adShowFail(FirebaseBridge.AD_TYPE_APP_OPEN, -2,
                    !sResumed ? "not_resumed" : "fullscreen_busy");
            emit("appopen_closed", "{\"showed\":false}");
            return;
        }
        if (sSdkInited) OPEN.now();
        else if (sAppOpenId.length() > 0) SDK.now();
        final long deadline = SystemClock.elapsedRealtime() + RESUME_WINDOW_MS;
        sPendingAppOpen = new Runnable() {
            @Override public void run() {
                if (sPendingAppOpen != this) return;
                long now = SystemClock.elapsedRealtime();
                if (!sResumed || sFullScreenShowing || now >= deadline) {
                    Log.d(TAG, "appopen cancelled: ready=" + sGameThreadReady
                            + " window=" + canPresent() + " loaded=" + (sAppOpen != null));
                    cancelPendingAppOpen(!sResumed ? "paused" : sFullScreenShowing ? "fullscreen_busy"
                            : !sGameThreadReady ? "game_thread_timeout" : !canPresent() ? "window_timeout"
                            : sAppOpen == null ? "load_timeout" : "resume_timeout");
                    return;
                }
                // 只在本次恢复窗口内等焦点、Surface 和素材，不能在游戏中途迟到弹出。
                if (!sGameThreadReady || !canPresent() || sAppOpen == null) {
                    sMainHandler.postDelayed(this, 150L);
                    return;
                }
                sPendingAppOpen = null;
                showAppOpenNow();
            }
        };
        sMainHandler.postDelayed(sPendingAppOpen, APP_OPEN_RESUME_DELAY_MS);
    }

    private static void cancelPendingAppOpen(String reason) {
        if (sPendingAppOpen == null) return;
        sMainHandler.removeCallbacks(sPendingAppOpen);
        sPendingAppOpen = null;
        FirebaseBridge.adShowFail(FirebaseBridge.AD_TYPE_APP_OPEN, -2, reason);
        emit("appopen_closed", "{\"showed\":false}");
    }

    // JS 指令分发
    // =====================================================================

    private static void handle(String json) {
        if (json == null) return;
        try {
            JSONObject o = new JSONObject(json);
            String action = o.optString("action", "");
            Log.i(TAG, "action=" + action);

            if ("init".equals(action)) {
                sRewardedId = o.optString("rewarded", "");
                org.json.JSONArray ids = o.getJSONArray("interstitials");
                sInterstitialIds = new String[]{ids.getString(0), ids.getString(1), ids.getString(2)};
                sAppOpenId = o.optString("appopen", "");
                sBannerId = o.optString("banner", "");
                SDK.request();
            } else if ("loadRewarded".equals(action)) {
                REWARD.now();
            } else if ("showRewarded".equals(action)) {
                showRewarded();
            } else if ("loadInterstitial".equals(action)) {
                if (sSdkInited) INTER.request();
                else sInterstitialRequested = true;
            } else if ("showInterstitial".equals(action)) {
                showInterstitial();
            } else if ("loadAppOpen".equals(action)) {
                OPEN.request();
            } else if ("showAppOpen".equals(action)) {
                scheduleAppOpenShow();
            } else if ("showBanner".equals(action)) {
                sBannerWanted = true;
                if (sSdkInited) BANNER.now();
                else if (!sInitializing && sBannerId.length() > 0) SDK.request();
            } else if ("hideBanner".equals(action)) {
                hideBanner(true);
            }
        } catch (Throwable t) {
            Log.e(TAG, "handle failed: " + json, t);
        }
    }

    // =====================================================================
    // SDK 初始化
    // =====================================================================

    private static void initSdk() {
        final AppActivity owner = sActivity;
        if (owner == null || sInitializing) return;
        if (sSdkInited) {
            preload();
            return;
        }
        sInitializing = true;
        try {
            MobileAds.initialize(owner, status -> sMainHandler.post(() -> {
                if (owner != sActivity) return;
                sInitializing = false;
                SDK.reset();
                sSdkInited = true;
                emit("sdk_ready", "{}");
                preload();
                if (sBannerWanted) showBanner();
            }));
        } catch (RuntimeException e) {
            sInitializing = false;
            SDK.failed();
            Log.e(TAG, "MobileAds.initialize failed", e);
            emit("sdk_fail", "{\"msg\":" + JSONObject.quote(e.toString()) + "}");
        }
    }

    private static void preload() {
        REWARD.request();
        OPEN.request();
        if (sInterstitialRequested) {
            sInterstitialRequested = false;
            INTER.request();
        }
    }

    private static void loadRewarded() {
        if (!sSdkInited) {
            SDK.now();
            return;
        }
        final AppActivity owner = sActivity;
        if (owner == null || sLoadingRewarded) return;
        // SDK 可能在脚本注册 load 回调之前就已缓存好下一条。
        if (sRewarded != null) {
            emit("rewarded_loaded", "{}");
            return;
        }
        sLoadingRewarded = true;
        FirebaseBridge.adLoadRequest(FirebaseBridge.AD_TYPE_REWARDED);
        try {
            RewardedAd.load(owner, sRewardedId, new AdRequest.Builder().build(), new RewardedAdLoadCallback() {
                @Override public void onAdLoaded(RewardedAd ad) {
                    if (owner != sActivity) return;
                    sLoadingRewarded = false;
                    sRewarded = ad;
                    REWARD.reset();
                    FirebaseBridge.adLoadSuccess(FirebaseBridge.AD_TYPE_REWARDED);
                    emit("rewarded_loaded", "{}");
                }
                @Override public void onAdFailedToLoad(LoadAdError error) {
                    if (owner != sActivity) return;
                    sLoadingRewarded = false;
                    loadFailed(REWARD, "rewarded", error.getCode(), error.getMessage());
                }
            });
        } catch (RuntimeException e) {
            sLoadingRewarded = false;
            loadFailed(REWARD, "rewarded", -1, e.toString());
        }
    }

    private static void loadInterstitial() {
        final AppActivity owner = sActivity;
        if (owner == null || !sSdkInited || sLoadingInterstitial || sInterstitial != null) return;
        sLoadingInterstitial = true;
        FirebaseBridge.adLoadRequest(FirebaseBridge.AD_TYPE_INTERSTITIAL);
        try {
            long shown = owner.getSharedPreferences("admob", 0).getLong(COUNT_KEY, 0L);
            InterstitialAd.load(owner, sInterstitialIds[slotIndex(shown)], new AdRequest.Builder().build(), new InterstitialAdLoadCallback() {
                @Override public void onAdLoaded(InterstitialAd ad) {
                    if (owner != sActivity) return;
                    sLoadingInterstitial = false;
                    sInterstitial = ad;
                    INTER.reset();
                    FirebaseBridge.adLoadSuccess(FirebaseBridge.AD_TYPE_INTERSTITIAL);
                    emit("interstitial_loaded", "{}");
                }
                @Override public void onAdFailedToLoad(LoadAdError error) {
                    if (owner != sActivity) return;
                    sLoadingInterstitial = false;
                    loadFailed(INTER, "interstitial", error.getCode(), error.getMessage());
                }
            });
        } catch (RuntimeException e) {
            sLoadingInterstitial = false;
            loadFailed(INTER, "interstitial", -1, e.toString());
        }
    }

    private static void loadAppOpen() {
        final AppActivity owner = sActivity;
        if (owner == null || !sSdkInited || sLoadingAppOpen) return;
        if (sAppOpen != null && SystemClock.elapsedRealtime() - sAppOpenLoadedAt < APP_OPEN_MAX_AGE_MS) return;
        sAppOpen = null;
        sLoadingAppOpen = true;
        FirebaseBridge.adLoadRequest(FirebaseBridge.AD_TYPE_APP_OPEN);
        try {
            AppOpenAd.load(owner, sAppOpenId, new AdRequest.Builder().build(), new AppOpenAd.AppOpenAdLoadCallback() {
                @Override public void onAdLoaded(AppOpenAd ad) {
                    if (owner != sActivity) return;
                    sLoadingAppOpen = false;
                    sAppOpen = ad;
                    sAppOpenLoadedAt = SystemClock.elapsedRealtime();
                    OPEN.reset();
                    FirebaseBridge.adLoadSuccess(FirebaseBridge.AD_TYPE_APP_OPEN);
                    emit("appopen_loaded", "{}");
                }
                @Override public void onAdFailedToLoad(LoadAdError error) {
                    if (owner != sActivity) return;
                    sLoadingAppOpen = false;
                    loadFailed(OPEN, "appopen", error.getCode(), error.getMessage());
                }
            });
        } catch (RuntimeException e) {
            sLoadingAppOpen = false;
            loadFailed(OPEN, "appopen", -1, e.toString());
        }
    }

    private static void loadFailed(Retry retry, String format, int code, String message) {
        retry.failed();
        Log.w(TAG, format + " load failed " + code + ": " + message);
        FirebaseBridge.adLoadFail(adTypeOf(format), code, message);
        emit(format + "_failed", "{\"code\":" + code + ",\"msg\":" + JSONObject.quote(message) + "}");
    }

    /** AdMobBridge 内部格式名 → 打点参数 ad_type（只有 appopen 带下划线） */
    private static String adTypeOf(String format) {
        return "appopen".equals(format) ? FirebaseBridge.AD_TYPE_APP_OPEN : format;
    }

    private static void showRewarded() {
        final RewardedAd ad = sRewarded;
        FirebaseBridge.adShow(FirebaseBridge.AD_TYPE_REWARDED);
        if (ad == null || !canPresent()) {
            Log.d(TAG, "rewarded skipped: loaded=" + (ad != null) + " window=" + canPresent());
            FirebaseBridge.adShowFail(FirebaseBridge.AD_TYPE_REWARDED, -2,
                    ad == null ? "not_loaded" : "not_presentable");
            emit("rewarded_closed", "{\"showed\":false}");
            if (ad == null) REWARD.now();
            return;
        }
        sRewarded = null;
        Presentation session = new Presentation("rewarded", AdMobBridge::loadRewarded);
        try {
            ad.setFullScreenContentCallback(session);
            ad.show(sActivity, item -> {
                if (session.active()) emit("rewarded_earned", "{\"amount\":" + item.getAmount() + "}");
            });
        } catch (RuntimeException e) {
            session.failed(-1, e.toString());
        }
    }

    private static void showInterstitial() {
        final InterstitialAd ad = sInterstitial;
        FirebaseBridge.adShow(FirebaseBridge.AD_TYPE_INTERSTITIAL);
        if (ad == null || !canPresent()) {
            Log.d(TAG, "interstitial skipped: loaded=" + (ad != null) + " window=" + canPresent());
            FirebaseBridge.adShowFail(FirebaseBridge.AD_TYPE_INTERSTITIAL, -2,
                    ad == null ? "not_loaded" : "not_presentable");
            emit("interstitial_closed", "{\"showed\":false}");
            if (ad == null) {
                if (sSdkInited) INTER.now();
                else {
                    sInterstitialRequested = true;
                    SDK.now();
                }
            }
            return;
        }
        sInterstitial = null;
        Presentation session = new Presentation("interstitial", null);
        try {
            ad.setFullScreenContentCallback(session);
            ad.show(sActivity);
        } catch (RuntimeException e) {
            session.failed(-1, e.toString());
        }
    }

    private static void showAppOpenNow() {
        final AppOpenAd ad = sAppOpen;
        sAppOpen = null;
        Presentation session = new Presentation("appopen", AdMobBridge::loadAppOpen);
        try {
            ad.setFullScreenContentCallback(session);
            ad.show(sActivity);
        } catch (RuntimeException e) {
            session.failed(-1, e.toString());
        }
    }

    // 只在主线程消费缓存、进入全屏、结束并补货，防止两种广告同时占用 Activity。
    private static final class Presentation extends FullScreenContentCallback {
        final AppActivity owner = sActivity;
        final String format;
        final Runnable reload;
        boolean finished, showed;

        Presentation(String format, Runnable reload) {
            this.format = format;
            this.reload = reload;
            cancelPendingAppOpen("fullscreen_busy");
            enterFullScreen();
        }

        boolean active() { return !finished && owner == sActivity; }

        @Override public void onAdShowedFullScreenContent() {
            if (!active() || showed) return;
            showed = true;
            if ("interstitial".equals(format)) {
                android.content.SharedPreferences prefs = owner.getSharedPreferences("admob", 0);
                prefs.edit().putLong(COUNT_KEY, prefs.getLong(COUNT_KEY, 0L) + 1L).apply();
            }
            FirebaseBridge.adShowSuccess(adTypeOf(format));
            emit(format + "_shown", "{}");
        }

        @Override public void onAdFailedToShowFullScreenContent(AdError err) {
            failed(err.getCode(), err.getMessage());
        }

        void failed(int code, String reason) {
            Log.w(TAG, format + " show failed: " + reason);
            if (active() && !showed) FirebaseBridge.adShowFail(adTypeOf(format), code, reason);
            close(false);
        }

        @Override public void onAdDismissedFullScreenContent() {
            close(true);
        }

        private void close(boolean showed) {
            if (!active()) return;
            finished = true;
            exitFullScreen();
            emit(format + "_closed", "{\"showed\":" + showed + "}");
            if (reload != null) reload.run();
        }
    }

    // 关卡首次布局发生在广告加载之前，直接使用与实际广告相同的尺寸。
    private static final AdSize BANNER_SIZE = AdSize.BANNER;

    public static int getBannerHeightPx() {
        final Activity activity = sActivity;
        return activity == null ? 0 : BANNER_SIZE.getHeightInPixels(activity);
    }

    private static void showBanner() {
        if (sActivity == null || sBannerId.length() == 0) return;
        if (!sBannerWanted || !sSdkInited) return;
        try {
            if (sBanner == null) {
                final AdView view = new AdView(sActivity);
                view.setAdUnitId(sBannerId);
                view.setAdSize(BANNER_SIZE);
                view.setAdListener(new com.google.android.gms.ads.AdListener() {
                    @Override public void onAdLoaded() {
                        if (view != sBanner) return;
                        failPendingBanner("replaced_before_impression");
                        sBannerImpressed = false;
                        sBannerLoading = false;
                        sBannerReady = true;
                        BANNER.reset();
                        FirebaseBridge.adLoadSuccess(FirebaseBridge.AD_TYPE_BANNER);
                        updateBannerVisibility();
                    }

                    @Override public void onAdImpression() {
                        if (view != sBanner || !sBannerShowPending) return;
                        sBannerShowPending = false;
                        sBannerImpressed = true;
                        FirebaseBridge.adShowSuccess(FirebaseBridge.AD_TYPE_BANNER);
                    }

                    @Override public void onAdFailedToLoad(LoadAdError error) {
                        if (view != sBanner) return;
                        failPendingBanner("load_failed_before_impression");
                        sBannerLoading = sBannerReady = false;
                        updateBannerVisibility();
                        loadFailed(BANNER, "banner", error.getCode(), error.getMessage());
                    }
                });
                sActivity.addContentView(view, new FrameLayout.LayoutParams(
                        FrameLayout.LayoutParams.WRAP_CONTENT, FrameLayout.LayoutParams.WRAP_CONTENT,
                        Gravity.BOTTOM | Gravity.CENTER_HORIZONTAL));
                sBanner = view;
            }
            updateBannerVisibility();
            if (!sBannerLoading && !sBannerReady) {
                sBannerLoading = true;
                FirebaseBridge.adLoadRequest(FirebaseBridge.AD_TYPE_BANNER);
                sBanner.loadAd(new AdRequest.Builder().build());
            }
        } catch (RuntimeException e) {
            sBannerLoading = false;
            loadFailed(BANNER, "banner", -1, e.toString());
        }
    }

    private static void failPendingBanner(String reason) {
        if (!sBannerShowPending) return;
        sBannerShowPending = false;
        FirebaseBridge.adShowFail(FirebaseBridge.AD_TYPE_BANNER, -2, reason);
    }

    private static void updateBannerVisibility() {
        if (sBanner == null) return;
        boolean visible = sBannerReady && sBannerWanted && !sFullScreenShowing;
        // 同一素材暂时隐藏再恢复时不重复计曝光。仅 SDK 曝光回调算成功。
        if (visible && !sBannerImpressed && !sBannerShowPending) {
            sBannerShowPending = true;
            FirebaseBridge.adShow(FirebaseBridge.AD_TYPE_BANNER);
        }
        try {
            sBanner.setVisibility(visible ? View.VISIBLE : View.GONE);
        } catch (RuntimeException e) {
            failPendingBanner("visibility_error");
            Log.e(TAG, "banner visibility failed", e);
            return;
        }
        if (visible) emit("banner_shown", "{}");
    }

    /**
     * @param permanent true = 业务上真的不要 banner 了（用户关掉）；false = 只是全屏广告期间临时藏
     */
    private static void hideBanner(boolean permanent) {
        if (permanent) sBannerWanted = false;
        failPendingBanner(permanent ? "hidden_before_impression" : "fullscreen_busy");
        if (sActivity == null) return;
        sActivity.runOnUiThread(new Runnable() {
            @Override
            public void run() {
                if (sBanner != null) {
                    sBanner.setVisibility(View.GONE);
                }
            }
        });
    }

    // =====================================================================
    // 互斥
    // =====================================================================

    private static void enterFullScreen() {
        sFullScreenShowing = true;
        hideBanner(false);
    }

    private static void exitFullScreen() {
        sFullScreenShowing = false;
        updateBannerVisibility();
    }

    // =====================================================================
    // 事件发回 JS
    // =====================================================================

    private static void emit(final String event, final String extraJson) {
        final AppActivity owner = sActivity;
        if (owner == null) return;
        CocosHelper.runOnGameThread(new Runnable() {
            @Override
            public void run() {
                try {
                    if (owner != sActivity) return;
                    JSONObject o = (extraJson == null || extraJson.length() == 0)
                        ? new JSONObject() : new JSONObject(extraJson);
                    o.put("event", event);
                    JsbBridge.sendToScript(CHANNEL, o.toString());
                } catch (Throwable t) {
                    Log.e(TAG, "emit failed: " + event, t);
                }
            }
        });
    }

    private static String escape(String s) {
        if (s == null) return "";
        return s.replace("\\", "\\\\").replace("\"", "\\\"").replace("\n", " ");
    }
}
