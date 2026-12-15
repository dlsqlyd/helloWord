namespace DH.Customer
{
    //登录客服服务器状态
    public enum CustomerNetworkState
    {
        None = 0,
        Connecting = 1,
        Disconnect = 2,
        Reconnecting = 3,
        Connected = 4,
    }

    // 客服登录状态
    public enum CustomerLoginState
    {
        None = 0,
        LoggingIn = 1,
        LoggedIn = 2,
        Logout = 3,
        LogError = 4,
    }
    
    public enum UCustomerUIKey
    {
        CustomerDlg,
        CustomerFormDlg,
        CustomerFormRecordDlg,
    }

    public enum ReceiveType
    {
        /// <summary>
        /// 客服回复的消息
        /// </summary>
        Customer = 1,
        /// <summary>
        /// 用户发起的工单
        /// </summary>
        User = 2,
    }
}