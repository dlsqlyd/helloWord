using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using SP.Base;
// using Qd.Proto;
// using Google.Protobuf;
using DHFramework.Json;
#if BEEWORD_DH_ONLINE
using DH.UNet;
#endif
#if BEEWORD_DH_ONLINE
using static DH.Usdk;
#endif
#if BEEWORD_DH_ONLINE
using DH.Log;
#endif

namespace SP.Framework
{
    public class GameNetworkManager : IManager, IDestroyable, IUpdateable, ICleanable
    {
#if false // Qd.Proto 已删除，协议相关逻辑整体注解
        private class SendMsg
        {
            public ReqGameMsg reqType;
            public IMessage data;

            public SendMsg(ReqGameMsg reqType, IMessage data)
            {
                this.reqType = reqType;
                this.data = data;
            }
        }
#endif

        private const string connectId = "Game";

        public bool IsConnect { get; private set; }
        public bool Waitting { get; private set; }

#if BEEWORD_DH_ONLINE
        private NetworkManager networkMgr;
#endif
        private List<int> waitRspList = new List<int>();
        private Action onConnect;
        private Action onConnectFailed;
        private Action onDisconnect;
        private Action onServerKick;
        private Action onOtherDeviceLogin;
        private Action<long> onServerTimeUpdate;
        private long serverTime;

        public GameNetworkManager()
        {
#if BEEWORD_DH_ONLINE
            networkMgr = NetworkManager.Instance;
#endif

            // typeOfRspMsgType = typeof(RspGameMsg);
            // typeOfReqMsgType = typeof(ReqGameMsg);

#if BEEWORD_DH_ONLINE
            networkMgr.RegisterHandleReceiveMessageEvent(connectId, HandleReceiveMessage);
#endif
#if BEEWORD_DH_ONLINE
            networkMgr.RegisterConnectEvent(connectId, HandleConnectEvent);
#endif
#if BEEWORD_DH_ONLINE
            networkMgr.RegisterDisconnectEvent(connectId, HandleDisconnectEvent);
#endif
#if BEEWORD_DH_ONLINE
            networkMgr.RegisterHandleReceiveErrorMessageEvent(connectId, HandleReceiveErrorMessage);
#endif
        }

        public void SetOnConnect(Action onConnect)
        {
            this.onConnect = onConnect;
        }

        public void SetOnConnectFail(Action onConnectFail)
        {
            this.onConnectFailed = onConnectFail;
        }

        public void SetOnDisconnect(Action onDisconnect)
        {
            this.onDisconnect = onDisconnect;
        }

        public void SetOnServerKick(Action onServerKick)
        {
            this.onServerKick = onServerKick;
        }

        public void SetOnOtherDeviceLogin(Action onOtherDeviceLogin)
        {
            this.onOtherDeviceLogin = onOtherDeviceLogin;
        }

        public void SetOnServerTimeUpdate(Action<long> onServerTimeUpdate)
        {
            this.onServerTimeUpdate = onServerTimeUpdate;
        }

        // private void HandleReceiveMessage(byte group, byte cmd, byte[] bytes) { ... } // Qd.Proto 已删除，注解

        private void HandleConnectEvent()
        {
            IsConnect = true;
            onConnect?.Invoke();
        }

        private void HandleDisconnectEvent()
        {
            RELog.LogWarning("Disconnect");
            IsConnect = false;
            onDisconnect?.Invoke();
        }

        private void HandleReceiveErrorMessage(int errorCode)
        {
#if BEEWORD_DH_ONLINE
            RELog.LogError($"[GameNetworkManager]HandleReceiveErrorMessage {errorCode}");
            switch (errorCode)
            {
                case UNetErrorCode.ConnectFailed:
                    onConnectFailed?.Invoke();
                    break;
                case UNetErrorCode.ServerKickNtfClient:
                    onServerKick?.Invoke();
                    Close();
                    break;
                case UNetErrorCode.OtherDeviceLogin:
                    onOtherDeviceLogin?.Invoke();
                    Close();
                    break;
                case UNetErrorCode.PeerDisconnect:
                case UNetErrorCode.ServerRefuseReconnect:
                case UNetErrorCode.DNSParseDomainNameError:
                case UNetErrorCode.DataParseError:
                case UNetErrorCode.ExceptionError:
                    if (!IsConnect)
                    {
                        onConnectFailed?.Invoke();
                    }

                    Close();
                    break;
            }
#endif
        }

        public void Connect()
        {
#if BEEWORD_DH_ONLINE
            string url = LoginCenterConfigDic.ReadValue<string>(DH.Usdk.Config.UgateAddr);
#if UNITY_WEBGL || WECHAT_MINI
            string host = url;
            int port = 0;
#else
        var ipAddress = url.Split(':');
        if (ipAddress.Length != 2)
        {
                RELog.LogError($"获取到 ugate address {url} 不可用");
                return;
        }
        string host = ipAddress[0];
        int port = int.Parse(ipAddress[1]);
#endif

            networkMgr.Connect(connectId, host, port);
#else
            onConnectFailed?.Invoke();
#endif
        }

        // Qd.Proto 已删除，协议发送/接收相关逻辑注解
        // public void Send(ReqGameMsg reqType, IMessage data,bool needQueueUp = true) { ... }
        // private bool IsSpecialReq(ReqGameMsg reqType) { ... }
        // public void ClearWaitMsgByReqType(ReqGameMsg reqType) { ... }
        // private void Send(SendMsg msg) { ... }
        // private string FormatRequestLog(SendMsg msg) { ... }

        public void Close()
        {
#if BEEWORD_DH_ONLINE
            if (!networkMgr)
            {
                return;
            }

            networkMgr.Close(connectId);
            IsConnect = false;
#endif
        }

        public void GoLoginUI()
        {
            Close();
            onDisconnect?.Invoke();
        }

        public void Clear()
        {
            onConnect = null;
            onDisconnect = null;
            onServerKick = null;
            onOtherDeviceLogin = null;
            onServerTimeUpdate = null;

            waitRspList.Clear();
            // sendReqList.Clear();

            ManagerCenter.UiMgr.netWaittingUI.Close();
        }

        public async UniTask Destroy()
        {
#if BEEWORD_DH_ONLINE
            if (!networkMgr)
            {
                return;
            }

            Close();

            networkMgr.UnregisterHandleReceiveMessageEvent(connectId, HandleReceiveMessage);
            networkMgr.UnregisterConnectEvent(connectId, HandleConnectEvent);
            networkMgr.UnregisterDisconnectEvent(connectId, HandleDisconnectEvent);
            networkMgr.UnregisterHandleReceiveErrorMessageEvent(connectId, HandleReceiveErrorMessage);
#endif
        }

        public async UniTask Update()
        {
#if BEEWORD_DH_ONLINE
            long time = networkMgr.GetServerTimestamp(connectId);
            if (time != serverTime)
            {
                serverTime = time;
                onServerTimeUpdate?.Invoke(serverTime);
            }
#endif
        }
    }
}