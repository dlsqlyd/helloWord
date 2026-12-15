using System;
using System.Collections.Generic;
using DH.Foundations.Event;
using DHFramework;

namespace DH
{
    public sealed partial class Usdk
    {
        public sealed partial class ThirdEvent
        {
            private sealed class EventData
            {
                public List<string> plugins;
                public int type;
                public string event_key;
                public Dictionary<string,object> event_value;
            }

            public const string Facebook = "facebook";
            public const string Appsflyer = "appsflyer";
            public const string Firebase = "firebase";

            internal const string EventApiObsolete = "该接口已弃用，将于3.0.0版本移除，请使用DH.Usdk.ThirdEvent.";
            
            private const string FunctionName = "Event_dataUpload";
            /// <summary>
            /// 只记录事件key-eventInfo eventInfo无特殊要求
            /// </summary>
            private const int UploadKey = 201;
            /// <summary>
            /// 统计支付等需要计算的数据, eventInfo 为JSON必须包含 数量: amount(decimal类型), 货币单位:currency(string类型) 
            /// </summary>
            private const int UploadSum = 202;
            /// <summary>
            /// 统计事件key，添加数量等数据, eventInfo 为JSON必须包含 数量: amount(decimal类型)
            /// </summary>
            private const int UploadKeySum = 203;
            /// <summary>
            /// 只记录事件key
            /// </summary>
            private const int UploadKeyNoValue = 204;

            /// <summary>
            ///  第三方统计，只统计事件名称，无事件值
            /// </summary>
            /// <param name="eventName">事件名称</param>
            /// <param name="providers">
            ///     可传入Usdk.ThirdEvent.Facebook Usdk.ThirdEvent.Appsflyer Usdk.ThirdEvent.Firebase
            ///     传空引用或者Length为0的数组，所有启用的第三统计都会统计该事件
            ///     传入指定的一个或者多个名称，指定的第三统计会统计该事件
            ///     使用示例：
            ///             1. Usdk.ThirdEvent.TrackEvent("EnterGame");
            ///             所有启用的第三方统计工具均统计EnterGame事件
            ///             2. Usdk.ThirdEvent.TrackEvent("EnterGame",new string[]{Usdk.ThirdEvent.Facebook});
            ///             只有Facebook会统计EnterGame事件
            ///             3. Usdk.ThirdEvent.TrackEvent("EnterGame",new string[]{Usdk.ThirdEvent.Facebook，Usdk.ThirdEvent.Firebase});
            ///             只有Facebook与Firebase会统计EnterGame事件
            /// </param>
            public static void TrackEvent(string eventName,string[] providers = null)
            {
                EventData eventData = new EventData()
                {
                    type = UploadKeyNoValue,
                    event_key = eventName,
                    event_value = new Dictionary<string, object>(),
                    plugins = providers == null ? new List<string>() : new List<string>(providers)
                };

                try
                {
                    string enventJson = DHUtility.Json.ToJson(eventData);
                    EventServiceCall.NativeCallFuncWithCallback(FunctionName,enventJson);
                }
                catch (Exception e)
                {
                    DHLog.Error($"Track purchase failed");
                    DHLog.Error(e.ToString());
                }

            }

