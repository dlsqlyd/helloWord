using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using UnityEngine;

namespace DH.UNet.Example
{
    public class MultipleConnectExample : MonoBehaviour
    {
        private UNetClient netClient;
        private Dictionary<string, ConnectWrap> networkConnectDic;
        private Dictionary<string, ConnectWrapEvent> connectWrapEventDic;
        /// <summary>
        /// 缓存等待删除的连接
        /// </summary>
        private List<string> pendingRemoveConnectIds;

        private void Awake()
        {
            networkConnectDic = new Dictionary<string, ConnectWrap>();
            connectWrapEventDic = new Dictionary<string, ConnectWrapEvent>();
            pendingRemoveConnectIds = new List<string>();
            
            /**
             * 1. 初始化 NetClient
             * 2. 设置启用的Service，目前只支持 TCPService
             * 3. 启动NetClient
             */
            
            netClient = UNetClient.Instance;
            netClient.Init();

            UNetConfiguration configuration = new UNetConfiguration
            {
                ServiceType = UNetServiceType.TCPService, 
                ThreadName = "UNetTestExample"
            };
            
            netClient.SetupService(configuration);
            netClient.Start();
        }

        private void OnDestroy()
        {
            networkConnectDic.Clear();
            networkConnectDic = null;
            
            pendingRemoveConnectIds.Clear();
            pendingRemoveConnectIds = null;
            
            /**
             * 关闭NetClient，会关闭所有连接，释放所有资源
             */
            netClient.Shutdown();
            netClient = null;
        }

        private void Update()
        {
            //更新当前活跃连接
            foreach (var connect in networkConnectDic)
            {
                UpdateConnectWrap(connect.Value); 
                
                /***
                 * 协议请求超时逻辑
                 */
                TimeoutTaskUpdate(connect.Value);
            }
            
            //移除Close的连接
            foreach (var removeConnectId in pendingRemoveConnectIds)
            {
                networkConnectDic.Remove(removeConnectId);
            }
            
            pendingRemoveConnectIds.Clear();
        }

        private void UpdateConnectWrap(ConnectWrap connectWrap)
        {
            /**
             * 获取目标连接接收到的服务器消息；
             * 注意：心跳、重连消息不会被读取到
             *
             * ！！！重要！！！ incoming message 处理完成后必须被回收， netClient.ReadMessage 和 netClient.RecycleMessage 必须成对出现
             * 
             */
            IUNetIncomingMessage incomingMessage = null;
            while ((incomingMessage = netClient.ReadMessage(connectWrap.ConnectId)) != null)
            {
                HandleIncomingMessage(connectWrap, incomingMessage);
                netClient.RecycleMessage(connectWrap.ConnectId, incomingMessage);
            }
        }

