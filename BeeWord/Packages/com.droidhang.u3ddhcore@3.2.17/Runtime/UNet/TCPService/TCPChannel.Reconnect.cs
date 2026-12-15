using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using DH.UNet.Impl;
using DH.UNet.Message;
using DH.UNet.Utility;
using Facebook.MiniJSON;

namespace DH.UNet.TCPService
{
    internal partial class TCPChannel
    {
        private const byte Reconnect_Req_Group = 0;
        private const byte Reconnect_Req_Cmd = 1;
        private const int Reconnect_Rsp_OK = 0;
        
        private enum SmartReconnectStatus
        {
            None,
            Countdown,
            TryReconnect,
        }
        
        private readonly object mSmartReconnectLock = new object();

        /// <summary>
        /// 缓存一定数量已经发送的消息，为重连成功后，重发发送失败的数据包
        /// </summary>
        private UNetSafeQueue<UNetOutgoingMessage> alreadySendMessagesQueue;
        private Stack<UNetOutgoingMessage> alreadySendExchangeStack;
        
        /// <summary>
        /// 缓存重连期间，所有的外部发送消息；重连成功后，继续发送
        /// </summary>
        private Queue<UNetOutgoingMessage> waitingSendMessagesQueue;
        
        /// <summary>
        /// 记录尝试重连的次数
        /// </summary>
        private int tryReconnectCount = 0;
        
        /// <summary>
        /// 用于区分是外部调用的重连逻辑，还是内部自动重连逻辑
        /// </summary>
        #pragma warning disable CS0414
        private bool internalReconnectFlag = true;
        #pragma warning restore CS0414

        #region Smart Reconnect

        private float smartReconnectInterval = 5;
        private double lastSmartStartTime = 0;
        private SmartReconnectStatus smartStatus;

        #endregion
        
        private void InitializeReconnect()
        {
            int cacheSize = ownerConnection.configuration.AlreadySendMessageCacheCount;
            alreadySendMessagesQueue = new UNetSafeQueue<UNetOutgoingMessage>(cacheSize);
            alreadySendExchangeStack = new Stack<UNetOutgoingMessage>();
            waitingSendMessagesQueue = new Queue<UNetOutgoingMessage>(cacheSize);
            internalReconnectFlag = true;
        }
        
        /// <summary>
        /// 连接成功后，调用，重置重连信息
        /// </summary>
        private void ResetTryReconnectCount()
        {
            tryReconnectCount = 0;
            internalReconnectFlag = true;
        }
        
        /// <summary>
        /// 重连失败后，调用
        /// </summary>
        private void TryReconnectFailed()
        {
            if (connectContext != UNetConnectContext.Reconnect)
            {
                return;
            }
            
        }

        /// <summary>
        /// 尝试重连，达到最大重连次数后，通知应用层
        /// </summary>
        private bool TryReconnect()
        {   
            if (!ownerConnection.configuration.EnableSilenceReconnect)
            {
                SetConnectContext(UNetConnectContext.Invalid);
                Disconnect();
                LogError(UNetErrorCode.PeerDisconnect, "TryReconnect, Disable silence reconnect, connect disconnect !!!");
                return false;
            }
            
            // 必须在玩家连接成功后，重连才有意义；否则直接失败！！
            if (visibleStatus != UNetConnectStatus.Connected)
            {
                SetConnectContext(UNetConnectContext.Invalid);
                Disconnect();
                LogError(UNetErrorCode.PeerDisconnect, "TryReconnect, visibleStatus is connected, connect disconnect !!!");
                return false;
            }
            
            if (connectContext == UNetConnectContext.Reconnect)
            {
                var now = UNetTime.Now;
                if (tryReconnectCount >= ownerConnection.configuration.AutoReconnectCount)
                {
                    SetConnectContext(UNetConnectContext.Invalid);
                    Disconnect();
                    ResetTryReconnectCount();
                    LogError(UNetErrorCode.PeerDisconnect, "Try reconnect failed, channel disconnect.");
                    return false;
                }
            }

            LogDebug($"Begin try reconnect : {tryReconnectCount}");

            PrepareReconnect();

            return true;
        }
        
