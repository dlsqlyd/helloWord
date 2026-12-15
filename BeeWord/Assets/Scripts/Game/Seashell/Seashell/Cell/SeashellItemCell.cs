using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SeashellItemCell : BaseCell
{ 
    public TextMeshProUGUI e_textName;
    public Image e_imgBg;
    public Image e_imgIcon;
    public TextMeshProUGUI e_textDesc;
    public TextMeshProUGUI e_textDesc1;
    public TextMeshProUGUI e_textLock;
    public GameObject e_lockObj;
    public UIClickEvent e_btnLock;
    public Image e_imgMask;
    public UIClickEvent e_btnIcon;
    private int itemId;
    public void SetData(ItemCfg item,bool isLock)
    {
        itemId = item.Id;
        string name = ConfigCenter.ItemLanguageCfgColl.GetDataById(item.Id).Name;
        ColorUtility.TryParseHtmlString(GameUtils.GetQltColor(item.Qlt), out Color color);
        e_textName.color = color;
        e_textName.text = name;
        GameUtils.SetIconQuality(baseUI,e_imgBg,item.Qlt); 
        baseUI.SetImageSprite(e_imgIcon, GameConst.IconItemPath,item.Icon); 
        string inCome = ConfigCenter.GetGlobalString("ConfShell3");
        ShellCfg shellCfg = ConfigCenter.ShellCfgColl.GetDataById(item.Id);
        int inComePer = (int)((shellCfg.Reward * 1f)/1000f* 100f) ;
        int id = shellCfg.Arrribute[0].Id/10 * 10;
        var attrName = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName; 
        e_textDesc.text = ConfigCenter.GetGlobalString("ConfShell9", inCome,"+"+inComePer.ToString()+"%");
        e_textDesc1.text = ConfigCenter.GetGlobalString("ConfShell9",attrName,"+"+shellCfg.Arrribute[0].Count.ToString()); 
        if(e_lockObj != null)
        {
            e_textLock.text = ConfigCenter.GetGlobalString("ConfShell6");
            e_lockObj.SetActive(isLock);
            e_btnLock.AddClickListener(OnBtnLock);
        } 
        if(e_imgMask != null)
            e_imgMask.gameObject.SetActive(isLock);
        if(e_btnIcon != null)
            e_btnIcon.AddClickListener(OnBtnIcon);
    }

    private void OnBtnLock()
    {
        int num = DataCenter.SeashellData.IsHaveSeashell(itemId)? 1 : 0;
        CommonPopUIController.Instance.OpenIconTips(transform.position,itemId,num);
    }

    private void OnBtnIcon()
    {
        int numData = DataCenter.SeashellData.IsHaveSeashell(itemId)? 1 : 0;
        CommonPopUIController.Instance.OpenIconTips(transform.position,itemId,num:numData);
    }
}
