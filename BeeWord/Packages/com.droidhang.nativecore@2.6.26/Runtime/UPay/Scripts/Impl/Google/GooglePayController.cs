using System;
using System.Collections;
using System.Collections.Generic;
using DH.Foundations.Event;
using DH.Log;
using DH.NativeCore.Platform;
using DHFramework;
using DHFramework.Json;
using Facebook.MiniJSON;
using UnityEngine;
using UnityEngine.Networking;

namespace DH.NativeCore.Google
{
    /// <summary>
    /// Google平台支付类，包含所有的Google支付逻辑；详细设计文档：https://ywac8kumh6.feishu.cn/docs/doccnPHl8UO0yqnR2i5hAsATRQc
    /// 在初始化完成后 和 游戏暂停后恢复，都会拉起查询QueryPendingTransaction()接口
    /// </summary>
    [ClassRegist]
    internal class GooglePayController : IPayController, IGooglePayExtension, IPayStore, IDisposable,
        IPayNativeCallback, IQueryProductDetails

    {
        private const int VerifyPayOrderTimeout = 30;
        private const int VerifyTransactionFailWaitCount = 5;
        private const int MaxFailTryCount = 3;

        class VerifyTransactionItem
        {
            /// <summary>
            /// 需要验证的交易订单
            /// </summary>
            public GPTransactionItem Item { get; private set; }

            /// <summary>
            /// 验证重试的次数，最大MaxFailTryCount
            /// </summary>
            public int TryCount { get; set; }

            public VerifyTransactionItem(GPTransactionItem item, int tryCount)
            {
                Item = item;
                TryCount = tryCount;
            }
        }

        private PayService service;

        /// <summary>
        /// 当前调用支付的商品Id
        /// </summary>
        private string curPayProductId = string.Empty;

        /// <summary>
        /// 等待验证的所有订单集合
        /// </summary>
        private readonly GPTransactionCollection gpTransactionCollection;

        /// <summary>
        /// 前往UPayServer验证订单队列
        /// </summary>
        private readonly Queue<VerifyTransactionItem> pendingVerifyTransactionItems;

        /// <summary>
        /// 当前正在验证的交易订单
        /// </summary>
        private VerifyTransactionItem curVerifyTransactionItem = null;

        /// <summary>
        /// 出现订单验证失败，进行下一条订单验证的间隔帧数
        /// </summary>
        private int waitCounter;

        /// <summary>
        /// 所有项目内的Product集合
        /// </summary>
        private ProductCollection productCollection;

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

        public static GooglePayController Instance => Nested.instance;

        private static class Nested
        {
            internal static readonly GooglePayController instance = new GooglePayController();

            static Nested()
            {
            }
        }

        #endregion

        private GooglePayController()
        {
            pendingVerifyTransactionItems = new Queue<VerifyTransactionItem>();
            gpTransactionCollection = new GPTransactionCollection();
            IsInitialize = false;
            IsInitializePlayer = false;
        }

        public void Dispose()
        {
            DHLog.Debug("GooglePlayController Dispose!!!");

            // service.RemoveNativeMessageHandle("OnNativeInit");
            // service.RemoveNativeMessageHandle("OnNativeQueryProductDetails");
            // service.RemoveNativeMessageHandle("OnNativePay");
            // service.RemoveNativeMessageHandle("OnNativeQueryPendingTransaction");
            // service.RemoveNativeMessageHandle("OnNativeConsumeProduct");

            IsInitialize = false;
            IsInitializePlayer = false;
        }

        private void SetupMessageHandles()
        {
            // service.AddNativeMessageHandle("OnNativeInit", OnNativeInit);
            // service.AddNativeMessageHandle("OnNativeQueryProductDetails", OnNativeQueryProductDetails);
            // service.AddNativeMessageHandle("OnNativePay", OnNativePay);
            // service.AddNativeMessageHandle("OnNativeQueryPendingTransaction", OnNativeQueryPendingTransaction);
            // service.AddNativeMessageHandle("OnNativeConsumeProduct", OnNativeConsumeProduct);
        }

        #region IPayStore

        public void Initialize(PayService service)
        {
            DHLog.Debug($"Google Pay Initialize.");

            //重置状态，项目有可能会重复调用，重复设置参数
            IsInitialize = false;
            IsInitializePlayer = false;

            productCollection = new ProductCollection();
            this.service = service;
            for (int i = 0; i < service.Builder.Products.Count; i++)
            {
                productCollection.AddProduct(service.Builder.Products[i]);
            }
            // foreach (var definition in service.Builder.ProductDic)
            // {
            //     productCollection.AddProduct(definition.Value);
            // }

            SetupMessageHandles();

            //查询商店信息
            //QueryProductDetails();
        }

        public void InitializePlayer()
        {
            IsInitializePlayer = true;
            QueryPendingTransaction();
        }

        /// <summary>
        /// Google开始支付
        /// </summary>
        /// <param name="storeProductId"></param>
        /// <param name="productType"></param>
        /// <param name="price"></param>
        /// <param name="orderId"></param>
        /// <param name="platformInfo"></param>
        public void StartPayNative(string storeProductId, ProductType productType, int price, string orderId,
            string platformInfo)
        {
            string accountId_MD5 = DHUtility.MD5Hash(service.Builder.AccountId.ToString());
            //NativePay(storeProductId, (int) productType, accountId_MD5, orderId, platformInfo, "");
            UsdkNativePay(storeProductId, (int) productType, accountId_MD5, orderId, platformInfo, "");
        }

        public void QueryPendingTransaction()
        {
            NativeQueryPendingTransaction("");
        }

        public void ConsumeTransaction(string purchaseToken)
        {
            DHLog.Debug($"ConsumeTransaction purchaseToken = {purchaseToken}");

            if (!gpTransactionCollection.TryGetValue(purchaseToken, out var transactionItem))
            {
                ULogClient.ReportError(
                    ULogClient.TagPay,
                    "ConsumeTransaction", $"Invalid purchaseToken->{purchaseToken}");
                DHLog.Debug($"ConsumeTransaction, Invalid purchaseToken {purchaseToken}");
                return;
            }

            var storeProductId = transactionItem.StoreProductId;
            var productData = productCollection.GetProductByStoreId(storeProductId);
            int productType = (int) productData.ProductDefinition.ProductType;
            NativeConsumeProduct(purchaseToken, productType);
        }

        /// <summary>
        /// 查询商店信息
        /// </summary>
        public void QueryProductDetails()
        {
            DHLog.Debug("QueryProductDetails Start");

            Config.PayQueryProductDetailsByData payDetails = new Config.PayQueryProductDetailsByData();

            foreach (var product in productCollection)
            {
                payDetails.products.Add(product.Value.ProductDefinition.StoreSpecificId);
            }

            string payDetailsJson = DHUtility.Json.ToJson(payDetails);
            NativeQueryProductDetails(payDetailsJson);
        }

        public void UpdateStore()
        {
            if (curVerifyTransactionItem != null)
            {
                return;
            }

            if (pendingVerifyTransactionItems.Count <= 0)
            {
                return;
            }

            //间隔时间
            if (waitCounter > 0)
            {
                waitCounter--;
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
                QueryPendingTransaction();
            }
        }

        private void ChooseNextVerifyTransactionItem()
        {
            VerifyTransactionItem nextTransactionItem = null;
            while (pendingVerifyTransactionItems.Count > 0)
            {
                nextTransactionItem = pendingVerifyTransactionItems.Dequeue();
                if (nextTransactionItem.TryCount < MaxFailTryCount)
                {
                    break;
                }

                nextTransactionItem = null;
            }

            if (nextTransactionItem == null)
            {
                return;
            }

            curVerifyTransactionItem = nextTransactionItem;
            curVerifyTransactionItem.TryCount++;
            VerifyPayOrder(curVerifyTransactionItem.Item);
        }

        private void GPTransactionCollectionRemoveItem(GPTransactionItem item)
        {
            if (item == null)
            {
                return;
            }

            gpTransactionCollection.Remove(item.PurchaseToken);
        }

        /// <summary>
        /// 已完成当前验证的订单，继续下一个
        /// </summary>
        private void NextVerifyTransactionItem()
        {
            curVerifyTransactionItem = null;
            waitCounter = 0;
        }

        /// <summary>
        /// 验证当前订单失败，再次尝试
        /// </summary>
        private void VerifyCurTransactionItemFailed()
        {
            waitCounter = VerifyTransactionFailWaitCount;
            if (curVerifyTransactionItem == null)
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "VerifyCurTransactionItemFailed", "curVerifyTransactionItem is null");
                return;
            }

