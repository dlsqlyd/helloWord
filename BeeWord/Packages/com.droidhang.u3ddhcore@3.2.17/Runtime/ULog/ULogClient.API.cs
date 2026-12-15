using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DHFramework;
using Facebook.MiniJSON;
using LitJson;
using UnityEngine;

[assembly: InternalsVisibleTo("DH.NativeCore")]
[assembly: InternalsVisibleTo("DH.UDownload")]
namespace DH.Log
{
    public sealed partial class ULogClient
    {
        /// <summary>
        /// 获取ClientSessionID
        /// </summary>
        /// <returns></returns>
        public static string GetClientSessionID()
        {
            return PlayerPrefs.GetString("ClientSessionID");
        }

        /// <summary>
        /// 项目Send接口
        /// 立即发送事件到BI
        /// 请使用ReportEvent接口
        /// </summary>
        /// <param name="eventJson">Json格式必须保持和BI定义的一致</param>
        public static void SendEvent(string eventJson)
        {
            Instance.EventInfo(eventJson, LogSendStrategy.Send);
        }

        /// <summary>
        /// 项目CacheSend接口
        /// 缓存事件到本地DB后定时任务发送给BI
        /// 请使用ReportEvent接口
        /// </summary>
        /// <param name="eventJson">Json格式必须保持和BI定义的一致</param>
        public static void SendCacheEvent(string eventJson)
        {
            Instance.EventInfo(eventJson, LogSendStrategy.CacheSend);
        }

        /// <summary>
        /// 项目Flexible接口
        /// 缓存事件到本地DB后定时任务发送到BI，特殊情况下可删除
        /// 请使用ReportEvent接口
        /// </summary>
        /// <param name="eventJson">Json格式必须保持和BI定义的一致</param>
        public static void SendFlexibleEvent(string eventJson)
        {
            Instance.EventInfo(eventJson, LogSendStrategy.Flexible);
        }

        /// <summary>
        /// 设置热更新版本号，越早设置越好
        /// 在热更新完成后需要重新设置
        /// </summary>
        /// <param name="version"></param>
        public static void SetHotUpdateVersion(string version)
        {
            Instance.InitInfo.SessionDeviceInfo.hotupdate_version = version;
            Instance.InitInfo.ExtraDeviceInfo.hotupdate_version = version;
        }

        /// <summary>
        /// 上报Info级别信息
        /// </summary>
        /// <param name="type">日志信息MainTag用于日志分类</param>
        /// <param name="name">日志信息SubTag</param>
        /// <param name="extra">额外信息，可以使用常规字符串或者json字符串(建议传入json)</param>
        public static void ReportInfo(string type, string name, string extra)
        {
            // Web平台都在主线程执行，不需要关注线程问题，直接在入口处拦截
#if UNITY_WEBGL
            if (Instance.ignoreEventCodes.Contains(InfoLogCode))
            {
                return;
            }
#endif

            var infoEntity = ReferencePool.Acquire<NormalInfoEntity>();
            infoEntity.extra = extra;
            infoEntity.type = type;
            infoEntity.name = name;

            var logEntity = ReferencePool.Acquire<LogEntity>();
            logEntity.event_type = InfoLogType;
            logEntity.event_name = InfoLogName;
            logEntity.event_code = InfoLogCode;
            var logJson = logEntity.ConvertToJson(infoEntity);
            ReferencePool.Release(infoEntity);
            ReferencePool.Release(logEntity);
            SendFlexibleEvent(logJson);
        }

        /// <summary>
        /// 上报Warning级别信息
        /// </summary>
        /// <param name="type">日志信息MainTag用于日志分类</param>
        /// <param name="name">日志信息SubTag</param>
        /// <param name="extra">额外信息，可以使用常规字符串或者json字符串(建议传入json)</param>
        public static void ReportWarning(string type, string name, string extra)
        {
            // Web平台都在主线程执行，不需要关注线程问题，直接在入口处拦截
#if UNITY_WEBGL
            if (Instance.ignoreEventCodes.Contains(WaringLogCode))
            {
                return;
            }
#endif
            var infoEntity = ReferencePool.Acquire<NormalInfoEntity>();
            infoEntity.extra = extra;
            infoEntity.type = type;
            infoEntity.name = name;

            var logEntity = ReferencePool.Acquire<LogEntity>();
            logEntity.event_type = WaringLogType;
            logEntity.event_name = WaringLogName;
            logEntity.event_code = WaringLogCode;
            var logJson = logEntity.ConvertToJson(infoEntity);
            ReferencePool.Release(infoEntity);
            ReferencePool.Release(logEntity);

            SendCacheEvent(logJson);
        }

