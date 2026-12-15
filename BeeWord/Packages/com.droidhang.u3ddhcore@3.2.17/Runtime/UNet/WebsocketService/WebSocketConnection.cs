using System;
using System.Collections.Generic;
using System.Net;
using DH.UNet.Impl;
using DH.UNet.TCPService;
using DH.UNet.Utility;

namespace DH.UNet
{
    internal partial class WebSocketConnection : IUNetConnection
    {
        private string domainName;
        private WebSocketChannel masterChannel; 
        
        internal readonly UNetConnectConfiguration configuration;
        
        public string UniqueIdentifier => configuration.UniqueIdentifier;

        public UNetConnectStatus ConnectStatus
        {
            get
            {
                var status = masterChannel?.ConnectStatus ?? UNetConnectStatus.InvalidConnect;
                return status;
            }   
        }

        public string DomainName => domainName;

        public IPEndPoint IpEndPoint => throw new NotImplementedException("WebSocket 不支持 IPEndPoint.");

        public long ServerTimestamp
        {
            get
            {
                var serverTimestamp = masterChannel?.ServerTimestamp ?? 0;
                return serverTimestamp;
            }
        }

        public WebSocketConnection(UNetConnectConfiguration configuration)
        {
            this.configuration = configuration;
            InitializeMessagePools();
        }

        ~WebSocketConnection()
        {
            
        }
        
        private void SetMasterChannel(WebSocketChannel channel)
        {
            if (masterChannel != null)
            {
                return;
            }
                
            masterChannel = channel;
        }

        public void Update()
        {
            masterChannel?.Update();
        }

        public void Reconnect()
        {
            masterChannel?.Reconnect();
        }

        public void Connect(string domainName, int port)
        {
            Connect(domainName);
        }

        public void ConnectAsync(string domainName, int port)
        {
            Connect(domainName);
        }

        public void Connect(IPAddress ipAddress, int port)
        {
            throw new NotImplementedException();
        }

        public void Connect(string wsAddress)
        {
            ConnectInternal(wsAddress);
        }

        private void ConnectInternal(string wsAddress)
        {
            domainName = wsAddress;
            
            var channel = new WebSocketChannel(this, wsAddress);
            channel.Connect();
            
            //设置master channel
            SetMasterChannel(channel);
        }

        public void Close()
        {
            masterChannel?.Close();
            masterChannel = null;
        }

        public IUNetOutgoingMessage CreateMessage()
        {
            IUNetOutgoingMessage message = CreateOutgoingMessage(UNetOutgoingMessageType.UserData);
            return message; 
        }

        public UNetSendResult Send(IUNetOutgoingMessage message)
        {
            // waiting dns resolve
            if(masterChannel == null)
            {
                return UNetSendResult.FailedNotConnected;
            }

            var result = masterChannel.Send(message);
            return result;
        }

        public UNetSendResult Send(byte group, byte cmd, byte[] data)
        {
            if(masterChannel == null)
            {
                return UNetSendResult.FailedNotConnected;
            }
            
            var result = masterChannel.Send(group, cmd, data);
            return result;
        }

        public IUNetIncomingMessage ReadMessage()
        {
            IUNetIncomingMessage message = null;
            
            // waiting dns resolve
            if(masterChannel == null)
            {
                return null;
            }

            message = masterChannel.ReadMessage();
            return message;
        }

        public void RecycleMessage(IUNetIncomingMessage message)
        {
            Recycle((UNetIncomingMessage)message);
        }
        
    }
}