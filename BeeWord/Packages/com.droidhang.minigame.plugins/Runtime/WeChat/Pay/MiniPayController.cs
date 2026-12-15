using System;
using System.Collections;
using System.Collections.Generic;
using DH.CommonUI;
using DH.Log;
using DH.NativeCore;
using DH.NativeCore.Google;
using DH.NativeCore.Platform;
using DHFramework;
using DHFramework.Json;
using Newtonsoft.Json;
using UnityEngine.Networking;
using UnityEngine.Scripting;

namespace DH.MiniGame.WeChat
{
#if UNITY_WEBGL && WECHAT_MINI
    public class MiniPayController : Singleton<MiniPayController>,IPayController,IPayExtension,IPayStore
    {
        /// <summary>
        /// android拉起wx支付API的方法delegate
        /// </summary>
        public delegate void WxMidasPaymentImpl(bool isSandbox, double quantity, Action<bool, int, string> payComplete);
        
        /// <summary>
        /// ios拉起客服，进行支付兑换
        /// </summary>
        public delegate void IosPaymentImpl(string msgTitle, string msgPath, string sessionFrom, string msgImg, Action<bool, string> openResult);

        /// <summary>
        /// 微信小游戏进入退出后台的回调
        /// </summary>
        public delegate void AddToWxLifeCycle(Action<string> showCallback, Action<string> hideCallback);
        
        private class TryPayRspCode
        {
            internal const int OK = 0;
            internal const int NotEnough = -204012;
        }
        
        private const string PrePayPath = "prepay/wechat_game";
        private const string PlatformTagIOS = "IOS";
        /// <summary>
        /// 请求超时时间
        /// </summary>
        private const int HttpRequestTimeout = 10;
        
        /// <summary>
        /// 最大上限
        /// </summary>
        private const int QueryRetryCount = 3;

        //暂时缓存的数据
        private string orderId;
        private IEnumerator timeoutTask;

        /// <summary>
        /// 所有项目内的Product集合
        /// </summary>
        private ProductCollection productCollection;
        private PayService payService;

        private WxMidasPaymentImpl wxMidasPaymentImpl;
        private IosPaymentImpl iosPaymentImpl;
        private AddToWxLifeCycle wxLifeCycle;
        
        /// <summary>
        /// ios 支付完成，请求奖励
        /// </summary>
        private int currentQueryCountIOS;
        private bool doingRequestIOS;
        
        /// <summary>
        /// 当前调用支付的商品Id
        /// </summary>
        private string curPayProductId = string.Empty;
        /// <summary>
        /// Store是否已经初始化
        /// </summary>
        public bool IsInitialize { get; private set; }

        /// <summary>
        /// Player 是否已经初始化
        /// </summary>
        public bool IsInitializePlayer { get; private set; }

        public ProductCollection Products => productCollection;


        public void SetWxMidasPaymentImpl(WxMidasPaymentImpl androidImpl, IosPaymentImpl iosPaymentImpl, AddToWxLifeCycle wxLifeCycle)
        {
            this.wxMidasPaymentImpl = androidImpl;
            this.iosPaymentImpl = iosPaymentImpl;
            this.wxLifeCycle = wxLifeCycle;
            if (this.wxLifeCycle != null)
            {
                this.wxLifeCycle(OnWxShow, OnWxHide);
            }
        }

        /// <summary>
        /// 微信进入前台的回调
        /// </summary>
        /// <param name="info"></param>
        private void OnWxShow(string info)
        {
            ResumeStore();
        }

        /// <summary>
        /// 微信压入后台的回调
        /// </summary>
        /// <param name="info"></param>
        private void OnWxHide(string info)
        {
            PauseStore();
        }
        
        #region IPayStore
        
        public void Initialize(PayService service)
        {
            //重置状态，项目有可能会重复调用，重复设置参数
            IsInitialize = false;
            IsInitializePlayer = false;

            productCollection = new ProductCollection();
            this.payService = service;

            for (int i = 0; i < service.Builder.Products.Count; i++)
            {
                productCollection.AddProduct(service.Builder.Products[i]);
            }
            
            //get all product info
            IsInitialize = true;
            payService.Listener.OnInitialized(Instance, Instance);
        }

        public void InitializePlayer()
        {
            IsInitializePlayer = true;
        }

