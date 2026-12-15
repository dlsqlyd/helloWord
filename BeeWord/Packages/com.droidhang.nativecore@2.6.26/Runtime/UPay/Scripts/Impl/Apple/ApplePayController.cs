using System;
using System.Collections;
using System.Collections.Generic;
using DH.Foundations.Event;
using DH.NativeCore.Google;
using DH.NativeCore.Platform;
using DHFramework;
using DHFramework.Json;
using Facebook.MiniJSON;
using UnityEngine;
using UnityEngine.Networking;

namespace DH.NativeCore.Apple
{
    [ClassRegist]
    internal sealed class ApplePayController : IPayController,IPayStore, IDisposable, IApplePayExtension , IQueryProductDetails
    {
        private const int VerifyPayOrderTimeout = 30;
        private const int VerifyTransactionFailWaitCount = 5;
        private const int MaxFailTryCount = 3;
        
        private class AppleStatusCode
        {
            public const int Success = 0;
            public const int Failed = -1;
            public const int UserCancel = 1;
        }
        
        private enum  VerifyTransactionItemState
        {
            None,
            Verify,
            Countdown,
        }

        private class VerifyTransactionItem
        {
            public string OrderId { get; set; }
            
            public string PlatformOrderId { get; set; }
            
            public string StoreProductId { get; set; }
            
            public long PurchaseTime { get; set; }
            
            public string PurchaseReceipt { get; set; }
            
            public int PurchaseState { get; set; }
            
            /// <summary>
            /// 验证重试的次数，最大MaxFailTryCount
            /// </summary>
            public int TryCount{ get; set; }

            public VerifyTransactionItemState ItemState { get; set; }

            public VerifyTransactionItem(int tryCount)
            {
                TryCount = tryCount;
                ItemState = VerifyTransactionItemState.None;
            }
        }
        
        private sealed class ProductInfo
        {
            public string storeSpecificId;
            public Dictionary<string,object> metadata;
        }

        /// <summary>
        /// 所有项目内的Product集合
        /// </summary>
        private ProductCollection productCollection;
        
        private PayService service;
        
        /// <summary>
        /// 当前调用支付的商品Id
        /// </summary>
        private string curPayProductId = string.Empty;
        
        /// <summary>
        /// 当前正在验证的交易订单
        /// </summary>
        private VerifyTransactionItem curVerifyTransactionItem = null;
        
        /// <summary>
        /// 出现订单验证失败，进行下一条订单验证的间隔帧数
        /// </summary>
        private int waitCounter;
        
        /// <summary>
        /// UPayServer验证交易订单时的超时任务，默认VerifyPayOrderTimeout = 30s
        /// </summary>
        private IEnumerator timeoutTask;
        
        public ProductCollection Products => productCollection;
        
        /// <summary>
        /// Store是否已经初始化
        /// </summary>
        public bool IsInitialize { get; private set; }

        /// <summary>
        /// Player 是否已经初始化
        /// </summary>
        public bool IsInitializePlayer { get; private set; }
        
        #region Instance
        
        public static ApplePayController Instance => Nested.instance;

        private static class Nested
        {
            internal static readonly ApplePayController instance = new ApplePayController();
            
            static Nested()
            {
                
            }
        }
        
        #endregion

        private ApplePayController()
        {
            IsInitialize = false;
            IsInitializePlayer = false;
        }


        public void StartPay(string orderId, string productId)
        {
            var targetProduct = productCollection.GetProduct(productId);
            if (targetProduct == null)
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "StartPay",$"targetProduct is null. orderId->{orderId},productId->{productId}");
                service.Listener.OnPurchaseFailed(PayFailReason.InvalidProductId, "Invalid product Id", productId);
                return;
            }

            if (!string.IsNullOrEmpty(curPayProductId))
            {
                Log.ULogClient.ReportWarning(
                    Log.ULogClient.TagPay,
                    "StartPay",$"Other product paying. orderId->{orderId},productId->{productId}");
                service.Listener.OnPurchaseFailed(PayFailReason.OtherProductPaying,"Other product paying", productId);
                return;
            }


