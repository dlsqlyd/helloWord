using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using DH.Foundations;
using DH.Foundations.Event;
using DH.NativeCore.Platform;
using DH.QQGames.Manager;
using DHFramework;
using DHFramework.Json;
using Facebook.MiniJSON;
using UnityEngine;
using UnityEngine.Networking;

namespace DH.NativeCore
{
    public partial class ULogin
    {
        private const string tokenAccountKey = "dhAccountId";
        private const string tokenExpireKey = "expire";

        private const string jwt_secret = "DH.Bpc-login#jwt_secret123";
        private const string ResponseData_Code = "code";
        private const string ResponseData_DHToken = "dh_token";
        private const string ResponseData_ErrorMsg = "errmsg";
        private const string Third_Uid = "third_uid";
        private const string Third_Plat = "third_plat";
        private const string Sm_Id = "sm_id";
        private const string Dh_Account = "dh_account";
        private const string ShuMeiID = "ShuMeiID";


        private UnityWebRequest httpRequest;
        private string baseUrl = "https://ulogin-vsn.dhgames.cn:18080"; //"http://10.0.10.211:8080";
        [Tooltip("Post到登陆中心服务器的HTTP请求的超时时间")]
        [SerializeField]
        private float HTTPTimeout = 30;

        private IEnumerator httpTimeoutTask;

        private void StartHttpRequestTimeoutTask(Action timeoutAction)
        {
            DHLog.Debug("Start Http Request timeout task..");

            httpTimeoutTask = CreateTimeoutTask(HTTPTimeout, timeoutAction);
            StartTimeoutTask(httpTimeoutTask);
        }

        private void StopRequestTimeoutTask()
        {
            DHLog.Debug("Stop Http Request timeout task..");

            StopTimeoutTask(httpTimeoutTask);
            httpTimeoutTask = null;
        }

        private void OnHttpRequestTimeout(string errorInfo)
        {
            DHLog.Debug("On Http Request timeout..");

            LoginFailed(ULoginResult.Failed, errorInfo);
            httpTimeoutTask = null;
        }

        #region Fast Login

        private void RequestFastLogin(string dhToken)
        {
            Dictionary<string, object> loginReqArgs = new Dictionary<string, object>();
            loginReqArgs["dh_token"] = dhToken;
            var clientInfo = CreateClientInfo();
            loginReqArgs["client"] = clientInfo;
            var gameInfo = CreateGameInfo();
            loginReqArgs["game"] = gameInfo;

            var loginReqArgsJson = Json.Serialize(loginReqArgs);
            StartHttpRequestTimeoutTask(() => { OnHttpRequestTimeout("Request fast login timeout."); });

            StartCoroutine(
                HttpPost(baseUrl + "/login/fast", loginReqArgsJson, ReqComplete));
        }

        #endregion

        #region Third Login
        

        /// <summary>
        ///  Change log:new version native login callback
        ///  must put the third_plat into json args
        ///  third_plat must sync with server config
        /// </summary>
        /// <param name="thirdArgs"></param>
        /// <param name="instanceCurrentContext"></param>
        private void RequestThirdLogin(Dictionary<string, object> thirdArgs)
        {
            DHLog.Debug("RequestThirdLogin Start");

            if (thirdArgs.ContainsKey(Dh_Account))
            {
                //dh数字账号
                object dhAccountStr = thirdArgs.ReadValue<object>(Dh_Account);
                runtimeDhAccount = long.Parse(dhAccountStr.ToString());
            }

            //通过DH_Token判断是国内还是海外，有则为国内，否则为海外
            string dh_token = String.Empty;
            //国内
            if (thirdArgs.ContainsKey("dh_token"))
            {
                dh_token = thirdArgs.ReadValue<string>("dh_token");
                if (string.IsNullOrEmpty(dh_token))
                {
                    LoginFailed(ULoginResult.Failed, "Native not have dh_token");
                    return;
                }
                //国内渠道不缓存DH_TOKEN，直接把所有Json透传回项目
                string thirdJson = DHUtility.Json.ToJson(thirdArgs);
                DHLog.Debug($"RequestThirdLogin Domestic login json->{thirdJson}");
                //此处由于不需要缓存DH_TOKEN所以直接调用接口回调
                LoginSuccess( dh_token, thirdJson,false);
            }//海外
            else
            {
                thirdArgs["extra"] = "";
                thirdArgs["bundle_id"] = DeviceUtility.GetBundleId();
                
                /*thirdLoginReqArgs["third_uid"] = thirdArgs["third_uid"];
                thirdLoginReqArgs["third_token"] = thirdArgs["third_token"];*/

                // client info and game info data
                var clientInfo = CreateClientInfo();
                thirdArgs["client"] = clientInfo;
                var gameInfo = CreateGameInfo();
                thirdArgs["game"] = gameInfo;

                StartHttpRequestTimeoutTask(() => { OnHttpRequestTimeout("Request third login timeout."); });

                var loginReqArgsJson = Json.Serialize(thirdArgs);
                StartCoroutine(
                    HttpPost(baseUrl + "/login/third", loginReqArgsJson, ReqComplete));

                DHLog.Debug($"RequestThirdLogin End;Parameter is {loginReqArgsJson}");
            }
            
        }

