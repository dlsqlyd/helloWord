using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using DH.UNet.Encrypt.Impl;
using DH.UNet.Impl;
using DH.UNet.Message;
using DH.UNet.Utility;
using Facebook.MiniJSON;

namespace DH.UNet.TCPService
{
    internal partial class TCPChannel
    {
        //incoming message
        private readonly UNetSafeQueue<UNetIncomingMessage> releasedIncomingMessage = new UNetSafeQueue<UNetIncomingMessage>(10);
        private readonly UNetSafeQueue<UNetIncomingMessage> receiveMessageQueue = new UNetSafeQueue<UNetIncomingMessage>(10);
        
        private CircularBuffer receiveBuffer;
        private int receiveBodyLength = 0;        //receive optimize
        private Rc4Encrypt rc4Encrypt;
        /// <summary>
        /// last receive server message seq
        /// </summary>
        private uint receiveSeq = 0;

        private void InitializeReceive()
        {
            receiveSeq = 0;
            receiveBuffer = new CircularBuffer(ownerConnection.configuration.ReceiveBufferCapacity);
            
            rc4Encrypt = new Rc4Encrypt();
            messageService.SetEncrypt(rc4Encrypt);
        }
        
        private void ResetReceiveBuffer()
        {
            receiveBodyLength = 0;
            receiveBuffer.Reset();
        }

        private bool IsCanReceiveData()
        {
            return actualStatus == UNetConnectStatus.VerifyConnecting || actualStatus == UNetConnectStatus.Connected || actualStatus == UNetConnectStatus.Reconnecting;
        }

        private int GetReceiveBufferAvailableSize()
        {
            int size = 0;
            switch (receiveBuffer.EState)
            {
                case CircularBuffer.State.WriteAhead:
                    size = receiveBuffer.Size - receiveBuffer.WritePosition;
                    break;
                    
                case CircularBuffer.State.ReadAhead:
                    size = receiveBuffer.ReadPosition - receiveBuffer.WritePosition;
                    break;
                    
                case CircularBuffer.State.ReadEqualWrite:
                    size = receiveBuffer.Size - receiveBuffer.WritePosition;
                    break;
                    
                case CircularBuffer.State.WriteEqualRead:
                    CircularBuffer newReceiveBuffer = new CircularBuffer(2 * receiveBuffer.Size);
                    int length = receiveBuffer.HowManyCanRead;
                    if (length > 0)
                    {
                        newReceiveBuffer.Write(receiveBuffer.Read(length));
                    }
                    receiveBuffer.Dispose();
                    receiveBuffer = newReceiveBuffer;
                    size = receiveBuffer.Size - length;
                    break;
                
                default:
                    throw new NotImplementedException();
            }

            return size;
        }
        
        private void StartReceiveAsync()
        {
            if (!IsCanReceiveData())
            {
                return;
            }
            
            int size = GetReceiveBufferAvailableSize();
            if (size <= 0)
            {
                LogError(UNetErrorCode.ReceiveBufferError, "Receive buffer not enough. Is full ?");
                return;
            }
            
            try
            {
                innArgs.SocketFlags = SocketFlags.None;
                innArgs.SetBuffer(receiveBuffer.Array, receiveBuffer.WritePosition, size);
            }
            catch (Exception exception)
            {
                throw new UNetException(exception.ToString());
            }

            try
            {
                if (socket.ReceiveAsync(innArgs))
                {
                    return;
                }
                OnReceiveComplete(innArgs);
            }
            catch (SocketException exception)
            {
                HandleSocketError(exception.SocketErrorCode, $"Begin receive socket error : {exception}");
            }
            catch (Exception exception)
            {
                LogError(UNetErrorCode.ExceptionError,$"Begin receive error : {exception}"); 
            }
        }
        