            if (curVerifyTransactionItem.TryCount < MaxFailTryCount)
            {
                pendingVerifyTransactionItems.Enqueue(curVerifyTransactionItem);
            }
            else
            {
                PayFailed(curVerifyTransactionItem.Item);
                GPTransactionCollectionRemoveItem(curVerifyTransactionItem.Item);

                DHLog.Debug("Max failed try count is max..");
            }

            curVerifyTransactionItem = null;
        }

        /// <summary>
        /// 缓存等待验证的订单
        /// </summary>
        /// <param name="item"></param>
        private void AddVerifyTransactionItem(GPTransactionItem item)
        {
            ULogClient.ReportInfo(
                ULogClient.TagPay,
                "AddVerifyTransactionItem",
                $"google add transaction item to verify;OrderId:{item.OrderId},StoreProductId:{item.StoreProductId}");
            VerifyTransactionItem verifyItem = new VerifyTransactionItem(item, 0);
            pendingVerifyTransactionItems.Enqueue(verifyItem);
        }

        #endregion

        #region IPayController

        public void StartPay(string orderId, string productId)
        {
            var targetProduct = productCollection.GetProduct(productId);
            if (targetProduct == null)
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    nameof(StartPay),$"targetProduct is null,orderId->{orderId},productId->{productId}");
                service.Listener.OnPurchaseFailed(PayFailReason.InvalidProductId, "Invalid product Id", productId);
                return;
            }

            if (!IsInitialize)
            {
                Log.ULogClient.ReportWarning(
                    Log.ULogClient.TagPay,
                    nameof(StartPay),
                    $"Invalid initialize status. orderId->{orderId},productId->{productId}");
                service.Listener.OnPurchaseFailed(PayFailReason.InitializeFailed, "Invalid initialize status",
                    productId);
                return;
            }

            if (!IsInitializePlayer)
            {
                Log.ULogClient.ReportWarning(
                    Log.ULogClient.TagPay,
                    nameof(StartPay),
                    $"Invalid initialize player status. orderId->{orderId},productId->{productId}");
                service.Listener.OnPurchaseFailed(PayFailReason.InitializeFailed, "Invalid initialize player status",
                    productId);
                return;
            }

            if (!string.IsNullOrEmpty(curPayProductId))
            {
                Log.ULogClient.ReportWarning(
                    Log.ULogClient.TagPay,
                    nameof(StartPay),$"Other product paying. orderId->{orderId},productId->{productId}");
                service.Listener.OnPurchaseFailed(PayFailReason.OtherProductPaying, "Other product paying", productId);
                return;
            }

            curPayProductId = productId;
            var productInfo = targetProduct.ProductDefinition;
            int price = (int) (productInfo.Price * 100);
            string platformInfo = "";

            if (!string.IsNullOrEmpty(productInfo.Group))
            {
                var groupContainer = service.Builder.productsGroup;
                if (!groupContainer.TryGetValue(productInfo.Group, out var oldProductList))
                {
                    ULogClient.ReportError(ULogClient.TagPay,
                        nameof(StartPay), $"Invalid group name {productInfo.Group}");
                    service.Listener.OnPurchaseFailed(PayFailReason.InvalidProductId,
                        "Invalid group name,maybe add product error", productId);
                    return;
                }

                platformInfo = productInfo.GetPlatformInfo(oldProductList);
            }

            StartPayNative(productInfo.StoreSpecificId, productInfo.ProductType, price, orderId, platformInfo);
        }

        #endregion

        /// <summary>
        /// 拉取所有商品信息
        /// </summary>
        /// <param name="jsonArgs">["Item1","Item2","Item3"] 其中item为json字符串如下：{"ProductId":"","StoreSpecificId":"","ProductType":""}</param>
        [DHServiceProvider(EventCall.PayQueryProductDetails)]
        private static void NativeQueryProductDetails(string jsonArgs)
        {
            DHLog.Debug($"NativeQueryProductDetails jsonArgs = {jsonArgs}");
            Log.ULogClient.ReportInfo(
                Log.ULogClient.TagPay,
                "NativeQueryProductDetails",
                "Query success");

            EventServiceCall.NativeCallFuncWithCallback(EventCall.PayQueryProductDetails, jsonArgs);
        }

        /// <summary>
        /// 拉取所有商品信息回调
        /// </summary>
        /// <param name="jsonArgs">{"ErrorCode":0, "Data":{}}</param>
