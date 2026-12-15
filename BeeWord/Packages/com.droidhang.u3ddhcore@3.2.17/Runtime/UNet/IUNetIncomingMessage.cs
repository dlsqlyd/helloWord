namespace DH.UNet
{
    public interface IUNetIncomingMessage
    {
        UNetIncomingMessageType MessageType { get; }
        byte Version { get; }
        bool IsCompress { get; }
        uint Seq { get; }
        byte Group { get; }
        byte CMD { get; }
        byte[] Data { get; }

        int ErrorCode { get; }
        
        string ErrorMsg { get; }
        
        string Domain { get; }
        
        string ServerAddress { get; }
        
        int Port { get; }
        
        long ResolveTime { get; }

        UNetConnectStatus ConnectStatus { get; }
        
        /// <summary>
        /// 心跳包同步的UGate服务器的时间戳，单位是ms，代表服务器当前时间，只在MessageType=HeartBeatMessage时有效。
        /// </summary>
        long HeartbeatSyncTimestamp { get; }
    }
}