            if (!IsInitialize)
            {
                Log.ULogClient.ReportWarning(
                    Log.ULogClient.TagPay,
                    "StartPay",
                    $"Invalid initialize status. orderId->{orderId},productId->{productId}");
                service.Listener.OnPurchaseFailed(PayFailReason.InitializeFailed,
                    "Invalid initialize status", productId);
                return;
            }

            if (!IsInitializePlayer)
            {
                Log.ULogClient.ReportWarning(
                    Log.ULogClient.TagPay,
                    "StartPay",
                    $"Invalid initialize player status. orderId->{orderId},productId->{productId}");
                service.Listener.OnPurchaseFailed(PayFailReason.InitializeFailed,"Invalid initialize player status", productId);
                return;
            }
            // clear by pay failed or pay success 
            curPayProductId = productId;
            var productInfo = targetProduct.ProductDefinition;
            int price = (int)(productInfo.Price * 100);
            StartPayNative(productInfo.StoreSpecificId, productInfo.ProductType, price, orderId, "");
        }

        public void Dispose()
        {
            DHLog.Debug("ApplePlayController Dispose!!!");

            IsInitialize = false;
            IsInitializePlayer = false;
        }

        #region IPayStore
        public void Initialize(PayService service)
        {
            //重置状态，项目有可能会重复调用，重复设置参数
            IsInitialize = false;
            IsInitializePlayer = false;
            
            List<string> productIds = new List<string>();
            
            productCollection = new ProductCollection();
            this.service = service;

            for (int i = 0; i < service.Builder.Products.Count; i++)
            {
                productCollection.AddProduct(service.Builder.Products[i]);
                productIds.Add(service.Builder.Products[i].ProductDefinition.StoreSpecificId);
            }
            
            // foreach (var definition in service.Builder.ProductDic)
            // {
            //     productCollection.AddProduct(definition.Value);
            //     
            //     productIds.Add(definition.Value.StoreSpecificId);
            // }

            //get all product info
            ApplePayNativeInterface.RequestProducts(productIds);
        }

        public void InitializePlayer()
        {
            IsInitializePlayer = true;
        }

        /// <summary>
        /// iOS开始支付
        /// </summary>
        /// <param name="storeProductId"></param>
        /// <param name="productType"></param>
        /// <param name="price"></param>
        /// <param name="orderId"></param>
        /// <param name="platformInfo"></param>
        public void StartPayNative(string storeProductId, ProductType productType, int price, string orderId, string platformInfo)
        {
            EventServiceCall.NativeCallFuncWithCallback(EventCall.ShowLoading);
            Config.PayInfo payInfo = new Config.PayInfo()
            {
                store_product_id = storeProductId,
                product_type = (int)productType,
                order_id = orderId,
                platform_info = platformInfo,
                price = price.ToString(),
            };
            EventServiceCall.NativeCallFuncWithCallback(EventCall.Pay,DHUtility.Json.ToJson(payInfo));
        }

        /// <summary>
        ///  Native Pay的回调函数，不需要额外注册，事件系统根据Attribute自动化注册
        /// </summary>
        /// <param name="jsonArgs"></param>
#if UNITY_IOS 
        [DHServiceCallback(EventCallback.ApplePay.OnNativePay)]