#if UNITY_ANDROID
        [DHServiceCallback(EventCall.PayQueryProductDetails)]
#endif
        private static void OnNativeQueryProductDetails(string jsonArgs)
        {
            DHLog.Debug($"OnNativeQueryProductDetails, JsonArgs = {jsonArgs}");
            if (string.IsNullOrEmpty(jsonArgs))
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "OnNativeQueryProductDetails",
                    $"Google pay init is failed with NativeInitError,jsonArgs is {jsonArgs}");
                Instance.service.Listener.OnInitializeFailed(InitializationFailReason.NativeInitError);
                return;
            }

            var productsInfo =
                EventNativeHelper.ParseConfig<Config.PayQueryProductDetailsByData>(jsonArgs, out int statusCode,
                    out string message);
            if (statusCode != UPayConstant.Google_Success)
            {
                ULogClient.ReportWarning(
                    ULogClient.TagPay,
                    "OnNativeQueryProductDetails",$"Google pay init is failed with NativeInitError,jsonArgs is {jsonArgs}");
                Instance.service.Listener.OnInitializeFailed(InitializationFailReason.NativeInitError);
                return;
            }

            DHLog.Debug($"OnNativeQueryProductDetails, detailMsgJson : {message}");

            foreach (var productDetailJson in productsInfo.products)
            {
                DHLog.Debug($"productList, productDetailJson : {productDetailJson}");

                var productObj = Json.Deserialize(productDetailJson) as Dictionary<string, object>;
                var storeId = productObj.ReadValue<string>("productId");
                var productItem = Instance.productCollection.GetProductByStoreId(storeId);
                productItem.Metadata = new ProductMetadata();
                productItem.Metadata.LocalizedTitle = productObj.ReadValue<string>("title");
                productItem.Metadata.LocalizedDescription = productObj.ReadValue<string>("description");
                productItem.Metadata.LocalizedPriceString = productObj.ReadValue<string>("price");
                productItem.Metadata.LocalizedPrice = productObj.ReadValue<long>("price_amount_micros");
                productItem.Metadata.ISOCurrencyCode = productObj.ReadValue<string>("price_currency_code");
            }

            Instance.IsInitialize = true;

            Instance.service.Listener.OnInitialized(Instance, Instance);
        }

        /// <summary>
        /// 初始化原生层支付信息
        /// </summary>
        private void UsdkNativePay(string storeProductId, int productType, string accountId, string orderId,
            string platformInfo,
            string payload, int price = 0)
        {
            Config.PayInfo payInfo = new Config.PayInfo();
            payInfo.store_product_id = storeProductId;
            payInfo.product_type = productType;
            payInfo.price = price.ToString();
            payInfo.order_id = orderId;
            payInfo.platform_info = platformInfo;
            payInfo.payload = payload;
            //后续参数需变更
            payInfo.notify_url = "https://www.baidu.com";
            payInfo.product_desc = "desc";
            payInfo.product_name = "name";
            string payInfoJson = DHUtility.Json.ToJson(payInfo);
            DHLog.Debug($"UsdkNativePay payInfoJson is ->{payInfoJson}");
            ULogClient.ReportInfo(
                ULogClient.TagPay,
                "NativePay",
                $"storeProductId:{storeProductId},orderId:{orderId},productType:{productType},accountId:{accountId},price:{price},platformInfo{platformInfo},payload{payload}");
            EventServiceCall.NativeCallFuncWithCallback(EventCall.Pay, payInfoJson);
        }

        /// <summary>
        /// 拉取未消耗的商品
        /// </summary>
        /// <param name="jsonArgs"></param>
        [DHServiceProvider(EventCall.PayQueryUncompleteTransaction)]
        private static void NativeQueryPendingTransaction(string jsonArgs)
        {
            ULogClient.ReportInfo(
                ULogClient.TagPay,
                "NativeQueryPendingTransaction",$"jsonArgs:{jsonArgs}");

            EventServiceCall.NativeCallFuncWithCallback(EventCall.PayQueryUncompleteTransaction, jsonArgs);
        }

        /// <summary>
        /// 拉取未消耗的商品回调
        /// </summary>
        /// <param name="jsonArgs">{"ErrorCode":0, "Data":{}}</param>
