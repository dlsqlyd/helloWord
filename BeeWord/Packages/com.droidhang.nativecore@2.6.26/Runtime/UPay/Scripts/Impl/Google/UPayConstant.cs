namespace DH.NativeCore.Google
{
    internal class UPayConstant
    {
        public const int Google_Success = 0;
        public const int Google_Cancel = 1;

        public const string Google_PurchaseToken = "purchaseToken";
        public const string Google_ProductType = "productType";
        
        public const int VerifyPayOrder_OK = 0;
        public const int VerifyPayOrder_OrderArgsFailed = 1;
        public const int VerifyPayOrder_ThirdVerifyFailed = 2;
        public const int VerifyPayOrder_AlreadyFinish = 9;
        /// <summary>
        /// 特殊状态码，如果出现此状态码，直接消耗订单，不做其他处理
        /// </summary>
        public const int VerifyPayOrder_FailedAndFinish = 3;
        
        //QQ游戏大厅错误码
        //public const int VerifyPayOrder_ = ;
        

        public const string VerifyOrder_OrderId = "order_id";
        public const string VerifyOrder_Currency = "currency";
        public const string VerifyOrder_Package = "package";
        public const string VerifyOrder_Plat = "plat";
        public const string VerifyOrder_StoreId = "store_id";
        public const string VerifyOrder_Account = "account";
        public const string VerifyOrder_UId = "uid";
        public const string VerifyOrder_PayType = "pay_type";
        public const string VerifyOrder_Token = "third_receipt";
        public const string VerifyOrder_ReceiptData = "receipt_data";
        public const string VerifyOrder_OrderCreate = "order_create";
        public const string VerifyOrder_PayPrice = "pay_price";
        public const string VerifyOrder_DeviceId = "device_id";
        public const string VerifyOrder_SId = "sid";
        public const string VerifyOrderRsp_Code = "code";
        public const string VerifyOrderRsp_ErrMsg = "errmsg";
        public const string VerifyOrderRsp_OrderId = "orderid";

        public const string Native_ErrorCode = "ErrorCode";
        public const string Native_Data = "Data";

    }
}