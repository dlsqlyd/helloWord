using System;
using System.Collections.Generic;
using System.Reflection;
using DH.UNet;
using Google.Protobuf;
using DHFramework;
using UChat;

namespace DH.UChat
{
    public class ChatNetListenerHandle : IComparable
    {
        private static ulong handleCounter;

        public static ChatNetListenerHandle Create(int cmdGroupId) => new ChatNetListenerHandle(cmdGroupId);

        public readonly ulong Id;
        public readonly int CmdGroupId;

        private ChatNetListenerHandle(int cmdGroupId)
        {
            Id = ++handleCounter;
            CmdGroupId = cmdGroupId;
        }

        public int CompareTo(object obj)
        {
            if (obj is not ChatNetListenerHandle handle)
            {
                throw new Exception($"Can't compare type: {obj.GetType()} with type: {nameof(ChatNetListenerHandle)}");
            }

            return Id.CompareTo(handle.Id);
        }
    }

    public class ChatNetworkManager : Singleton<ChatNetworkManager>
    {
        private class MessageInfo : IReference
        {
            public byte Group;
            public byte Cmd;
            public IMessage RequestData;
            public Action<IMessage> Callback;
            public long CreateTime = 0;

            public override string ToString()
            {
                return $"[Net Message Info]\ngroup: {Group}\ncmd: {Cmd}\nRequestData: {RequestData}";
            }

            public void Clear()
            {
                CreateTime = 0;
                Callback = null;
                RequestData = null;
            }
        }

        private const string connectId = "Chat";

        public ChatNetworkState NetworkState
        {
            get => networkState;
            set
            {
                networkState = value;
                networkStateChangeCallback?.Invoke(value);
            }
        }

        private Dictionary<int, MessageInfo> requestingDic = new(); //已经发送出去，正在等回包的消息字典
        private Dictionary<int, Queue<MessageInfo>> requestQueue = new(); //有同类型消息正在发送，等待回包后再继续发送的等待消息队列
        private Dictionary<int, SortedList<ChatNetListenerHandle, Action<IMessage, IMessage>>> messageDispatcher = new ();
        private List<MessageInfo> toDeleteList = new List<MessageInfo>();
        private List<ChatNetListenerHandle> toRemoveListener = new List<ChatNetListenerHandle>();
        
        private Error err = new Error()
        {
            ErrCode = -2,
            ErrContent = "Timeout"
        };

        private Action<ChatNetworkState> networkStateChangeCallback;
        private Action onConnect;
        private Action onDisconnect;
        private Action sendFailCallback;
        
        private ChatNetworkState networkState;
        private string chatAddress;

        public void Init(string address)
        {
            networkState = ChatNetworkState.None;
            this.chatAddress = address;
                
            foreach (var msgIdType in Enum.GetNames(typeof(ChatProtoMsgType.MsgId)))
            {
                var msgId = (int)Enum.Parse<ChatProtoMsgType.MsgId>(msgIdType);
                requestQueue.Add(msgId, new Queue<MessageInfo>());
                messageDispatcher.Add(msgId, new SortedList<ChatNetListenerHandle, Action<IMessage, IMessage>>());
            }

            NetworkManager.Instance.RegisterHandleReceiveMessageEvent(connectId, HandleReceiveMessage);
            NetworkManager.Instance.RegisterConnectEvent(connectId, HandleConnectEvent);
            NetworkManager.Instance.RegisterDisconnectEvent(connectId, HandleDisconnectEvent);
            NetworkManager.Instance.RegisterReconnectEvent(connectId, HandleReconnectingEvent);
            NetworkManager.Instance.RegisterReconnectSuccessEvent(connectId, HandleReconnectSuccessEvent);
            NetworkManager.Instance.RegisterHandleReceiveErrorMessageEvent(connectId, HandleReceiveErrorMessage);
        }
        
