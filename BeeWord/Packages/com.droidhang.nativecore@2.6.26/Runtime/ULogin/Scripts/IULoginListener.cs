namespace DH.NativeCore
{
    public interface IULoginListener
    {
        /// <summary>
        /// 登录结果回调（成功/失败）
        /// </summary>
        /// <param name="loginType">选择的登录类型</param>
        /// <param name="result">登录结果</param>
        /// <param name="loginInfoJson">返回的信息：如果登录成功，info返回所有Json参数信息,参考文档:https://dhgames2011.feishu.cn/wiki/wikcnrzoOI7LOUoD3F0wrp50bqf# ；如果失败，info返回失败信息</param>
        void LoginComplete(LoginType loginType, ULoginResult result, string loginInfoJson);
        
        /// <summary>
        /// 登出结果回调（成功/失败）
        /// </summary>
        /// <param name="loginType">选择的登出类型</param>
        /// <param name="result">登录结果</param>
        /// <param name="msg">info返回信息</param>
        void LogoutComplete(LoginType loginType, ULoginResult result, string msg);
        
        /// <summary>
        /// 绑定结果回调（成功/失败）
        /// </summary>
        /// <param name="result">绑定结果</param>
        /// <param name="msg">msg返回信息</param>
        void BindComplete(ULoginResult result, string msg);
    }
}