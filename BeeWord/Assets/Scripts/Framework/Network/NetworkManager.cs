#if BEEWORD_DH_ONLINE
using System;
using System.Collections.Generic;
using System.Net;
using DH.NativeCore.MonoSingleton;
using DH.UNet;
using DH.UNet.Example;
using DHFramework;
using UnityEngine;

namespace SP.Framework
{
    public class NetworkManager : MonoSingleton<NetworkManager>
    {
        private class MessagePeer : IReference
        {
            public ConnectWrap Wrap;
            public IUNetIncomingMessage Message;

            public static MessagePeer Create(ConnectWrap wrap, IUNetIncomingMessage message)
            {
                var item = ReferencePool.Acquire<MessagePeer>();
                item.Wrap = wrap;
                item.Message = message;
                return item;
            }

            public void Clear()
            {
                Wrap = null;
                Message = null;
            }
        }

        private UNetClient netClient;
        private Dictionary<string, ConnectWrap> networkConnectDic;
        private Dictionary<string, ConnectWrapEvent> connectWrapEventDic;
        private UnityThreadModule threadModule;
        private List<MessagePeer> messagePool = new List<MessagePeer>(10);

        public UNetClient NetClient => netClient;

        protected override void Init()
        {
            threadModule = new UnityThreadModule();
            networkConnectDic = new Dictionary<string, ConnectWrap>();
            connectWrapEventDic = new Dictionary<string, ConnectWrapEvent>();
            netClient = UNetClient.Instance;
            netClient.Init();

            UNetConfiguration configuration = new UNetConfiguration
            {
#if UNITY_WEBGL || WECHAT_MINI
                ServiceType = UNetServiceType.WebsocketService,
#else
                ServiceType = UNetServiceType.TCPService,
#endif
                ThreadName = "NetworkManager"
            };

            netClient.SetupService(configuration);
            netClient.Start();
        }

        protected override void Release()
        {
            networkConnectDic?.Clear();
            networkConnectDic = null;

            netClient?.Shutdown();
            netClient = null;
        }

        private void Update()
        {
            try
            {
                DoUpdateConnect();
                DoMessage();
                DoUpdateThreadModule();
            }
            catch (Exception e)
            {
                DHLog.Error(e.ToString());
            }
        }

        private void DoUpdateThreadModule()
        {
            if (threadModule == null)
                return;
            threadModule.Update(Time.deltaTime, Time.unscaledTime);
        }
        
        private void DoUpdateConnect()
        {
            if (networkConnectDic != null)
            {
                foreach (var connect in networkConnectDic)
                {
                    UpdateConnectWrap(connect.Value);
                }
            }
        }

        private void DoMessage()
        {
            // 缓存消息后进行处理，防止迭代器失效
            if (messagePool != null && messagePool.Count > 0)
            {
                foreach (var item in messagePool)
                {
                    if (networkConnectDic != null && networkConnectDic.ContainsKey(item.Wrap.ConnectId))
                    {
                        HandleIncomingMessage(item.Wrap, item.Message);
                    }
                    
                    netClient?.RecycleMessage(item.Wrap.ConnectId, item.Message);
                    ReferencePool.Release(item);
                }
                messagePool?.Clear();
            }
        }

        private void UpdateConnectWrap(ConnectWrap connectWrap)
        {
            IUNetIncomingMessage incomingMessage = null;
            while ((incomingMessage = netClient.ReadMessage(connectWrap.ConnectId)) != null)
            {
                messagePool.Add(MessagePeer.Create(connectWrap, incomingMessage));
            }
        }

        private void HandleIncomingMessage(ConnectWrap connectWrap, IUNetIncomingMessage message)
        {
            switch (message.MessageType)
            {
                case UNetIncomingMessageType.DebugMessage:
                case UNetIncomingMessageType.WarningMessage:
                    DHLog.Debug(
                        $"Debug Info :connectId: {connectWrap.ConnectId},  {message.ErrorCode} : {message.ErrorMsg}");
                    break;

                case UNetIncomingMessageType.ErrorMessage:
                    HandleIncomingMessageError(connectWrap, message);
                    DHLog.Debug(
                        $"Debug Info :connectId: {connectWrap.ConnectId},  {message.ErrorCode} : {message.ErrorMsg}");
                    break;

                case UNetIncomingMessageType.Data:
                    HandleIncomingMessageData(connectWrap, message.Group, message.CMD, message.Data);
                    break;

                case UNetIncomingMessageType.StatusChange:
                    HandleConnectStatusChange(connectWrap, message);
                    break;

                case UNetIncomingMessageType.HeartBeatMessage:
                    UpdateHeartbeatSyncServerTimestamp(connectWrap, message);
                    break;

                default:
                    throw new NotImplementedException();
            }
        }

        private void HandleIncomingMessageData(ConnectWrap connectWrap, byte group, byte cmd, byte[] data)
        {
            //data根据协议应该使用 PB 反序列化
            //DHLog.Debug($"Application data :  {Encoding.UTF8.GetString(data)}");

            var connectWrapEvent = GetConnectWrapEvent(connectWrap.ConnectId);
            connectWrapEvent?.RaiseHandleReceiveMessageEvent(group, cmd, data);
        }

