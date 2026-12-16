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
    private static String sInterstitialId = "";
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
        cancelPendingAppOpen();
        sResumed = sFullScreenShowing = sBannerWanted = false;
        sWasInBackground = false;
        sRewarded = null;
        sInterstitial = null;
        sAppOpen = null;
        sLoadingRewarded = sLoadingInterstitial = sLoadingAppOpen = false;
        sInitializing = false;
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
        if (sSdkInited) preload();
        // 即使 SDK 还在初始化，也给本次回前台留出等待素材的窗口。
        if (fromBackground) scheduleAppOpenShow();
    }

    public static void onPause(AppActivity activity) {
        if (activity != sActivity) return;
        sResumed = false;
        cancelPendingAppOpen();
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
        cancelPendingAppOpen();
        if (!sResumed || sFullScreenShowing) {
            emit("appopen_closed", "{\"showed\":false}");
            return;
        }
        loadAppOpen();
        final long deadline = SystemClock.elapsedRealtime() + RESUME_WINDOW_MS;
        sPendingAppOpen = new Runnable() {
            @Override public void run() {
                if (sPendingAppOpen != this) return;
                long now = SystemClock.elapsedRealtime();
                if (!sResumed || sFullScreenShowing || now >= deadline) {
                    Log.d(TAG, "appopen cancelled: ready=" + sGameThreadReady
                            + " window=" + canPresent() + " loaded=" + (sAppOpen != null));
                    cancelPendingAppOpen();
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

    private static void cancelPendingAppOpen() {
        if (sPendingAppOpen == null) return;
        sMainHandler.removeCallbacks(sPendingAppOpen);
        sPendingAppOpen = null;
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
                sInterstitialId = o.optString("interstitial", "");
                sAppOpenId = o.optString("appopen", "");
                sBannerId = o.optString("banner", "");
                initSdk();
            } else if ("loadRewarded".equals(action)) {
                loadRewarded();
            } else if ("showRewarded".equals(action)) {
                showRewarded();
            } else if ("loadInterstitial".equals(action)) {
                loadInterstitial();
            } else if ("showInterstitial".equals(action)) {
                showInterstitial();
            } else if ("loadAppOpen".equals(action)) {
                loadAppOpen();
            } else if ("showAppOpen".equals(action)) {
                scheduleAppOpenShow();
            } else if ("showBanner".equals(action)) {
                showBanner();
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
                sSdkInited = true;
                emit("sdk_ready", "{}");
                preload();
                if (sBannerWanted) showBanner();
            }));
        } catch (RuntimeException e) {
            sInitializing = false;
            Log.e(TAG, "MobileAds.initialize failed", e);
            emit("sdk_fail", "{\"msg\":" + JSONObject.quote(e.toString()) + "}");
        }
    }

    private static void preload() {
        loadRewarded();
        loadInterstitial();
        loadAppOpen();
    }

    private static void loadRewarded() {
        if (!sSdkInited) {
            initSdk();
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
        try {
            RewardedAd.load(owner, sRewardedId, new AdRequest.Builder().build(), new RewardedAdLoadCallback() {
                @Override public void onAdLoaded(RewardedAd ad) {
                    if (owner != sActivity) return;
                    sLoadingRewarded = false;
                    sRewarded = ad;
                    emit("rewarded_loaded", "{}");
                }
                @Override public void onAdFailedToLoad(LoadAdError error) {
                    if (owner != sActivity) return;
                    sLoadingRewarded = false;
                    loadFailed("rewarded", error.getCode(), error.getMessage());
                }
            });
        } catch (RuntimeException e) {
            sLoadingRewarded = false;
            loadFailed("rewarded", -1, e.toString());
        }
    }

    private static void loadInterstitial() {
        final AppActivity owner = sActivity;
        if (owner == null || !sSdkInited || sLoadingInterstitial || sInterstitial != null) return;
        sLoadingInterstitial = true;
        try {
            InterstitialAd.load(owner, sInterstitialId, new AdRequest.Builder().build(), new InterstitialAdLoadCallback() {
                @Override public void onAdLoaded(InterstitialAd ad) {
                    if (owner != sActivity) return;
                    sLoadingInterstitial = false;
                    sInterstitial = ad;
                    emit("interstitial_loaded", "{}");
                }
                @Override public void onAdFailedToLoad(LoadAdError error) {
                    if (owner != sActivity) return;
                    sLoadingInterstitial = false;
                    loadFailed("interstitial", error.getCode(), error.getMessage());
                }
            });
        } catch (RuntimeException e) {
            sLoadingInterstitial = false;
            loadFailed("interstitial", -1, e.toString());
        }
    }

    private static void loadAppOpen() {
        final AppActivity owner = sActivity;
        if (owner == null || !sSdkInited || sLoadingAppOpen) return;
        if (sAppOpen != null && SystemClock.elapsedRealtime() - sAppOpenLoadedAt < APP_OPEN_MAX_AGE_MS) return;
        sAppOpen = null;
        sLoadingAppOpen = true;
        try {
            AppOpenAd.load(owner, sAppOpenId, new AdRequest.Builder().build(), new AppOpenAd.AppOpenAdLoadCallback() {
                @Override public void onAdLoaded(AppOpenAd ad) {
                    if (owner != sActivity) return;
                    sLoadingAppOpen = false;
                    sAppOpen = ad;
                    sAppOpenLoadedAt = SystemClock.elapsedRealtime();
                    emit("appopen_loaded", "{}");
                }
                @Override public void onAdFailedToLoad(LoadAdError error) {
                    if (owner != sActivity) return;
                    sLoadingAppOpen = false;
                    loadFailed("appopen", error.getCode(), error.getMessage());
                }
            });
        } catch (RuntimeException e) {
            sLoadingAppOpen = false;
            loadFailed("appopen", -1, e.toString());
        }
    }

    private static void loadFailed(String format, int code, String message) {
        Log.w(TAG, format + " load failed " + code + ": " + message);
        emit(format + "_failed", "{\"code\":" + code + ",\"msg\":" + JSONObject.quote(message) + "}");
    }

    private static void showRewarded() {
        final RewardedAd ad = sRewarded;
        if (ad == null || !canPresent()) {
            Log.d(TAG, "rewarded skipped: loaded=" + (ad != null) + " window=" + canPresent());
            emit("rewarded_closed", "{\"showed\":false}");
            if (ad == null) loadRewarded();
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
            session.failed(e.toString());
        }
    }

    private static void showInterstitial() {
        final InterstitialAd ad = sInterstitial;
        if (ad == null || !canPresent()) {
            Log.d(TAG, "interstitial skipped: loaded=" + (ad != null) + " window=" + canPresent());
            emit("interstitial_closed", "{\"showed\":false}");
            if (ad == null) loadInterstitial();
            return;
        }
        sInterstitial = null;
        Presentation session = new Presentation("interstitial", AdMobBridge::loadInterstitial);
        try {
            ad.setFullScreenContentCallback(session);
            ad.show(sActivity);
        } catch (RuntimeException e) {
            session.failed(e.toString());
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
            session.failed(e.toString());
        }
    }

    // 只在主线程消费缓存、进入全屏、结束并补货，防止两种广告同时占用 Activity。
    private static final class Presentation extends FullScreenContentCallback {
        final AppActivity owner = sActivity;
        final String format;
        final Runnable reload;
        boolean finished;

        Presentation(String format, Runnable reload) {
            this.format = format;
            this.reload = reload;
            cancelPendingAppOpen();
            enterFullScreen();
        }

        boolean active() { return !finished && owner == sActivity; }

        @Override public void onAdShowedFullScreenContent() {
            if (!active()) return;
            emit(format + "_shown", "{}");
        }

        @Override public void onAdFailedToShowFullScreenContent(AdError err) {
            failed(err.toString());
        }

        void failed(String reason) {
            Log.w(TAG, format + " show failed: " + reason);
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
            reload.run();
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
        sBannerWanted = true;
        if (!sSdkInited) return;
        sActivity.runOnUiThread(new Runnable() {
            @Override
            public void run() {
                try {
                    if (sBanner == null) {
                        AdView view = new AdView(sActivity);
                        view.setAdUnitId(sBannerId);
                        view.setAdSize(BANNER_SIZE);

                        FrameLayout.LayoutParams lp = new FrameLayout.LayoutParams(
                            FrameLayout.LayoutParams.WRAP_CONTENT,
                            FrameLayout.LayoutParams.WRAP_CONTENT,
                            Gravity.BOTTOM | Gravity.CENTER_HORIZONTAL);
                        sActivity.addContentView(view, lp);

                        sBanner = view;
                        sBanner.loadAd(new AdRequest.Builder().build());
                        emit("banner_shown", "{}");
                    }
                    // 全屏广告在播期间只记"想要"，等它关了再显示
                    if (!sFullScreenShowing) {
                        sBanner.setVisibility(View.VISIBLE);
                    }
                } catch (Throwable t) {
                    Log.e(TAG, "showBanner failed", t);
                    emit("banner_failed", "{\"msg\":\"" + escape(String.valueOf(t)) + "\"}");
                }
            }
        });
    }

    /**
     * @param permanent true = 业务上真的不要 banner 了（用户关掉）；false = 只是全屏广告期间临时藏
     */
    private static void hideBanner(boolean permanent) {
        if (permanent) sBannerWanted = false;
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
        if (sBannerWanted) {
            showBanner();
        }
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
