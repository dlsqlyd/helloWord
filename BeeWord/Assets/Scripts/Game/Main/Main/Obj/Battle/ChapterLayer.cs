#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using System.Collections.Generic;
using BGame.Battle;
using DG.Tweening;
using Slot.Config;
using Slot.Game;
using SP.Base;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChapterLayer : UIObject
{
    public Image BGImage;
    public TextMeshProUGUI NameText;
    public override void Init()
    {
        BGImage.gameObject.SetActive(false);
    }

    public void OnMapChange(BattleMode battleMode,int chapterId)
    {
        if(BGImage == null || NameText == null)
            return;
        BGImage.color = Color.black;
        BGImage.gameObject.SetActive(true);
        string name = "";
        switch(battleMode)
        {
            case BattleMode.PVELineMain:
                ChapterCfg chapterCfg = ConfigCenter.ChapterCfgColl.GetDataById(chapterId); 
                // if(chapterCfg != null)
                //     name = ConfigCenter.GetGlobalString(chapterCfg.NameLevel);
                break;
        } 
        NameText.text = name;
        RETime.Instance.CreateSchedule(()=>
        { 
            if(BGImage == null)
                return;
            BGImage.gameObject.SetActive(false); 
        },BattleConst.CHANGE_CHAPTER_TIME + 0.5f); 
    }
}

#endif  // [disabled]
