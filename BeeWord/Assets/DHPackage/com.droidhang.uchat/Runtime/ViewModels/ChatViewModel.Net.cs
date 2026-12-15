using System.Collections.Generic;
using DH.NativeCore;
using DH.NativeCore.Platform;
using DHFramework;
using DHFramework.Json;
using UChat;
using static DH.Usdk;
using Google.Protobuf;

namespace DH.UChat
{
    public partial class ChatViewModel
    {
        public LoginReq LoginInfo => loginInfo;
        public string PlayerName => playerName;
        
        private ChatLoginState loginState;
        private string chatAddress;
        private LoginReq loginInfo;
        private string playerName;
        private List<ChatNetListenerHandle> addListenerList = new List<ChatNetListenerHandle>();
        
        public void InitLoginPart()
        {
            loginState = ChatLoginState.None;
            CreateLoginInfo();
            ChatNetworkManager.Instance.Init(chatAddress);
            ChatNetworkManager.Instance.SetNetStateChangeCallback(OnChatNetStateChanged);
            ChatNetworkManager.Instance.SetOnConnect(OnConnected);
            ChatNetworkManager.Instance.SetOnDisconnect(OnDisConnected);
            ChatNetworkManager.Instance.SetOnSendFail(() => OnError(-2, "[UChat][Send]"));
            ChatNetworkManager.Instance.Connect();
            
            RegisterServerMessageEvent();
        }

        private void CreateLoginInfo()
        {
            var roleInfoStr = Usdk.RoleInfoJson;
            var initInfoStr = Usdk.UsdkInfoJson;
            var loginCenterConfigStr = Usdk.LoginCenterConfig;

            if (string.IsNullOrEmpty(roleInfoStr) || string.IsNullOrEmpty(initInfoStr) ||
                string.IsNullOrEmpty(loginCenterConfigStr)){
                DHLog.Error("[UChat] You should do following steps:\n" +
                            "1. init Usdk with API Usdk.Init\n" +
                            "2. request login center config wit API Usdk.GetLoginCenterFullConfig\n" +
                            "3. init role info with API Usdk.RoleEnterGame after login role success");
            }

            var roleInfo = DHUtility.Json.ToObject<RoleInfo>(roleInfoStr);
            var initInfo = DHUtility.Json.ToObject<UsdkConfig>(initInfoStr);

            playerName = roleInfo.userName;
            chatAddress = LoginCenterConfigDic.ReadValue<string>(Config.UchatAddr);

            loginInfo = new LoginReq
            {
                RoleID = long.Parse(roleInfo.userId),
                AccountID = long.Parse(roleInfo.accountId),
                Language = initInfo.language,
                DeviceID = DeviceUtility.GetShuMeiDroidHangID(),
                BundleID = CallFunction(Utility.GetUsdkId, ""),
                SessionByBI = roleInfo.sessionId,
                ServerId = long.Parse(roleInfo.sid),
                ClusterType = Usdk.RspFullCfg.cluster_type,
                MrClientInfo = chatAdapter.GetDeviceInfo(),
            };

            InitLanguage();
            
            // 获取是否是模拟器，Android 时会返回 "true" => 模拟器 / "false" => 非模拟器，但是不能辨识所有的模拟器，并且不会误判真机 。PlayerSettings.iOS 返回空的字符串
            var isEmulator = CallFunction("Utils_isEmulator", "");
            loginInfo.DeviceName = isEmulator == "true" ? "Emulator" : $"{DeviceUtility.GetDeviceName()} {DeviceUtility.GetDeviceModel()}";
        }

        private void RegisterServerMessageEvent()
        {
            addListenerList.Clear();
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.Login,
                (responseData, requestData) =>
                {
                    OnLoginResponse(responseData);
                }));
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.PushPrivateChat,
                (responseData, requestData) =>
                {
                    OnReceivePrivateChatMessage(responseData);
                }));
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.PushChannelChat,
                (responseData, requestData) =>
                {
                    OnReceiveChatMessage(responseData);
                }));
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.PushJoinChannel,
                (responseData, requestData) =>
                {
                    OnAddChatChannel(responseData);
                }));
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.PushLeaveChannel,
                (responseData, requestData) =>
                {
                    OnRemoveChatChannel(responseData);
                }));
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.PushShieldMessage,
                (responseData, requestData) =>
                {
                    DeleteContentByID(responseData);
                }));
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.PushShieldRole,
                (responseData, requestData) =>
                {
                    DeleteContentByRoleID(responseData);
                }));
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.PrivateDigest,
                (responseData, requestData) =>
                {
                    OnUpdateRoleInfo(responseData);
                }));
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.PushDigest,
                (responseData, requestData) =>
                {
                    OnPushRoleInfo(responseData);
                }));
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.PushChannelInfo,
                (responseData, requestData) =>
                {
                    OnPushChannelInfo(responseData);
                }));
        }

        private void UnRegisterServerMessageEvent()
        {
            foreach (var listenerHandle in addListenerList)
            {
                ChatNetworkManager.Instance.RemoveListener(listenerHandle);
            }
            addListenerList.Clear();
        }

        private void OnConnected()
        {
            DHLog.Debug("[UChat] OnConnected");
            Login();
        }

        private void OnDisConnected()
        {
            loginState = ChatLoginState.None;
            DHLog.Error("[UChat] OnDisConnected");
        }

        private void OnChatNetStateChanged(ChatNetworkState netState)
        {
            if (netState != ChatNetworkState.Connected)
            {
                loginState = ChatLoginState.LogError;
            }
        }

        public void Login()
        {
            var networkState = ChatNetworkManager.Instance.NetworkState;
            if (networkState != ChatNetworkState.Connected)
            {
                if (networkState == ChatNetworkState.Disconnect)
                {
                    ChatNetworkManager.Instance.ReBuildConnect();
                    loginState = ChatLoginState.None;
                }

                return;
            }

            if (loginState == ChatLoginState.LoggingIn || loginState == ChatLoginState.LoggedIn)
            {
                return;
            }

            loginState = ChatLoginState.LoggingIn;
            
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.Login, loginInfo);
        }

        private void OnLoginResponse(IMessage message)
        {
            if (message is LoginRsp reply)
            {
                if (reply.Error == null || reply.Error.ErrCode != 0)
                {
                    loginState = ChatLoginState.LogError;
                    if (reply.Error != null)
                    {
                        OnError(reply.Error.ErrCode, "[Chat][Login]");
                    }
                    return;
                }

                DHLog.Debug("[UChat] login success");
                loginState = ChatLoginState.LoggedIn;
                        
                ChatDataCacheManager.Instance.UpdateChatDigest(reply.Digest);
                // 登录聊天服务器成功
                RequestBlockPlayerList();
                RequestPrivateChatChannels();
            }
        }

        private void InitLanguage()
        {
            var initInfoStr = Usdk.UsdkInfoJson;

            if (string.IsNullOrEmpty(initInfoStr))
            {
                return;
            }
            
            var initInfo = DHUtility.Json.ToObject<UsdkConfig>(initInfoStr);

            if (initInfo.language == "cn")
            {
                loginInfo.Language = "zh-CN";
            }
            else if (initInfo.language == "tw")
            {
                loginInfo.Language = "zh-TW";
            }
            else
            {
                loginInfo.Language = initInfo.language;
            }
        }
    }
}