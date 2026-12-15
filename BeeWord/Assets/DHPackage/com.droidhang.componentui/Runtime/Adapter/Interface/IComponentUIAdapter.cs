namespace DH.ComponentUI
{
    public interface IComponentUIAdapter
    {
        public void OpenAnnouncementDlg<KSource>(KSource source) where KSource : class;
        public void CloseAnnouncementDlg();
        public void DispatchAnnouncementRedPoint(bool hasUnread);
        public void OpenAgreementDlg<KSource>(KSource source) where KSource : class;
        public void CloseAgreementDlg();
        public void PlayClickSound();
        public void OnRequestAnnounceError();
        public string GetTipContent(string key, params object[] args);
        public void Release();
    }
}
