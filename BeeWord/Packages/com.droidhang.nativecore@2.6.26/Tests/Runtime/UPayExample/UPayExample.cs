using System;
using DH.NativeCore;
using UnityEngine;

namespace DH.Tests.Runtime
{
    public class UPayExample: MonoBehaviour, IPayListener,IPayAntiAddictionListener
    {
        private IPayController controller;
        private IPayExtension payExtension;
        private bool isInitialized = false;
        private string pendingProductId = string.Empty;

        private static UPayExample instance;

        public static UPayExample Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<UPayExample>();
                }

                return instance;
            }
        }

        private void Awake()
        {
            instance = this;
            
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            PayLoginRewardReq();
        }

        private void OnDestroy()
        {
            instance = null;
        }

        /// <summary>
        /// 由于支付信息和登录的账号角色信息绑定，所以需要在UPay初始化时，传入账号角色信息，唯一确定当前的支付结果属于那个账号角色；
        /// 所以，要求初始化必须在登录账号角色完成后进行
        /// </summary>
        public void Initialize(int accountId, int roleId, int serverId)
        {
            isInitialized = false;
            pendingProductId = string.Empty;

            ConfigurationBuilder builder = new ConfigurationBuilder();
            
#if UNITY_EDITOR
            builder.PayPlatform = PayPlatform.Fake;     //在Editor下使用的测试支付界面
#elif UNITY_IOS && !DOMESTIC
            builder.PayPlatform = PayPlatform.AppleStore;
#elif UNITY_ANDROID && !DOMESTIC
            builder.PayPlatform = PayPlatform.GoogleStore;
#elif DOMESTIC  //国内渠道
            builder.PayPlatform = PayPlatform.Domestic;
#endif
            
            ConfigurationBuilder.Metadata metadata =
                new ConfigurationBuilder.Metadata()
                {
                    Title = $"这是一个测试商品:{accountId}",
                    Description = $"摸金校尉带回来的有价值的宝贝:{roleId}:server:{serverId}",
                };

            if (builder.PayPlatform == PayPlatform.GoogleStore)
            {
                builder.AddProduct("com.droidhang.aod.a", ProductType.Consumable, "com.droidhang.aod.diamond2", metadata,"10");
                builder.AddProduct("com.droidhang.aod.b", ProductType.Consumable, "com.droidhang.aod.diamond3", metadata,"20");
                builder.AddProduct("com.droidhang.aod.c", ProductType.NonConsumable, "com.droidhang.aod.diamond4", metadata,"20");
                builder.AddProduct("com.droidhang.aod.d", ProductType.Subscription, "com.droidhang.aod.diamondx1", metadata,"30");
            }
            else if (builder.PayPlatform == PayPlatform.AppleStore)
            {
                builder.AddProduct("com.droidhang.aod.a", ProductType.Consumable, "com.droidhang.aod.diamond2", metadata,"10");
                builder.AddProduct("com.droidhang.aod.b", ProductType.Consumable, "com.droidhang.aod.diamond3", metadata,"20");
                builder.AddProduct("com.droidhang.aod.c", ProductType.NonConsumable, "com.droidhang.aod.diamond4", metadata,"20");
                builder.AddProduct("com.droidhang.aod.d", ProductType.Subscription, "com.droidhang.aod.diamondx1", metadata,"30");
            }

            //注册 支付 回调事件（IPayListener接口）
            UPay.InitializeStore(this, builder);
            //注册 支付防沉迷检查 回调事件（IPayAntiAddictionListener）
            UPay.InitializePayCheck(this);
        }
        
        /// <summary>
        /// 项目进行支付流程
        /// </summary>
        /// <param name="orderId">预下单生成的订单号</param>
        /// <param name="productId">项目内部定义的商品Id</param>
        public void Pay(string orderId, string productId)
        {
            if (!isInitialized)
            {
                //初始化失败，需要初始化成功后进行支付；可以做一些UI表现
                return;
            }

            if (!string.IsNullOrEmpty(pendingProductId))
            {
                //有未完成的支付商品，需要等待支付完成后，在进行支付；可以做UI表现提示玩家
                return;
            }

            pendingProductId = productId;
            
            //打开loading 界面
            //StartLoadingMask();
            
            //向GameServer进行下单操作
            PreOrder(productId);
        }
        
        /// <summary>
        /// 获取本地化的价格信息，只在Apple/Google平台有效
        /// </summary>
        /// <param name="productId">项目的商品id</param>
        /// <returns></returns>
        public string GetLocalizePrice(string productId)
        {
            return payExtension == null ? "" : payExtension.GetLocalizedPriceString(productId);
        }
        
        #region IPayListener
        
        /// <summary>
        /// 初始化失败后的回调
        /// </summary>
        /// <param name="reason">失败的原因</param>
        public void OnInitializeFailed(InitializationFailReason reason)
        {
            Debug.Log($"OnInitializeFailed, {reason}");
            
            isInitialized = false;
        }

        /// <summary>
        /// 初始化成功后的回调
        /// </summary>
        /// <param name="controller">初始化参数指定的平台Controller，用于拉起支付</param>
        /// <param name="extension">初始化参数指定的平台extension，用于获取平台的特定信息（例如：Google play的本地化价格信息）</param>
        public void OnInitialized(IPayController controller, IPayExtension extension)
        {
            this.controller = controller;
            if (extension is IGooglePayExtension payExtension)
            {
                this.payExtension = payExtension;
            }
            
            Debug.Log($"OnInitialized");
            
            isInitialized = true;
        }

        /// <summary>
        /// 支付失败回调
        /// </summary>
        /// <param name="reason">失败原因</param>
        /// <param name="errorMsg">第三方返回的错误信息</param>
        /// <param name="productId">购买失败的商品Id，有可能是null</param>
        public void OnPurchaseFailed(PayFailReason reason, string errorMsg, string productId)
        {
            Debug.Log($"OnPurchaseFailed : OnPurchaseFailed reason = {reason}");
            
            pendingProductId = string.Empty;
            
            //StopLoadingMask();
        }
        
        /// <summary>
        /// 支付成功的回调，项目接受后，开始处理奖励下发，此处保证订单已被消耗掉，可以添加付费上报事件
        /// </summary>
        /// <param name="eventArgs">购买成功的商品参数，包含productId， OrderId</param>
        public void ProcessPurchase(PayEventArgs eventArgs)
        {
            Debug.Log($"ProcessPurchase: OrderId = {eventArgs.OrderId}, ProductId = {eventArgs.ProductId}");
            
            PayRewardReq(eventArgs.OrderId, eventArgs.ProductId);
        }

        #endregion

        #region IPayAntiAddictionListener

        //防沉迷检测失败
        public void OnPayBeforeCheckFailed(string errorMsg)
        {
            Debug.Log($"Anti Addiction Failed, errMsg = {errorMsg}");
        }

        //防沉迷检测成功
        public void OnPayBeforeCheckSuccess(string json)
        {
            Debug.Log($"Anti Addiction Success, jsonMsg = {json}");
        }

        #endregion

        
        #region ULogic pay
        
        /// <summary>
        /// 预下单请求，由客户端发给GameServer
        /// </summary>
        /// <param name="productId"></param>
        private void PreOrder(string productId)
        {
            /*
            var product = controller.Products.GetProduct(productId);
            pay_pre_req prePayReq = new pay_pre_req();
            prePayReq.StoreId = product.ProductDefinition.StoreSpecificId;
            prePayReq.Plat = DH.NativeCore.UPay.GetPayPlatformName();
            prePayReq.Package = Application.identifier;
            prePayReq.DeviceId = DeviceUtility.GetShuMeiDroidHangID();
            prePayReq.Account = DH.NativeCore.UPay.AccountId().ToString();
            prePayReq.PayType = DH.NativeCore.UPay.GetPayNameWithPlatform(product);

            var data = ProtobufMessageHelper.Serialize(prePayReq);
            var connectId = UDH.GameData.Instance.ConnectId;
            NetworkCore.Instance.NetClient.Send(connectId, 11, 1, data);
            */
        }

        /// <summary>
        /// 预下单回调，由GameServer下单成功后，回调
        /// </summary>
        /// <param name="data"></param>
        private void PreOrderRsp(byte[] data)
        {
            Debug.Log($"PreOrderRsp");
            
            /*
            var rsp = new pay_pre_res();
            ProtobufMessageHelper.Deserialize(rsp, data);
            if (!rsp.IsSuccess)
            {
                return;
            }
            */
            //创建新增参数对象(拿到函数外创建)
            var orderId = "OrderId";
            controller.StartPay(orderId, pendingProductId);
        }

        /// <summary>
        /// 领取奖励请求，由客户端发给GameServer
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="productId"></param>
        private void PayRewardReq(string orderId, string productId)
        {
            /*
            var product = controller.Products.GetProduct(productId);
            pay_reward_req req = new pay_reward_req();
            req.OrderId = orderId;
            req.StoreId = product.ProductDefinition.StoreSpecificId;
            req.Package = Application.identifier;
            req.Account = DH.NativeCore.UPay.AccountId().ToString();
            
            var data = ProtobufMessageHelper.Serialize(req);
            var connectId = UDH.GameData.Instance.ConnectId;
            NetworkCore.Instance.NetClient.Send(connectId, 11, 2, data);
            */
        }

        /// <summary>
        /// 领取奖励响应，由GameServer返回给客户端，用于下发奖励；
        /// 具体下发奖励的规则，项目可以自定义
        /// </summary>
        /// <param name="data"></param>
        private void PayRewardRsp(byte[] data)
        {
            pendingProductId = string.Empty;
            
            /*
            Debug.Log($"PayRewardRsp");
            
            StopLoadingMask();
            
            pay_reward_res rsp = new pay_reward_res();
            ProtobufMessageHelper.Deserialize(rsp, data);
            if (!rsp.IsSuccess)
            {
                return;
            }

            var orderInfo = rsp.OrderInfo;
            UpdateGoldAmountTextByStoreId(orderInfo.StoreId);
            */
        }

        /// <summary>
        /// 玩家账号角色登录成功后，调用发给GameServer；用于获取订阅状态和因为异常未处理的订单
        /// </summary>
        private void PayLoginRewardReq()
        {
            /*
            pay_login_reward_req req = new pay_login_reward_req();
            req.Package = Application.identifier;
            req.Account = DH.NativeCore.UPay.AccountId().ToString();

            var data = ProtobufMessageHelper.Serialize(req);
            var connectId = UDH.GameData.Instance.ConnectId;
            NetworkCore.Instance.NetClient.Send(connectId, 11, 3, data);
            */
        }

        /// <summary>
        /// 玩家登录领奖、更新订阅的状态回调，gameServer回调给客户端，下发奖励；
        /// 项目可以根据需求，自定义
        /// </summary>
        /// <param name="data"></param>
        private void PayLoginRewardRsp(byte[] data)
        {
            /*
            Debug.Log($"PayLoginRewardRsp");
            
            pay_login_reward_res rsp = new pay_login_reward_res();
            ProtobufMessageHelper.Deserialize(rsp, data);
            if (rsp.OrderInfo == null)
            {
                return;
            }

            Debug.Log($"PayLoginRewardRsp : {rsp}");
            
            var orderInfos = rsp.OrderInfo;
            foreach (var orderInfo in orderInfos)
            {
                UpdateGoldAmountTextByStoreId(orderInfo.StoreId);
            }
            */
        }
        
        #endregion
        
    }
}