        /// <summary>
        /// 重置状态，准备重连
        /// </summary>
        private void PrepareReconnect()
        {
            //进入重连上下文
            SetConnectContext(UNetConnectContext.Reconnect);

            //断开现有连接
            Disconnect();

            //缓存已经在sendMessageQueue中的消息，并清空sendMessageQueue；等待重连成功后，再继续发送
            CacheAlreadyInSendMessageQueueMessage(sendMessageQueue);
            //清除上一个TCP连接的发送接受消息队列，不要继续发送接受数据；等待重连成功后再次进行收发数据
            ClearSendReceiveMessageQueue();
        }

        /// <summary>
        /// 重连，创建新连接
        /// </summary>
        private void TryConnectNewConnect()
        {
            if (connectContext != UNetConnectContext.Reconnect || actualStatus != UNetConnectStatus.Disconnected)
            {
                return;
            }
            
            tryReconnectCount += 1;
            
            //开始新的连接
            ConnectInternalAsync();
        }

        /// <summary>
        /// 检测收到的消息是否是重连消息
        /// </summary>
        /// <param name="incomingMessage"></param>
        /// <returns>true: 是重连消息；false: 其他消息</returns>
        private bool FilterReconnectIncomingMessage(UNetIncomingMessage incomingMessage)
        {
            if (connectContext != UNetConnectContext.Reconnect)
            {
                return false;
            }

            if (incomingMessage.Group != Reconnect_Req_Group || incomingMessage.CMD != Reconnect_Req_Cmd)
            {
                return false;
            }

            var isSuccess = DeserializeReconnectRsp(incomingMessage.Data, out var status, out var seqCs);
            if (!isSuccess)
            {
                var dataString =  Encoding.UTF8.GetString(incomingMessage.Data);
                //reconnect fail
                SetConnectContext(UNetConnectContext.Invalid);
                Disconnect();
                LogError(UNetErrorCode.PeerDisconnect, $"Try reconnect failed,deserialize data failed {dataString}");
                return true;
            }
            
            if (status != Reconnect_Rsp_OK)
            {
                //reconnect fail.
                SetConnectContext(UNetConnectContext.Invalid);
                Disconnect();
                LogError(UNetErrorCode.ServerRefuseReconnect, $"Try reconnect failed,server refuse with code {status}");
                return true;
            }
            
            //reconnect success
            // ResetTryReconnectCount();
            // ResetSmartReconnect();
            // SetConnectContext(UNetConnectContext.NewConnect);
            // SetActualStatus(UNetConnectStatus.Connected);
            // ResetConnectTimeout();
            // ResetHeartBeatStatus();
            // ResetOldSessionRc4Key();

            //检查等待重新发送的消息
            ResendMissingOutgoingMessage(seqCs);
            
            LogDebug($"End try reconnect : {tryReconnectCount}, success !!!");
            
            return true;
        }
        
        /// <summary>
        /// 重连成功后，重新发送丢失的消息
        /// </summary>
        /// <param name="serverReceiveSeq">服务器接受到的最大 Seq</param>
        private void ResendMissingOutgoingMessage(long serverReceiveSeq)
        {
            LogDebug($"ResendMissingOutgoingMessage : serverReceiveSeq = {serverReceiveSeq}, sendMessageQueue = {sendMessageQueue.Count}");
            
            List<IUNetOutgoingMessage> pendingResendMessages = new List<IUNetOutgoingMessage>();
            
            alreadySendExchangeStack.Clear();
            while (alreadySendMessagesQueue.Count > 0)
            {
                alreadySendMessagesQueue.TryDequeue(out var outgoingMessage);
                if (outgoingMessage.Seq <= serverReceiveSeq)
                {
                    ownerConnection.Recycle(outgoingMessage);
                    continue;
                }
                
                //添加到发送队列
                pendingResendMessages.Add(outgoingMessage);
                
            }

            while (waitingSendMessagesQueue.Count > 0)
            {
                var outgoingMessage = waitingSendMessagesQueue.Dequeue();
                //添加到发送队列
                pendingResendMessages.Add(outgoingMessage);
                
                LogDebug($"ResendMissingOutgoingMessage waitingSendMessagesQueue : {outgoingMessage.Group}, {outgoingMessage.Cmd}, {outgoingMessage.Seq}");
            }
            
            List<List<byte>> msgsPack = new List<List<byte>>();
            foreach (UNetOutgoingMessage message in pendingResendMessages)
            {
                byte[] data = messageService.SerializeRaw(message);
                msgsPack.Add(data.ToList());
                
                LogDebug($"ResendMissingOutgoingMessage SerializeRaw : {message.Group}, {message.Cmd}, {message.Seq}");
            }

            var packData = SerializeMissingMessageSync(msgsPack);
            var outgoingMsg = ownerConnection.CreateOutgoingMessage(UNetOutgoingMessageType.UserData);
            outgoingMsg.Encode(0,3,packData);
            EnqueueRawSendMessage(outgoingMsg);
        }

