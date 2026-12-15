
using DH.Foundations.Event;

namespace DH
{
    /// <summary>
    /// 对项目组公开的服务
    /// </summary>
    public partial class Usdk
    {
        internal const string CallbackSuffix = "Callback";
        /// <summary>
        /// 登录相关服务
        /// </summary>
        public sealed class Login
        {
            public const string LoginBegin = EventCall.Login;
            public const string LoginOut = EventCall.Logout;
        }
        
        public sealed class LoginCallback
        {
            //原生层防沉迷主动通知
            public const string LoginOutAntiTimeOut = EventCallback.LoginAntiTimeOut;
            //原生防沉迷，主动弹窗回调
            public const string LoginOpenAntiDialogCallback = EventCall.LoginOpenAntiDialog + CallbackSuffix;
        }
        
        /// <summary>
        /// 社区相关服务
        /// </summary>
        public sealed class Social
        {
            public const string Open = EventCall.SocialOpen;
            public const string IsRedPoint = EventCall.SocialCheckNews;
        }
        
        /// <summary>
        /// 社区相关回调
        /// </summary>
        public sealed class SocialCallback
        {
            public const string Close = EventEditorCallback.OnSocialClose;
            public const string IsRedPoint = EventEditorCallback.OnSocialHasNews + CallbackSuffix;
        }
        
        /// <summary>
        /// 客服相关服务
        /// </summary>
        public sealed class Customer
        {
            public const string Open = EventCall.CustomerOpen;
        }
        
        /// <summary>
        /// 客服相关回调
        /// </summary>
        public sealed class CustomerCallback
        {
            public const string Close = EventEditorCallback.OnCustomerClose;
            public const string IsRedPoint = EventEditorCallback.OnCustomerHasNews + CallbackSuffix;
        }
        
        /// <summary>
        /// 聊天相关调用
        /// </summary>
        public sealed class Chat
        {
            public const string Open  = EventCall.ChatOpen;
            public const string PmOpen = EventCall.ChatPmOpen;
        }
        
        /// <summary>
        /// 聊天相关回调
        /// </summary>
        public sealed class ChatCallback
        {
            public const string IsRedPoint = EventEditorCallback.OnNativeHasChatNewsCallback;
            public const string Close = EventEditorCallback.OnNativeCloseChatCallback;
            public const string Open = Chat.Open + CallbackSuffix;
            public const string PmOpen = Chat.PmOpen + CallbackSuffix;
        }
        
        public sealed class Utility
        {
            public const string RequestAttCallback = EventEditorCallback.OnNativeRequestIOSAtt;
            public const string ConfirmHasExitDialogCallback = EventEditorCallback.ConfirmHasExitDialogCallback;
            public const string ShowExitDialog = EventCall.ShowExitDialog + CallbackSuffix;
            public const string GetUsdkId = "Utils_getUsdkId";
            public const string GetTouTiaoId = "Event_getTouTiaoId";
            public const string AppVersion = "AppVersion";
            
            /// <summary>
            /// 打开系统的相册选择界面
            /// </summary>
            public const string ChooseSystemMedia = "ChooseSystemMedia";
        }
        
    }
    
}
