namespace DH.UNet.Message
{
    /// <summary>
    /// exchange key message
    /// </summary>
    internal class Rc4Object
    {
        public string key;
        public string value;
    }
    
    /// <summary>
    /// Group = 0, Cmd = 1
    /// </summary>
    internal class ReconnectReq
    {
        public ulong roleId { get; set; }
        public ulong session { get; set; }
        
        /// <summary>
        /// client收到的最后一个server数据包的Seq
        /// </summary>
        public uint seqCs { get; set; }
    }

    internal class ReconnectRsp
    {
        public int status { get; set; }
        
        /// <summary>
        /// server 收到client最后一个数据包的seq
        /// </summary>
        public uint seqCS { get; set; }
    }

    /// <summary>
    /// Group = 0, Cmd = 2
    /// </summary>
    internal class HeartBeatReq
    {
        public ulong timestamp { get; set; }
    }

    internal class HeartBeatRsp
    {
        public int status { get; set; }
    }

    /// <summary>
    /// Group = 0, Cmd = 9
    /// </summary>
    internal class KickNtfRsp
    {
        public string reason { get; set; }
    }
    
}