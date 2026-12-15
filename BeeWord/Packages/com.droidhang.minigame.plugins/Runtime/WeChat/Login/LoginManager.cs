using System;
using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using DH.CommonUI;
using DH.Foundations.Event;
using DH.Log;
using DH.NativeCore;
using DH.NativeCore.Platform;
using DH.NativeCore.WebGL;
using DHFramework;
using DHFramework.Json;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Scripting;
using PlayerPrefs = DHUnityUtil.PlayerPrefs;

namespace DH.MiniGame.WeChat
{
#if UNITY_WEBGL && WECHAT_MINI
    
    public class LocalCache
    {
        public string LoginToken;
        
        /// <summary>
        /// Union Id
        /// </summary>
        public string ThirdUid;
        public string SessionKey;
        public string OpenId;

        [Preserve]
        public LocalCache()
        {
            
        }
    }
    
    public class LoginManager : Singleton<LoginManager>
    {
        private static readonly string CacheKey = "WeChatMiniCacheKey";
        private static readonly string ResponseDataCode = "code";
        private static readonly string ResponseDataDHToken = "dh_token";
        private static readonly string ResponseDataErrorMsg = "errmsg";
        private static readonly string ResponseDataAccount = "dh_account";
        private static readonly string Third_Uid = "third_uid";
        private static readonly string Third_Plat = "third_plat";
        private static readonly string Sm_Id = "sm_id";
        private static readonly string Dh_Account = "dh_account";
        private static readonly string ShuMeiID = "ShuMeiID";
        private static readonly string Third_SessionKey = "third_session_key";
        private static readonly string WX_OpenId = "open_id";
        private static readonly string WX_UnionId = "union_id";
        private static readonly string WX_AppId = "app_id";
        private static readonly string Extend_Data = "extend_data";

        private static readonly string LoginThird = "login/third";
        private static readonly string LoginFast = "login/fast";

        /// <summary>
        /// Channel Paras
        /// </summary>
        private const string MidasPaymentOfferIdKey = "MidasPaymentOfferId";
        private const string MidasCurrencyExchangeRateKey = "MidasCurrencyExchangeRate";
        private const string IOSPaymentMessageImgKey = "IOSPaymentMessageImg";
        private const string DhWxAppIdKey = "DhWxAppId";
        
        public delegate void ThirdLoginComplete(int code, string data, string message);
        public delegate void CallWxLoginWithCallback(Action<bool, string> wxLoginComplete);

        public string MidasPaymentOfferId { get; private set; }
        public int MidasCurrencyExchangeRate { get; private set; }
        public string IOSPaymentMessageImg { get; private set; }


        private string wxAppId;
        private string baseUrl;
        private LocalCache localCache;
        private string currentLoginType;
        private ThirdLoginComplete loginComplete = null;
        
        /// <summary>
        /// UnityWebRequest 超时逻辑
        /// </summary>
        private TimeoutController timeoutController = new TimeoutController();

        
        /// <summary>
        /// 微信平台的openId，登录支付，都会用到
        /// </summary>
        public string WXOpenId {
            get
            {
                if (localCache == null)
                {
                    GetLocalCache();
                }

                return string.IsNullOrEmpty(localCache.OpenId) ? localCache.ThirdUid : localCache.OpenId;
            }
        }

        public string WXSessionKey {
            get
            {
                if (localCache == null)
                {
                    GetLocalCache();
                }

                return localCache.SessionKey;
            }
        }
        
        public Func<Dictionary<string, string>> GetGameInfo;
        public Func<Dictionary<string, string>> GetClientInfo;
        public Func<Dictionary<string, string>> GetLaunchQueryOptions;

        public void SetupParameters(WebGLChannelManager.WebGLChannel channelParas)
        {
            MidasPaymentOfferId = channelParas.GetValueByKey(MidasPaymentOfferIdKey);
            IOSPaymentMessageImg = channelParas.GetValueByKey(IOSPaymentMessageImgKey);
            var exchangeRate = channelParas.GetValueByKey(MidasCurrencyExchangeRateKey);
            if(MidasPaymentOfferId == null || exchangeRate == null)
            {
                throw new Exception("Not found MidasPaymentOfferIdKey or MidasCurrencyExchangeRateKey config for wechat mini");
            }

            MidasCurrencyExchangeRate = int.Parse(exchangeRate);

            wxAppId = channelParas.GetValueByKey(DhWxAppIdKey);
        }


        public void Login(bool sessionValidate, ThirdLoginComplete loginComplete, CallWxLoginWithCallback callWxLogin)
        {
            WeChatMiniLogin(sessionValidate, loginComplete, callWxLogin).Forget();
        }

