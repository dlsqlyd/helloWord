using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using DH.Foundations.Event;
using DH.HttpsDns;
using DH.Log;
using DH.NativeCore;
using DH.NativeCore.Platform;
using DH.NativeCore.Windows;
using DH.NetworkProbe;
using DH.QQGames.Manager;
using DH.UNet.Utility;
using DHFramework;
using DHFramework.Json;
using Facebook.MiniJSON;
using UnityEngine;
using UnityEngine.LowLevel;
using Cysharp.Threading.Tasks;
using DH.NativeCore.WebGL;
using UnityEngine.Networking;
using UnityEngine.Scripting;

namespace DH
{
    public enum UsdkEnvironment
    {
        /// <summary>
        ///  测试环境
        /// </summary>
        Sandbox,

        /// <summary>
        /// 生产环境
        /// </summary>
        Production,
    }

    public enum NeoEnvironment
    {
        /// <summary>
        ///  dev 环境
        /// </summary>
        Dev = 0,

        /// <summary>
        /// vsn 环境
        /// </summary>
        Vsn = 1,

        /// <summary>
        /// 外网环境
        /// </summary>
        Release = 2,

        /// <summary>
        /// 外网海外环境
        /// </summary>
        ReleaseOversea = 3
    }

    /// <summary>
    /// USDK参数配置
    /// </summary>
    public sealed class UsdkConfig
    {
        /// <summary>
        /// usdk 环境，由 Neo 打包决定
        /// </summary>
        public UsdkEnvironment environment
        {
            get;
            internal set;
        }


        /// <summary>
        /// 这个字段，是由内部赋值，目前仅用于给到原生层
        /// </summary>
        public string loginCenterUrl
        {
            get;
            internal set;
        }

        /// <summary>
        ///  必传参数
        ///  项目ID
        ///  如：1004 2006
        /// </summary>
        public string gameCode;

        /// <summary>
        ///  必传参数
        ///  项目名称
        ///  如：AD
        /// </summary>
        public string gameName;

        /// <summary>
        ///  必传参数
        ///  项目语言
        /// </summary>
        /// 遵循规则 https://www.yuque.com/books/share/4288a34b-55ff-4560-8c67-0a784896b3cb/mqh3ou
        /// 密码:rdba
        public string language;

        /// <summary>
        ///  必传参数
        ///  游戏发行区域：目前为海外全球和中国大陆
        ///  目前适用于Dns解析配置
        /// </summary>
        public DnsArea area;

        /// <summary>
        /// 可选参数
        /// 若不传该参数Usdk内部会使用Application.versionCode作为vsn使用
        /// </summary>
        public string vsn;

        /// <summary>
        /// 可选参数
        /// 渠道
        /// </summary>
        public string channel = "";

        /// <summary>
        /// USDK内部参数，用于统一BI日志统计
        /// </summary>
        public string sessionId;
    }

    /// <summary>
    /// USDK初始化更新配置
    /// </summary>
    public sealed class UsdkUpdatedConfig
    {
        /// <summary>
        /// 参考文档 密码：rdbaÅ
        /// 该参数只需要初始化传入即可
        /// </summary>
        public string language = "";
    }

    [Preserve]
    public sealed class ApplicationData
    {
        public string identifier;
        public string version;
    }

    [ClassRegist]
    public sealed partial class Usdk
    {
        public static readonly string InitCallback = nameof(InitCallback);

        /// <summary>
        /// 基础模块接入
        /// </summary>
        private const string ReferenceDocUrl = "https://dhgames2011.feishu.cn/wiki/wikcnc9h8dMTSEivmAkbbmgynph";

        /// <summary>
        /// 总目录索引
        /// </summary>
        private const string RefDocContentsUrl =
            "https://dhgames2011.feishu.cn/wiki/wikcnpuQo1AUpyzYiDPK3pUjIvd#lLybsJ";

        private const string LogTag = nameof(Usdk);

        internal const string InterfaceObsolete = "该接口已弃用，将于3.0.0版本移除，请使用DH.Usdk.";
        internal const string InterfaceRemoved = "该接口已弃用，将于3.0.0版本移除，Usdk内部自动调用该接口";

