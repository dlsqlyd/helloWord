namespace DH.NetworkProbe
{
    internal sealed class ResponseData
    {
        public string data;
    }

    internal sealed class ConfigData
    {
        /// <summary>
        /// 权重 0-100 用于前端概率进行网络探测
        /// </summary>
        public int Weight;
        /// <summary>
        /// 所有探测行为的超时时间
        /// </summary>
        public int Timeout;
        /// <summary>
        /// 是否激活探测行为
        /// </summary>
        public bool Enable;
        /// <summary>
        /// 是否激活Tcp探测行为
        /// </summary>
        public bool EnableTcp;
        /// <summary>
        /// 是否激活Http探测行为
        /// </summary>
        public bool EnableHttp;
        /// <summary>
        /// 所有用于Http探测的地址
        /// </summary>
        public string[] HttpUrls;
        /// <summary>
        /// 所有用于Tcp探测的地址
        /// </summary>
        public string[] TcpServers;
    }
}