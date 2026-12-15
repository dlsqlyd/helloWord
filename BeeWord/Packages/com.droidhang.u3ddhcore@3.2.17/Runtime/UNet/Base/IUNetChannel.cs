using System.Net;

namespace DH.UNet
{
    internal interface IUNetChannel
    {
        UNetConnectStatus ConnectStatus { get; }
        IPEndPoint RemoteEndPoint { get; }
        long ServerTimestamp { get; }

        void Update();
        void Reconnect();
        void Connect(IPAddress ipAddress, int port);
        void Close();
        UNetSendResult Send(IUNetOutgoingMessage message);
        UNetSendResult Send(byte group, byte cmd, byte[] data);
        IUNetIncomingMessage ReadMessage();
    }
}