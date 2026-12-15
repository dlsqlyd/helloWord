using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using DH.Foundations.Event;
using DH.Log;
using DH.NativeCore.Platform;
using DHFramework;
using Facebook.MiniJSON;
using UnityEngine;
using UnityEngine.Networking;
using Object = System.Object;

namespace DH.NativeCore
{
    public partial class ULogin
    {
        /// <summary>
        /// urls配置的域名 key
        /// </summary>
        private static readonly string UrlDomainKey = "domain";

        /// <summary>
        /// urls配置的域名 key
        /// </summary>
        private static readonly string UrlEnvKey = "env";

        /// <summary>
        /// 集群类型
        /// </summary>
        private static readonly string ClusterTypeKey = "cluster_type";

        /// <summary>
        /// urls json 放的文件名，放在 Application.streamingAssetsPath 下.
        /// </summary>
        private static readonly string UrlConfigsFileName = "dhu_urls.json";

        /// <summary>
        /// 域名请求的 url
        /// </summary>
        private static string DomainRequestUrl = "";

        /// <summary>
        /// domain 请求 新 domain 的 path
        /// </summary>
        private static readonly string DomainRequestPath = "/domain";
        /// <summary>
        /// 请求登录中心所有配置的path
        /// </summary>
        private static readonly string FullCfgReqPath = "/full_cfg";
        /// <summary>
        /// 请求登录中心服务器列表的path
        /// </summary>
        private static readonly string RoleServerListReqPath = "/role_server_list";
        /// <summary>
        /// 请求登录中心公告配置的path
        /// </summary>
        private static readonly string GetNoticetReqPath = "/get_notice";
        /// <summary>
        /// 请求的域名
        /// </summary>
        private static string domain = "";

        /// <summary>
        /// Neo 配置的模版
        /// </summary>
        public static Dictionary<string, string> loginConfigDicTemp = new Dictionary<string, string>();

        /// <summary>
        /// 初始化调用
        /// </summary>
        /// <param name="baseUrl">登录中心的日志</param>
        /// <param name="gameInfo">（必传）需要游戏传入的参数 channel : "xx", language : "xxx", game_cd : "xxx" </param>
        /// game_cd 地址 https://www.yuque.com/books/share/4288a34b-55ff-4560-8c67-0a784896b3cb/mqh3ou
        [Obsolete(Usdk.InterfaceRemoved)]
        public static void Initialize(string baseUrl, Dictionary<string, string> gameInfo)
        {
            if (baseUrl.EndsWith("/"))
            {
                baseUrl = baseUrl.Remove(baseUrl.Length - 1);
            }

            Instance.baseUrl = baseUrl;

            //cache game Info
            Instance.gameInfo.Clear();
            foreach (var info in gameInfo)
            {
                Instance.gameInfo[info.Key] = info.Value;
            }
        }

        /// <summary>
        /// 内部初始化调用
        /// </summary>
        /// <param name="config"></param>
        internal static void UloginInit(UsdkConfig config)
        {
            // Instance.baseUrl = config.loginCenterUrl;

            //cache game Info
            Instance.gameInfo.Clear();

            Instance.gameInfo[LoginCenterDefine.Channel] = config.channel;
            Instance.gameInfo[LoginCenterDefine.Language] = config.language;
            Instance.gameInfo[LoginCenterDefine.ChannelTag] = "";
            Instance.gameInfo[LoginCenterDefine.GameCode] = config.gameCode;
        }

        /// <summary>
        /// 设置登录结果回调
        /// </summary>
        /// <param name="listener">登录结果回调</param>
        public static void SetULoginListener(IULoginListener listener)
        {
            DHLog.Debug($"SetULoginListener, listener is null, {listener == null}， {listener?.GetHashCode()}");

            Instance.listener = listener;
        }

        /// <summary>
        /// 是否使用一次性dh Id: useFlag=true 代表 这个id会随着应用重新安装（删除后重新安装）而进行变化，每次安装都不一样；
        /// useFlag = false, 不启用，dh id 和设备绑定，每次安装都一样
        /// </summary>
        /// <param name="useFlag"></param>
        public static void UseOnceDHIdForInstall(bool useFlag)
        {
            DeviceUtility.EnableOnceDHIdForInstall = useFlag;
        }