#endif
        private static void OnNativePayCallback(string jsonArgs)
        {
            if(Instance == null || Instance.productCollection == null)
            {
                DHLog.Warning("OnNativePayCallback too early,iap controller did not initialize yet");
                return;
            }

            DHLog.Debug($"OnNativePay, JsonArgs = {jsonArgs}");
            var result =
                EventNativeHelper.ParseConfig<Config.ApplePayResult>(jsonArgs, out int statusCode, out string message);
            if (string.IsNullOrEmpty(jsonArgs))
            {
                Log.ULogClient.ReportFatal( Log.ULogClient.TagPay,
                    "OnNativePay","Native pay args is null");
                Instance.PayFailed(PayFailReason.NativePayFailed , "Native pay args is null.", Instance.curPayProductId);
                return;
            }
            
            string storeId = result.productId;
            var productItem = Instance.productCollection.GetProductByStoreId(storeId);
            var productId = productItem.ProductDefinition.ProductId;
            if (statusCode != AppleStatusCode.Success)
            {
                if (statusCode == AppleStatusCode.UserCancel)
                {
                    Log.ULogClient.ReportInfo(Log.ULogClient.TagPay,
                        "OnNativePay", $"Apple pay cancel");
                    Instance.PayFailed(PayFailReason.UserCancel, $"Apple pay cancel, {statusCode}",
                        productId);
                }
                else
                {
                    Log.ULogClient.ReportError(Log.ULogClient.TagPay,
                        "OnNativePay", $"Apple pay failed,jsonArgs is:{jsonArgs}");
                    Instance.PayFailed(PayFailReason.NativePayFailed, $"Apple pay failed, {statusCode}",
                        productId);
                }
                return;
            }

            Log.ULogClient.ReportInfo(Log.ULogClient.TagPay,
                "OnNativePay", $"Native pay success,jsonArgs is {jsonArgs}");
            
            //pending verify
            Instance.ChooseNextVerifyTransactionItem();
        }

        public void QueryPendingTransaction()
        {
            var count = ApplePayNativeInterface.CheckPendingTransactionsCount();
            if (count < 1)
            {
                return;
            }

            ApplePayNativeInterface.DequeuePendingTransactionItem();
        }

        public void ConsumeTransaction(string transactionId)
        {
            ConsumeTransaction(transactionId, false);
        }
        
        private void ConsumeTransaction(string transactionId, bool noCallback)
        {
            ApplePayNativeInterface.FinishTransaction(transactionId, noCallback);
        }

        public void UpdateStore()
        {
            if (!IsInitialize || !IsInitializePlayer)
            {
                return;
            }
            
            if (curVerifyTransactionItem != null)
            {
                //间隔时间
                if (waitCounter > 0)
                {   
                    waitCounter--;
                }

                if (curVerifyTransactionItem.ItemState == VerifyTransactionItemState.Countdown
                    && waitCounter <= 0)
                {
                    DHLog.Debug("Try verify order again.");
                    
                    //again
                    curVerifyTransactionItem.TryCount++;
                    Log.ULogClient.ReportInfo(
                        Log.ULogClient.TagPay,
                        "RetryVerifyPayOrder",
                        $"OrderId:{curVerifyTransactionItem.OrderId},TryCount:{curVerifyTransactionItem.TryCount},PlatformOrderId:{curVerifyTransactionItem.PlatformOrderId}");
                    VerifyPayOrder();
                }
                
                return;
            }
            
            if (ApplePayNativeInterface.CheckPendingTransactionsCount() < 1)
            {
                return;
            }

            ChooseNextVerifyTransactionItem();
        }

        public void PauseStore()
        {
            
        }

        public void ResumeStore()
        {
            if (IsInitialize && IsInitializePlayer)
            {
                ApplePayNativeInterface.RetryVerifyCacheRemovePendingTransactions();
            }
        }

        private void ChooseNextVerifyTransactionItem()
        {
            DHLog.Debug("ChooseNextVerifyTransactionItem");
            
            if (curVerifyTransactionItem != null)
            {
                DHLog.Debug("curVerifyTransactionItem != null");
                Log.ULogClient.ReportInfo(
                    Log.ULogClient.TagPay,
                    "ChooseNextVerifyTransactionItem",
                    "curVerifyTransactionItem not be null");
                return;
            }
            
            var amount = ApplePayNativeInterface.CheckPendingTransactionsCount();
            if (amount < 1)
            {
                return;
            }

            string transactionJson = ApplePayNativeInterface.DequeuePendingTransactionItem();
            if (string.IsNullOrEmpty(transactionJson))
            {
                DHLog.Debug("string.IsNullOrEmpty(transactionJson)");
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "ChooseNextVerifyTransactionItem",
                    "Empty transactionJson");
                return;
            }
            
            DHLog.Debug("transactionJson : " + transactionJson);

            var transactionObj = Json.Deserialize(transactionJson) as Dictionary<string, object>;
            if (transactionObj == null)
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "ChooseNextVerifyTransactionItem",
                    "Deserialize transactionObj failed");
                return;
            }
            
            curVerifyTransactionItem = new VerifyTransactionItem(0);
            curVerifyTransactionItem.OrderId = transactionObj.ReadValue<string>("orderId");
            curVerifyTransactionItem.PurchaseReceipt = EventServiceCall.NativeCallWithReturn(EventCall.ReceiptInfo);
            curVerifyTransactionItem.PurchaseState = (int)transactionObj.ReadValue<long>("transactionState");
            curVerifyTransactionItem.PurchaseTime = transactionObj.ReadValue<long>("purchaseTime");
            curVerifyTransactionItem.PlatformOrderId = transactionObj.ReadValue<string>("transactionId");
            curVerifyTransactionItem.StoreProductId = transactionObj.ReadValue<string>("productId");
            
            VerifyPayOrder();
        }
        
        /// <summary>
        /// 验证当前订单失败，再次尝试
        /// </summary>
        private void VerifyCurTransactionItemFailed()
        {
            if (curVerifyTransactionItem == null)
            {
                DHLog.Debug("VerifyCurTransactionItemFailed : curVerifyTransactionItem == null");
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "VerifyCurTransactionItemFailed",
                    "curVerifyTransactionItem is null");
                return;
            }

            if (curVerifyTransactionItem.TryCount >= MaxFailTryCount)
            {
                ApplePayNativeInterface.RemovePendingTransactionItem(curVerifyTransactionItem.PlatformOrderId, true);
                Log.ULogClient.ReportWarning(
                    Log.ULogClient.TagPay,
                    "VerifyCurTransactionItemFailed",      
                    $"reach max try count;StoreProductId : {curVerifyTransactionItem.StoreProductId} OrderId:{curVerifyTransactionItem.OrderId}");
                DHLog.Debug("Max failed try count is max..");
                StorePayFailed(curVerifyTransactionItem.StoreProductId);
                curVerifyTransactionItem = null;
                return;
            }

            curVerifyTransactionItem.ItemState = VerifyTransactionItemState.Countdown;
            waitCounter = VerifyTransactionFailWaitCount;
            DHLog.Debug("VerifyCurTransactionItemFailed : curVerifyTransactionItem == null");
        }
        
        #endregion 

        #region Native Method

        

        #endregion

        #region Apple Callback

