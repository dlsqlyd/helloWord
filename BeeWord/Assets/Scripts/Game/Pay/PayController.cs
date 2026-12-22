#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
#if BEEWORD_DH_ONLINE
using DH.Launch;
#endif
using SP.Framework;
#if BEEWORD_DH_ONLINE
using DH.NativeCore;
#endif
using Slot.Config;
using Qd.Proto;
using Google.Protobuf;
#if BEEWORD_DH_ONLINE
using DH.NativeCore.Platform;
#endif
using DHFramework;
using Slot.Data;
using UnityEngine;
#if BEEWORD_DH_ONLINE
using DH.HotService;
#endif
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class PayController : BaseController<PayController>
    {
#if BEEWORD_DH_ONLINE
        private IPayController controller;
#endif
#if BEEWORD_DH_ONLINE
        private IPayExtension payExtension;
#endif
        private bool isInitialized = false;
        private string pendingProductId = string.Empty;
        private int pendingCfgId = 0;
        public bool IsIOSExamine { get; private set; }

        [Preserve]
        PayController()
        {
#if (UNITY_IOS)
            IsIOSExamine = HotUpdateUtils.IsReviewCluster();
#elif (UNITY_WEBGL || WECHAT_MINI)
            IsIOSExamine = HotUpdateUtils.IsReviewCluster();
#else
            IsIOSExamine = false;
#endif
        }

        public void Initialize()
        {
            isInitialized = false;
            pendingProductId = string.Empty;
            pendingCfgId = 0;

#if BEEWORD_DH_ONLINE
            ConfigurationBuilder builder = new ConfigurationBuilder();

            builder.PayPlatform = GetPayPlatform();

            DHLog.Debug($"[PayController] 平台 ：{builder.PayPlatform.ToString()}");

            ConfigurationBuilder.Metadata metadata = new ConfigurationBuilder.Metadata()
            {
                Title = string.Empty,
                Description = string.Empty,
            };

            var cfgs = ConfigCenter.RechargeCfgColl.DataItems;
            foreach (var cfg in cfgs)
            {
#if UNITY_WEBGL && Mr_MiNi && !UNITY_EDITOR
                builder.AddProduct(cfg.PayId.ToString(), ProductType.Consumable, cfg.PayId, metadata, cfg.PriceCn);
#else
                builder.AddProduct(cfg.PayId.ToString(), ProductType.Consumable, cfg.PayId, metadata);
#endif
            }

            //注册 支付 回调事件（IPayListener接口）
            UPay.InitializeStore(this, builder);
#endif
        }

        /// <summary>
        /// 客户端进行支付流程
        /// </summary>
        /// <param name="productId">项目内部定义的商品Id，Recharge表里的Id</param>
        public void Pay(int productId)
        {
            if (!isInitialized)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRecharge1));
                return;
            }
#if UNITY_WEBGL && Mr_MiNi && !UNITY_EDITOR
#else
            if (!string.IsNullOrEmpty(pendingProductId))
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRecharge2));
                return;
            }
#endif
            var cfg = ConfigCenter.RechargeCfgColl.GetDataById(productId);
            pendingProductId = cfg.PayId;
            pendingCfgId = productId;
            GameEvent.PayContainer.TriggerEvent(PayEventType.DisableClick);

            // 向GameServer进行下单操作
            SendPrePay(productId);
        }

        #region IPayListener

        /// <summary>
        /// 初始化失败后的回调
        /// </summary>
        /// <param name="reason">失败的原因</param>
#if BEEWORD_DH_ONLINE
        public void OnInitializeFailed(InitializationFailReason reason)
        {
            DHLog.Error($"IPayListener OnInitializeFailed reason = {reason}");

            isInitialized = false;
        }
#endif

        /// <summary>
        /// 初始化成功后的回调
        /// </summary>
        /// <param name="controller">初始化参数指定的平台Controller，用于拉起支付</param>
        /// <param name="extension">初始化参数指定的平台extension，用于获取平台的特定信息（例如：Google play的本地化价格信息）</param>
#if BEEWORD_DH_ONLINE
        public void OnInitialized(IPayController controller, IPayExtension extension)
        {
            DHLog.Debug($"IPayListener OnInitialized " + (extension != null));

            this.controller = controller;
            // if (extension is IGooglePayExtension payExtension)
            // {
                this.payExtension = extension;
            // }

            isInitialized = true;
        }
#endif

        /// <summary>
        /// 支付失败回调
        /// </summary>
        /// <param name="reason">失败原因</param>
        /// <param name="errorMsg">第三方返回的错误信息</param>
        /// <param name="productId">购买失败的商品Id，有可能是null</param>
