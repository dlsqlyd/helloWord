using System;
using System.Collections;
using System.Collections.Generic;
using DH.Log;
using DH.NativeCore.Google;
using DH.NativeCore.Platform;
using DH.QQGames.Manager;
using DHFramework;
using DHFramework.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace DH.NativeCore.QQGame
{
#if !UNITY_WEBGL
    public class QQGamesPayController : Singleton<QQGamesPayController>, IPayController,
        IPayStore, IPayExtension, IPayNativeCallback, IDisposable
    {
        private const int HttpRequestTimeout = 10;

        private Dictionary<string, object> qqPayParamDic;
        private Dictionary<string, string> qqPayMsgDic;

        private PayService payService;

        //暂时缓存的数据
        private string orderId;
        private IEnumerator timeoutTask;

        private VerifyState verifyState;

        /// <summary>
        /// 最大上限
        /// </summary>
        private int verifyCount;

        private string curPayProductId = string.Empty;

        /// <summary>
        /// 验单冷却时间
        /// </summary>
        private float timer;

        /// <summary>
        /// 验单状态
        /// </summary>
        public enum VerifyState
        {
            None,
            Verifying,
            Waiting,
            Fail,
        }

        /// <summary>
        /// QQ大厅支付页面关闭回调
        /// </summary>
        private const string payCmd = "pay_close";

        public bool IsInitialize { get; private set; }

        public bool IsInitializePlayer { get; private set; }
        public ProductCollection Products { get; private set; }


        private void SendWarningMsgToBi(string msg, string funcName)
        {
            ULogClient.ReportWarning(
                ULogClient.TagPay,
                funcName,
                $"[{nameof(QQGamesPayController)}] {msg},orderId->{this.orderId},productId->{this.curPayProductId}");
        }
        
        private void SendErrorMsgToBi(string msg, string funcName)
        {
            ULogClient.ReportError(
                ULogClient.TagPay,
                funcName,
                $"[{nameof(QQGamesPayController)}] {msg},orderId->{this.orderId},productId->{this.curPayProductId}");
        }
        
        private void SendInfoMsgToBi(string msg, string funcName)
        {
            if(Usdk.UsdkInfo?.environment != UsdkEnvironment.Sandbox)
            {
                return;
            }

            ULogClient.ReportInfo(
                ULogClient.TagPay,
                funcName,
                $"[{nameof(QQGamesPayController)}] {msg},orderId->{this.orderId},productId->{this.curPayProductId}");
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

        /// <summary>
        /// 支付成功
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="productId"></param>
        private void PaySuccess(string orderId, string productId)
        {
            DHLog.Debug(
                $"[{nameof(QQGamesPayController)}] PaySuccess orderId->{orderId},productId->{productId},CurPayProductId->{curPayProductId}");
            //置空交易物品
            if (productId.Equals(curPayProductId))
            {
                curPayProductId = string.Empty;
            }

            verifyState = VerifyState.None;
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
            DHLog.Debug(
                $"[{nameof(QQGamesPayController)}] PayFailed CurPayProductId->{curPayProductId},errorMsg->{errorMsg}");
            if (productId.Equals(curPayProductId))
            {
                Instance.payService.Listener.OnPurchaseFailed(reason, errorMsg, productId);
                //置空交易物品
                curPayProductId = string.Empty;
                this.orderId = string.Empty;
            }
            else
            {
                Instance.payService.Listener.OnPurchaseFailed(reason, errorMsg, productId);
            }
        }

        /// <summary>
        /// 平台预下单，非项目组预下单
        /// 平台预下单，非项目组预下单
        /// 平台预下单，非项目组预下单
        /// </summary>
        /// <param name="bundleId">游戏包名</param>
        /// <param name="orderId">支付中心订单号</param>
        private void PrepayByPlatform(string bundleId, string orderId)
        {
            var productMeta = Products?.GetProduct(curPayProductId)?.Metadata;
            if (productMeta == null)
            {
                SendErrorMsgToBi($"Invalid product Id->{curPayProductId}", nameof(PrepayByPlatform));
                PayFailed(PayFailReason.PreOrderFail, "Invalid product Id", curPayProductId);
                return;
            }

            Dictionary<string, object> prePayParams = new Dictionary<string, object>()
            {
                ["package"] = bundleId,
                ["order_id"] = orderId,
                ["account_id"] = QQGamesManager.Instance.Id,
                ["third_token"] = QQGamesManager.Instance.Key,
                ["pf"] = "qqgame",
                ["pfkey"] = QQGamesManager.Instance.Pfkey,
                ["product_name"] = productMeta.LocalizedTitle,
                ["product_desc"] = productMeta.LocalizedDescription,
                ["sand_box"] = false, //Usdk.UsdkInfo.environment,
            };
            string prePayJson = DHUtility.Json.ToJson(prePayParams);
            string uri = $"{payService.PayServerUrl}/prepay/qqgame";
            payService.HttpPost(uri, prePayJson, OnPayOrderBySDKComplete, OnPayOrderBySDKComplete);
            StartTaskTimeout(PayFailReason.PreOrderFail);
        }

        private void OnPreOrderFailed(string message)
        {
            SendErrorMsgToBi(message, nameof(OnPreOrderFailed));
            PayFailed(PayFailReason.PreOrderFail, message, curPayProductId);
        }

        private void OnPayOrderBySDKComplete(UnityWebRequest request)
        {
            StopTaskTimeout();

            if (request.isHttpError)
            {
                //failed
                OnPreOrderFailed($"Request http error{request.error}");
                DHLog.Debug($"OnPayOrderBySDKComplete， isHttpError, {request.error}");
                return;
            }

            if (request.isNetworkError)
            {
                //failed
                OnPreOrderFailed($"Request network error{request.error}");
                DHLog.Debug($"OnPayOrderBySDKComplete， isNetworkError, {request.error}");
                return;
            }

            try
            {
                string responseJson = request.downloadHandler.text;
                DHLog.Debug($"OnPayOrderBySDKComplete responseJson {responseJson}");
                var dataDic = DHUtility.Json.ToObject<Dictionary<string, object>>(responseJson);
                int.TryParse(dataDic["err_no"].ToString(), out int errorCode);
                if (errorCode == 0)
                {
                    //获取到goodsTokenUrl 并请求QQ游戏大厅支付
                    OpenQQPay(QQGamesManager.Instance.AppId, dataDic["pay_url"].ToString(),
                        QQGamesManager.Instance.Id, QQGamesManager.Instance.Key);
                }
                else
                {
                    OnPreOrderFailed($"failed with code {errorCode},{responseJson}");
                }
            }
            catch (Exception e)
            {
                OnPreOrderFailed($"Deserialize PreOrder json failed with {e}");
            }
        }

        private void OnOpenQQPayComplete(string message)
        {
            if (!string.IsNullOrEmpty(message))
            {
                DHLog.Debug($"[{nameof(QQGamesPayController)}] {nameof(OnOpenQQPayComplete)} message->{message}");
                VerifyPayOrder();
            }
            else
            {
                SendErrorMsgToBi($"OnOpenQQPayComplete with status code {message} message {message}",
                    nameof(OnOpenQQPayComplete));
                PayFailed(PayFailReason.QQPayFail,
                    "OnOpenQQPayComplete message is null", curPayProductId);
            }
        }

        private void VerifyPayOrder()
        {
            verifyState = VerifyState.Verifying;

            StartTaskTimeout(PayFailReason.VerifyOrderIdFailed);

            Dictionary<string, object> checkPayment = new Dictionary<string, object>();
            checkPayment[UPayConstant.VerifyOrder_OrderId] = orderId;
            checkPayment[UPayConstant.VerifyOrder_Package] = Usdk.GetUsdkId();
            checkPayment[UPayConstant.VerifyOrder_Plat] = UPay.GetPayPlatformName();
            checkPayment[UPayConstant.VerifyOrder_StoreId] = string.Empty;
            checkPayment[UPayConstant.VerifyOrder_Account] = payService.Builder.AccountId.ToString();
            checkPayment[UPayConstant.VerifyOrder_UId] = payService.Builder.RoleId.ToString();
            checkPayment[UPayConstant.VerifyOrder_SId] = payService.Builder.ServerId;
            checkPayment[UPayConstant.VerifyOrder_DeviceId] = DeviceUtility.GetShuMeiDroidHangIDInternal();
            checkPayment[UPayConstant.VerifyOrder_Token] = string.Empty; //thirdToken;
            checkPayment[UPayConstant.VerifyOrder_ReceiptData] = string.Empty;
            checkPayment[UPayConstant.VerifyOrder_OrderCreate] = false;
            if (string.IsNullOrEmpty(orderId))
            {
                checkPayment[UPayConstant.VerifyOrder_OrderCreate] = true;
            }

            var productData = Products?.GetProductByStoreId(curPayProductId);
            if (productData == null)
            {
                SendErrorMsgToBi($"Invalid product Id->{curPayProductId}", nameof(VerifyPayOrder));
                PayFailed(PayFailReason.VerifyOrderIdFailed, "Invalid product Id", curPayProductId);
                return;
            }

            //convert ProductType to pay_type
            checkPayment[UPayConstant.VerifyOrder_PayType] = UPay.PayType_InApp;
            if (productData.ProductDefinition.ProductType == ProductType.Subscription)
            {
                checkPayment[UPayConstant.VerifyOrder_PayType] = UPay.PayType_Subs;
            }

            checkPayment[UPayConstant.VerifyOrder_PayPrice] = productData.ProductDefinition.Price.ToString();
            string checkPaymentJson = DHUtility.Json.ToJson(checkPayment);

            var baseUrl = payService.PayServerUrl;
            payService.HttpPost($"{baseUrl}/{UPay.VerifyOrderInterfece}/qqgame", checkPaymentJson,
                OnVerifyPayOrderComplete, OnVerifyPayOrderError);
            //单独处理，给Log的不需要receiptData
            {
                checkPayment.Remove(UPayConstant.VerifyOrder_DeviceId);
                checkPayment.Remove(UPayConstant.VerifyOrder_ReceiptData);
                string logJson = DHUtility.Json.ToJson(checkPayment);
                SendInfoMsgToBi($"QQGame check payment json {logJson}",
                    "VerifyOrder");
            }
        }

        private void OnVerifyPayOrderComplete(UnityWebRequest request)
        {
            DHLog.Debug($"OnVerifyPayOrderComplete");

            StopTaskTimeout();

            if (request.isHttpError)
            {
                SendErrorMsgToBi($"Request http error, isHttpError, {request.error}",
                    "VerifyOrder");
                //failed
                verifyState = VerifyState.Waiting;
                DHLog.Debug($"OnVerifyPayOrderComplete， isHttpError, {request.error}");
                return;
            }

            if (request.isNetworkError)
            {
                SendErrorMsgToBi($"Request network error, isNetworkError, {request.error}",
                    "VerifyOrder");
                //failed
                verifyState = VerifyState.Waiting;
                DHLog.Debug($"OnVerifyPayOrderComplete， isNetworkError, {request.error}");
                return;
            }

            string responseJson = request.downloadHandler.text;
            DHLog.Debug($"OnVerifyPayOrderComplete : {responseJson}");

            var responseArgs = DHUtility.Json.ToObject<Dictionary<string, object>>(responseJson);
            var errorCode = responseArgs.ReadValue<long>(UPayConstant.VerifyOrderRsp_Code);

            //如果验证订单错误并且错误码不是已完成订单，不消耗，等待下次启动处理
            if (errorCode != UPayConstant.VerifyPayOrder_OK
                && errorCode != UPayConstant.VerifyPayOrder_AlreadyFinish)
            {
                var errorMsg = responseArgs.ReadValue<string>(UPayConstant.VerifyOrderRsp_ErrMsg);
                errorMsg = $"{errorCode}, {errorMsg}";
                DHLog.Debug($"OnVerifyPayOrderComplete failed: {errorMsg}");
                ///特殊状态码，如果出现此状态码，直接消耗订单，不做其他处理
                if (errorCode == UPayConstant.VerifyPayOrder_FailedAndFinish)
                {
                    SendWarningMsgToBi($"PayOrder is consuming, responseJson was:{responseJson}",
                        "VerifyOrder");
                    PayFailed(PayFailReason.InvalidOrderInfo, errorMsg, curPayProductId);
                }
                else
                {
                    ULogClient.ReportWarning(
                        ULogClient.TagPay, "VerifyOrder", "206");
                    //重新验单
                    verifyState = VerifyState.Waiting;
                }

                return;
            }

            ULogClient.ReportInfo(
                ULogClient.TagPay,
                "VerifyOrder",$"Verify order success with args {responseJson}");
            //验单成功，回调
            OnNativePay(responseJson);
            //PaySuccess(orderId, productId);
        }

        private void OnVerifyPayOrderError(UnityWebRequest request)
        {
            StopTaskTimeout();
            SendWarningMsgToBi($"VerifyCurTransactionItemFailed->{request.error},curPayProductId->{curPayProductId}",
                nameof(OnVerifyPayOrderError));
            DHLog.Debug($"OnVerifyPayOrderError");
            //重新验单
            verifyState = VerifyState.Waiting;
        }

        private void StartTaskTimeout(PayFailReason reason)
        {
            if (timeoutTask != null)
            {
                Log.ULogClient.ReportWarning(Log.ULogClient.TagPay,
                    "VerifyOrder",
                    "VerifyOrder in invalid state");
                payService.StopTimeoutTask(timeoutTask);
                timeoutTask = null;
                return;
            }

            timeoutTask = payService.CreateTimeoutTask(HttpRequestTimeout, () => OnTaskTimeout(reason));
            payService.StartTimeoutTask(timeoutTask);
        }

        private void StopTaskTimeout()
        {
            if (timeoutTask != null)
            {
                payService.StopTimeoutTask(timeoutTask);
            }

            timeoutTask = null;
        }

        private void OnTaskTimeout(PayFailReason reason)
        {
            DHLog.Debug("OnVerifyPayOrderTimeout..");

            StopTaskTimeout();
            SendErrorMsgToBi("Request timeout", nameof(OnTaskTimeout));
            PayFailed(reason, "Request timeout", curPayProductId);
        }

        public void Initialize(PayService service)
        {
            IsInitialize = false;
            IsInitializePlayer = false;
            payService = service;
            Products = new ProductCollection();

            //设置商品到商店
            SetProductDetails();
        }

        /// <summary>
        /// 打开QQ支付
        /// </summary>
        /// <param name="action">buy</param>
        /// <param name="appId">应用id</param>
        /// <param name="goodsTokenUrl">扣费openapi返回的url地址(如：url_params)，获取方式见open官网api说明：https://wikinew.open.qq.com/#/iwiki/940617555</param>
        /// <param name="sandBox">1沙箱环境 0非沙箱环境</param>
        /// <param name="openId">登录态openid</param>
        /// <param name="openKey">登录态openkey</param>
        public void OpenQQPay(int appId, string goodsTokenUrl, string openId,
            string openKey)
        {
            qqPayParamDic = new Dictionary<string, object>()
            {
                ["action"] = "buy",
                ["appid"] = appId,
                ["goodstokenurl"] = goodsTokenUrl,
                ["openid"] = openId,
                ["openkey"] = openKey,
            };

            string jsonParams = DHUtility.Json.ToJson(qqPayParamDic);
            QQGamesManager.Instance.SendCommand("pay", jsonParams, payCmd, OnOpenQQPayComplete);
        }


        public void StartPay(string orderId, string productId)
        {
            //轮询查询的时候注意超时和bug
            //获取到商品信息
            var targetProduct = Products.GetProduct(productId);
            if (targetProduct == null)
            {
                SendErrorMsgToBi("Invalid product Id", nameof(StartPay));
                PayFailed(PayFailReason.InvalidProductId, "Invalid product Id", productId);
                return;
            }

            if (!IsInitialize)
            {
                SendWarningMsgToBi("Invalid initialize failed", nameof(StartPay));
                PayFailed(PayFailReason.InvalidProductId, "Invalid initialize failed", productId);
                return;
            }

            if (!IsInitializePlayer)
            {
                SendWarningMsgToBi("Invalid player failed", nameof(StartPay));
                PayFailed(PayFailReason.InvalidProductId, "Invalid player failed", productId);
                return;
            }

            if (!string.IsNullOrEmpty(curPayProductId))
            {
                SendWarningMsgToBi("Other product paying", nameof(StartPay));
                PayFailed(PayFailReason.InvalidProductId, "Other product paying", productId);
                return;
            }

            var productInfo = targetProduct.ProductDefinition;
            int price = (int) (productInfo.Price * 100);
            string platformInfo = "";
            if (!string.IsNullOrEmpty(productInfo.Group))
            {
                var groupContainer = payService.Builder.productsGroup;
                if (!groupContainer.TryGetValue(productInfo.Group, out var oldProductList))
                {
                    SendErrorMsgToBi(
                        $"Invalid group name {productInfo.Group},maybe add product error",
                        nameof(StartPay));
                    PayFailed(PayFailReason.InvalidProductId,
                        "Invalid group name,maybe add product error", productId);
                    return;
                }

                platformInfo = productInfo.GetPlatformInfo(oldProductList);
            }

            curPayProductId = productInfo.StoreSpecificId;
            this.orderId = orderId;
            StartPayNative(productInfo.StoreSpecificId, productInfo.ProductType, price, orderId, platformInfo);
        }


        public void InitializePlayer()
        {
            IsInitializePlayer = true;
        }

        public void StartPayNative(string storeProductId, ProductType productType, int price, string orderId,
            string platformInfo)
        {
            //开始支付流程
            //平台预下单
            PrepayByPlatform(Usdk.GetUsdkId(), orderId);
        }

        public void QueryPendingTransaction()
        {
        }

        public void ConsumeTransaction(string productId)
        {
        }

        public void UpdateStore()
        {
            if (!IsInitialize || !IsInitializePlayer)
            {
                return;
            }

            if (string.IsNullOrEmpty(curPayProductId) || verifyState == VerifyState.None)
            {
                return;
            }


            switch (verifyState)
            {
                case VerifyState.Verifying:
                    timer += Time.unscaledDeltaTime;
                    break;

                case VerifyState.Waiting:
                    if (verifyCount >= 2)
                    {
                        DHLog.Debug($"{nameof(VerifyPayOrder)} verifyCount is reach max");
                        verifyState = VerifyState.Fail;
                        break;
                    }

                    timer += Time.unscaledDeltaTime;
                    if (timer < 2)
                    {
                        break;
                    }

                    verifyCount++;
                    VerifyPayOrder();
                    timer = 0;
                    DHLog.Debug($"{nameof(VerifyPayOrder)} retry verify");
                    break;

                case VerifyState.Fail:
                    PayFailed(PayFailReason.NativePayFailed, "verify fail", curPayProductId);
                    verifyState = VerifyState.None;
                    break;
            }
        }

        public void PauseStore()
        {
        }

        public void ResumeStore()
        {
            DHLog.Debug(
                $"[{nameof(QQGamesPayController)}] ResumeStore: IsInitialize-{IsInitialize}, IsInitializePlayer-{IsInitializePlayer}");

            // 某些渠道原生支付在应用程序退到后台恢复后，可能导致无法触发回调的情况
            // 此处清空上次交易的ProductID，防止卡住支付逻辑
            if (IsInitialize && IsInitializePlayer)
            {
                curPayProductId = string.Empty;
            }
        }

        public string GetLocalizedTitle(string productId)
        {
            var product = Products.GetProduct(productId);
            if (product?.Metadata == null)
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


        public void OnNativePay(string jsonArgs)
        {
            verifyState = VerifyState.None;
            //QQ游戏大厅支付成功处理回调
            DHLog.Debug($"OnNativePay, JsonArgs = {jsonArgs}");
            var jsonData = DHUtility.Json.ToObject<Dictionary<string, object>>(jsonArgs);
            PaySuccess(orderId, curPayProductId);
        }

        public void OpenStore()
        {
            throw new NotImplementedException();
        }
    }
#endif
}