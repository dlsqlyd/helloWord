using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;
using DHFramework;
using JetBrains.Annotations;
using DH.LitJson;
using UnityEngine;
using UnityEngine.Assertions;
using Object = System.Object;
using Random = UnityEngine.Random;
using PlayerPrefs = DHUnityUtil.PlayerPrefs;
using Cysharp.Threading.Tasks;
using UnityEngine.Scripting;

namespace DH.Log
{
    /// <summary>
    /// 日志上传策略
    /// </summary>
    public enum LogSendStrategy : int
    {
        //初始化设备信息
        DeviceInit,

        //直接上传
        Send,

        //缓存定时批量上传
        CacheSend,

        //缓存定时批量上传，但是特殊情况下，可以丢失部分消息
        Flexible,

        //
        Max,
    }


    /// <summary>
    /// DHLog释放资源管理类
    /// </summary>
    public sealed partial class ULogClient : Singleton<ULogClient>, IGameFrameworkComponent
    {
        #region ConstProperty

        //---------------------------------策略配置属性，后续会转为配置读取---------------------------------

        //公网测试接口
        private const string PublicTestSendLogAddress = "https://ulog-test.dhgames.cn:8181/external/push_log_add_ip";

        //获取IP地址测试接口
        private const string PublicTestIPAddress = "https://ulog-test.dhgames.cn:8181/external/get_cli_ip";

        //公网正式接口
        private const string PublicSendLogAddress = "https://ulog.dhgames.com:8180/external/push_log_add_ip";

        //获取IP地址正式接口
        private const string PublicIPAddress = "https://ulog.dhgames.com:8180/external/get_cli_ip";

        private const int MaxSendRetryCount = 5;

        private const float SaveStatiticDataRate = 10; //seconds

        private const string IpAddressRequest = nameof(IpAddressRequest);

        private const string CachedUserInfoKey = "ULogClient_UserInfoKey";
        private const string CachedExtendInfoKey = "ULogClient_ExtendInfoKey";

        //---------------------------------策略配置属性，后续会转为配置读取---------------------------------

        //---------------------------------日志Tag相关设置-----------------------------------------------
        //{0}Tag {1}FuncName {2}Info
        public const string ULogClientModelTag = "[{0}:{1}]";

        public const string TagPay = "Pay";
        public const string TagLogin = "Login";
        public const string TagUNet = "UNet";
        public const string TagDNS = "DNS";
        public const string TagSdk = "sdk_log";
        public const string DeviceInfoBiID = "2100210045";
        public const string UsdkInternalBiID = "3300110002";
        public const string ULogStatisticBiID = "3300110003";
        public const string ULogErrorBiId = "3300110001";

        //---------------------------------日志Tag相关设置-----------------------------------------------

        #endregion

        internal static Action<DeviceInfo> DeviceInfoImpl;

        internal InitInfo InitInfo;

        private Strategy SendStrategy;
        private Strategy CacheSendStrategy;
        private Strategy FlexibleStrategy;
        private Strategy DeviceStrategy;

        private bool initialized;
        private string clientSessionID;

        private string userInfoStr = String.Empty;
        private string clientSessionIdStr = String.Empty;


        public string ClientSessionID
        {
            get
            {
                if (string.IsNullOrEmpty(clientSessionID))
                {
                    clientSessionID = CreateUUID();
                }

                return clientSessionID;
            }
            private set => clientSessionID = value;
        }

        private StringBuilder StringBuilderObj;
        private StatisticData statisticData;
        private int dataIdIndex;

