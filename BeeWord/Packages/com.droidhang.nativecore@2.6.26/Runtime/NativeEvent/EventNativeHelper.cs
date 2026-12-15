using System;
using System.Collections.Generic;
#if UNITY_IOS && !UNITY_EDITOR // for dll import
using System.Runtime.InteropServices;
#endif
using DH.NativeCore;
using DH.NativeCore.Windows;
using DHFramework;
using Facebook.MiniJSON;
using LitJson;
using UnityEngine;
using static DH.Foundations.Event.EventNativeHelper;

namespace DH.Foundations.Event
{
    /// <summary>
    /// 用于c#版本SDK
    /// </summary>
    public interface INativeHelper
    {
        void CallNativeInit(string args, string callbackGameObject, string callbackFunc);
        void CallNativeUpdateInitData(string args);
        void NativeSetConfigUrl(string config);
        void NativeCreateRole(string roleInfo);
        void NativeEnterGame(string roleInfo);
        void NativeLevelUp(string roleInfo);
        void CallFuncWithCallback(string funcName, string args, string callbackGameObject, string callbackFunc);
        string CallNativeMethodWithReturn(string funcName, string args = "");
        void SetupParams(INativePlatformChannel channelInfo, UsdkConfig config);
        void SetupCommonHandler(Func<Dictionary<string, string>> clientInfo, Func<Dictionary<string, string>> gameInfo);
        IPayStore CreatePayController();
    }

    public interface INativePlatformChannel
    {
        string GetValueByKey(string key);
    }


    /// <summary>
    /// 主动调用原生事件定义
    /// </summary>
    public sealed class EventCall
    {
        /// <summary>
        /// 原生层初始化
        /// </summary>
        public const string NativeInit = "init";

        /// <summary>
        /// 原生层初始化
        /// </summary>
        public const string NativeUpdateInitData = "updateInitData";

        /// <summary>
        /// 打开社区
        /// </summary>
        public const string SocialOpen = "Social_open";

        /// <summary>
        /// 社区检查是哦否有新消息
        /// </summary>
        public const string SocialCheckNews = "Social_checkNews";

        /// <summary>
        /// 登录
        /// </summary>
        public const string Login = "Login_login";

        /// <summary>
        /// 注销
        /// </summary>
        public const string Logout = "Login_logout";

        /// <summary>
        /// 是否有退出框
        /// </summary>
        public const string ExitDialog = "Login_hasExitDialog";

        /// <summary>
        /// 展示退出框
        /// </summary>
        public const string ExitShowDialog = "Login_showExitDialog";

        /// <summary>
        /// 退出成功
        /// </summary>
        public const string ExitSuccess = "Login_exitSuccess";

        /// <summary>
        /// 展示退出框
        /// </summary>
        public const string ShowExitDialog = "Login_showExitDialog";

        /// <summary>
        /// 是否有退出框
        /// </summary>
        public const string HasExitDialog = "Login_hasExitDialog";

        /// <summary>
        /// 支付
        /// </summary>
        public const string Pay = "Pay_pay";

        /// <summary>
        /// 查未完成订单数量
        /// </summary>
        public const string CheckPendingTransactionsCount = "Pay_checkPendingTransactionsCount";

        /// <summary>
        /// 拉取所有商品信息
        /// </summary>
        public const string PayQueryProductDetails = "Pay_queryProductDetails";

        public const string PayQueryUncompleteTransaction = "Pay_queryUncompleteTransaction";

        /// <summary>
        /// 消耗商品
        /// </summary>
        public const string ConsumeProduct = "Pay_consumeProduct";

        /// <summary>
        /// 进入游戏
        /// </summary>
        public const string EnterGame = "enterGame";

        /// <summary>
        /// 打开客服
        /// </summary>
        public const string CustomerOpen = "Customer_open";

        /// <summary>
        /// 打开聊天
        /// </summary>
        public const string ChatOpen = "Chat_open";

        /// <summary>
        /// 打开私聊
        /// </summary>
        public const string ChatPmOpen = "Chat_pmOpen";

        /// <summary>
        /// 支付防沉迷检测
        /// </summary>
        public const string PayBeforeCheck = "Pay_beforeCheck";

        /// <summary>
        /// 登录防沉迷提示
        /// </summary>
        public const string LoginOpenAntiDialog = "Login_openAntiDialog";