        public void Logout(ThirdLoginComplete loginComplete)
        {
            var result = new Dictionary<string, object>()
            {
                {"ErrorCode",0 },
                {"LoginType",string.Empty },
                {"Data",new Dictionary<string,object>() },
            };
            
            LocalClearDHToken();
            
            loginComplete.Invoke(NativeErrorCode.CODE_SUCCEED, DHUtility.Json.ToJson(result), string.Empty);
        }

        private async UniTaskVoid WeChatMiniLogin(bool sessionValidate, ThirdLoginComplete loginComplete, CallWxLoginWithCallback callWxLogin)
        {
            GetLocalCache();
            if (!sessionValidate)
            {
                //开始走正常登录流程
                this.loginComplete = loginComplete;
                callWxLogin.Invoke(CallNativeWxLoginComplete);
                return;
            }
            
            var result = await FastLogin(loginComplete);
            if (result)
            {
                //快速登录成功
                return;
            }
            
            //开始走正常登录流程
            this.loginComplete = loginComplete;
            callWxLogin.Invoke(CallNativeWxLoginComplete);
        }
        
        /// <summary>
        /// 是否登录成功
        /// </summary>
        /// <param name="isSuccess"></param>
        /// <param name="result"></param>
        private void CallNativeWxLoginComplete(bool isSuccess, string result)
        {
            if (!isSuccess)
            {
                loginComplete(NativeErrorCode.CODE_FAILED, "", result);
                return;
            }

            LoginInternal(result, loginComplete).Forget();
        }

        private async UniTask<bool> FastLogin(ThirdLoginComplete loginComplete)
        {
            var cache = GetLocalCache();
            if(cache == null || string.IsNullOrEmpty(cache.LoginToken))
            {
                return false;
            }
            
            var ulogExtend = new Dictionary<string, object>()
            {
                { WX_OpenId, cache.OpenId == null ? string.Empty : cache.OpenId },
                { WX_UnionId, cache.ThirdUid == null ? string.Empty : cache.ThirdUid },
                {WX_AppId, wxAppId == null ? string.Empty : wxAppId}
            };
            ULogClient.Instance.UpdateExtendInfo(ulogExtend);

            currentLoginType = nameof(FastLogin);
            
            Dictionary<string, object> loginReqArgs = new Dictionary<string, object>();
            SetupBaseInfo(loginReqArgs);
            loginReqArgs["dh_token"] = localCache.LoginToken;

            var loginReqArgsJson = DHUtility.Json.ToJson(loginReqArgs);
            DHLog.Debug("FastLogin(->" + loginReqArgsJson);
            Log.ULogClient.ReportInfo(Log.ULogClient.TagLogin, "FastLogin(", loginReqArgsJson);
            
            await SendLoginRequest(GetRequestUrl(LoginFast), loginReqArgsJson, loginComplete);
            
            return true;
        }

        private async UniTaskVoid LoginInternal(string code, ThirdLoginComplete loginComplete)
        {
            currentLoginType = nameof(LoginInternal);
            Dictionary<string, object> loginReqArgs = new Dictionary<string, object>();
            SetupBaseInfo(loginReqArgs);
            loginReqArgs["third_plat"] = "applet";
            loginReqArgs["third_uid"] = "";
            loginReqArgs["third_token"] = code;
            loginReqArgs["access_token"] = "";
            var loginReqArgsJson = DHUtility.Json.ToJson(loginReqArgs);
            DHLog.Debug("WeChatMiniGame Login->" + loginReqArgsJson);
            
            Log.ULogClient.ReportInfo(Log.ULogClient.TagLogin, "WeChatMiniLogin", loginReqArgsJson);
            
            await SendLoginRequest(GetRequestUrl(LoginThird), loginReqArgsJson, loginComplete);
        }
        
        private string GetRequestUrl(string mode)
        {
            if (baseUrl == null)
            {
                baseUrl = Usdk.LoginCenterConfigDic["vsn_addr"].ToString();
            }

            return $"{baseUrl}/{mode}";
        }
        
        private async UniTask SendLoginRequest(string url, string json, ThirdLoginComplete loginComplete)
        {
            DHLog.Debug($"Start SendLoginRequest json url {url}, : {json}");

            if (string.IsNullOrEmpty(json))
            {
                return;
            }
            
            //NativeUIManager.Instance.ShowLoading();
            
            byte[] data = Encoding.UTF8.GetBytes(json);

            var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST);
            //request.timeout = 10;
            request.SetRequestHeader("Content-Type", "application/json;charset=utf-8");
            request.uploadHandler = new UploadHandlerRaw(data);
            request.downloadHandler = new DownloadHandlerBuffer();

