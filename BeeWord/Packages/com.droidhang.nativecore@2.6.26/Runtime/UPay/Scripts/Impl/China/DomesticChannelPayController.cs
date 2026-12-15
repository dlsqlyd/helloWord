using System;
using System.Collections;
using System.Collections.Generic;
using DH.Foundations.Event;
using DH.Log;
using DHFramework;
using DHFramework.Json;
using UnityEngine;

namespace DH.NativeCore.DomesticChannel
{
    [ClassRegist]
    public class DomesticChannelPayController : Singleton<DomesticChannelPayController>, IPayController,
        IPayStore, IPayExtension, IPayNativeCallback, IDisposable

    {
        public ProductCollection Products { get; private set; }
        private string CurPayProductId = String.Empty;

        public bool IsInitialize { get; private set; }
        public bool IsInitializePlayer { get; private set; }

        private PayService payService;


        public void Initialize(PayService service)
        {
            DHLog.Debug("DomesticChannel Pay Initialize");
            IsInitialize = false;
            IsInitializePlayer = false;
            payService = service;
            Products = new ProductCollection();

            //设置商品到商店
            SetProductDetails();
            //返回商店信息
        }

        /// <summary>
        /// 本地设置商店商品信息到商店
        /// </summary>
        private void SetProductDetails()
        {
            //接受传递的商品信息
            ProductCollection localProduct = new ProductCollection();

            for (int i = 0; i < payService.Builder.Products.Count; i++)
            {
                localProduct.AddProduct(payService.Builder.Products[i]);
            }

            Products = localProduct;

            IsInitialize = true;

            payService.Listener.OnInitialized(Instance, Instance);
        }

        public void InitializePlayer()
        {
            IsInitializePlayer = true;
        }

        public void StartPay(string orderId, string productId)
        {
            //Debug.Log("DomesticChannelPay startPay~~~~~~~~~~");
            //获取到商品信息
            var targetProduct = Products.GetProduct(productId);
            if (targetProduct == null)
            {
                ULogClient.ReportError(
                    ULogClient.TagPay,
                    nameof(StartPay),$"targetProduct is null,orderId->{orderId},productId->{productId}");
                payService.Listener.OnPurchaseFailed(PayFailReason.InvalidProductId, "Invalid product Id", productId);
                return;
            }

            if (!IsInitialize)
            {
                ULogClient.ReportWarning(ULogClient.TagPay,
                    nameof(StartPay),$"Invalid initialize status. orderId->{orderId},productId->{productId}");
                payService.Listener.OnPurchaseFailed(PayFailReason.InitializeFailed, "Invalid initialize failed",
                    productId);
                return;
            }

            if (!IsInitializePlayer)
            {
                ULogClient.ReportWarning(
                    ULogClient.TagPay,
                    nameof(StartPay),$"Invalid player status. orderId->{orderId},productId->{productId}");
                payService.Listener.OnPurchaseFailed(PayFailReason.InitializeFailed, "Invalid player failed", productId);
                return;
            }

            //if (!string.IsNullOrEmpty(CurPayProductId))
            //{
            //    ULogClient.ReportWarning(
            //        ULogClient.TagPay,
            //        nameof(StartPay),$"Other product paying. orderId->{orderId},productId->{productId}");
            //    payService.Listener.OnPurchaseFailed(PayFailReason.OtherProductPaying, "Other product paying",
            //        productId);
            //    return;
            //}

            var productInfo = targetProduct.ProductDefinition;
            int price = (int) (productInfo.Price * 100);
            string platformInfo = "";

            if (!string.IsNullOrEmpty(productInfo.Group))
            {
                var groupContainer = payService.Builder.productsGroup;
                if (!groupContainer.TryGetValue(productInfo.Group, out var oldProductList))
                {
                    ULogClient.ReportError(ULogClient.TagPay,
                        nameof(StartPay),$"Invalid group name {productInfo.Group}");
                    PayFailed(PayFailReason.InvalidProductId,
                        "Invalid group name,maybe add product error", productId);
                    return;
                }

                platformInfo = productInfo.GetPlatformInfo(oldProductList);
            }

            CurPayProductId = productInfo.StoreSpecificId;
            StartPayNative(productInfo.StoreSpecificId, productInfo.ProductType, price, orderId, platformInfo);
        }


        //暂时缓存的数据
        private static string StoreProductId;
        private static ProductType ProductType;
        private static int Price;
        private static string OrderId;
        private static string PlatformInfo;
        private static string AcountIdMD5;

        public void StartPayNative(string storeProductId, ProductType productType, int price, string orderId,
            string platformInfo)
        {
            StoreProductId = storeProductId;
            ProductType = productType;
            Price = price;
            OrderId = orderId;
            PlatformInfo = platformInfo;
            string accountId_MD5 = DHUtility.MD5Hash(payService.Builder.AccountId.ToString());
            AcountIdMD5 = accountId_MD5;
            //支付防沉迷检测
            PayBeforeCheck(price.ToString());
        }

        /// <summary>
        /// 原生层国内支付渠道
        /// </summary>
        /// <param name="storeProductId"></param>
        /// <param name="productType"></param>
        /// <param name="accountIdMD5"></param>
        /// <param name="orderId"></param>
        /// <param name="platformInfo"></param>
        /// <param name="empty"></param>
        private void UsdkNativePay(string storeProductId, int productType, string accountId, string orderId,
            string platformInfo, string payload, int price = 0)
        {
            var product = Products.GetProductByStoreId(storeProductId);
            Config.PayInfo payInfo = new Config.PayInfo();
            payInfo.store_product_id = storeProductId;
            payInfo.product_type = productType;
            payInfo.price = price.ToString();
            payInfo.order_id = orderId;
            payInfo.platform_info = platformInfo;
            payInfo.payload = payload;
            //国内渠道参数
            payInfo.notify_url = "https://www.boge.com";
            payInfo.product_desc = product.Metadata.LocalizedDescription;
            payInfo.product_name = product.Metadata.LocalizedTitle;
            string payInfoJson = DHUtility.Json.ToJson(payInfo);
            DHLog.Debug($"UsdkNativePay payInfoJson->{payInfoJson}");
            ULogClient.ReportInfo(
                ULogClient.TagPay,
                "NativePay",
                $"storeProductId:{storeProductId},orderId:{orderId},productType:{productType},accountId:{accountId},price:{price},platformInfo{platformInfo},payload{payload}");
            EventServiceCall.NativeCallFuncWithCallback(EventCall.Pay, payInfoJson);
        }
        

        public void QueryPendingTransaction()
        {
        }

        public void ConsumeTransaction(string productId)
        {
        }

        public void UpdateStore()
        {
            
        }

        public void PauseStore()
        {
        }

        public void ResumeStore()
        {
            DHLog.Debug($"DomesticChannel ResumeStore: IsInitialize-{IsInitialize}, IsInitializePlayer-{IsInitializePlayer}");

            // 某些渠道原生支付在应用程序退到后台恢复后，可能导致无法触发回调的情况
            // 此处清空上次交易的ProductID，防止卡住支付逻辑
            if (IsInitialize && IsInitializePlayer)
            {
                CurPayProductId = string.Empty;
            }
        }

        public void Dispose()
        {
            DHLog.Debug("DomesticChannel Pay Dispose!!!");
            IsInitialize = false;
            IsInitializePlayer = false;
        }

        /// <summary>
        /// 支付防沉迷检测
        /// </summary>
        /// <returns></returns>
        public void PayBeforeCheck(string price)
        {
            //支付的金额
            Dictionary<string, object> checkDic = new Dictionary<string, object>();
            checkDic.Add("price", price);
            string checkJosn = DHUtility.Json.ToJson(checkDic);
            //调用原生层函数
            EventServiceCall.NativeCallFuncWithCallback(EventCall.PayBeforeCheck, checkJosn);
        }

        /// <summary>
        /// 支付防沉迷原生层回调
        /// 原生层返回的结果不做解析，透传回项目组
        /// </summary>
        /// <returns>回调结果</returns>
        [DHServiceCallback(EventCall.PayBeforeCheck)]
        internal static void PayBeforeCheckRsp(string json)
        {
            DHLog.Debug($"PayBeforeCheckRsp json is->{json}");
            if (string.IsNullOrEmpty(json))
            {
                ULogClient.ReportError(
                    ULogClient.TagPay,
                    "PayBeforeCheckRsp","PayBeforeCheck failed,jsonArgs is null");
                Instance.payService.AntiAddictionListener?.OnPayBeforeCheckFailed("Native json is null");
                return;
            }
            
            var checkInfo =
                EventNativeHelper.ParseConfig<Dictionary<string,object>>(json, out int statusCode, out string message);
            switch (statusCode)
            {
                case NativeErrorCode.CODE_SUCCEED:
                    Instance.payService.AntiAddictionListener?.OnPayBeforeCheckSuccess($"checkInfo->{checkInfo},Msg->{message}");
                    //支付流程
                    Instance.UsdkNativePay(StoreProductId, (int) ProductType, AcountIdMD5, OrderId, PlatformInfo, "", Price);
                    break;
                case NativeErrorCode.CODE_FAILED:
                    ULogClient.ReportWarning(
                        ULogClient.TagPay,
                        "PayBeforeCheckRsp",$"PayBeforeCheck CODE_FAILED,Msg->{message}");
                    //支付失败回调释放
                    Instance.PayFailed(PayFailReason.UserCancel, "PayBeforeCheck failed", StoreProductId);
                    Instance.payService.AntiAddictionListener?.OnPayBeforeCheckFailed(message);
                    break;
            }

        }

        public string GetLocalizedTitle(string productId)
        {
            var product = Products.GetProduct(productId);
            if (product == null)
            {
                return "";
            }

            if (product.Metadata == null)
            {
                return "";
            }

            return product.Metadata.LocalizedTitle;
        }

        public string GetLocalizedDescription(string productId)
        {
            var product = Products.GetProduct(productId);
            if (product?.Metadata == null)
            {
                return "";
            }

            return product.Metadata.LocalizedDescription;
        }

        public string GetLocalizedPriceString(string productId)
        {
            var product = Products.GetProduct(productId);
            if (product?.Metadata == null)
            {
                return "";
            }

            return product.Metadata.LocalizedPriceString;
        }

        public string GetPriceCurrencyCode(string productId)
        {
            var product = Products.GetProduct(productId);
            if (product?.Metadata == null)
            {
                return "";
            }

            return product.Metadata.ISOCurrencyCode;
        }
        
        public decimal GetLocalizedPrice(string productId)
        {
            var product = Products.GetProduct(productId);
            if (product?.Metadata == null)
            {
                return 0;
            }

            return product.Metadata.LocalizedPrice;
        }
        
        /// <summary>
        /// 支付成功
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="productId"></param>
        private void PaySuccess(string orderId, string productId)
        {
            DHLog.Debug($"PaySuccess orderId->{orderId},productId->{productId},CurPayProductId->{CurPayProductId}");
            //置空交易物品
            if (productId.Equals(CurPayProductId))
            {
                CurPayProductId = string.Empty;
            }
            PayEventArgs payEventArgs = new PayEventArgs
            {
                ProductId = productId,
                OrderId = orderId
            };
            //传递回项目组
            Instance.payService.Listener.ProcessPurchase(payEventArgs);
        }
        
        /// <summary>
        /// 支付失败
        /// </summary>
        /// <param name="reason"></param>
        /// <param name="errorMsg"></param>
        /// <param name="productId"></param>
        private void PayFailed(PayFailReason reason, string errorMsg, string productId)
        {
            DHLog.Debug($"PayFailed CurPayProductId->{CurPayProductId}");
            if (productId.Equals(CurPayProductId))
            {
                //置空交易物品
                CurPayProductId = string.Empty;
            }

            Instance.payService.Listener.OnPurchaseFailed(reason, errorMsg, productId);
        }

        /// <summary>
        /// 国内渠道原生支付回调
        /// </summary>
        /// <param name="jsonArgs"></param>
        public void OnNativePay(string jsonArgs)
        {
            //国内渠道支付成功处理回调
            DHLog.Debug($"OnNativePay, JsonArgs = {jsonArgs}");
            
            var payInfo =
                EventNativeHelper.ParseConfig<Dictionary<string,object>>(jsonArgs, out int statusCode, out string message);
            
            string productId = payInfo.ReadValue<string>("productId");
            string orderId = payInfo.ReadValue<string>("orderId");
            if (string.IsNullOrEmpty(productId))
            {
                ULogClient.ReportError(
                    ULogClient.TagPay,
                    nameof(OnNativePay),$"Domestic invalidProductId,jsonArgs is->{jsonArgs}");
                PayFailed(PayFailReason.InvalidProductId, "Not have productId", productId);
                return;
            }
            if (string.IsNullOrEmpty(orderId))
            {
                ULogClient.ReportError(
                    ULogClient.TagPay,
                    nameof(OnNativePay),$"Domestic invalidProductId,jsonArgs is->{jsonArgs}");
                PayFailed(PayFailReason.InvalidOrderInfo, "Not have orderId", orderId);
                return;
            }
            //原生层返回的错误码
            switch (statusCode)
            {
                case NativeErrorCode.CODE_SUCCEED:
                {
                    ULogClient.ReportInfo(
                        ULogClient.TagPay,
                        nameof(OnNativePay),$"Domestic pay success;jsonArgs is->{jsonArgs},errormes->{message}");
                    //透传给项目组
                    PaySuccess(orderId, productId);
                    break;
                }
                case NativeErrorCode.CODE_CANCEL:
                {
                    ULogClient.ReportInfo(
                        ULogClient.TagPay,
                        nameof(OnNativePay),$"Domestic nativepay failed CODE_CANCEL,statusCode->{statusCode},errormes->{message}");
                    PayFailed(PayFailReason.UserCancel, message, productId);
                    break;
                }
                case NativeErrorCode.CODE_FAILED:
                {
                    ULogClient.ReportError(
                        ULogClient.TagPay,
                        nameof(OnNativePay),$"Domestic nativepay failed CODE_FAILED,statusCode->{statusCode},errormes->{message}");
                    PayFailed(PayFailReason.NativePayFailed, message, productId);
                    break;
                }
                default:
                {
                    ULogClient.ReportError(
                        ULogClient.TagPay,
                        nameof(OnNativePay),$"Domestic nativepay failed with unhandled code,statusCode->{statusCode},errormes->{message}");
                    PayFailed(PayFailReason.NativePayFailed, message, productId);
                    break;
                }
            }
            
        }

        public void OpenStore()
        {
            throw new NotImplementedException();
        }
    }
}