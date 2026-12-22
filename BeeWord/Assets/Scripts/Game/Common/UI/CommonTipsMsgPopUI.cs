#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using Slot.Game;
using SP.Base;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommonTipsMsgPopUI : BaseUI
{
    public override bool FullScreen => false;

    public UIClickEvent e_okBtn;
    public TextMeshProUGUI e_contentTxt;
    public TextMeshProUGUI e_titleTxt;
    public UIClickEvent e_closeBtn;
    public Image contentBg,bg; 
    private TipsMSgData tipsData;
    public override void Init()
    { 
    }

    public override void InitEventListener()
    {
        e_closeBtn.AddClickListener(CloseUI);
        e_okBtn.AddClickListener(OnOKBtn); 
    }

    public override void RemoveEventListener()
    { 
    } 

    private void OnOKBtn()
    {
        tipsData.OkCall?.Invoke();
        ManagerCenter.UiMgr.CloseUI(CommonPopUIController.Instance.TipsMsgPath);
    }

    public override void Refresh()
    {
        tipsData = (TipsMSgData)uiParams[0];
        if(!string.IsNullOrEmpty(tipsData.Title))
            e_titleTxt.text = tipsData.Title;
        if(!string.IsNullOrEmpty(tipsData.Content))
            e_contentTxt.text = tipsData.Content + "\n\n"; 
        LayoutRebuilder.ForceRebuildLayoutImmediate(e_contentTxt.rectTransform);
        e_contentTxt.transform.parent.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }

    public struct TipsMSgData
    {
        public string Title;
        public string Content;
        public Action OkCall; 
    }
}

#endif  // [disabled]
