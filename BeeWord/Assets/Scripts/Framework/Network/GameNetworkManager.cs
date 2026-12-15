using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using SP.Base;
using Qd.Proto;
using Google.Protobuf;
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

        private const string connectId = "Game";

        public bool IsConnect { get; private set; }
        public bool Waitting { get; private set; }

#if BEEWORD_DH_ONLINE
        private NetworkManager networkMgr;
#endif
        private Type typeOfRspMsgType;
        private Type typeOfReqMsgType;
        private List<int> waitRspList = new List<int>();
        private List<SendMsg> sendReqList = new List<SendMsg>();
#if UNITY_EDITOR
        private readonly JsonFormatter _messageLogFormatter = new JsonFormatter(JsonFormatter.Settings.Default.WithFormatDefaultValues(true));
#endif
        private Action onConnect;
        private Action onConnectFailed;
        private Action<RspGameMsg, IMessage> onReceiveMessage;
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

            typeOfRspMsgType = typeof(RspGameMsg);
            typeOfReqMsgType = typeof(ReqGameMsg);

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

        private static int GetRspMsgId(byte group, byte cmd)
        {
            return group * 100000 + cmd * 10 + 1;
        }

        public void SetOnConnect(Action onConnect)
        {
            this.onConnect = onConnect;
        }

        public void SetOnConnectFail(Action onConnectFail)
        {
            this.onConnectFailed = onConnectFail;
        }

        public void SetOnReceiveMessage(Action<RspGameMsg, IMessage> onReceiveMessage)
        {
            this.onReceiveMessage = onReceiveMessage;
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

        private void HandleReceiveMessage(byte group, byte cmd, byte[] bytes)
        {
            int rspId = GetRspMsgId(group, cmd);

            if (Enum.TryParse(rspId.ToString(), out RspGameMsg rspType) && Enum.IsDefined(typeOfRspMsgType, rspType))
            {
                var imessage = (IMessage)Activator.CreateInstance(MsgType.RspGameMsgDict[(int)rspType]);
                try
                {
                    imessage.MergeFrom(bytes);
#if UNITY_EDITOR
                    RELog.Log("ad957e", $"收到消息 : {rspType} Count = {sendReqList.Count}\n{_messageLogFormatter.Format(imessage)}");
#endif
                    onReceiveMessage?.Invoke(rspType, imessage);
                    // Action callback = null;
                    // callback.Invoke();
                }
                catch (Exception e)
                {
                    RELog.LogError($"===HandleReceiveMessage error==: group {group} cmd {cmd} exceptipn " + e);
#if BEEWORD_DH_ONLINE
                    ULogClient.ReportError( "protobuf parse error", string.Empty, e.ToString());
#endif
                    string content = Convert.ToBase64String(bytes);
#if BEEWORD_DH_ONLINE
                    ULogClient.ReportError( "protobuf parse error content", string.Empty, content);
#endif
                }
                int reqId = rspId - 1;
               
                if (!Enum.IsDefined(typeOfReqMsgType, reqId))
                {
                    // RELog.Log($"Receive Server Push Message : {group} cmd {cmd}");
                    return;
                }
                switch(rspType)
                {
                    case RspGameMsg.RspDungeonKillReward:
                    case RspGameMsg.RspMailSync:
                    // case RspGameMsg.RspForgingEq:
                    case RspGameMsg.RspSyncCampDigest:
                    // case RspGameMsg.RspRecoveryEquip:
                    case RspGameMsg.RspSkillSync:
                    // case RspGameMsg.RspEquipPowerSync:
                    // case RspGameMsg.RspWearEquip:
                        return;
                        // break;
                    default:
                        ManagerCenter.UiMgr.netWaittingUI.Close();
                        Waitting = false;
                        break;
                }
                //if (rspType != RspGameMsg.RspKillRewardMainLevel && rspType != RspGameMsg.RspDungeonKillReward 
                //    && rspType != RspGameMsg.RspMailSync && rspType != RspGameMsg.RspUpLvLeader && rspType != RspGameMsg.RspForgingEq
                //    && rspType != RspGameMsg.RspSyncCampDigest && rspType != RspGameMsg.RspRecoveryEquip && rspType != RspGameMsg.RspSkillSync 
                //    && rspType != RspGameMsg.RspUpLvLeader && rspType != RspGameMsg.RspMainLevelUseSkill && rspType != RspGameMsg.RspEquipPowerSync
                //    && rspType != RspGameMsg.RspStartBattleEvent)
                //{
                //    ManagerCenter.UiMgr.netWaittingUI.Close();
                //    Waitting = false;
                //}
                int removeIndex = -1;
                for (int i = 0; i < sendReqList.Count; i++)
                {
                    var sendMsg = sendReqList[i];
                    if ((int)sendMsg.reqType == reqId)
                    {
                        removeIndex = i;
                        break;
                    }
                }

                if (removeIndex > -1)
                {
                    sendReqList.RemoveAt(removeIndex);
                    if (sendReqList.Count > 0)
                    {
                        Send(sendReqList[0]);
                        RELog.Log("ad957e", $"发送等待消息 : {sendReqList[0].reqType} Count = {sendReqList.Count}");
                    }
                }

                // if (waitRspList.Remove(rspId) && waitRspList.Count == 0)
                // {
                //     ManagerCenter.UiMgr.netWaittingUI.Close();
                //     Waitting = false;
                // }
            }
            else
            {
                RELog.LogError($"ReceiveMessage error group: {group} cmd {cmd}");
            }
        }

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
        /// <summary>
        /// 发送网络协议。
        /// </summary> 
        public void Send(ReqGameMsg reqType, IMessage data,bool needQueueUp = true)
        {
#if BEEWORD_DH_ONLINE
            if (!IsConnect)
            {
                return;
            }
            // if (!IsSpecialReq(reqType))
            //     RELog.LogError($"---------Send msg {reqType}");
            var sendMsg = new SendMsg(reqType, data);
            int rspId = (int)reqType + 1;

            if (Enum.IsDefined(typeof(RspGameMsg), rspId) && needQueueUp)
            {
                if (!IsSpecialReq(reqType))
                {
                    sendReqList.Add(sendMsg);
                    if (sendReqList.Count == 1)
                    {
                        Send(sendMsg);
                    }
                    else
                    {
                        RELog.Log("ad957e", $"添加到等待发送列表 : {reqType} Count = {sendReqList.Count}");
                    }
                }
                else
                    Send(sendMsg);
            }
            else
            {
                Send(sendMsg);
            }
#endif
        }

        private bool IsSpecialReq(ReqGameMsg reqType)
        {
            switch(reqType)
            {
                case ReqGameMsg.ReqDungeonKillReward:
                case ReqGameMsg.ReqMailSync:
                // case ReqGameMsg.ReqForgingEq:
                case ReqGameMsg.ReqSyncCampDigest:
                // case ReqGameMsg.ReqRecoveryEquip:
                case ReqGameMsg.ReqSkillSync:
                // case ReqGameMsg.ReqEquipPowerSync:
                // case ReqGameMsg.ReqWearEquip:
                    return true;
            }
            return false;
            //if (reqType == ReqGameMsg.ReqKillRewardMainLevel || reqType == ReqGameMsg.ReqDungeonKillReward || reqType == ReqGameMsg.ReqMailSync || 
            //    reqType == ReqGameMsg.ReqUpLvLeader || reqType == ReqGameMsg.ReqForgingEq || reqType == ReqGameMsg.ReqSyncCampDigest 
            //    || reqType == ReqGameMsg.ReqRecoveryEquip || reqType == ReqGameMsg.ReqSkillSync || reqType == ReqGameMsg.ReqUpLvLeader
            //    || reqType == ReqGameMsg.ReqMainLevelUseSkill || reqType == ReqGameMsg.ReqEquipPowerSync || reqType == ReqGameMsg.ReqStartBattleEvent)
            //{
            //    return true;
            //}
            //return false;
        }

        //收到协议之后清空等待的消息
        public void ClearWaitMsgByReqType(ReqGameMsg reqType)
        {
            int count = sendReqList.Count;
            bool isRemove = false;
            for (int i = count - 1; i >= 0; i--)
            {
                if (sendReqList[i].reqType == reqType)
                {
                    sendReqList.RemoveAt(i);
                    isRemove = true;
                }
            }
            if(sendReqList.Count > 0 && isRemove)
                Send(sendReqList[0]);
        }

        private void Send(SendMsg msg)
        {
#if BEEWORD_DH_ONLINE
            if (!IsSpecialReq(msg.reqType))
            {
                ManagerCenter.UiMgr.netWaittingUI.Show();
                Waitting = true;
            }
            int id = (int)msg.reqType;
            byte group = (byte)(id / 100000);
            byte cmd = (byte)(id % 100000 / 10);
            networkMgr.NetClient.Send(connectId, group, cmd, msg.data.ToByteArray());
#if UNITY_EDITOR
            RELog.Log($"发送网络消息:{msg.reqType}\n{FormatRequestLog(msg)}");
#endif
#endif
        }

#if UNITY_EDITOR
        private string FormatRequestLog(SendMsg msg)
        {
            // 认证和支付请求包含登录凭证或完整设备标识
            switch (msg.reqType)
            {
                case ReqGameMsg.ReqAccountAuth:
                case ReqGameMsg.ReqQuicklyLoginRole:
                case ReqGameMsg.ReqPrePay:
                case ReqGameMsg.ReqRewardPay:
                case ReqGameMsg.ReqLoginRewardPay:
                case ReqGameMsg.ReqShenHePrePay:
                case ReqGameMsg.ReqShenHeRewardPay:
                    return "{\"payloadRedacted\":true}";
                default:
                    return _messageLogFormatter.Format(msg.data);
            }
        }
#endif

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
            onReceiveMessage = null;
            onDisconnect = null;
            onServerKick = null;
            onOtherDeviceLogin = null;
            onServerTimeUpdate = null;

            waitRspList.Clear();
            sendReqList.Clear();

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
