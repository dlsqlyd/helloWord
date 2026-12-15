namespace DH.NativeCore
{
    public interface IPayStore
    {
        /// <summary>
        /// Store是否已经初始化
        /// </summary>
        bool IsInitialize { get; }

        /// <summary>
        /// Player 是否已经初始化
        /// </summary>
        bool IsInitializePlayer{ get; }

        
        void Initialize(PayService service);

        void InitializePlayer();

        void StartPayNative(string storeProductId, ProductType productType, int price, string orderId,  string platformInfo);

        void QueryPendingTransaction();

        void ConsumeTransaction(string productId);

        void UpdateStore();
        
        void PauseStore();

        void ResumeStore();
    }
}