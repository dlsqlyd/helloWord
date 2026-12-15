using System;
using System.Collections.Generic;
using System.Text;
using DH.Foundations.Event;
using Facebook.MiniJSON;
using DH.NativeCore.NativeInterface;
using DHFramework;
using DHFramework.Json;
using UnityEngine;

namespace DH.NativeCore
{
    [ClassRegist]
    public static class DHGameActivityUtil
    {
        
        private const string OnShowNativeExitWindow_KEY = "OnShowNativeExitWindow";

        //社区使用
        private const string OnNativeCloseSocial_Key = "OnNativeCloseSocial";
        private const string OnNativeHasSocialNews_Key = "OnNativeIsRedPoint";

        //客服使用
        private const string OnNativeCloseCustomer_KEY = "OnNativeCloseCustomer";
        private const string OnNativeHasCustomerNews_KEY = "OnNativeHasCustomerNews";


        private const int PluginId = 0;

        //社区相关ID
        private const int SocialPluginId = 10006;

        //客服相关ID
        private const int CustomerPluginId = 11002;
        private const int IOS_ATT_Request = 60001;

        /// <summary>
        /// 打开退出窗口回调
        /// 1. 如果有第三方平台弹出退出窗口（小米平台退出弹窗），返回值为true，游戏不要弹出；
        /// 2. 如果第三方平台不弹出退出窗口，返回值为false，游戏需要弹出自定义退出窗口，并调用ConfirmExitGame接口
        /// </summary>
        public static event Action<bool> OnShowNativeExitWindowComplete;

        /// <summary>
        /// 社区是否有新消息回调
        /// </summary>
        [Obsolete(Usdk.InterfaceObsolete + "使用Usdk.Subscribe(Usdk.SocialCallback.IsRedPoint,Action<string> callback)注册回调")]
        public static event Action<bool> OnSocialHasNewsComplete;

        /// <summary>
        /// 关闭社区回调
        /// </summary>
        [Obsolete(Usdk.InterfaceObsolete + "回调使用Usdk.Subscribe(Usdk.SocialCallback.Close,Action<string> callback)注册回调")]
        public static event Action OnSocialCloseComplete;

        /// <summary>
        /// 客服是否有新消息回调
        /// </summary>
        [Obsolete(Usdk.InterfaceObsolete + "回调使用Usdk.Subscribe(Usdk.SocialCallback.IsRedPoint,Action<string> callback)注册回调")]
        public static event Action<bool> OnCustomerHasNewsComplete;

        /// <summary>
        /// 关闭客服回调
        /// </summary>
        [Obsolete(Usdk.InterfaceObsolete + "回调使用Usdk.Subscribe(Usdk.SocialCallback.Close,Action<string> callback)注册回调")]
        public static event Action OnCustomerCloseComplete;
        
        /// <summary>
        /// 主动发起att请求的回调，
        /// 回调会返回状态结果，
        /// -1表示请求失败；
        /// 0表示ios原生返回的未决定；
        /// 1表示ios原生返回的受限制；
        /// 2表示ios原生返回的拒绝；
        /// 3表示ios原生返回的已授权；
        ///
        /// 低于ios 14版本，一直返回3
        /// </summary>
        public static event Action<int> OnRequestIOSAttComplete;
        

        #region Role Info

        /// <summary>
        /// 角色创建完成，必接
        /// </summary>
        /// <param name="roleInfo"></param>
        [Obsolete(Usdk.InterfaceObsolete + nameof(RoleCreated))]
        //[DHServiceCallback]
        public static void RoleCreated(RoleInfo roleInfo)
        {
            Usdk.RoleCreated(roleInfo);
        }

        /// <summary>
        /// 进入游戏，必接
        /// </summary>
        /// <param name="roleInfo"></param>
        [Obsolete(Usdk.InterfaceObsolete + nameof(RoleEnterGame))]
        public static void RoleEnterGame(RoleInfo roleInfo)
        {
            Usdk.RoleEnterGame(roleInfo);
        }

