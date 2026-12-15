using System;
using System.Collections.Generic;
using DH.Foundations.Event;
using DH.Log;
using DH.NativeCore.Windows;
using DHFramework;
using UnityEngine;

namespace DH.NativeCore
{
    [ClassRegist]
    public partial class ULogin
    {
        /// <summary>
        /// 调用原生登录接口回调
        /// </summary>
        /// <param name="jsonArgs">{"ErrorCode":0, "LoginType":1, "Data":{}}</param>
        [DHServiceCallback(EventCall.Login)]
        private static void OnNativeLoginComplete(string jsonArgs)
        {
            DHLog.Debug("OnNativeLoginComplete Begin!!!!!!!!!!!");
            DHLog.Debug($"OnNativeLoginComplete : {jsonArgs}, {Instance.currentContext}");
            ULogClient.ReportInfo( ULogClient.TagLogin, nameof(OnNativeLoginComplete),jsonArgs);
            if (string.IsNullOrEmpty(jsonArgs))
            {
                //调用失败，通知项目端
                Instance.LoginFailed(ULoginResult.Failed, "Json args is empty..");
                return;
            }

            var longinInfo =
                EventNativeHelper.ParseConfig<Dictionary<string, object>>(jsonArgs, out int statusCode,
                    out string message);
            switch (statusCode)
            {
                case NativeErrorCode.CODE_SUCCEED:
                {
                    if (Instance.currentContext == ULoginContext.Bind)
                    {
                        Instance.RequestVisitorBindThird(longinInfo);
                    }
                    else
                    {
                        Instance.RequestThirdLogin(longinInfo);
                    }

                    break;
                }

                case NativeErrorCode.CODE_CANCEL:
                {
                    Instance.LoginFailed(ULoginResult.Cancel, message);
                    break;
                }

                case NativeErrorCode.CODE_FAILED:
                {
                    Instance.LoginFailed(ULoginResult.Failed, message);
                    break;
                }
                
                case NativeErrorCode.CODE_NOPLUGIN:
                {
                    Instance.LoginFailed(ULoginResult.NativeFailed, message);
                    break;
                }

                default:
                {
                    Instance.LoginFailed(ULoginResult.Failed, message);
                    break;
                }
            }
        }

        /// <summary>
        /// 调用原生登录接口回调
        /// </summary>
        /// <param name="jsonArgs">{"ErrorCode":0, "LoginType":1, "Data":{}}</param>
        [DHServiceCallback(EventCall.Logout)]
        private static void OnNativeLogoutComplete(string jsonArgs)
        {
            DHLog.Debug($"OnNativeLogoutComplete Begin,Json->{jsonArgs}");
            ULogClient.ReportInfo( ULogClient.TagLogin, nameof(OnNativeLogoutComplete),jsonArgs);
            if (string.IsNullOrEmpty(jsonArgs))
            {
                //调用失败，通知项目端
                Instance.LogoutComplete(ULoginResult.Failed, "JsonArgs is empty...");
                return;
            }

            Instance.LogoutComplete(ULoginResult.Success, jsonArgs);
        }

        /// <summary>
        /// 调用原生登录接口
        /// </summary>
        /// <param name="jsonArgs"> {"LoginType":1, "PlatformInfo":{}} </param>
        private void NativeLogin(string jsonArgs)
        {
            ULogClient.ReportInfo(ULogClient.TagLogin, nameof(NativeLogin),
                DHUtility.Format("BindContext is->{0},json is->{1}", currentContext, jsonArgs));
            UsdkNativeLogin(jsonArgs);
#if UNITY_EDITOR
            // 若存在编辑器支持的原生SDK，则不需要回调失败
            if(EventNativeHelper.nativeHelper != null)
            {
                return;
            }

            if (currentContext == ULoginContext.Bind)
            {
                BindComplete(ULoginResult.Failed, "Invalid Platform!");
            }
            else
            {
                LoginFailed(ULoginResult.Failed, "Invalid Platform!");
            }
#endif
        }

        /// <summary>
        /// 原生登录调用
        /// </summary>
        /// <param name="jsonArgs"></param>
        private static void UsdkNativeLogin(string jsonArgs)
        {
            Debug.Log("UsdkNativeLogin has begin!!~~~~~~");
            EventServiceCall.NativeCallFuncWithCallback(EventCall.Login, jsonArgs);
        }

        /// <summary>
        /// 调用原生登出接口
        /// </summary>
        /// <param name="jsonArgs"> {"LoginType":1, "PlatformInfo":{}} </param>
        private void NativeLogout(string jsonArgs)
        {
#if UNITY_EDITOR
            // 编辑器模式下，只有游客登录才直接返回登出
            // 若编辑器使用WindowsSDK进行登录，则走SDK登出逻辑
            if(selectedLoginType == LoginType.Guest)
            {
                LogoutComplete(ULoginResult.Success, "Editor or Windows Logout Success");
            }
            else
            {
                UsdkNativeLogout(jsonArgs);
            }
#elif UNITY_STANDALONE_WIN
            // 若Windows版本使用游客登录，则直接返回登出结果
            if(selectedLoginType == LoginType.Guest)
            {
                LogoutComplete(ULoginResult.Success, "Windows Guest Logout Success");
                return;
            }  

            // windows 平台除开游戏大厅以外，使用SDK功能
            if(WindowsChannelManager.Instance.channel == WindowsChannelManager.Channel.qqGames)
            {
                LogoutComplete(ULoginResult.Success, "Editor or Windows Logout Success");
                return;
            }

            UsdkNativeLogout(jsonArgs);
#else
            UsdkNativeLogout(jsonArgs);
#endif
        }

        /// <summary>
        /// 原生登出调用
        /// </summary>
        /// <param name="jsonArgs"></param>
        private static void UsdkNativeLogout(string jsonArgs)
        {
            EventServiceCall.NativeCallFuncWithCallback(EventCall.Logout, jsonArgs);
        }
    }
}