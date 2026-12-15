using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Text;
using DH.UNet;
using DH.UNet.Utility;
using UnityEngine;

namespace DH.UNet.InternalService
{
    /// <summary>
    ///  Current version only support one connection
    /// </summary>
    internal class RpcService : MonoBehaviour
    {
        internal class ResponseMessage
        {
            /// <summary>
            /// 是否请求成功
            /// </summary>
            public bool isSuccess { get; set; }

            /// <summary>
            /// 请求失败后的错误消息；成功时，没有此消息
            /// </summary>
            public string errorMsg { get; set; }
            
            public string payload { get; set; }
        }

        
        private class RequestMessage
        {
            public byte group;
            public byte cmd;
            public byte[] data;
            public Action<ResponseMessage> callback;
        }

        public enum RpcState
        {
            None,
            Connecting,
            PrepareSend,
            WaitingRsp,
        }

        private const string ConnectId = nameof(RpcService);

        private RpcState rpcState;
        private RequestMessage currentMessage = new RequestMessage();
        private ResponseMessage replyMessage = new ResponseMessage();
        private UNetConfiguration configuration;
        private int remainRetryCount;
        private float requestTimeout = 6;
        private string ipAddress;
        private int port;


        #region Instance

        private static RpcService instance;
        public static RpcService Instance
        {
            get
            {
                if (!instance)
                {
                    var gameObj = new GameObject(nameof(RpcService));
                    instance = gameObj.AddComponent<RpcService>();
                }

                return instance;
            }
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            instance = null;
        }

        #endregion

        internal void SendRequest(string address, int port, byte group, byte cmd, string args, Action<ResponseMessage> response,
            int retryCount,float timeout)
        {
            // service is busy directly response error
            if (rpcState != RpcState.None)
            {
                replyMessage.isSuccess = false;
                replyMessage.errorMsg = "Current rpc service is busy";
                replyMessage.payload = string.Empty;
                response?.Invoke(replyMessage);
                return;
            }

            currentMessage.cmd = cmd;
            currentMessage.@group = group;
            currentMessage.data = Encoding.UTF8.GetBytes(args);
            currentMessage.callback = response;

            // set state to connecting 
            rpcState = RpcState.Connecting;
            
            // setup retry
            remainRetryCount = retryCount;
            requestTimeout = timeout;
            ipAddress = address;
            this.port = port;

            StartRpcService(address, port);
            
            // start timeout
            Invoke(nameof(OnRequestTimeout),requestTimeout);
        }

        private void StartRpcService(string address, int port)
        {
            // lazy initialize
            if (configuration == null)
            {
#if UNITY_WEBGL || WECHAT_MINI
                configuration = new UNetConfiguration
                {
                    ServiceType = UNetServiceType.WebsocketService,
                    ThreadName = "WebsocketService"
                };
#else
                configuration = new UNetConfiguration
                {
                    ServiceType = UNetServiceType.TCPService,
                    ThreadName = "TcpService"
                };
#endif
            }
            
            var netClient = UNetClient.Instance;
            netClient.Init();
            netClient.SetupService(configuration);
            netClient.Start();

            Connect(ConnectId, address, port);
        }

        private void Connect(string connectId, string ip, int port)
        {
            var netClient = UNetClient.Instance;
            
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
            
            // disable reconnect
            // if connection disconnected when sending data 
            // we will directly response error and close connection
            configuration.EnableSilenceReconnect = false;
            configuration.HeartBeatInterval = 20;
            configuration.MaxHeartBeatMissCount = 3;
            configuration.ConnectTimeout = requestTimeout - 2;
            if (configuration.ConnectTimeout <= 0)
            {
                configuration.ConnectTimeout = 2;
            }

            // check address is domain or ip address
            if (IPAddress.TryParse(ip, out IPAddress ipAddress))
            {
                netClient.Connect(configuration, ipAddress, port);
            }
            else
            {
                netClient.ConnectAsync(configuration, ip, port);
            }
        }

