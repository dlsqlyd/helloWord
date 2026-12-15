
namespace DH.NativeCore
{
    
    internal interface IPayNativeCallback
    {
        /// <summary>
        /// 原生支付成功回调
        /// </summary>
        void OnNativePay(string json);
        
    }
    
}