        #endregion

        #region Visitor Login

        private void RequestVisitorLogin()
        {
            Dictionary<string, object> loginReqArgs = new Dictionary<string, object>();
            loginReqArgs["dhid"] = DeviceUtility.GetShuMeiDroidHangIDInternal();//GetGuestLoginIdInternal(); 
            var clientInfo = CreateClientInfo();
            loginReqArgs["client"] = clientInfo;
            var gameInfo = CreateGameInfo();
            loginReqArgs["game"] = gameInfo;

            StartHttpRequestTimeoutTask(() => { OnHttpRequestTimeout("Request visitor login timeout."); });

            var loginReqArgsJson = Json.Serialize(loginReqArgs);
            DHLog.Debug("VisitorLogin->" + loginReqArgsJson);
            Log.ULogClient.ReportInfo( Log.ULogClient.TagLogin, "VisitorLogin",loginReqArgsJson);
            StartCoroutine(
                HttpPost(baseUrl + "/login/visitor", loginReqArgsJson, ReqComplete));
        }

        #endregion

        #region Vistor Bind Thrid

        private void RequestVisitorBindThird(Dictionary<string, object> thirdArgs)
        {
            Dictionary<string, object> visitorBindThirdReq = new Dictionary<string, object>();
            visitorBindThirdReq["dhid"] = DeviceUtility.GetShuMeiDroidHangIDInternal();
            visitorBindThirdReq["dh_token"] = GetDHTokenInternal();

            //add third args
            foreach (var args in thirdArgs)
            {
                visitorBindThirdReq[args.Key] = args.Value;
                DHLog.Debug($"Data transport directly to server key: {args.Key} value: {args.Value}");
            }
            
            visitorBindThirdReq["extra"] = "";
            visitorBindThirdReq["bundle_id"] = DeviceUtility.GetBundleId();

            StartHttpRequestTimeoutTask(() => { OnHttpRequestTimeout("Request visitor bind timeout."); });

            var loginReqArgsJson = Json.Serialize(visitorBindThirdReq);
            StartCoroutine(HttpPost(baseUrl + "/bind/third", loginReqArgsJson, ReqComplete));
        }


        #endregion

        
        #region sms Login

        /// <summary>
        ///  Change log:new version native login callback
        ///  must put the third_plat into json args
        ///  third_plat must sync with server config
        /// </summary>
        /// <param name="thirdArgs"></param>
        private void RequestSmsLogin(Dictionary<string, object> thirdArgs,bool isVerifyState)
        {
            DHLog.Debug($"RequestSmsLogin Start");
            
            Dictionary<string, object> thirdLoginReqArgs = new Dictionary<string, object>();
            
            //add third args
            // transport third part SDK parameters directly to login server
            foreach (var args in thirdArgs)
            {
                thirdLoginReqArgs[args.Key] = args.Value;
                DHLog.Debug($"Data transport directly to server key: {args.Key} value: {args.Value}");
            }

            // client info and game info data
            var clientInfo = CreateClientInfo();
            thirdLoginReqArgs["client"] = clientInfo;
            
            var gameInfo = CreateGameInfo();
            thirdLoginReqArgs["game"] = gameInfo;

            StartHttpRequestTimeoutTask(() => { OnHttpRequestTimeout("Request third login timeout."); });

            var loginReqArgsJson = Json.Serialize(thirdLoginReqArgs);

            // login state
            if (!isVerifyState)
            {
                selectedLoginType = LoginType.MobileCode;
                StartCoroutine(
                    HttpPost(baseUrl + "/login/sms", loginReqArgsJson, ReqComplete));

                DHLog.Debug($"RequestThirdLogin End;Parameter is {loginReqArgsJson}");
            }
            // verify state
            else
            {
                StartCoroutine(
                    HttpPost(baseUrl + "/login/sms", loginReqArgsJson, ReqComplete));

                DHLog.Debug($"RequestThirdLogin End;Parameter is {loginReqArgsJson}");
            }
        }