        public const string SocialService = nameof(SocialService);
        public const string RnService = nameof(RnService);
        
        private static readonly string ApplicationDataFileName = nameof(ApplicationData) + ".json";

        internal static UsdkConfig UsdkInfo;
        internal static RoleInfo RoleInfo;

        public static string UsdkInfoJson { get; private set; }

        public static string RoleInfoJson { get; private set; }
        public static string LoginCenterConfig => DHUtility.Json.ToJson(loginCenterConfig);

        private static bool intialized;
        /// <summary>
        /// 缓存登录中心配置
        /// </summary>
        private static RspFullCfg rspFullCfg;
        private static bool sdkEnvInit;

        #region UniTask Init

        //必须最早
        // AfterAssembliesLoaded 表示将会在 BeforeSceneLoad之前调用
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        public static void InitUniTaskLoop()
        {
            var loop = PlayerLoop.GetCurrentPlayerLoop();
            Cysharp.Threading.Tasks.PlayerLoopHelper.Initialize(ref loop);
        }

        #endregion
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void UpdateULogBundleId()
        {
#if (UNITY_WEBGL || WECHAT_MINI)
            UpdateULogBundleIdAsync().Forget();
#else
            ULogClient.UpdateBundleId(GetUsdkId());
#endif
        }

        private static async UniTaskVoid UpdateULogBundleIdAsync()
        {
            await LoadApplicationDataAsync();
            ULogClient.UpdateBundleId(GetUsdkId());
        }

        /// <summary>
        /// 登录中心配置字典
        /// </summary>
        private static Dictionary<string, object> loginCenterConfig = new Dictionary<string, object>();

        private static ApplicationData ApplicationData;


        public static Dictionary<string, object> LoginCenterConfigDic
        {
            get => loginCenterConfig;
            internal set
            {
                //如果之前有数据，则合并两个字典的数据
                if (loginCenterConfig.Count > 0)
                {
                    loginCenterConfig = loginCenterConfig.Concat(value).ToDictionary(kv => kv.Key, kv => kv.Value);
                }
                else
                {
                    loginCenterConfig = value;
                }
            }
        }

        public static RspFullCfg RspFullCfg { get => rspFullCfg; internal set => rspFullCfg = value; }

        private static bool ValidateBuilder(UsdkConfig config, bool validate)
        {
            if (string.IsNullOrEmpty(config.vsn))
            {
                config.vsn = GetApplicationVersion();
                if (validate)
                {
                    Debug.Log("Usdk初始化参数未设置vsn,默认使用Application.version请求vsn数据");
                }
            }

            if (!validate)
            {
                return true;
            }

            if (string.IsNullOrEmpty(config.gameCode))
            {
                throw new GameFrameworkException($"Usdk初始化参数未设置gameCode,无法完成初始化；参考文档:{ReferenceDocUrl}");
            }

            if (string.IsNullOrEmpty(config.gameName))
            {
                throw new GameFrameworkException($"Usdk初始化参数未设置gameName,无法完成初始化；参考文档:{ReferenceDocUrl}");
            }

            if (string.IsNullOrEmpty(config.language))
            {
                throw new GameFrameworkException($"Usdk初始化参数未设置language,无法完成初始化；参考文档:{ReferenceDocUrl}");
            }

            // if (string.IsNullOrEmpty(config.loginCenterUrl))
            // {
            //     throw new GameFrameworkException($"Usdk初始化参数未设置loginCenterUrl,无法完成初始化；参考文档:{ReferenceDocUrl}");
            // }

            return true;
        }

        private static bool ValidateRoleInfo(RoleInfo info, bool validate)
        {
            if (!validate)
            {
                return true;
            }

            if (string.IsNullOrEmpty(info.accountId))
            {
                throw new GameFrameworkException($"Usdk角色信息未设置AccountId,将影响Usdk中其他模块运行；参考文档:{ReferenceDocUrl}");
            }

            if (string.IsNullOrEmpty(info.userId))
            {
                throw new GameFrameworkException($"Usdk角色信息未设置RoleId,将影响Usdk中其他模块运行；参考文档:{ReferenceDocUrl}");
            }

            if (string.IsNullOrEmpty(info.sid))
            {
                throw new GameFrameworkException($"Usdk角色信息未设置ServerId,将影响Usdk中其他模块运行；参考文档:{ReferenceDocUrl}");
            }

            return true;
        }

