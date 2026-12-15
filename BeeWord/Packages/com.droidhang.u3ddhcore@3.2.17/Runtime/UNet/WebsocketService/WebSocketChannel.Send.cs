using System;
using System.IO;
using DH.UNet.Impl;
using DH.UNet.Utility;

namespace DH.UNet
{
    internal partial class WebSocketChannel
    {
        private uint sendSeq;
        private MemoryStream sendStream;
        private UNetSafeQueue<UNetOutgoingMessage> sendMessageQueue;

        private void InitializeSend()
        {
            sendSeq = 0;
            sendStream = new MemoryStream(ownerConnection.configuration.SendBufferCapacity);
            sendMessageQueue = new UNetSafeQueue<UNetOutgoingMessage>(10);
        }
        
        private void ResetSendStream()
        {
            sendStream.Position = 0L;
            sendStream.SetLength(0L);
        }
        
        private bool IsCanSendData()
        {
            return actualStatus == UNetConnectStatus.VerifyConnecting || actualStatus == UNetConnectStatus.Connected || actualStatus == UNetConnectStatus.Reconnecting;
        }

        /// <summary>
        /// 只用于外部send，外部准备发送消息；
        /// group=0为ugate预留通信消息，不需要seq；
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        private UNetSendResult SendInternal(UNetOutgoingMessage message)
        {
            //group == 0 不需要seq
            if (message.Group != 0)
            {
                sendSeq++;
                message.Seq = sendSeq;
            }
            else
            {
                message.Seq = 0;
            }

#if DH_DEBUG
            UNetStatistics.SetSendDataSeq(ownerConnection.configuration.UniqueIdentifier, sendSeq);
#endif
            
            if (actualStatus != UNetConnectStatus.Connected)
            {
                //是否应该缓存消息，等待连接成功后发送？？？
                CacheWaitingSendMessages(message);
                return UNetSendResult.Queued;
            }

#if DH_DEBUG
            string connectId = ownerConnection.configuration.UniqueIdentifier;
            var result = UNetStatistics.CheckEnableSendData(connectId);
            if (result)
            {
                sendMessageQueue.Enqueue(message);
            }
            else
            {
                UNetStatistics.EnqueueCacheSendMessage(connectId, message);
            }
#else
            //queue message, waiting send
            sendMessageQueue.Enqueue(message);
#endif
            return UNetSendResult.Queued;
        }
        
        /// <summary>
        /// 内部直接发送消息消息发送
        /// </summary>
        /// <param name="message"></param>
        private void EnqueueRawSendMessage(UNetOutgoingMessage message)
        {
#if DH_DEBUG
            string connectId = ownerConnection.configuration.UniqueIdentifier;
            if (UNetStatistics.CheckEnableSendData(connectId))
            {
                sendMessageQueue.Enqueue(message);
            }
            else
            {
                UNetStatistics.EnqueueCacheSendMessage(connectId, message);
            }
#else
            sendMessageQueue.Enqueue(message);
#endif
        }

        private void SendUpdate()
        {
            if (sendStream.Length > 0)
            {
                //sending, return
                OnSendComplete();
                return;
            }

            if (sendMessageQueue.Count <= 0)
            {
                return;
            }

            while (sendMessageQueue.Count > 0)
            {
                bool result = sendMessageQueue.TryDequeue(out UNetOutgoingMessage outgoingMessage);
                if (!result)
                {
                    UNetException.Assert(false, "SafeQueue dequeue error for sendMessageQueue.");
                    break;
                }

                LogDebug($"SendUpdate : {outgoingMessage.Group}, {outgoingMessage.Cmd}, {outgoingMessage.Seq}");
                
                result = messageService.Serialize(outgoingMessage, sendStream);
                if (!result)
                {
                    //serialize failed
                    UNetException.Assert(true, "Serialized failure");
                    LogError(UNetErrorCode.DataParseError, "Serialized failure.");
                    break;
                }
                
                CacheAlreadySendMessage(outgoingMessage);
            }
            
            sendStream.Position = 0L;

            StartSendAsync();
        }

        private void StartSendAsync()
        {
            if (!IsCanSendData())
            {
                return;
            }

            try
            {
                byte[] buffer = sendStream.GetBuffer();
                socket.SendAsync(buffer, (int)(sendStream.Length - sendStream.Position));
            }
            catch (Exception exception)
            {
                //The Socket has been closed.
                LogError(UNetErrorCode.BeginSendError ,$"Begin send data failed. {exception}");
            }
        }
        
        private void OnSendComplete()
        {
            if (!IsCanSendData())
            {
                return;
            }

            if (socket == null)
            {
                return;
            }

            if (socket.BufferedAmount > 0)
            {
                //sending, return
                return;
            }

            ResetSendStream();
            
            LogDebug("Send Update Round success!");
        }

        /// <summary>
        /// 缓存内部重连时，外部发送的消息；等待重连成功后，继续发送；只缓存游戏消息；
        /// group=0为ugate预留通信消息，不缓存
        /// </summary>
        /// <param name="message"></param>
        private void CacheWaitingSendMessages(UNetOutgoingMessage message)
        {
            if (message.Group == 0)
            {
                return;
            }
            
            waitingSendMessagesQueue.Enqueue(message);
        }
        
        /// <summary>
        /// 缓存已经写入到sendStream的消息；
        /// group=0为ugate预留通信消息，不缓存
        /// </summary>
        /// <param name="message">already send message</param>
        private void CacheAlreadySendMessage(UNetOutgoingMessage message)
        {
            if (message.Group == 0)
            {
                ownerConnection.Recycle(message);
                return;
            }
            
            while(alreadySendMessagesQueue.Count >= ownerConnection.configuration.AlreadySendMessageCacheCount)
            {
                alreadySendMessagesQueue.TryDequeue(out var tempMsg);
                
                ownerConnection.Recycle(tempMsg);
            }
            
            alreadySendMessagesQueue.Enqueue(message);
        }

        private void CacheAlreadyInSendMessageQueueMessage(UNetSafeQueue<UNetOutgoingMessage> messageQueue)
        {
            if (messageQueue == null)
            {
                return;
            }

            while (messageQueue.Count > 0)
            {
                messageQueue.TryDequeue(out var message);
                CacheAlreadySendMessage(message);
            }
        }
    }
}