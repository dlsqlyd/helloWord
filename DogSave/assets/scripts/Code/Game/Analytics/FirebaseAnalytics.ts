import { native, sys } from "cc";
import { Log } from "../../../Mono/Module/Log/Log";

export type FirebaseParamValue = string | number | boolean;

/**
 * Firebase Analytics 的 TS 打点封装（Android 原生走 `com.cocos.game.FirebaseBridge`）。
 *
 * - 事件 / 参数命名见 `FirebaseBridge.java` 顶部注释；广告事件在原生 AdMobBridge 里直接打，不经过这里。
 * - 非 Android 平台（编辑器 / 浏览器 / iOS）只打 Debug 日志，不影响流程。
 */
export class FirebaseAnalytics
{
    private static readonly JAVA_CLASS: string = "com/cocos/game/FirebaseBridge";

    private static get available(): boolean
    {
        return sys.isNative && sys.platform === sys.Platform.ANDROID;
    }

    public static logEvent(name: string, params?: Record<string, FirebaseParamValue>): void
    {
        const data: Record<string, FirebaseParamValue> = {};
        if (params != null)
        {
            for (const key of Object.keys(params))
            {
                const value = params[key];
                if (value !== undefined && value !== null) data[key] = value;
            }
        }

        if (!FirebaseAnalytics.available)
        {
            Log.debug(`[Firebase] ${name} ${JSON.stringify(data)}`);
            return;
        }

        try
        {
            native.reflection.callStaticMethod(
                FirebaseAnalytics.JAVA_CLASS, "logEvent", "(Ljava/lang/String;Ljava/lang/String;)V",
                name, JSON.stringify(data));
        }
        catch (e)
        {
            Log.warning(`[Firebase] logEvent 失败 ${name}: ${e}`);
        }
    }

    /**
     * 主线关卡过关打点（只由 GameDataManager.FinishLevel 在 BattleMode.Main 过关时调用，拼图 / 日历玩法不参与）。
     *
     *   · 所有关卡通用事件：`level_complete`，参数 `level_id`
     *   · 第 1~10 关额外上报各自的独立事件：`level_complete_1` … `level_complete_10`（同样带 `level_id`）
     */
    public static logLevelComplete(levelId: number): void
    {
        FirebaseAnalytics.logEvent("level_complete", { level_id: levelId });
        if (levelId >= 1 && levelId <= 10)
        {
            FirebaseAnalytics.logEvent(`level_complete_${levelId}`, { level_id: levelId });
        }
    }
}