        /// <summary>
        /// 发送重连请求
        /// </summary>
        private void SendReconnectMessage()
        {
            if (connectContext != UNetConnectContext.Reconnect)
            {
                return;
            }
            
            var reconnectReq = SerializeReconnectReq();
            var outgoingMsg = ownerConnection.CreateOutgoingMessage(UNetOutgoingMessageType.UserData);
            outgoingMsg.Encode(Reconnect_Req_Group, Reconnect_Req_Cmd, reconnectReq);
            EnqueueRawSendMessage(outgoingMsg);
        }

        /// <summary>
        /// @TODO Temp
        /// </summary>
        /// <returns></returns>
        private byte[] SerializeReconnectReq()
        {
            LogDebug($"SerializeReconnectReq : oldSessionId={oldSessionId}, receiveSeq={receiveSeq}, oldRc4={oldRc4}");
            
            Dictionary<string, object> heartBeatReqDic = new Dictionary<string, object>();
            heartBeatReqDic["session"] = oldSessionId;
            heartBeatReqDic["seqSc"] = receiveSeq;
            heartBeatReqDic["rc4"] = oldRc4;

            string reqString = Json.Serialize(heartBeatReqDic);
            byte[] reqData = Encoding.UTF8.GetBytes(reqString);

            return reqData;
        }

        
        /// <summary>
        /// @TODO Temp
        /// </summary>
        /// <returns></returns>
        private bool DeserializeReconnectRsp(byte[] data, out long status, out long seqCs)
        {
            status = -1;
            seqCs = 0;

            string rspString = Encoding.UTF8.GetString(data);
            
            LogDebug($"DeserializeReconnectRsp : {rspString}");
            
            Dictionary<string, object> reconnectRsp = Json.Deserialize(rspString) as Dictionary<string, object>;
            
            if (reconnectRsp == null)
            {
                return false;
            }

            status = (long)reconnectRsp["errno"];
            if (status != 0)
            {
                return true;
            }
            
            seqCs = (long)reconnectRsp["seqCs"];

            return true;
        }

        #region Reconnect message sync

        private bool FilterMissingDataSyncIncomingMessage(UNetIncomingMessage incomingMessage)
        {
            if (incomingMessage.Group != 0 || incomingMessage.CMD != 3)
            {
                return false;
            }

            var isSuccess = DeserializeMissingMessageSync(incomingMessage.Data, out var missingReceiveData);
            if (!isSuccess)
            {
                //重连消息解析失败，判定为重连不成功，不做任何其他处理，继续等待到连接超时；
                return true;
            }
            
            //接收到补发消息，解析协议后，直接release
            foreach (var receiveData in missingReceiveData)
            {
                var incomingMsg = ownerConnection.CreateIncomingMessage(UNetIncomingMessageType.Data, receiveData);
                messageService.DeserializeRaw(incomingMsg);
                ReleaseMessage(incomingMsg);
                
                LogDebug($"FilterMissingDataSyncIncomingMessage: {incomingMsg.Group}, {incomingMsg.CMD}, {incomingMsg.Seq}");
            }
            
            //reconnect success
            ResetTryReconnectCount();
            ResetSmartReconnect();
            SetConnectContext(UNetConnectContext.NewConnect);
            SetActualStatus(UNetConnectStatus.Connected);
            ResetConnectTimeout();
            ResetHeartBeatStatus();
            ResetOldSessionRc4Key();
            
            ForceSendHeartBeatImmediately();
            
            return true;
        }

        private bool DeserializeMissingMessageSync(byte[] data, out List<byte[]> missingReceiveData)
        {
            missingReceiveData = new List<byte[]>();
            
            string syncString = Encoding.UTF8.GetString(data);
            Dictionary<string, object> syncObj = Json.Deserialize(syncString) as Dictionary<string, object>;
            if (syncObj == null)
            {
                return false;
            }

            if (syncObj.Count <= 0)
            {
                return true;
            }
            
            List<object> packArray = (List<object>)syncObj["pack"];
            foreach (var pack in packArray)
            {
                missingReceiveData.Add(Convert.FromBase64String((string)pack));
            }

            return true;
        }