        private void OnReceiveComplete(SocketAsyncEventArgs args)
        {
            if (socket == null)
            {
                return;
            }
            
            if (!IsCanReceiveData())
            {
                return;
            }
            
            if (args.SocketError != SocketError.Success)
            {
                //LogError((int)args.SocketError, "Socket receive complete, Error!");
                HandleSocketError(args.SocketError, "Socket receive complete, Error!");
                return;
            }
            
            //BytesTransferred == 0 ，The remote end has closed the connection
            if (args.BytesTransferred <= 0)
            {
                if (UNetClient.ActiveZeroByteReconnect)
                {
                    HandleSocketError(SocketError.Shutdown, "Socket send with zero byte",UNetErrorCode.ZeroBytesReceive);
                }
                else
                {
                    CreateServerDisconnectMessage();
                }
                return;
            }
            
            receiveBuffer.MoveWritePosition(args.BytesTransferred);
            if (!ProcessReceiveBuffer())
            {
                //data error
                LogError(UNetErrorCode.DataParseError, "Process receive buffer error.");
                return;
            }

            StartReceiveAsync();
        }

        private bool ProcessReceiveBuffer()
        {
            bool success = true;
            while (true)
            {
                if (receiveBodyLength > 0)
                {
                    if (receiveBuffer.HowManyCanRead < receiveBodyLength)
                    {
                        break;
                    }
                    
                    var data = receiveBuffer.Read(receiveBodyLength);
                    var incomingMsg = ownerConnection.CreateIncomingMessage(UNetIncomingMessageType.Data, data);
                    EnqueueReceiveMessage(incomingMsg);
                    receiveBodyLength = 0;
                }
                else
                {
                    receiveBodyLength = messageService.ReadBodyLength(receiveBuffer);
                    if (receiveBodyLength == 0)
                    {
                        break;
                    }
                    else if (receiveBodyLength < 0)
                    {
                        success = false;
                        break;
                    }
                }
            }
            
            return success;
        }

        private void ReceiveUpdate()
        {
            while (receiveMessageQueue.Count > 0)
            {
                UNetIncomingMessage incomingMessage = null;
                bool result = receiveMessageQueue.TryDequeue(out incomingMessage);
                if (!result)
                {
                    UNetException.Assert(false, "Receive message queue TryDequeue error.");
                    LogWarning("Receive message queue TryDequeue error.");
                    break;
                }

                //首次回包，特殊处理
                if (actualStatus == UNetConnectStatus.VerifyConnecting)
                {
                    HandleFirstReceiveMessage(incomingMessage);
                    return;
                }
                
                result = messageService.Deserialize(incomingMessage);
                if (!result)
                {
                    //deserialize error
                    LogError(UNetErrorCode.DataParseError,"Deserialize data error.");
                    break;
                }
                
                LogDebug($"Receive Message group = {incomingMessage.Group}, cmd = {incomingMessage.CMD}, seq = {incomingMessage.Seq}");
                
                //心跳包，特殊处理
                if (FilterHeartBeatIncomingMessage(incomingMessage))
                {
                    return;
                }
                
                //重连消息回包，特殊处理
                if (FilterReconnectIncomingMessage(incomingMessage))
                {
                    return;
                }
                
                //处理重连成功后，接受丢包的补包消息
                if (FilterMissingDataSyncIncomingMessage(incomingMessage))
                {
                    return;
                }

                if (HandleKickNtfMessage(incomingMessage))
                {
                    return;
                }

                if (HandleOtherDeviceLoginMessage(incomingMessage))
                {
                    return;
                }
                
                //update last success receive message seq
                //group == 0 不需要接收seq
                if (incomingMessage.Group != 0)
                {
                    receiveSeq = incomingMessage.Seq;
                }

                ReleaseMessage(incomingMessage);
                
#if DH_DEBUG
                UNetStatistics.SetReceiveDataSeq(ownerConnection.configuration.UniqueIdentifier, receiveSeq);
#endif
            }

            UpdateFilterServerDisconnectMessage();
        }
        
        /// <summary>
        /// 其他人登陆同角色时，老的连接会收到挤号消息并主动断开连接。客户端在收到该消息后应提示玩家并返回登陆界面
        /// </summary>
        /// <param name="incomingMessage"></param>
        /// <returns></returns>
        private bool HandleOtherDeviceLoginMessage(UNetIncomingMessage incomingMessage)
        {
            if (incomingMessage.Group != 0 || incomingMessage.CMD != 8)
            {
                return false;
            }

            LogError(UNetErrorCode.OtherDeviceLogin, $"Other Device login..");
            SetConnectContext(UNetConnectContext.Invalid);
            Disconnect();

            return true;
        }