#if UNITY_ANDROID
        [DHServiceCallback(EventCall.PayQueryUncompleteTransaction)]
#endif
        private static void OnNativeQueryPendingTransaction(string jsonArgs)
        {
            DHLog.Debug($"OnNativeQueryPendingTransaction, JsonArgs = {jsonArgs}");
            if (string.IsNullOrEmpty(jsonArgs))
            {
                ULogClient.ReportError(
                    ULogClient.TagPay,
                    "OnNativeQueryPendingTransaction","JsonArgs is null");
                return;
            }

            var uncompleteInfo =
                EventNativeHelper.ParseConfig<Config.PayQueryUncompleteTransactionByData>(jsonArgs, out int statusCode,
                    out string message);
            if (statusCode != UPayConstant.Google_Success)
            {
                ULogClient.ReportError(
                    ULogClient.TagPay,
                    "OnNativeQueryProductDetails",$"Google pay init is failed with NativeInitError,jsonArgs is {jsonArgs}");
                Instance.service.Listener.OnInitializeFailed(InitializationFailReason.NativeInitError);
                return;
            }

            Instance.ParsePendingTransactionItemArrayJson(uncompleteInfo.unCompleteArray.inapp);

            Instance.ParsePendingTransactionItemArrayJson(uncompleteInfo.unCompleteArray.subs);
        }

        /// <summary>
        /// Google消耗商品
        /// </summary>
        /// <param name="purchaseToken"></param>
        /// <param name="productType"></param>
        [DHServiceProvider(EventCall.ConsumeProduct)]
        private static void NativeConsumeProduct(string purchaseToken, int productType)
        {
            ULogClient.ReportInfo(
                ULogClient.TagPay,
                "NativeConsumeProduct",$"purchaseToken:{purchaseToken},productType:{productType}");
            //数据组装
            Dictionary<string, object> consumeProductDic = new Dictionary<string, object>();
            consumeProductDic.Add("product_type", productType);
            consumeProductDic.Add("purchaseToken", purchaseToken);
            string consumeProductJson = Json.Serialize(consumeProductDic);
            EventServiceCall.NativeCallFuncWithCallback(EventCall.ConsumeProduct, consumeProductJson);
        }

        /// <summary>
        /// Google消耗商品回调
        /// </summary>
        /// <param name="jsonArgs">{"ErrorCode":0, "Data":{}}</param>
