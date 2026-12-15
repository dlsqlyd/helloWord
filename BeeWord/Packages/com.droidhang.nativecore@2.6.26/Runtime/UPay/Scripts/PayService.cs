using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using DH.Log;
using DH.NativeCore.Apple;
using DH.NativeCore.DomesticChannel;
using DH.NativeCore.Google;
using DH.NativeCore.Impl;
using DH.NativeCore.QQGame;
using DH.NativeCore.Windows;
using DHFramework;
using Facebook.MiniJSON;
using UnityEngine;
using UnityEngine.Scripting;

namespace DH.NativeCore
{
    public partial class PayService : MonoBehaviour
    {
        [Preserve]
        private sealed class UnrewardedOrdersRequest
        {
            public string package;
            public string account;
            public string uid;
        }

        [Preserve]
        private sealed class UnrewardedOrdersResponse
        {
            public int err_no;
            public string req_id;
            public OrderInfo[] orders;
        }

        [Preserve]
        private sealed class OrderInfo
        {
            public string order_id;
            public string store_id;
        }

        private const int QueryRetryCount = 3;

        private IPayListener listener;
        private IPayAntiAddictionListener antiAddictionlistener;
        private IPayStore payStore;
        private IPayAntiAddiction payAntiAddiction;
        private ConfigurationBuilder builder;

        private Dictionary<string, Action<string>> messageHandlers =
            new Dictionary<string, Action<string>>();

        private string payServerUrl;
        private int currentQueryCount;
        private bool doingRequest;

        public ConfigurationBuilder Builder => builder;

        internal IPayStore PayStore => payStore;

        public string PayServerUrl
        {
            get => payServerUrl;
            internal set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new Exception("Invalid pay server url");
                }

                if (value.EndsWith("/"))
                {
                    payServerUrl = value.Remove(value.Length - 1);
                }
                else
                {
                    payServerUrl = value;
                }