        internal bool GuiLabelActive;
        private string BundleId;
        private string Platform;
        private string VersionCode;
        private MonoBehaviour owner;
        private string initTime;


        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        [Preserve]
        private static void CreateULogClient()
        {
            DHLog.Debug("This is before target func");
            var instance = Instance;
            if (string.IsNullOrEmpty(instance.clientSessionID))
            {
                instance.clientSessionID = instance.CreateUUID();
                // protect client_session_id get method optimized by AOT
                var entity = new TableEntity();
                entity.client_session_id = instance.clientSessionID;
                UnityEngine.Debug.Log($"Current session id for log {entity.client_session_id}");
                // pre-load sql entity properties
                DatabaseManager.GetEntityProperties(typeof(TableEntity));

                // 防止代码裁剪
                var item = new ExtraEventValue<Dictionary<string, object>>()
                {
                    device_info = new ExtraDeviceInfo(),
                    event_info = new Dictionary<string, object>(),
                    user_info = new UserInfo(),
                };

                // 防止代码裁剪
                var eventValue = new LogEntity.EventValueInternal<Dictionary<string, object>>()
                {
                    event_info = new Dictionary<string, object>()
                };
            }
        }


        public void Setup(MonoBehaviour owner)
        {
            this.owner = owner;
        }

        internal static void UpdateBundleId(string bundleId)
        {
            Instance.InitInfo.UserInfo.bundle_id = bundleId;
            Instance.BundleId = bundleId;
        }

        //单例初始化函数s
        protected override void Initialization()
        {
            Debug(nameof(Initialization));
            statisticData = StatisticData.LoadStatisticDta();

            //
            SendStrategy = new Strategy();
            CacheSendStrategy = new Strategy();
            FlexibleStrategy = new Strategy();
            DeviceStrategy = new Strategy();
            StringBuilderObj = new StringBuilder();
            InitInfo = new InitInfo() {GameCd = "2006"};

            //缓存UserInfo
            userInfoStr = DHUtility.Json.ToJson(InitInfo.UserInfo);
            var userJsonInfo = DHUnityUtil.PlayerPrefs.GetString(CachedUserInfoKey,"");
            var extendJsonInfo = DHUnityUtil.PlayerPrefs.GetString(CachedExtendInfoKey,"");
            InitInfo.DeviceInfo.extend = extendJsonInfo;
            try
            {
                var cacheInfo = string.IsNullOrEmpty(userJsonInfo) ? null : DHUtility.Json.ToObject<UserInfo>(userJsonInfo);
                if (cacheInfo != null)
                {
                    InitInfo.UserInfo.account =  cacheInfo.account;
                    InitInfo.UserInfo.user_id = cacheInfo.user_id;
                    InitInfo.UserInfo.vip = cacheInfo.vip;
                    InitInfo.UserInfo.lv = cacheInfo.lv;
                }
                
                var cacheExtendInfo = string.IsNullOrEmpty(extendJsonInfo) ? null : DHUtility.Json.ToObjectBeta<Dictionary<string,object>>(extendJsonInfo);
                if (cacheExtendInfo != null)
                {
                    UpdateExtendInfo(cacheExtendInfo,true);
                }
            }
            catch (Exception e)
            {
                // ignore exception
            }
            
            clientSessionIdStr = $"{{\"client_session_id\":\"{ClientSessionID}\"}}";
            InitInfo.SessionDeviceInfo.hotupdate_version = Application.version;
            InitInfo.ExtraDeviceInfo.hotupdate_version = Application.version;
            InitInfo.UserInfo.session_id = clientSessionID;

            BundleId = Application.identifier;
#if UNITY_ANDROID
            Platform = "Android";
#elif UNITY_IOS
            Platform = "IOS";
#elif UNITY_STANDALONE_WIN
            Platform = "PC";
#else
            Platform = Application.platform.ToString();
#endif
            VersionCode = Application.version;

            //UserInfo
            InitInfo.UserInfo.bundle_id = BundleId;
            InitInfo.UserInfo.platform = Platform;
            InitInfo.DeviceInfo.platform = Platform;
            InitInfo.SimpleUserInfo = new SimpleUserInfo()
            {
                session_id = ClientSessionID,
                bundle_id = BundleId,
            };

            SendStrategy.TableName = "Send";
            SendStrategy.MaxDbDataCount = 400;
            SendStrategy.Url = PublicTestSendLogAddress;

            CacheSendStrategy.TableName = "CacheSend";
            CacheSendStrategy.MaxDbDataCount = 200;
            CacheSendStrategy.Url =
                PublicTestSendLogAddress;

            FlexibleStrategy.TableName = "Flexible";
            FlexibleStrategy.MaxDbDataCount = 200;
            FlexibleStrategy.Url =
                PublicTestSendLogAddress;

            DeviceStrategy.TableName = "DeviceInit";
            DeviceStrategy.MaxDbDataCount = 200;
            DeviceStrategy.Url =
                PublicTestSendLogAddress;

            //ReportULogClientStatus();
            Application.logMessageReceivedThreaded += OnLogMessageReceived;

#if !UNITY_WEBGL
            LogConfigContainer.Add((int) LogSendStrategy.DeviceInit, DeviceStrategy);
            LogConfigContainer.Add((int) LogSendStrategy.Send, SendStrategy);
            LogConfigContainer.Add((int) LogSendStrategy.CacheSend, CacheSendStrategy);
            LogConfigContainer.Add((int) LogSendStrategy.Flexible, FlexibleStrategy);

            DatabaseManager.Instance.Initialize();
            unityThreadId = Thread.CurrentThread.ManagedThreadId;
            U3DDHCoreThread.Instance.RegisterService(nameof(ULogClient), this);
#else
            url = PublicTestSendLogAddress;
#endif
        }

