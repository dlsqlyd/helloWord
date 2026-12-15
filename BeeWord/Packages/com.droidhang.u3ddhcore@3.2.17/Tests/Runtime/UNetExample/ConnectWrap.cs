using System;
using System.Collections.Generic;

namespace DH.UNet.Example
{
    public struct TimeoutTask
    {
        public string ConnectId { get; set; }
        public byte Group { get; set; }
        public byte Cmd { get; set; }
        public float Timestamp { get; set; }
        public float Time { get; set; }
    }
    
    /// <summary>
    /// 和ConnectWrap 对应的注册事件，ConnectId和ConnectWrap相同
    /// </summary>
    public class ConnectWrapEvent
    {
        public string ConnectId { get; private set; }
        public event Action ConnectedEvent;
        public event Action DisconnectEvent;
        public event Action ReconnectingEvent;
        public event Action ReconnectSuccessEvent;
        public event Action<byte, byte, byte[]> HandleReceiveMessageEvent;
        public event Action<string, byte, byte> SendDataTimeoutEvent;

        public event Action<int> ReceiveErrorMessageEvent;
        
        public ConnectWrapEvent(string connectId)
        {
            ConnectId = connectId;
        }
        
        public void RaiseConnectedEvent()
        {
            ConnectedEvent?.Invoke();
        }

        public void RaiseDisconnectEvent()
        {
            DisconnectEvent?.Invoke();
        }

        public void RaiseReconnectingEvent()
        {
            ReconnectingEvent?.Invoke();
        }

        public void RaiseReconnectSuccessEvent()
        {
            ReconnectSuccessEvent?.Invoke();
        }

        public void RaiseHandleReceiveMessageEvent(byte group, byte cmd, byte[] data)
        {
            HandleReceiveMessageEvent?.Invoke(group, cmd, data);
        }
        
        public void RaiseSendDataTimeoutEvent(string connectId, byte group, byte cmd)
        {
            SendDataTimeoutEvent?.Invoke(connectId, group, cmd);
        }

        public void RaiseReceiveErrorMessageEvent(int errorCode)
        {
            ReceiveErrorMessageEvent?.Invoke(errorCode);
        }
    }
    
    /// <summary>
    /// 根据 ConnectId 唯一确定一个连接，包含相关的状态；
    /// 每个连接都有自己的 LastConnectStatus 和 PendingTimeoutTasks 超时任务
    /// </summary>
    public class ConnectWrap
    {
        public string ConnectId { get; private set; }
        public UNetConnectStatus LastConnectStatus { get; set; }
        public long ServerTimestamp { get; set; }

        /// <summary>
        /// 用与协议请求的超时逻辑
        /// </summary>
        public List<TimeoutTask> PendingTimeoutTasks { get; private set; }

        public List<int> AlreadyTimeoutTaskCaches { get; private set; }

        public ConnectWrap(string connectId)
        {
            ConnectId = connectId;

            PendingTimeoutTasks = new List<TimeoutTask>();
            AlreadyTimeoutTaskCaches = new List<int>();
        }
    }
}