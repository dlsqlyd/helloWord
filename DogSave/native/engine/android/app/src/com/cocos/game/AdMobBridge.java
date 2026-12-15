package com.cocos.game;

import android.app.Activity;
import android.content.Context;
import android.content.SharedPreferences;
import android.os.Handler;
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
import com.google.android.gms.ads.rewarded.RewardItem;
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
 * App Open 由 `AppActivity.onResume` 驱动：从后台回到前台时，如果开屏已加载、且没有别的
 * 全屏广告在播、也不是刚从别的全屏广告关掉（1 秒内），就展示一次。
 *
 * 所有 AdMob 调用都切到 UI 线程；所有回调都切回引擎线程再发事件。
 */
public class AdMobBridge {

    private static final String TAG = "AdMobBridge";
    private static final String CHANNEL = "admob";

    /** 全屏广告关闭后 1 秒内不再弹开屏，避免"插屏关掉 → 开屏立刻顶上" */
    private static final long APP_OPEN_COOLDOWN_MS = 1000L;

    /** 开屏最短间隔：30 分钟内只弹一次（关掉后立刻切回来不再骚扰） */
    private static final long APP_OPEN_MIN_INTERVAL_MS = 30 * 60 * 1000L;
    /** 后台停留不足 20 秒就切回来，不弹开屏（快速来回切不打扰） */
    private static final long APP_OPEN_MIN_BACKGROUND_MS = 20 * 1000L;
    /** onResume 之后延迟这么久再弹，等窗口拿到焦点、SurfaceView 恢复干净 */
    private static final long APP_OPEN_RESUME_DELAY_MS = 800L;

    private static Activity sActivity;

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
    private static long sLastFullScreenClosedAt = 0L;
    /** 上次展示开屏的时间（持久化，杀进程重进也认） */
    private static long sLastAppOpenShownAt = 0L;
    /** 进入后台的时间点，用来判断在后台待了多久 */
    private static long sBackgroundEnteredAt = 0L;

    private static final Handler sMainHandler = new Handler(Looper.getMainLooper());
    private static Runnable sPendingAppOpen;

    // =====================================================================
    // 生命周期
    // =====================================================================

    /** AppActivity.onCreate 调一次。注册 JS 频道。 */
    public static void attach(final Activity activity) {
        sActivity = activity;
        loadAppOpenTimestamp();
        try {
            JsbBridgeWrapper.getInstance().addScriptEventListener(CHANNEL, new JsbBridgeWrapper.OnScriptEventListener() {
                @Override
                public void onScriptEvent(String arg) {
                    handle(arg);
                }
            });
        } catch (Throwable t) {
            Log.e(TAG, "attach failed", t);
        }
    }

    /**
     * AppActivity.onResume 调。从后台回来时尝试展示开屏。
     *
     * ⚠️ 这里**绝对不能同步 show**：在 onResume 里直接把 AdActivity 拉到前台，会让宿主
     *    的 SurfaceView 卡在"恢复了一半"的状态（引擎画不出东西，整屏黑、只剩 banner）。
     *    所以一律 post 延迟到窗口真正拿到焦点之后再弹，并且加了三道闸：
     *    · 后台停留 ≥ 20 秒（快速来回切不弹）
     *    · 距上次开屏 ≥ 30 分钟（持久化，杀进程也认）
     *    · 弹之前再确认一次有焦点、没有别的全屏广告在播
     */
    public static void onResume() {
        if (sActivity == null) return;
        long backgroundMs = (sBackgroundEnteredAt == 0L)
            ? Long.MAX_VALUE : System.currentTimeMillis() - sBackgroundEnteredAt;
        sBackgroundEnteredAt = 0L;

        if (sAppOpen == null) {
            // 没货就先补一次，下次回来才有得弹
            loadAppOpen();
            return;
        }
        if (backgroundMs < APP_OPEN_MIN_BACKGROUND_MS) return;
        if (System.currentTimeMillis() - sLastAppOpenShownAt < APP_OPEN_MIN_INTERVAL_MS) return;
        scheduleAppOpenShow(APP_OPEN_RESUME_DELAY_MS);
    }

    /** AppActivity.onPause 调。记下进入后台的时刻，顺便取消还没弹出去的开屏。 */
    public static void onPause() {
        sBackgroundEnteredAt = System.currentTimeMillis();
        cancelPendingAppOpen();
    }

    /** 延迟弹开屏，弹之前再复核一遍状态，避免在窗口还没恢复时抢焦点。 */
    private static void scheduleAppOpenShow(long delayMs) {
        cancelPendingAppOpen();
        sPendingAppOpen = new Runnable() {
            @Override
            public void run() {
                sPendingAppOpen = null;
                if (sActivity == null || sActivity.isFinishing()) return;
                if (!sActivity.hasWindowFocus()) return;
                if (sFullScreenShowing || sAppOpen == null) return;
                if (System.currentTimeMillis() - sLastFullScreenClosedAt < APP_OPEN_COOLDOWN_MS) return;
                showAppOpenNow();
            }
        };
        sMainHandler.postDelayed(sPendingAppOpen, delayMs);
    }