        private string LocalCrashLog(BiEventInfo eventValue)
        {
            BIDataEntity biDataEntity = new BIDataEntity();
            biDataEntity.event_code = "2100310004";
            biDataEntity.event_type = "fatal";
            biDataEntity.event_name = "user_define_fatal";
            //如果初始化没赋值到game_cd则用我们定死的game_cd
            biDataEntity.game_cd = InitInfo.GameCd;
            biDataEntity.create_ts = DatabaseManager.GetGameTime(DatabaseManager.TicksType.NS).ToString();

            var eventInfo = CreateEventValue(eventValue);
            biDataEntity.event_value = DHUtility.Json.ToJson(eventInfo);
            return DHUtility.Json.ToJson(biDataEntity);
        }

        protected override void Release()
        {
            Application.logMessageReceivedThreaded -= OnLogMessageReceived;
#if !UNITY_WEBGL
            U3DDHCoreThread.Instance.UnregisterService(nameof(ULogClient));
            U3DDHCoreThread.Instance.Shutdown();
            DatabaseManager.Instance.Release();
#endif
        }

        /// <summary>
        /// 第一次调用的，添加初始化参数；必须最先调用
        /// </summary>
        /// <param name="gameCd">游戏Code</param>
        /// <param name="bundleID">绑定ID</param>
        /// <param name="channel"></param>
        /// <param name="sandbox"></param>
        /// <param name="deviceInfo"></param>
        internal void Init(string gameCd, string bundleID, string channel, bool sandbox,
            DeviceInfo deviceInfo)
        {
            Init(gameCd,bundleID,Application.version,channel,sandbox,deviceInfo).Forget();
        }

