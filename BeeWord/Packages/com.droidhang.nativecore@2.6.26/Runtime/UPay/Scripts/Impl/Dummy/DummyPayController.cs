using System;
using System.Collections.Generic;
using DH.NativeCore.Google;
using DH.NativeCore.Platform;
using DHFramework;
using DHFramework.Json;
using Facebook.MiniJSON;
using UnityEngine;
using UnityEngine.Networking;

namespace DH.NativeCore.Impl
{
    public class DummyPayController : MonoBehaviour, IPayController, IPayStore, IQueryProductDetails

    {
        private const string VerifyOrder_PayResult = "pay_result";
        private const string VerifyOrder_PayResult_Success = "success";

        private PayService service;
        private Product pendingPayProduct = null;
        private string pendingOrderId = "";
        private ProductCollection productCollection;

        private GameObject fakeUIPrefab;
        private GameObject fakeUIObj;

        public ProductCollection Products => productCollection;

        /// <summary>
        /// Store是否已经初始化
        /// </summary>
        public bool IsInitialize { get; private set; }

        /// <summary>
        /// Player 是否已经初始化
        /// </summary>
        public bool IsInitializePlayer { get; private set; }

        private void Awake()
        {
            fakeUIPrefab = Resources.Load("UPayDummyStoreCanvas") as GameObject;
        }

        internal void PaySuccess()
        {
            VerifyOrder(VerifyOrder_PayResult_Success);

            if (fakeUIObj != null)
            {
                Destroy(fakeUIObj);
                fakeUIObj = null;
            }
        }

        internal void PayFailed(PayFailReason reason)
        {
            if (reason == PayFailReason.UserCancel)
            {
                service.Listener.OnPurchaseFailed(PayFailReason.UserCancel, "",
                    pendingPayProduct.ProductDefinition.ProductId);
                pendingPayProduct = null;
            }
            else
            {
                VerifyOrder(reason.ToString());
            }

            if (fakeUIObj != null)
            {
                Destroy(fakeUIObj);
                fakeUIObj = null;
            }
        }

        public void StartPay(string orderId, string productId)
        {
            var targetProduct = productCollection.GetProduct(productId);
            if (targetProduct == null)
            {
                service.Listener.OnPurchaseFailed(PayFailReason.InvalidProductId, "",
                    pendingPayProduct.ProductDefinition.ProductId);
                return;
            }

            if (!IsInitialize)
            {
                service.Listener.OnPurchaseFailed(PayFailReason.InitializeFailed, "",
                    pendingPayProduct.ProductDefinition.ProductId);
                return;
            }

            if (!IsInitializePlayer)
            {
                service.Listener.OnPurchaseFailed(PayFailReason.InitializeFailed, "Initialize Player error.",
                    pendingPayProduct.ProductDefinition.ProductId);
                return;
            }

            if (pendingPayProduct != null)
            {
                service.Listener.OnPurchaseFailed(PayFailReason.OtherProductPaying, "",
                    pendingPayProduct.ProductDefinition.ProductId);
                return;
            }

            pendingPayProduct = targetProduct;
            pendingOrderId = orderId;

            var productInfo = targetProduct.ProductDefinition;
            StartPayNative(productInfo.StoreSpecificId, productInfo.ProductType, 0, orderId, "");
        }

        #region IPayStore

        public void Initialize(PayService service)
        {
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

            IsInitialize = true;

            service.Listener.OnInitialized(this, null);
        }

        public void InitializePlayer()
        {
            IsInitializePlayer = true;
        }

        public void StartPayNative(string storeProductId, ProductType productType, int price, string orderId,
            string platformInfo)
        {
            if (fakeUIObj != null)
            {
                Destroy(fakeUIObj);
                fakeUIObj = null;
            }

            fakeUIObj = Instantiate(fakeUIPrefab);
            UPayDummyStoreUI dummyStoreUI = fakeUIObj.GetComponent<UPayDummyStoreUI>();
            dummyStoreUI.payController = this;
            dummyStoreUI.descLabel.text = $"是否花费¥1.00购买 {pendingPayProduct.ProductDefinition.ProductId}?";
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
        }

        #endregion

        #region VerifyOrder

