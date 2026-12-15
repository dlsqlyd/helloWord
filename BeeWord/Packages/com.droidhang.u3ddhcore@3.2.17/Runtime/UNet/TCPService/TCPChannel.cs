using System;
using System.Net;
using System.Net.Sockets;
using DH.UNet.Impl;
using DH.UNet.UNet.Base.Impl;
using DH.UNet.Utility;

namespace DH.UNet.TCPService
{
    internal partial class TCPChannel : IUNetChannel
    {
        private readonly UNetChannelMessageService messageService;
        private readonly TCPConnection ownerConnection;

        /// <summary>
        /// internal actual status
        /// </summary>
        private UNetConnectStatus actualStatus;
        
        /// <summary>
        /// visible connect status
        /// </summary>
        private UNetConnectStatus visibleStatus;

        public UNetConnectStatus ConnectStatus
        {
            get
            {
                return connectContext == UNetConnectContext.Reconnect ? UNetConnectStatus.Reconnecting : visibleStatus;
            }
        }
        
        /// <summary>
        /// 最近一个心跳包同步的服务器当前时间戳 ms
        /// </summary>
        public long ServerTimestamp => serverTimestamp;
        
        public TCPChannel(TCPConnection ownerConnection, IPEndPoint endPoint)
        {
            this.ownerConnection = ownerConnection;
            messageService = new UNetChannelMessageService();
            
            InitializeReceive();
            InitializeSend();
            InitializeConnect(endPoint);
            InitializeHeartBeat();
            InitializeReconnect();
            
#if DH_DEBUG
            UNetStatistics.RegisterConnect(ownerConnection.UniqueIdentifier, 
                o =>
            {
                if (o is UNetOutgoingMessage tempMessage)
                {
                    sendMessageQueue.Enqueue(tempMessage);
                }
            }, 
                o =>
            {
                if (o is UNetIncomingMessage tempMessage)
                {
                    receiveMessageQueue.Enqueue(tempMessage);
                }
            });
#endif
        }
        
        public void Update()
        {
            if (visibleStatus == UNetConnectStatus.Unconnected)
            {
                return;
            }
            
            try
            {
                SendUpdate();
                ReceiveUpdate();
                HeartBeat();
                UpdateTimer();
                UpdateSmartReconnect();
            }
            catch (Exception e)
            {
                LogError(UNetErrorCode.ExceptionError, $"Channel update throw exception : {e}");
            }
        }

        public void Reconnect()
        {
            if (actualStatus != UNetConnectStatus.Disconnected 
                && actualStatus != UNetConnectStatus.Connected)
            {
                return;
            }
            
            internalReconnectFlag = false;
            
            LogDebug($"Begin force reconnect : {tryReconnectCount}");

            PrepareReconnect();
            
            TryConnectNewConnect();
        }

        public void Connect(IPAddress ipAddress, int port)
        {
            ConnectInternalAsync();
        }

        public void Close()
        {
#if DH_DEBUG
            UNetStatistics.UnRegisterConnect(ownerConnection.UniqueIdentifier);
#endif
            
            Disconnect();
            
            waitingSendMessagesQueue.Clear();
            alreadySendMessagesQueue.Clear();
            alreadySendExchangeStack.Clear();
            serverDisconnectMessageQueue.Clear();

            ClearSendReceiveMessageQueue();
            
            SetConnectContext(UNetConnectContext.Invalid);
            SetActualStatus(UNetConnectStatus.Unconnected);
            SetVisibleStatus(UNetConnectStatus.Unconnected);
            
            receiveBuffer.Dispose();
            sendStream.Dispose();
        }
        
        public UNetSendResult Send(IUNetOutgoingMessage message)
        {
            // if (visibleStatus != UNetConnectStatus.Connected)
            // {
            //     return UNetSendResult.FailedNotConnected;
            // }
            
            var result = SendInternal((UNetOutgoingMessage)message);
            return result;
        }

        public UNetSendResult Send(byte group, byte cmd, byte[] data)
        {
            // if (visibleStatus != UNetConnectStatus.Connected)
            // {
            //     return UNetSendResult.FailedNotConnected;
            // }
            
            var outgoingMessage = ownerConnection.CreateOutgoingMessage(UNetOutgoingMessageType.UserData);
            outgoingMessage.Encode(group, cmd, data);
            var result = SendInternal(outgoingMessage);
            return result;
        }

        public IUNetIncomingMessage ReadMessage()
        {
            UNetIncomingMessage message = null;
            releasedIncomingMessage.TryDequeue(out message);
            return message;
        }
    }
}