    private static void cancelPendingAppOpen() {
        if (sPendingAppOpen != null) {
            sMainHandler.removeCallbacks(sPendingAppOpen);
            sPendingAppOpen = null;
        }
    }

    // ---------------- 开屏时间的持久化 ----------------

    private static void loadAppOpenTimestamp() {
        if (sLastAppOpenShownAt != 0L || sActivity == null) return;
        try {
            SharedPreferences sp = sActivity.getSharedPreferences("admob", Context.MODE_PRIVATE);
            sLastAppOpenShownAt = sp.getLong("lastAppOpenShownAt", 0L);
        } catch (Throwable t) {
            Log.e(TAG, "load app open timestamp failed", t);
        }
    }

    private static void saveAppOpenTimestamp() {
        if (sActivity == null) return;
        try {
            SharedPreferences sp = sActivity.getSharedPreferences("admob", Context.MODE_PRIVATE);
            sp.edit().putLong("lastAppOpenShownAt", sLastAppOpenShownAt).apply();
        } catch (Throwable t) {
            Log.e(TAG, "save app open timestamp failed", t);
        }
    }

    // =====================================================================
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
                scheduleAppOpenShow(APP_OPEN_RESUME_DELAY_MS);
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
        if (sActivity == null) return;
        if (sSdkInited) return;
        sActivity.runOnUiThread(new Runnable() {
            @Override
            public void run() {
                try {
                    MobileAds.initialize(sActivity, initializationStatus -> {
                        sSdkInited = true;
                        emit("sdk_ready", "{}");
                        // 初始化完就把开屏和激励的货备上，进游戏时才有东西可用
                        loadAppOpen();
                        loadRewarded();
                    });
                } catch (Throwable t) {
                    Log.e(TAG, "MobileAds.initialize failed", t);
                    emit("sdk_fail", "{\"msg\":\"" + escape(String.valueOf(t)) + "\"}");
                }
            }
        });
    }

    // =====================================================================
    // 激励视频
    // =====================================================================

    private static void loadRewarded() {
        if (sActivity == null || sRewardedId.length() == 0) return;
        if (sLoadingRewarded || sRewarded != null) return;
        sLoadingRewarded = true;
        sActivity.runOnUiThread(new Runnable() {
            @Override
            public void run() {
                try {
                    RewardedAd.load(sActivity, sRewardedId, new AdRequest.Builder().build(),
                        new RewardedAdLoadCallback() {
                            @Override
                            public void onAdLoaded(RewardedAd ad) {
                                sLoadingRewarded = false;
                                sRewarded = ad;
                                emit("rewarded_loaded", "{}");
                            }

                            @Override
                            public void onAdFailedToLoad(LoadAdError err) {
                                sLoadingRewarded = false;
                                sRewarded = null;
                                emit("rewarded_failed", "{\"code\":" + err.getCode()
                                    + ",\"msg\":\"" + escape(err.getMessage()) + "\"}");
                            }
                        });
                } catch (Throwable t) {
                    sLoadingRewarded = false;
                    emit("rewarded_failed", "{\"msg\":\"" + escape(String.valueOf(t)) + "\"}");
                }
            }
        });
    }

    private static void showRewarded() {
        if (sActivity == null) return;
        if (sRewarded == null) {
            emit("rewarded_closed", "{\"showed\":false}");
            loadRewarded();
            return;
        }
        sActivity.runOnUiThread(new Runnable() {
            @Override
            public void run() {
                final RewardedAd ad = sRewarded;
                sRewarded = null;   // 一次性：播完必须重新 load
                enterFullScreen();

                ad.setFullScreenContentCallback(new FullScreenContentCallback() {
                    @Override
                    public void onAdShowedFullScreenContent() {
                        emit("rewarded_shown", "{}");
                    }

                    @Override
                    public void onAdFailedToShowFullScreenContent(AdError err) {
                        exitFullScreen();
                        emit("rewarded_closed", "{\"showed\":false}");
                        loadRewarded();
                    }

                    @Override
                    public void onAdDismissedFullScreenContent() {
                        exitFullScreen();
                        emit("rewarded_closed", "{\"showed\":true}");
                        loadRewarded();
                    }
                });

                ad.show(sActivity, new com.google.android.gms.ads.OnUserEarnedRewardListener() {
                    @Override
                    public void onUserEarnedReward(RewardItem item) {
                        emit("rewarded_earned", "{\"amount\":" + item.getAmount() + "}");
                    }
                });
            }
        });
    }

    // =====================================================================
    // 插屏
    // =====================================================================

    private static void loadInterstitial() {
        if (sActivity == null || sInterstitialId.length() == 0) return;
        if (sLoadingInterstitial || sInterstitial != null) return;
        sLoadingInterstitial = true;
        sActivity.runOnUiThread(new Runnable() {
            @Override
            public void run() {
                try {
                    InterstitialAd.load(sActivity, sInterstitialId, new AdRequest.Builder().build(),
                        new InterstitialAdLoadCallback() {
                            @Override
                            public void onAdLoaded(InterstitialAd ad) {
                                sLoadingInterstitial = false;
                                sInterstitial = ad;
                                emit("interstitial_loaded", "{}");
                            }

                            @Override
                            public void onAdFailedToLoad(LoadAdError err) {
                                sLoadingInterstitial = false;
                                sInterstitial = null;
                                emit("interstitial_failed", "{\"code\":" + err.getCode()
                                    + ",\"msg\":\"" + escape(err.getMessage()) + "\"}");
                            }
                        });
                } catch (Throwable t) {
                    sLoadingInterstitial = false;
                    emit("interstitial_failed", "{\"msg\":\"" + escape(String.valueOf(t)) + "\"}");
                }
            }
        });
    }

    private static void showInterstitial() {
        if (sActivity == null) return;
        if (sInterstitial == null) {
            emit("interstitial_closed", "{\"showed\":false}");
            loadInterstitial();
            return;
        }
        sActivity.runOnUiThread(new Runnable() {
            @Override
            public void run() {
                final InterstitialAd ad = sInterstitial;
                sInterstitial = null;
                enterFullScreen();

                ad.setFullScreenContentCallback(new FullScreenContentCallback() {
                    @Override
                    public void onAdShowedFullScreenContent() {
                        emit("interstitial_shown", "{}");
                    }

                    @Override
                    public void onAdFailedToShowFullScreenContent(AdError err) {
                        exitFullScreen();
                        emit("interstitial_closed", "{\"showed\":false}");
                        loadInterstitial();
                    }

                    @Override
                    public void onAdDismissedFullScreenContent() {
                        exitFullScreen();
                        emit("interstitial_closed", "{\"showed\":true}");
                        loadInterstitial();
                    }
                });

                ad.show(sActivity);
            }
        });
    }

    // =====================================================================
    // 开屏
    // =====================================================================

    private static void loadAppOpen() {
        if (sActivity == null || sAppOpenId.length() == 0) return;
        if (sLoadingAppOpen || sAppOpen != null) return;
        sLoadingAppOpen = true;
        sActivity.runOnUiThread(new Runnable() {
            @Override
            public void run() {
                try {
                    AppOpenAd.load(sActivity, sAppOpenId, new AdRequest.Builder().build(),
                        AppOpenAd.APP_OPEN_AD_ORIENTATION_PORTRAIT,
                        new AppOpenAd.AppOpenAdLoadCallback() {
                            @Override
                            public void onAdLoaded(AppOpenAd ad) {
                                sLoadingAppOpen = false;
                                sAppOpen = ad;
                                emit("appopen_loaded", "{}");
                            }

                            @Override
                            public void onAdFailedToLoad(LoadAdError err) {
                                sLoadingAppOpen = false;
                                sAppOpen = null;
                                emit("appopen_failed", "{\"code\":" + err.getCode()
                                    + ",\"msg\":\"" + escape(err.getMessage()) + "\"}");
                            }
                        });
                } catch (Throwable t) {
                    sLoadingAppOpen = false;
                    emit("appopen_failed", "{\"msg\":\"" + escape(String.valueOf(t)) + "\"}");
                }
            }
        });
    }

    private static void showAppOpenNow() {
        if (sActivity == null) return;
        if (sAppOpen == null) {
            emit("appopen_closed", "{\"showed\":false}");
            return;
        }
        sActivity.runOnUiThread(new Runnable() {
            @Override
            public void run() {
                final AppOpenAd ad = sAppOpen;
                sAppOpen = null;    // 开屏也是一次性的
                enterFullScreen();

                ad.setFullScreenContentCallback(new FullScreenContentCallback() {
                    @Override
                    public void onAdShowedFullScreenContent() {
                        sLastAppOpenShownAt = System.currentTimeMillis();
                        saveAppOpenTimestamp();
                        emit("appopen_shown", "{}");
                    }

                    @Override
                    public void onAdFailedToShowFullScreenContent(AdError err) {
                        exitFullScreen();
                        emit("appopen_closed", "{\"showed\":false}");
                        loadAppOpen();
                    }

                    @Override
                    public void onAdDismissedFullScreenContent() {
                        exitFullScreen();
                        emit("appopen_closed", "{\"showed\":true}");
                        loadAppOpen();
                    }
                });

                ad.show(sActivity);
            }
        });
    }

    // =====================================================================
    // Banner
    // =====================================================================

    // 关卡首次布局发生在广告加载之前，直接使用与实际广告相同的尺寸。
    private static final AdSize BANNER_SIZE = AdSize.BANNER;

    public static int getBannerHeightPx() {
        final Activity activity = sActivity;
        return activity == null ? 0 : BANNER_SIZE.getHeightInPixels(activity);
    }

    private static void showBanner() {
        if (sActivity == null || sBannerId.length() == 0) return;
        sBannerWanted = true;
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
        sLastFullScreenClosedAt = System.currentTimeMillis();
        if (sBannerWanted) {
            showBanner();
        }
    }

    // =====================================================================
    // 事件发回 JS
    // =====================================================================

    private static void emit(final String event, final String extraJson) {
        CocosHelper.runOnGameThread(new Runnable() {
            @Override
            public void run() {
                try {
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
