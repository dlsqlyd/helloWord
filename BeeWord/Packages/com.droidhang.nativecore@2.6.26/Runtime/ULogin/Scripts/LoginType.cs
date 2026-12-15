using DHFramework;

namespace DH.NativeCore
{
    public enum LoginType
    {
        None = 0,
        /// <summary>
        /// 自动登录
        /// </summary>
        AutoLogin,
        /// <summary>
        /// 游客登录
        /// </summary>
        Guest,
        Facebook,
        Google,
        QQ,
        WeChat,
        AppleId,
        // mobile phone number auto login
        MobileAuto,
        // mobile authenticate with phone number and verification code
        MobileCode,
        /// <summary>
        /// 国内渠道登录
        /// </summary>
        Domestic,
        /// <summary>
        /// QQ游戏大厅渠道
        /// </summary>
        QQGmaes,
        
        /// <summary>
        /// 微信小游戏登录
        /// </summary>
        WeChatMiniGame,
        
        /// <summary>
        /// 代表除了微信小游戏外的所有其他小游戏
        /// </summary>
        MiniProgram,
    }

    /// <summary>
    /// 三方登录渠道
    /// </summary>
    public static class LoginTypeExtension
    {
        public static string ToPlatform(this LoginType loginType)
        {
            var result = loginType.ToString();
            return DHUtility.Format("{0}{1}", result.Substring(0, 1).ToLower(), result.Substring(1));
        }
    }
}