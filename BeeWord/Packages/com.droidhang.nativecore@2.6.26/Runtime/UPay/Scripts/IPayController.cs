using System;

namespace DH.NativeCore
{
    public interface IPayController
    {
        /// <summary>
        /// 当前所有商品信息
        /// </summary>
        ProductCollection Products { get; }

        /// <summary>
        /// 开始支付流程
        /// </summary>
        /// <param name="orderId">预下单返回的订单号</param>
        /// <param name="productId">商品的productId （游戏ProductId）</param>
        void StartPay(string orderId, string productId);

        /// <summary>
        /// 打开SDK内部支付商城，目前只支持Xsolla支付平台
        /// </summary>
        void OpenStore();

        /// <summary>
        /// 重置
        /// </summary>
        void ResumeStore();
    }
}