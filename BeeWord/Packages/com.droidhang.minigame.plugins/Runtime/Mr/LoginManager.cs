using System;
using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using DH.Log;
using DH.NativeCore;
using DH.NativeCore.Platform;
using DH.NativeCore.WebGL;
using DHFramework;
using DHFramework.Json;
using UnityEngine.Networking;
using UnityEngine.Scripting;

namespace DH.MiniGame.MrMini
{
#if UNITY_WEBGL && Mr_MiNi

    public class LocalCache
    {
        public string LoginToken;

        [Preserve]
        public LocalCache()
        {

        }
    }

    public class LoginManager : Singleton<LoginManager>
    {
        private const string ReportLogSubTag = "MrMini";
        
        private static readonly string CacheKey = "Mr_CacheKey";
        private static readonly string ResponseDataCode = "code";
        private static readonly string ResponseDataDHToken = "dh_token";
        private static readonly string ResponseDataErrorMsg = "errmsg";
        private static readonly string ResponseDataAccount = "dh_account";
        private static readonly string Third_Uid = "third_uid";
        private static readonly string Third_Plat = "third_plat";
        private static readonly string Sm_Id = "sm_id";
        private static readonly string Dh_Account = "dh_account";
        private static readonly string ShuMeiID = "ShuMeiID";
        private static readonly string WX_OpenId = "open_id";
        private static readonly string WX_UnionId = "union_id";
        private static readonly string WX_AppId = "app_id";
        private static readonly string Extend_Data = "extend_data";

        private static readonly string LoginThird = "login/third";
        private static readonly string LoginFast = "login/fast";

        public static string MrGameCode = "lqx";

        /// <summary>
        /// Channel Paras
        /// </summary>
        private const string DhWxAppIdKey = "DhWxAppId";

        public delegate void ThirdLoginComplete(int code, string data, string message);

        public delegate void CallWxLoginWithCallback(Action<int, object> wxLoginComplete);

        private string wxAppId;
        private string baseUrl;
        private LocalCache localCache;
        private ThirdLoginComplete loginComplete = null;

        /// <summary>
        /// UnityWebRequest 超时逻辑
        /// </summary>
        private TimeoutController timeoutController = new TimeoutController();

        public Func<Dictionary<string, string>> GetGameInfo;
        public Func<Dictionary<string, string>> GetClientInfo;

        public string WxAppid => wxAppId;
        /// <summary>
        /// 猫耳sdk登录返回的userId
        /// </summary>
        public string UserId { get; private set; }
        public bool ShowCustomer { get; private set; }

        public string OpenId { get; private set; }
        public string SessionKey { get; private set; }

        public void SetupParameters(WebGLChannelManager.WebGLChannel channelParas)
        {
            wxAppId = channelParas.GetValueByKey(DhWxAppIdKey);
        }

        public void Login(ThirdLoginComplete loginComplete,
            CallWxLoginWithCallback callWxLogin)
        {
            MrLogin(loginComplete, callWxLogin).Forget();
        }

        public void Logout(ThirdLoginComplete loginComplete)
        {
            var result = new Dictionary<string, object>()
            {
                {"ErrorCode", 0},
                {"LoginType", string.Empty},
                {"Data", new Dictionary<string, object>()},
            };

            LocalClearDHToken();

            loginComplete.Invoke(NativeErrorCode.CODE_SUCCEED, DHUtility.Json.ToJson(result), string.Empty);
        }

        private async UniTaskVoid MrLogin(ThirdLoginComplete loginComplete,
            CallWxLoginWithCallback callWxLogin)
        {
            GetLocalCache();
            //开始走正常登录流程
            this.loginComplete = loginComplete;
            callWxLogin.Invoke(CallNativeLoginComplete);
        }

        /// <summary>
        /// 是否登录成功
        /// </summary>
        /// <param name="isSuccess"></param>
        /// <param name="result"></param>
        private void CallNativeLoginComplete(int code, object result)
        {
            Dictionary<string, object> resultDic = result as Dictionary<string, object>;
            
            if (code != 1)
            {
                loginComplete(NativeErrorCode.CODE_FAILED, "", $"Native login failed, result : {result}");
                return;
            }
            
            var msgStatus = (long)resultDic["showMsgStatus"];

            if (msgStatus == 0)
            {
                UserId = resultDic["mUid"].ToString();
                OpenId = resultDic["openid"].ToString();
                SessionKey = resultDic["sessionKey"].ToString();
                var showCustomer = (long)resultDic["showCustomerIcon"];
                ShowCustomer = showCustomer == 1;
                
                var token = resultDic["token"].ToString();
                LoginInternal(token, loginComplete).Forget();
            }
            else
            {
                ShowCustomer = false;
                throw new Exception("需要弹框, 调用 MrSDK.jumpToOutside()");
            }
        }