        private void VerifyOrder(string payResult)
        {
            var dhAccountId = service.Builder.AccountId;
            var roleId = service.Builder.RoleId;
            string orderId = pendingOrderId;
            string thirdToken = orderId;

            Dictionary<string, object> checkPayment = new Dictionary<string, object>();
            checkPayment[UPayConstant.VerifyOrder_OrderId] = orderId;
            checkPayment[UPayConstant.VerifyOrder_Package] = Usdk.GetUsdkId();
            checkPayment[UPayConstant.VerifyOrder_Plat] = UPay.GetPayPlatformName();
            checkPayment[UPayConstant.VerifyOrder_StoreId] = pendingPayProduct.ProductDefinition.StoreSpecificId;
            checkPayment[UPayConstant.VerifyOrder_Account] = dhAccountId.ToString();
            checkPayment[UPayConstant.VerifyOrder_UId] = roleId;
            checkPayment[UPayConstant.VerifyOrder_SId] = service.Builder.ServerId;
            checkPayment[UPayConstant.VerifyOrder_DeviceId] = DeviceUtility.GetShuMeiDroidHangIDInternal();
            checkPayment[UPayConstant.VerifyOrder_Token] = thirdToken;
            checkPayment[VerifyOrder_PayResult] = payResult;
            checkPayment[UPayConstant.VerifyOrder_OrderCreate] = false;
            if (string.IsNullOrEmpty(orderId))
            {
                checkPayment[UPayConstant.VerifyOrder_OrderCreate] = true;
            }

            //convert ProductType to pay_type
            checkPayment[UPayConstant.VerifyOrder_PayType] = UPay.PayType_InApp;
            if (pendingPayProduct.ProductDefinition.ProductType == ProductType.Subscription)
            {
                checkPayment[UPayConstant.VerifyOrder_PayType] = UPay.PayType_Subs;
            }

            checkPayment[UPayConstant.VerifyOrder_PayPrice] = pendingPayProduct.ProductDefinition.Price.ToString();

            string checkPaymentJson = Json.Serialize(checkPayment);
            var baseUrl = service.PayServerUrl;
            service.HttpPost($"{baseUrl}/{UPay.VerifyOrderInterfece}/fake", checkPaymentJson, OnVerifyPayOrderComplete,
                OnVerifyPayOrderError);
            //单独处理，给Log的不需要receiptData
            {
                checkPayment.Remove(UPayConstant.VerifyOrder_ReceiptData);
                string logJson = Json.Serialize(checkPayment);
                Log.ULogClient.ReportInfo(
                    Log.ULogClient.TagPay,
                    "VerifyOrder",$"Dummy check payment json {logJson}");
            }
        }

        private void OnVerifyPayOrderComplete(UnityWebRequest request)
        {
            DHLog.Debug($"OnVerifyPayOrderComplete");

            if (request.isHttpError)
            {
                service.Listener.OnPurchaseFailed(PayFailReason.VerifyOrderIdFailed, request.downloadHandler.text,
                    pendingPayProduct.ProductDefinition.ProductId);
                pendingPayProduct = null;

                //failed
                DHLog.Debug($"OnVerifyPayOrderComplete， isHttpError, {request.downloadHandler.text}");
                return;
            }

            if (request.isNetworkError)
            {
                service.Listener.OnPurchaseFailed(PayFailReason.VerifyOrderIdFailed, request.downloadHandler.text,
                    pendingPayProduct.ProductDefinition.ProductId);
                pendingPayProduct = null;

                //failed
                DHLog.Debug($"OnVerifyPayOrderComplete， isNetworkError, {request.downloadHandler.text}");
                return;
            }

            string responseJson = request.downloadHandler.text;
            DHLog.Debug($"OnVerifyPayOrderComplete : {responseJson}");

            var responseArgs = Json.Deserialize(responseJson) as Dictionary<string, object>;
            var errorCode = responseArgs.ReadValue<long>(UPayConstant.VerifyOrderRsp_Code);
            if (errorCode != UPayConstant.VerifyPayOrder_OK)
            {
                service.Listener.OnPurchaseFailed(PayFailReason.VerifyOrderIdFailed, request.downloadHandler.text,
                    pendingPayProduct.ProductDefinition.ProductId);
                pendingPayProduct = null;
                return;
            }

            PayEventArgs payEventArgs = new PayEventArgs();
            payEventArgs.ProductId = pendingPayProduct.ProductDefinition.ProductId;
            payEventArgs.OrderId = pendingOrderId;
            pendingPayProduct = null;
            service.Listener.ProcessPurchase(payEventArgs);
        }

        private void OnVerifyPayOrderError(UnityWebRequest request)
        {
            service.Listener.OnPurchaseFailed(PayFailReason.VerifyOrderIdFailed, request.downloadHandler.text,
                pendingPayProduct.ProductDefinition.ProductId);
            pendingPayProduct = null;

            DHLog.Debug("OnVerifyPayOrderError");
        }

        #endregion

        /// <summary>
        /// 初始化平台商店
        /// </summary>
        public void QueryProductDetails()
        {
            DHLog.Debug("QueryProductDetails查询了商品");
        }

        public void OpenStore()
        {
            throw new NotImplementedException();
        }
    }
}