#if UNITY_ANDROID
        [DHServiceCallback(EventCall.ConsumeProduct)]
#endif
        private static void OnNativeConsumeProduct(string jsonArgs)
        {
            DHLog.Debug($"OnNativeConsumeProduct, JsonArgs = {jsonArgs}");
            if (string.IsNullOrEmpty(jsonArgs))
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "OnNativeConsumeProduct","failed with jsonArgs is null");
                //need retry
                return;
            }

            var consumeProductInfo =
                EventNativeHelper.ParseConfig<Config.ConsumeProductByData>(jsonArgs, out int statusCode,
                    out string message);

            if (statusCode != UPayConstant.Google_Success)
            {
                Log.ULogClient.ReportWarning(
                    Log.ULogClient.TagPay,
                    "OnNativeConsumeProduct",$"Google consume failed; jsonArgs is {jsonArgs}");
                //need retry
                return;
            }

            Instance.NextVerifyTransactionItem();


            bool isHaveItem =
                Instance.gpTransactionCollection.TryGetValue(consumeProductInfo.purchaseToken,
                    out var consumeTransactionItem);
            Instance.gpTransactionCollection.Remove(consumeProductInfo.purchaseToken);
            Instance.GPTransactionCollectionRemoveItem(consumeTransactionItem);

            Log.ULogClient.ReportInfo(Log.ULogClient.TagPay,
                "NextVerifyTransactionItem",$"Google consume success;jsonArgs is {jsonArgs}");
            if (!isHaveItem)
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "OnNativeConsumeProduct",$"Invalid product in consume product");
                return;
            }

            var targetProduct = Instance.productCollection.GetProductByStoreId(consumeTransactionItem.StoreProductId);

            Instance.PaySuccess(consumeTransactionItem.OrderId, targetProduct.ProductDefinition.ProductId);

            DHLog.Debug($"OnNativeConsumeProduct, {consumeTransactionItem.StoreProductId}");
        }

        #region Message Handle

        /// <summary>
        /// 原生层支付(此处会通过获取到的Controller类型来区分国内渠道和海外谷歌渠道)
        /// </summary>
        /// <param name="jsonArgs">{"ErrorCode":0, "Data":{}}</param>
#if UNITY_ANDROID
        [DHServiceCallback(EventCall.Pay)]
