namespace DH.NetworkProbe.LogData
{
    internal sealed class HttpLogData
    {
        public string RemoteIp;
        public string Domain;
        public int ResolveTime; // 请求成功耗时
        public string ErrorMsg;
        public int Code; // 0 成功 -1 失败 1 超时
    }
}