        /// <summary>
        /// 角色升级，必接
        /// </summary>
        /// <param name="roleInfo"></param>
        [Obsolete(Usdk.InterfaceObsolete + nameof(RoleLevelUp))]
        public static void RoleLevelUp(RoleInfo roleInfo)
        {
            Usdk.RoleLevelUp(roleInfo);
        }

        #endregion

        #region CustomerService

        /// <summary>
        /// 初始化客服
        /// </summary>
        /// <param name="argsJson">
        /// json参数
        ///  {
        ///     "game": "AD",                             // 游戏名
        ///     "bundle_id": "com.droidhang.aod.gp",      // bundle_id
        ///     "sid": "1",                               // 区服
        ///     "role_id": "10000012",                    // 角色id
        ///     "language": "en",                         // 游戏语言
        ///     "vip": "12",                              // 玩家vip
        ///     "name": "张12",                           // 玩家name
        ///     "avatar": "01",                           // 玩家头像编号。目前采用的是社区cdn上的玩家头像编号
        ///     "http_url": "",                           // 客服系统http连接地址
        ///     "socket_url": "",                         // 客服系统websocket连接地址
        /// }
        ///</param>
        [Obsolete(Usdk.InterfaceRemoved)]
        public static void InitCustomerService(string argsJson)
        {
            
        }

        /// <summary>
        /// 打开RN客服界面的接口
        /// </summary>
        /// <param name="argsJson">json参数(此处参数暂时废弃，可以不用传)</param>
        [Obsolete(Usdk.InterfaceObsolete + "Usdk.CallService(Usdk.Customer.Open,\"\")")]
        public static void OpenCustomerService(string argsJson)
        {
            UskdOpenCustomer(argsJson);
        }

        /// <summary>
        /// 打开客服
        /// </summary>
        /// <param name="argsJson"></param>
        [DHServiceProvider(EventCall.CustomerOpen)]
        private static void UskdOpenCustomer(string argsJson)
        {
            EventServiceCall.NativeCallFuncWithCallback(EventCall.CustomerOpen, argsJson);
        }
        
        
        /// <summary>
        /// 客服红点回调
        /// </summary>
        /// <param name="json"></param>
        [DHServiceCallback(EventCallback.OnNativeHasCustomerNews)]
        private static void OnNativeHasCustomerNews(string json)
        {
            DHLog.Debug($" OnNativeHasCustomerNews {json}");
            var isRedPoint =
                EventNativeHelper.ParseConfig<Config.IsRedPointByData>(json, out int statusCode, out string message);
            
            if (statusCode != NativeErrorCode.CODE_SUCCEED)
            {
                OnCustomerHasNewsComplete?.Invoke(false);
                isRedPoint.isRedPoint = false;
                EventServiceCall.CallService(EventEditorCallback.OnCustomerHasNews + "Callback",isRedPoint.isRedPoint.ToString());
                return;
            }
            DHLog.Debug($" OnNativeSocialHasNews {isRedPoint.isRedPoint}");
            OnCustomerHasNewsComplete?.Invoke(isRedPoint.isRedPoint);
            EventServiceCall.CallService(EventEditorCallback.OnCustomerHasNews + "Callback",isRedPoint.isRedPoint.ToString());
        }
        
        /// <summary>
        /// 关闭客服
        /// </summary>
        /// <param name="json"></param>
        [DHServiceCallback(EventCallback.OnNativeCloseCustomer)]
        private static void OnNativeCloseCustomer(string json)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            OnCustomerCloseComplete?.Invoke();
            EventServiceCall.CallService(EventEditorCallback.OnCustomerClose, json);
#else
            //编辑器测试
            OnCustomerCloseComplete?.Invoke();
            EventServiceCall.CallService(EventEditorCallback.OnCustomerClose, json);
#endif
        }

        #endregion

        #region 社区功能

