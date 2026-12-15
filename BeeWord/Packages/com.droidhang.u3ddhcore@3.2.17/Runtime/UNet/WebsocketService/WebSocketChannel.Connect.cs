using System;
using DH.UNet.Impl;
using DH.UNet.Utility;
using UnityWebSocket;

namespace DH.UNet
{
    internal partial class WebSocketChannel
    {
        private IWebSocket socket;
        private string domain;
        
        private UNetConnectContext connectContext = UNetConnectContext.Invalid;
        
        /// <summary>
        /// 连接成功，交互密钥是获得session
        /// </summary>
        private long sessionId = 0;
        /// <summary>
        /// 重连时用到的旧sessionId
        /// </summary>
        private long oldSessionId = 0;
        private string newRc4 = String.Empty;
        private string oldRc4 = string.Empty;
        
        /// <summary>
        /// 连接超时的参数
        /// </summary>
        private double startConnectTime = 0;
        private bool isStartConnectTimeout = false;
        /// <summary>
        /// 连接时间
        /// </summary>
        private double connectTime;

        private UNetSafeQueue<UNetIncomingMessage> serverDisconnectMessageQueue;
        
        private void InitializeConnect(string domain)
        {
            SetConnectContext(UNetConnectContext.NewConnect);
            
            this.domain = domain;
            
            serverDisconnectMessageQueue = new UNetSafeQueue<UNetIncomingMessage>(2);
        }
        
        #region newRc4 & oldRc4
        private void SetSessionRc4Key(long newSessionId, string newKey)
        {
            //新旧rc4 交换逻辑，如果重连失败不改变，直到重连成功，重置为空，可以重新设置
            if (string.IsNullOrEmpty(this.oldRc4))
            {
                this.oldRc4 = this.newRc4;
                this.oldSessionId = this.sessionId;
            }
            
            this.newRc4 = newKey;
            this.sessionId = newSessionId;

#if DH_DEBUG
            UNetStatistics.SetSessionId(ownerConnection.configuration.UniqueIdentifier, newSessionId, oldSessionId);
#endif
        }

        private void ResetOldSessionRc4Key()
        {
            this.oldRc4 = String.Empty;
            this.oldSessionId = 0;
        }
        
        #endregion

        /// <summary>
        /// 设定当前连接上下文
        /// </summary>
        /// <param name="context"></param>
        private void SetConnectContext(UNetConnectContext context)
        {
            bool isChangeContext = (connectContext != UNetConnectContext.Invalid) && connectContext != context;

            connectContext = context;
            
            //如果进入重连上下文，抛出正在重连，状态改变消息，
            if (isChangeContext && connectContext == UNetConnectContext.Reconnect)
            {
                LogConnectStatusChange(UNetConnectStatus.Reconnecting,"ConnectStatusChange");
            }
            else if(isChangeContext && connectContext == UNetConnectContext.NewConnect)
            {
                LogConnectStatusChange(UNetConnectStatus.Connected,"ConnectStatusChange");
            }
        }

        private void SetActualStatus(UNetConnectStatus status)
        {
            actualStatus = status;
            
            SetVisibleStatus(status);
        }
        
