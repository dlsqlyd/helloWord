/** Android 应用 ID 在 AndroidManifest.xml 中配置。 */
export class AdMobConfig
{
    public static readonly APP_OPEN = "ca-app-pub-3516844513468998/7836317782";
    public static readonly BANNER = "ca-app-pub-3516844513468998/5989029436";
    public static readonly REWARDED = "ca-app-pub-3516844513468998/9149399450";
    /** 按累计成功展示次数选择第 1 次、第 2～5 次、第 6 次起的广告位。 */
    public static readonly INTERSTITIALS = [
        "ca-app-pub-3516844513468998/4309291267",
        "ca-app-pub-3516844513468998/9736702754",
        "ca-app-pub-3516844513468998/4376564861",
    ] as const;
}