        private static bool ValidateULogRoleInfo(RoleInfo info, bool validate)
        {
            if (!validate)
            {
                return true;
            }

            if (string.IsNullOrEmpty(info.level))
            {
                throw new GameFrameworkException($"Usdk角色信息未设置level,将影响ULog日志上报");
            }

            if (string.IsNullOrEmpty(info.vip))
            {
                throw new GameFrameworkException($"Usdk角色信息未设置vip,将影响ULog日志上报");
            }

            if (string.IsNullOrEmpty(info.sessionId))
            {
                throw new GameFrameworkException($"Usdk角色信息未设置sessionId,将影响ULog日志上报");
            }

            return true;
        }

        /// <summary>
        /// 确认运行环境所需要组件是否初始化
        /// </summary>
        /// <returns></returns>
        private static void VerifyEnv()
        {
            if (sdkEnvInit)
            {
                return;
            }

            sdkEnvInit = true;
            //挂载Event回调事件
            GameObject eventGameObject = new GameObject();
            eventGameObject.name = nameof(EventServiceCallback);
            eventGameObject.AddComponent<EventServiceCallback>();
            EventRegisterManager.Instance.Initialize();

            // 初始化sdk环境
            var frameworkManager = new GameObject(nameof(GameFramework));
            var framework = frameworkManager.AddComponent<GameFramework>();
            //挂载到父节点上
            eventGameObject.transform.SetParent(frameworkManager.transform);
        }

        /// <summary>
        ///  初始化接口，用于Usdk初始化
        /// </summary>
        /// <param name="config"></param>
        public static async UniTask<bool> Init(UsdkConfig config)
        {
            if (intialized)
            {
                DHLog.Warning("Usdk already initialized");
                return false;
            }

            config.sessionId = ULogClient.Instance.ClientSessionID;
            ULogClient.Instance.InitInfo.GameCd = config.gameCode;
#if UNITY_STANDALONE_WIN
            WindowsChannelManager.Instance.InitChannel(config);
#elif UNITY_WEBGL
            var initChannelResult = await WebGLChannelManager.Instance.InitChannel(config);
            if (!initChannelResult)
            {
                return false;
            }
#endif
            
            EventNativeHelper.nativeHelper?.SetupCommonHandler(ULogin.Instance.CreateClientInfo,ULogin.Instance.CreateGameInfo);
            intialized = true;
            UsdkInfo = config;
            
            var loadAppDataFlag = await LoadApplicationDataAsync();
            if (!loadAppDataFlag)
            {
                DHLog.Error($"LoadApplicationDataAsync fail");
                return false;
            }
            
            var initUrlsFlag = await ULogin.InitUrlsIfNeeded();
            if (!initUrlsFlag)
            {
                DHLog.Error($"InitUrlsIfNeeded fail");
                return false;
            }
            
            ULogin.InitEnv();
            config.loginCenterUrl = ULogin.GetLoginCenterUrl();
            ValidateBuilder(config, config.environment == UsdkEnvironment.Sandbox);

            if (config.environment == UsdkEnvironment.Sandbox)
            {
                DHGameActivityUtil.ShowToast("Usdk使用沙盒环境启动，初始化完成");
                Debug.Log($"Usdk子模块接入文档目录：{RefDocContentsUrl}");
                Debug.Log($"Usdk接入文档：{ReferenceDocUrl}");
            }

            VerifyEnv();

            //初始化原生SDK
            string initJson = DHUtility.Json.ToJson(config);
            DHLog.Debug($"Usdk Init Begin~~~~~~~~~~~~~~~~~~~~~~~~~~ ->{initJson}");
            UsdkInfoJson = initJson;
            EventServiceCall.NativeCallInit(initJson);

            //登录初始化
            ULogin.UloginInit(config);

#if !UNITY_WEBGL && !WECHAT_MINI
            NetworkProbeTask.StartTask();
#endif

#if UNITY_EDITOR || LOCAL_BUILD
            OnNativeInit(DHUtility.Json.ToJson(new ArgsJsonEntity()
                {statusCode = 0, message = "Unity Editor", data = "Editor Mode"}));
#elif UNITY_STANDALONE_WIN
            OnNativeInit(DHUtility.Json.ToJson(new ArgsJsonEntity()
                {statusCode = 0, message = "WindowsPlayer", data = "WindowsPlayer"}));
#elif UNITY_STANDALONE_OSX
            OnNativeInit(DHUtility.Json.ToJson(new ArgsJsonEntity()
                {statusCode = 0, message = "WindowsPlayer", data = "OSXPlayer"}));
#endif

            return true;
        }

