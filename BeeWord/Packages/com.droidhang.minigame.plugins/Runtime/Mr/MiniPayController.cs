using System;
using System.Collections;
using System.Collections.Generic;
using DH.CommonUI;
using DH.Log;
using DH.NativeCore;
using DH.NativeCore.Platform;
using DHFramework;
using DHFramework.Json;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Scripting;

namespace DH.MiniGame.MrMini
{
#if UNITY_WEBGL && Mr_MiNi
	public class MiniPayController : Singleton<MiniPayController>,IPayController,IPayExtension,IPayStore
	{
		/// <summary>
        /// 拉起支付API的方法delegate
        /// </summary>
        public delegate void NativePaymentImpl(Dictionary<string, object> args, Action<int, object> payComplete);

        public delegate void OpenDialogForIosPayment(string message, Action<bool, string> openResult);
        
        /// <summary>
        /// 微信小游戏进入退出后台的回调
        /// </summary>
        public delegate void AddToWxLifeCycle(Action<string> showCallback, Action<string> hideCallback);
        
        private class TryPayRspCode
        {
            internal const int OK = 0;
            internal const int NotEnough = -204012;
        }
        
        private const string PrePayPath = "prepay/maoer";
        private const string PlatformTagIOS = "IOS";
        /// <summary>
        /// 请求超时时间
        /// </summary>
        private const int HttpRequestTimeout = 10;

        //暂时缓存的数据
        private string orderId;
        private IEnumerator timeoutTask;

        /// <summary>
        /// 所有项目内的Product集合
        /// </summary>
        private ProductCollection productCollection;
        private PayService payService;

        private NativePaymentImpl nativePaymentImpl;
        private OpenDialogForIosPayment openDialogForIosPayment;
        private AddToWxLifeCycle wxLifeCycle;
        
        /// <summary>
        /// ios 支付完成，请求奖励
        /// </summary>
        private bool doingRequestOrder = false;
        private float lastRequestQueryTime = 0;
        private bool needQueryOrder = false;

        private string notifyUrl;
        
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


        public void SetWxMidasPaymentImpl(NativePaymentImpl nativePaymentImpl, OpenDialogForIosPayment openDialogForIosPayment, AddToWxLifeCycle wxLifeCycle)
        {
            this.nativePaymentImpl = nativePaymentImpl;
            this.openDialogForIosPayment = openDialogForIosPayment;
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

            var extensionInfo = new Dictionary<string, object>()
            {
                ["package"] = Usdk.GetUsdkId(),
                ["cp_order_id"] = orderId,
            };

            var roleInfo = Usdk.RoleInfo;
            Dictionary<string, object> payParams = new Dictionary<string, object>()
            {
                ["productID"] = storeProductId,
                ["roleID"] = roleInfo.userId,
                ["money"] = price / 100,
                ["productName"] = productMeta.LocalizedTitle,
                ["roleName"] = roleInfo.userName,
                ["roleLevel"] = roleInfo.level,
                ["serverID"] = roleInfo.sid,
                ["serverName"] = roleInfo.serverName,
                ["cpOrderID"] = orderId,
                ["notifyurl"] = notifyUrl,
                ["extradata"] = JsonConvert.SerializeObject(extensionInfo),
            };
            
            nativePaymentImpl?.Invoke(payParams, OnNativePayComplete);
            
            ReportSdkPayEvent(ClientPayActionType.NativePay, orderId, curPayProductId, "success", "");
        }

        public void QueryPendingTransaction()
        {
            
        }

        public void ConsumeTransaction(string productId)
        {
            
        }

        public void UpdateStore()
        {
            //延时尝试拉去订单
            if (needQueryOrder && lastRequestQueryTime + 11 < Time.realtimeSinceStartup)
            {
                TryQueryUnrewardedOrders();
            }
        }

        public void PauseStore()
        {
            
        }

        public void ResumeStore()
        {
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
            NativeUIManager.Instance.ShowLoading();

            DHLog.Debug($"==> {nameof(MiniPayController)} StartPay platform {platform}");

            StartPrePay(orderId, productId);
            ReportSdkPayEvent(ClientPayActionType.StartPay, orderId, productId, "success", "");
        }

