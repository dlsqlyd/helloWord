#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using SP.Framework;
using TMPro;
using UnityEngine;

public class ConfirmPopUI : BaseUI
{
    public TextMeshProUGUI e_descTxt;
    public UIClickEvent e_confirmBtn;
    private Action confirmCall;
    private Action cancelCall;
    public override void Init()
    {
        string desc = (string) this.uiParams[0];
        e_descTxt.text = desc;
        confirmCall = (Action) this.uiParams[1];
        cancelCall = (Action) this.uiParams[2];
        e_confirmBtn.AddClickListener(OnConfirmBtn);
    }

    public void OnConfirmBtn()
    {

    }

    public override void Refresh()
    {
        
    }
}

#endif  // [disabled]