        /// <summary>
        ///  更新初始化参数接口
        /// </summary>
        /// <param name="config"></param>
        public static void UpdateInitData(UsdkUpdatedConfig config)
        {
            if (!string.IsNullOrEmpty(config.language))
            {
                UsdkInfo.language = config.language;
            }

            UsdkInfoJson = DHUtility.Json.ToJson(UsdkInfo);
            EventServiceCall.NativeCallUpdateInitData(UsdkInfoJson);
        }

        internal static string GetUsdkId()
        {
            var usdkId = CallFunction(Utility.GetUsdkId, string.Empty);
            if (string.IsNullOrEmpty(usdkId))
            {
                return GetApplicationIdentifier();
            }

            return usdkId;
        }
        
        private static void LoadApplicationData()
        {
            if (ApplicationData == null)
            {
                var path = DHUtility.Path.GetRegularPath(
                    Path.Combine(Application.streamingAssetsPath, ApplicationDataFileName));
                var jsonData = File.ReadAllText(path);
                ApplicationData = DHUtility.Json.ToObject<ApplicationData>(jsonData);
            }
        }

        private static async UniTask<bool> LoadApplicationDataAsync()
        {
            if (ApplicationData == null && string.IsNullOrEmpty(Application.identifier))
            {
                var path = DHUtility.Path.GetRegularPath(
                    Path.Combine(Application.streamingAssetsPath, ApplicationDataFileName));

#if (UNITY_WEBGL || WECHAT_MINI) && !UNITY_EDITOR
                var webRequest = UnityWebRequest.Get(path);
                var op = await webRequest.SendWebRequest();
                var jsonData = op.downloadHandler.text;
#else
                var jsonData = File.ReadAllText(path);            
#endif
                
                if (string.IsNullOrEmpty(jsonData))
                {
                    DHLog.Error($"读取{ApplicationDataFileName}文件失败，请检查此路径：{path}");
                    return false;
                }
                
                ApplicationData = DHUtility.Json.ToObject<ApplicationData>(jsonData);
            }

            return true;
        }

        public static string GetApplicationIdentifier()
        {
            var identifier = Application.identifier;
            if (!string.IsNullOrEmpty(identifier))
            {
                return identifier;
            }
            
            LoadApplicationData();

            return ApplicationData.identifier;
        }

        public static string GetApplicationVersion()
        {
            var version = Application.version;
            if (!string.IsNullOrEmpty(version))
            {
                return version;
            }
            
            LoadApplicationData();

            return ApplicationData.version;
        }

