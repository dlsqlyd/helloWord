using System.Collections.Generic;
using DH.Foundations.Event;
using DHFramework;

namespace DH.NativeCore
{
    internal class Config
    {
        /// <summary>
        /// 调用支付接口传入参数
        /// </summary>
        public sealed class PayInfo
        {
            public string store_product_id = "";
            public int product_type = 0;
            public string price = "";
            public string order_id = "";
            public string platform_info = "";
            public string payload = "";
            public string notify_url = "";
            public string product_desc = "";
            public string product_name = "";
        }
        
        /// <summary>
        /// 消耗商品传入参数
        /// </summary>
        public sealed class  ConsumeArgument
        {
            public int product_type;
            public string purchaseToken;
            /// <summary>
            /// iOS平台特有参数
            /// </summary>
            public bool noCallback;
        }
        
        /// <summary>
        ///  iOS平台特有参数
        ///  用于移除订单时传入Native层的参数
        /// </summary>
        public sealed class RemoveTransactionArgument
        {
            public string transactionId;
            public bool isCacheForRetry;
        }
        
        public sealed class IntArgument
        {
            public int count;
        }
        
        public sealed class LoginByData
        {
            public string third_plat;
            public string third_name;
            public string third_uid;
            public string third_token;
        }

        /// <summary>
        /// 拉取所有未消耗商品信息Data包裹的实体类
        /// </summary>
        public sealed class PayQueryUncompleteTransactionByData
        {
            public UnCompleteArray unCompleteArray = new UnCompleteArray();
            
        }
        
        public sealed class UnCompleteArray
        {
            public UnCompleteArray()
            {
                
            }
            /// <summary>
            /// 防止原生层string嵌套导致发序列化解析失败
            /// </summary>
            /// <param name="args"></param>
            /// <returns></returns>
            public static implicit operator UnCompleteArray(string args)
            {
                return DHUtility.Json.ToObject<UnCompleteArray>(args);
            }
            public List<object> inapp = new List<object>();
            public List<object> subs = new List<object>();
        }
        
        public sealed class PayQueryProductDetailsByData
        {
            public List<string> products = new List<string>();
        }

        /// <summary>
        /// 验证订单支付包裹的Data实体类
        /// </summary>
        public sealed class PayNativeByData
        {
            internal static readonly int SubsChanged = 1;
            
            public string orderId;
            public string productId;
            public long purchaseTime;
            public string purchaseToken;
            public bool acknowledged;
            public long purchaseState;
            public string obfuscatedProfileId;
            /// <summary>
            /// 订阅状态发生改变，用于解决升降级时，前端特殊处理
            /// 1表示升降级处理
            /// </summary>
            public int subsChange = 0;
        }
        
        /// <summary>
        /// 消耗商品包裹的Data实体类
        /// </summary>
        public sealed class ConsumeProductByData
        {
            public int product_type;
            public string purchaseToken;
        }

        public sealed class ApplePayResult
        {
            public string productId;
        }

        public sealed class IsRedPointByData
        {
            public bool isRedPoint;
        }
    }
}