        /// <summary>
        /// 登录
        /// 新增手机一键登陆Type：MobileAuto
        /// </summary>
        /// <param name="loginType">登录方式</param>
        public static void Login(LoginType loginType)
        {
            DHLog.Debug("call Login..");

            Instance.LoginInternal(loginType);
        }

        /// <summary>
        ///  获取验证码接口
        ///  如果传入的phoneNumber为空字符或者null，则会判定为无效的登陆信息，直接返回登陆失败
        ///  新增登陆失败的错误，具体参考ULogin接入文档
        /// </summary>
        /// <param name="phoneNumber">手机号码,不能为空</param>
        public static void GetMobileVerifyCode(string phoneNumber)
        {
            Instance.MobileVerifyCodeLoginInternal(phoneNumber, string.Empty, true);
        }

        /// <summary>
        ///  使用手机验证码登陆
        ///  如果传入的verifyCode为空字符或者null，则会判定为无效的验证码    
        ///  如果传入的phoneNumber为空字符或者null，则会判定为无效的登陆信息，直接返回登陆失败
        ///  新增登陆失败的错误，具体参考ULogin接入文档
        /// </summary>
        /// <param name="phoneNumber">手机号码,不能为空</param>
        /// <param name="verifyCode">获取到的手机验证码，没有则传空字符</param>
        /// <param name="codeCdTime">获取手机验证码冷却时间</param>
        public static void MobileVerifyCodeLogin(string phoneNumber, string verifyCode, int codeCdTime = 60)
        {
            DHLog.Debug("call mobile verify code login");
            VerifyCodeCd = codeCdTime;
            Instance.MobileVerifyCodeLoginInternal(phoneNumber, verifyCode, false);
        }

        /// <summary>
        /// 获取下次能获取验证码的时间
        /// 如果返回0，则表示可以重新获取新的验证码
        /// 如果返回值>0，则表示需要等待return value秒后才能重新获得验证码
        /// </summary>
        /// <returns></returns>
        public static int GetNextVerifyCodeTime()
        {
            return Instance.GetNextVerifyCodeTimeInternal();
        }

        /// <summary>
        /// 用于测试时，使用游戏的accountId登录账号;
        /// 项目需要做一个accountId输入框，来输入获取；
        /// </summary>
        /// <param name="account">游戏的accountId</param>
        public static void AccountIDLogin(int account)
        {
            DHLog.Debug("Input account id is->" + account);
            Instance.RequestAccountIDLogin(account);
        }

        /// <summary>
        /// 用于测试时，使用游戏的accountId直接本地生成token;
        /// 该API仅用于测试时使用，请勿在发布版本中使用；
        /// </summary>
        /// <param name="account">游戏的accountId</param>
        /// <param name="expireTime">token有效时间，秒为单位(如果传0，则使用默认300秒有效时间)</param>
        public static void LocalTokenLogin(int account, long expireTime)
        {
            DHLog.Debug("Input account id is->" + account);
            DHLog.Debug("Input expire time is->" + expireTime);
            Instance.RequestAccountLocalTokenLogin(account, expireTime);

#if !DEVELOPMENT_BUILD && !UNITY_EDITOR
            throw new InvalidOperationException("Don't use this API in release mode");
#endif
        }

        /// <summary>
        /// 绑定
        /// </summary>
        /// <param name="targetBindType">想要绑定的目标第三方平台</param>
        public static void Bind(LoginType targetBindType)
        {
            DHLog.Debug($"Call Bind.. targetBindType = {targetBindType}");
            Instance.VisitorBindThirdInternal(targetBindType);
        }

        /// <summary>
        /// 登录防沉迷弹窗展示
        /// </summary>
        public static void LoginOpenAntiDialog()
        {
            EventServiceCall.NativeCallFuncWithCallback(EventCall.LoginOpenAntiDialog);
        }

        /// <summary>
        /// 登出，玩家主动点击登出按钮时调用，正常退出游戏不需要调用
        /// </summary>
        public static void Logout()
        {
            Instance.LogoutInternal();
        }