        public void Update(float elapseSeconds, float realElapseSeconds)
        {
            var nowTime = DHUtility.GetGameTime(DHUtility.TicksType.S);
            toDeleteList.Clear();
            
            foreach (var requestingEntry in requestingDic)
            {
                var messageInfo = requestingEntry.Value;

                if (nowTime - messageInfo.CreateTime > UChatConfig.MessageTimeout)
                {
                    toDeleteList.Add(requestingEntry.Value);
                }
            }

            if (toDeleteList.Count > 0)
            {
                foreach (var messageInfo in toDeleteList)
                {
                    HandleReceiveMessage(messageInfo.Group, messageInfo.Cmd, null);
                }
            }

            if (toRemoveListener.Count > 0)
            {
                foreach (var handle in toRemoveListener)
                {
                    if(messageDispatcher.ContainsKey(handle.CmdGroupId))
                    {
                        messageDispatcher[handle.CmdGroupId].Remove(handle);
                    }
                }
                
                toRemoveListener.Clear();
            }
        }

        protected override void Release()
        {
            onConnect = null;
            onDisconnect = null;

            if (!NetworkManager.Instance) return;

            NetworkManager.Instance.UnregisterHandleReceiveMessageEvent(connectId, HandleReceiveMessage);
            NetworkManager.Instance.UnregisterConnectEvent(connectId, HandleConnectEvent);
            NetworkManager.Instance.UnregisterDisconnectEvent(connectId, HandleDisconnectEvent);
            NetworkManager.Instance.UnregisterReconnectEvent(connectId, HandleReconnectingEvent);
            NetworkManager.Instance.UnregisterReconnectSuccessEvent(connectId, HandleReconnectSuccessEvent);
            NetworkManager.Instance.UnregisterHandleReceiveErrorMessageEvent(connectId, HandleReceiveErrorMessage);
            Close();
            
            requestQueue.Clear();
            messageDispatcher.Clear();
            toDeleteList.Clear();
        }

        private void SetTimeoutRspPbData(ref IMessage responseData, IMessage requestData)
        {
            var setDefaultError = false;
            
            if (requestData == null)
            {
                setDefaultError = true;
            }
            else if (requestData is TranslateReq translateReq &&
                     responseData is TranslateRsp translateRsp)
            {
                translateRsp.MessageID = translateReq.MessageID;
                translateRsp.Error = err;
            }
            else if (requestData is ChannelChatReq channelChatReq &&
                     responseData is ChannelChatRsp channelChatRsp)
            {
                channelChatRsp.ChannelID = channelChatReq.ChannelID;
                channelChatRsp.ChannelType = channelChatReq.ChannelType;
                channelChatRsp.ClientSeq = channelChatReq.ClientSeq;
                channelChatRsp.Error = err;
            }
            else if (requestData is PrivateChatReq privateChatReq &&
                     responseData is PrivateChatRsp privateChatRsp)
            {
                privateChatRsp.Receiver = privateChatReq.Receiver;
                privateChatRsp.ClientSeq = privateChatReq.ClientSeq;
                privateChatRsp.Error = err;
            }
            else if (requestData is ChannelRecordReq channelRecordReq &&
                     responseData is ChannelRecordRsp channelRecordRsp)
            {
                channelRecordRsp.ChannelType = channelRecordReq.ChannelType;
                channelRecordRsp.ChannelID = channelRecordReq.ChannelID;
                channelRecordRsp.Error = err;
            }
            else if (requestData is PrivateRecordReq privateRecordReq &&
                     responseData is PrivateRecordRsp privateRecordRsp)
            {
                privateRecordRsp.Receiver = privateRecordReq.Receiver;
                privateRecordRsp.Error = err;
            }
            else
            {
                setDefaultError = true;
            }

            if (setDefaultError)
            {
                var testType = responseData.GetType();
                var errorField = testType.GetField("error_", BindingFlags.NonPublic | BindingFlags.Instance);
                if (errorField != null)
                {
                    errorField.SetValue(responseData, err);
                }
                else
                {
                    DHLog.Error($"[ChatNet] timeout {testType} Set Error fail");
                }
            }
        }

