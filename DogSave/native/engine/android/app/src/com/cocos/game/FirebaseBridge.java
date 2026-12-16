package com.cocos.game;

import android.os.Bundle;
import android.util.Log;

import com.google.firebase.analytics.FirebaseAnalytics;

import org.json.JSONObject;

import java.util.Iterator;

/**
 * Firebase Analytics 打点的原生桥。
 *
 * - JS 侧调用：`native.reflection.callStaticMethod(
 *       "com/cocos/game/FirebaseBridge", "logEvent", "(Ljava/lang/String;Ljava/lang/String;)V",
 *       eventName, jsonParams)`
 * - 原生侧（AdMobBridge）直接调下面的 adXxx 便捷方法，保证广告事件和关卡事件走同一套命名。
 *
 * 事件与参数命名（Firebase 限制：事件名/参数名 <= 40 字符，只能字母数字下划线，字母开头）：
 *
 * 关卡（只在主线 BattleMode.Main 过关时上报，拼图 / 日历玩法不参与）：
 *   level_complete        参数 level_id（所有关卡通用）
 *   level_complete_1 ~ level_complete_10   第 1~10 关额外上报的独立事件（同样带 level_id）
 *
 * 广告（所有格式：rewarded / interstitial / app_open / banner，参数 ad_type 区分）：
 *   ad_load_request   请求加载
 *   ad_load_fail      请求加载失败（error_code / error_msg）
 *   ad_load_success   请求加载成功
 *   ad_show           广告播放
 *   ad_show_fail      广告播放失败（error_code / error_msg）
 *   ad_show_success   广告播放成功
 */
public class FirebaseBridge {

    private static final String TAG = "FirebaseBridge";
    private static volatile FirebaseAnalytics sAnalytics;

    /** AppActivity.onCreate 里调用，提前在主线程取到 FirebaseAnalytics 实例 */
    public static void attach(AppActivity activity) {
        if (activity == null) return;
        try {
            sAnalytics = FirebaseAnalytics.getInstance(activity.getApplicationContext());
        } catch (Throwable t) {
            sAnalytics = null;
            Log.e(TAG, "FirebaseAnalytics attach failed", t);
        }
    }

    // =====================================================================
    // JS 反射入口
    // =====================================================================

    /** JS 入口：logEvent(eventName, jsonParams)。参数值支持 string / number / boolean。 */
    public static void logEvent(String name, String paramsJson) {
        if (name == null || name.isEmpty()) return;
        FirebaseAnalytics fa = sAnalytics;
        if (fa == null) return;

        Bundle params = new Bundle();
        if (paramsJson != null && paramsJson.length() > 0) {
            try {
                JSONObject o = new JSONObject(paramsJson);
                Iterator<String> keys = o.keys();
                while (keys.hasNext()) {
                    String k = keys.next();
                    Object v = o.opt(k);
                    if (v == null || v == JSONObject.NULL) continue;
                    if (v instanceof Integer || v instanceof Long) {
                        params.putLong(k, ((Number) v).longValue());
                    } else if (v instanceof Number) {
                        params.putDouble(k, ((Number) v).doubleValue());
                    } else if (v instanceof Boolean) {
                        params.putLong(k, ((Boolean) v) ? 1L : 0L);
                    } else {
                        params.putString(k, String.valueOf(v));
                    }
                }
            } catch (Throwable t) {
                Log.e(TAG, "parse params failed: " + paramsJson, t);
                return;
            }
        }
        try {
            fa.logEvent(name, params);
        } catch (Throwable t) {
            Log.e(TAG, "logEvent failed: " + name, t);
        }
    }

    // =====================================================================
    // 广告打点（AdMobBridge 直接调用）
    // =====================================================================

    public static final String AD_TYPE_REWARDED = "rewarded";
    public static final String AD_TYPE_INTERSTITIAL = "interstitial";
    public static final String AD_TYPE_APP_OPEN = "app_open";
    public static final String AD_TYPE_BANNER = "banner";

    public static final String EV_AD_LOAD_REQUEST = "ad_load_request";
    public static final String EV_AD_LOAD_FAIL = "ad_load_fail";
    public static final String EV_AD_LOAD_SUCCESS = "ad_load_success";
    public static final String EV_AD_SHOW = "ad_show";
    public static final String EV_AD_SHOW_FAIL = "ad_show_fail";
    public static final String EV_AD_SHOW_SUCCESS = "ad_show_success";

    public static void adLoadRequest(String adType) {
        logAdEvent(EV_AD_LOAD_REQUEST, adType, null, null);
    }

    public static void adLoadSuccess(String adType) {
        logAdEvent(EV_AD_LOAD_SUCCESS, adType, null, null);
    }

    public static void adLoadFail(String adType, int code, String msg) {
        logAdEvent(EV_AD_LOAD_FAIL, adType, code, msg);
    }

    public static void adShow(String adType) {
        logAdEvent(EV_AD_SHOW, adType, null, null);
    }

    public static void adShowSuccess(String adType) {
        logAdEvent(EV_AD_SHOW_SUCCESS, adType, null, null);
    }

    public static void adShowFail(String adType, int code, String msg) {
        logAdEvent(EV_AD_SHOW_FAIL, adType, code, msg);
    }

    private static void logAdEvent(String event, String adType, Integer code, String msg) {
        FirebaseAnalytics fa = sAnalytics;
        if (fa == null || adType == null) return;
        Bundle b = new Bundle();
        b.putString("ad_type", adType);
        if (code != null) b.putLong("error_code", code);
        if (msg != null && !msg.isEmpty()) {
            int end = msg.offsetByCodePoints(0, Math.min(100, msg.codePointCount(0, msg.length())));
            b.putString("error_msg", msg.substring(0, end));
        }
        try {
            fa.logEvent(event, b);
        } catch (Throwable t) {
            Log.e(TAG, "logAdEvent failed: " + event + " " + adType, t);
        }
    }
}