        /// <summary>
        /// 清除本地缓存的登录信息，清除后GetDHToken将返回空字符串，GetLoginType返回none
        /// </summary>
        public static void ClearLoginInfo()
        {
            Instance.ClearLocalSaveDHToken();
        }

        public static string GetLoginCenterUrl()
        {
            return string.Format(loginConfigDicTemp[Usdk.Config.VsnAddr], domain);
        }

        /// <summary>
        /// 登录成功时， 获取到当前登录类型；
        /// 未登录时，获取到上一次登录的类型；
        /// 如果上一次登出，获取到None
        /// </summary>
        /// <returns></returns>
        public static LoginType GetLoginType()
        {
            return Instance.GetDHLoginTypeInternal();
        }

        /// <summary>
        /// 获取游客登录绑定的平台类型，必须保证登录后调用，登录前调用不能保证返回结果；
        /// 如果当前登录类型不是游客，返回none；
        /// 如果当前登录类型是游客，返回第三方平台类型，如Facebook/Google
        /// </summary>
        /// <returns></returns>
        public static LoginType VisitorBindPlat()
        {
            LoginType curLoginType = Instance.GetDHLoginTypeInternal();
            if (curLoginType != LoginType.Guest)
            {
                return LoginType.None;
            }

            return Instance.visitorBindPlat;
        }

        #region RequestLoginCenterConfig

        private static Action<bool, string> loginCenterConfigResponse = null;

        /// <summary>
        /// 请求登录中心的配置参数，和ULogin初始化生命周期无关，可以在任何需要的地方调用
        /// </summary>
        /// <param name="url">登录中心url，根据包名确定</param>
        /// <param name="vsn">当前版本号</param>
        /// <param name="response"></param>
        /// <param name="retryCount">重试次数，默认0次</param>
        /// <param name="timeout">超时时间，默认6s</param>
        /// 请求结果回调函数；
        /// bool值为true代表请求成功，string参数为配置的json字符串，例如：
        ///{
        ///     "cluster_type":0,             //集群类型：0普通 1审核 2测试
        ///     "ugate_addr":"xxxxxx",        //ugate地址
        ///     "vsn_addr":"xx",              //版本检查地址  
        ///     "upay_addr":"xx",             //upay地址
        ///     "uchat_addr":"xx",            //uchat地址
        ///     "community_addr":"xx",        //社区地址
        ///     "aics_ws_addr":"xx"           //客服地址
        ///     "aics_http_addr":"xxx"        //客服http地址
        /// }
        /// 
        /// bool值为false代表请求失败，string参数为是一条错误信息；
        [Obsolete(Usdk.InterfaceObsolete + nameof(Usdk.RequestLoginCenter))]
        public static void RequestLoginCenterConfig(string url, string vsn, Action<bool, string> response,
            int retryCount = 0, int timeout = 6)
        {
            Usdk.RequestLoginCenter(response, retryCount, timeout);
        }

        private static UnityWebRequest CreatePost(string url,string postJson)
        {
            var data = Encoding.UTF8.GetBytes(postJson);
            var httpRequest = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST)
            {
                timeout = 10
            };

            httpRequest.SetRequestHeader("Content-Type", "application/json;charset=utf-8");
            httpRequest.uploadHandler = new UploadHandlerRaw(data);
            httpRequest.downloadHandler = new DownloadHandlerBuffer();

            return httpRequest;
        }