            /// <summary>
            ///  第三方统计，只统计事件名称，无事件值
            /// </summary>
            /// <param name="eventName">事件名称</param>
            /// <param name="argsJson">事件参数</param>
            /// <param name="providers">
            ///     可传入Usdk.ThirdEvent.Facebook Usdk.ThirdEvent.Appsflyer Usdk.ThirdEvent.Firebase
            ///     传空引用或者Length为0的数组，所有启用的第三统计都会统计该事件
            ///     传入指定的一个或者多个名称，指定的第三统计会统计该事件
            ///     使用示例：
            ///             1. Usdk.ThirdEvent.TrackEvent("EnterGame","{"key":"value"}");
            ///             所有启用的第三方统计工具均统计EnterGame事件
            ///             2. Usdk.ThirdEvent.TrackEvent("EnterGame","{"key":"value"}",new string[]{Usdk.ThirdEvent.Facebook});
            ///             只有Facebook会统计EnterGame事件
            ///             3. Usdk.ThirdEvent.TrackEvent("EnterGame","{"key":"value"}",new string[]{Usdk.ThirdEvent.Facebook，Usdk.ThirdEvent.Firebase});
            ///             只有Facebook与Firebase会统计EnterGame事件
            /// </param>
            public static void TrackEvent(string eventName, string argsJson, string[] providers = null)
            {
                EventData eventData = new EventData()
                {
                    type = UploadKey,
                    event_key = eventName,
                    event_value = new Dictionary<string, object>(),
                    plugins = providers == null ? new List<string>() : new List<string>(providers)
                };

                try
                {
                    if (!string.IsNullOrEmpty(argsJson))
                    {
                        eventData.event_value = DHUtility.Json.ToObject<Dictionary<string, object>>(argsJson);
                    }
                    else
                    {
                        eventData.event_value = new Dictionary<string, object>();
                    }
                }
                catch (Exception e)
                {
                    DHLog.Error($"Invalid format of argsJson current json is {argsJson}");
                    DHLog.Error(e.ToString());
                    eventData.event_value = new Dictionary<string, object>();
                }

                try
                {
                    string enventJson = DHUtility.Json.ToJson(eventData);
                    EventServiceCall.NativeCallFuncWithCallback(FunctionName,enventJson);
                }
                catch (Exception e)
                {
                    DHLog.Error($"Track purchase failed");
                    DHLog.Error(e.ToString());
                }
            }
            
            /// <summary>
            /// 计数统计
            /// 当前仅支持Facebook第三方统计
            /// </summary>
            /// <param name="eventName">事件名称</param>
            /// <param name="amountStr">需要统计的数量</param>
            /// <param name="argsJson">附加参数，字典类型的json字符串，例如{"key1":"stringValue", "intKey":15}；可以为null</param>
            public static void TrackEvent(string eventName, string amountStr, string argsJson)
            {
                if (!decimal.TryParse(amountStr, out decimal amount))
                {
                    DHLog.Error($"FacebookEventLogForLua, LogEvent, amountStr error, amountStr = {amountStr}");
                    return;
                }

                Dictionary<string, object> args = new Dictionary<string, object>();

                args.Add(nameof(amount),amount);
                if (argsJson != null)
                {
                    args.Add("params",argsJson);
                }
                
                EventData eventData = new EventData()
                {
                    type = UploadKeySum,
                    event_key = eventName,
                    event_value = args,
                    plugins = new List<string>(){Facebook}
                };

                try
                {
                    string enventJson = DHUtility.Json.ToJson(eventData);
                    EventServiceCall.NativeCallFuncWithCallback(FunctionName,enventJson);
                }
                catch (Exception e)
                {
                    DHLog.Error($"Track purchase failed");
                    DHLog.Error(e.ToString());
                }
            }

            /// <summary>
            /// 支付统计
            /// 当前仅支持Facebook第三方统计
            /// </summary>
            /// <param name="priceStr">价格，单位：元</param>
            /// <param name="currency">货币符号，ISO标准符号</param>
            /// <param name="argsJson">附加参数, 字典类型的Json，例如{"Key1":"stringValue", "key2":12}; 可以为null</param>
            public static void TrackPurchase(string priceStr,string currency, string argsJson)
            {
                if (!decimal.TryParse(priceStr, out decimal price))
                {
                    DHLog.Error($"{nameof(ThirdEvent)}, {nameof(TrackPurchase)}, {nameof(priceStr)} error, {nameof(priceStr)} = {priceStr}");
                    return;
                }

                if (string.IsNullOrEmpty(currency))
                {
                    DHLog.Error($"{nameof(ThirdEvent)}, {nameof(TrackPurchase)}, {nameof(currency)} error, {nameof(currency)} = {currency}");
                    return;
                }
            
                Dictionary<string, object> args = new Dictionary<string, object>();
                //转化为更小的单位，方便第三方统计的上传要求
                price *= 100;
                args.Add(nameof(price), price);
                args.Add(nameof(currency), currency);

                if (argsJson != null)
                {
                    args.Add("params", argsJson);
                }

                EventData eventData = new EventData()
                {
                    type = UploadSum,
                    event_key = string.Empty,
                    event_value = args,
                    plugins = new List<string>(){Facebook}
                };

                try
                {
                    string enventJson = DHUtility.Json.ToJson(eventData);
                    EventServiceCall.NativeCallFuncWithCallback(FunctionName,enventJson);
                }
                catch (Exception e)
                {
                   DHLog.Error($"Track purchase failed");
                   DHLog.Error(e.ToString());
                }

            }
        }
    }
}