        #endregion
        
        /// <summary>
        /// 通过accounid获取token登录
        /// </summary>
        /// <param name="accountID"></param>
        private void RequestAccountIDLogin(int accountID)
        {
#if DH_DEBUG
            Dictionary<string, int> accountDic = new Dictionary<string, int>();
            accountDic["accountId"] = accountID;
            string accountIDJson = Json.Serialize(accountDic);
            StartCoroutine(
                HttpPost(baseUrl + "/login/account", accountIDJson, ReqComplete)
            );
#endif
        }

        private void RequestAccountLocalTokenLogin(int accountID, long expireTime)
        {
            var unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var now = (long)((DateTime.UtcNow - unixEpoch).TotalSeconds);
            expireTime = now + expireTime;
            var payload = new Dictionary<string,object>()
            {
                {tokenAccountKey, accountID},
                {tokenExpireKey,expireTime}
            };
            
            string dh_token = JWT.JsonWebToken.Encode(payload, jwt_secret, JWT.JwtHashAlgorithm.HS256);
            Dictionary<string, string> paramsDic = new Dictionary<string, string>();
            paramsDic["dh_token"] = dh_token;
            paramsDic["dh_account"] = accountID.ToString();
            string paramsJson = DHUtility.Json.ToJson(paramsDic);
            LoginSuccess(dh_token, paramsJson);
        }
       

        private IEnumerator HttpPost(string url, string json, Action<string, long, string> httpCallback)
        {
            DHLog.Debug($"Start HttpPost json url {url}, : {json}");

            if (string.IsNullOrEmpty(json))
            {
                yield break;
            }

            if (httpRequest != null)
            {
                yield break;
            }

            byte[] data = Encoding.UTF8.GetBytes(json);

            httpRequest = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST);
            httpRequest.chunkedTransfer = true;
            httpRequest.timeout = 30;
            httpRequest.SetRequestHeader("Content-Type", "application/json;charset=utf-8");
            httpRequest.uploadHandler = new UploadHandlerRaw(data);
            httpRequest.downloadHandler = new DownloadHandlerBuffer();

            yield return httpRequest.SendWebRequest();

            httpCallback?.Invoke(httpRequest.downloadHandler.text, httpRequest.responseCode, httpRequest.error);
            
            // if (!httpRequest.isHttpError || !httpRequest.isNetworkError)
            // {
            //     postComplete?.Invoke(httpRequest);
            // }
            // else
            // {
            //     postError?.Invoke(httpRequest);
            // }

            httpRequest.Dispose();
            httpRequest = null;

            DHLog.Debug($"End HttpPost");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <param name="json"></param>
        /// <param name="postComplete"></param>
        /// <param name="postError"></param>
        /// <param name="retryCount">重试次数</param>
        /// <param name="timeout">超时时间</param>
        /// <returns></returns>
        private IEnumerator HttpPostWithRetry(string url, string json, Action<UnityWebRequest> postComplete,
            Action<UnityWebRequest> postError,
            int retryCount, int timeout)
        {
            DHLog.Debug($"Start HttpPost json : {json}");

            if (string.IsNullOrEmpty(json))
            {
                postError?.Invoke(null);
                yield break;
            }

            if (httpRequest != null)
            {
                postError?.Invoke(null);
                yield break;
            }

            byte[] data = Encoding.UTF8.GetBytes(json);

            for (int index = 0; index < retryCount + 1; index++)
            {
                httpRequest = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST)
                {
                    chunkedTransfer = true, 
                    timeout = timeout
                };
                
                httpRequest.SetRequestHeader("Content-Type", "application/json;charset=utf-8");
                httpRequest.uploadHandler = new UploadHandlerRaw(data);
                httpRequest.downloadHandler = new DownloadHandlerBuffer();

                yield return httpRequest.SendWebRequest();
                if (!httpRequest.isNetworkError && !httpRequest.isHttpError)
                {
                    postComplete?.Invoke(httpRequest);
                    httpRequest.Dispose();
                    httpRequest = null;
                    yield break;
                }
                else
                {
                    if (index == retryCount)
                    {
                        postError?.Invoke(httpRequest);
                    }
                    else
                    {
                        DHLog.Debug("Retry http request");
                    }
                    
                    httpRequest.Dispose();
                    httpRequest = null;
                }
            }

            DHLog.Debug($"End HttpPost");
        }


