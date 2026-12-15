using System;
using System.Collections;
using System.Collections.Generic;
using DH.NativeCore.Windows;
using DHFramework;
using DHFramework.Json;
using Facebook.MiniJSON;
using UnityEngine;

namespace DH.NativeCore
{
    internal enum ULoginContext
    {
        Invalid,
        Login,
        Bind,
    }

    public partial class ULogin : MonoBehaviour
    {
        private const string ULogin_Auto_Login_Key = "ULogin_Auto_Login_Key";
        private const string Local_DHToken_Key = "DHToken";
        private const string Local_DHLoginType_Key = "DHLoginType";
        private const string SmsPhoneKey = "phone";
        private const string SmsVerifyCodeKey = "verifycode";
        private const string SmsStepKey = "step";
        private const string loginType = "loginType";
        private const string showLogin = "showLogin";
        private const string AccountID = "AccountID";
        // 60s get verify code time
        private static int VerifyCodeCd = 60;
        private const int PhoneNumberCount = 11;

        private IULoginListener listener;
        private LoginType selectedLoginType = LoginType.None;
        private Dictionary<string, string> gameInfo;
        private ULoginContext currentContext;
        /// <summary>
        /// 游客登录是否绑定第三方平台，并且绑定的平台是什么
        /// </summary>
        private LoginType visitorBindPlat;

        private DateTime validVerifyTime;
        /// <summary>
        /// 缓存账号信息，登录成功后有效，登出后无效
        /// </summary>
        private long runtimeDhAccount;

        private static ULogin instance;

        internal static ULogin Instance
        {
            get
            {
                if (!instance)
                {
                    GameObject obj = new GameObject("ULogin");
                    instance = obj.AddComponent<ULogin>();
                }

                return instance;
            }
        }

        private void Awake()
        {
            currentContext = ULoginContext.Invalid;
            selectedLoginType = LoginType.None;
            gameInfo = new Dictionary<string, string>();


            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            currentContext = ULoginContext.Invalid;
            selectedLoginType = LoginType.None;
            instance = null;
        }

        #region Login & Bind

        private void OnWindowsLoginCallback(ULoginResult result,string message)
        {
            DHLog.Debug($"Login Completed with result {result} message {message}");

            listener?.LoginComplete(selectedLoginType, ULoginResult.Success, message);

            selectedLoginType = LoginType.None;
            currentContext = ULoginContext.Invalid;
        }

        private void LoginInternal(LoginType loginType)
        {
            DHLog.Debug("call LoginInternal..");

            if (selectedLoginType != LoginType.None)
            {
                Log.ULogClient.ReportWarning(
                    Log.ULogClient.TagLogin, "LoginInternal",
                    "LoginFailed, selectedLoginType is not null");
                LoginFailed(ULoginResult.Failed, "Last login type did not clean");
                return;
            }

            //重置游客是否绑定第三方的状态
            visitorBindPlat = LoginType.None;

            // start login logic
            currentContext = ULoginContext.Login;

            //auto login
            if (loginType == LoginType.AutoLogin)
            {
                selectedLoginType = loginType;

                string lastLoginInfo = DHUnityUtil.PlayerPrefs.GetString(ULogin_Auto_Login_Key, "");
                if (string.IsNullOrEmpty(lastLoginInfo))
                {
                    Log.ULogClient.ReportWarning(
                        Log.ULogClient.TagLogin, "LoginInternal","LoginFailed, Last login data is empty");
                    LoginFailed(ULoginResult.Failed, "Last login data is empty.");
                    return;
                }

                AutoLoginInternal(lastLoginInfo);
                return;
            }


            if (loginType == LoginType.Guest)
            {
                selectedLoginType = loginType;
                GuestLoginInternal();
                return;
            }

            selectedLoginType = loginType;
            ThirdLoginInternal(loginType);
        }