        /// <summary>
        /// 新版本获取登录中心配置，将同时返回原有登录中心配置和RequestVsn结果
        /// </summary>
        /// <param name="serverId"></param>
        /// <param name="vsn">用于热更新的vsn信息</param>
        /// <returns></returns>
        public static async UniTask<RspFullCfg> GetFullLoginCenterConfig(int serverId,string vsn)
        {
            string app_name = Usdk.GetUsdkId();
            loginConfigDicTemp.TryGetValue(Usdk.Config.VsnAddr, out var vsnAddr);
            var requestUrl =$"{string.Format(vsnAddr, ULogin.domain)}{FullCfgReqPath}";
            var req = new ReqFullCfg()
            {
                appName = app_name,
                vsn = vsn,
                sid = serverId,
                fullPack = 0,
                appVsn = Usdk.GetApplicationVersion(),
            };
          
            string requestArgsJson = DHUtility.Json.ToJson(req);
            try
            {
                using (var request = CreatePost(requestUrl, requestArgsJson))
                {
                    var result = await request.SendWebRequest();
                    // 底层不再回调，只会上报BI日志，同时兼容老逻辑
                    OnRequestDomainComplete(result);
                    if (IsNetworkError(result))
                    {
                        return new RspFullCfg()
                        {
                            errno = -1,
                            errmsg = result.error,
                        };
                    }
                    
                    return Usdk.RspFullCfg;
                }
            }
            catch (UnityWebRequestException e)
            {
                var errMsg = $"code:{e.ResponseCode},error:{e.Error},message:{e.Message}{Environment.NewLine}{e.StackTrace}";
                DHLog.Error(errMsg);
                ULogClient.ReportError("login_configure_fail", string.Empty,$"request domain error,{errMsg}");
                
                return new RspFullCfg()
                {
                    errno = -1,
                    errmsg = errMsg,
                };
            }
            catch (Exception e)
            {
                var errMsg = e.ToString();
                DHLog.Error(errMsg);
                ULogClient.ReportError("login_configure_fail", string.Empty,$"request domain error,{errMsg}");
                
                return new RspFullCfg()
                {
                    errno = -1,
                    errmsg = errMsg,
                };
            }
        }

        public static async UniTask<RspServers> GetServerList()
        {
            if(Instance.runtimeDhAccount == 0)
            {
                return new RspServers()
                {
                    errmsg = "Need login first",
                    errno = -100,
                };
            }

            var req = new ReqServers()
            {
                appName = Usdk.GetUsdkId(),
                account = Instance.runtimeDhAccount,
                cluster_type = Usdk.RspFullCfg.cluster_type,
            };

            loginConfigDicTemp.TryGetValue(Usdk.Config.VsnAddr, out var vsnAddr);
            var requestUrl = $"{string.Format(vsnAddr, ULogin.domain)}{RoleServerListReqPath}";
            string requestArgsJson = DHUtility.Json.ToJson(req);

            try
            {
                using (var request = CreatePost(requestUrl, requestArgsJson))
                {
                    var result = await request.SendWebRequest();
                    if (IsNetworkError(result))
                    {
                        return new RspServers()
                        {
                            errno = (int)result.responseCode,
                            errmsg = result.error,
                        };
                    }

                    return DHUtility.Json.ToObject<RspServers>(result.downloadHandler.text);
                }
            }
            catch (UnityWebRequestException e)
            {
                var errMsg = $"code:{e.ResponseCode},error:{e.Error},message:{e.Message}{Environment.NewLine}{e.StackTrace}";
                DHLog.Error(errMsg);
                ULogClient.ReportError("server_list_fail", string.Empty,$"request server list error,{errMsg}");
                return new RspServers()
                {
                    errno = -1,
                    errmsg = errMsg,
                };
            }
            catch (Exception e)
            {
                var errMsg = e.ToString();
                DHLog.Error(errMsg);
                
                ULogClient.ReportError("server_list_fail", string.Empty,$"request server list error,{errMsg}");
                return new RspServers()
                {
                    errno = -1,
                    errmsg = errMsg,
                };
            }
        }

