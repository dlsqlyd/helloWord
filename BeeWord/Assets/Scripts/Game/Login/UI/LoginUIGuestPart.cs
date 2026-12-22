#if false  // [disabled] Config/Proto/Data 已删除，登录界面整体注解
#if BEEWORD_DH_ONLINE
using DH.NativeCore;
#endif
using UnityEngine;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class LoginUIGuestPart : MonoBehaviour
    {
        public UIClickEvent guestLoginBtn;
        public TextMeshProUGUI curAccount;
        public UIClickEvent switchBtn;
        public TMP_InputField input;

        private LoginUI loginUI;

        public void Init(LoginUI loginUI)
        {
            this.loginUI = loginUI;
            guestLoginBtn.AddClickListener(OnClickGuestBtn);
            switchBtn.AddClickListener(OnClickSwitch);
            Refresh();
        }

        private void OnClickGuestBtn()
        {
#if BEEWORD_DH_ONLINE
            LoginController.Instance.LoginSdk(LoginType.Guest);
#endif
        }

        private void OnClickSwitch()
        {
            DHUnityUtil.PlayerPrefs.SetString("ULogin_Auto_Login_Key", "");
            //save to local
            DHUnityUtil. PlayerPrefs.SetString("CurrentDevAccount_ID", input.text);
            //Editor模式下清除Shumei
            DHUnityUtil.PlayerPrefs.SetString("ShuMeiID", "");
            DHUnityUtil.PlayerPrefs.Save();
            Refresh();
        }

        public void Refresh()
        {
            curAccount.text = DHUnityUtil.PlayerPrefs.GetString("CurrentDevAccount_ID", "");
        }
    }
}
#endif  // [disabled]
