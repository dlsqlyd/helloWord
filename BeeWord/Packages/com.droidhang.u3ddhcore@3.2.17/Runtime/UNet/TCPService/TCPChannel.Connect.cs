using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using DH.UNet.Impl;
using DH.UNet.Utility;

namespace DH.UNet.TCPService
{
    internal partial class TCPChannel
    {   
        private readonly object mSocketLock = new object();
        private Socket socket = null;
        private IPEndPoint remoteEndPoint;
        public IPEndPoint RemoteEndPoint => remoteEndPoint;
        private SocketAsyncEventArgs innArgs;
        private SocketAsyncEventArgs outArgs;
        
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
        
        private void InitializeConnect(IPEndPoint remoteEndPoint)
        {
            if (remoteEndPoint.AddressFamily != AddressFamily.InterNetwork
                && remoteEndPoint.AddressFamily != AddressFamily.InterNetworkV6)
            {
                throw new UNetException($"Invalid address family : {remoteEndPoint.AddressFamily}");
            }
            
            SetConnectContext(UNetConnectContext.NewConnect);
            
            this.remoteEndPoint = remoteEndPoint;
            ResetSocketAsyncEventArgs();
            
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

        private void ResetSocketAsyncEventArgs()
        {
            innArgs?.Dispose();
            outArgs?.Dispose();

            innArgs = null;
            outArgs = null;
            
            innArgs = new SocketAsyncEventArgs();
            outArgs = new SocketAsyncEventArgs();
            
            innArgs.Completed += OnComplete;
            outArgs.Completed += OnComplete;
        }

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
            
            lock (mSocketLock)
            {
                //close socket
                if (socket == null)
                {
                    return;
                }
                
                try
                {
                    socket.Shutdown(SocketShutdown.Both);
                }
                catch { }
                finally
                {
                    socket.Close();
                    innArgs?.Dispose();
                    outArgs?.Dispose();
                    socket = null;
                }
                
                innArgs = null;
                outArgs = null;

                SetActualStatus(UNetConnectStatus.Disconnected);

                ResetReceiveBuffer();
                ResetSendStream();
                ResetConnectTimeout();
                
                LogDebug("Disconnect End");
            }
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
                    ResetSocketAsyncEventArgs();
                    socket = new Socket(remoteEndPoint.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                    socket.NoDelay = true;
                    ResetSendStream();

                    StartConnectTimeout();

                    LogDebug("Create new socket");
                }

                SetActualStatus(UNetConnectStatus.Connecting);

                connectTime = UNetTime.Now;
                outArgs.RemoteEndPoint = remoteEndPoint;
                if (socket.ConnectAsync(outArgs))
                {
                    return;
                }

                OnConnectComplete(outArgs);
            }
            catch (SocketException socketException)
            {
                if (connectContext == UNetConnectContext.NewConnect)
                {
                    ownerConnection.ChannelConnectVerifyFailed(this);
                    
                    SetActualStatus(UNetConnectStatus.Unconnected);
                    LogError(UNetErrorCode.ConnectFailed,
                        $"Begin Connect socket error : socketError = {socketException.SocketErrorCode}, {socketException}");
                }
                else
                {
                    SetActualStatus(UNetConnectStatus.Disconnected);
                    HandleSocketError(socketException.SocketErrorCode, "Socket connect complete, Error!!");
                }
            }
            catch (Exception exception)
            {
                if (connectContext == UNetConnectContext.NewConnect)
                {
                    ownerConnection.ChannelConnectVerifyFailed(this);
                    
                    SetActualStatus(UNetConnectStatus.Unconnected);
                    LogError(UNetErrorCode.ConnectFailed, $"Begin Connect error : {exception.ToString()}");
                }
                else
                {
                    SetActualStatus(UNetConnectStatus.Disconnected);
                    HandleSocketError(SocketError.ConnectionAborted, "Socket connect complete, Error!!");
                }

            }
        }
        
        private void OnConnectComplete(SocketAsyncEventArgs args)
        {
            if (socket == null)
            {
                return;
            }

            if (args.SocketError != SocketError.Success)
            {
                if (connectContext == UNetConnectContext.Reconnect)
                {
                    SetActualStatus(UNetConnectStatus.Disconnected);
                    HandleSocketError(args.SocketError, "Socket connect complete, Error!!");
                }
                else if(connectContext == UNetConnectContext.NewConnect)
                {
                    ownerConnection.ChannelConnectVerifyFailed(this);
                    Disconnect();
                    LogError(UNetErrorCode.ConnectFailed, $"Socket connect complete, Error!! SocketError = {args.SocketError}");
                }
                return;
            }

            args.RemoteEndPoint = null;
            SetActualStatus(UNetConnectStatus.VerifyConnecting);
            
            StartReceiveAsync();
        }

        private void OnDisconnectComplete(SocketAsyncEventArgs args)
        {
            if (args.SocketError == SocketError.ConnectionAborted)
            {
                return;
            }
            
            LogError((int)args.SocketError, "Socket disconnect complete, Error!");
        }
        
        private void OnComplete(object sender, SocketAsyncEventArgs e)
        {
            switch (e.LastOperation)
            {
                case SocketAsyncOperation.Connect:
                    OnConnectComplete(e);
                    break;
                
                case SocketAsyncOperation.Receive:
                    OnReceiveComplete(e);
                    break;
                
                case SocketAsyncOperation.Send:
                    OnSendComplete(e);
                    break;
                
                case SocketAsyncOperation.Disconnect:
                    OnDisconnectComplete(e);
                    break;
                
                default:
                    throw new NotImplementedException($"socket error: {e.LastOperation}");
            }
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
                ownerConnection.ChannelConnectVerifyFailed(this);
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
            incomingMessage.ServerAddress = remoteEndPoint.Address.ToString();
            incomingMessage.Port = remoteEndPoint.Port;
            NetReporter.ReportNetworkError(incomingMessage,tryReconnectCount);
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
    }
}