        /// <summary>
        /// 初始化社区接口 原生层自己调用，不用手动初始化
        /// </summary>
        /// <param name="argsJson">
        /// {
        /// "bundleId": "String|必填|bundleId",
        /// "appVersion": "String|必填|游戏版本，示例：1.24.7",
        /// "vip": "String|必填|vip等级",
        /// "token": "String|必填|令牌",
        /// "userId": "Int|必填|账号ID",
        /// "userName": "String|必填|用户名",
        /// "avatar": "String|必填|游戏内头像编号",
        /// "level": "String|必填|用户游戏等级",
        /// "email": "String|选填|邮箱",
        /// "sid": "String|必填|区服ID",
        /// "gameCode": "String|必填|游戏代码，例：AD（放置奇兵）、AD2（千秋辞）、AOD（AOD）",
        /// "language": "String|必填|语言，例：cn（中文）、en（英文）",
        /// "deviceId": "String|必填|设备唯一标识"
        /// }
        /// </param>
        [Obsolete(Usdk.InterfaceRemoved)]
        public static void InitSocial(string argsJson)
        {
            
        }
        

        /// <summary>
        /// 打开社区接口
        /// </summary>
        /// <param name="url">登录中心配置的 community_web_addr</param>
        [Obsolete(Usdk.InterfaceRemoved + "请使用DH.Usdk.CallService(Usdk.Social.Open)")]
        [DHServiceProvider(EventCall.SocialOpen)]
        public static void OpenSocial(string url)
        {
            EventServiceCall.NativeCallFuncWithCallback(EventCall.SocialOpen, url);
        }

        /// <summary>
        /// 社区是否有新消息接口
        /// </summary>
        /// <param name="json">
        /// {"gameId":"1001","userId":"133","checkURL":"https://xx//ss"}
        /// checkURL 是登录中心配置的检测红点的 community_srv_addr
        /// </param>
        [Obsolete(Usdk.InterfaceObsolete + "Usdk.CallService(Usdk.Social.IsRedPoint)" +
                  ";回调使用Usdk.Subscribe(Usdk.SocialCallback.IsRedPoint)")]
        [DHServiceProvider(Usdk.Social.IsRedPoint)]
        public static void CheckSocialHasNews(string json)
        {
            EventServiceCall.NativeCallFuncWithCallback(EventCall.SocialCheckNews, json);
        }
        
        /// <summary>
        /// 社区红点回调
        /// </summary>
        /// <param name="json"></param>
        [DHServiceCallback(EventCall.SocialCheckNews)]
        private static void OnNativeSocialHasNews(string json)
        {
            DHLog.Debug($" OnNativeSocialHasNews {json}");

            var isRedPoint =
                EventNativeHelper.ParseConfig<Config.IsRedPointByData>(json, out int statusCode, out string message);
            
            if (statusCode != NativeErrorCode.CODE_SUCCEED)
            {
                OnSocialHasNewsComplete?.Invoke(false);
                EventServiceCall.CallService(EventEditorCallback.OnSocialHasNews + "Callback",isRedPoint.isRedPoint.ToString());
                return;
            }
            DHLog.Debug($" OnNativeSocialHasNews {isRedPoint.isRedPoint}");
            OnSocialHasNewsComplete?.Invoke(isRedPoint.isRedPoint);
            EventServiceCall.CallService(EventEditorCallback.OnSocialHasNews + "Callback",isRedPoint.isRedPoint.ToString());
        }

        [DHServiceCallback(EventCallback.OnNativeCloseSocial)]
        private static void UsdkNativeCloseSocial(string json)
        {
            OnSocialCloseComplete?.Invoke();
            EventServiceCall.CallService(EventCallback.OnNativeCloseSocial, json);
        }

        #endregion


        #region 打开设置界面弹窗

        private static string VerifyString(string source, string defaultValue)
        {
            if (string.IsNullOrEmpty(source))
            {
                source = defaultValue;
            }

            return source;
        }

        public static void ShowAlertView(string title, string content, string okText, string cancelText)
        {
            title = VerifyString(title, nameof(title));
            content = VerifyString(content, nameof(content));
            okText = VerifyString(okText, nameof(okText));
            cancelText = VerifyString(cancelText, nameof(cancelText));
            DHGameActivityUtilNativeIOS.ShowAlertView(title, content, okText, cancelText);
        }

        #endregion

        #region Bugly

        /// <summary>
        /// 手动触发崩溃
        /// 触发后可以在Bugly后台看到崩溃日志
        /// </summary>
        public static void MainThrowable()
        {
            DHGameActivityUtilNativeIOS.MainThrowable();
        }

