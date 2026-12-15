namespace DH.NetworkProbe.LogData
{
    internal sealed class TcpLogData
    {
        public string RemoteIp;
        public string Domain;
        public int ConnectTime; // ms
        public string ErrorMsg;
        public int Code;// 0 成功 -1 失败 1 超时
    }
}