        private static int GetRspMsgId(byte group, byte cmd)
        {
            return group * 1000 + cmd;
        }

        private void HandleReceiveMessage(byte group, byte cmd, byte[] bytes)
        {
            var cmdGroupId = GetRspMsgId(group, cmd);
            var msgId = (ChatProtoMsgType.MsgId) cmdGroupId;

            if (!ChatProtoMsgType.RsqChatMsgMsgDict.TryGetValue(msgId, out var rspMsgType))
            {
                DHLog.Error($"Can't find response type with id: {msgId}");
                return;
            }

            try
            {
                var responseData = (IMessage) Activator.CreateInstance(rspMsgType);
                var hasSendData = requestingDic.TryGetValue(cmdGroupId, out var messageInfo);
                
                if (bytes != null)
                {
                    responseData.MergeFrom(bytes);
                    DHLog.Debug($"[ChatNet] Receive Message: {rspMsgType} data: {responseData}");
                }
                else
                {
                    SetTimeoutRspPbData(ref responseData, messageInfo?.RequestData);
                    DHLog.Debug($"[ChatNet] Message Timeout: {rspMsgType} data: {responseData}");
                }

                try
                {
                    // 先是处理request的callback 再 dispatch msg
                    if (hasSendData)
                    {
                        messageInfo?.Callback?.Invoke(responseData);
                    }

                    DispatchMsg(cmdGroupId, responseData, messageInfo?.RequestData);
                }
                catch (Exception e)
                {
                    DHLog.Error($"[ChatNet] {e}");
                }

                finally
                {
                    if (hasSendData)
                    {
                        requestingDic.Remove(cmdGroupId);
                    }

                    if (messageInfo != null)
                    {
                        ReferencePool.Release(messageInfo);
                    }
                }
            }
            catch (Exception e)
            {
                DHLog.Error($"[ChatNet] {e}");
            }

            finally
            {
                if (requestQueue[cmdGroupId].Count > 0)
                {
                    SendRequest(cmdGroupId, requestQueue[cmdGroupId].Dequeue());
                }
            }
        }

        private void HandleConnectEvent()
        {
            networkState = ChatNetworkState.Connected;

            onConnect?.Invoke();
        }

        private void HandleDisconnectEvent()
        {
            DHLog.Debug("[ChatNet] Net Disconnect.");
            networkState = ChatNetworkState.Disconnect;
            onDisconnect?.Invoke();
        }

        private void HandleReconnectingEvent()
        {
            DHLog.Debug("[ChatNet] Try Reconnecting.");
            networkState = ChatNetworkState.Connecting;
        }

        private void HandleReconnectSuccessEvent()
        {
            DHLog.Debug("[ChatNet] Try HandleReconnectSuccessEvent.");
            networkState = ChatNetworkState.Connected;
        }
    
        private void HandleReceiveErrorMessage(int errorCode)
        {
            DHLog.Debug($"[Chat Net Error] host: {chatAddress}");
            DHLog.Error($"[Chat Net Error] Code: {errorCode}");
            DHLog.Debug($"[Chat Net Error] 错误码参考文档 https://dhgames2011.feishu.cn/wiki/wikcntHR28ZEFIbulU5RNVeMo1c#uXLsHg");
        }

        public void Connect()
        {
            networkState = ChatNetworkState.Connecting;
            string url = chatAddress;

#if UNITY_WEBGL || WECHAT_MINI
            string host = url;
            int port = 0;
#else
            var ipAddress = url.Split(':');
            if (ipAddress.Length != 2)
            {
                DHLog.Error($"获取到 ugate address {url} 不可用");
                return;
            }
            string host = ipAddress[0];
            int port = int.Parse(ipAddress[1]);
#endif
            
#if UNITY_WEBGL || WECHAT_MINI
            UNetConnectConfiguration configuration =
                new UNetConnectConfiguration(UNetServiceType.WebsocketService, connectId);        
#else
        UNetConnectConfiguration configuration =
            new UNetConnectConfiguration(UNetServiceType.TCPService, connectId);
#endif

            configuration.EnableMessageType(UNetIncomingMessageType.DebugMessage);
            configuration.EnableMessageType(UNetIncomingMessageType.WarningMessage);
            configuration.EnableMessageType(UNetIncomingMessageType.ErrorMessage);
            configuration.EnableSilenceReconnect = true;
            configuration.HeartBeatInterval = 10;
            configuration.MaxHeartBeatMissCount = 3;
            configuration.ConnectTimeout = 10;
            configuration.AutoReconnectCount = 1;
            
            NetworkManager.Instance.Connect(configuration, host, port);
        }