        private void UpdateHeartbeatSyncServerTimestamp(ConnectWrap connectWrap, IUNetIncomingMessage message)
        {
            //DHLog.Debug($"Sync Server Timestamp : {connectWrap.ConnectId}, {message.HeartbeatSyncTimestamp} ms");

            connectWrap.ServerTimestamp = message.HeartbeatSyncTimestamp;
        }

        /// <summary>
        /// 如果上一次是在Connecting，VerifyConnecting，Connected任何一种状态，当断开时，都应该调用DisconnectEvent事件
        /// </summary>
        /// <returns></returns>
        private bool LastConnectStatusIsTryOrConnect(ConnectWrap connectWrap)
        {
            return connectWrap.LastConnectStatus == UNetConnectStatus.Connected ||
                   connectWrap.LastConnectStatus == UNetConnectStatus.Connecting ||
                   connectWrap.LastConnectStatus == UNetConnectStatus.VerifyConnecting ||
                   connectWrap.LastConnectStatus == UNetConnectStatus.Reconnecting;
        }

        private void HandleConnectStatusChange(ConnectWrap connectWrap, IUNetIncomingMessage message)
        {
            DHLog.Debug(" HandleConnectStatusChange : " + message.ConnectStatus);

            UNetConnectStatus status = message.ConnectStatus;

            DHLog.Debug(
                $"connectId: {connectWrap.ConnectId}, LastConnectStatus : {connectWrap.LastConnectStatus}, ConnectStatus : {status}");

            if (status == connectWrap.LastConnectStatus)
            {
                return;
            }

            if (connectWrap.LastConnectStatus == UNetConnectStatus.Reconnecting && status == UNetConnectStatus.Connected)
            {
                //可以关闭重连的UI
                DHLog.Debug($"connectId: {connectWrap.ConnectId}, 重连完成了，可以关闭网络UI了...");

                var connectWrapEvent = GetConnectWrapEvent(connectWrap.ConnectId);
                connectWrapEvent?.RaiseReconnectSuccessEvent();
            }
            else if (connectWrap.LastConnectStatus != UNetConnectStatus.Connected && status == UNetConnectStatus.Connected)
            {
                DHLog.Debug("ConnectedEvent?.Invoke();");

                var connectWrapEvent = GetConnectWrapEvent(connectWrap.ConnectId);
                connectWrapEvent?.RaiseConnectedEvent();
            }
            else if (LastConnectStatusIsTryOrConnect(connectWrap) && status == UNetConnectStatus.Disconnected)
            {
                DHLog.Debug("DisconnectEvent?.Invoke();");

                var connectWrapEvent = GetConnectWrapEvent(connectWrap.ConnectId);
                connectWrapEvent?.RaiseDisconnectEvent();
            }
            else if (connectWrap.LastConnectStatus != UNetConnectStatus.Reconnecting &&
                     status == UNetConnectStatus.Reconnecting)
            {
                //可以打开重连的UI
                DHLog.Debug($"connectId: {connectWrap.ConnectId}开始重连了...");

                var connectWrapEvent = GetConnectWrapEvent(connectWrap.ConnectId);
                connectWrapEvent?.RaiseReconnectingEvent();
            }

            connectWrap.LastConnectStatus = status;
        }

        private void HandleIncomingMessageError(ConnectWrap connectWrap, IUNetIncomingMessage message)
        {
            var connectWrapEvent = GetConnectWrapEvent(connectWrap.ConnectId);
            connectWrapEvent?.RaiseReceiveErrorMessageEvent(message.ErrorCode);
        }

        public string GetConnectIP(string connectId)
        {
            if (!networkConnectDic.TryGetValue(connectId, out var connectWrap))
            {
                return "";
            }

            return netClient.GetConnectIP(connectId);
        }

        public long GetServerTimestamp(string connectId)
        {
            if (!networkConnectDic.TryGetValue(connectId, out var connectWrap))
            {
                return 0;
            }

            return connectWrap.ServerTimestamp;
        }

        public void Reconnect(string connectId)
        {
            netClient.Reconnect(connectId);
        }

        public void Connect(string connectId, string ip, int port)
        {
            if (networkConnectDic.ContainsKey(connectId))
            {
                DHLog.Debug($" already connect {connectId}");
                return;
            }

            DHLog.Debug(ip);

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

            if (IPAddress.TryParse(ip, out IPAddress ipAddress))
            {
                netClient.Connect(configuration, ipAddress, port);
            }
            else
            {
                netClient.ConnectAsync(configuration, ip, port);
            }

            //netClient.Connect(configuration, "ih-dev-gate.dhgames.cn", 18887);
            //netClient.Connect(configuration, "www.baidu.com", 18887);
            //netClient.Connect(configuration, "ugate-clienttest.dhgames.cn", 18889);

            var container = networkConnectDic;
            threadModule.RunOnNextFrame(() => { container.Add(connectId, new ConnectWrap(connectId)); });
        }