        /// <summary>
        /// 根据消息类型，处理消息；
        /// DebugMessage 内部调试信息，release版本不会有任何此类消息；
        /// WarningMessage 警告信息，release版本会包含，有警告需要注意，但不会影响UNet正常运行；
        /// ErrorMessage 用于所有错误异常信息，包含socket异常；特别注意消息内的 ErrorCode，在 HandleIncomingMessageError 中，有详细说明；
        /// Data 数据消息，代表从服务器接收到的所有PB消息（密钥交换、心跳，重连三种除外），可以添加消息处理回调；
        /// StatusChange ： 当GetConnectStatus(string) 获取到的状态改变时，就收到这个消息，可以用来监听连接成功断开事件
        /// </summary>
        /// <param name="message"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void HandleIncomingMessage(ConnectWrap connectWrap, IUNetIncomingMessage message)
        {
            switch (message.MessageType)
            {
                case UNetIncomingMessageType.DebugMessage:
                case UNetIncomingMessageType.WarningMessage:
                    Debug.LogWarning($"Debug Info : {message.ErrorCode} : {message.ErrorMsg}");
                    break;
                
                case UNetIncomingMessageType.ErrorMessage:
                    HandleIncomingMessageError(connectWrap, message);
                    Debug.LogError($"Debug Info : {message.ErrorCode} : {message.ErrorMsg}");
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
        
        private void UpdateHeartbeatSyncServerTimestamp(ConnectWrap connectWrap, IUNetIncomingMessage message)
        {
            Debug.Log($"Sync Server Timestamp : {connectWrap.ConnectId}, {message.HeartbeatSyncTimestamp} ms");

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
            Debug.LogWarning(" HandleConnectStatusChange : " + message.ConnectStatus);
            
            UNetConnectStatus status = message.ConnectStatus;
            
            Debug.LogWarning($"ConnectedID: {connectWrap.ConnectId}, LastConnectStatus : {connectWrap.LastConnectStatus}, ConnectStatus : {status}");
            
            if (status == connectWrap.LastConnectStatus)
            {
                return;
            }

            if (connectWrap.LastConnectStatus == UNetConnectStatus.Reconnecting && status == UNetConnectStatus.Connected)
            {
                //可以关闭重连的UI
                Debug.Log($"ConnectedID: {connectWrap.ConnectId}重连完成了，可以关闭网络UI了...");
                
                var connectWrapEvent = GetConnectWrapEvent(connectWrap.ConnectId);
                connectWrapEvent?.RaiseReconnectSuccessEvent();
            }
            else if (connectWrap.LastConnectStatus != UNetConnectStatus.Connected && status == UNetConnectStatus.Connected)
            {
                Debug.Log("ConnectedEvent?.Invoke();");
                
                var connectWrapEvent = GetConnectWrapEvent(connectWrap.ConnectId);
                connectWrapEvent?.RaiseConnectedEvent();
            }
            else if (LastConnectStatusIsTryOrConnect(connectWrap) && status == UNetConnectStatus.Disconnected)
            {
                Debug.Log("DisconnectEvent?.Invoke();");
                
                var connectWrapEvent = GetConnectWrapEvent(connectWrap.ConnectId);
                connectWrapEvent?.RaiseDisconnectEvent();
            }
            else if (connectWrap.LastConnectStatus != UNetConnectStatus.Reconnecting && status == UNetConnectStatus.Reconnecting)
            {
                //可以打开重连的UI
                Debug.Log("开始重连了...");
                
                var connectWrapEvent = GetConnectWrapEvent(connectWrap.ConnectId);
                connectWrapEvent?.RaiseReconnectingEvent();
            }
                
            connectWrap.LastConnectStatus = status;
        }
        

        /// <summary>
        /// 处理接收到的服务器消息
        /// </summary>
        /// <param name="group"></param>
        /// <param name="cmd"></param>
        /// <param name="data">PB 消息</param>
        private void HandleIncomingMessageData(ConnectWrap connectWrap, byte group, byte cmd, byte[] data)
        {
            //data根据协议应该使用 PB 反序列化
            Debug.LogWarning($"Application data :  { Encoding.UTF8.GetString(data)}");

            StopSendTimeoutTask(connectWrap.ConnectId, group, cmd);

            var connectWrapEvent = GetConnectWrapEvent(connectWrap.ConnectId);
            connectWrapEvent?.RaiseHandleReceiveMessageEvent(group, cmd, data);
        }

        /// <summary>
        /// 根据ErrorCode进行对应处理：SocketError 为 -1 ~ 11004，UNet自定义错误码开始于20000
        /// ！！！特别注意 ！！！
        /// 如果 ErrorCode 是 UNetErrorCode.PeerDisconnect，代表当前连接已经被彻底断掉（重连也失败了），游戏应该关闭当前连接，重新创建新的连接； 
        /// </summary>
        /// <param name="message"></param>
        private void HandleIncomingMessageError(ConnectWrap connectWrap, IUNetIncomingMessage message)
        {
            switch (message.ErrorCode)
            {
                case UNetErrorCode.ConnectFailed:
                    //close and connect again
                    break;
                
                case UNetErrorCode.PeerDisconnect:
                    //可以关闭连接netClient.Close(connectId);或者尝试手动重连（不能关闭连接），根据项目需求确定；
                    //netClient.Reconnect(connectId);
                    Close(connectWrap.ConnectId);
                    break;
                
                case UNetErrorCode.ServerKickNtfClient:
                    Debug.Log("被服务器踢下线，reason: " + message.ErrorMsg);
                    Close(connectWrap.ConnectId);
                    break;
                    
                case UNetErrorCode.ServerRefuseReconnect:
                case UNetErrorCode.DNSParseDomainNameError:
                case UNetErrorCode.OtherDeviceLogin:
                case UNetErrorCode.DataParseError:
                case UNetErrorCode.ExceptionError:
                    //should close connect
                    Close(connectWrap.ConnectId);
                    break;
            }
        }
        
        public string GetConnectIP(string connectId)
        {
            if (!networkConnectDic.TryGetValue(connectId, out var connectWrap))
            {
                return "";
            }

            return netClient.GetConnectIP(connectId);
        }

        /// <summary>
        /// 使用configuration创建连接
        /// </summary>
        public void Connect(string connectId)
        {
            if (networkConnectDic.ContainsKey(connectId))
            {
                return;
            }
            
            /**
             * 1. 需要通过 IGameInfoProvider 给UNet提供重连机制需要的 RoleId;
             * 
             */
            UNetConnectConfiguration configuration =
                new UNetConnectConfiguration(UNetServiceType.TCPService, connectId);
            
            /**
             * 启用的消息类型
             * DebugMessage ： UNet的release版本中不会收到此类消息；
             * WarningMessage ：不需要处理，但要注意；
             * ErrorMessage ：必须启用，用以接受异常消息；
             * Data ： 应用消息，默认启用；
             *
             * 其他消息暂未使用
             */
            configuration.EnableMessageType(UNetIncomingMessageType.DebugMessage);
            configuration.EnableMessageType(UNetIncomingMessageType.WarningMessage);
            configuration.EnableMessageType(UNetIncomingMessageType.ErrorMessage);

            /**
             * 使用IP创建连接，只能在测试时使用，项目必须使用域名创建连接
             */
            IPAddress ipAddress = IPAddress.Parse("10.0.11.68");
            netClient.Connect(configuration, ipAddress, 18887);
            
            /**
             * 使用域名创建连接
             * netClient.Connect(configuration, domainName, port);
             * 
             */
            
            networkConnectDic.Add(connectId, new ConnectWrap(connectId));
        }

        /// <summary>
        /// 目标连接，发送数据
        /// </summary>
        public void Send(string connectId, byte group, byte cmd, byte[] data)
        {
            /**
             * 直接发送数据（内部也是封装为IUNetOutgoingMessage）
             */
            netClient.Send(connectId, group, cmd, data);
        }

        public void Send(string connectId, byte group, byte cmd, byte[] data, bool useTimeout)
        {
            /**
             * 直接发送数据（内部也是封装为IUNetOutgoingMessage）
             */
            netClient.Send(connectId, group, cmd, data);

            if (useTimeout)
            {
                StartSendTimeoutTask(connectId, group, cmd);
            }
        }

        /// <summary>
        /// 关闭目标连接
        /// </summary>
        public void Close(string connectId)
        {
            netClient.Close(connectId);
            
            pendingRemoveConnectIds.Add(connectId);
            connectWrapEventDic.Remove(connectId);
        }
        
        #region Event 注册回调事件，如果有其他事件，统一添加

        public ConnectWrapEvent GetConnectWrapEvent(string connectId)
        {
            if (connectWrapEventDic.TryGetValue(connectId, out var connectWrapEvent))
            {
                return connectWrapEvent;
            }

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
        
        public void RegisterHandleReceiveMessageEvent(string connectId, Action<byte,byte,byte[]> OnHandleReceiveMessageEvent)
        {
            if (!connectWrapEventDic.TryGetValue(connectId, out var connectWrap))
            {
                connectWrap = new ConnectWrapEvent(connectId);
                connectWrapEventDic.Add(connectId, connectWrap);
            }

            connectWrap.HandleReceiveMessageEvent += OnHandleReceiveMessageEvent;
        }
        
        public void UnregisterHandleReceiveMessageEvent(string connectId, Action<byte,byte,byte[]> OnHandleReceiveMessageEvent)
        {
            if (!connectWrapEventDic.TryGetValue(connectId, out var connectWrap))
            {
                return;
            }

            connectWrap.HandleReceiveMessageEvent -= OnHandleReceiveMessageEvent;
            
        }

        #endregion

        #region timeout task 协议请求超时逻辑
        private void StartSendTimeoutTask(string connectId, byte group, byte cmd, float timeout = 30)
        {
            if (!networkConnectDic.TryGetValue(connectId, out var connectWrap))
            {
                return;
            }
            
            TimeoutTask sendTask = new TimeoutTask
            {
                ConnectId = connectId,
                Group = group,
                Cmd = cmd,
                Timestamp = Time.realtimeSinceStartup,
                Time = timeout,
            };
            
            connectWrap.PendingTimeoutTasks.Add(sendTask);
        }

        private void StopSendTimeoutTask(string connectId, byte group, byte cmd)
        {
            if (!networkConnectDic.TryGetValue(connectId, out var connectWrap))
            {
                return;
            }
            
            int count = connectWrap.PendingTimeoutTasks.Count;
            for (int index = 0; index < count; index++)
            {
                var task = connectWrap.PendingTimeoutTasks[index];
                if (task.ConnectId == connectId && task.Group == group && task.Cmd == cmd)
                {
                    connectWrap.PendingTimeoutTasks.RemoveAt(index);
                    break;
                }
            }
        }

        private void TimeoutTaskUpdate(ConnectWrap connectWrap)
        {
            int count = connectWrap.PendingTimeoutTasks.Count;
            if (count <= 0)
            {
                return;
            }
            
            var curTime = Time.realtimeSinceStartup;
            for (int index = 0; index < count; index++)
            {
                var task = connectWrap.PendingTimeoutTasks[index];
                if (curTime - task.Timestamp <= task.Time)
                {
                    continue;
                }
                
                connectWrap.AlreadyTimeoutTaskCaches.Add(index);
            }
            
            foreach (var taskIndex in connectWrap.AlreadyTimeoutTaskCaches)
            {
                connectWrap.PendingTimeoutTasks.RemoveAt(taskIndex);
                
                var task = connectWrap.PendingTimeoutTasks[taskIndex];
                
                var connectWrapEvent = GetConnectWrapEvent(connectWrap.ConnectId);
                connectWrapEvent?.RaiseSendDataTimeoutEvent(task.ConnectId, task.Group, task.Cmd);
            }
            
            connectWrap.AlreadyTimeoutTaskCaches.Clear();
        }

        #endregion
        
    }
}