        public void StartPayNative(string storeProductId, ProductType productType, int price, string orderId, string platformInfo)
        {
            var productMeta = Products?.GetProduct(curPayProductId)?.Metadata;
            if (productMeta == null)
            {
                SendErrorMsgToBi($"Invalid product Id->{curPayProductId}", nameof(StartPayNative));
                PayFailed(PayFailReason.PreOrderFail, "Invalid product Id", curPayProductId);
                return;
            }

            Dictionary<string, object> prePayParams = new Dictionary<string, object>()
            {
                ["package"] = Usdk.GetUsdkId(),
                ["order_id"] = orderId,
                ["account_id"] = LoginManager.Instance.WXOpenId,
                ["third_token"] = LoginManager.Instance.WXSessionKey,
                ["sand_box"] = false,
            };
            string prePayJson = DHUtility.Json.ToJson(prePayParams);
            string uri = $"{payService.PayServerUrl}/{PrePayPath}";
            payService.HttpPost(uri, prePayJson, OnNativePayComplete, OnNativePayComplete);
            StartTaskTimeout(PayFailReason.PreOrderFail);
            
            ReportSdkPayEvent(ClientPayActionType.NativePay, orderId, curPayProductId,
                "success", "");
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
            currentQueryCountIOS = 0;
            TryQueryIOSUnrewardedOrders();
        }
        
        #endregion
        
        
        #region IPayController
        
        public void StartPay(string orderId, string productId)
        {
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
            
            var platform = DeviceUtility.GetPlatform();
            bool isIosPlatform = (platform == PlatformTagIOS || platform == "MAC");

            if (!isIosPlatform && !string.IsNullOrEmpty(curPayProductId))
            {
                SendWarningMsgToBi("Other product paying", nameof(StartPay));
                PayFailed(PayFailReason.InvalidProductId, "Other product paying", productId);
                return;
            }
            
            NativeUIManager.Instance.ShowLoading();

            DHLog.Debug($"==> {nameof(MiniPayController)} StartPay platform {platform}, {isIosPlatform}");

            if (isIosPlatform)
            {
                IosTryStartPayNative(orderId, productId);
            }
            else
            {
                AndroidTryStartPayNative(orderId, productId);
            }
            
            ReportSdkPayEvent(ClientPayActionType.StartPay, orderId, productId,
                "success", "");
        }

        private void AndroidTryStartPayNative(string orderId, string productId)
        {
            var targetProduct = Products.GetProduct(productId);
            var productInfo = targetProduct.ProductDefinition;
            int price = (int) (productInfo.Price * 100);
            curPayProductId = productId;
            this.orderId = orderId;
            
            StartPayNative(productInfo.StoreSpecificId, productInfo.ProductType, price, orderId, "");
        }

        private void IosTryStartPayNative(string orderId, string productId)
        {
            var targetProduct = Products.GetProduct(productId);
            var productInfo = targetProduct.ProductDefinition;

            curPayProductId = productId;
            this.orderId = orderId;
            Dictionary<string, object> sessionInfo = new Dictionary<string, object>()
            {
                ["package"] = Usdk.GetUsdkId(),
                ["order_id"] = orderId,
            };

            var loginManager = LoginManager.Instance;
            var sessionJson = DHUtility.Json.ToJson(sessionInfo);
            var msgImg = loginManager.IOSPaymentMessageImg;
            var msgTitle = $"我要充值{productInfo.Price}元";

            iosPaymentImpl?.Invoke(msgTitle, sessionJson, "", msgImg,
                IosTryStartPayNativeComplete);
        }

        public void OpenStore()
        {
            throw new System.NotImplementedException();
        }
        
        #endregion


        #region IPayExtension
        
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

        #endregion

        #region 内部逻辑实现
        
        /// <summary>
        /// 打开客服成功或失败的回调，成功不用处理，失败就返回失败
        /// </summary>
        /// <param name="isSuccess"></param>
        /// <param name="msg"></param>
        private void IosTryStartPayNativeComplete(bool isSuccess, string msg)
        {
            NativeUIManager.Instance.HideLoading();
            if (!isSuccess)
            {
                ReportSdkPayEvent(ClientPayActionType.NativePay, orderId, curPayProductId,
                    $"{msg}", "");
                
                PayFailed(PayFailReason.NativePayFailed, msg, curPayProductId);
                return;
            }
            
            ReportSdkPayEvent(ClientPayActionType.NativePay, orderId, curPayProductId,
                "success", "");
        }

