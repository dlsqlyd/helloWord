using System.Net;

namespace DH.UNet
{
    internal interface IUNetConnection
    {
        string UniqueIdentifier { get; }
        UNetConnectStatus ConnectStatus { get; }
        IPEndPoint IpEndPoint { get; }
        long ServerTimestamp { get; }

        void Update();

        void Close();

        void Reconnect();
        void Connect(string domainName, int port);
        void ConnectAsync(string domainName, int port);
        void Connect(IPAddress ipAddress, int port);

        IUNetOutgoingMessage CreateMessage();

        UNetSendResult Send(IUNetOutgoingMessage message);

        UNetSendResult Send(byte group, byte cmd, byte[] data);

        IUNetIncomingMessage ReadMessage();

        void RecycleMessage(IUNetIncomingMessage message);
    }
}