            try
            {
                request = await request.SendWebRequest()
                    .WithCancellation(timeoutController.Timeout(TimeSpan.FromSeconds(10)));
                timeoutController.Reset();
                
                await LoginRequestComplete(request.downloadHandler.text, request.responseCode, request.error, loginComplete);
            }
            catch (OperationCanceledException e)
            {
                if (timeoutController.IsTimeout())
                {
                    string errorMessage = $"Network request timeout.";
                    OnLoginCompleted(ULoginResult.NetworkRequestError, errorMessage
                        , 0, loginComplete);
                }
                else
                {
                    string errorMessage = $"Unknown network error";
                    OnLoginCompleted(ULoginResult.NetworkRequestError, errorMessage
                        , 0, loginComplete);
                }
            }
            catch (Exception e)
            {
                string errorMessage = $"Unknown error";
                OnLoginCompleted(ULoginResult.Failed, errorMessage
                    , 0, loginComplete);
            }
            
            //NativeUIManager.Instance.HideLoading();
            //NativeUIManager.Instance.ReleaseView();
            request.Dispose();
            DHLog.Debug($"End LoginRequest");
        }

        private async UniTask LoginRequestComplete(string result, long rspCode, string httpError, ThirdLoginComplete loginComplete)
        {
            if (rspCode != 200)
            {
                string errorMessage = $"Server rspCode error: code not 0. code is->{rspCode},msg->{httpError}";
                OnLoginCompleted(ULoginResult.NetworkRequestError, errorMessage
                    , 0, loginComplete);
                return;
            }

            string responseJson = result;
            var responseArgs = DHUtility.Json.ToObject<Dictionary<string, object>>(responseJson);

            if (!responseArgs.ContainsKey(ResponseDataCode))
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagLogin, "ReqComplete",
                    $"LoginFailed,responseArgs not have matched {nameof(ResponseDataCode)}.->{responseArgs.Keys}");
                OnLoginCompleted(ULoginResult.Failed, $"Server response data error: no {ResponseDataCode}.", 0, loginComplete);
                return;
            }

            long code = responseArgs.ReadValue<long>(ResponseDataCode);
            if (code != 0)
            {
                if (!responseArgs.ContainsKey(ResponseDataErrorMsg))
                {
                    OnLoginCompleted(ULoginResult.Failed, "Not have errormsg", (int) code, loginComplete);
                    return;
                }

                string errorMsg = responseArgs[ResponseDataErrorMsg].ToString();
                Log.ULogClient.ReportError(Log.ULogClient.TagLogin, "ReqComplete",
                    $"LoginFailed, code:{code} errorMsg:{errorMsg}");
                OnLoginCompleted(ULoginResult.Failed, errorMsg, (int) code, loginComplete);
                return;
            }

            if (!responseArgs.ContainsKey(ResponseDataDHToken))
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagLogin, "ReqComplete",
                    $"LoginFailed,responseArgs not have matched {nameof(ResponseDataDHToken)}.->{responseArgs.Keys}");
                OnLoginCompleted(ULoginResult.Failed, $"Server response data error: no {ResponseDataDHToken}.", 0, loginComplete);
                return;
            }

            var dhToken = responseArgs.ReadValue<string>(ResponseDataDHToken);
            var account = responseArgs.ReadValue<string>(Third_Uid);
            var sessionKey = "";
            var openId = "";
            var unionId = "";
            var extendInfo = responseArgs.ReadValue<Dictionary<string, object>>(Extend_Data);
            if (extendInfo != null)
            {
                sessionKey = extendInfo.ReadValue<string>(Third_SessionKey);
                openId = extendInfo.ReadValue<string>(WX_OpenId);
                unionId = extendInfo.ReadValue<string>(WX_UnionId);
                account = string.IsNullOrEmpty(unionId) ? account : unionId;

                var ulogExtend = new Dictionary<string, object>()
                {
                    { WX_OpenId, openId == null ? string.Empty : openId },
                    { WX_UnionId, unionId == null ? string.Empty : unionId },
                    {WX_AppId, wxAppId == null ? string.Empty : wxAppId}
                };
                ULogClient.Instance.UpdateExtendInfo(ulogExtend);

                ReportBytedanceClick();
            }
            
            LocalSaveDHToken(dhToken, account, sessionKey, openId);
            
            if (responseArgs.ContainsKey(Sm_Id))
            {
                //解析后的数美id，解析失败原样返回，此时需要判断是否以2开头，是则存储该次数美ID
                string smid = responseArgs.ReadValue<string>(Sm_Id);
                bool isShumei = DHUtility.CheckShuMeiID(smid);
                if (isShumei)
                {
                    //缓存数美ID
                    DHUnityUtil.PlayerPrefs.SetString(ShuMeiID, smid);
                    DHUnityUtil.PlayerPrefs.Save();
                }

                DHLog.Debug($"Sm_Id is->{smid}");
            }
            else
            {
                Log.ULogClient.ReportInfo(Log.ULogClient.TagLogin, "ReqComplete", "ContainsKeyFailed, Not have Sm_Id");
            }

            await OnLoginCompleted(ULoginResult.Success, responseJson, 0, loginComplete);
            DHLog.Debug($"ReqComplete json is->{responseJson}");
        }
        
        private async UniTask OnLoginCompleted(ULoginResult result, string message,int errorCode, ThirdLoginComplete loginComplete)
        {
            if(result != ULoginResult.Success)
            {
                // 快速登录失败，自动回退到登录界面
                if (currentLoginType == nameof(FastLogin))
                {
                    LocalClearDHToken();
                }

                loginComplete?.Invoke(NativeErrorCode.CODE_FAILED, string.Empty, message);
            }
            else
            {
                loginComplete?.Invoke(NativeErrorCode.CODE_SUCCEED, message, string.Empty);
            }

            currentLoginType = string.Empty;
        }
        
        public LocalCache GetLocalCache()
        {
            if (localCache == null)
            {
                var json = DHUnityUtil.PlayerPrefs.GetString(CacheKey, string.Empty);
                if (!string.IsNullOrEmpty(json))
                {
                    try
                    {
                        localCache = DHUtility.Json.ToObject<LocalCache>(json);
                    }
                    catch
                    {
                        localCache = new LocalCache();
                    }
                }
                else
                {
                    localCache = new LocalCache();
                }
            }
            
            return localCache;
        }
        
        private void SaveCache()
        {
            var json = DHUtility.Json.ToJson(localCache);
            DHUnityUtil.PlayerPrefs.SetString(CacheKey, json);
            DHUnityUtil.PlayerPrefs.Save();
        }

        private void LocalSaveDHToken(string token, string third_Uid, string sessionKey, string openId)
        {
            var cache = GetLocalCache();
            cache.LoginToken = token;

            if (!string.IsNullOrEmpty(sessionKey))
            {
                cache.SessionKey = sessionKey;
            }

            if (!string.IsNullOrEmpty(third_Uid))
            {
                cache.ThirdUid = third_Uid;
            }

            if (!string.IsNullOrEmpty(openId))
            {
                cache.OpenId = openId;
            }

            SaveCache();
        }

        private void LocalClearDHToken()
        {
            var cache = GetLocalCache();
            cache.LoginToken = string.Empty;
            cache.SessionKey = string.Empty;
            cache.ThirdUid = string.Empty;
            cache.OpenId = "";

            SaveCache();
        }

        #region Login Base Info

        private void SetupBaseInfo(Dictionary<string, object> loginReqArgs)
        {
            loginReqArgs["dhid"] = DeviceUtility.GetShuMeiDroidHangIDInternal();
            var clientInfo = CreateClientInfo();
            loginReqArgs["client"] = clientInfo;

            var gameInfo = CreateGameInfo();
            loginReqArgs["game"] = gameInfo;
        }

        /// <summary>
        /// Client Info
        /// </summary>
        /// <returns></returns>
        private Dictionary<string, string> CreateClientInfo()
        {
            return GetClientInfo?.Invoke() ?? new Dictionary<string, string>();
        }

        /// <summary>
        /// Game Info
        /// </summary>
        /// <param name="adid"></param>
        /// <param name="deviceToken"></param>
        /// <returns></returns>
        private Dictionary<string, string> CreateGameInfo()
        {
            return GetGameInfo?.Invoke() ?? new Dictionary<string, string>();
        }
        #endregion

        #region BI买量归因上报

        private void ReportBytedanceClick()
        {
            
            var queryDic = GetLaunchQueryOptions?.Invoke();
            if (queryDic == null)
            {
                return;
            }

            if (!queryDic.ContainsKey("clue_token"))
            {
                return;
            }
            
            Dictionary<string, string> args = queryDic;
            string jsonMsg = JsonConvert.SerializeObject(args);
            ULogClient.ReportEvent("wechat", "bytedance_click", "2200110002", jsonMsg);
            
        }

        #endregion

    }

#endif
}