        /// <summary>
        /// 第一次调用的，添加初始化参数；必须最先调用
        /// </summary>
        /// <param name="gameCd">游戏Code</param>
        /// <param name="bundleID">绑定ID</param>
        /// <param name="version"></param>
        /// <param name="channel"></param>
        /// <param name="sandbox"></param>
        /// <param name="deviceInfo"></param>
        internal async UniTask Init(string gameCd, string bundleID,string version, string channel, bool sandbox,
           DeviceInfo deviceInfo)
        {
            if (deviceInfo == null) throw new ArgumentNullException(nameof(deviceInfo));
            if (initialized)
            {
                return;
            }

            if (!sandbox)
            {
#if !UNITY_WEBGL
                foreach (var item in LogConfigContainer)
                {
                    item.Value.Url = PublicSendLogAddress;
                }
#else
                url = PublicSendLogAddress;
#endif
            }

            try
            {
                // setup android ulog
                ULogClientAndroidImpl.SetupAndroidLogImpl();
                // setup iOS ulog
#if UNITY_IOS && !UNITY_EDITOR
                ULogClientIosImpl.SetupIosLogImpl();
#endif
            }
            catch (Exception e)
            {
                Error(e.Message);
            }


            FillDeviceInfo(deviceInfo);
            
            
            //初始化创建ClientSessionID
            //clientSessionID = CreateUUID();
            VersionCode = version;
            InitInfo.GameCd = gameCd;
            InitInfo.BundleID = bundleID;
            InitInfo.Channel = channel;
            InitInfo.ExtraDeviceInfo.Init(deviceInfo);
            InitInfo.UserInfo.session_id = clientSessionID;

            var oldDeviceInfo = InitInfo.DeviceInfo;
            InitInfo.DeviceInfo = deviceInfo;
            InitInfo.DeviceInfo.ip = "";
            InitInfo.DeviceInfo.extend = oldDeviceInfo.extend;
            InitInfo.DeviceInfo.platform = oldDeviceInfo.platform;
            InitInfo.SimpleUserInfo.bundle_id = bundleID;
            InitInfo.UserInfo.bundle_id = bundleID;

            SendStatistic(statisticData, LogSendStrategy.Flexible);
            statisticData.Reset();

            // start request ip address
            SendDeviceInfoEntity();

            //存储给项目组用
            DHUnityUtil.PlayerPrefs.SetString("ClientSessionID", ClientSessionID);

            await RequestFilterConfig(sandbox);
            initialized = true;
            Debug(
                $"SendQueryCount->{SendStrategy.DBDataCount},CacheSendQueryCount->{CacheSendStrategy.DBDataCount},FlexibleQueryCount->{FlexibleStrategy.DBDataCount}");
        }

        private void FillDeviceInfo(DeviceInfo deviceInfo)
        {

#if ENABLE_GPU_INFO
            deviceInfo.RAM = $"{SystemInfo.systemMemorySize}MB";
            deviceInfo.CPU = SystemInfo.processorType;
            deviceInfo.gpuram_size = $"{SystemInfo.graphicsMemorySize}MB";
            deviceInfo.gpudevice_name = SystemInfo.graphicsDeviceName;
            deviceInfo.gpushader_level = SystemInfo.graphicsShaderLevel.ToString();

#if UNITY_2019_4_OR_NEWER
            deviceInfo.pixel_info.astc_4x4 =
                SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_4x4) ? 1 : 0;
            deviceInfo.pixel_info.astc_5x5 =
                SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_5x5) ? 1 : 0;
            deviceInfo.pixel_info.astc_6x6 =
                SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_6x6) ? 1 : 0;
            deviceInfo.pixel_info.astc_8x8 =
                SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_8x8) ? 1 : 0;
            deviceInfo.pixel_info.astc_10x10 =
                SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_10x10) ? 1 : 0;
            deviceInfo.pixel_info.astc_12x12 =
                SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_12x12) ? 1 : 0;
#else
            deviceInfo.pixel_info.astc_4x4 =
                SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_RGB_4x4) ? 1 : 0;
            deviceInfo.pixel_info.astc_5x5 =
                SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_RGB_5x5) ? 1 : 0;
            deviceInfo.pixel_info.astc_6x6 =
                SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_RGB_6x6) ? 1 : 0;
            deviceInfo.pixel_info.astc_8x8 =
                SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_RGB_8x8) ? 1 : 0;
            deviceInfo.pixel_info.astc_10x10 =
                SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_RGB_10x10) ? 1 : 0;
            deviceInfo.pixel_info.astc_12x12 =
                SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_RGB_12x12) ? 1 : 0;
