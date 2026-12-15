namespace DH.NativeCore
{
    public enum ULoginResult
    {
        Success = 0,
        Failed,
        Cancel,
        NetworkRequestError,
        ServerResponseError,
        BindInvalidThirdType,
        /// <summary>
        /// 获取手机号失败
        /// </summary>
        CodePhoneGetFailed = -101,
        /// <summary>
        /// 手机号授权失败
        /// </summary>
        CodePhoneAuthFailed = -102,
        /// <summary>
        /// 选择其他登录方式
        /// </summary>
        CodePhoneOtherLoginWay = -103,
        
        /// <summary>
        ///  获取手机验证码失败
        /// </summary>
        CodePhoneVerifyCodeFailed = -104,
        
        /// <summary>
        /// 原生层错误
        /// </summary>
        NativeFailed,
    }
}