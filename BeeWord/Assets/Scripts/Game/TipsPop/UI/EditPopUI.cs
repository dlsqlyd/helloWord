#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EditPopUI : BaseUI
{
    public TMP_InputField e_confirm_input;
    public TextMeshProUGUI e_placeholderTxt;
    public UIClickEvent e_confirmBtn;
    private Action<string> confirmCall;
    private Action cancelCall;
    public override void Init()
    { 
        string desc = (string) this.uiParams[0];
        e_placeholderTxt.text = desc; 
        confirmCall = (Action<string>) this.uiParams[1];
        cancelCall = (Action) this.uiParams[2];
        e_confirmBtn.AddClickListener(OnConfirmBtn);
    }

    public void OnConfirmBtn()
    {
        confirmCall?.Invoke(e_confirm_input.text);
    }
    public override void Refresh()
    { 
    }
}

#endif  // [disabled]