        /// <summary>
        /// 请求未领奖的ios支付订单
        /// </summary>
        private void TryQueryIOSUnrewardedOrders()
        {
            DHLog.Debug("==> TryQueryIOSUnrewardedOrders");
            
            var platform = DeviceUtility.GetPlatform();
            if (platform != PlatformTagIOS && platform != "MAC")
            {
                return;
            }
            
            if (doingRequestIOS || currentQueryCountIOS >= QueryRetryCount)
            {
                return;
            }
            
            // 商店还未初始化或者角色还未登陆
            if (!IsInitialize || !IsInitializePlayer)
            {
                return;
            }
            
            StopTaskTimeout();
            
            ULogClient.ReportInfo(Log.ULogClient.TagPay, nameof(TryQueryIOSUnrewardedOrders),
                $"Start TryQueryIOSUnrewardedOrders");

            Dictionary<string, object> requestPara = new Dictionary<string, object>()
            {
                ["package"] = Usdk.GetUsdkId(),
                ["account"] = payService.Builder.AccountId.ToString(),
                ["uid"] = payService.Builder.RoleId.ToString(),
            };

            var requestJson = DHUtility.Json.ToJson(requestPara);

            doingRequestIOS = true;
            payService.HttpPost( $"{payService.PayServerUrl}/reward_order", requestJson, TryQueryIOSUnrewardedOrdersComplete, TryQueryIOSUnrewardedOrdersComplete);
            StartTaskTimeout(PayFailReason.VerifyOrderIdFailed);
            
            ReportSdkPayEvent(ClientPayActionType.ConsumeOrder, orderId, curPayProductId, "success", "");
        }

        private void TryQueryIOSUnrewardedOrdersComplete(UnityWebRequest request)
        {
            StopTaskTimeout();
            doingRequestIOS = false;
            
            if (request.result == UnityWebRequest.Result.ProtocolError)
            {
                currentQueryCountIOS++;
                TryQueryIOSUnrewardedOrders();
                
                //failed
                OnPreOrderFailed($"{nameof(TryQueryIOSUnrewardedOrdersComplete)} Request http error{request.error}");
                DHLog.Debug($"{nameof(TryQueryIOSUnrewardedOrdersComplete)}， isHttpError, {request.error}");
                return;
            }

            if (request.result == UnityWebRequest.Result.ConnectionError)
            {
                currentQueryCountIOS++;
                TryQueryIOSUnrewardedOrders();
                
                //failed
                OnPreOrderFailed($"{nameof(TryQueryIOSUnrewardedOrdersComplete)} Request network error{request.error}");
                DHLog.Debug($"{nameof(TryQueryIOSUnrewardedOrdersComplete)}， isNetworkError, {request.error}");
                return;
            }
            
            // 直接设置为最大重试次数，防止再次进入
            currentQueryCountIOS = QueryRetryCount;

            try
            {
                string responseJson = request.downloadHandler.text;
                DHLog.Debug($"{nameof(TryQueryIOSUnrewardedOrdersComplete)} responseJson {responseJson}");
                var dataDic = DHUtility.Json.ToObject<Dictionary<string, object>>(responseJson);
                int.TryParse(dataDic["err_no"].ToString(), out int errorCode);
                if (errorCode != 0)
                {
                    OnPreOrderFailed($"{nameof(TryQueryIOSUnrewardedOrdersComplete)} failed with code {errorCode},{responseJson}");
                    return;
                }
                
                var itemOrders = dataDic.ReadValue<List<object>>("orders");
                
                DHLog.Debug($"===> itemOrders : {itemOrders.Count}");
                
                foreach (var item in itemOrders)
                {
                    Dictionary<string, object> itemOrder = item as Dictionary<string, object>;
                    var order_id = itemOrder.ReadValue<string>("order_id");
                    var store_id = itemOrder.ReadValue<string>("store_id");
                    
                    DHLog.Debug($"===> itemOrder : {order_id}, {store_id}");
                    
                    PaySuccess(order_id, store_id);
                    
                    ReportSdkPayEvent(ClientPayActionType.ConsumeOrderFinish, order_id, store_id, "success", "");
                }
            }
            catch (Exception e)
            {
                OnPreOrderFailed($"{nameof(TryQueryIOSUnrewardedOrdersComplete)} Deserialize PreOrder json failed with {e}");
            }
        }