#endif
#endif
        }

        /// <summary>
        /// 多线程日志回调
        /// </summary>
        /// <param name="condition">主动打印日志</param>
        /// <param name="stackTrace">堆栈信息</param>
        /// <param name="type">日志类型</param>
        private void OnLogMessageReceived(string condition, string stackTrace, LogType type)
        {
            switch (type)
            {
                case LogType.Assert:
                case LogType.Exception:
                    var biErrorLogJson = GetBiErrorLog(condition, stackTrace, type);
                    ReportFatal("CSharpCrash",string.Empty,DHUtility.Json.ToJson(biErrorLogJson));
                    break;
                case LogType.Log:
                    break;
                case LogType.Warning:
                    break;
                case LogType.Error:
                    break;
            }
        }

        private BiEventInfo GetBiErrorLog(string condition, string stackTrace, LogType type)
        {
            // 填充BI event_info字段
            BiEventInfo biErrorLog = new BiEventInfo();
            biErrorLog.Condition = condition;
            biErrorLog.Type = type;
            biErrorLog.StackTrace = stackTrace;
            return biErrorLog;
        }

        private sealed class BiErrorLog
        {
            public UserInfo user_info;
            public BiEventInfo event_info;
        }

        private sealed class BiEventInfo
        {
            public string Condition;
            public string StackTrace;
            public LogType Type;
        }

        private Dictionary<string, object> extendDataMap = new Dictionary<string, object>();

        public string GetExtendDataJson()
        {
            return InitInfo.DeviceInfo.extend;
        }

        /// <summary>
        /// 专用于Lua传入自定义字段
        /// </summary>
        /// <param name="extendDataJson"></param>
        public void UpdateExtendJson(string extendDataJson)
        {
            var data = DHUtility.Json.ToObjectBeta<Dictionary<string, object>>(extendDataJson);
            UpdateExtendInfo(data);
        }
        
        /// <summary>
        /// 供中台SDK调用，用于填充特殊额外字段
        /// 可以在Usdk初始化之前调用
        /// </summary>
        /// <param name="extendData">拓展数据，若已经拥有则更新</param>
        public void UpdateExtendInfo(Dictionary<string,object> extendData,bool ignoreSave = false)
        {
            foreach (var item in extendData)
            {
                if (extendDataMap.ContainsKey(item.Key))
                {
                    extendDataMap[item.Key] = item.Value;
                }
                else
                {
                    extendDataMap.Add(item.Key,item.Value);
                }
            }

            if (!ignoreSave)
            {
                InitInfo.DeviceInfo.extend = DHUtility.Json.ToJson(extendDataMap);
                DHUnityUtil.PlayerPrefs.SetString(CachedExtendInfoKey,InitInfo.DeviceInfo.extend);
                DHUnityUtil.PlayerPrefs.Save();
            }
        }
        
        /// <summary>
        /// 填充用户信息
        /// </summary>
        /// <param name="userInfo"></param>
        public void SetUserInfo(UserInfo userInfo)
        {
            InitInfo.UserInfo = userInfo;
            InitInfo.UserInfo.session_id = ClientSessionID;
            userInfoStr = DHUtility.Json.ToJson(InitInfo.UserInfo);
            DHUnityUtil.PlayerPrefs.SetString(CachedUserInfoKey,userInfoStr);
            DHUnityUtil.PlayerPrefs.Save();
        }

        /// <summary>
        /// 更新用户信息
        /// </summary>
        /// <param name="lv"></param>
        /// <param name="vip"></param>
        internal void UpdateUserInfo(string lv, string vip, string sessionId)
        {
            InitInfo.UserInfo.lv = lv;
            InitInfo.UserInfo.vip = vip;
            InitInfo.UserInfo.session_id = ClientSessionID;

            userInfoStr = DHUtility.Json.ToJson(InitInfo.UserInfo);
            DHUnityUtil.PlayerPrefs.SetString(CachedUserInfoKey,userInfoStr);
            DHUnityUtil.PlayerPrefs.Save();
        }

        /// <summary>
        /// 创建UUID
        /// </summary>
        internal string CreateUUID()
        {
            try
            {
                string shumei = DHUnityUtil.PlayerPrefs.GetString("ShuMeiID", "");
                string guid = string.IsNullOrEmpty(shumei) ? Guid.NewGuid().ToString() : shumei;
                string time = DatabaseManager.GetGameTime(DatabaseManager.TicksType.MS).ToString();
                int num = Random.Range(0, Int32.MaxValue);
                string hashStr = $"{guid}{time}{num}";
                string hashCode = DHUtility.MD5Hash(hashStr);
                DHLog.Debug($"hashStr is->{hashStr},hashCode is->{hashCode}");
                // create init time when uLog first use
                initTime = DatabaseManager.GetGameTime(DatabaseManager.TicksType.NS).ToString();
                return hashCode;
            }
            catch (Exception ex)
            {
                Error($"CreateUUID ex->{ex}");
                throw ex;
            }
        }

