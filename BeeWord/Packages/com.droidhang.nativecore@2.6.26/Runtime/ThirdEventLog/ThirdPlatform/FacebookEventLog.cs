using System;
using System.Collections.Generic;
using System.Globalization;
using DHFramework;

namespace DH.NativeCore
{
    public static class FacebookEventLog
    {
        internal const int ThirdPlatformId = 10002;

        /// <summary>
        /// 记录事件
        /// </summary>
        /// <param name="eventName">事件名</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackEvent")]
        public static void LogEvent(string eventName)
        {
            Usdk.ThirdEvent.TrackEvent(eventName,new []{Usdk.ThirdEvent.Facebook});
        }

        /// <summary>
        /// 计数统计
        /// </summary>
        /// <param name="eventName">事件名称</param>
        /// <param name="amount">需要统计的数量</param>
        /// <param name="args">附加参数</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackEvent")]
        public static void LogEvent(string eventName, decimal amount, Dictionary<string, object> args)
        {
            Usdk.ThirdEvent.TrackEvent(eventName,amount.ToString(CultureInfo.InvariantCulture),DHUtility.Json.ToJson(args));
        }

        /// <summary>
        /// 支付统计
        /// </summary>
        /// <param name="price">价格，单位：元</param>
        /// <param name="currency">货币符号，ISO标准符号</param>
        /// <param name="args">附加参数</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackPurchase")]
        public static void LogPurchase(decimal price, string currency, Dictionary<string, object> args)
        {
            Usdk.ThirdEvent.TrackPurchase(price.ToString(CultureInfo.InvariantCulture),currency,DHUtility.Json.ToJson(args));
        }
        
        /// <summary>
        /// 支付统计
        /// </summary>
        /// <param name="price">价格，单位：元，</param>
        /// <param name="currency">货币符号，ISO标准符号</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackPurchase")]
        public static void LogPurchase(decimal price, string currency)
        {
            Usdk.ThirdEvent.TrackPurchase(price.ToString(CultureInfo.InvariantCulture),currency,null);
        }
        
    }

    public static class FacebookEventLogForLua
    {
        /// <summary>
        /// 记录事件
        /// </summary>
        /// <param name="eventName">事件名</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackEvent")]
        public static void LogEvent(string eventName)
        {
            Usdk.ThirdEvent.TrackEvent(eventName,new []{Usdk.ThirdEvent.Facebook});
        }

        /// <summary>
        /// 计数统计
        /// </summary>
        /// <param name="eventName">事件名称</param>
        /// <param name="amount">需要统计的数量</param>
        /// <param name="args">附加参数，字典类型的json字符串，例如{"key1":"stringValue", "intKey":15}；可以为null</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackEvent")]
        public static void LogEvent(string eventName, string amountStr, string argsJson)
        {
            Usdk.ThirdEvent.TrackEvent(eventName,amountStr,argsJson);
        }

        /// <summary>
        /// 支付统计
        /// </summary>
        /// <param name="price">价格，单位：元</param>
        /// <param name="currency">货币符号，ISO标准符号</param>
        /// <param name="args">附加参数, 字典类型的Json，例如{"Key1":"stringValue", "key2":12}; 可以为null</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackPurchase")]
        public static void LogPurchase(string priceStr, string currency, string argsJson)
        {
            Usdk.ThirdEvent.TrackPurchase(priceStr,currency,argsJson);
        }
    }
}