        /// <summary>
        /// 支付成功
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="productId"></param>
        private void PaySuccess(string orderId, string productId)
        {
            NativeUIManager.Instance.HideLoading();
            
            DHLog.Debug(
                $"[{nameof(MiniPayController)}] PaySuccess orderId->{orderId},productId->{productId},CurPayProductId->{curPayProductId}");
            //置空交易物品
            if (productId.Equals(curPayProductId))
            {
                curPayProductId = string.Empty;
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
            NativeUIManager.Instance.HideLoading();
            
            DHLog.Debug(
                $"[{nameof(MiniPayController)}] PayFailed CurPayProductId->{curPayProductId},errorMsg->{errorMsg}");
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

        private void OnPreOrderFailed(string message)
        {
            SendErrorMsgToBi(message, nameof(OnPreOrderFailed));
            PayFailed(PayFailReason.PreOrderFail, message, curPayProductId);
        }

        private void OnNativePayComplete(UnityWebRequest request)
        {
            StopTaskTimeout();

            if (request.result == UnityWebRequest.Result.ProtocolError)
            {
                //failed
                OnPreOrderFailed($"Request http error{request.error}");
                DHLog.Debug($"OnPayOrderBySDKComplete， isHttpError, {request.error}");
                return;
            }

            if (request.result == UnityWebRequest.Result.ConnectionError)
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
                if (errorCode == TryPayRspCode.OK)
                {
                    ReportSdkPayEvent(ClientPayActionType.ConsumeOrderFinish, orderId, curPayProductId,
                        "success", "");
                    PaySuccess(orderId, curPayProductId);
                }
                else if (errorCode == TryPayRspCode.NotEnough)
                {
                    var targetProduct = Products.GetProduct(curPayProductId);
                    var productInfo = targetProduct.ProductDefinition;
                    int quantity = (int) (productInfo.Price * LoginManager.Instance.MidasCurrencyExchangeRate);
                    bool isSandbox = false;

                    wxMidasPaymentImpl?.Invoke(isSandbox, quantity, OnWxMediasPaymentComplete);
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

        /// <summary>
        /// 拉起米大师充值接口的回调
        /// </summary>
        /// <param name="isSuccess"></param>
        /// <param name="errorCode"></param>
        /// <param name="errorMsg"></param>
        private void OnWxMediasPaymentComplete(bool isSuccess, int errorCode, string errorMsg)
        {
            if (isSuccess)
            {
                ReportSdkPayEvent(ClientPayActionType.NativePayFinish, orderId, curPayProductId,
                    "success", "");
                //充值成功，再次尝试支付同一个订单
                AndroidTryStartPayNative(orderId, curPayProductId);
                return;
            }
            
            ReportSdkPayEvent(ClientPayActionType.NativePayFinish, orderId, curPayProductId,
                $"errorCode : {errorCode}, errorMsg : {errorMsg}", "");
            
            PayFailed(PayFailReason.NativePayFailed, $"code : {errorCode}, msg: {errorMsg}", curPayProductId);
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
        

        #endregion

        #region BI日志Utility

        private void SendWarningMsgToBi(string msg, string funcName)
        {
            ULogClient.ReportWarning(
                ULogClient.TagPay,
                funcName,
                $"[{nameof(MiniPayController)}] {msg},orderId->{this.orderId},productId->{this.curPayProductId}");
        }
        
        private void SendErrorMsgToBi(string msg, string funcName)
        {
            ULogClient.ReportError(
                ULogClient.TagPay,
                funcName,
                $"[{nameof(MiniPayController)}] {msg},orderId->{this.orderId},productId->{this.curPayProductId}");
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
                $"[{nameof(MiniPayController)}] {msg},orderId->{this.orderId},productId->{this.curPayProductId}");
        }

        private void ReportSdkPayEvent(string actionType, string orderId,
            string productId, string result, string orderNo)
        {
            string storeId = "";
            if (!string.IsNullOrEmpty(productId))
            {
                var targetProduct = Products?.GetProduct(productId);
                storeId = targetProduct?.ProductDefinition?.StoreSpecificId;
            }

            BIPayEventInfo payEventInfo = new BIPayEventInfo()
            {
                region = "ch",
                pay_channel = "wechat",
                action_type = string.IsNullOrEmpty(actionType) ? "" : actionType,
                cp_order_id = string.IsNullOrEmpty(orderId) ? "" : orderId,
                order_no = string.IsNullOrEmpty(orderNo) ? "" : orderNo,
                result = string.IsNullOrEmpty(result) ? "" : result,
                store_id = string.IsNullOrEmpty(storeId) ? "" : storeId,
            };
            string jsonMsg = JsonConvert.SerializeObject(payEventInfo);
            ULogClient.ReportEvent("sdk", "sdk_pay", "3300110007", jsonMsg);
        }
        
        private class ClientPayActionType
        {
            public const string StartPay = "101";
            public const string NativePay = "102";
            public const string NativePayFinish = "103";
            public const string GetNativePayOrder = "104";
            public const string ConsumeOrder = "105";
            public const string ConsumeOrderFinish = "106";
        }

        [Preserve]
        private class BIPayEventInfo
        {
            public string region = "";
            public string pay_channel;
            public string action_type;
            public string cp_order_id;
            public string order_no;
            public string result = "success";
            public string store_id;
        }

        #endregion

    }
    
    
    
#endif
}