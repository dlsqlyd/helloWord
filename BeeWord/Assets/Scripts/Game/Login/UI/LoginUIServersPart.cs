#if false  // [disabled] Config/Proto/Data 已删除，登录界面整体注解
#if BEEWORD_DH_ONLINE
using DH.Launch;
#endif
using Slot.Data;
using UnityEngine;
using TMPro;
using SP.Framework;
using Slot.Config;
using UnityEngine.UI;
using DH.ComponentUI;
using SP.Base;


namespace Slot.Game
{
    public class LoginUIServersPart : MonoBehaviour
    {
        public UIClickEvent noticeBtn;
        public UIClickEvent startBtn;
        public UIClickEvent backBtn;
        public UIClickEvent serverBtn;
        public UIClickEvent cleanBtn;
        public TextMeshProUGUI noticeBtnText;
        public TextMeshProUGUI logoutBtnText;
        public TextMeshProUGUI startBtnText;
        public TextMeshProUGUI serverBtnText;
        public GameObject noticeGo;
        public LoginUISelectSeverObj selectSeverObj;

        private LoginUI loginUI;
        private bool lockTouch;
        private int readFlag = 0;

        private const int READ_FINISH_FLAG = 2; //

        public void Init(LoginUI loginUI)
        {
            this.loginUI = loginUI;
            lockTouch = false;
            noticeBtn.AddClickListener(OnClickNoticeBtn);
            startBtn.AddClickListener(OnClickStart);
            backBtn.AddClickListener(OnClickBack);
            serverBtn.AddClickListener(OnServerBtn);
            cleanBtn.AddClickListener(OnCleanCacheBtn);
        }

        private void OnCleanCacheBtn()
        {
             if (lockTouch)
                return;
#if UNITY_WEBGL || WECHAT_MINI
            GameCenter.MrAdapter.CleanAllFileCache();
#endif
        }

        public void Refresh()
        {
            lockTouch = false;
#if UNITY_WEBGL || WECHAT_MINI
            noticeBtnText.text = "公告";
            logoutBtnText.text = "登出";
            startBtnText.text = "开始游戏";
            serverBtnText.text = "服务器";
            backBtn.gameObject.SetActive(false);
            logoutBtnText.gameObject.SetActive(false);
            cleanBtn.gameObject.SetActive(true);
#else
            noticeBtnText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingBtn10);
            logoutBtnText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingBtn5);
            startBtnText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfStart);
            serverBtnText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfLoginServer);
            cleanBtn.gameObject.SetActive(false);
#endif


#if !WECHAT_MINI
            if (PayController.Instance.IsIOSExamine)
            {
                noticeBtn.transform.parent.gameObject.SetActive(false);
            }
            else
            {
                UComponentUI.Instance.OpenAnnouncementDlg(true);
            }
#else
            int downLoad = DHUnityUtil.PlayerPrefs.GetInt("IS_HAVE_DOWNLOAD", 0);
            if (downLoad > 0)
            {
                UComponentUI.Instance.OpenAnnouncementDlg(true);
            }
            else
                DHUnityUtil.PlayerPrefs.SetInt("IS_HAVE_DOWNLOAD", 1);
#endif
            if (PayController.Instance.IsIOSExamine)
            {
                backBtn.gameObject.SetActive(false);
                logoutBtnText.gameObject.SetActive(false);
            }

            readFlag = DataUtils.GetLocalPublicIntData("READ_PROTOCOL_PRIVACY", 0);
        }

        private void OnClickNoticeBtn()
        {
            if (lockTouch)
                return;
            UComponentUI.Instance.OpenAnnouncementDlg(false);
        }

        private void OnClickStart()
        {
            //if (readFlag < READ_FINISH_FLAG)
            //{
            //    GameUtils.ShowToast("�����Ķ��û�Э�����˽����");
            //    return;
            //}
            if (lockTouch)
                return;

#if BEEWORD_DH_ONLINE
            StartupEntry.Instance.SendULogEvent("2100210010", "click_start_button");

            var serverInfo = DataCenter.LoginData.GetCurrentServerItem();
#if !UNITY_WEBGL && !WECHAT_MINI
            StartupEntry.Instance.TaskEntry.CheckUpdateForLogin(serverInfo.sid,
                () =>
                {
                    StartupEntry.Instance.HotUpdateForSid(serverInfo.sid, GameCenter.ClearGame);
                },
                () =>
                {
                    LoginController.Instance.LoginGame();
                });
#else
            LoginController.Instance.LoginGame();
#endif
            lockTouch = true;
            RETime.Instance.CreateSchedule(() =>
            {
                lockTouch = false;
            }, 2.1f);
#endif
        }

        private void OnClickBack()
        {
             if (lockTouch)
                return;
            loginUI.OnLogoutClick();
        }

        private void OnServerBtn()
        {
             if (lockTouch)
                return;
            selectSeverObj.gameObject.SetActive(true);
            selectSeverObj.Refresh();
        }
    }
}
#endif  // [disabled]
