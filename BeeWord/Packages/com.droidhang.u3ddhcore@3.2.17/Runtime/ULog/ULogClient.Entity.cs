using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
#if !UNITY_WEBGL
using System.Threading;
#endif
using DHFramework;
using UnityEngine;
using UnityEngine.Scripting;
using static DH.Log.ULogClient;
using Debug = UnityEngine.Debug;

namespace DH.Log
{
    /// <summary>
    /// 初始化信息
    /// </summary>
    [Serializable]
    [Preserve]
    internal sealed class InitInfo
    {
        //游戏code
        public string GameCd;

        //绑定ID
        public string BundleID;

        //渠道
        public string Channel;

        //设备信息
        public DeviceInfo DeviceInfo = new DeviceInfo();

        //玩家信息
        public UserInfo UserInfo = new UserInfo();
        public SessionDeviceInfo SessionDeviceInfo = new SessionDeviceInfo();
        public ExtraDeviceInfo ExtraDeviceInfo = new ExtraDeviceInfo();
        public SimpleUserInfo SimpleUserInfo = new SimpleUserInfo();
    }

    /// <summary>
    /// 整体发送策略
    /// </summary>
    internal sealed class Strategy
    {
#if !UNITY_WEBGL
        private readonly ReaderWriterLockSlim m_lock = new ReaderWriterLockSlim();
        public readonly ConcurrentQueue<string> PendingLogQueue = new ConcurrentQueue<string>();
#else
        public readonly Queue<string> PendingLogQueue = new Queue<string>();
#endif

        //表名
        public string TableName;

        //最大队列条数，暂定200条，超出则删除
        public int MaxDbDataCount;

        //接口地址
        public string Url;

        // current sending entity

        private TableEntity currentEntity;

        /// <summary>
        ///  thread unsafe property
        /// </summary>
        public TableEntity CurrentEntity
        {
            get
            {
#if !UNITY_WEBGL
                m_lock.EnterReadLock();
                var entity = currentEntity;
                m_lock.ExitReadLock();
                return entity;
#else
                return currentEntity;
#endif
            }
            set
            {
#if !UNITY_WEBGL
                m_lock.EnterWriteLock();
                currentEntity = value;
                m_lock.ExitWriteLock();
#else
                currentEntity = value;
#endif
            }
        }

        //DB数据条数
        public int DBDataCount;

        /// <summary>
        /// drop data when failed to send
        /// </summary>
        public int dropData;

        //构造函数
        public Strategy()
        {
            TableName = String.Empty;
            MaxDbDataCount = 0;
            DBDataCount = 0;
            Url = String.Empty;
        }
    }


    /// <summary>
    /// 用户信息结构体
    /// </summary>
    [Serializable]
    [Preserve]
    public sealed class UserInfo
    {
        public string bundle_id = ""; //游戏包名（可以区分渠道信息）， 增加包请提前同步BI
        public string server_id = ""; //逻辑服ID， 大于等于10000的server_id会被当作测试环境数据处理
        public string user_id = ""; //用户游戏角色ID，为8位数字id，全服唯一
        public string session_id = ""; //服务器在玩家登录时生成一个唯一的ID（格式为uid+13位时间戳
        public string user_name = ""; //游戏角色名
        public string account = ""; //游戏账户，用来标记一个
        public string lv = ""; //角色等级
        public string vip = ""; //vip等级
        public string platform = ""; //平台
    }

    /// <summary>
    /// 用户信息结构体
    /// </summary>
    [Serializable]
    [Preserve]
    public sealed class SimpleUserInfo
    {
        public string bundle_id = ""; //游戏包名（可以区分渠道信息）， 增加包请提前同步BI
        public string session_id = ""; //服务器在玩家登录时生成一个唯一的ID（格式为uid+13位时间戳
    }

    
    /// <summary>
    /// 设备信息结构体
    /// </summary>
    [Preserve]
    public sealed class DeviceInfo
    {
        public string adid = "";
        public string idfv = "";
        public string sm_id = "";
        public string imei = "";
        public string android_id = "";
        public string device_token = "";
        public string mac_address = "";
        public string device_model = "";
        public string device_name = "";
        public string os_version = "";
        public string language = "";
        public string network_type = "";
        public string appsflyer_id = "";
        public string app_version = "";
        public string ip = "";
        public string oaid = "";
        public string extend = "";
        public string platform = string.Empty;

#if ENABLE_GPU_INFO
        public string RAM;
        public string CPU;
        public string gpuram_size;
        public string gpushader_level;
        public string gpudevice_name;
        public PixelInfo pixel_info = new PixelInfo();
#endif
    }

    /// <summary>
    ///  Texture Format硬件支持情况
    ///  1支持，0 不支持
    /// </summary>
    [Preserve]
    public sealed class PixelInfo
    {
        public int astc_4x4;
        public int astc_5x5;
        public int astc_6x6;
        public int astc_8x8;
        public int astc_10x10;
        public int astc_12x12;
    }

