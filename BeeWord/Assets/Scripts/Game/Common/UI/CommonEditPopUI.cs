#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;

public class CommonEditPopUI : BaseUI
{ 
    public struct EditUIData
    {
        public string Title;
        public string EditTips;
        public Action<string> OkCall;
        public Action<string> CancelCall;
        public int LimitCount;
        public string LimitText;
        public string EmptyTipsText;
    }
    public UIClickEvent e_cancelBtn;
    public UIClickEvent e_okBtn;
    public TMP_InputField e_txtInput;
    public TextMeshProUGUI e_titleTxt;
    public UIClickEvent e_closeBtn;
    private EditUIData editPop;
    public override void Init()
    { 
        
    }

    public override void InitEventListener()
    {
        e_okBtn.AddClickListener(OnOKBtn);
        e_cancelBtn.AddClickListener(OnCancelBtn);
        e_closeBtn.AddClickListener(CloseUI);
    }
    private void OnCancelBtn()
    {
        editPop.CancelCall?.Invoke(e_txtInput.text);
        ManagerCenter.UiMgr.CloseUI(CommonPopUIController.Instance.EditUIPath);
    }
    private void OnOKBtn()
    {
        if(e_txtInput.text.Length > editPop.LimitCount)
        {
            
            ManagerCenter.UiMgr.ShowToast(editPop.LimitText);
            return;
        }
        //空文本提示
        if(string.IsNullOrEmpty(e_txtInput.text))
        {
            if(editPop.EmptyTipsText != null)
                ManagerCenter.UiMgr.ShowToast(editPop.EmptyTipsText);
            return;
        }
        editPop.OkCall?.Invoke(e_txtInput.text);
        ManagerCenter.UiMgr.CloseUI(CommonPopUIController.Instance.EditUIPath);
    }

    public override void Refresh()
    { 
        editPop = (EditUIData)this.uiParams[0];
        if(!string.IsNullOrEmpty(editPop.Title))
            e_titleTxt.text = editPop.Title;
        if(!string.IsNullOrEmpty(editPop.EditTips))
        {
           TextMeshProUGUI placeholderTxt = e_txtInput.placeholder.GetComponent<TextMeshProUGUI>();
           placeholderTxt.text = editPop.EditTips;
        }
        e_txtInput.text = "";
    }
}

#endif  // [disabled]