        public const string RequestAtt = "RequestAtt";

        #region iOS内购特有的调用

        public const string RestorePurchases = "Pay_restorePurchases";
        public const string ShowLoading = "Pay_showHud";
        public const string HideLoading = "Pay_hideHud";
        public const string ReceiptInfo = "Pay_getAppReceipt";
        public const string DequeueTransactionItem = "Pay_dequeuePendingTransactionItem";
        public const string RemoveTransactionItem = "Pay_removePendingTransactionItem";
        public const string RetryVerifyTransactionItem = "Pay_retryVerifyCacheRemovePendingTransactions";

        #endregion
    }


    /// <summary>
    /// 原生回调事件定义
    /// </summary>
    public sealed class EventCallback
    {
        //通用回调定义
        public const string NativeNotifyCallback = "NativeNotifyCallback";

        //社区使用
        public const string OnNativeCloseSocial = "OnNativeCloseSocial";
        public const string OnNativeHasSocialNews = "OnNativeIsRedPoint";

        //客服使用
        public const string OnNativeCloseCustomer = "OnNativeCloseCustomer";
        public const string OnNativeHasCustomerNews = "OnNativeHasCustomerNews";

        internal const string OnNativeRequestIOSAttComplete = "OnNativeRequestIOSAttComplete";


        /// <summary>
        ///  苹果内购回调，供Usdk内部使用
        ///  Native层会自动拼接Callback
        /// </summary>
        internal sealed class ApplePay
        {
            public const string OnProductPurchaseDeferred = "OnProductPurchaseDeferred";
            public const string OnNativePay = "OnNativePay";
            public const string OnTransactionsRestored = "OnTransactionsRestored";
        }

        /// <summary>
        /// 登录防沉迷通知
        /// </summary>
        public const string LoginAntiTimeOut = "Login_antiTimeOut";
    }

    /// <summary>
    /// Demo回调定义
    /// </summary>
    public sealed class EventEditorCallback
    {
        //通用回调定义
        public const string ConfirmHasExitDialogCallback = "ExitDialogCallback";
        public const string OnSocialHasNews = "OnSocialHasNews";
        public const string OnSocialClose = "OnNativeCloseSocial";
        public const string OnCustomerHasNews = "OnCustomerHasNews";
        public const string OnCustomerClose = "OnCustomerClose";
        internal const string OnNativeRequestIOSAtt = "OnNativeRequestIOSAtt";
        internal const string OnNativeHasChatNewsCallback = "OnNativeHasChatNewsCallback";
        internal const string OnNativeCloseChatCallback = "OnNativeCloseChatCallback";
    }


    /// <summary>
    /// 原生回调Json结构
    /// </summary>
    public sealed class EventEntity
    {
        public ArgsJsonEntity argsJson = new ArgsJsonEntity();
        public string method;
    }

    public sealed class ArgsJsonEntity
    {
        public ArgsJsonEntity()
        {
        }

        /// <summary>
        /// 防止原生层string嵌套导致发序列化解析失败
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public static implicit operator ArgsJsonEntity(string args)
        {
            DHLog.Debug($"ArgsJsonEntity{args}");
            return JsonMapper.ToObject<ArgsJsonEntity>(args);
        }

        public int statusCode;
        public string data;
        public string message;
    }


    /// <summary>
    /// 平台区分宏定义
    /// </summary>
    public static class EventNativeHelper
    {
        /// <summary>
        /// Json原生交互嵌套解析函数
        /// </summary>
        /// <param name="json"></param>
        /// <param name="statusCode"></param>
        /// <param name="message"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T ParseConfig<T>(string json, out int statusCode, out string message) where T : new()
        {
            statusCode = -1;
            message = String.Empty;
            if (string.IsNullOrEmpty(json))
            {
                return default(T);
            }

            try
            {
                var argsObj = DHUtility.Json.ToObject<ArgsJsonEntity>(json);
                statusCode = argsObj.statusCode;
                message = argsObj.message;
                if (string.IsNullOrEmpty(argsObj.data))
                {
                    return default(T);
                }

                var tObj = DHUtility.Json.ToObject<T>(argsObj.data);
                return tObj;
            }
            catch (Exception ex)
            {
                if (statusCode == 0)
                {
                    DHLog.Error(ex.ToString());
                }
                else
                {
                    DHLog.Debug($"Json form failed, json is->{json}");
                }
            }

            return default(T);
        }

