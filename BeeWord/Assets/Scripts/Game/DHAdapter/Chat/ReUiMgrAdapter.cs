using SP.Framework;
using UnityEngine;

namespace DH.UChat
{
    public static class ReUiMgrAdapter
    {
        public static Camera UICamera => ManagerCenter.UiMgr.uiCamera;
        
        public static void OpenUI(string uiPath, bool fullScreen = true)
        {
            if (fullScreen)
            {
                ManagerCenter.UiMgr.OpenUI<UChatDlgBaseFullScreen>(uiPath);
            }
            else
            {
                ManagerCenter.UiMgr.OpenUI<UChatDlgBase>(uiPath);
            }
            
        }
        
        public static void CloseUI(string uiPath)
        {
            ManagerCenter.UiMgr.CloseUI(uiPath);
        }

        public static void ShowToast(string content)
        {
            ManagerCenter.UiMgr.ShowToast(content);
        }
        
    }
}
