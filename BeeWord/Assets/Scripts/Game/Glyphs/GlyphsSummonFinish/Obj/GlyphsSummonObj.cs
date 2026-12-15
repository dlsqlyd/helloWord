using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GlyphsSummonObj : UIObject
{
    public Image glyphsIcon;
    public TextMeshProUGUI glyphsName;
    public Image itemIcon;
    public TextMeshProUGUI itemNum;
    public Image newIcon;
    public GameObject orangeEffect;
    public GameObject glodenEffect;
    public void SetData(global::Qd.Proto.RewardShow rewardShow,BaseUI baseUI = null)
    {
        this.baseUI = baseUI;
        GlyphsCfg glyphsCfg = ConfigCenter.GlyphsCfgColl.GetDataById(rewardShow.Id);
        baseUI.SetImageSprite(glyphsIcon,GameConst.IconSkillGlyphPath,glyphsCfg.GlyphsIcon);
        GameUtils.SetTmpTextQltColor(glyphsName,glyphsCfg.Qlt);
        if(rewardShow.IsResolve)
        {
            ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(glyphsCfg.Spirit);
            baseUI.SetImageSprite(itemIcon,GameConst.IconItemPath,itemCfg.Icon);
            itemNum.text = $"x{rewardShow.Num * glyphsCfg.BreakNum}";
        }
        itemNum.gameObject.SetActive(rewardShow.IsResolve);
        itemIcon.gameObject.SetActive(rewardShow.IsResolve);
        orangeEffect.SetActive(false);
        glodenEffect.SetActive(false);
        GameUtils.SetLanImage(baseUI, newIcon,"common_img_new");
        orangeEffect.gameObject.SetActive(glyphsCfg.Qlt == 5);
        glodenEffect.gameObject.SetActive(glyphsCfg.Qlt == 6);
    }
}