        private void Update()
        {
            // when connected , message send next frame
            if (rpcState == RpcState.PrepareSend)
            {
                // send data
                UNetClient.Instance.Send(ConnectId, currentMessage.group, currentMessage.cmd,
                    currentMessage.data);
                rpcState = RpcState.WaitingRsp;
            }
            
            var netClient = UNetClient.Instance;
            IUNetIncomingMessage incomingMessage = null;
            while ((incomingMessage = netClient.ReadMessage(ConnectId)) != null)
            {
                HandleIncomingMessage(incomingMessage);
                netClient.RecycleMessage(ConnectId, incomingMessage);
            }
        }

        private void HandleIncomingMessage(IUNetIncomingMessage message)
        {
            switch (message.MessageType)
            {
                case UNetIncomingMessageType.DebugMessage:
                case UNetIncomingMessageType.WarningMessage:
                    Debug($"Debug Info : {message.ErrorCode} : {message.ErrorMsg}");
                    break;

                case UNetIncomingMessageType.ErrorMessage:
                    HandleErrorMessage(message);
                    break;

                case UNetIncomingMessageType.Data:
                    HandleDataMessage(message);
                    break;

                case UNetIncomingMessageType.StatusChange:
                    HandleStatusMessage(message);
                    break;

                case UNetIncomingMessageType.HeartBeatMessage:
                    // don't care
                    break;

                default:
                    throw new NotImplementedException();
            }
        }

        private void HandleErrorMessage(IUNetIncomingMessage message)
        {
            UnityEngine.Debug.LogError($"Debug Info : {message.ErrorCode} : {message.ErrorMsg}");
            replyMessage.isSuccess = false;
            replyMessage.errorMsg = message.ErrorMsg;
            replyMessage.payload = string.Empty;
            currentMessage.callback?.Invoke(replyMessage);
            ResetState();
        }

        private void HandleDataMessage(IUNetIncomingMessage message)
        {
            if (currentMessage.cmd != message.CMD || currentMessage.@group != message.Group)
            {
                // ignore not matched data
                replyMessage.isSuccess = false;
                replyMessage.errorMsg = "Message type dis-matched";
            }
            else
            {
                replyMessage.isSuccess = true;
                replyMessage.errorMsg = string.Empty;
                replyMessage.payload = Encoding.UTF8.GetString(message.Data);
            }
            
            currentMessage.callback?.Invoke(replyMessage);
            ResetState();
        }

        private void HandleStatusMessage(IUNetIncomingMessage message)
        {
            UNetConnectStatus status = message.ConnectStatus;
            // connect success 
            // will send data in next frame
            if (status == UNetConnectStatus.Connected && rpcState == RpcState.Connecting)
            {
                rpcState = RpcState.PrepareSend;
            }
            // waiting server reply but the connection disconnected
            // reply error
            else if (status == UNetConnectStatus.Disconnected && rpcState == RpcState.WaitingRsp)
            {
                replyMessage.isSuccess = false;
                replyMessage.errorMsg = "Connection disconnected when waiting for reply;Maybe server not support the request";
                replyMessage.payload = string.Empty;
                currentMessage.callback?.Invoke(replyMessage);
                ResetState();
            }

        }
        
        private void ResetState()
        {
            CancelInvoke(nameof(OnRequestTimeout));
            currentMessage.callback = null;
            rpcState = RpcState.None;
            UNetClient.Instance.Close(ConnectId);
            UNetClient.Instance.Shutdown();
        }

        private void OnRequestTimeout()
        {
            replyMessage.isSuccess = false;
            replyMessage.errorMsg = "Waiting reply timeout";
            replyMessage.payload = string.Empty;
            remainRetryCount--;
            if (remainRetryCount < 0)
            {
                currentMessage?.callback.Invoke(replyMessage);
                ResetState();
            }
            else
            {
                CancelInvoke(nameof(OnRequestTimeout));
                // start timeout
                Invoke(nameof(OnRequestTimeout),requestTimeout);
                rpcState = RpcState.None;
                UNetClient.Instance.Close(ConnectId);
                // try reconnect
                Connect(ConnectId, ipAddress, port);
            }
        }
        
        [Conditional("DH_DEBUG")]
        private static void Debug(string message)
        {
            UnityEngine.Debug.Log(message);
        }
    }
}