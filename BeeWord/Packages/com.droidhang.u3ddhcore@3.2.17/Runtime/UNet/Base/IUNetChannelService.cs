using System.Net;

namespace DH.UNet
{
    internal interface IUNetChannelService
    {
        UNetServiceType ServiceType { get; }

        void Start(UNetConfiguration configuration);

        void Shutdown();
        
        void Connect(UNetConnectConfiguration configuration, string domainName, int port);

        void ConnectAsync(UNetConnectConfiguration configuration, string domainName, int port);
        void Connect(UNetConnectConfiguration configuration, IPAddress ipAddress, int port);
        void Reconnect(string uniqueIdentifier);
        void Close(string uniqueIdentifier);

        UNetConnectStatus GetConnectStatus(string uniqueIdentifier);
        string GetConnectIP(string uniqueIdentifier);
        long GetConnectServerTimestamp(string uniqueIdentifier);
        IUNetOutgoingMessage CreateMessage(string uniqueIdentifier);
        UNetSendResult Send(string uniqueIdentifier, IUNetOutgoingMessage message);
        UNetSendResult Send(string uniqueIdentifier, byte group, byte cmd, byte[] data);
        IUNetIncomingMessage ReadMessage(string uniqueIdentifier);
        /// <summary>
        /// 不使用主线程同步的方法读取消息
        /// 直接ConcurrentQueue的线程安全特性，直接读取消息
        /// </summary>
        /// <param name="uniqueIdentifier"></param>
        /// <returns></returns>
        IUNetIncomingMessage ReadMessageAsync(string uniqueIdentifier);
        void RecycleMessage(string uniqueIdentifier, IUNetIncomingMessage message);
        
    }
}