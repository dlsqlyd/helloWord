using System;
using SP.Base;
using SP.Framework;
using UnityEngine.Scripting;

namespace Slot.Game
{
    // Slot.Data / Qd.Proto / Slot.Config 已删除，登录 SDK、网络协议、数据初始化等逻辑整体注解，
    // 只保留 BeeWord 启动流程用到的 OpenLoginUI（加载界面 -> 主界面）与基础成员。
    public class LoginController : BaseController<LoginController>
    {
        public const string LoginUIPath = "prefabs/ui/login/login_ui.prefab";

        public bool IsLogoutSDK { get; set; }
        public int CurrentAccountId { get; private set; }

        [Preserve]
        public LoginController() { }

        public override void InitController()
        {
            // #if BEEWORD_DH_ONLINE 登录 SDK 逻辑已注解
        }

        public override void InitEventListener()
        {
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.*, Handle*) 已注解
        }

        public override void RemoveEventListener()
        {
        }

        public void OpenLoginUI(Action<LoginLoadingUI> callback = null)
        {
            UnityEngine.Debug.Log("[BeeWord] LoginController.OpenLoginUI");
            ManagerCenter.UiMgr.OpenUI<LoginLoadingUI>("prefabs/ui/login/login_loading_ui.prefab", callback);
            ManagerCenter.SceneMgr.ChangeScene<MainScene>("main_scene.unity", (scene) =>
            {
                UnityEngine.Debug.Log("[BeeWord] main_scene loaded");
            });
            RETime.Instance.CreateSchedule(() =>
            {
                UnityEngine.Debug.Log("[BeeWord] open GamemainUI");
                ManagerCenter.UiMgr.OpenUI<GamemainUI>("prefabs/ui/gamemain/gamemain_ui.prefab", (GamemainUI ui) =>
                {
                    UnityEngine.Debug.Log("[BeeWord] GamemainUI opened");
                    StartupErrorReporter.Complete();
                });
            }, 2.5f);
        }

        public void Logout(bool logoutSdk, Action callback = null)
        {
            // Slot.Data / Qd.Proto / Slot.Config 已删除，注销逻辑注解
            callback?.Invoke();
        }

        public void LoginGame()
        {
            // Slot.Data / Qd.Proto / Slot.Config 已删除，登录流程注解
        }
    }
}
