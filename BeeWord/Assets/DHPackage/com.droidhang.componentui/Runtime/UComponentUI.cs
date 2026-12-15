using Cysharp.Threading.Tasks;
using DHFramework;

namespace DH.ComponentUI
{
    public class UComponentUI : Singleton<UComponentUI>
    {
        public IComponentUIAdapter Adapter { get; set; }
        
        private AnnouncementViewModel announcementViewModel;
        private AgreementViewModel agreementViewModel;
        private bool init = false;

        public void Init(IComponentUIAdapter adapter)
        {
            if (init)
            {
                return;
            }
            
            Adapter = adapter;
            announcementViewModel = new AnnouncementViewModel();
            announcementViewModel.Init(adapter);
            
            agreementViewModel = new AgreementViewModel();
            agreementViewModel.Init();
        }

        public void RequestAnnouncement()
        {
            announcementViewModel?.RequestAnnouncement().Forget();
        }

        public bool HasUnreadAnnouncement()
        {
            return announcementViewModel?.HasUnreadAnnouncement() ?? false;
        }

        public void OpenAnnouncementDlg(bool openUIForLogin)
        {
            announcementViewModel?.Open(openUIForLogin).Forget();
        }

        public void OpenUserAgreementUI()
        {
            agreementViewModel?.OpenUserAgreementUI();
        }

        public void OpenPrivacyAgreementUI()
        {
            agreementViewModel?.OpenPrivacyAgreementUI();
        }

        protected override void Release()
        {
            if (!init)
            {
                return;
            }

            init = false;
            announcementViewModel?.Release();
            announcementViewModel = null;
           
            agreementViewModel?.Release();
            agreementViewModel = null;
        }
    }
}