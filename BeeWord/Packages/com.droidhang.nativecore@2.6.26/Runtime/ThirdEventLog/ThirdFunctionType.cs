using System.Collections.Generic;
using Facebook.MiniJSON;

namespace DH.NativeCore
{
    internal static class ThirdFunctionType
    {
        /// <summary>
        /// 只记录事件key-eventInfo eventInfo无特殊要求
        /// </summary>
        private const int FUNCTION_TYPE_UPLOAD_KEY = 201;
        /// <summary>
        /// 只记录事件key
        /// </summary>
        private const int FUNCTION_TYPE_UPLOAD_KEY_NO_VALUE = 204;
        
        /// <summary>
        /// 统计支付等需要计算的数据, eventInfo 为JSON必须包含 数量: amount(decimal类型), 货币单位:currency(string类型) 
        /// </summary>
        private const int FUNCTION_TYPE_UPLOAD_SUM = 202;
        /// <summary>
        /// 统计事件key，添加数量等数据, eventInfo 为JSON必须包含 数量: amount(decimal类型)
        /// </summary>
        private const int FUNCTION_TYPE_UPLOAD_KEY_SUM = 203;
        
        /// <summary>
        /// 发送事件
        /// </summary>
        /// <param name="platformId"></param>
        /// <param name="eventName"></param>
        /// <param name="eventValue"></param>
        internal static void SendEvent(int platformId, string eventName, string eventValue)
        {
            ThirdEventLogUtil.SendNativeEventData(platformId, FUNCTION_TYPE_UPLOAD_KEY, eventName, eventValue);
        }

        /// <summary>
        /// 发送事件
        /// </summary>
        /// <param name="platformId"></param>
        /// <param name="eventName"></param>
        internal static void SendEvent(int platformId, string eventName)
        {
            ThirdEventLogUtil.SendNativeEventData(platformId, FUNCTION_TYPE_UPLOAD_KEY_NO_VALUE, eventName, "");
        }

        /// <summary>
        /// 统计计数事件
        /// </summary>
        /// <param name="platformId">支付平台Id</param>
        /// <param name="eventName">事件名称（FB平台需要）</param>
        /// <param name="amount">花费价钱</param>
        internal static void SendEvent(int platformId, string eventName, decimal amount, Dictionary<string,object> otherArgs)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                {nameof(amount), amount}
            };

            if (otherArgs != null)
            {
                args.Add("params", otherArgs);
            }
            
            string eventValue = Json.Serialize(args);
            ThirdEventLogUtil.SendNativeEventData(platformId, FUNCTION_TYPE_UPLOAD_KEY_SUM, eventName, eventValue);
        }
        
        /// <summary>
        /// 统计支付事件
        /// </summary>
        /// <param name="platformId">支付平台Id</param>
        /// <param name="price">花费价钱</param>
        /// <param name="currency">当前货币符号，ISO标准</param>
        internal static void PurchaseEvent(int platformId, decimal price, string currency, Dictionary<string,object> otherArgs)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                {nameof(price), price}, 
                {nameof(currency), currency}
            };

            if (otherArgs != null)
            {
                args.Add("params", otherArgs);
            }

            string eventValue = Json.Serialize(args);
            ThirdEventLogUtil.SendNativeEventData(platformId, FUNCTION_TYPE_UPLOAD_SUM, "", eventValue);
        }
        
    }
}