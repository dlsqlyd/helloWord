#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using Slot.Config;

public class CommonTipsPopUI : BaseUI
{
    public override bool FullScreen => false;

    public UIClickEvent e_cancelBtn;
    public UIClickEvent e_okBtn;
    public TextMeshProUGUI e_contentTxt;
    public TextMeshProUGUI e_tips1Txt;
    public TextMeshProUGUI e_titleTxt;
    public TextMeshProUGUI cancleTxt;
    public TextMeshProUGUI confireTxt;
    public UIClickEvent e_closeBtn;
    public CommonRes1Obj e_res1Obj;
    private TipsData tipsData;
    public override void Init()
    { 
    }

    public override void InitEventListener()
    {
        e_closeBtn.AddClickListener(OnCancelBtn);
        e_okBtn.AddClickListener(OnOKBtn);
        e_cancelBtn.AddClickListener(OnCancelBtn);
    }

    public override void RemoveEventListener()
    {
        
    }

    private void OnCancelBtn()
    {
        tipsData.CancelCall?.Invoke();
        ManagerCenter.UiMgr.CloseUI(CommonPopUIController.Instance.TipsUIPath);
    }
    private void OnOKBtn()
    {
        tipsData.OkCall?.Invoke();
        ManagerCenter.UiMgr.CloseUI(CommonPopUIController.Instance.TipsUIPath);
    }

    public override void Refresh()
    {
        e_res1Obj.gameObject.SetActive(false);
        tipsData = (TipsData)uiParams[0];
        if(!string.IsNullOrEmpty(tipsData.Title))
            e_titleTxt.text = tipsData.Title;
        if(!string.IsNullOrEmpty(tipsData.Content))
            e_contentTxt.text = tipsData.Content;
        if(tipsData.ItemId != 0)
        {
            e_res1Obj.gameObject.SetActive(true);
            e_res1Obj.SetId(tipsData.ItemId);
            e_res1Obj.LimitNum = tipsData.LimitNum;
            e_res1Obj.ShowLimit = tipsData.LimitNum != 0;
            e_res1Obj.RefreshData();
        }
        e_res1Obj.gameObject.SetActive(tipsData.ItemId != 0);
        cancleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCancel);
        confireTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
        e_cancelBtn.transform.parent.gameObject.SetActive(tipsData.ShowBtnState < 2);
        e_tips1Txt.gameObject.SetActive(!string.IsNullOrEmpty(tipsData.Tips1));
        if(!string.IsNullOrEmpty(tipsData.Tips1))
            e_tips1Txt.text = tipsData.Tips1;
    }

    public struct TipsData
    {
        public string Title;
        public string Content;
        public string Tips1;
        public Action OkCall;
        public Action CancelCall;
        //资源，如果没有就不传
        public int ItemId;
        public long LimitNum;
        public int ShowBtnState;
    }
}

#endif  // [disabled]
