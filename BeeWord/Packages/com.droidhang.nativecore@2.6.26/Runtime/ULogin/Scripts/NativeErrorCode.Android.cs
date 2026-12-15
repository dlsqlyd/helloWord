namespace DH.NativeCore
{
    /// <summary>
    /// Android 平台Plugin返回的错误码
    /// </summary>
    public partial class NativeErrorCode
    {
        public const int CODE_SUCCEED = 0;
        public const int CODE_CANCEL = 1;
        public const int CODE_FAILED = -1;
        /// <summary>
        /// 原生层没有该插件
        /// </summary>
        public const int CODE_NOPLUGIN = -100;

        /// <summary>
        /// 获取手机号失败
        /// </summary>
        public const int CODE_PHONE_GET_FAILED = BASE_CODE_PHONE - 1;

        /// <summary>
        /// 手机号授权失败
        /// </summary>
        public const int CODE_PHONE_AUTH_FAILED = BASE_CODE_PHONE - 2;

        /// <summary>
        /// 选择其他登录方式
        /// </summary>
        public const int CODE_PHONE_OTHER_LOGIN_WAY = BASE_CODE_PHONE - 3;
        
        private const int BASE_CODE_PHONE = -100;
    }
}