#if BEEWORD_DH_ONLINE
        public void OnPurchaseFailed(PayFailReason reason, string errorMsg, string productId)
        {
            string errMsg = $"IPayListener OnPurchaseFailed reason = {reason}";
            DHLog.Error(errMsg);

            var showToast = true;
            pendingProductId = string.Empty;
            pendingCfgId = 0;
            switch (reason)
            {
                case PayFailReason.OtherProductPaying:
                    errMsg = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRecharge4);
                    break;
                case PayFailReason.UserCancel:
                    errMsg = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRecharge3);
                    break;
                case PayFailReason.PreOrderFail:
                    errMsg = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRecharge5);
                    break;
                case PayFailReason.InvalidProductId:
                    errMsg =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRecharge6);
                    break;
                case PayFailReason.NativePayFailed:
                    errMsg = errorMsg;
#if UNITY_WEBGL && Mr_MiNi && !UNITY_EDITOR
                    showToast = true;
#endif
                    break;
                case PayFailReason.VerifyOrderIdFailed:
                    errMsg =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRecharge7);
                    break;
                case PayFailReason.InvalidOrderInfo:
                    errMsg =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRecharge8);
                    break;
                case PayFailReason.SubsChanged:
                    errMsg = errorMsg;
                    break;
                case PayFailReason.QQPayFail:
                    errMsg =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRecharge9); 
                    break;
                case PayFailReason.InitializeFailed:
                    errMsg =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRecharge10);
                    break;
            }


            if (showToast)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString("支付失败"));
            }
            else
            {
                GameUtils.ShowToast(errMsg);
            }
            GameEvent.PayContainer.TriggerEvent(PayEventType.EnableClick);
        }
#endif

        /// <summary>
        ///  支付成功的回调，项目接受后，开始处理奖励下发，此处保证订单已被消耗掉，可以添加付费上报事件
        /// </summary>
        /// <param name="eventArgs">购买成功的商品参数，包含productId， OrderId</param>
#if BEEWORD_DH_ONLINE
        public void ProcessPurchase(PayEventArgs eventArgs)
        {
            DHLog.Debug($"IPayListener ProcessPurchase: OrderId = {eventArgs.OrderId}, ProductId = {eventArgs.ProductId}");

            if (eventArgs.ProductId == pendingProductId)
            {
                SendRewardPay(eventArgs.OrderId, eventArgs.ProductId);
            }
            else
            {
                SendLoginRewardPay(eventArgs.OrderId, eventArgs.ProductId);
            }

            GameEvent.PayContainer.TriggerEvent(PayEventType.EnableClick);
        }