        /// <summary>
        /// 获取公告信息
        /// </summary>
        /// <param name="language">BI定义的lanugage code</param>
        /// <param name="md5">历史公告数据MD5信息</param>
        /// <returns></returns>
        public static async UniTask<RspNotice> GetNotice(int language,string md5)
        {
            var req = new ReqNotice()
            {
                appName = Usdk.GetUsdkId(),
                language = language,
                md5 = md5,
                cluster_type = Usdk.RspFullCfg.cluster_type,
            };

            loginConfigDicTemp.TryGetValue(Usdk.Config.VsnAddr, out var vsnAddr);
            var requestUrl = $"{string.Format(vsnAddr, ULogin.domain)}{GetNoticetReqPath}";
            string requestArgsJson = DHUtility.Json.ToJson(req);
            
            try
            {
                using (var request = CreatePost(requestUrl, requestArgsJson))
                {
                    var result = await request.SendWebRequest();
                    if (IsNetworkError(result))
                    {
                        return new RspNotice()
                        {
                            errno = (int)result.responseCode,
                            errmsg = result.error,
                        };
                    }

                    return DHUtility.Json.ToObject<RspNotice>(result.downloadHandler.text);
                }
            }
            catch (UnityWebRequestException e)
            {
                var errMsg = $"code:{e.ResponseCode},error:{e.Error},message:{e.Message}{Environment.NewLine}{e.StackTrace}";
                DHLog.Error(errMsg);
                ULogClient.ReportError("notice_fail", string.Empty,$"request notice error,{errMsg}");
                return new RspNotice()
                {
                    errno = -1,
                    errmsg = errMsg,
                };
            }
            catch (Exception e)
            {
                var errMsg = e.ToString();
                DHLog.Error(errMsg);
                
                ULogClient.ReportError("notice_fail", string.Empty,$"request notice error,{errMsg}");
                return new RspNotice()
                {
                    errno = -1,
                    errmsg = errMsg,
                };
            }
        }
        
        private static bool IsNetworkError(UnityWebRequest request)
        {
#if UNITY_2020_2_OR_NEWER
            return request.result != UnityWebRequest.Result.Success;
#else
            if (request.isHttpError || request.isNetworkError)
            {
                return true;
            }

            return false;
#endif
        }

        /// <summary>
        /// 客户端根据配置拼接登录中心地址
        /// </summary>
        /// <param name="url">登录中心url，根据包名确定</param>
        /// <param name="vsn">当前版本号</param>
        /// <param name="response"></param>
        /// <param name="retryCount">重试次数，默认0次</param>
        /// <param name="timeout">超时时间，默认6s</param>
        /// 请求结果回调函数；
        /// bool值为true代表请求成功，string参数为配置的json字符串，例如：
        ///{
        ///     "cluster_type":0,             //集群类型：0普通 1审核 2测试
        ///     "ugate_addr":"xxxxxx",        //ugate地址
        ///     "vsn_addr":"xx",              //版本检查地址  
        ///     "upay_addr":"xx",             //upay地址
        ///     "uchat_addr":"xx",            //uchat地址
        ///     "community_addr":"xx",        //社区地址
        ///     "aics_ws_addr":"xx"           //客服地址
        ///     "aics_http_addr":"xxx"        //客服http地址
        /// }
        /// 
        /// bool值为false代表请求失败，string参数为是一条错误信息；
        internal static void RequestDomain(string bundleId, string vsn,
            Action<bool, string> response, int retryCount, int timeout)
        {
            string app_name = bundleId;
            loginConfigDicTemp.TryGetValue(Usdk.Config.VsnAddr, out var vsnAddr);
            var requestUrl = string.Format(vsnAddr, ULogin.domain) + DomainRequestPath;

            Dictionary<string, object> requestArgs = new Dictionary<string, object>();
            requestArgs.Add("app_name", app_name);
            requestArgs.Add("vsn", vsn);
            string requestArgsJson = Json.Serialize(requestArgs);

            DHLog.Debug($"RequestLoginCenterConfig requestUrl={requestUrl}, requestArgsJson = {requestArgsJson}");

            loginCenterConfigResponse = response;

#if !UNITY_EDITOR && UNITY_ANDROID
            CombineUrls();
            DHLog.Debug("Android platform ignore get remote config");
#elif !UNITY_EDITOR && UNITY_IOS
            // iOS大版本更新时才拉取服务器配置
            if (vsn == Usdk.GetApplicationVersion())
            {
                Instance.StartCoroutine(Instance.HttpPostWithRetry(requestUrl, requestArgsJson,
                    OnRequestDomainComplete, OnRequestDomainError, retryCount, timeout));
                DHLog.Debug("iOS platform need get remote config");
            }
            else
            {
                CombineUrls();
                DHLog.Debug("iOS platform ignore get remote config");
            }
#else
            Instance.StartCoroutine(Instance.HttpPostWithRetry(requestUrl, requestArgsJson,
                OnRequestDomainComplete, OnRequestDomainError, retryCount, timeout));
#endif
        }