#region ULogClientLogic

#if !UNITY_WEBGL
        /// <summary>
        /// 事件信息
        /// </summary>
        private void EventInfo(string json, LogSendStrategy type = LogSendStrategy.Flexible)
        {
            var strategy = GetStrategy((int) type);
            if (strategy.PendingLogQueue.Count >= strategy.MaxDbDataCount)
            {
                return;
            }

            strategy.PendingLogQueue.Enqueue(json);
            U3DDHCoreThread.Instance.eventSignal.Set();
        }
#else
        /// <summary>
        /// 事件信息
        /// </summary>
        private void EventInfo(string json, LogSendStrategy type = LogSendStrategy.Flexible)
        {
            if (!initialized)
            {
                return;
            }

            if(sendQueue.Count > 20)
            {
                return;
            }

            var entity = CreateEntity(json, type);
            
            sendQueue.Enqueue(DHUtility.Json.ToJson(entity));
        }
#endif

#if !UNITY_WEBGL
        /// <summary>
        /// 获取表数据条数
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        internal int GetTableCount(string tableName)
        {
            int count = 0;
            string sql = $"SELECT COUNT(*) FROM {tableName}";
            count = DatabaseManager.Instance.ExecuteCount(sql);
            return count;
        }

        /// <summary>
        /// 初始化DeviceInfo和UserInfo发送到BI
        /// 每次初始化调用一次
        /// </summary>
        internal void SendDeviceInfoEntity()
        {
            Dictionary<string, object> dicValue = new Dictionary<string, object>();
            TableEntity entity = new TableEntity();

            dicValue["device_info"] = InitInfo.DeviceInfo;
            dicValue["user_info"] = InitInfo.SimpleUserInfo;
            string dicJson = JsonMapper.ToJson(dicValue);
            entity.Category = (int) LogSendStrategy.DeviceInit;
            entity.event_code = DeviceInfoBiID;
            entity.event_type = "event";
            entity.event_name = "sdk_init";
            entity.game_cd = InitInfo.GameCd;
            entity.create_ts = initTime;
            entity.event_value = dicJson;
            // send to cache queue
            DeviceStrategy.PendingLogQueue.Enqueue(JsonMapper.ToJson(entity));

            // notify thread execute the task
            U3DDHCoreThread.Instance.eventSignal.Set();
        }
#else
        /// <summary>
        /// 初始化DeviceInfo和UserInfo发送到BI
        /// 每次初始化调用一次
        /// </summary>
        internal void SendDeviceInfoEntity()
        {
            Dictionary<string, object> dicValue = new Dictionary<string, object>();
            BIDataEntity entity = new BIDataEntity();

            dicValue["device_info"] = InitInfo.DeviceInfo;
            dicValue["user_info"] = InitInfo.SimpleUserInfo;
            string dicJson = JsonMapper.ToJson(dicValue);
            entity.event_code = DeviceInfoBiID;
            entity.event_type = "event";
            entity.event_name = "sdk_init";
            entity.game_cd = InitInfo.GameCd;
            entity.create_ts = initTime;
            entity.event_value = dicJson;

            sendQueue.Enqueue(DHUtility.Json.ToJson(entity));
        }
#endif

        /// <summary>
        /// 发送sdk统计 日志到bi
        /// </summary>
        /// <param name="eventValue"></param>
        /// <param name="type"></param>
        private void SendStatistic(StatisticData eventValue, LogSendStrategy type)
        {
            ReportInfo("sdk_info",string.Empty,DHUtility.Json.ToJson(eventValue));
        }

#endregion

