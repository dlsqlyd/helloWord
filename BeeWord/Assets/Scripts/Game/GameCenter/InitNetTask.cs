using System;
using DHFramework;
using SP.Framework;
using Slot.Data;
using Qd.Proto;
using Slot.Config;
using Google.Protobuf;

namespace Slot.Game
{
    public class InitNetTask : TaskBase
    {
        private Action<bool> onConnectEvent;

        public override void StartTask()
        {
            ManagerCenter.NetMgr.SetOnConnect(OnConnect);
            ManagerCenter.NetMgr.SetOnConnectFail(OnConnectFail);
            ManagerCenter.NetMgr.SetOnReceiveMessage(OnReceiveMessage);
            ManagerCenter.NetMgr.SetOnDisconnect(OnDisconnect);
            ManagerCenter.NetMgr.SetOnServerKick(OnServerKick);
            ManagerCenter.NetMgr.SetOnOtherDeviceLogin(OnOtherDeviceLogin);
            ManagerCenter.NetMgr.SetOnServerTimeUpdate(OnServerTimeUpdate);

            ManagerCenter.NetMgr.Connect();
        }

        public void SetConnectEvent(Action<bool> connectEvent)
        {
            this.onConnectEvent = connectEvent;
        }

        private void OnConnect()
        {
            OnConnectFinish(true);
        }

        private void OnConnectFail()
        {
            OnConnectFinish(false);
        }

        private void OnConnectFinish(bool success)
        {
            onConnectEvent?.Invoke(success);
            IsDone = true;
        }

        private void OnReceiveMessage(RspGameMsg messageType, IMessage message)
        {
            DataCenter.GameMsgContainer.TriggerEvent(messageType, message);
            GameEvent.GameMsgContainer.TriggerEvent(messageType, message);
        }

        private void OnDisconnect()
        {
            string content = "";
#if UNITY_WEBGL || WECHAT_MINI
            content = "网络连接已断开,请重新登录";
#else
            content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfNetworkTips1);
#endif
            var boxParam = new MessageBoxParam(content, MessageBoxType.OkOnly, ClearAndEnterRelogin);
            ManagerCenter.UiMgr.ShowMessageBox(boxParam);
        }

        private void OnServerKick()
        {
            string content = "";
#if UNITY_WEBGL || WECHAT_MINI
            content = "您已被强制下线";
#else
            content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfNetworkTips2);
#endif
            var boxParam = new MessageBoxParam(content, MessageBoxType.OkOnly, ClearAndEnterRelogin);
            ManagerCenter.UiMgr.ShowMessageBox(boxParam);
        }

        private void OnOtherDeviceLogin()
        {
            string content = "";
#if UNITY_WEBGL || WECHAT_MINI
            content = "您的账号已在其它设备登录";
#else
            content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfNetworkTips3);
#endif
            var boxParam = new MessageBoxParam(content, MessageBoxType.OkOnly, () =>
            {
                LoginController.Instance.Logout(true, () =>
                {
                    ClearAndEnterRelogin();
                });
            });
            ManagerCenter.UiMgr.ShowMessageBox(boxParam);
        }

        private void OnServerTimeUpdate(long serverTimestamp)
        {
            DataCenter.UpdateServerTime(serverTimestamp);
        }

        public static void ClearAndEnterRelogin()
        {
#if BEEWORD_DH_ONLINE
            DH.UChat.UChat.Instance.Dispose();
#endif

            GameCenter.ClearGame();

            DHLog.Debug($"[ClearAndEnterRelogin] begin load relogin_scene");

#if UNITY_WEBGL && Mr_MiNi && !UNITY_EDITOR
            DH.NativeCore.DHGameActivityUtil.ExitSuccess();
#else
            ManagerCenter.SceneMgr.ChangeScene<BaseScene>("relogin_scene.unity", (scene) =>
            {
                GameCenter.StartGame();
            });
#endif
        }
    }
}