        private void ChinaLoginInternal()
        {
#if UNITY_STANDALONE_WIN
            // 兼容已有的QQ游戏大厅登录
            if (TryWindowsLogin())
            {
                return;
            }
#endif
            Dictionary<string, object> jsonArgs = new Dictionary<string, object>();
          jsonArgs.Add(showLogin, true);
          string jsonArgsStr = Json.Serialize(jsonArgs);
          DHLog.Debug($"Login with parameter {jsonArgsStr}");
          NativeLogin(jsonArgsStr);
        }

        /// <summary>
        /// 第三方登录接口
        /// </summary>
        /// <param name="loginType"></param>
        private void ThirdLoginInternal(LoginType login)
        {
            DHLog.Debug($"call ThirdLoginInternal..{login}");
            
            //判断LoginType是否为第三方，不为则为国内渠道登录
            if (login == LoginType.Domestic)
            {
                ChinaLoginInternal();
                return;
            }
            
            //normal login
            Dictionary<string, object> jsonArgs = new Dictionary<string, object>();
            var nativeLoginId = login.ToPlatform();

            jsonArgs.Add(loginType, nativeLoginId);
            jsonArgs.Add(showLogin, true);
            
            
            string jsonArgsStr = Json.Serialize(jsonArgs);
            DHLog.Debug($"Login with parameter {jsonArgsStr}");
            NativeLogin(jsonArgsStr);
        }

        private int GetNextVerifyCodeTimeInternal()
        {
            var now = DateTime.UtcNow;
            if (now > validVerifyTime)
            {
                return 0;
            }

            return (int)(validVerifyTime - now).TotalSeconds;
        }
        
        private void MobileVerifyCodeLoginInternal(string phoneNumber,string verifyCode,bool getCode)
        {
            var now = DateTime.UtcNow;
            bool emptyVerifyCode = string.IsNullOrEmpty(verifyCode);
            if (emptyVerifyCode && !getCode)
            {
                LoginFailed(ULoginResult.Failed,"请输入验证码");
                return;
            }
            
            if (emptyVerifyCode && now < validVerifyTime && getCode)
            {
                LoginFailed(ULoginResult.Failed,"获取验证码过于频繁");
                return;
            }

            if (string.IsNullOrEmpty(phoneNumber) || phoneNumber.Length != PhoneNumberCount)
            {
                LoginFailed(ULoginResult.Failed,"无效的手机号码");
                return;
            }
            
            Dictionary<string,object> args = new Dictionary<string, object>();
            args.Add(SmsStepKey,emptyVerifyCode ? "verify" : "login");
            args.Add(SmsPhoneKey,phoneNumber);
            args.Add(SmsVerifyCodeKey,emptyVerifyCode ? "" : verifyCode);
            RequestSmsLogin(args,emptyVerifyCode);
        }

        private void GuestLoginInternal()
        {
            DHLog.Debug($"GuestLoginInternal");

            RequestVisitorLogin();

        }


        private void AutoLoginInternal(string jsonInfo)
        {
            DHLog.Debug($"AutoLoginInternal : {jsonInfo}");

            Dictionary<string, object> loginInfo = Json.Deserialize(jsonInfo) as Dictionary<string, object>;
            if (!loginInfo.ContainsKey(Local_DHToken_Key))
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagLogin, "AutoLoginInternal","Invalid DHToken");
                LoginFailed(ULoginResult.Failed, "Invalid DHToken");
                return;
            }