#region Utility
        private TableEntity CreateEntity(string json, LogSendStrategy category)
        {
            try
            {
                TableEntity entity = DHUtility.Json.ToObject<TableEntity>(json);
                entity.ID = (long) DatabaseManager.GetGameTime(DatabaseManager.TicksType.NS);
                entity.Category = (int) category;
                entity.client_session_id = "";

                // 上传设备信息的日志、Usdk内部日志会自动填充device_info和user_info
                if (entity.event_code == DeviceInfoBiID
                    || entity.event_code == UsdkInternalBiID
                    || entity.event_code == ULogStatisticBiID
                    || entity.event_code == IpAddressRequest)
                {
                    return entity;
                }

                // 针对error和fatal日志使用特殊的deviceInfo进行封装
                if (entity.event_code == ErrorLogCode || entity.event_code == FatalLogCode)
                {
                    var extraEventValue =
                        DHUtility.Json.ToObjectBeta<ExtraEventValue<Dictionary<string, object>>>(entity.event_value);
                    extraEventValue.device_info = InitInfo.ExtraDeviceInfo;
                    extraEventValue.user_info = InitInfo.UserInfo;
                    entity.event_value = DHUtility.Json.ToJson(extraEventValue);
                    return entity;
                }

                var enventValue =
                    DHUtility.Json.ToObjectBeta<EventValue<Dictionary<string, object>>>(entity.event_value);
                enventValue.device_info = InitInfo.SessionDeviceInfo;
                enventValue.user_info = InitInfo.UserInfo;
                entity.event_value = DHUtility.Json.ToJson(enventValue);

                return entity;
            }
            catch (Exception ex)
            {
                Debug(json);
                Error(ex.ToString());
                Interlocked.Increment(ref statisticData.sendInfo.dropData);
                return null;
            }
        }

        private EventValue<T> CreateEventValue<T>(T eventInfo)
        {
            return new EventValue<T>()
                {event_info = eventInfo, device_info = InitInfo.SessionDeviceInfo, user_info = InitInfo.UserInfo};
        }

        private TableEntity CreateRquestIpAddrEntity()
        {
            var entity = new TableEntity()
            {
                Category = (int) LogSendStrategy.DeviceInit,
                CurrentRetryCount = 1,
                event_code = IpAddressRequest,
            };

            return entity;
        }

        [Conditional("ULOG_DEBUG")]
        internal static void Debug(string message)
        {
            UnityEngine.Debug.Log(message);
        }

        internal static void Warning(string message)
        {
            UnityEngine.Debug.LogWarning(message);
        }

        internal static void Error(string message)
        {
            UnityEngine.Debug.LogError(message);
        }

#endregion

#if DH_DEBUG && !UNITY_WEBGL
        private void OnGUI()
        {
            if (GuiLabelActive)
            {
                GUILayout.BeginVertical();
                for (int index = 0; index < (int) LogSendStrategy.Max; index++)
                {
                    GUILayout.Label(((LogSendStrategy) index).ToString() + ":");
                    var strategy = GetStrategy(index);
                    GUILayout.Label($"Db data count {strategy.DBDataCount} ");
                    GUILayout.Label($"Db full count {statisticData.GetDbFullCount((LogSendStrategy) index)} ");
                    GUILayout.Label($"Drop data count {statisticData.GetDropDataCount((LogSendStrategy) index)} ");
                    GUILayout.Label($"Send failed count {statisticData.GetSendFailedCount((LogSendStrategy) index)} ");
                    GUILayout.Label(
                        $"Send success count {statisticData.GetSendSuccessCount((LogSendStrategy) index)} ");
                    GUILayout.Label(
                        $"Read db failed count {statisticData.GetReadDbFailedCount((LogSendStrategy) index)} ");
                    GUILayout.Label(
                        $"Save db failed count {statisticData.GetSaveDbFailedCount((LogSendStrategy) index)} ");
                }

                GUILayout.EndVertical();
            }
        }

#endif
        public void Shutdown()
        {
            Release();
        }
    }
}