        /// <summary>
        /// Json原生交互嵌套解析函数
        /// </summary>
        /// <param name="json"></param>
        /// <param name="statusCode"></param>
        /// <param name="message"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static string ParseConfig(string json, out int statusCode, out string message)
        {
            statusCode = -1;
            message = String.Empty;
            if (string.IsNullOrEmpty(json))
            {
                return null;
            }

            try
            {
                var argsObj = DHUtility.Json.ToObject<ArgsJsonEntity>(json);
                statusCode = argsObj.statusCode;
                message = argsObj.message;
                if (string.IsNullOrEmpty(argsObj.data))
                {
                    return string.Empty;
                }

                return argsObj.data;
            }
            catch (Exception ex)
            {
                DHLog.Error(ex.ToString());
            }

            return string.Empty;
        }

#if UNITY_ANDROID && !UNITY_EDITOR && !LOCAL_BUILD
        private const string JavaClassName = "com.unity3d.player.UnityPlayer";
        private static AndroidJavaObject nativeJavaObject;
#elif UNITY_IOS && !UNITY_EDITOR && !LOCAL_BUILD
        [DllImport ("__Internal")]
        private static extern void init(string args,string callbackGameObject,string callbackFunc);
        [DllImport ("__Internal")]
        private static extern void updateInitData(string args);
        [DllImport ("__Internal")]
        private static extern void setConfigUrl(string args);
        [DllImport ("__Internal")]
        private static extern void createRole(string roleInfo);
        [DllImport ("__Internal")]
        private static extern void enterGame(string roleInfo);
        [DllImport ("__Internal")]
        private static extern void levelUp(string roleInfo);
        [DllImport ("__Internal")]
        private static extern void callFuncWithCallback(string funcName,string args,string callbackGameObject,string callbackFunc);
        [DllImport ("__Internal")]
        private static extern string callFunc(string funcName,string json);
#endif
        
        public static INativeHelper nativeHelper;

        /// <summary>
        /// 初始化函数
        /// </summary>
        static EventNativeHelper()
        {
            //平台定义
#if UNITY_ANDROID && !UNITY_EDITOR && !LOCAL_BUILD
        if (nativeJavaObject == null)
        {
            AndroidJavaClass loginJavaClass = new AndroidJavaClass(JavaClassName);
            nativeJavaObject = loginJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
        }
#elif UNITY_IOS && !UNITY_EDITOR && !LOCAL_BUILD
#endif
        }

        /// <summary>
        /// 原生层初始化调用
        /// </summary>
        /// <param name="args"></param>
        internal static void CallNativeInit(string args, string callbackGameObject, string callbackFunc)
        {
#if UNITY_ANDROID && !UNITY_EDITOR && !LOCAL_BUILD
            nativeJavaObject.Call("init", args,callbackGameObject,callbackFunc);
#elif UNITY_IOS && !UNITY_EDITOR && !LOCAL_BUILD
            init(args,callbackGameObject,callbackFunc);
#else
            nativeHelper?.CallNativeInit(args, callbackGameObject, callbackFunc);
            DHLog.Debug($"Native init args {args} callbackGameObject {callbackGameObject} callbackFunc {callbackFunc}");
#endif
        }

        /// <summary>
        /// 原生层更新初始化数据
        /// </summary>
        /// <param name="args"></param>
        internal static void CallNativeUpdateInitData(string args)
        {
#if UNITY_ANDROID && !UNITY_EDITOR && !LOCAL_BUILD
            nativeJavaObject.Call("updateInitData", args);
#elif UNITY_IOS && !UNITY_EDITOR && !LOCAL_BUILD
            updateInitData(args);
#else
            nativeHelper?.CallNativeUpdateInitData(args);
            DHLog.Debug($"Native updateInitData args {args}");
#endif
        }

        internal static void NativeSetConfigUrl(string config)
        {
#if UNITY_ANDROID && !UNITY_EDITOR && !LOCAL_BUILD
            nativeJavaObject.Call("setConfigUrl", config);
#elif UNITY_IOS && !UNITY_EDITOR && !LOCAL_BUILD
            setConfigUrl(config);
#else
            nativeHelper?.NativeSetConfigUrl(config);
            DHLog.Debug("Native set config url");
#endif
        }

