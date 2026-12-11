/**
 * AdMob 的广告位 id 集中放在这里。
 *
 * ⚠️ **现在是 Google 官方测试位**（`ca-app-pub-3940256099942544/...`）。
 *    测试位只能拉到测试素材，点多少都不产生收入；正式上线前必须换成自己 AdMob 后台的：
 *
 *      AdMob 后台 → 应用 → 广告单元 → 新建（分别选 开屏/插屏/激励/Banner）
 *
 *    换的时候只改这四个字符串，Java 侧不用动 —— id 是 init 时从这边传过去的。
 *    应用级 App ID 在 `native/engine/android/app/AndroidManifest.xml` 里，也要一起换。
 *
 * 四个格式的用途（和需求一一对应）：
 *   · appOpen      —— 从后台切回前台时展示
 *   · interstitial —— 首次进游戏 + 第 5 关起每关结束（3 分钟 CD）
 *   · rewarded     —— 道具 / 解锁门与窝与椅子 / 复活 / 重挑战
 *   · banner       —— 底部常驻，全屏广告期间自动隐藏
 */
export class AdMobConfig
{
    /** 开屏（App Open） */
    public static readonly APP_OPEN: string = "ca-app-pub-3940256099942544/9257395921";

    /** 插屏（Interstitial） */
    public static readonly INTERSTITIAL: string = "ca-app-pub-3940256099942544/1033173712";

    /** 激励（Rewarded） */
    public static readonly REWARDED: string = "ca-app-pub-3940256099942544/5224354917";

    /** Banner */
    public static readonly BANNER: string = "ca-app-pub-3940256099942544/6300978111";
}