        private async UniTaskVoid LoginInternal(string token, ThirdLoginComplete loginComplete)
        {
            Dictionary<string, object> loginReqArgs = new Dictionary<string, object>();
            SetupBaseInfo(loginReqArgs);
            loginReqArgs["third_plat"] = "mr";
            loginReqArgs["third_uid"] = UserId;
            loginReqArgs["third_token"] = token;
            loginReqArgs["access_token"] = "";
            var loginReqArgsJson = DHUtility.Json.ToJson(loginReqArgs);
            DHLog.Debug($"{ReportLogSubTag} Login->" + loginReqArgsJson);

            ULogClient.ReportInfo(Log.ULogClient.TagLogin, ReportLogSubTag, loginReqArgsJson);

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

        private async UniTask SendLoginRequest(string url, string json,
            ThirdLoginComplete loginComplete)
        {
            DHLog.Debug($"Start SendLoginRequest json url {url}, : {json}");

            if (string.IsNullOrEmpty(json))
            {
                return;
            }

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

                await LoginRequestComplete(request.downloadHandler.text, request.responseCode, request.error,
                    loginComplete);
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
            
            request.Dispose();
            DHLog.Debug($"End LoginRequest");
        }

        private async UniTask LoginRequestComplete(string result, long rspCode, string httpError,
            ThirdLoginComplete loginComplete)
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
                OnLoginCompleted(ULoginResult.Failed, $"Server response data error: no {ResponseDataCode}.", 0,
                    loginComplete);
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
                OnLoginCompleted(ULoginResult.Failed, $"Server response data error: no {ResponseDataDHToken}.", 0,
                    loginComplete);
                return;
            }

            var dhToken = responseArgs.ReadValue<string>(ResponseDataDHToken);
            UserId = responseArgs.ReadValue<string>(Third_Uid);
            var unionId = responseArgs.ReadValue<string>(WX_UnionId);

            var extendInfo = responseArgs.ReadValue<Dictionary<string, object>>(Extend_Data);
            if (extendInfo != null)
            {
                var ulogExtend = new Dictionary<string, object>()
                {
                    {WX_OpenId, string.IsNullOrEmpty(UserId) ? string.Empty : UserId},
                    {WX_UnionId, string.IsNullOrEmpty(unionId) ? string.Empty : unionId},
                    {WX_AppId, string.IsNullOrEmpty(wxAppId) ? string.Empty : wxAppId}
                };
                ULogClient.Instance.UpdateExtendInfo(ulogExtend);
            }

            LocalSaveDHToken(dhToken);

            if (responseArgs.ContainsKey(Sm_Id))
            {
                //解析后的数美id，解析失败原样返回，此时需要判断是否以2开头，是则存储该次数美ID
                string smid = responseArgs.ReadValue<string>(Sm_Id);
                bool isShumei = DHUtility.CheckShuMeiID(smid);
                if (isShumei)
                {
                    //缓存数美ID
                    PlayerPrefs.SetString(ShuMeiID, smid);
                    PlayerPrefs.Save();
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

        private async UniTask OnLoginCompleted(ULoginResult result, string message, int errorCode,
            ThirdLoginComplete loginComplete)
        {
            if (result != ULoginResult.Success)
            {
                loginComplete?.Invoke(NativeErrorCode.CODE_FAILED, string.Empty, message);
            }
            else
            {
                loginComplete?.Invoke(NativeErrorCode.CODE_SUCCEED, message, string.Empty);
            }
        }

        public LocalCache GetLocalCache()
        {
            if (localCache == null)
            {
                var json = PlayerPrefs.GetString(CacheKey, string.Empty);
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
            PlayerPrefs.SetString(CacheKey, json);
            PlayerPrefs.Save();
        }

        private void LocalSaveDHToken(string token)
        {
            var cache = GetLocalCache();
            cache.LoginToken = token;
            
            SaveCache();
        }

        private void LocalClearDHToken()
        {
            var cache = GetLocalCache();
            cache.LoginToken = string.Empty;
            
            SaveCache();
        }

        public RoleInfo GetRoleInfo()
        {
            return Usdk.RoleInfo;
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
    }

#endif
    
}