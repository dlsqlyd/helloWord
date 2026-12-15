using System;
using System.Collections;
using System.Collections.Generic;
using DH.Log;
using DHFramework;
using UnityEngine;

namespace DH.NativeCore
{
    public static class UPay
    {
        public const string PayType_InApp = "inapp";
        public const string PayType_Subs = "subs";

        /// <summary>
        ///  支付订单验单接口
        /// </summary>
        internal const string
            VerifyOrderInterfece = "client_check_payment"; //client_check_payment_v2 -> client_check_payment

        /// <summary>
        /// 初始化支付SDK，会对商店进行初始化，需要传入商品信息和支付的类型；最先调用，建议在游戏启动时调用 
        /// 初始化成功后，可以调用GetPayPlatformName，GetPayNameWithPlatform
        /// </summary>
        /// <param name="payListener">支付SDK结果监听回调</param>
        /// <param name="builder">支付平台配置信息</param>
        public static void InitializeStore(IPayListener payListener, ConfigurationBuilder builder)
        {
            DHLog.Debug($"InitializeStore builder.PayPlatform is->{builder.PayPlatform}");
            if (builder.Products.Count <= 0)
            {
                Log.ULogClient.ReportFatal(Log.ULogClient.TagPay, "InitializeStore","Products can't is empty.");
                throw new ArgumentException($"Products can't is empty.");
            }

            if (payListener == null)
            {
                Log.ULogClient.ReportFatal(Log.ULogClient.TagPay,
                    "InitializeStore","payListener can't is null.");
                throw new ArgumentNullException($"payListener can't is null.");
            }

            PayService.Instance.InitializeStore(payListener, builder);
        }

        public static void InitializePayCheck(IPayAntiAddictionListener antiListener)
        {
            PayService.Instance.InitializePayCheck(antiListener);
        }

        /// <summary>
        /// 初始化玩家信息，必须在此初始化完成后才能调用支付；需要在InitializeStore调用后调用；
        /// 调用完成后，可以调用AccountId，RoleId
        /// </summary>
        /// <param name="serverId">服务器id</param>
        /// <param name="accountId">账户id</param>
        /// <param name="roleId">角色id</param>
        /// <exception cref="ArgumentNullException">服务器id为空会抛出异常</exception>
        [Obsolete(Usdk.InterfaceRemoved + ",请务必接入Usdk初始化接口，否则将导致支付初始化失败")]
        public static void InitializePlayer(string serverId, long accountId, long roleId)
        {
        }

        /// <summary>
        /// 初始化玩家信息，必须在此初始化完成后才能调用支付；
        /// </summary>
        /// <param name="roleInfo">玩家信息</param>
        /// <exception cref="ArgumentNullException"></exception>
        internal static void UPayPlayerInit(RoleInfo roleInfo)
        {
            if (string.IsNullOrEmpty(roleInfo.sid))
            {
                throw new ArgumentNullException($"ServerId can't is empty.");
            }

            long.TryParse(roleInfo.accountId, out long AccountId);
            long.TryParse(roleInfo.userId, out long RoleId);
            PayService.Instance.InitializePlayer(roleInfo.sid, AccountId, RoleId);
        }

        /// <summary>
        /// 用于获取当前支付平台的名字，在预下单或其他需要支付平台名的地方需要；
        /// 返回的平台名，根据初始化时传入的ConfigurationBuilder.PayPlatform参数确定
        /// </summary>
        /// <returns>返回值如下："fake"：代表测试支付平台；"google_play"：代表Google play支付平台；</returns>
        /// <exception cref="NotImplementedException">如果不能获取到有效的支付平台，抛出异常</exception>
        public static string GetPayPlatformName()
        {
            if (PayService.Instance.Builder == null)
            {
                return "";
            }

            var payPlatform = PayService.Instance.Builder.PayPlatform;
            return GetPayPlatformName(payPlatform);
        }

        /// <summary>
        /// 用于获取当前支付平台的名字，在预下单或其他需要支付平台名的地方需要；
        /// 返回的平台名，根据初始化时传入的ConfigurationBuilder.PayPlatform参数确定
        /// </summary>
        /// <param name="platform">传入PayPlatform参数</param>
        /// <returns>返回值如下："fake"：代表测试支付平台；"google_play"：代表Google play支付平台；</returns>
        /// <exception cref="NotImplementedException">如果不能获取到有效的支付平台，抛出异常</exception>
        public static string GetPayPlatformName(PayPlatform platform)
        {
            switch (platform)
            {
                case PayPlatform.Fake:
                    return "fake";

                case PayPlatform.GoogleStore:
                    return "google_play";

                case PayPlatform.AppleStore:
                    return "ios";

                case PayPlatform.Domestic:
#if UNITY_STANDALONE_WIN
                    return "qqgames";
#else
                    return "";
#endif
                case PayPlatform.WindowsStore:
                    return "windows";
                
                case PayPlatform.WeChatMini:
                    return "wechat_game";
                
                case PayPlatform.MiniProgram:
#if Mr_MiNi && UNITY_WEBGL
                    return "maoer";
#else
                    return "mini_program";
#endif

                default:
                    throw new NotImplementedException("Invalid Platform type.");
            }
        }

        public static long AccountId()
        {
            return PayService.Instance.Builder.AccountId;
        }

        public static long RoleId()
        {
            return PayService.Instance.Builder.RoleId;
        }

        /// <summary>
        /// 根据ProductType获取类型名字："inapp" 代表 一般消耗品；"subs" 代表 订阅
        /// </summary>
        /// <returns>ProductType.Subscription 返回"subs" ； 其他均返回 "inapp"</returns>
        public static string GetPayNameWithPlatform(Product product)
        {
            var productType = product.ProductDefinition.ProductType;
            return GetPayNameWithPlatform(productType);
        }

        /// <summary>
        /// 根据ProductType获取类型名字："inapp" 代表 一般消耗品；"subs" 代表 订阅
        /// </summary>
        /// <returns>ProductType.Subscription 返回"subs" ； 其他均返回 "inapp"</returns>
        public static string GetPayNameWithPlatform(ProductType productType)
        {
            if (productType == ProductType.Subscription)
            {
                return PayType_Subs;
            }

            return PayType_InApp;
        }
    }
}