        /// <summary>
        /// 登录通用回调
        /// </summary>
        /// <param name="result">返回结果</param>
        /// <param name="rspCode">http错误码</param>
        /// <param name="httpError">http错误信息</param>
        private void ReqComplete(string result, long rspCode, string httpError)
        {
            StopRequestTimeoutTask();

            if (rspCode != 200)
            {
                ReqFailed(rspCode, httpError);
                return;
            }

            string responseJson = result;
            var responseArgs = DHUtility.Json.ToObject<Dictionary<string, object>>(responseJson);
            
            if (!responseArgs.ContainsKey(ResponseData_Code))
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagLogin, "ReqComplete",
                    $"LoginFailed,responseArgs not have matched {nameof(ResponseData_Code)}.->{responseArgs.Keys}");
                LoginFailed(ULoginResult.Failed, $"Server response data error: no {ResponseData_Code}.");
                return;
            }
            
            long code = responseArgs.ReadValue<long>(ResponseData_Code);
            if (code != 0)
            {
                if (!responseArgs.ContainsKey(ResponseData_ErrorMsg))
                {
                    LoginFailed(ULoginResult.Failed, "Not have errormsg");
                    return;
                }
                string errorMsg = responseArgs[ResponseData_ErrorMsg].ToString();
                Log.ULogClient.ReportError(Log.ULogClient.TagLogin, "ReqComplete",$"LoginFailed, code:{code} errorMsg:{errorMsg}");
                LoginFailed(ULoginResult.Failed, errorMsg);
                return;
            }
            
            //时间戳改变(手机验证码登录用)
            //validVerifyTime = DateTime.UtcNow.AddSeconds(VerifyCodeCd);

            if (!responseArgs.ContainsKey(ResponseData_DHToken))
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagLogin, "ReqComplete",
                    $"LoginFailed,responseArgs not have matched {nameof(ResponseData_DHToken)}.->{responseArgs.Keys}");
                LoginFailed(ULoginResult.Failed, $"Server response data error: no {ResponseData_DHToken}.");
                return;
            }
            
            var dh_token = responseArgs.ReadValue<string>(ResponseData_DHToken);
            LocalSaveDHToken(selectedLoginType, dh_token);

            //游客登录时不需要该参数
            // if (responseArgs.ContainsKey(Third_Uid))
            // {
            //     //第三方登录id
            //     string thirdUid = responseArgs.ReadValue<string>(Third_Uid);
            // }
            // else
            // {
            //     Log.ULogClient.SendNativeInfoToBI(
            //         "ContainsKeyFailed,Not have Third_Uid",
            //         Log.ULogClient.TagLogin, "ReqComplete");
            // }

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
            
            if (responseArgs.ContainsKey(Dh_Account))
            {
                //dh数字账号
                long dhAccount = responseArgs.ReadValue<long>(Dh_Account);
                LocalSaveAccount(dhAccount);
            }
            else
            {
                Log.ULogClient.ReportWarning(Log.ULogClient.TagLogin, "ReqComplete","ContainsKeyFailed, Not have Dh_Account");
            }
            
            
            //此处通过标志位判断是登录还是绑定
            if (currentContext == ULoginContext.Bind)
            {
                //如果玩家已经绑定到第三方平台，例如fb/google
                string bind_third_plat = responseArgs.ReadValue<string>(Third_Plat);
                if (!string.IsNullOrEmpty(bind_third_plat))
                {
                    visitorBindPlat = ConvertToBindPlatform(bind_third_plat);
                    BindComplete(ULoginResult.Success, dh_token);
                }
                else
                {
                    // 绑定第三方平台时服务器未正确返回Platform参数
                    Log.ULogClient.ReportWarning(Log.ULogClient.TagLogin, "ReqComplete",
                        "Server Not have param Third_Plat,Bind failed.");
                    LoginFailed(ULoginResult.ServerResponseError, "Server Not have param Third_Plat,Bind failed.");
                }
            }
            else if(currentContext == ULoginContext.Login)
            {
                LoginSuccess(dh_token, responseJson);
            }
            
            DHLog.Debug($"ReqComplete json is->{responseJson}");
        }

        /// <summary>, 
        /// 登录失败通用回调
        /// </summary>
        private void ReqFailed(long rspCode, string msg)
        {
            StopRequestTimeoutTask();
            Log.ULogClient.ReportError(Log.ULogClient.TagLogin, "ReqFailed", $"rsp error {rspCode} msg is.->{msg}");
            LoginFailed(ULoginResult.ServerResponseError,
                $"Server rspCode error: code not 0. code is->{rspCode},msg->{msg}");
        }
        
        
    }
}