        /// <summary>
        /// 上报Warning级别信息
        /// </summary>
        /// <param name="type">日志信息MainTag用于日志分类</param>
        /// <param name="name">日志信息SubTag</param>
        /// <param name="code"></param>
        /// <param name="extra">额外信息，可以使用常规字符串或者json字符串(建议传入json)</param>
        public static void ReportErrorWithCode(string type, string name, string code, string extra)
        {
            // Web平台都在主线程执行，不需要关注线程问题，直接在入口处拦截
#if UNITY_WEBGL
            if (Instance.ignoreEventCodes.Contains(ErrorLogCode))
            {
                return;
            }
#endif

            var infoEntity = ReferencePool.Acquire<NormalInfoEntity>();
            var values = new Dictionary<string, object>()
            {
                {"errorCode", code},
                {"message", extra}
            };
            infoEntity.extra = DHUtility.Json.ToJson(values);
            infoEntity.type = type;
            infoEntity.name = name;

            var logEntity = ReferencePool.Acquire<LogEntity>();
            logEntity.event_type = ErrorLogType;
            logEntity.event_name = ErrorLogName;
            logEntity.event_code = ErrorLogCode;
            var logJson = logEntity.ConvertToJson(infoEntity);
            ReferencePool.Release(infoEntity);
            ReferencePool.Release(logEntity);

            SendEvent(logJson);
        }

        /// <summary>
        /// 上报Error级别信息
        /// </summary>
        /// <param name="type">日志信息MainTag用于日志分类</param>
        /// <param name="name">日志信息SubTag</param>
        /// <param name="extra">额外信息，可以使用常规字符串或者json字符串(建议传入json)</param>
        public static void ReportError(string type, string name, string extra)
        {
            // Web平台都在主线程执行，不需要关注线程问题，直接在入口处拦截
#if UNITY_WEBGL
            if (Instance.ignoreEventCodes.Contains(ErrorLogCode))
            {
                return;
            }
#endif
            var infoEntity = ReferencePool.Acquire<NormalInfoEntity>();
            infoEntity.extra = extra;
            infoEntity.type = type;
            infoEntity.name = name;

            var logEntity = ReferencePool.Acquire<LogEntity>();
            logEntity.event_type = ErrorLogType;
            logEntity.event_name = ErrorLogName;
            logEntity.event_code = ErrorLogCode;
            var logJson = logEntity.ConvertToJson(infoEntity);
            ReferencePool.Release(infoEntity);
            ReferencePool.Release(logEntity);
            SendEvent(logJson);
        }

        /// <summary>
        /// 上报Fatal级别信息
        /// </summary>
        /// <param name="type">日志信息MainTag用于日志分类</param>
        /// <param name="name">日志信息SubTag</param>
        /// <param name="extra">额外信息，可以使用常规字符串或者json字符串(建议传入json)</param>
        public static void ReportFatal(string type, string name, string extra)
        {
            // Web平台都在主线程执行，不需要关注线程问题，直接在入口处拦截
#if UNITY_WEBGL
            if (Instance.ignoreEventCodes.Contains(ErrorLogCode))
            {
                return;
            }
#endif
            var infoEntity = ReferencePool.Acquire<NormalInfoEntity>();
            infoEntity.extra = extra;
            infoEntity.type = type;
            infoEntity.name = name;

            var logEntity = ReferencePool.Acquire<LogEntity>();
            logEntity.event_type = FatalLogType;
            logEntity.event_name = FatalLogName;
            logEntity.event_code = FatalLogCode;
            var logJson = logEntity.ConvertToJson(infoEntity);
            ReferencePool.Release(infoEntity);
            ReferencePool.Release(logEntity);
            SendEvent(logJson);
        }

        /// <summary>
        /// 上报标准BI日志事件
        /// </summary>
        /// <param name="eventType">事件类型</param>
        /// <param name="eventName">事件名称</param>
        /// <param name="eventCode">事件Code</param>
        /// <param name="json">事件信息</param>
        public static void ReportEvent(string eventType, string eventName, string eventCode, string json)
        {
            // Web平台都在主线程执行，不需要关注线程问题，直接在入口处拦截
#if UNITY_WEBGL
            if (Instance.ignoreEventCodes.Contains(ErrorLogCode))
            {
                return;
            }
#endif
            var logEntity = ReferencePool.Acquire<LogEntity>();
            logEntity.event_type = eventType;
            logEntity.event_name = eventName;
            logEntity.event_code = eventCode;
            var logJson = logEntity.ConvertToJson(json);
            ReferencePool.Release(logEntity);
            SendEvent(logJson);
        }
    }
}