        private byte[] SerializeMissingMessageSync( List<List<byte>> missingMessageData)
        {
            Dictionary<string, object> syncMessageDic = new Dictionary<string, object>();
            syncMessageDic["pack"] = missingMessageData;

            string syncString = Json.Serialize(syncMessageDic);
            byte[] syncData = Encoding.UTF8.GetBytes(syncString);

            return syncData;
        }

        #endregion

        #region Smart Reconnect

        private void HandleSocketError(SocketError socketError, string errorMessage,int? overrideCode = null)
        {
            switch (socketError)
            {
                case SocketError.Shutdown:
                case SocketError.NetworkDown:
                case SocketError.NetworkReset:
                case SocketError.TimedOut:
                case SocketError.ConnectionReset:
                case SocketError.ConnectionAborted:
                case SocketError.NetworkUnreachable:
                    StartSmartReconnectCountdown();
                    break;
                
                default:
                    //LogError(UNetErrorCode.PeerDisconnect, $"{errorMessage}");
                    break;
            }
            // SocketError不再直接抛给应用层，在开启静默重连的情况下
            if (!ownerConnection.configuration.EnableSilenceReconnect)
            {
                LogError($"socketError = {(int)socketError}, {errorMessage}");
            }
            else
            {
                if (overrideCode.HasValue)
                {
                    NetReporter.ReportErrorEvent(string.Empty,"gate_socket_error",new Dictionary<string, object>()
                    {
                        {"error_code",overrideCode},
                        {"error_type",overrideCode.ToString()},
                        {"error_msg",errorMessage},
                        {"reconnect_time",tryReconnectCount}
                    });
                }
                else
                {
                    NetReporter.ReportErrorEvent(string.Empty,"gate_socket_error",new Dictionary<string, object>()
                    {
                        {"error_code",(int)socketError},
                        {"error_type",socketError.ToString()},
                        {"error_msg",errorMessage},
                        {"reconnect_time",tryReconnectCount}
                    });
                }
            }
        }
        
        private void StartSmartReconnectCountdown()
        {
            LogDebug($"StartSmartReconnectCountdown call...");
            
            lock (mSmartReconnectLock)
            {
                if (!ownerConnection.configuration.EnableSilenceReconnect)
                {
                    if (socket == null)
                    {
                        //已经调用Disconnect()断开了连接，不要再次抛出异常消息
                        LogDebug($"Disconnect() already call...");
                        return;
                    }

                    SetConnectContext(UNetConnectContext.Invalid);
                    Disconnect();
                    LogError(UNetErrorCode.PeerDisconnect, "Disable silence reconnect, connect disconnect !!!");
                    return;
                }

                if (smartStatus == SmartReconnectStatus.Countdown)
                {
                    return;
                }

                //进入重连状态
                if (TryReconnect())
                {
                    smartReconnectInterval =
                        ownerConnection.configuration.ReconnectBaseInterval * (tryReconnectCount + 1);
                    lastSmartStartTime = UNetTime.Now;
                    SetSmartReconnectStatus(SmartReconnectStatus.Countdown);

                    LogDebug($"SmartReconnectStatus.Countdown : {smartReconnectInterval}");
                }
                else
                {
                    ResetSmartReconnect();
                }
            }
        }
        
        /// <summary>
        /// 重连成功后后，调用
        /// </summary>
        private void ResetSmartReconnect()
        {
            SetSmartReconnectStatus(SmartReconnectStatus.None);
            smartReconnectInterval = ownerConnection.configuration.ReconnectBaseInterval;
        }

        private void SetSmartReconnectStatus(SmartReconnectStatus newStatus)
        {
            smartStatus = newStatus;
        }
        
        private void UpdateSmartReconnect()
        {
            if (smartStatus != SmartReconnectStatus.Countdown)
            {
                return;
            }
            
            if (UNetTime.Now - lastSmartStartTime < smartReconnectInterval)
            {
                return;
            }

            SetSmartReconnectStatus(SmartReconnectStatus.TryReconnect);
            
            TryConnectNewConnect();
        }

        #endregion

    }
}