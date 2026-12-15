using DH.UIFramework.Commands;
using DH.UIFramework.ViewModels;
using UnityEngine;

namespace DH.ComponentUI
{
    public class AgreementViewModel : ViewModelBase
    {
        public AgreementItemModel CurrentItem
        {
            get => currentItem;
            set => Set(ref currentItem, value);
        }
        
        public SimpleCommand CloseDlgCmd
        {
            get => closeDlgCmd;
            set => Set(ref closeDlgCmd, value);
        }

        private AgreementItemModel userAgreementItem;
        private AgreementItemModel privacyAgreementItem;
        private AgreementItemModel currentItem;
#if BEEWORD_DH_ONLINE
        private StartupLauncherConfig agreementConfig;
#endif
        private SimpleCommand closeDlgCmd;
        
        public void Init()
        {
#if BEEWORD_DH_ONLINE
            agreementConfig = Resources.Load<StartupLauncherConfig>("StartupLauncherConfig");
            userAgreementItem = new AgreementItemModel(agreementConfig.UserAgreement, "UserTitle");
            privacyAgreementItem = new AgreementItemModel(agreementConfig.PrivacyAgreement, "PrivacyTitle");
#endif
            
            CloseDlgCmd = new SimpleCommand(() =>
            {
                UComponentUI.Instance.Adapter.CloseAgreementDlg();
                UComponentUI.Instance.Adapter.PlayClickSound();
            });
        }

        public void Release()
        {
        }

        public void OpenUserAgreementUI()
        {
            OnSelectOneAgreementItem(userAgreementItem);
        }

        public void OpenPrivacyAgreementUI()
        {
            OnSelectOneAgreementItem(privacyAgreementItem);
        }

        private void OnSelectOneAgreementItem(AgreementItemModel item)
        {
            if (item == null) return;
            CurrentItem = item;
            CurrentItem.OnSelected();
            UComponentUI.Instance.Adapter.OpenAgreementDlg(this);
        }
    }
}