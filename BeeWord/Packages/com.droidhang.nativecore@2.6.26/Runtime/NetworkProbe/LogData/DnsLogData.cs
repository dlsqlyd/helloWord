namespace DH.NetworkProbe.LogData
{
    public sealed class DnsLogData
    {
        public string[] IpAddresses;
        public string Domain;
        public string Mode; // 解析方式
        public int ResolveTime; // ms
        public string ErrorMsg;
        public int Code;// 0 成功 -1 失败 1 超时
    }
}