#endif

        #endregion

        /// <summary>
        /// 预下单请求，由客户端发给GameServer
        /// </summary>
        /// <param name="productId"></param>
        private void SendPrePay(int productId)
        {
            if (!IsIOSExamine)
            {
                var reqPrePay = new ReqPrePay();
                reqPrePay.App = CreateAppInfo();
                reqPrePay.RechargeId = productId;
                ManagerCenter.NetMgr.Send(ReqGameMsg.ReqPrePay, reqPrePay);
            }
            else
            {
                var reqPrePay = new ReqShenHePrePay();
                reqPrePay.App = CreateAppInfo();
                reqPrePay.RechargeId = productId;
                ManagerCenter.NetMgr.Send(ReqGameMsg.ReqShenHePrePay, reqPrePay);
            }
        }

        /// <summary>
        /// 支付领奖
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="productId"></param>
        private void SendRewardPay(string orderId, string productId)
        {
            if (!IsIOSExamine)
            {
                var reqRewardPay = new ReqRewardPay();
                reqRewardPay.App = CreateAppInfo();
                reqRewardPay.OrderId = orderId;
                reqRewardPay.StoreId = productId;
                reqRewardPay.CurrencyInfo = CreateCurrencyInfo(productId);
                ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRewardPay, reqRewardPay);
            }
            else
            {
                var reqRewardPay = new ReqShenHeRewardPay();
                reqRewardPay.App = CreateAppInfo();
                reqRewardPay.OrderId = orderId;
                reqRewardPay.StoreId = productId;
                reqRewardPay.CurrencyInfo = CreateCurrencyInfo(productId);
                ManagerCenter.NetMgr.Send(ReqGameMsg.ReqShenHeRewardPay, reqRewardPay);
            }
        }

        /// <summary>
        /// 补单奖励
        /// </summary>
        /// <param  name="orderId"></param>
        /// <param name="productId"></param>
        private void SendLoginRewardPay(string orderId, string productId)
        {
            var reqLoginRewardPay = new ReqLoginRewardPay();

            reqLoginRewardPay.App = CreateAppInfo();

            reqLoginRewardPay.OrderId = orderId;

            reqLoginRewardPay.StoreId = productId;

            reqLoginRewardPay.CurrencyInfo = CreateCurrencyInfo(productId);

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqLoginRewardPay, reqLoginRewardPay);
        }

        /// <summary>
        /// 看广告
        /// </summary>
        public void SendLookAdvComplete()
        {
            var data = new ReqLookAdvComplete();

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqLookAdvComplete, data);
        }

        private appInfo CreateAppInfo()
        {
            var appInfo = new appInfo();
#if BEEWORD_DH_ONLINE
            appInfo.DeviceId = DeviceUtility.GetShuMeiDroidHangID();
            appInfo.Package = DeviceUtility.GetBundleId();
            appInfo.Plat = UPay.GetPayPlatformName();
#endif
            appInfo.PayType = "inapp";
            return appInfo;
        }

        private currencyInfo CreateCurrencyInfo(string productId)
        {
            var currencyInfo = new currencyInfo();
            currencyInfo.Price = (UInt64)GetLocalizePriceDecimal(productId);
            currencyInfo.Type = GetPriceCurrencyCode(productId);
            return currencyInfo;
        }

        /// <summary>
        /// 获取本地化的价格信息，只在Apple/Google平台有效
        /// </summary>
        /// <param name="productId">项目的商品id</param>
        /// <returns></returns>
        public string GetLocalizePrice(string productId)
        {
            var cfgList = ConfigCenter.RechargeCfgColl.GetDataByPayId(productId);

            if (cfgList == null || cfgList.Count == 0)
            {
                DHLog.Error($"没有找到produceId为{productId}对应的配置");
                return "";
            }

            var cfg = cfgList[0];
            string priceStr = cfg.PriceCnStr;
            string targetPriceStr = "";
#if BEEWORD_DH_ONLINE
#if UNITY_WEBGL && Mr_MiNi && !UNITY_EDITOR
            targetPriceStr = priceStr;
#else
            targetPriceStr = payExtension == null ? priceStr : payExtension.GetLocalizedPriceString(cfg.PayId.ToString());
#endif

            if (payExtension != null)
            {
                DHLog.Debug($"GetLocalizePrice{productId} is {targetPriceStr}");
            }
#else
targetPriceStr = priceStr;
#endif

            return targetPriceStr;
        }

        /// <summary>
        /// 获取本地化的价格信息，只在Apple/Google平台有效
        /// </summary>
        /// <param name="productId">项目的商品id</param>
        /// <returns></returns>
        public double GetLocalizePriceDecimal(string productId)
        {
            var cfgList = ConfigCenter.RechargeCfgColl.GetDataByPayId(productId);

            if (cfgList == null || cfgList.Count == 0)
            {
                DHLog.Error($"没有找到produceId为{productId}对应的配置");
                return 0;
            }

            var cfg = cfgList[0];
            double targetPrice;
#if BEEWORD_DH_ONLINE
#if UNITY_WEBGL && Mr_MiNi && !UNITY_EDITOR
            targetPrice = Convert.ToDouble(cfg.PriceCn);
#else
            targetPrice = payExtension == null ? cfg.Price : (double)payExtension.GetLocalizedPrice(cfg.PayId.ToString());
#endif
            if (payExtension != null)
            {
                DHLog.Debug($"GetLocalizePrice{productId} is {targetPrice}");
            }
#else
targetPrice = cfg.Price;
#endif

            DHLog.Debug("=====GetLocalizePriceDecimal==productId = " +productId+ "  /  cfg.PriceCn =" + cfg.PriceCn + "  /  targetPrice = " + targetPrice + " uint price = " +
                        (UInt64)targetPrice);
            return targetPrice;
        }

        /// <summary>
        /// 获取本地化的价格信息类型，只在Apple/Google平台有效
        /// </summary>
        /// <param name="productId">项目的商品id</param>
        /// <returns></returns>
        public string GetPriceCurrencyCode(string productId)
        {
            var cfgList = ConfigCenter.RechargeCfgColl.GetDataByPayId(productId);

            if (cfgList == null || cfgList.Count == 0)
            {
                DHLog.Error($"没有找到produceId为{productId}对应的配置");
                return "";
            }

            var cfg = cfgList[0];
#if BEEWORD_DH_ONLINE
            var currencyCode = payExtension == null ? "" : payExtension.GetPriceCurrencyCode(cfg.PayId.ToString());

            if (payExtension != null)
            {
                DHLog.Debug($"GetPriceCurrencyCode{productId} is {currencyCode}");
            }
#else
            var currencyCode = string.Empty;
#endif

            return currencyCode;
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPrePay, HandleRspPrePay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRewardPay, HandleRspRewardPay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLoginRewardPay, HandleRspLoginRewardPay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspShenHePrePay, HandleRspShenHePrePay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspShenHeRewardPay, HandleRspShenHeRewardPay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookAdvComplete, HandleRspLookAdvComplete);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPrePay, HandleRspPrePay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRewardPay, HandleRspRewardPay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLoginRewardPay, HandleRspLoginRewardPay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspShenHePrePay, HandleRspShenHePrePay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspShenHeRewardPay, HandleRspShenHeRewardPay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookAdvComplete, HandleRspLookAdvComplete);
        }

        private void HandleRspPrePay(IMessage message)
        {
            var data = message as RspPrePay;
            if (data.Status == 0)
            {
                DHLog.Debug($"RspPrePay Succ");
#if BEEWORD_DH_ONLINE
                controller.StartPay(data.OrderId, pendingProductId);
#endif
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspPrePay, data.Status);
                GameEvent.PayContainer.TriggerEvent(PayEventType.EnableClick);

                pendingProductId = string.Empty;
                pendingCfgId = 0;
            }
        }

        private void HandleRspShenHePrePay(IMessage message)
        {
            var data = message as RspShenHePrePay;
            if (data.Status == 0)
            {
                DHLog.Debug($"RspShenHePrePay Succ");
#if BEEWORD_DH_ONLINE
                controller.StartPay(data.OrderId, pendingProductId);
#endif
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspShenHePrePay, data.Status);
                GameEvent.PayContainer.TriggerEvent(PayEventType.EnableClick);

                pendingProductId = string.Empty;
                pendingCfgId = 0;
            }
        }

        private void HandleRspRewardPay(IMessage message)
        {
            var data = message as RspRewardPay;
            if (data.Status == 0)
            {
                if (pendingCfgId > 0)
                {
                    DHLog.Debug($"RspRewardPay Succ");
                    DataEvent.PayContainer.TriggerEvent(Data.PayEventType.PayReward, pendingCfgId, false, data.Rewards);
                    GameEvent.PayContainer.TriggerEvent(Game.PayEventType.PayReward, pendingCfgId, data.Rewards);
                }
                else
                {
                    DHLog.Error($"RspRewardPay Status = 0, But Parse ProductId Fail, {pendingProductId}, {pendingCfgId}");
                }
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspRewardPay, data.Status);
            }

            pendingProductId = string.Empty;
            pendingCfgId = 0;
        }

        private void HandleRspShenHeRewardPay(IMessage message)
        {
            var data = message as RspShenHeRewardPay;
            if (data.Status == 0)
            {
                if (pendingCfgId > 0)
                {
                    DHLog.Debug($"RspShenHeRewardPay Succ");
                    DataUtils.AddReward(data.Rewards);
                    GameUtils.ShowServerRewards(data.Rewards);
                }
                else
                {
                    DHLog.Error($"RspShenHeRewardPay Status = 0, But Parse ProductId Fail, {pendingProductId}, {pendingCfgId}");
                }
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspShenHeRewardPay, data.Status);
            }

            pendingProductId = string.Empty;
            pendingCfgId = 0;
        }

        private void HandleRspLookAdvComplete(IMessage message)
        {
            var data = message as RspLookAdvComplete;
            if (data.Status == 0)
            {
                if (data.Times == 10)
                {
                    TrackEventUtil.TrackEvent(TrackEventUtil.view_10_ads);
                }
                else if (data.Times == 20)
                {
                    TrackEventUtil.TrackEvent(TrackEventUtil.view_20_ads);
                }
                else if (data.Times == 50)
                {
                    TrackEventUtil.TrackEvent(TrackEventUtil.view_50_ads);
                }
            }
        }

        private void HandleRspLoginRewardPay(IMessage message)
        {
            var data = message as RspLoginRewardPay;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspLoginRewardPay, data.Status);
            }
            else
            {
                DHLog.Debug($"补单奖励领取成功，后端会走邮件接口，发放到邮件");
            }

            pendingProductId = string.Empty;
            pendingCfgId = 0;
        }

#if BEEWORD_DH_ONLINE
        private PayPlatform GetPayPlatform()
        {
#if UNITY_WEBGL && Mr_MiNi && !UNITY_EDITOR
            return PayPlatform.MiniProgram;
#endif
            if (Application.isMobilePlatform) //移动平台
            {
                var isReleaseMode = StartupEntry.Instance.StartupConfig.EnableRelease ||
                                    DataCenter.GmData.SimulateEnvironment;
                if (Application.platform == RuntimePlatform.Android)
                {
                    if (isReleaseMode)
                    {
#if DOMESTIC
                        //国内渠道
                        return PayPlatform.Domestic;
#else
                        return PayPlatform.GoogleStore;
#endif
                    }

                    return PayPlatform.Fake;
                }

                if (Application.platform == RuntimePlatform.IPhonePlayer)
                {
                    if (isReleaseMode)
                    {
                        return PayPlatform.AppleStore;
                    }

                    return PayPlatform.Fake;
                }

                DHLog.Error("不支持的移动平台");
                return PayPlatform.Fake;
            }

            return PayPlatform.Fake;
        }
#endif
    }
}
#endif  // [disabled]