#if UNITY_IOS 
        [DHServiceCallback(EventCallback.ApplePay.OnTransactionsRestored)]
#endif
        private static void OnRestore(string json)
        {
            DHLog.Debug($"OnTransactionsRestored {json}");
        }

#if UNITY_IOS    
        [DHServiceCallback(EventCall.PayQueryProductDetails)]
#endif
        private static void OnProductsRetrieved(string json)
        {
            var result = EventNativeHelper.ParseConfig<Config.PayQueryProductDetailsByData>(json,out int code,out string message);
            if (code != AppleStatusCode.Success)
            {
                DHLog.Debug("OnProductsRetrieved failed...");
                Log.ULogClient.ReportWarning(
                    Log.ULogClient.TagPay,
                    "OnProductsRetrieved", 
                    $"Retrieve apple product failed");
                return;
            }

            var productList = result.products;
            
            foreach (var productJson in productList)
            {
                var productInfo = DHUtility.Json.ToObject<ProductInfo>(productJson);

                string storeSpecificId = productInfo.storeSpecificId;
                var metaDataInfo = productInfo.metadata;
                var localizedPrice = metaDataInfo.ReadValue<object>("localizedPrice");
                decimal localizedPriceDecimal = 0;
                if (localizedPrice is long)
                {
                    localizedPriceDecimal = (long) localizedPrice;
                }
                else if (localizedPrice is double)
                {
                    localizedPriceDecimal = new decimal((double) localizedPrice);
                }
                else
                {
                    DHLog.Debug($"localizedPriceDecimal type mismatch {localizedPrice.GetType()}");
                    try
                    {
                        localizedPriceDecimal = Convert.ToDecimal(localizedPrice);
                    }
                    catch (Exception e)
                    {
                        Log.ULogClient.ReportFatal( Log.ULogClient.TagPay,
                            "OnProductsRetrieved",$"Convert localized price failed with exception {e}");
                    }
                }

                var isoCurrencyCode = metaDataInfo.ReadValue<string>("isoCurrencyCode");
                var localizedPriceString = metaDataInfo.ReadValue<string>("localizedPriceString");
                var localizedTitle = metaDataInfo.ReadValue<string>("localizedTitle");
                var localizedDescription = metaDataInfo.ReadValue<string>("localizedDescription");

                var productItem = Instance.productCollection.GetProductByStoreId(storeSpecificId);
                productItem.Metadata = new ProductMetadata();
                productItem.Metadata.LocalizedTitle = localizedTitle;
                productItem.Metadata.LocalizedDescription = localizedDescription;
                productItem.Metadata.LocalizedPriceString = localizedPriceString;
                productItem.Metadata.LocalizedPrice = localizedPriceDecimal;
                productItem.Metadata.ISOCurrencyCode = isoCurrencyCode;
            }

            Instance.IsInitialize = true;
            
            Instance.service.Listener.OnInitialized(Instance, Instance);
        }