        public void Close(string connectId, Action closeCallback = null)
        {
            DHLog.Debug($" Close {connectId}");

            netClient.Close(connectId);
            networkConnectDic.Remove(connectId);
            threadModule.RunOnNextFrame(() =>
            {
                threadModule.RunOnNextFrame(() => { closeCallback?.Invoke(); });
            });
        }

        public void Release(string connectId)
        {
            if (networkConnectDic.ContainsKey(connectId))
            {
                netClient.Close(connectId);
                networkConnectDic.Remove(connectId);
            }

            if (connectWrapEventDic.ContainsKey(connectId))
            {
                connectWrapEventDic.Remove(connectId);
            }
        }

        #region Event 注册回调事件，如果有其他事件，统一添加

        public ConnectWrapEvent GetConnectWrapEvent(string connectId)
        {
            if (connectWrapEventDic.TryGetValue(connectId, out var connectWrapEvent))
            {
                return connectWrapEvent;
            }

            DHLog.Debug($"GetConnectWrapEvent {connectId} is null..");

            return null;
        }

        public void RegisterConnectEvent(string connectId, Action OnConnectedEvent)
        {
            if (!connectWrapEventDic.TryGetValue(connectId, out var connectWrap))
            {
                connectWrap = new ConnectWrapEvent(connectId);
                connectWrapEventDic.Add(connectId, connectWrap);
            }

            connectWrap.ConnectedEvent += OnConnectedEvent;
        }

        public void UnregisterConnectEvent(string connectId, Action OnConnectedEvent)
        {
            if (!connectWrapEventDic.TryGetValue(connectId, out var connectWrap))
            {
                return;
            }

            connectWrap.ConnectedEvent -= OnConnectedEvent;
        }

        public void RegisterReconnectEvent(string connectId, Action OnReconnectedEvent)
        {
            if (!connectWrapEventDic.TryGetValue(connectId, out var connectWrap))
            {
                connectWrap = new ConnectWrapEvent(connectId);
                connectWrapEventDic.Add(connectId, connectWrap);
            }

            connectWrap.ReconnectingEvent += OnReconnectedEvent;
        }

        public void UnregisterReconnectEvent(string connectId, Action OnReconnectedEvent)
        {
            if (!connectWrapEventDic.TryGetValue(connectId, out var connectWrap))
            {
                return;
            }

            connectWrap.ReconnectingEvent -= OnReconnectedEvent;
        }

        public void RegisterDisconnectEvent(string connectId, Action OnDisconnectEvent)
        {
            if (!connectWrapEventDic.TryGetValue(connectId, out var connectWrap))
            {
                connectWrap = new ConnectWrapEvent(connectId);
                connectWrapEventDic.Add(connectId, connectWrap);
            }

            connectWrap.DisconnectEvent += OnDisconnectEvent;
        }

        public void UnregisterDisconnectEvent(string connectId, Action OnDisconnectEvent)
        {
            if (!connectWrapEventDic.TryGetValue(connectId, out var connectWrap))
            {
                return;
            }

            connectWrap.DisconnectEvent -= OnDisconnectEvent;
        }

        public void RegisterHandleReceiveMessageEvent(string connectId,
            Action<byte, byte, byte[]> OnHandleReceiveMessageEvent)
        {
            if (!connectWrapEventDic.TryGetValue(connectId, out var connectWrap))
            {
                connectWrap = new ConnectWrapEvent(connectId);
                connectWrapEventDic.Add(connectId, connectWrap);
            }

            connectWrap.HandleReceiveMessageEvent += OnHandleReceiveMessageEvent;
        }

        public void UnregisterHandleReceiveMessageEvent(string connectId,
            Action<byte, byte, byte[]> OnHandleReceiveMessageEvent)
        {
            if (!connectWrapEventDic.TryGetValue(connectId, out var connectWrap))
            {
                return;
            }

            connectWrap.HandleReceiveMessageEvent -= OnHandleReceiveMessageEvent;
        }

        public void RegisterHandleReceiveErrorMessageEvent(string connectId, Action<int> OnHandleReceiveMessageEvent)
        {
            if (!connectWrapEventDic.TryGetValue(connectId, out var connectWrap))
            {
                connectWrap = new ConnectWrapEvent(connectId);
                connectWrapEventDic.Add(connectId, connectWrap);
            }

            connectWrap.ReceiveErrorMessageEvent += OnHandleReceiveMessageEvent;
        }

        public void UnregisterHandleReceiveErrorMessageEvent(string connectId, Action<int> OnHandleReceiveMessageEvent)
        {
            if (!connectWrapEventDic.TryGetValue(connectId, out var connectWrap))
            {
                return;
            }

            connectWrap.ReceiveErrorMessageEvent -= OnHandleReceiveMessageEvent;
        }

        #endregion
    }
}
#endif