        #endregion

        #region OnRequestIOSAttComplete

        /// <summary>
        /// 针对ios14，请求att，需要注册DHGameActivityUtil.OnRequestIOSAttComplete回调，
        /// 回调会返回状态结果，
        /// -1表示请求失败；
        /// 0表示ios原生返回的未决定；
        /// 1表示ios原生返回的受限制；
        /// 2表示ios原生返回的拒绝；
        /// 3表示ios原生返回的已授权；
        ///
        /// 低于ios 14版本，一直返回3
        /// </summary>
        [DHServiceProvider(EventCall.RequestAtt)]
        public static void RequestIOSAtt()
        {
            DHGameActivityUtilNativeIOS.RequestTrackingAuthorizationWithResult();
        }
        
        [DHServiceCallback(EventCallback.OnNativeRequestIOSAttComplete)]
        private static void OnNativeRequestIOSAttComplete(string json)
        {
            DHLog.Debug($" OnNativeRequestIOSAttComplete {json}");

            var result =
                EventNativeHelper.ParseConfig<Dictionary<string, int>>(json, out int statusCode, out var message);
            if (result == null)
            {
                OnRequestIOSAttComplete?.Invoke(-1);
                EventServiceCall.CallService(EventEditorCallback.OnNativeRequestIOSAtt, "-1");
                return;
            }

            if (statusCode != NativeErrorCode.CODE_SUCCEED)
            {
                OnRequestIOSAttComplete?.Invoke(-1);
                EventServiceCall.CallService(EventEditorCallback.OnNativeRequestIOSAtt, "-1");
                return;
            }

            if (!result.ContainsKey("msg"))
            {
                DHLog.Error("Invalid att request result,did not contains msg property");
                OnRequestIOSAttComplete?.Invoke(-1);
                EventServiceCall.CallService(EventEditorCallback.OnNativeRequestIOSAtt, "-1");
                return;
            }
            
            OnRequestIOSAttComplete?.Invoke(result["msg"]);
            EventServiceCall.CallService(EventEditorCallback.OnNativeRequestIOSAtt, result["msg"].ToString());
        }

        #endregion

        #region ExitWindow Pop

        /// <summary>
        /// 确认是否有退出框
        /// </summary>
        public static void ConfirmHasExitDialog()
        {
            var flag = EventServiceCall.NativeCallFuncReturn(EventCall.HasExitDialog);
            DHLog.Debug($"Native has exitDialog>->{flag}");
            EventServiceCall.CallService(EventEditorCallback.ConfirmHasExitDialogCallback, flag);
        }
        
        
        
        /// <summary>
        /// 展示退出框
        /// </summary>
        public static void ShowExitDialog()
        {
            EventServiceCall.NativeCallFuncWithCallback(EventCall.ShowExitDialog);
        }
        
        /// <summary>
        /// 退出成功
        /// </summary>
        public static void ExitSuccess()
        {
            EventServiceCall.NativeCallFuncWithCallback(EventCall.ExitSuccess);
        }
        
        
        


        #endregion

        #region Toast

#if UNITY_ANDROID && !UNITY_EDITOR
        private static AndroidJavaClass unityPlayer;
        private static AndroidJavaObject unityActivity;
        private static AndroidJavaClass toastClass;
        private static void AndroidShowToast(string message, int duration)
        {
            if (unityPlayer == null)
            {
                unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                unityActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                toastClass = new AndroidJavaClass("android.widget.Toast");
            }


            if (unityActivity != null)
            {
                unityActivity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
                {
                    AndroidJavaObject toastObject =
                        toastClass.CallStatic<AndroidJavaObject>("makeText", unityActivity, message, duration);
                    toastObject.Call("show");
                }));
            }
        }
#endif

        public static void ShowToast(string message, int duration = 3)
        {
#if UNITY_EDITOR
            Debug.Log(message);
#elif UNITY_ANDROID
            AndroidShowToast(message,duration);
#elif UNITY_IOS
#else
#endif
        }

        #endregion

    }

    
    
}