        /// <summary>
        /// 原生初始化回调
        /// </summary>
        /// <param name="jsonArgs">{"ErrorCode":0, "Data":{}}</param>
        [DHServiceCallback(EventCall.NativeInit)]
        private static void OnNativeInit(string jsonArgs)
        {
            DHLog.Debug($"Native init sdk, jsonArgs = {jsonArgs}");

            string initInfo = EventNativeHelper.ParseConfig(jsonArgs, out int errorCode, out string message);

            var config = UsdkInfo;
            var deviceInfo = new DeviceInfo();
            DeviceUtility.SetUlogClientDeviceInfo(ref deviceInfo);
            var ulog = GameFramework.Instance.GetModule<ULogClient>();
            //ULog日志初始化
            ulog.Init(config.gameCode, GetUsdkId(),GetApplicationVersion(), config.channel, config.environment == UsdkEnvironment.Sandbox,
                deviceInfo).Forget();
            DnsManager.Instance.Init(config.area);

            if (errorCode != 0)
            {
                ULogClient.ReportInfo(
                    ULogClient.TagSdk,
                    "OnNativeInit",$"Init is failed->{jsonArgs}");
                DHLog.Error($"Native init sdk failed with message {message}");

                if (config.environment == UsdkEnvironment.Sandbox)
                {
                    Debug.Log($"Current ULog session is {ULogClient.GetClientSessionID()}");
                    DHGameActivityUtil.ShowToast($"Usdk初始化失败,失败日志{jsonArgs}");
                }

                EventDispatcher.TriggerEvent(InitCallback, jsonArgs);
                return;
            }

            //此处查询海外商店信息
            PayService.Instance.QueryProductDetails();

            DHLog.Debug($"Native init sdk success {initInfo}");

            if (config.environment == UsdkEnvironment.Sandbox)
            {
                DHGameActivityUtil.ShowToast($"Usdk初始化成功");
            }

            EventDispatcher.TriggerEvent(InitCallback, jsonArgs);

            ULogClient.ReportInfo(ULogClient.TagSdk, "OnNativeInit", $"Init is success->{jsonArgs}");
        }


        /// <summary>
        /// 角色创建完成，必接
        /// </summary>
        /// <param name="roleInfo"></param>
        public static void RoleCreated(RoleInfo roleInfo)
        {
            ValidateRoleInfo(roleInfo, UsdkInfo.environment == UsdkEnvironment.Sandbox);
            string roleJson = DHUtility.Json.ToJson(roleInfo);
            EventServiceCall.NativeCreateRole(roleJson);

            ULogClient.ReportInfo(LogTag, nameof(RoleCreated),"");
        }

        public static void RoleCreatedForLua(string roleInfoJson)
        {
            if (UsdkInfo.environment == UsdkEnvironment.Sandbox)
            {
                var roleInfo = DHUtility.Json.ToObject<RoleInfo>(roleInfoJson);
                ValidateRoleInfo(roleInfo, UsdkInfo.environment == UsdkEnvironment.Sandbox);
            }

            EventServiceCall.NativeCreateRole(roleInfoJson);

            ULogClient.ReportInfo(LogTag, nameof(RoleCreated),"");
        }

        /// <summary>
        /// 进入游戏，必接
        /// </summary>
        /// <param name="roleInfo"></param>
        public static void RoleEnterGame(RoleInfo roleInfo)
        {
            RoleInfo = roleInfo;
            RoleInfoJson = DHUtility.Json.ToJson(roleInfo);

            //玩家支付信息初始化
            UPay.UPayPlayerInit(roleInfo);

            // ULog 初始化
            ULogClient.Instance.SetUserInfo(new UserInfo()
            {
                account = roleInfo.accountId,
                bundle_id = GetUsdkId(),
                platform = Application.platform.ToString(),
                server_id = roleInfo.sid,
                user_id = roleInfo.userId,
                user_name = roleInfo.userName,
                session_id = roleInfo.sessionId,
                lv = roleInfo.level,
                vip = roleInfo.vip,
            });

            string roleJson = DHUtility.Json.ToJson(roleInfo);
            EventServiceCall.NativeEnterGame(roleJson);
            ULogClient.ReportInfo(LogTag, nameof(RoleEnterGame),"");
        }

        public static void RoleEnterGameForLua(string roleInfoJson)
        {
            RoleInfoJson = roleInfoJson;
            var roleInfo = DHUtility.Json.ToObject<RoleInfo>(roleInfoJson);
            RoleInfo = roleInfo;

            //玩家支付信息初始化
            UPay.UPayPlayerInit(roleInfo);

            // ULog 初始化
            ULogClient.Instance.SetUserInfo(new UserInfo()
            {
                account = roleInfo.accountId,
                bundle_id = GetUsdkId(),
                platform = Application.platform.ToString(),
                server_id = roleInfo.sid,
                user_id = roleInfo.userId,
                user_name = roleInfo.userName,
                lv = roleInfo.level,
                vip = roleInfo.vip,
                session_id = roleInfo.sessionId,
            });

            EventServiceCall.NativeEnterGame(roleInfoJson);
            ULogClient.ReportInfo(LogTag, nameof(RoleEnterGame),"");
        }

