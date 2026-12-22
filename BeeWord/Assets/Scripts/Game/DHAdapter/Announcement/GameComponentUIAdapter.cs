#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using DH.ComponentUI;
#if BEEWORD_DH_ONLINE
using DH.UChat;
#endif
using DH.UIFramework;
using SP.Framework;

public class GameComponentUIAdapter : IComponentUIAdapter
{
    private string announcementKey = "Announcement/AnnouncementDlg";
    private string agreementKey = "Agreement/AgreementDlg";
    
    public void OpenAnnouncementDlg<KSource>(KSource source) where KSource : class
    {
        OpenDlg("Announcement/AnnouncementDlg", source);
    }

    public void CloseAnnouncementDlg()
    {
        CloseDlg(announcementKey);
    }

    public void DispatchAnnouncementRedPoint(bool hasUnread)
    {
        //RedDotMessageCenter.DispatchSourceChanged(RedDotSource.Announcement);
    }

    public void OpenAgreementDlg<KSource>(KSource source) where KSource : class
    {
        OpenDlg(agreementKey, source);
    }

    public void CloseAgreementDlg()
    {
        CloseDlg(agreementKey);
    }

    public void PlayClickSound()
    {
        
    }

    public void OnRequestAnnounceError()
    {
    }

    public string GetTipContent(string key, params object[] args)
    {
        if (UComponentI18NConfig.KeyMap.TryGetValue(key, out var i18NItem))
        {
            return Slot.Config.ConfigCenter.GetGlobalString(i18NItem.I18NKey, args);
        }
        
        return key;
    }

    public void Release()
    {
    }
    
    private void OpenDlg<KSource>(string uiPath, KSource source) where KSource : class
    {
        var callback = new Action<BaseUI>(dlg =>
        {
            var dlgView = dlg.GetComponent<BaseView>();

            if (dlgView != null)
            {
                dlgView.Create();
            }

            dlg.SetDataContext(source);
        });
        
#if BEEWORD_DH_ONLINE
        ManagerCenter.UiMgr.OpenUI<UChatDlgBase>(uiPath, callback);
#else
        ManagerCenter.UiMgr.OpenUI<UComponentDlgBase>(uiPath, callback);
#endif
    }

    private void CloseDlg(string uiPath)
    {
        var dlg = ManagerCenter.UiMgr.GetUI(uiPath);

        if (dlg)
        {
            var dlgView = dlg.GetComponent<BaseView>();

            if (dlgView != null)
            {
                dlgView.Release();
                dlgView.SetDataContext(null);
            }
            
            ManagerCenter.UiMgr.CloseUI(uiPath);
        }
    }
}

#endif  // [disabled]