        internal static void NativeCreateRole(string roleInfo)
        {
#if UNITY_ANDROID && !UNITY_EDITOR && !LOCAL_BUILD
            nativeJavaObject.Call("createRole", roleInfo);
#elif UNITY_IOS && !UNITY_EDITOR && !LOCAL_BUILD
            createRole(roleInfo);
#else
            nativeHelper?.NativeCreateRole(roleInfo);
            DHLog.Debug($"Native create role roleInfo {roleInfo}");
#endif
        }

        internal static void NativeEnterGame(string roleInfo)
        {
#if UNITY_ANDROID && !UNITY_EDITOR && !LOCAL_BUILD
            nativeJavaObject.Call("enterGame", roleInfo);
#elif UNITY_IOS && !UNITY_EDITOR && !LOCAL_BUILD
            enterGame(roleInfo);
#else
            nativeHelper?.NativeEnterGame(roleInfo);
            DHLog.Debug($"Native enter game roleInfo {roleInfo}");
#endif
        }

        internal static void NativeLevelUp(string roleInfo)
        {
#if UNITY_ANDROID && !UNITY_EDITOR && !LOCAL_BUILD
            nativeJavaObject.Call("levelUp", roleInfo);
#elif UNITY_IOS && !UNITY_EDITOR && !LOCAL_BUILD
            levelUp(roleInfo);
#else
            nativeHelper?.NativeLevelUp(roleInfo);
            DHLog.Debug($"Native level up roleInfo {roleInfo}");
#endif
        }


        /// <summary>
        /// 原生层调用和回调函数
        /// </summary>
        /// <param name="args"></param>
        internal static void CallFuncWithCallback(string funcName, string args, string callbackGameObject,
            string callbackFunc)
        {
            if ("Agreement_open" == funcName)
            {
#if !UNITY_EDITOR
                var data = Json.Deserialize(args) as Dictionary<string, object>;
                ULogin.InitUrlsIfNeeded();
                data["url"] = ULogin.GetLoginCenterUrl();
                args = Json.Serialize(data);
#else
                CallDefaultDataToAction(callbackFunc);
#endif
            }


#if UNITY_ANDROID && !UNITY_EDITOR && !LOCAL_BUILD
            nativeJavaObject.Call("callFuncWithCallback", funcName,args,callbackGameObject,callbackFunc);
#elif UNITY_IOS && !UNITY_EDITOR && !LOCAL_BUILD
            callFuncWithCallback(funcName,args,callbackGameObject,callbackFunc);
#else
            nativeHelper?.CallFuncWithCallback(funcName, args, callbackGameObject, callbackFunc);
            DHLog.Debug(
                $"Native callFuncWithCallback funcName {funcName} args {args} callbackGameObject {callbackGameObject} callbackFunc {callbackFunc}");
#endif
        }

        /// <summary>
        /// 返回 stateCode 0 给到项目组
        /// </summary>
        /// <param name="funcName"></param>
        /// <param name="data"></param>
        private static void CallDefaultDataToAction(string callbackFunc, string data = "Editor Mode")
        {
            EventServiceCall.CallService(callbackFunc, DHUtility.Json.ToJson(new ArgsJsonEntity()
                {statusCode = 0, message = "Unity Editor", data = data}));
        }

        /// <summary>
        ///  调用有返回值的Native层函数 
        /// </summary>
        /// <param name="args"></param>
        internal static string CallNativeMethodWithReturn(string funcName, string args = "")
        {
#if UNITY_ANDROID && !UNITY_EDITOR && !LOCAL_BUILD
            return nativeJavaObject.Call<string>("callFunc", funcName,args);
#elif UNITY_IOS && !UNITY_EDITOR && !LOCAL_BUILD
            return callFunc(funcName,args);
#else
            DHLog.Debug($"Native callFuncWithCallback funcName {funcName} args {args}");
            if(nativeHelper != null)
            {
                return nativeHelper.CallNativeMethodWithReturn(funcName,args);
            }

            // 返回编辑器下调用Native层函数的测试返回值
            if (DummyData.ContainsKey(funcName))
            {
                return DummyData[funcName];
            }

            return string.Empty;
#endif
        }

        private static Dictionary<string, string> DummyData = new Dictionary<string, string>()
        {
            {Usdk.Utility.GetUsdkId, Application.identifier}
        };
    }
}