        private void SetVisibleStatus(UNetConnectStatus status)
        {
            if (connectContext == UNetConnectContext.Reconnect)
            {
                return;
            }
            
            bool isChangeStatus = visibleStatus != status;

            visibleStatus = status;

            if (isChangeStatus)
            {
                LogConnectStatusChange(visibleStatus,"ConnectStatusChange");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void Disconnect()
        {
            LogDebug("Disconnect");

            //close socket
            if (socket == null)
            {
                return;
            }

            //首先取消回调消息注册，避免关闭造成的回调处理，进而造成死循环
            socket.OnOpen -= OnSocketOpen;
            socket.OnClose -= SocketOnOnClose;
            socket.OnMessage -= SocketOnOnMessage;
            socket.OnError -= SocketOnOnError;
            
            //关闭socket
            socket.CloseAsync();
            socket = null;

            SetActualStatus(UNetConnectStatus.Disconnected);

            ResetReceiveBuffer();
            ResetSendStream();
            ResetConnectTimeout();

            LogDebug("Disconnect End");
        }

        private void ClearSendReceiveMessageQueue()
        {
            sendMessageQueue.Clear();
            receiveMessageQueue.Clear();
        }
        
        private void ConnectInternalAsync()
        {
            try
            {
                LogDebug("ConnectInternalAsync");

                if (socket == null)
                {
                    CreateWebSocketInstance(domain);
                    ResetSendStream();
                    StartConnectTimeout();
                    LogDebug("Create new socket");
                }

                SetActualStatus(UNetConnectStatus.Connecting);

                connectTime = UNetTime.Now;
                socket.ConnectAsync();
            }
            catch (Exception exception)
            {
                if (connectContext == UNetConnectContext.NewConnect)
                {   
                    SetActualStatus(UNetConnectStatus.Unconnected);
                    LogError(UNetErrorCode.ConnectFailed, $"Begin Connect error : {exception.ToString()}");
                }
                else
                {
                    SetActualStatus(UNetConnectStatus.Disconnected);
                    HandleSocketError(socket.ReadyState, "Socket connect complete, Error!!");
                }
            }
        }
        
        private void OnSocketOpen(object sender, OpenEventArgs args)
        {
            if (socket == null)
            {
                return;
            }

            SetActualStatus(UNetConnectStatus.VerifyConnecting);
        }

        private void SocketOnOnError(object sender, ErrorEventArgs e)
        {
            if (connectContext == UNetConnectContext.Reconnect)
            {
                SetActualStatus(UNetConnectStatus.Disconnected);
                HandleSocketError(socket.ReadyState, $"Socket connect complete, Error!! Message : {e.Message}");
            }
            else if (connectContext == UNetConnectContext.NewConnect)
            {
                Disconnect();
                LogError(UNetErrorCode.ConnectFailed,
                    $"Socket connect complete, Error!! Message : {e.Message}");
            }
        }

        private void SocketOnOnMessage(object sender, MessageEventArgs e)
        {
            OnReceiveComplete(e);
        }

        private void SocketOnOnClose(object sender, CloseEventArgs e)
        {
            LogError((int)e.StatusCode, $"Socket disconnect complete, Error! Reason : {e.Reason}");
        }

        #region connect time out task
        
        private void StartConnectTimeout()
        {
            startConnectTime = UNetTime.Now;
            isStartConnectTimeout = true;
        }

        private void ResetConnectTimeout()
        {
            startConnectTime = UNetTime.Now;
            isStartConnectTimeout = false;
        }

        private void ConnectTimeout()
        {
            LogDebug($"ConnectTimeout...");
            
            if (connectContext == UNetConnectContext.NewConnect)
            {
                //LogError(UNetErrorCode.PeerConnectTimeout, "Connect timeout");
                ResetConnectTimeout();
                Disconnect();
                LogError(UNetErrorCode.PeerDisconnect, "Connect timeout, channel disconnect.");
            }
            else
            {
                ResetConnectTimeout();
                StartSmartReconnectCountdown();
            }
        }

        private void UpdateTimer()
        {
            if (!isStartConnectTimeout)
            {
                return;
            }
            
            var duration = ownerConnection.configuration.ConnectTimeout;
            if (connectContext == UNetConnectContext.Reconnect)
            {
                duration = ownerConnection.configuration.ReconnectTimeoutTime;
            }
            
            if (UNetTime.Now - startConnectTime > duration)
            {
                ConnectTimeout();
            }
        }

        #endregion

        #region Server Disconnect

        private void CreateServerDisconnectMessage()
        {
            var incomingMessage = ownerConnection.CreateLoggingMessage(UNetIncomingMessageType.ErrorMessage, "Server disconnect.");
            incomingMessage.ErrorCode = UNetErrorCode.PeerDisconnect;
            //incomingMessage.ServerAddress = domain;
            //incomingMessage.Port = 0;
            //NetReporter.ReportNetworkError(incomingMessage);
            serverDisconnectMessageQueue.Enqueue(incomingMessage);
        }

        private void UpdateFilterServerDisconnectMessage()
        {
            while (serverDisconnectMessageQueue.Count > 0)
            {
                serverDisconnectMessageQueue.TryDequeue(out var releaseMessage);
                if (releaseMessage.ErrorCode == UNetErrorCode.PeerDisconnect)
                {
                    SetConnectContext(UNetConnectContext.Invalid);
                    Disconnect();
                }
                
                ReleaseMessage(releaseMessage);
                break;
            }
        }

        #endregion
        
        private void CreateWebSocketInstance(string address)
        {
            socket = new WebSocket(address);
            socket.OnOpen += OnSocketOpen;
            socket.OnClose += SocketOnOnClose;
            socket.OnMessage += SocketOnOnMessage;
            socket.OnError += SocketOnOnError;
        }
    }
}