    /// <summary>
    /// 主键抽象类
    /// </summary>
    [Preserve]
    public abstract class BaseModel
    {
        /// <summary>
        /// 主键ID号
        /// </summary>
        public long ID;
    }

    /// <summary>
    /// 多条结构
    /// </summary>
    [Serializable]
    [Preserve]
    public class TableEntityDic
    {
        public Dictionary<string, TableEntity> TableEntitys;
    }

    /// <summary>
    /// Send表对应实体类由于其他两张表字段结构一样，故而复用一个实体类
    /// </summary>
    [Serializable]
    [Preserve]
    public class TableEntity : BaseModel
    {
        internal int CurrentRetryCount;
        // 和枚举LogSendStrategy值一致
        internal int Category;

        /// <summary>
        /// 事件编码
        /// </summary>
        public string event_code;

        /// <summary>
        /// 事件类型
        /// </summary>
        public string event_type;

        /// <summary>
        /// 事件名字
        /// </summary>
        public string event_name;

        /// <summary>
        /// 游戏编码
        /// </summary>
        public string game_cd;

        /// <summary>
        /// 日志产生的19位时间戳（纳秒级别）
        /// </summary>
        public string create_ts;

        /// <summary>
        /// 事件值，必须是标准的Json字符串
        /// </summary>
        public string event_value;

        /// <summary>
        /// 每次打开生成的唯一uuid字段
        /// </summary>
        public string client_session_id;
    }

    /// <summary>
    /// BI实体类不需要ID
    /// </summary>
    [Serializable]
    [Preserve]
    public class BIDataEntity
    {
        /// <summary>
        /// 事件编码
        /// </summary>
        public string event_code;

        /// <summary>
        /// 事件类型
        /// </summary>
        public string event_type;

        /// <summary>
        /// 事件名字
        /// </summary>
        public string event_name;

        /// <summary>
        /// 游戏编码
        /// </summary>
        public string game_cd;

        /// <summary>
        /// 日志产生的19位时间戳（纳秒级别）
        /// </summary>
        public string create_ts;

        /// <summary>
        /// 事件值，必须是标准的Json字符串
        /// </summary>
        public string event_value;

        public static BIDataEntity CreateBIDataEntity(TableEntity entity,string gameCode)
        {
            if (string.IsNullOrEmpty(entity.event_value))
            {
                return new BIDataEntity()
                    {game_cd = gameCode, event_code = entity.event_value, event_value = entity.event_value};
            }

            try
            {
                var result = DHUtility.Json.ToObject<BIDataEntity>(entity.event_value);
                result.game_cd = gameCode;
                return result;
            }
            catch (Exception e)
            {
                Debug.LogError($"value {entity?.event_value} exception {e}");
            }

            return null;
        }
    }
    [Preserve]
    public class SessionDeviceInfo
    {
        public string hotupdate_version;
    }
    [Preserve]
    public class ExtraDeviceInfo
    {
        public string hotupdate_version;
        public string sm_id;
        public string appsflyer_id;
        public string app_version;
        public string device_model;
        public string device_name;
        public string os_version;

        public void Init(DeviceInfo deviceInfo)
        {
            sm_id = deviceInfo.sm_id;
            app_version = deviceInfo.app_version;
            appsflyer_id = deviceInfo.appsflyer_id;
            app_version = deviceInfo.app_version;
            device_model = deviceInfo.device_model;
            device_name = deviceInfo.device_name;
            os_version = deviceInfo.os_version;
        }
    }

    /// <summary>
    /// event_value结构
    /// </summary>
    [Preserve]
    public class EventValue<T>
    {
        /// <summary>
        /// 设备信息
        /// </summary>
        public SessionDeviceInfo device_info;

        /// <summary>
        /// 用户信息
        /// </summary>
        public UserInfo user_info;

        /// <summary>
        /// 事件值
        /// </summary>
        public T event_info;
    }
    
    /// <summary>
    /// event_value结构
    /// </summary>
    [Preserve]
    public class ExtraEventValue<T>
    {
        /// <summary>
        /// 设备信息
        /// </summary>
        public ExtraDeviceInfo device_info;

        /// <summary>
        /// 用户信息
        /// </summary>
        public UserInfo user_info;

        /// <summary>
        /// 事件值
        /// </summary>
        public T event_info;
    }

    /// <summary>
    /// AndroidInfo实体类
    /// </summary>
    [Preserve]
    public class NativeInfo
    {
        public string role_id;
        public string role_name;
        public string bundle_id;
        public string platform;
        public string account_id;
        public string version_code;
        public string info;
        public string tag;
    }


    /// <summary>
    /// event_info 告警类
    /// </summary>
    [Preserve]
    public class WarningNativeInfo : NativeInfo
    {
        public string error_type;
    }
}