        /// <summary>
        /// 角色升级，必接
        /// </summary>
        public static void RoleLevelUp(RoleInfo info)
        {
            ValidateULogRoleInfo(info, UsdkInfo.environment == UsdkEnvironment.Sandbox);
            ULogClient.Instance.UpdateUserInfo(info.level, info.vip, info.sessionId);
            string roleJson = DHUtility.Json.ToJson(info);
            EventServiceCall.NativeLevelUp(roleJson);
        }

        public static void RoleLevelUpForLua(string infoJson)
        {
            var info = DHUtility.Json.ToObject<RoleInfo>(infoJson);
            ValidateULogRoleInfo(info, UsdkInfo.environment == UsdkEnvironment.Sandbox);
            ULogClient.Instance.UpdateUserInfo(info.level, info.vip, info.sessionId);
            EventServiceCall.NativeLevelUp(infoJson);
        }

        /// <summary>
        /// 登录中心请求
        /// </summary>
        /// <param name="response"></param>
        /// <param name="retryCount"></param>
        /// <param name="timeout"></param>
        public static void RequestLoginCenter(Action<bool, string> response, int retryCount = 0, int timeout = 6)
        {
            Config.ValidateLoginCenter();
            var vsn = UsdkInfo.vsn;
            ULogin.RequestDomain(GetUsdkId(), vsn, response, retryCount, timeout);
        }

        /// <summary>
        /// 同时获取登陆中心配置和热更新VSN信息
        /// 参考文档：https://dhgames2011.feishu.cn/docx/LKGMdZrNEo7lffxfrzycgSdvn0c
        /// Response Json格式
        /// 调用方式，Usdk.GetLoginCenterFullConfig(1,OnLoginConfigResponse)
        /// </summary>
        /// <param name="serverId">服务器ID</param>
        /// <param name="response"></param>
        /// <returns></returns> 
        /// 
        public static void GetLoginCenterFullConfigCallback(int serverId, Action<RspFullCfg> response)
        {
            GetLoginCenterFullConfigWrap(serverId,response).Forget();
        }

