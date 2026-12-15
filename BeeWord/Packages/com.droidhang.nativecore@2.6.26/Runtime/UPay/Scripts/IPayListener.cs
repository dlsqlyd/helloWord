namespace DH.NativeCore
{
    public enum PayFailReason
    {
        InvalidProductId,
        NativePayFailed,
        OtherProductPaying,
        InitializeFailed,
        UserCancel,
        VerifyOrderIdFailed,
        InvalidOrderInfo,
        SubsChanged,
        PreOrderFail,
        QQPayFail,
    }

    public enum InitializationFailReason
    {
        None,
        NativeInitError,
    }

    public sealed class PayEventArgs
    {
        /// <summary>
        /// 项目支付时使用的OrderId
        /// </summary>
        public string OrderId { get; internal set; }

        /// <summary>
        /// 项目层设置的ProductId
        /// </summary>
        public string ProductId { get; internal set; }
    }
    
    public interface IPayListener
    {
        /// <summary>
        /// 初始化失败后的回调
        /// </summary>
        /// <param name="reason">失败的原因</param>
        void OnInitializeFailed(InitializationFailReason reason);
        
        /// <summary>
        /// 初始化成功后的回调
        /// </summary>
        /// <param name="controller">初始化参数指定的平台Controller，用于拉起支付</param>
        /// <param name="extension">初始化参数指定的平台extension，用于获取平台的特定信息（例如：Google play的本地化价格信息）</param>
        void OnInitialized(IPayController controller, IPayExtension extension);
        
        /// <summary>
        /// 支付失败回调
        /// </summary>
        /// <param name="reason">失败原因</param>
        /// <param name="errorMsg">第三方返回的错误信息</param>
        /// <param name="productId">购买失败的商品Id，有可能是null</param>
        void OnPurchaseFailed(PayFailReason reason, string errorMsg, string productId);
        
        /// <summary>
        /// 支付成功的回调，项目接受后，开始处理奖励下发，此处保证订单已被消耗掉，可以添加付费上报事件
        /// </summary>
        /// <param name="eventArgs">购买成功的商品参数，包含productId， OrderId</param>
        void ProcessPurchase(PayEventArgs eventArgs);
    }

    /// <summary>
    /// 支付平台的扩展功能，扩展功能需要在初始化成功后调用
    /// </summary>
    public interface IPayExtension
    {
        /// <summary>
        /// 获取本地化的Title（Google Play 后台配置的）
        /// </summary>
        /// <param name="productId">项目的商品Id</param>
        /// <returns></returns>
        string GetLocalizedTitle(string productId);
        
        /// <summary>
        /// 获取本地化的商品描述（Google Play 后台配置的）
        /// </summary>
        /// <param name="productId">项目的商品Id</param>
        /// <returns></returns>
        string GetLocalizedDescription(string productId);
        
        /// <summary>
        /// 获取本地化的价格信息，包含货币符号+价格，例如 "HK$0.99"
        /// 如果我们使用了字符图集，一定要确保包含所有国家的货币符号，否则会有显示问题
        /// </summary>
        /// <param name="productId">项目的商品Id</param>
        /// <returns></returns>
        string GetLocalizedPriceString(string productId);
        
        /// <summary>
        /// 来自Google/Apple后台配置的，货币代码，例如：HKD
        /// </summary>
        /// <param name="productId">项目的商品Id</param>
        /// <returns></returns>
        string GetPriceCurrencyCode(string productId);

        /// <summary>
        /// 来自Google/Apple后台配置的，价格信息，具体数值Google为：8.00(元) * 1000000 = 8000000；Apple后台为普通的0.99(元)=0.99(元)
        /// </summary>
        /// <param name="productId">项目的商品Id</param>
        /// <returns></returns>
        decimal GetLocalizedPrice(string productId);
    }

    /// <summary>
    /// 只支持Google Store，扩展功能需要在初始化成功后调用
    /// </summary>
    public interface IGooglePayExtension : IPayExtension
    {
        /// <summary>
        /// 来自Google/Apple后台配置的，价格信息，具体数值Google为：8.00(元) * 1000000 = 8000000
        /// </summary>
        /// <param name="productId">项目的商品Id</param>
        /// <returns></returns>
        decimal GetPriceAmountMicros(string productId);

        /// <summary>
        /// 来自Google/Apple后台配置的，字符串格式的价格信息，具体数值Google为：8.00(元) * 1000000 = 8000000
        /// </summary>
        /// <param name="productId">项目的商品Id</param>
        /// <returns>"8000000"</returns>
        string GetPriceAmountMicrosString(string productId);
    }

    /// <summary>
    /// 只支持Apple Store，扩展功能需要在初始化成功后调用
    /// </summary>
    public interface IApplePayExtension : IPayExtension
    {
        
    }
}