        /// <summary>
        /// 处理玩家被服务器强制踢下线消息；收到消息后，应立刻断开TCP连接
        /// @TODO logic
        /// </summary>
        /// <param name="incomingMessage"></param>
        private bool HandleKickNtfMessage(UNetIncomingMessage incomingMessage)
        {
            if (incomingMessage.Group != 0 || incomingMessage.CMD != 9)
            {
                return false;
            }

            var reason = "KickNtf";
            string str = Encoding.UTF8.GetString(incomingMessage.Data);
            Dictionary<string, object> kickNtfRsp = Json.Deserialize(str) as Dictionary<string, object>;
            if (kickNtfRsp != null)
            {
                reason = (string)kickNtfRsp["reason"];
            }
            LogError(UNetErrorCode.ServerKickNtfClient, $"{reason}");
            SetConnectContext(UNetConnectContext.Invalid);
            Disconnect();
            return true;
        }
        
        /// <summary>
        /// 每次Socket连接成功后，接受到第一个包，做如下处理：
        /// 1. 根据收到的包，进行密钥交换；
        /// 2. 如果在重连状态，发送一个重连消息，收到重连成功消息后，进入连接成功状态；否则，在正常连接状态，直接连接成功
        /// </summary>
        /// <param name="incomingMessage"></param>
        private void HandleFirstReceiveMessage(UNetIncomingMessage incomingMessage)
        {
            if (connectContext == UNetConnectContext.Reconnect)
            {
                SetActualStatus(UNetConnectStatus.Reconnecting);
                ExchangeRc4KeyWithServer(incomingMessage);
                SendReconnectMessage();
            }
            else
            {
                ownerConnection.ChannelConnectVerifySuccess(this);
                SetActualStatus(UNetConnectStatus.Connected);
                ExchangeRc4KeyWithServer(incomingMessage);
                
                ResetConnectTimeout();
                ForceSendHeartBeatImmediately();
            }
        }
        
        /// <summary>
        /// 首次回包，默认是交换Rc4密钥
        /// </summary>
        /// <param name="incomingMessage"></param>
        private void ExchangeRc4KeyWithServer(UNetIncomingMessage incomingMessage)
        {
            rc4Encrypt.Key = ownerConnection.configuration.InitializeExchangeRc4Key;
            string str = Encoding.UTF8.GetString(rc4Encrypt.DecryptBytes(incomingMessage.Data));
            Dictionary<string, object> jsonObjects = Json.Deserialize(str) as Dictionary<string, object>;
            
            var curSessionId = (long)jsonObjects["s"];
            
            Rc4Object rc4 = new Rc4Object();
            rc4.key = jsonObjects["public_key"].ToString();
            rc4.value = jsonObjects["v"].ToString();
            String randKey2 = UNetUtility.GetRandomString(12);

            var rc4EncryptKey = rc4.value + randKey2;
            rc4Encrypt.Key = rc4EncryptKey;
            byte[] byteArray = Encoding.UTF8.GetBytes(RsaEncrypt.Encrypt(rc4.key, randKey2, true));
            
            //新旧rc4 交换逻辑，如果重连失败不改变，直到重连成功，重置为空，可以重新设置
            SetSessionRc4Key(curSessionId, rc4EncryptKey);
            
            //发送交换密钥消息
            var outgoingMessage = ownerConnection.CreateOutgoingMessage(UNetOutgoingMessageType.UserData);
            outgoingMessage.Encode(0, 0, byteArray);
            EnqueueRawSendMessage(outgoingMessage);
        }
        
        private void EnqueueReceiveMessage(UNetIncomingMessage incomingMessage)
        {
            UNetException.Assert(incomingMessage.MessageType != UNetIncomingMessageType.Error);

#if DH_DEBUG
            string connectId = ownerConnection.configuration.UniqueIdentifier;
            var result = UNetStatistics.CheckEnableReceiveData(connectId);
            if (result)
            {
                receiveMessageQueue.Enqueue(incomingMessage);
            }
            else
            {
                UNetStatistics.EnqueueCacheReceiveMessage(connectId, incomingMessage);
            }
#else
            receiveMessageQueue.Enqueue(incomingMessage);
#endif
        }
        
        private void ReleaseMessage(UNetIncomingMessage message)
        {
            UNetException.Assert(message.MessageType != UNetIncomingMessageType.Error);
            
            releasedIncomingMessage.Enqueue(message);
        }
        
    }
    
}