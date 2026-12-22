#if false  // [disabled] Config/Proto/Data 已删除，登录界面整体注解
#if BEEWORD_DH_ONLINE
using DH.HotService;
#endif
#if BEEWORD_DH_ONLINE
using DH.Launch;
#endif
#if BEEWORD_DH_ONLINE
using DH.NativeCore;
#endif
using Slot.Data;
using SP.Framework;
using Qd.Proto;
using Google.Protobuf;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Slot.Game
{
    public class LoginUI : BaseUI
    {
        public override bool ExitGame => true;
        public override bool PlaySound => false;
        public LoginUIServersPart serverPart;
        public LoginUIGuestPart guestPart;
        public LoginUIReloginPart reloginPart;
        public TextMeshProUGUI version;
        public Transform year;
        public override void Init()
        {
#if BEEWORD_DH_ONLINE
            StartupEntry.Instance.DestroyStartupPage();
#endif
            serverPart.Init(this);
            guestPart.Init(this);
            reloginPart.Init(this);

            var pos = year.transform.localPosition;
            year.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
            // if (ManagerCenter.UiMgr.volume.profile.TryGet(out FilmGrain filmGrain))
            // {
            //     var defaultIntensity = filmGrain.intensity.value;
            //     // 进入游戏时应用一次本地噪点设置
            //     filmGrain.intensity.value = SettingController.Instance.NoiseStatus ? defaultIntensity : 0f;
            // }
        }

        public void OnLogoutClick()
        {
            LoginController.Instance.Logout(true, () =>
            {
                ManagerCenter.NetMgr.Close();

                guestPart.gameObject.SetActive(false);
                serverPart.gameObject.SetActive(false);
                reloginPart.gameObject.SetActive(true);
            });
        }

        public void OnGetServersAndRoles()
        {
            if (DataCenter.LoginData.LoginAccount)
            {
                guestPart.gameObject.SetActive(false);
                serverPart.gameObject.SetActive(true);
                reloginPart.gameObject.SetActive(false);

                serverPart.Refresh();
            }
        }

        public void OnLoginSdkFail()
        {
            guestPart.gameObject.SetActive(false);
            serverPart.gameObject.SetActive(false);
            reloginPart.gameObject.SetActive(true);
        }

        public override void Refresh()
        {
            ManagerCenter.SoundMgr.PlayLoginBgm();
#if UNITY_WEBGL || WECHAT_MINI
        year.gameObject.SetActive(true);
#else
        year.gameObject.SetActive(false);
#endif
#if BEEWORD_DH_ONLINE
            StartupEntry.Instance.SendULogEvent("2100210008", "acct_login_start");
#endif

            serverPart.gameObject.SetActive(false);
            reloginPart.Refresh();

            if (LoginController.Instance.IsLogoutSDK)
            {
                LoginController.Instance.IsLogoutSDK = false;

                guestPart.gameObject.SetActive(false);
                reloginPart.gameObject.SetActive(true);
            }
            else
            {
                reloginPart.gameObject.SetActive(false);

#if UNITY_EDITOR
                ShowDebugLogin();
#elif Mr_MiNi
                UseDirectLogin(LoginType.MiniProgram);
#elif BEEWORD_DH_ONLINE
                
                if (StartupEntry.Instance.StartupConfig.EnableRelease)
                {
                    UseDirectLogin(HotUpdateUtils.IsReviewCluster()
                        ? LoginType.Guest
                        : LoginType.Domestic);
                }
                else
                {
                    if (HotUpdateUtils.IsReviewCluster())
                    {
                        UseDirectLogin(LoginType.Guest);
                    }
                    else
                    {
                        if (DataCenter.GmData.SimulateEnvironment)
                        {
                            UseDirectLogin(LoginType.Domestic);
                        }
                        else
                        {
                            ShowDebugLogin();
                        }
                    }
                }
#else
                ShowDebugLogin();
#endif
            }


#if BEEWORD_DH_ONLINE
            version.text = $"version:{HotUpdateUtils.GetVersion()}";
#else
            version.text = $"version:{Application.version}";
#endif
        }

        private void ShowDebugLogin()
        {
            guestPart.gameObject.SetActive(true);
        }

#if BEEWORD_DH_ONLINE
        private void UseDirectLogin(LoginType loginType)
        {
            guestPart.gameObject.SetActive(false);
            LoginController.Instance.LoginSdk(loginType);
        }
#endif
    }
}

#endif  // [disabled]