                DHLog.Debug($"Set pay server url with {payServerUrl}");
            }
        }

        public IPayListener Listener => listener;
        public IPayAntiAddictionListener AntiAddictionListener => antiAddictionlistener;

        /// <summary>
        /// 原生层已返回初始化成功标志
        /// </summary>
        private bool nativeInitialized;

        /// <summary>
        /// 原生层初始化未完成时，调用了Store初始化的情况下需要Pending拉取商品信息的行为
        /// 在原生回调初始化成功后
        /// </summary>
        private bool pendingQueryAction;

        /// <summary>
        /// 是否存在可初始化商店信息的标志位
        /// </summary>
        private IQueryProductDetails queryProductDetails;

        internal void QueryProductDetails()
        {
            nativeInitialized = true;
            // PayStore已经初始化的情况下
            if (pendingQueryAction)
            {
                pendingQueryAction = false;
                queryProductDetails?.QueryProductDetails();
            }
        }

        #region Singleton

        private static PayService instance;

        public static PayService Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject obj = new GameObject("DHPayService");
                    instance = obj.AddComponent<PayService>();
                }

                return instance;
            }
        }

        #endregion

        private void Awake()
        {
            InvokeRepeating(nameof(UpdatePayController), 0, 0.5f);

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            CancelInvoke(nameof(UpdatePayController));

            instance = null;
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                DHLog.Debug($"OnApplicationPause : PauseStore");
                payStore?.PauseStore();
            }
            else
            {
                DHLog.Debug($"OnApplicationPause : ResumeStore");
                payStore?.ResumeStore();
            }
        }

        //重置状态，项目有可能会重复调用，重复设置参数
        public void InitializeStore(IPayListener listener, ConfigurationBuilder builder)
        {
            this.builder = builder;
            this.listener = listener;

            payStore = CreatePayController();
            payStore.Initialize(this);

            queryProductDetails = payStore as IQueryProductDetails;

            // 原生层已经初始化完成，则直接拉取商品详情
            if (nativeInitialized)
            {
                queryProductDetails?.QueryProductDetails();
            }
            // 原生层还未初始化完成，需要Pending拉取商品行为，在原生初始化完成后拉取商品信息
            else
            {
                pendingQueryAction = true;
            }

            // 初始化商店后清空重试次数，防止玩家在未关闭APP的情况下重启游戏无法正确的获取未领奖商品
            currentQueryCount = 0;
        }

        public void InitializePayCheck(IPayAntiAddictionListener antiListener)
        {
            this.antiAddictionlistener = antiListener;
        }

        public void InitializePlayer(string serverId, long accountId, long roleId)
        {
            if (builder == null || payStore == null)
            {
                Debug.Log("UPay did not active,ignore setup Upay player info");
                return;
            }

            builder.RoleId = roleId;
            builder.ServerId = serverId;
            builder.AccountId = accountId;

            payStore?.InitializePlayer();
        }

        private IPayStore CreatePayController()
        {
            IPayStore payController = null;
            // if(builder.UserPayMode == PayMode.Developer)
            // {
            //     payController = gameObject.AddComponent<DummyPayController>();
            //     return payController;
            // }

            switch (builder.PayPlatform)
            {
                case PayPlatform.Fake:
                    payController = gameObject.AddComponent<DummyPayController>();
                    break;

                case PayPlatform.GoogleStore:
                    payController = GooglePayController.Instance;
                    break;

                case PayPlatform.AppleStore:
                    payController = ApplePayController.Instance;
                    break;

                case PayPlatform.Domestic:
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN && !UNITY_WEBGL
                    payController = WindowsChannelManager.Instance.CreatePayController();
#else
                    payController = DomesticChannelPayController.Instance;
#endif
                    break;

                case PayPlatform.WindowsStore:
                    payController = WindowsChannelManager.Instance.CreatePayController();
                    break;
                
                
                case PayPlatform.MiniProgram:
                case PayPlatform.WeChatMini:
                    payController = DH.Foundations.Event.EventNativeHelper.nativeHelper?.CreatePayController();
                    break;


                default:
                    ULogClient.ReportFatal(ULogClient.TagPay, "CreatePayController",
                        $"CreatePayController: Invalid PayPlatform {builder.PayPlatform}");
                    throw new NotImplementedException($"Invalid PayPlatform {builder.PayPlatform}");
            }

            return payController;
        }

        private void UpdatePayController()
        {
            payStore?.UpdateStore();
            TryQueryUnrewardedOrders();
        }

        private void TryQueryUnrewardedOrders()
        {
            if (builder?.disableQueryUnrewardedOrders ?? true)
            {
                return;
            }

            if (doingRequest || currentQueryCount >= QueryRetryCount)
            {
                return;
            }

            if (payStore == null)
            {
                return;
            }

            // 商店还未初始化或者角色还未登陆
            if (!payStore.IsInitialize || !payStore.IsInitializePlayer)
            {
                return;
            }

            ULogClient.ReportInfo(Log.ULogClient.TagPay, nameof(TryQueryUnrewardedOrders),
                $"Start TryQueryUnrewardedOrders");

            var request = new UnrewardedOrdersRequest()
            {
                package = Usdk.GetUsdkId(),
                account = builder.AccountId.ToString(),
                uid = builder.RoleId.ToString(),
            };

            doingRequest = true;
            DHUtility.Http.SendRequest(HTTPMethods.Post, $"{payServerUrl}/reward_order", null,
                DHUtility.Json.ToJson(request), OnResponseUnrewardedOrders);
        }

        private void OnResponseUnrewardedOrders(int code, string data, string message)
        {
            DHLog.Debug($"code {code} message {message} data {data}");
            doingRequest = false;
            if (code == 0)
            {
                // 直接设置为最大重试次数，防止再次进入
                currentQueryCount = QueryRetryCount;
                var response = DHUtility.Json.ToObject<UnrewardedOrdersResponse>(data);
                if (response.err_no != 0)
                {
                    ULogClient.ReportError(Log.ULogClient.TagPay, nameof(TryQueryUnrewardedOrders),
                        $"TryQueryUnrewardedOrders failed with result {data}");
                }
                else
                {
                    ULogClient.ReportInfo(Log.ULogClient.TagPay, nameof(TryQueryUnrewardedOrders),
                        $"TryQueryUnrewardedOrders success with result {data}");
                    // 处理订阅商品的补发奖励
                    if (response.orders != null)
                    {
                        foreach (var item in response.orders)
                        {
                            listener?.ProcessPurchase(new PayEventArgs()
                                {OrderId = item.order_id, ProductId = item.store_id});
                        }
                    }
                }
            }
            else
            {
                currentQueryCount++;
                ULogClient.ReportError(Log.ULogClient.TagPay, nameof(TryQueryUnrewardedOrders),
                    $"TryQueryUnrewardedOrders with status code {code} message {message}");
            }
        }

        #region Native Platform Messasge

        internal void AddNativeMessageHandle(string handleName, Action<string> handle)
        {
            if (messageHandlers.ContainsKey(handleName))
            {
                DHLog.Debug($"Already exist native message handle {handleName}");
                return;
            }

            messageHandlers.Add(handleName, handle);
        }

        internal void RemoveNativeMessageHandle(string handleName)
        {
            if (!messageHandlers.ContainsKey(handleName))
            {
                DHLog.Debug($"Don't exist native message handle {handleName}");
                return;
            }

            messageHandlers.Remove(handleName);
        }

        private void NativeNotifyCallback(string jsonArgs)
        {
            DHLog.Debug($"NativeNotifyCallback : jsonArgs={jsonArgs}");

            var argsDic = Json.Deserialize(jsonArgs) as Dictionary<string, object>;
            string methodName = argsDic["method"].ToString();
            string args = argsDic["argsJson"].ToString();

            DHLog.Debug($"NativeNotifyCallback : method = {methodName}, args = {args}");

            if (messageHandlers.TryGetValue(methodName, out var method))
            {
                method.Invoke(args);
            }
            else
            {
                DHLog.Warning($"Invalid method : {methodName}, args : {args}");
            }
        }

        #endregion


        #region Timeout Task

        public void StartTimeoutTask(IEnumerator task)
        {
            StartCoroutine(task);
        }

        public void StopTimeoutTask(IEnumerator task)
        {
            if (task == null)
            {
                return;
            }

            StopCoroutine(task);
        }

        public IEnumerator CreateTimeoutTask(float second, Action onTimeoutAction)
        {
            yield return new WaitForSecondsRealtime(second);

            onTimeoutAction?.Invoke();
        }

        #endregion
    }
}