        private static async UniTaskVoid GetLoginCenterFullConfigWrap(int serverId,Action<RspFullCfg> response)
        {
            var rspFullCfg = await ULogin.GetFullLoginCenterConfig(serverId, UsdkInfo.vsn);
            try
            {
                response?.Invoke(rspFullCfg);
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }

        /// <summary>
        /// 适用于async await模式的异步获取配置接口
        /// </summary>
        /// <param name="serverId"></param>
        /// <returns></returns>
        public static async UniTask<RspFullCfg> GetLoginCenterFullConfig(int serverId)
        {
            return await ULogin.GetFullLoginCenterConfig(serverId, UsdkInfo.vsn);
        }    

        /// <summary>
        /// 用于转换登录中心配置信息，适配原有的热更新逻辑
        /// 若传入空，将直接使用内部缓存的配置信息进行转换
        /// 适用于C#编码项目，使用面向对象的方式获取到配置信息
        /// </summary>
        /// <param name="resultJson"></param>
        /// <returns></returns>
        public static UNetUtility.RspVsn GetVsnConfig(RspFullCfg cfg)
        {
            if(cfg == null)
            {
                cfg = rspFullCfg;
            }

            var rsp = new UNetUtility.RspVsn()
            {
                isSuccess = cfg.errno == 0,
                errorMsg = cfg.errmsg,
                cdnUrl = cfg.cdnUrl?.ToList() ?? new List<string>(),
                vsn = cfg.vsn?.vsn,
                md5 = cfg.vsn?.md5,
                storeUrl = cfg.storeUrl,
                disableApkDownload = cfg.disableApkDownload,
                speedCheckFile = cfg.speedCheckFile,
            };

            return rsp;
        }

        /// <summary>
        /// 获取服务器列表
        /// 调用方式，Usdk.GetServerList(OnRspServers).Forgot()
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public static void GetServerListCallback(Action<RspServers> response)
        {
            GetServerListWrap(response).Forget();
        }

        private static async UniTaskVoid GetServerListWrap(Action<RspServers> response)
        {
            var rspServers = await ULogin.GetServerList();
            try
            {
                response?.Invoke(rspServers);
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }

        /// <summary>
        /// 获取服务器列表
        /// 调用方式，var servers = await Usdk.GetServerList()
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public static async UniTask<RspServers> GetServerList()
        {
            var rspServers = await ULogin.GetServerList();
            return rspServers;
        }

        /// <summary>
        /// 获取服务器列表
        /// 调用方式，Usdk.GetNotice(language,md5, OnRspNotice).Forgot()
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public static void GetNoticeCallback(int language, string md5, Action<RspNotice> response)
        {
            GetNoticeWrap(language, md5, response).Forget();   
        }

        private static async UniTaskVoid GetNoticeWrap(int language, string md5,Action<RspNotice> response)
        {
            var rspNotice = await ULogin.GetNotice(language,md5);
            try
            {
                response?.Invoke(rspNotice);
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }

        /// <summary>
        /// 获取服务器列表
        /// 调用方式，var rspNotice = await Usdk.GetNotice(language,md5)
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        public static async UniTask<RspNotice> GetNotice(int language, string md5)
        {
            var rspNotice = await ULogin.GetNotice(language,md5);
            return rspNotice;
        }

        /// <summary>
        /// 请求Vsn
        /// </summary>
        /// <param name="serverId"></param>
        /// <param name="rspVsnCallback"></param>
        /// <param name="retryCount"></param>
        /// <param name="timeout"></param>
        public static void RequestVsnForLua(int serverId, Action<string> rspVsnCallback,
            int retryCount = 0, float timeout = 6)
        {
            try
            {
                var reqVsn = new UNetUtility.ReqVsn()
                {
                    sid = serverId,
                    appName = GetUsdkId(),
                    vsn = UsdkInfo.vsn,
                };
                var url = loginCenterConfig.ReadValue<string>(Config.UgateAddr);

#if UNITY_WEBGL || WECHAT_MINI
                string host = url;
                int port = 0;
#else
                if (string.IsNullOrEmpty(url))
                {
                    var rsp = new UNetUtility.RspVsn()
                    {
                        isSuccess = false, errorMsg = $"request login center config first,no valid ugate address {url}"
                    };

                    rspVsnCallback?.Invoke(DHUtility.Json.ToJson(rsp));
                    return;
                }
                var ipAddress = url.Split(':');
                if (ipAddress.Length != 2)
                {
                    var rsp = new UNetUtility.RspVsn()
                        {isSuccess = false, errorMsg = $"Not a valid ugate address {url},contact with bpc server"};
                    rspVsnCallback?.Invoke(DHUtility.Json.ToJson(rsp));
                    return;
                }

                string host = ipAddress[0];
                int port = int.Parse(ipAddress[1]);
#endif

                
                UNetUtility.RequestVsnInternal(host, port, reqVsn, (res) =>
                {
                    Config.OnRequestVsnCompleted(res);
                    rspVsnCallback?.Invoke(DHUtility.Json.ToJson(res));
                }, retryCount, timeout);
            }
            catch (Exception e)
            {
                ULogClient.ReportError( "update_configure_fail",string.Empty, e.ToString());
                var rsp = new UNetUtility.RspVsn() {isSuccess = false, errorMsg = e.Message};
                rspVsnCallback?.Invoke(DHUtility.Json.ToJson(rsp));
            }
        }

        /// <summary>
        /// 请求Vsn
        /// </summary>
        /// <param name="serverId"></param>
        /// <param name="rspVsnCallback"></param>
        /// <param name="retryCount"></param>
        /// <param name="timeout"></param>
        public static void RequestVsn(int serverId, Action<UNetUtility.RspVsn> rspVsnCallback,
            int retryCount = 0, float timeout = 6)
        {
            try
            {
                var reqVsn = new UNetUtility.ReqVsn()
                {
                    sid = serverId,
                    appName = GetUsdkId(),
                    vsn = UsdkInfo.vsn,
                };
                
                var url = loginCenterConfig.ReadValue<string>(Config.UgateAddr);
#if UNITY_WEBGL || WECHAT_MINI
                string host = url;
                int port = 0;
#else
                if (string.IsNullOrEmpty(url))
                {
                    rspVsnCallback?.Invoke(new UNetUtility.RspVsn()
                    {
                        isSuccess = false, errorMsg = $"request login center config first,no valid ugate address {url}"
                    });
                    return;
                }

                var ipAddress = url.Split(':');
                if (ipAddress.Length != 2)
                {
                    rspVsnCallback?.Invoke(new UNetUtility.RspVsn()
                        {isSuccess = false, errorMsg = $"Not a valid ugate address {url},contact with bpc server"});
                    return;
                }
                string host = ipAddress[0];
                int port = int.Parse(ipAddress[1]);
#endif

                
                UNetUtility.RequestVsnInternal(host, port, reqVsn, (res) =>
                {
                    Config.OnRequestVsnCompleted(res);
                    rspVsnCallback?.Invoke(res);
                }, retryCount, timeout);
            }
            catch (Exception e)
            {
                ULogClient.ReportError( "update_configure_fail",string.Empty, e.ToString());
                rspVsnCallback?.Invoke(new UNetUtility.RspVsn() {isSuccess = false, errorMsg = e.Message});
            }
        }

        /// <summary>
        /// 使用服务
        /// </summary>
        /// <param name="action">服务名称</param>
        /// <param name="args">服务参数Json格式，根据各个服务文档定义</param>
        public static void CallService(string action, string args)
        {
            VerifyEnv();

            //调用,如果没有注册到原生层的调用事件
            if (EventServiceCall.ContainsService(action))
            {
                EventServiceCall.CallService(action, args);
            }
            else
            {
                //则直接调用原生层引导函数
                EventServiceCall.NativeCallFuncWithCallback(action, args);
                Debug.Log($"CallService with NativeCallFuncWithCallback args eventName is->{action},arg is->{args}");
            }
        }

        /// <summary>
        /// 使用Usdk辅助函数
        /// 用于获取原生层提供的辅助功能，比如获取usdkId、toutiaoId等功能
        /// </summary>
        /// <param name="action">服务名称</param>
        /// <param name="args">服务参数Json格式，根据各个服务文档定义</param>
        public static string CallFunction(string action, string args)
        {
            VerifyEnv();

#if UNITY_STANDALONE_WIN
            if(action == Utility.GetUsdkId)
            {
                return GetApplicationIdentifier();
            }
#endif

            if (action == Utility.AppVersion)
            {
                return GetApplicationVersion();
            }
            
            return EventServiceCall.NativeCallWithReturn(action, args);
        }

        /// <summary>
        /// 订阅事件
        /// </summary>
        /// <param name="messageName">事件名称</param>
        /// <param name="observer">监听事件回调</param>
        public static void Subscribe(string messageName, Action<string> observer)
        {
            VerifyEnv();
            EventServiceCall.RegisterEvent(messageName, observer);
        }


        /// <summary>
        /// 取消订阅事件
        /// </summary>
        /// <param name="messageName">事件名称</param>
        /// <param name="observer">监听事件回调</param>
        public static void Unsubscribe(string messageName, Action<string> observer)
        {
            EventServiceCall.UnRegisterEvent(messageName, observer);
        }

        /// <summary>
        ///  Usdk释放接口，调用该函数后，Usdk功能将无法正常使用，请在退出程序时调用
        /// </summary>
        public static void Release()
        {
            EventRegisterManager.Instance.Dispose();
        }

        /// <summary>
        /// 获取AccountId
        /// </summary>
        /// <returns></returns>
        public static string GetAccountID()
        {
            string accountId = DHUnityUtil.PlayerPrefs.GetString("AccountID");
            return string.IsNullOrEmpty(accountId) ? "" : accountId;
        }

        /// <summary>
        ///  针对Demo项目提供的跳过Usdk初始化，直接设置部分信息的API
        ///  项目组无法使用该API
        /// </summary>
        /// <param name="json"></param>
        public static void UpdateUsdkInfo(string json)
        {
            UsdkInfo = DHUtility.Json.ToObject<UsdkConfig>(json);
        }
    }
}