#if UNITY_IOS 
        [DHServiceCallback(EventCallback.ApplePay.OnProductPurchaseDeferred)]
#endif
        private static void OnProductPurchaseDeferred(string jsonArgs)
        {
            Log.ULogClient.ReportInfo(Log.ULogClient.TagPay,
                "OnProductPurchaseDeferred", $"Apple pay purchase deferred,jsonArgs is:{jsonArgs}");
            DHLog.Debug($"OnProductPurchaseDeferred : {jsonArgs}");
        }

        /// <summary>
        /// iOS支付成功回调
        /// </summary>
        /// <param name="jsonArgs"></param>
#if UNITY_IOS 
        [DHServiceCallback(EventCall.ConsumeProduct)]
#endif
        private static void OnNativeFinishTransaction(string jsonArgs)
        {
            DHLog.Debug($"OnNativeConsumeProduct, JsonArgs = {jsonArgs}");
            if (string.IsNullOrEmpty(jsonArgs))
            {
                //need retry
                Log.ULogClient.ReportError( Log.ULogClient.TagPay,
                    "OnNativeFinishTransaction","Apple finish transaction failed");
                return;
            }

            var curVerifyTransactionItem = Instance.curVerifyTransactionItem;
            var targetProduct = Instance.productCollection.GetProductByStoreId(curVerifyTransactionItem.StoreProductId);
            Log.ULogClient.ReportInfo(
                Log.ULogClient.TagPay,
                "OnNativeFinishTransaction",
                $"finish success,json args is {jsonArgs},orderId {curVerifyTransactionItem.OrderId},productId {targetProduct.ProductDefinition.ProductId}");

            Instance.PaySuccess(curVerifyTransactionItem.OrderId, targetProduct.ProductDefinition.ProductId);

            DHLog.Debug($"OnNativeConsumeProduct, {curVerifyTransactionItem.StoreProductId}");

            Instance.curVerifyTransactionItem = null;
        }

        #endregion
        
        private void PaySuccess(string orderId, string productId)
        {
            PayEventArgs payEventArgs = new PayEventArgs
            {
                ProductId = productId, 
                OrderId = orderId
            };
            
            service.Listener.ProcessPurchase(payEventArgs);

            if (productId == curPayProductId)
            {
                curPayProductId = string.Empty;
            }
            
            EventServiceCall.NativeCallFuncWithCallback(EventCall.HideLoading);
        }

        /// <summary>
        /// iOS支付失败回调
        /// </summary>
        /// <param name="reason"></param>
        /// <param name="errorMsg"></param>
        /// <param name="productId"></param>
        private void PayFailed(PayFailReason reason, string errorMsg, string productId)
        {
            if (productId == curPayProductId)
            {
                Log.ULogClient.ReportWarning(
                    Log.ULogClient.TagPay,
                    "PayFailed", 
                    $"reason->{reason},errorMsg->{errorMsg},productId->{productId}");
                service.Listener.OnPurchaseFailed(reason, errorMsg, productId);
                curPayProductId = string.Empty;
            }
            
            EventServiceCall.NativeCallFuncWithCallback(EventCall.HideLoading);
        }
        
        private void StorePayFailed(string storeProductId)
        {
            if (string.IsNullOrEmpty(storeProductId))
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "PayFailed", "storeProductId is null");
                return;
            }
            
            var productData = productCollection.GetProductByStoreId(storeProductId);
            var productId = productData.ProductDefinition.ProductId;

            PayFailed(PayFailReason.VerifyOrderIdFailed, "Verify order failed.", productId);
        }

        #region UPayServer

        private void VerifyPayOrder()
        {
            if (curVerifyTransactionItem == null)
            {
                Log.ULogClient.ReportFatal(
                    Log.ULogClient.TagPay,
                    "VerifyOrder", $"curVerifyTransactionItem is null");
            }
            
            DHLog.Debug($"Verify Pay Order, {curVerifyTransactionItem.PlatformOrderId}, {curVerifyTransactionItem.StoreProductId}, {curVerifyTransactionItem.PurchaseState}");

            curVerifyTransactionItem.ItemState = VerifyTransactionItemState.Verify;
            
            StartVerifyPayOrderTimeout();
            
            var dhAccountId = service.Builder.AccountId;
            var roleId = service.Builder.RoleId;
            string orderId = curVerifyTransactionItem.OrderId;
            string receiptData = curVerifyTransactionItem.PurchaseReceipt;

            Dictionary<string, object> checkPayment = new Dictionary<string, object>();
            checkPayment[UPayConstant.VerifyOrder_OrderId] = orderId;
            checkPayment[UPayConstant.VerifyOrder_Package] = Usdk.GetUsdkId();
            checkPayment[UPayConstant.VerifyOrder_Plat] = UPay.GetPayPlatformName();
            checkPayment[UPayConstant.VerifyOrder_StoreId] = curVerifyTransactionItem.StoreProductId;
            checkPayment[UPayConstant.VerifyOrder_Account] = dhAccountId.ToString();
            checkPayment[UPayConstant.VerifyOrder_UId] = roleId;
            checkPayment[UPayConstant.VerifyOrder_SId] = service.Builder.ServerId;
            checkPayment[UPayConstant.VerifyOrder_DeviceId] = DeviceUtility.GetShuMeiDroidHangIDInternal();
            checkPayment[UPayConstant.VerifyOrder_Token] = curVerifyTransactionItem.PlatformOrderId;//thirdToken;
            checkPayment[UPayConstant.VerifyOrder_ReceiptData] = receiptData;
            checkPayment[UPayConstant.VerifyOrder_OrderCreate] = false;
            if (string.IsNullOrEmpty(orderId))
            {
                checkPayment[UPayConstant.VerifyOrder_OrderCreate] = true;
            }

            var productData = productCollection.GetProductByStoreId(curVerifyTransactionItem.StoreProductId);
            //convert ProductType to pay_type
            checkPayment[UPayConstant.VerifyOrder_PayType] = UPay.PayType_InApp;
            if (productData.ProductDefinition.ProductType == ProductType.Subscription)
            {
                checkPayment[UPayConstant.VerifyOrder_PayType] = UPay.PayType_Subs;
            }

            checkPayment[UPayConstant.VerifyOrder_PayPrice] = productData.ProductDefinition.Price.ToString();
            string checkPaymentJson = Json.Serialize(checkPayment);
            
            var baseUrl = service.PayServerUrl;
            service.HttpPost($"{baseUrl}/{UPay.VerifyOrderInterfece}/ios", checkPaymentJson, OnVerifyPayOrderComplete, OnVerifyPayOrderError);
            //单独处理，给Log的不需要receiptData
            {
                checkPayment.Remove(UPayConstant.VerifyOrder_DeviceId);
                checkPayment.Remove(UPayConstant.VerifyOrder_ReceiptData);
                string logJson = Json.Serialize(checkPayment);
                Log.ULogClient.ReportInfo(
                    Log.ULogClient.TagPay,
                    "VerifyOrder",$"Apple check payment json {logJson}");
            }
        }

        private void OnVerifyPayOrderComplete(UnityWebRequest request)
        {
            DHLog.Debug($"OnVerifyPayOrderComplete");

            StopVerifyPayOrderTimeout();
            
            if (request.isHttpError)
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "VerifyOrder",
                    $"Request http error {request.error}");
                //failed
                VerifyCurTransactionItemFailed();
                DHLog.Debug($"OnVerifyPayOrderComplete， isHttpError, {request.downloadHandler.text}");
                return;
            }

            if (request.isNetworkError)
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "VerifyOrder",
                    $"Request network error {request.error}");
                //failed
                VerifyCurTransactionItemFailed();
                DHLog.Debug($"OnVerifyPayOrderComplete， isNetworkError, {request.downloadHandler.text}");
                return;
            }
            
            string responseJson = request.downloadHandler.text;
            DHLog.Debug($"OnVerifyPayOrderComplete : {responseJson}");
            
            var responseArgs = Json.Deserialize(responseJson) as Dictionary<string, object>;
            var errorCode = responseArgs.ReadValue<long>(UPayConstant.VerifyOrderRsp_Code);

            //如果验证订单错误并且错误码不是已完成订单，不消耗，等待下次启动处理
            if (errorCode != UPayConstant.VerifyPayOrder_OK 
                && errorCode != UPayConstant.VerifyPayOrder_AlreadyFinish)
            {
                var errorMsg = responseArgs.ReadValue<string>(UPayConstant.VerifyOrderRsp_ErrMsg);
                errorMsg = $"{errorCode}, {errorMsg}";
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "VerifyOrder",$"PayOrder was failed, errorMsg was:{errorMsg}");
                DHLog.Debug($"OnVerifyPayOrderComplete failed: {errorMsg}");
                
                var failedProduct = productCollection.GetProductByStoreId(curVerifyTransactionItem.StoreProductId);
                var failedProductId = failedProduct?.ProductDefinition.ProductId;
                
                ///特殊状态码，如果出现此状态码，直接消耗订单，不做其他处理
                if (errorCode == UPayConstant.VerifyPayOrder_FailedAndFinish)
                {
                    Log.ULogClient.ReportInfo(
                        Log.ULogClient.TagPay,
                        "VerifyOrder",
                        $"PayOrder is consuming, responseJson was:{responseJson}");
                    ConsumeTransaction(curVerifyTransactionItem.PlatformOrderId, true);
                    ApplePayNativeInterface.RemovePendingTransactionItem(curVerifyTransactionItem.PlatformOrderId, false);
                    PayFailed(PayFailReason.InvalidOrderInfo, errorMsg, failedProductId);
                }
                else
                {
                    Log.ULogClient.ReportErrorWithCode(
                        Log.ULogClient.TagPay, "VerifyOder", "206",
                        $"apple verify pay order error , PayOrder is not consume state, responseJson was:{responseJson}");
                    ApplePayNativeInterface.RemovePendingTransactionItem(curVerifyTransactionItem.PlatformOrderId, true);
                    PayFailed(PayFailReason.VerifyOrderIdFailed, errorMsg, failedProductId);
                }
                
                curVerifyTransactionItem = null;
                
                return;
            }
            
            var orderId = responseArgs.ReadValue<string>(UPayConstant.VerifyOrderRsp_OrderId);
            if (string.IsNullOrEmpty(curVerifyTransactionItem.OrderId))
            {
                curVerifyTransactionItem.OrderId = orderId;
            }
            
            Log.ULogClient.ReportInfo(Log.ULogClient.TagPay, "VerifyOder","Verify success");
            
            ConsumeTransaction(curVerifyTransactionItem.PlatformOrderId, false);
        }

        private void OnVerifyPayOrderError(UnityWebRequest request)
        {
            StopVerifyPayOrderTimeout();
            Log.ULogClient.ReportError(Log.ULogClient.TagPay,"VerifyOder",
                $"Network error {request.error}");
            VerifyCurTransactionItemFailed();
            DHLog.Debug($"OnVerifyPayOrderError");
        }
        
        private void StartVerifyPayOrderTimeout()
        {
            if (timeoutTask != null)
            {
                Log.ULogClient.ReportWarning(Log.ULogClient.TagPay,
                    "VerifyOrder",
                    "VerifyOrder in invalid state");
                service.StopTimeoutTask(timeoutTask);
                timeoutTask = null;
                return;
            }
            
            timeoutTask = service.CreateTimeoutTask(VerifyPayOrderTimeout, OnVerifyPayOrderTimeout);
            service.StartTimeoutTask(timeoutTask);
        }

        private void StopVerifyPayOrderTimeout()
        {
            if (timeoutTask != null)
            {
                service.StopTimeoutTask(timeoutTask);
            }
            
            timeoutTask = null;
        }

        private void OnVerifyPayOrderTimeout()
        {
            DHLog.Debug("OnVerifyPayOrderTimeout..");

            StopVerifyPayOrderTimeout();
            
            Log.ULogClient.ReportError(
                Log.ULogClient.TagPay,
                "VerifyOrder",
                "OnVerifyPayOrder timeout");
            
            VerifyCurTransactionItemFailed();
        }

        #endregion
        
        #region IApplePayExtension
        
        public string GetLocalizedTitle(string productId)
        {
            var product = productCollection.GetProduct(productId);

            if (product?.Metadata == null)
            {
                return "";
            }
            
            return product.Metadata.LocalizedTitle;
        }

        public string GetLocalizedDescription(string productId)
        {
            var product = productCollection.GetProduct(productId);

            if (product?.Metadata == null)
            {
                return "";
            }
            
            return product.Metadata.LocalizedDescription;
        }

        public string GetLocalizedPriceString(string productId)
        {
            var product = productCollection.GetProduct(productId);
            if (product?.Metadata == null)
            {
                return "";
            }
            
            return product.Metadata.LocalizedPriceString;
        }

        public string GetPriceCurrencyCode(string productId)
        {
            var product = productCollection.GetProduct(productId);
            if (product?.Metadata == null)
            {
                return "";
            }
            
            return product.Metadata.ISOCurrencyCode;
        }
        
        public decimal GetLocalizedPrice(string productId)
        {
            DHLog.Debug($"productId->{productId},collection->{DHUtility.Json.ToJson(productCollection)}");
            var product = productCollection.GetProduct(productId);
            DHLog.Debug($"product->{product}");
            if (product?.Metadata == null)
            {
                return 0;
            }

            DHLog.Debug($"price->{product.Metadata.LocalizedPrice}");
            return product.Metadata.LocalizedPrice;
        }
        
        #endregion

        public void QueryProductDetails()
        {
            
        }

        public void OpenStore()
        {
            throw new NotImplementedException();
        }
    }
}