#endif
        private static void AndroidOnNativePay(string jsonArgs)
        {
            var currentPayController = PayService.Instance.PayStore;
            var nativeCallback = currentPayController as IPayNativeCallback;
            DHLog.Debug(
                $"AndroidOnNativePay json is->{jsonArgs},currentPayController is->{currentPayController},nativeCallback is->{nativeCallback}");
            nativeCallback?.OnNativePay(jsonArgs);
        }


        private void ParsePendingTransactionItemArrayJson(List<object> itemArray)
        {
            if (itemArray == null)
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "ParsePendingTransactionItemArrayJson","itemArray is null");
                return;
            }

            foreach (var item in itemArray)
            {
                var transactionItem = ParsePendingTransactionItemJson(item.ToString());
                if (transactionItem == null)
                {
                    continue;
                }

                if (!gpTransactionCollection.Contains(transactionItem))
                {
                    gpTransactionCollection.Add(transactionItem);
                    AddVerifyTransactionItem(transactionItem);
                }
            }
        }

        private GPTransactionItem ParsePendingTransactionItemJson(string itemJson)
        {
            if (string.IsNullOrEmpty(itemJson))
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "ParsePendingTransactionItemArrayJson","itemJson is null");
                return null;
            }

            var inAppItemObj = DHUtility.Json.ToObject<Config.PayNativeByData>(itemJson);

            GPTransactionItem gpTransactionItem = new GPTransactionItem()
            {
                PlatformOrderId = inAppItemObj.orderId,
                StoreProductId = inAppItemObj.productId,
                PurchaseTime = inAppItemObj.purchaseTime,
                PurchaseToken = inAppItemObj.purchaseToken,
                Acknowledged = inAppItemObj.acknowledged,
                PurchaseState = (int) inAppItemObj.purchaseState,
                OrderId = inAppItemObj.obfuscatedProfileId,
            };

            return gpTransactionItem;
        }

        #endregion

        #region UPayServer

        /// <summary>
        /// 验证支付订单
        /// </summary>
        /// <param name="gpTransactionItem"></param>
        private void VerifyPayOrder(GPTransactionItem gpTransactionItem)
        {
            DHLog.Debug(
                $"Verify Pay Order, {gpTransactionItem.PlatformOrderId}, {gpTransactionItem.StoreProductId}, {gpTransactionItem.Acknowledged}, {gpTransactionItem.PurchaseState}");

            StartVerifyPayOrderTimeout();

            var dhAccountId = service.Builder.AccountId;
            var roleId = service.Builder.RoleId;
            string orderId = gpTransactionItem.OrderId;
            string thirdToken = gpTransactionItem.PurchaseToken;

            Dictionary<string, object> checkPayment = new Dictionary<string, object>();
            checkPayment[UPayConstant.VerifyOrder_OrderId] = orderId;
            checkPayment[UPayConstant.VerifyOrder_Currency] = GetPriceCurrencyCode(curPayProductId);
            checkPayment[UPayConstant.VerifyOrder_Package] = Usdk.GetUsdkId();
            checkPayment[UPayConstant.VerifyOrder_Plat] = UPay.GetPayPlatformName();
            checkPayment[UPayConstant.VerifyOrder_StoreId] = gpTransactionItem.StoreProductId;
            checkPayment[UPayConstant.VerifyOrder_Account] = dhAccountId.ToString();
            checkPayment[UPayConstant.VerifyOrder_UId] = roleId.ToString();
            checkPayment[UPayConstant.VerifyOrder_SId] = service.Builder.ServerId;
            checkPayment[UPayConstant.VerifyOrder_DeviceId] = DeviceUtility.GetShuMeiDroidHangIDInternal();
            checkPayment[UPayConstant.VerifyOrder_Token] = thirdToken;
            checkPayment[UPayConstant.VerifyOrder_OrderCreate] = false;
            if (string.IsNullOrEmpty(orderId))
            {
                checkPayment[UPayConstant.VerifyOrder_OrderCreate] = true;
            }

            var productData = productCollection.GetProductByStoreId(gpTransactionItem.StoreProductId);
            //convert ProductType to pay_type
            checkPayment[UPayConstant.VerifyOrder_PayType] = UPay.PayType_InApp;
            if (productData.ProductDefinition.ProductType == ProductType.Subscription)
            {
                checkPayment[UPayConstant.VerifyOrder_PayType] = UPay.PayType_Subs;
            }

            checkPayment[UPayConstant.VerifyOrder_PayPrice] = productData.ProductDefinition.Price.ToString();

            string checkPaymentJson = Json.Serialize(checkPayment);
            var baseUrl = service.PayServerUrl;
            DHLog.Debug($"VerifyPayOrder baseUrl is->{baseUrl}");
            service.HttpPost($"{baseUrl}/{UPay.VerifyOrderInterfece}/google_play", checkPaymentJson,
                OnVerifyPayOrderComplete, OnVerifyPayOrderError);
            //单独处理，给Log的不需要receiptData
            {
                checkPayment.Remove(UPayConstant.VerifyOrder_ReceiptData);
                string logJson = Json.Serialize(checkPayment);
                Log.ULogClient.ReportInfo(
                    Log.ULogClient.TagPay,
                    "VerifyOrder",$"Google check payment json {logJson}");
            }
        }

        private void OnVerifyPayOrderComplete(UnityWebRequest request)
        {
            DHLog.Debug($"OnVerifyPayOrderComplete");

            StopVerifyPayOrderTimeout();

            if (request.isHttpError)
            {
                //failed
                ULogClient.ReportError(
                    ULogClient.TagPay,
                    "VerifyOrder",$"request HttpError->{request.error}");
                VerifyCurTransactionItemFailed();
                DHLog.Debug($"OnVerifyPayOrderComplete， isHttpError, {request.error}");
                return;
            }

            if (request.isNetworkError)
            {
                //failed
                ULogClient.ReportError(
                    ULogClient.TagPay,
                    "VerifyOrder",$"request HttpError->{request.error}");
                VerifyCurTransactionItemFailed();
                DHLog.Debug($"OnVerifyPayOrderComplete， isNetworkError, {request.error}");
                return;
            }

            string responseJson = request.downloadHandler.text;
            DHLog.Debug($"OnVerifyPayOrderComplete : {responseJson}");

            //var rsp = EventNativeHelper.ParseConfig<>(responseJson);

            var responseArgs = Json.Deserialize(responseJson) as Dictionary<string, object>;
            var errorCode = responseArgs.ReadValue<long>(UPayConstant.VerifyOrderRsp_Code);

            //如果验证订单错误并且错误码不是已完成订单，不消耗，等待下次启动处理
            if (errorCode != UPayConstant.VerifyPayOrder_OK
                && errorCode != UPayConstant.VerifyPayOrder_AlreadyFinish)
            {
                ULogClient.ReportError(
                    ULogClient.TagPay,
                    "VerifyOrder",$"request failed->{responseJson}");
                var errorMsg = responseArgs.ReadValue<string>(UPayConstant.VerifyOrderRsp_ErrMsg);
                errorMsg = $"{errorCode}, {errorMsg}";
                DHLog.Debug($"OnVerifyPayOrderComplete failed: {errorMsg}");

                var failedProduct = productCollection.GetProductByStoreId(curVerifyTransactionItem.Item.StoreProductId);
                var failedProductId = failedProduct?.ProductDefinition.ProductId;
                PayFailed(PayFailReason.VerifyOrderIdFailed, errorMsg, failedProductId);

                GPTransactionCollectionRemoveItem(curVerifyTransactionItem.Item);
                NextVerifyTransactionItem();

                return;
            }

            ULogClient.ReportInfo(
                ULogClient.TagPay,
                "OnVerifyPayOrderComplete",$"Response->{responseJson}");

            GPTransactionItem targetTransaction = null;
            var orderId = responseArgs.ReadValue<string>(UPayConstant.VerifyOrderRsp_OrderId);
            var thirdReceipt = responseArgs.ReadValue<string>(UPayConstant.VerifyOrder_Token);
            if (string.IsNullOrEmpty(thirdReceipt))
            {
                ULogClient.ReportErrorWithCode(
                    Log.ULogClient.TagPay, "VerifyOrder", "206",
                    $"google verify pay order error , Invalid thirdReceipt");
                DHLog.Debug($"OnVerifyPayOrderComplete, Invalid thirdReceipt");
                return;
            }

            if (!gpTransactionCollection.TryGetValue(thirdReceipt, out targetTransaction))
            {
                ULogClient.ReportErrorWithCode(
                    ULogClient.TagPay, "VerifyOrder", "206",
                    $"google verify pay order error , targetTransaction orderId->{orderId}");
                DHLog.Debug($"OnVerifyPayOrderComplete, Invalid orderId : {orderId}");
                return;
            }

            if (string.IsNullOrEmpty(targetTransaction.OrderId))
            {
                targetTransaction.OrderId = orderId;
            }

            ConsumeTransaction(targetTransaction.PurchaseToken);
        }

        private void OnVerifyPayOrderError(UnityWebRequest request)
        {
            StopVerifyPayOrderTimeout();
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

            VerifyCurTransactionItemFailed();
        }

        #endregion

        #region IGooglePayExtension

        public string GetLocalizedTitle(string productId)
        {
            var product = productCollection.GetProduct(productId);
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
            var product = productCollection.GetProduct(productId);
            if (product == null)
            {
                return "";
            }

            if (product.Metadata == null)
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

        public decimal GetPriceAmountMicros(string productId)
        {
            var product = productCollection.GetProduct(productId);
            if (product?.Metadata == null)
            {
                return 0;
            }

            return product.Metadata.LocalizedPrice;
        }

        public string GetPriceAmountMicrosString(string productId)
        {
            return GetPriceAmountMicros(productId).ToString();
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
            var product = productCollection.GetProduct(productId);
            if (product?.Metadata == null)
            {
                return 0;
            }

            return product.Metadata.LocalizedPrice;
        }

        #endregion

        #region PayResult callback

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
        }

        /// <summary>
        /// 谷歌支付失败Demo回调
        /// </summary>
        /// <param name="reason"></param>
        /// <param name="errorMsg"></param>
        /// <param name="productId"></param>
        private void PayFailed(PayFailReason reason, string errorMsg, string productId)
        {
            if (productId == curPayProductId)
            {
                service.Listener.OnPurchaseFailed(reason, errorMsg, productId);
                curPayProductId = string.Empty;
            }
        }

        /// <summary>
        /// 谷歌支付失败回调
        /// </summary>
        /// <param name="transactionItem"></param>
        private void PayFailed(GPTransactionItem transactionItem)
        {
            if (transactionItem == null)
            {
                Log.ULogClient.ReportError(
                    Log.ULogClient.TagPay,
                    "PayFailed", "transactionItem is null");
                return;
            }
            
            string jsonArgs = Json.Serialize(transactionItem);
            Log.ULogClient.ReportWarning(
                Log.ULogClient.TagPay,
                "PayFailed", $"jsonArgs:{jsonArgs}");

            var productData = productCollection.GetProductByStoreId(transactionItem.StoreProductId);
            var productId = productData.ProductDefinition.ProductId;
            PayFailed(PayFailReason.VerifyOrderIdFailed, "Verify order failed.", productId);
        }

        #endregion

        /// <summary>
        /// 海外谷歌原生支付回调
        /// </summary>
        /// <param name="jsonArgs"></param>
        public void OnNativePay(string jsonArgs)
        {
            //通过原生测返回的特定参数判断是国内还是海外支付渠道
            DHLog.Debug($"OnNativePay, JsonArgs = {jsonArgs}");
            if (string.IsNullOrEmpty(jsonArgs))
            {
                ULogClient.ReportError(
                    ULogClient.TagPay,
                    "OnNativePay","Native pay args is null.");
                PayFailed(PayFailReason.NativePayFailed, "Native pay args is null.", Instance.curPayProductId);
                return;
            }

            var payInfo =
                EventNativeHelper.ParseConfig<Config.PayNativeByData>(jsonArgs, out int statusCode, out string message);
            if (statusCode != UPayConstant.Google_Success)
            {
                if (statusCode == UPayConstant.Google_Cancel)
                {
                    ULogClient.ReportInfo(
                        ULogClient.TagPay,
                        "OnNativePay",$"Google pay canceled");
                    PayFailed(PayFailReason.UserCancel, $"Google pay cancel, {statusCode}", Instance.curPayProductId);
                }
                else
                {
                    ULogClient.ReportError(
                        ULogClient.TagPay,
                        "OnNativePay",$"Google pay failed is->{jsonArgs}");
                    PayFailed(PayFailReason.NativePayFailed, $"Google pay failed, {statusCode}",
                        Instance.curPayProductId);
                }

                return;
            }

            // 升降级操作
            if (payInfo.subsChange == Config.PayNativeByData.SubsChanged)
            {
                ULogClient.ReportInfo(
                    ULogClient.TagPay,
                    "OnNativePay",$"Google pay subs changed success;jsonArgs is->{jsonArgs}");
                PayFailed(PayFailReason.SubsChanged, $"Google pay subs changed success", Instance.curPayProductId);
                return;
            }

            DHLog.Debug($"OnNativePay, msgJson : {message}");

            ULogClient.ReportInfo(
                ULogClient.TagPay,
                "OnNativePay",$"Google pay success;jsonArgs is->{jsonArgs}");

            GPTransactionItem gpTransactionItem = new GPTransactionItem()
            {
                OrderId = payInfo.obfuscatedProfileId,
                PlatformOrderId = payInfo.orderId,
                StoreProductId = payInfo.productId,
                PurchaseTime = payInfo.purchaseTime,
                PurchaseToken = payInfo.purchaseToken,
                Acknowledged = payInfo.acknowledged,
                PurchaseState = (int) payInfo.purchaseState,
            };

            if (!gpTransactionCollection.Contains(gpTransactionItem))
            {
                gpTransactionCollection.Add(gpTransactionItem);
                //缓存等待验证的订单
                AddVerifyTransactionItem(gpTransactionItem);

                DHLog.Debug($"!gpTransactionCollection.Contains(gpTransactionItem)");
            }
        }

        public void OpenStore()
        {
            throw new NotImplementedException();
        }
    }
}