            string dhToken = loginInfo["DHToken"].ToString();
            RequestFastLogin(dhToken);
        }

        private void LogoutInternal()
        {
            DHLog.Debug("LogoutInternal");

            string lastLoginInfo = DHUnityUtil.PlayerPrefs.GetString(ULogin_Auto_Login_Key, "");
            if (string.IsNullOrEmpty(lastLoginInfo))
            {
                Log.ULogClient.ReportInfo(
                    Log.ULogClient.TagLogin, "LogoutInternal","Empty last login info use native logout");
                //LogoutComplete(ULoginResult.Success, "Last Login info is empty.");
                NativeLogout("");
                return;
            }

            Dictionary<string, object> loginInfo = Json.Deserialize(lastLoginInfo) as Dictionary<string, object>;
            if (!lastLoginInfo.Contains(Local_DHLoginType_Key))
            {
                Log.ULogClient.ReportInfo(
                    Log.ULogClient.TagLogin, "LogoutInternal","LogoutSuccess, Local_DHLoginType_Key is empty");
                LogoutComplete(ULoginResult.Success, "Last Login info is empty.");
                return;
            }

            var loginType = (long)loginInfo[Local_DHLoginType_Key];
            if (loginType == (int)LoginType.None)
            {
                Log.ULogClient.ReportInfo(
                    Log.ULogClient.TagLogin, "LogoutInternal","LogoutSuccess, loginType is none");
                LogoutComplete(ULoginResult.Success, "LoginType is none.");
                return;
            }

            if (loginType == (long)LoginType.AutoLogin 
                || loginType == (long)LoginType.Guest
                || loginType == (long)LoginType.MobileCode)
            {
                Log.ULogClient.ReportInfo(
                    Log.ULogClient.TagLogin, "LogoutInternal",
                    $"LogoutSuccess, loginType is not matched->{loginType}");
                LogoutComplete(ULoginResult.Success, "LoginType is other.");
                return;
            }
            
            NativeLogout("");
        }

        private void VisitorBindThirdInternal(LoginType thirdType)
        {
            DHLog.Debug("call VisitorBindThirdInternal..");

            if (thirdType == LoginType.None
                || thirdType == LoginType.Guest)
            {
                Log.ULogClient.ReportWarning(
                    Log.ULogClient.TagLogin, "VisitorBindThirdInternal",$"BindFailed Invalid ThirdType : {thirdType}");
                BindComplete(ULoginResult.BindInvalidThirdType, $"Invalid ThirdType : {thirdType}");
                return;
            }

            string lastLoginInfoJson = DHUnityUtil.PlayerPrefs.GetString(ULogin_Auto_Login_Key, "");
            if (string.IsNullOrEmpty(lastLoginInfoJson))
            {
                Log.ULogClient.ReportWarning(Log.ULogClient.TagLogin,
                    "VisitorBindThirdInternal", "BindFailed, lastLoginInfoJson is null");
                BindComplete(ULoginResult.Failed, $"Must Guest Login firstly, ThirdType : {thirdType}");
                return;
            }

            Dictionary<string, object> lastLoginInfo = Json.Deserialize(lastLoginInfoJson) as Dictionary<string, object>;
            if (!lastLoginInfo.ContainsKey(Local_DHLoginType_Key))
            {
                Log.ULogClient.ReportWarning(Log.ULogClient.TagLogin, "VisitorBindThirdInternal",
                    "BindFailed, lastLoginInfo not mached Local_DHLoginType_Key");
                BindComplete(ULoginResult.Failed, $"Must Guest Login firstly, ThirdType : {thirdType}");
                return;
            }

            var lastLoginType = (long)lastLoginInfo[Local_DHLoginType_Key];
            if (lastLoginType != (long)LoginType.Guest)
            {
                Log.ULogClient.ReportWarning(
                    Log.ULogClient.TagLogin, "VisitorBindThirdInternal",
                    $"BindFailed, lastLoginType is not Guest, ThirdType : {thirdType}");
                BindComplete(ULoginResult.Failed, $"Must Guest Login firstly, ThirdType : {thirdType}");
                return;
            }

            currentContext = ULoginContext.Bind;
            ThirdLoginInternal(thirdType);
        }

        #endregion

        #region ULogin Result

        private void LoginSuccess(string dhToken,string loginJson,bool saveToken = true)
        {
            if (saveToken)
            {
                LocalSaveDHToken(selectedLoginType, dhToken);
            }



            DHLog.Debug($"LoginSuccess, listener is null, {listener == null}, {listener.GetHashCode()}");

            listener?.LoginComplete(selectedLoginType, ULoginResult.Success, loginJson);

            selectedLoginType = LoginType.None;
            currentContext = ULoginContext.Invalid;
        }

        private void LoginFailed(ULoginResult result, string errorMsg)
        {
            listener?.LoginComplete(selectedLoginType, result, errorMsg);

            selectedLoginType = LoginType.None;
            currentContext = ULoginContext.Invalid;
        }

        private void LogoutComplete(ULoginResult result, string msg)
        {
            ClearLocalSaveDHToken();

            listener?.LogoutComplete(selectedLoginType, result, msg);

            selectedLoginType = LoginType.None;
            currentContext = ULoginContext.Invalid;
        }

        private void BindComplete(ULoginResult result, string msg)
        {
            if (result == ULoginResult.Success)
            {
                LocalSaveDHToken(selectedLoginType, msg);
            }

            listener?.BindComplete(result, msg);

            selectedLoginType = LoginType.None;
            currentContext = ULoginContext.Invalid;
        }

        #endregion

        private string GetDHTokenInternal()
        {
            string lastLoginInfo = DHUnityUtil.PlayerPrefs.GetString(ULogin_Auto_Login_Key, "");
            if (string.IsNullOrEmpty(lastLoginInfo))
            {
                Log.ULogClient.ReportWarning(
                    Log.ULogClient.TagLogin, "GetDHTokenInternal","lastLoginInfo is null");
                return "";
            }

            Dictionary<string, object> loginInfo = Json.Deserialize(lastLoginInfo) as Dictionary<string, object>;
            if (!loginInfo.ContainsKey(Local_DHToken_Key))
            {
                Log.ULogClient.ReportInfo(
                    Log.ULogClient.TagLogin, "GetDHTokenInternal",$"GetDHTokenInternal: not have matched Local_DHToken_Key");
                return "";
            }

            return loginInfo[Local_DHToken_Key].ToString();
        }

        private LoginType GetDHLoginTypeInternal()
        {
            string lastLoginInfo = DHUnityUtil.PlayerPrefs.GetString(ULogin_Auto_Login_Key, "");
            if (string.IsNullOrEmpty(lastLoginInfo))
            {
                Log.ULogClient.ReportInfo(
                    Log.ULogClient.TagLogin, "GetDHLoginTypeInternal","lastLoginInfo is null");
                return LoginType.None;
            }

            Dictionary<string, object> loginInfo = Json.Deserialize(lastLoginInfo) as Dictionary<string, object>;
            if (!loginInfo.ContainsKey(Local_DHLoginType_Key))
            {
                Log.ULogClient.ReportInfo(
                    Log.ULogClient.TagLogin, "GetDHLoginTypeInternal",
                    "not have mathced Local_DHLoginType_Key");
                return LoginType.None;
            }

            return (LoginType)loginInfo.ReadValue<long>(Local_DHLoginType_Key);
        }

        private void LocalSaveDHToken(LoginType loginType, string dhToken)
        {
            Dictionary<string, object> newLoginArgs = new Dictionary<string, object>();
            newLoginArgs[Local_DHLoginType_Key] = (int)loginType;
            //AutoLogin 不应该被存储，如果在绑定状态也不应该存取新的绑定平台
            if (loginType == LoginType.AutoLogin || currentContext == ULoginContext.Bind)
            {
                newLoginArgs[Local_DHLoginType_Key] = (int)GetDHLoginTypeInternal();
            }

            newLoginArgs[Local_DHToken_Key] = dhToken;
            string json = Json.Serialize(newLoginArgs);

            DHUnityUtil.PlayerPrefs.SetString(ULogin_Auto_Login_Key, json);
            DHUnityUtil.PlayerPrefs.Save();
        }

        /// <summary>
        /// 本地存储AccountID
        /// </summary>
        /// <param name="account"></param>
        private void LocalSaveAccount(long account)
        {
            runtimeDhAccount = account;
            DHUnityUtil.PlayerPrefs.SetString(AccountID,account.ToString());
            DHUnityUtil.PlayerPrefs.Save();
        }

        /// <summary>
        /// 清除登录token和accountid
        /// </summary>
        private void ClearLocalSaveDHToken()
        {
            runtimeDhAccount = 0;
            DHUnityUtil.PlayerPrefs.SetString(ULogin_Auto_Login_Key, "");
            DHUnityUtil.PlayerPrefs.SetString(AccountID, "");
            DHUnityUtil.PlayerPrefs.Save();
        }

    }
}