        private static void OnRequestDomainComplete(UnityWebRequest webRequest)
        {
            if (IsNetworkError(webRequest))
            {
                ULogClient.ReportError("login_configure_fail", string.Empty,$"request domain error,{webRequest.error}");
                return;
            }


            string responseJson = webRequest.downloadHandler.text;
            DHLog.Debug($"OnRequestDomainComplete responseJson {responseJson}");
            if (string.IsNullOrEmpty(responseJson))
            {
                ULogClient.ReportError("login_configure_fail",string.Empty,$"domain is empty");
                return;
            }

            var responseDic = DHUtility.Json.ToObject<Dictionary<string, object>>(responseJson);
            responseDic.TryGetValue("cluster_addr", out var domain);
            responseDic.TryGetValue(ClusterTypeKey, out var clusterType);
            string domainString = null;
            var clusterTypeInt = 1;
            if (domain != null)
            {
                domainString = domain.ToString();
            }

            if (clusterType != null)
            {
                clusterTypeInt = int.Parse(clusterType.ToString());
            }

            try
            {
                Usdk.RspFullCfg = DHUtility.Json.ToObject<RspFullCfg>(webRequest.downloadHandler.text);
            }
            catch (Exception e)
            {
               // ignore
            }
            
            CombineUrls(domainString, clusterTypeInt);
        }

        private static void OnRequestDomainError(UnityWebRequest webRequest)
        {
            var errorMsg = "request domain error";
            if (webRequest != null)
            {
                errorMsg = $"request domain error{webRequest.error}";
            }

            ULogClient.ReportError("login_configure_fail",string.Empty,errorMsg);
            CombineUrls();
        }


        public static async UniTask<bool> InitUrlsIfNeeded()
        {
            if (loginConfigDicTemp != null && loginConfigDicTemp.Count != 0)
            {
                return true;
            }

            try
            {
                string fileContent =
                    await DHGameFileUtils.AsyncReadFileContent(Path.Combine(Application.streamingAssetsPath, UrlConfigsFileName));
                var contentDic = DHUtility.Json.ToObject<Dictionary<string, string>>(fileContent);
                loginConfigDicTemp = contentDic;
                contentDic.TryGetValue(UrlDomainKey, out var domain);
                ULogin.domain = domain;
                contentDic.Remove(UrlDomainKey);
            }
            catch (Exception e)
            {
                Debug.LogError("域名配置文件读取出错：请参考文档进行配置：https://dhgames2011.feishu.cn/wiki/wikcnG5cZ9omjDYtc5BxzYEPCLj#SMRVBN，或者找中台");
                return false;
            }

            return true;
        }

        public static void InitEnv()
        {
            if (loginConfigDicTemp == null || loginConfigDicTemp.Count == 0)
            {
                return;
            }

            loginConfigDicTemp.TryGetValue(UrlEnvKey, out var usdkEnv);
            if (string.IsNullOrEmpty(usdkEnv)) return;
            switch (Int16.Parse(usdkEnv))
            {
                case (int) NeoEnvironment.Dev:
                case (int) NeoEnvironment.Vsn:
                    Usdk.UsdkInfo.environment = UsdkEnvironment.Sandbox;
                    break;

                case (int) NeoEnvironment.Release:
                case (int) NeoEnvironment.ReleaseOversea:
                    Usdk.UsdkInfo.environment = UsdkEnvironment.Production;
                    break;
            }
        }

