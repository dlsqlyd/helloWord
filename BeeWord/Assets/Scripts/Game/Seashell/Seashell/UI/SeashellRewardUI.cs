using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SeashellRewardUI : BaseUI
{
    public Image e_imgTitle;
    public SeashellItemCell seashellCell;
    public TextMeshProUGUI e_textContinue;
    public TextMeshProUGUI e_textAdd;
    public UIClickEvent e_btnClsoe;
    public override void Init()
    {
    }

    public override void Refresh()
    {
        e_btnClsoe.AddClickListener(CloseUI);
        GameUtils.SetLanImage(this, e_imgTitle, "obtained_img_title");
        int id = (int)this.uiParams[0];
        ItemCfg item = ConfigCenter.ItemCfgColl.GetDataById(id);
        seashellCell.SetParentUI(this);
        seashellCell.SetData(item, false);
        e_textContinue.text = ConfigCenter.GetGlobalString("ConfSkill16");
        e_textAdd.text = ConfigCenter.GetGlobalString("ConfShell8");
        //播放音效
        ManagerCenter.SoundMgr.PlayEffect(SoundEffectConst.UiGetreward);
    }
}