        public void ReBuildConnect()
        {
            Close(Connect);
        }

        public void Send(ChatProtoMsgType.MsgId enumMsgId, IMessage requestData, Action<IMessage> callback = null, Action failCallback = null)
        {
            if (networkState != ChatNetworkState.Connected)
            {
                //sendFailCallback?.Invoke();
                failCallback?.Invoke();
                return;
            }
            
            int msgId = (int) enumMsgId;
            if (networkState != ChatNetworkState.Connected) return;

            byte group = (byte) (msgId / 1000);
            byte cmd = (byte) (msgId % 1000);

            var messageInfo = ReferencePool.Acquire<MessageInfo>();
            
            messageInfo.Group = group;
            messageInfo.Cmd = cmd;
            messageInfo.RequestData = requestData;
            messageInfo.Callback = callback;

            if (requestingDic.ContainsKey(msgId))
            {
                requestQueue[msgId].Enqueue(messageInfo);
            }
            else
            {
                SendRequest(msgId, messageInfo);
            }
        }

        private void SendRequest(int msgId, MessageInfo messageInfo)
        {
            messageInfo.CreateTime = DHUtility.GetGameTime(DHUtility.TicksType.S);
            requestingDic.Add(msgId, messageInfo);
            NetworkManager.Instance.Send(connectId, messageInfo.Group, messageInfo.Cmd, messageInfo.RequestData.ToByteArray());
            DHLog.Debug($"[ChatNet][Send] MessageType: {ChatProtoMsgType.FromMsgId[(ChatProtoMsgType.MsgId)msgId]} data: {messageInfo.RequestData}");
        }
    
        public ChatNetListenerHandle AddListener(int msgId, Action<IMessage, IMessage> callback)
        {
            ChatNetListenerHandle handle = ChatNetListenerHandle.Create(msgId);
            messageDispatcher[msgId].Add(handle, callback);
            return handle;
        }

        public void RemoveListener(ChatNetListenerHandle handle)
        {
            toRemoveListener.Add(handle);
        }

        public void DispatchMsg(int msgId, IMessage responseData, IMessage requestData)
        {
            foreach (var callback in messageDispatcher[msgId].Values)
            {
                callback(responseData, requestData);
            }
        }
        
        public void SetNetStateChangeCallback(Action<ChatNetworkState> changeCallback)
        {
            this.networkStateChangeCallback = changeCallback;
        }
        
        public void SetOnConnect(Action onConnect)
        {
            this.onConnect = onConnect;
        }
        
        public void SetOnDisconnect(Action onDisconnect)
        {
            this.onDisconnect = onDisconnect;
        }
        
        public void SetOnSendFail(Action callback)
        {
            this.sendFailCallback = callback;
        }

        public void Close(Action closeCallback = null)
        {
            networkState = ChatNetworkState.None;

            foreach (var messageInfoEntry in requestingDic)
            {
                ReferencePool.Release(messageInfoEntry.Value);
            }
            
            requestingDic.Clear();
            
            foreach (var rsqQueueEntry in requestQueue)
            {
                var msgQueue = rsqQueueEntry.Value;

                while (msgQueue.Count > 0)
                {
                    ReferencePool.Release(msgQueue.Dequeue());
                }
            }
            
            if (!NetworkManager.Instance) return;
            NetworkManager.Instance.Close(connectId, closeCallback);
        }
    }
}