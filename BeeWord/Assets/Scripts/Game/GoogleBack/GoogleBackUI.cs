#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using System.Collections.Generic;
#if BEEWORD_DH_ONLINE
using DH.Log;
#endif
using Slot.Config;
using Slot.Game;
using SP.Framework;
using UnityEngine;

public class GoogleBackUI : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (ManagerCenter.UiMgr.messageBoxUI.canvas.enabled)
            {
                ManagerCenter.UiMgr.messageBoxUI.OnClickCancel();
                return;
            }
            Debug.Log("GoogleBackUI escape");
            //引导运行中
            bool bInguide = GuideController.Instance.InGuide;
            if (bInguide) return;

            var ui = ManagerCenter.UiMgr.GetTopUI();
            if (ui == null)
                return;
            if (ui.ExitGame)
            {
                var boxParam = new MessageBoxParam(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfQuit), MessageBoxType.OkCancel,
                    () => { UnityEngine.Application.Quit(); });
                ManagerCenter.UiMgr.ShowMessageBox(boxParam);
            }
            else
            {
                ui.CloseUI();
                ui.DoClickCloseEvent();
            }
        }
    }
}
#endif  // [disabled]