        private static void CombineUrls(string domain = null, int clusterType = 1)
        {
            if (!string.IsNullOrEmpty(domain))
            {
                ULogin.domain = domain;
            }

            var resultDic = new Dictionary<string, object>();
            foreach (var keyValuePair in loginConfigDicTemp)
            {
                resultDic[keyValuePair.Key] = string.Format(keyValuePair.Value, ULogin.domain);
            }
            resultDic[ClusterTypeKey] = clusterType;
            var fullCfg = Usdk.RspFullCfg;
            if (fullCfg != null)
            {
                TryReplaceAddr(resultDic, fullCfg.ugate_addr, nameof(RspFullCfg.ugate_addr));
                TryReplaceAddr(resultDic, fullCfg.upay_addr, nameof(RspFullCfg.upay_addr));
                TryReplaceAddr(resultDic, fullCfg.uchat_addr, nameof(RspFullCfg.uchat_addr));
                TryReplaceAddr(resultDic, fullCfg.community_srv_new_addr, nameof(RspFullCfg.community_srv_new_addr));
                TryReplaceAddr(resultDic, fullCfg.community_web_new_addr, nameof(RspFullCfg.community_web_new_addr));
                TryReplaceAddr(resultDic, fullCfg.aics_ws_addr, nameof(RspFullCfg.aics_ws_addr));
                TryReplaceAddr(resultDic, fullCfg.aics_http_addr, nameof(RspFullCfg.aics_http_addr));
                TryReplaceAddr(resultDic, fullCfg.aics_webview_addr, nameof(RspFullCfg.aics_webview_addr));
                TryReplaceAddr(resultDic, fullCfg.survey_webview_addr, nameof(RspFullCfg.survey_webview_addr));
            }
            

            Instance.baseUrl = resultDic[Usdk.Config.VsnAddr].ToString();

            FinishRequestLoginCenterConfig(true, DHUtility.Json.ToJson(resultDic));
        }

        private static void TryReplaceAddr(Dictionary<string, object> container, string value,string fieldName)
        {
            if (string.IsNullOrEmpty(value))
            {
                return;
            }

            if (container.ContainsKey(fieldName))
            {
                DHLog.Debug($"[ULogin] Replace {fieldName} from {container[fieldName]} to {value}");
                container[fieldName] = value;
            }
            else
            {
                DHLog.Debug($"[ULogin] Add {fieldName} with {value}");
                container.Add(fieldName,value);
            }
        }


        internal static void RequestLoginCenterConfigInternal(string url, string bundleId, string vsn,
            Action<bool, string> response, int retryCount, int timeout)
        {
            if (loginCenterConfigResponse != null)
            {
                response?.Invoke(false, "Request json is null or doing login center request");
                return;
            }

            string requestUrl = url;
            requestUrl = url.EndsWith("/") ? url : $"{url}/";
            requestUrl = $"{requestUrl}cfg";

            string app_name = bundleId;

            Dictionary<string, object> requestArgs = new Dictionary<string, object>();
            requestArgs.Add("app_name", app_name);
            requestArgs.Add("vsn", vsn);
            string requestArgsJson = Json.Serialize(requestArgs);

            DHLog.Debug($"RequestLoginCenterConfig requestUrl={requestUrl}, requestArgsJson = {requestArgsJson}");

            loginCenterConfigResponse = response;
            Instance.StartCoroutine(Instance.HttpPostWithRetry(requestUrl, requestArgsJson,
                OnRequestLoginCenterConfigComplete, OnRequestLoginCenterConfigError, retryCount, timeout));
        }

        private static void OnRequestLoginCenterConfigComplete(UnityWebRequest webRequest)
        {
            if (webRequest.isHttpError)
            {
                FinishRequestLoginCenterConfig(false, webRequest.error);
                return;
            }

            if (webRequest.isNetworkError)
            {
                FinishRequestLoginCenterConfig(false, webRequest.error);
                return;
            }

            string responseJson = webRequest.downloadHandler.text;
            if (string.IsNullOrEmpty(responseJson))
            {
                FinishRequestLoginCenterConfig(false, "Login Center config is empty.");
                return;
            }

            FinishRequestLoginCenterConfig(true, responseJson);
        }

        private static void OnRequestLoginCenterConfigError(UnityWebRequest webRequest)
        {
            if (webRequest == null)
            {
                FinishRequestLoginCenterConfig(false, "Request json is null or doing login center request");
            }
            else
            {
                FinishRequestLoginCenterConfig(false, webRequest.error);
            }
        }

        private static void FinishRequestLoginCenterConfig(bool isSuccess, string data)
        {
            Usdk.Config.OnRequestLoginCenterCompleted(isSuccess, data);
            loginCenterConfigResponse?.Invoke(isSuccess, data);
            loginCenterConfigResponse = null;
        }

        #endregion
    }
}