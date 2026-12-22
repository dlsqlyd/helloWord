#if false  // [disabled] Config/Proto/Data 已删除，登录界面整体注解
using UnityEngine;
using SP.Framework;
using Slot.Config;
using TMPro;

namespace Slot.Game
{
    public class LoginUIReloginPart : MonoBehaviour
    {
        public UIClickEvent reloginBtn;
        public TextMeshProUGUI text;

        private LoginUI loginUI;

        public void Init(LoginUI loginUI)
        {
            this.loginUI = loginUI;
            reloginBtn.AddClickListener(OnClickRelogin);
        }

        private void OnClickRelogin()
        {
            loginUI.Refresh();
        }

        public void Refresh()
        {
#if UNITY_WEBGL || WECHAT_MINI
            text.text = "开始游戏";//ConfigCenter.GetGlobalString(GlobalLanguageId.ConfStart);
#else
            text.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfStart);
#endif
        }
    }
}
#endif  // [disabled]
