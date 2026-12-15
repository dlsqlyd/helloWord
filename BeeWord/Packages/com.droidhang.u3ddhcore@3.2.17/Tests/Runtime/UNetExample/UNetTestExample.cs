using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using DH.UNet.Utility;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DH.UNet.Example
{
    public class UNetTestExample : MonoBehaviour
    {
        struct TimeoutTask
        {
            public string ConnectId { get; set; }
            public byte Group { get; set; }
            public byte Cmd { get; set; }
            public float Timestamp { get; set; }
            public float Time { get; set; }
        }
        
        private UNetClient netClient;
        private string connectId = "test_1";
        private UNetConnectStatus lastConnectStatus = UNetConnectStatus.InvalidConnect;
        
        /// <summary>
        /// 用与协议请求的超时逻辑
        /// </summary>
        private List<TimeoutTask> pendingTimeoutTasks = null;
        private List<int> alreadyTimeoutTaskCaches = null;

        public event Action ConnectedEvent;
        public event Action DisconnectEvent;
        public event Action ReconnectingEvent;
        public event Action ReconnectSuccessEvent;
#pragma warning disable CS0067
        public event Action<byte, byte, byte[]> HandleReceiveMessageEvent;
#pragma warning restore CS0067
        public event Action<string, byte, byte> SendDataTimeoutEvent;
        
        private List<string> prepareSendData = new List<string>()
        {
            "This is short test message...",
            "This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.This is Test data.",
            "1",
            "1259874523658asdfsafidjoiasdfkldfs asldfjlaskdfj;laskdjf;las zsdfksaj;fdljwoenl;dv"
        };
        
        private void Awake()
        {
            pendingTimeoutTasks = new List<TimeoutTask>();
            alreadyTimeoutTaskCaches = new List<int>();
            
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
            /**
             * 关闭NetClient，会关闭所有连接，释放所有资源
             */
            netClient.Shutdown();
            netClient = null;
        }

        private void Update()
        {
            /**
             * 获取目标连接接收到的服务器消息；
             * 注意：心跳、重连消息不会被读取到
             *
             * ！！！重要！！！ incoming message 处理完成后必须被回收， netClient.ReadMessage 和 netClient.RecycleMessage 必须成对出现
             * 
             */
            IUNetIncomingMessage incomingMessage = null;
            while ((incomingMessage = netClient.ReadMessage(connectId)) != null)
            {
                HandleIncomingMessage(connectId, incomingMessage);
                netClient.RecycleMessage(connectId, incomingMessage);
            }
            
            /**
             * 协议请求超时逻辑
             */
            TimeoutTaskUpdate();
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
        private void HandleIncomingMessage(string connectId, IUNetIncomingMessage message)
        {
            switch (message.MessageType)
            {
                case UNetIncomingMessageType.DebugMessage:
                case UNetIncomingMessageType.WarningMessage:
                    Debug.LogWarning($"Debug Info : {message.ErrorCode} : {message.ErrorMsg}");
                    break;
                
                case UNetIncomingMessageType.ErrorMessage:
                    HandleIncomingMessageError(connectId, message);
                    Debug.LogError($"Debug Info : {message.ErrorCode} : {message.ErrorMsg}");
                    break;
                
                case UNetIncomingMessageType.Data:
                    HandleIncomingMessageData(connectId, message.Group, message.CMD, message.Data);
                    break;

                case UNetIncomingMessageType.StatusChange:
                    HandleConnectStatusChange(connectId, message);
                    break;
                
                case UNetIncomingMessageType.HeartBeatMessage:
                    UpdateHeartbeatSyncServerTimestamp(connectId, message);
                    break;
                
                default:
                    throw new NotImplementedException();
            }
        }
        
        /// <summary>
        /// 处理心跳包同步消息，可以获得心跳包同步的UGate服务器时间戳
        /// </summary>
        /// <param name="connectId"></param>
        /// <param name="message"></param>
        private void UpdateHeartbeatSyncServerTimestamp(string connectId, IUNetIncomingMessage message)
        {
            Debug.Log($"Sync Server Timestamp : {message.HeartbeatSyncTimestamp} ms");
        }
        
        /// <summary>
        /// 如果上一次是在Connecting，VerifyConnecting，Connected任何一种状态，当断开时，都应该调用DisconnectEvent事件
        /// </summary>
        /// <returns></returns>
        private bool LastConnectStatusIsTryOrConnect()
        {
            return lastConnectStatus == UNetConnectStatus.Connected ||
                   lastConnectStatus == UNetConnectStatus.Connecting ||
                   lastConnectStatus == UNetConnectStatus.VerifyConnecting || 
                   lastConnectStatus == UNetConnectStatus.Reconnecting;
        }
        
        private void HandleConnectStatusChange(string connectId, IUNetIncomingMessage message)
        {
            Debug.LogWarning(" HandleConnectStatusChange : " + message.ConnectStatus);
            
            UNetConnectStatus status = message.ConnectStatus;
            
            Debug.LogWarning($"LastConnectStatus : {lastConnectStatus}, ConnectStatus : {status}");
            
            if (status == lastConnectStatus)
            {
                return;
            }

            if (lastConnectStatus == UNetConnectStatus.Reconnecting && status == UNetConnectStatus.Connected)
            {
                //可以关闭重连的UI
                Debug.Log("重连完成了，可以关闭网络UI了...");
                ReconnectSuccessEvent?.Invoke();
            }
            else if (lastConnectStatus != UNetConnectStatus.Connected && status == UNetConnectStatus.Connected)
            {
                Debug.Log("ConnectedEvent?.Invoke();");
                
                ConnectedEvent?.Invoke();
            }
            else if (LastConnectStatusIsTryOrConnect() && status == UNetConnectStatus.Disconnected)
            {
                Debug.Log("DisconnectEvent?.Invoke();");
                
                DisconnectEvent?.Invoke();
            }
            else if (lastConnectStatus != UNetConnectStatus.Reconnecting && status == UNetConnectStatus.Reconnecting)
            {
                //可以打开重连的UI
                Debug.Log("开始重连了...");
                ReconnectingEvent?.Invoke();
            }
                
            lastConnectStatus = status;
        }
        

        /// <summary>
        /// 处理接收到的服务器消息
        /// </summary>
        /// <param name="group"></param>
        /// <param name="cmd"></param>
        /// <param name="data">PB 消息</param>
        private void HandleIncomingMessageData(string connectId, byte group, byte cmd, byte[] data)
        {
            //data根据协议应该使用 PB 反序列化
            Debug.LogWarning($"Application data :  { Encoding.UTF8.GetString(data)}");

            StopSendTimeoutTask(connectId, group, cmd);
        }

        /// <summary>
        /// 根据ErrorCode进行对应处理：SocketError 为 -1 ~ 11004，UNet自定义错误码开始于20000
        /// ！！！特别注意 ！！！
        /// 如果 ErrorCode 是 UNetErrorCode.PeerDisconnect，代表当前连接已经被彻底断掉（重连也失败了），游戏应该关闭当前连接，重新创建新的连接； 
        /// </summary>
        /// <param name="message"></param>
        private void HandleIncomingMessageError(string connectId, IUNetIncomingMessage message)
        {
            switch (message.ErrorCode)
            {
                case UNetErrorCode.ConnectFailed:
                    //close and connect again
                    break;
                
                case UNetErrorCode.PeerDisconnect:
                    //可以关闭连接netClient.Close(connectId);或者尝试手动重连（不能关闭连接），根据项目需求确定；
                    //netClient.Reconnect(connectId);
                    netClient.Close(connectId);
                    break;
                
                case UNetErrorCode.ServerKickNtfClient:
                    Debug.Log("被服务器踢下线，reason: " + message.ErrorMsg);
                    netClient.Close(connectId);
                    break;
                    
                case UNetErrorCode.ServerRefuseReconnect:
                case UNetErrorCode.DNSParseDomainNameError:
                case UNetErrorCode.OtherDeviceLogin:
                case UNetErrorCode.DataParseError:
                case UNetErrorCode.ExceptionError:
                    //should close connect
                    netClient.Close(connectId);
                    break;
            }
        }
        
        public string GetConnectIP(string connectId)
        {
            return netClient.GetConnectIP(connectId);
        }

        /// <summary>
        /// 使用configuration创建连接
        /// </summary>
        public void Connect()
        {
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
        }

        /// <summary>
        /// 目标连接，发送数据
        /// </summary>
        public void Send()
        {
            int randomIndex = Random.Range(0, prepareSendData.Count);
            byte[] data = Encoding.UTF8.GetBytes(prepareSendData[randomIndex]);

            /**
             * 直接发送数据（内部也是封装为IUNetOutgoingMessage）
             */
            netClient.Send(connectId,1,1,data);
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
        public void Close()
        {
            netClient.Close(connectId);
        }

        #region timeout task 协议请求超时逻辑
        private void StartSendTimeoutTask(string connectId, byte group, byte cmd, float timeout = 30)
        {
            TimeoutTask sendTask = new TimeoutTask
            {
                ConnectId = connectId,
                Group = group,
                Cmd = cmd,
                Timestamp = Time.realtimeSinceStartup,
                Time = timeout,
            };
            
            pendingTimeoutTasks.Add(sendTask);
        }

        private void StopSendTimeoutTask(string connectId, byte group, byte cmd)
        {
            int count = pendingTimeoutTasks.Count;
            for (int index = 0; index < count; index++)
            {
                var task = pendingTimeoutTasks[index];
                if (task.ConnectId == connectId && task.Group == group && task.Cmd == cmd)
                {
                    pendingTimeoutTasks.RemoveAt(index);
                    break;
                }
            }
        }

        private void TimeoutTaskUpdate()
        {
            int count = pendingTimeoutTasks.Count;
            if (count <= 0)
            {
                return;
            }
            
            var curTime = Time.realtimeSinceStartup;
            for (int index = 0; index < count; index++)
            {
                var task = pendingTimeoutTasks[index];
                if (curTime - task.Timestamp <= task.Time)
                {
                    continue;
                }
                
                alreadyTimeoutTaskCaches.Add(index);
            }
            
            foreach (var taskIndex in alreadyTimeoutTaskCaches)
            {
                pendingTimeoutTasks.RemoveAt(taskIndex);
                
                var task = pendingTimeoutTasks[taskIndex];
                SendDataTimeoutEvent?.Invoke(task.ConnectId, task.Group, task.Cmd);
            }
            alreadyTimeoutTaskCaches.Clear();
        }

        #endregion
    }
}