        private void TryStartPayNative(string orderId, string productId, string url)
        {
            this.notifyUrl = url;
            var targetProduct = Products.GetProduct(productId);
            var productInfo = targetProduct.ProductDefinition;
            int price = (int) (productInfo.Price * 100);
            
            StartPayNative(productInfo.StoreSpecificId, productInfo.ProductType, price, orderId, "");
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
        
        private void OnNativePayComplete(int code, object result)
        {
            NativeUIManager.Instance.HideLoading();
            
            var dataDic = result as Dictionary<string, object>;
            var resultData = dataDic["data"].ToString();
            
            DHLog.Debug($"===> OnNativePayComplete : {code}, {resultData}");
            
            if (code != 1)
            {
                SendErrorMsgToBi($"Mr Pay Failed, code : {code}, msg : {resultData}", "NativePayFailed");
                //支付失败
                PayFailed(PayFailReason.NativePayFailed, resultData, curPayProductId);
                return;
            }
            
            needQueryOrder = true;
            lastRequestQueryTime = Time.realtimeSinceStartup;
            StartQueryTaskTimeout();
            TryQueryUnrewardedOrders();
            
            ReportSdkPayEvent(ClientPayActionType.NativePayFinish, orderId, curPayProductId, "success", "");
            // PaySuccess(orderId, curPayProductId);
        }

        /// <summary>
        /// 请求未领奖的ios支付订单
        /// </summary>
        private void TryQueryUnrewardedOrders()
        {
            DHLog.Debug($"==> TryQueryUnrewardedOrders : {doingRequestOrder}, {needQueryOrder}, {IsInitialize}, {IsInitializePlayer}");
            if (doingRequestOrder)
            {
                return;
            }
            
            // 商店还未初始化或者角色还未登陆
            if (!IsInitialize || !IsInitializePlayer)
            {
                return;
            }

            StopTaskTimeout();
            
            ULogClient.ReportInfo(Log.ULogClient.TagPay, nameof(TryQueryUnrewardedOrders), "Start TryQueryUnrewardedOrders");

            Dictionary<string, object> requestPara = new Dictionary<string, object>()
            {
                ["package"] = Usdk.GetUsdkId(),
                ["account"] = payService.Builder.AccountId.ToString(),
                ["uid"] = payService.Builder.RoleId.ToString(),
            };

            var requestJson = DHUtility.Json.ToJson(requestPara);

            doingRequestOrder = true;
            lastRequestQueryTime = Time.realtimeSinceStartup;
            payService.HttpPost( $"{payService.PayServerUrl}/reward_order", requestJson, TryQueryUnrewardedOrdersComplete, TryQueryUnrewardedOrdersComplete);
            StartTaskTimeout(PayFailReason.VerifyOrderIdFailed);
            
            ReportSdkPayEvent(ClientPayActionType.ConsumeOrder, orderId, curPayProductId, "success", "");
        }

        private void TryQueryUnrewardedOrdersComplete(UnityWebRequest request)
        {
            StopTaskTimeout();
            doingRequestOrder = false;
            
            if (request.result == UnityWebRequest.Result.ProtocolError)
            {
                //failed
                OnPreOrderFailed($"{nameof(TryQueryUnrewardedOrdersComplete)} Request http error{request.error}");
                DHLog.Debug($"{nameof(TryQueryUnrewardedOrdersComplete)}， isHttpError, {request.error}");
                return;
            }

            if (request.result == UnityWebRequest.Result.ConnectionError)
            {   
                //failed
                OnPreOrderFailed($"{nameof(TryQueryUnrewardedOrdersComplete)} Request network error{request.error}");
                DHLog.Debug($"{nameof(TryQueryUnrewardedOrdersComplete)}， isNetworkError, {request.error}");
                return;
            }
            
            try
            {
                string responseJson = request.downloadHandler.text;
                DHLog.Debug($"{nameof(TryQueryUnrewardedOrdersComplete)} responseJson {responseJson}");
                var dataDic = DHUtility.Json.ToObject<Dictionary<string, object>>(responseJson);
                int.TryParse(dataDic["err_no"].ToString(), out int errorCode);
                if (errorCode != 0)
                {
                    OnPreOrderFailed($"{nameof(TryQueryUnrewardedOrdersComplete)} failed with code {errorCode},{responseJson}");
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

                if (itemOrders.Count <= 0)
                {
                    lastRequestQueryTime = Time.realtimeSinceStartup - 9;
                }
            }
            catch (Exception e)
            {
                OnPreOrderFailed($"{nameof(TryQueryUnrewardedOrdersComplete)} Deserialize PreOrder json failed with {e}");
            }
        }
        
        #region QueryUnrewardedOrders 超时控制
        
        private IEnumerator queryTimeoutTask;
        /// <summary>
        /// 请求等待时间s
        /// </summary>
        private const int queryWaitForTime = 30;
        
        private void StartQueryTaskTimeout()
        {
            if (queryTimeoutTask != null)
            {
                payService.StopTimeoutTask(queryTimeoutTask);
                queryTimeoutTask = null;
                return;
            }

            queryTimeoutTask = payService.CreateTimeoutTask(queryWaitForTime, OnQueryTaskTimeout);
            payService.StartTimeoutTask(queryTimeoutTask);
        }

        private void StopQueryTaskTimeout()
        {
            needQueryOrder = false;
            doingRequestOrder = false;
            
            if (queryTimeoutTask != null)
            {
                payService.StopTimeoutTask(queryTimeoutTask);
            }

            queryTimeoutTask = null;
        }

        //控制下次不需要Query了，但不会影响之前发出去的http请求
        private void OnQueryTaskTimeout()
        {
            DHLog.Debug("OnWaitForQueryUnRewardTaskTimeout..");
            
            NativeUIManager.Instance.HideLoading();
            StopQueryTaskTimeout();
            SendErrorMsgToBi("Request timeout", nameof(OnQueryTaskTimeout));
        }

        #endregion

        /// <summary>
        /// 支付成功
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="productId"></param>
        private void PaySuccess(string orderId, string productId)
        {
            StopQueryTaskTimeout();
            NativeUIManager.Instance.HideLoading();
            
            DHLog.Debug($"[{nameof(MiniPayController)}] PaySuccess orderId->{orderId},productId->{productId},CurPayProductId->{curPayProductId}");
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
            NativeUIManager.Instance.HideLoading();
            SendErrorMsgToBi(message, nameof(OnPreOrderFailed));
            PayFailed(PayFailReason.PreOrderFail, message, curPayProductId);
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

        //单次的queryunreward的http请求超时了
        private void OnTaskTimeout(PayFailReason reason)
        {
            DHLog.Debug("OnVerifyPayOrderTimeout..");
            doingRequestOrder = false;
            StopTaskTimeout();
            payService.StopHttpPost();
            SendErrorMsgToBi("Request timeout", nameof(OnTaskTimeout));
            PayFailed(reason, "Request timeout", curPayProductId);
        }

        #region PrePay 逻辑

        public void StartPrePay(string orderId, string productId)
        {
            this.curPayProductId = productId;
            this.orderId = orderId;
            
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
                ["account_id"] = payService.Builder.AccountId.ToString(),
                ["role_id"] = payService.Builder.RoleId.ToString(),
                ["third_token"] = LoginManager.Instance.SessionKey,
                ["pf"] = "maoer",
                ["sand_box"] = false,
            };
            
            string prePayJson = DHUtility.Json.ToJson(prePayParams);
            string uri = $"{payService.PayServerUrl}/{PrePayPath}";
            payService.HttpPost(uri, prePayJson, OnPrePayComplete, OnPrePayComplete);
            StartTaskTimeout(PayFailReason.PreOrderFail);
            
            ReportSdkPayEvent(ClientPayActionType.NativePay, orderId, curPayProductId, "success", "");
        }

        private void OnPrePayComplete(UnityWebRequest request)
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
                    TryStartPayNative(orderId, curPayProductId, dataDic["notify_url"].ToString());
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

        #endregion
        
        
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

            var payEventInfo = new BIPayEventInfo()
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