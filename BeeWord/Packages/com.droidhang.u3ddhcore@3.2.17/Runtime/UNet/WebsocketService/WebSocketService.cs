using System;
using System.Net;
using UnityEngine;

namespace DH.UNet
{
    internal partial class WebSocketService : IUNetChannelService
    {
        public UNetServiceType ServiceType => configuration.ServiceType;
        
        private UNetConfiguration configuration;

        #region Implement MonoBehavior

        internal void Update()
        {
            NetworkLoop();
        }

        #endregion

        #region Implement IUNetChannelService
        
        public void Start(UNetConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public void Shutdown()
        {
            ShutdownAllConnections();
        }

        public void Connect(UNetConnectConfiguration configuration, string domainName, int port)
        {
            var connection = new WebSocketConnection(configuration);
            connection.Connect(domainName, port);
            AddConnection(configuration.UniqueIdentifier, connection);
        }

        public void ConnectAsync(UNetConnectConfiguration configuration, string domainName, int port)
        {
            Connect(configuration, domainName, port);
        }

        public void Connect(UNetConnectConfiguration configuration, IPAddress ipAddress, int port)
        {
            throw new NotImplementedException("WebSocket 不支持使用ipAddress方式，请使用域名方式");
        }

        public void Reconnect(string uniqueIdentifier)
        {
            IUNetConnection connection = GetConnection(uniqueIdentifier);
            connection?.Reconnect();
        }

        public void Close(string uniqueIdentifier)
        {
            IUNetConnection connection = GetConnection(uniqueIdentifier);
            connection?.Close();
            RemoveConnection(uniqueIdentifier);
        }

        public UNetConnectStatus GetConnectStatus(string uniqueIdentifier)
        {
            IUNetConnection connection = GetConnection(uniqueIdentifier);
            if (connection != null)
            {
                return connection.ConnectStatus;
            }
            
            return UNetConnectStatus.InvalidConnect;
        }

        public string GetConnectIP(string uniqueIdentifier)
        {
            IUNetConnection connection = GetConnection(uniqueIdentifier);
            if (connection == null)
            {
                return string.Empty;
            }

            return (connection as WebSocketConnection).DomainName;
        }

        public long GetConnectServerTimestamp(string uniqueIdentifier)
        {
            IUNetConnection connection = GetConnection(uniqueIdentifier);
            if (connection == null)
            {
                return 0;
            }

            return connection.ServerTimestamp;
        }

        public IUNetOutgoingMessage CreateMessage(string uniqueIdentifier)
        {
            IUNetConnection connection = GetConnection(uniqueIdentifier);
            return connection?.CreateMessage();
        }

        public UNetSendResult Send(string uniqueIdentifier, IUNetOutgoingMessage message)
        {
            IUNetConnection connection = GetConnection(uniqueIdentifier);
            return connection.Send(message);
        }

        public UNetSendResult Send(string uniqueIdentifier, byte @group, byte cmd, byte[] data)
        {
            IUNetConnection connection = GetConnection(uniqueIdentifier);
            return connection.Send(group, cmd, data);
        }

        public IUNetIncomingMessage ReadMessage(string uniqueIdentifier)
        {
            IUNetConnection connection = GetConnection(uniqueIdentifier);
            return connection?.ReadMessage();
        }

        public IUNetIncomingMessage ReadMessageAsync(string uniqueIdentifier)
        {
            return ReadMessage(uniqueIdentifier);
        }

        public void RecycleMessage(string uniqueIdentifier, IUNetIncomingMessage message)
        {
            IUNetConnection connection = GetConnection(uniqueIdentifier);
            connection?.RecycleMessage(message);
        }
        
        #endregion
        
    }
}