using System;
using TMPro;

namespace DH.Customer
{
    public interface ICustomerAdapter
    {
        public void Debug(string info);
        public void OpenDlg<TKSource>(UCustomerUIKey uiKey, TKSource source) where TKSource : class;
        public void OpenMessageDlg(Action<bool> resultCallback,string messageKey);
        public void ShowLoading(bool flag);
        public void CloseDlg(UCustomerUIKey uiKey);
        public void Toast(string message);
        public string GetTipContent(string key, params object[] param);
        public void PlayClickSound();
        public void OnRedPointRefresh(bool redPoint);
        public void OnChatNetworkError(long errorCode);
        public void LogError(string errorInfo);
        public void Release();

        public void UseFontAsset(TMP_Text text);
    }
}
