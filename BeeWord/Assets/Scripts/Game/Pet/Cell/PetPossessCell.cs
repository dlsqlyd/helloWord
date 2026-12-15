using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PetPossessCell : BaseCell
{
    public GameObject leftStarBg;
    public GameObject rightStarBg;
    public GameObject leftLine;
    public GameObject rightLine;
    public GameObject leftStarIcon;
    public GameObject rightStarIcon;
    public TextMeshProUGUI leftDescTxt;
    public TextMeshProUGUI rightDescTxt;
    public GameObject leftLineSelect;
    public GameObject rightLineSelect;
    public void SetData(PetEntity petEntity,bool isLeft,int id,int lastId,bool isStart,bool isEnd,bool first)
    {
        leftStarBg.CheckSetActive(isLeft);
        leftLine.CheckSetActive(isLeft); 
        leftDescTxt.gameObject.CheckSetActive(isLeft);

        rightStarBg.CheckSetActive(!isLeft);
        rightLine.CheckSetActive(!isLeft);
        rightDescTxt.gameObject.CheckSetActive(!isLeft);
        //
        var transcendCfg = ConfigCenter.PartnerTranscendCfgColl.GetDataById(id);
        var lastTranscendCfg = ConfigCenter.PartnerTranscendCfgColl.GetDataById(lastId); 
        if(petEntity.BuffLv ==  transcendCfg.Lv)
        {
            RETime.Instance.CreateSchedule(()=>
            {
                leftStarIcon.CheckSetActive(isLeft); 
                rightStarIcon.CheckSetActive(!isLeft);
            },0.5f);
        }
        else
        {
            bool isLeftLine = petEntity.BuffLv >= transcendCfg.Lv && isLeft;
            bool isRightLine = petEntity.BuffLv >= transcendCfg.Lv && !isLeft; 
            leftStarIcon.CheckSetActive(isLeftLine); 
            rightStarIcon.CheckSetActive(isRightLine);
        }
        leftLine.CheckSetActive(!isStart);
        rightLine.CheckSetActive(!isStart);
        //
        bool isSecLeftLine = petEntity.BuffLv > transcendCfg.Lv && isLeft;
        bool isSecRightLine = petEntity.BuffLv > transcendCfg.Lv && !isLeft;
        leftLineSelect.CheckSetActive(isSecLeftLine);
        rightLineSelect.CheckSetActive(isSecRightLine);
        if(!first && (isSecLeftLine || isSecRightLine))
        { 
            Image leftImg = leftLineSelect.GetComponent<Image>();
            Image rightImg = rightLineSelect.GetComponent<Image>();
            Image linImg = isLeft ? leftImg : rightImg; 
            linImg.fillAmount = 0;
            if(petEntity.BuffLv-1 == transcendCfg.Lv)
            { 
                linImg.DOKill(true);
                linImg.DOFillAmount(1f,0.5f);
            }
            else
            {
                linImg.fillAmount = 1;
            }
        }
        //
        switch(transcendCfg.AttributeType)
        {
            case 1:
                string attrName = "";
                if(lastTranscendCfg == null)
                {
                    for(int i=0;i<transcendCfg.Attribute.Count;i++)
                    {
                        Slot.Config.Attribute attribute = transcendCfg.Attribute[i];
                        if(attribute.Count != 0)
                            attrName = ConfigCenter.AttributesLanguageCfgColl.GetDataById(transcendCfg.Attribute[0].Id).AttribName +$"+{attribute.Count/10f}%";
                    }
                }
                else
                {
                    int count = transcendCfg.Attribute[0].Count;
                    int lastCount = lastTranscendCfg.Attribute[0].Count;
                    if(count != lastCount)
                        attrName = ConfigCenter.AttributesLanguageCfgColl.GetDataById(transcendCfg.Attribute[0].Id).AttribName +$"+{(Math.Abs(lastCount - count))/10f}%";
                    //
                    count = transcendCfg.Attribute[1].Count;
                    lastCount = lastTranscendCfg.Attribute[1].Count;
                    if(count != lastCount)
                        attrName = ConfigCenter.AttributesLanguageCfgColl.GetDataById(transcendCfg.Attribute[1].Id).AttribName +$"+{(Math.Abs(lastCount - count))/10f}%";
                    //
                    count = transcendCfg.Attribute[2].Count;
                    lastCount = lastTranscendCfg.Attribute[2].Count;
                    if(count != lastCount)
                        attrName = ConfigCenter.AttributesLanguageCfgColl.GetDataById(transcendCfg.Attribute[2].Id).AttribName +$"+{(Math.Abs(lastCount - count))/10f}%";
                } 
                leftDescTxt.text = attrName;
                rightDescTxt.text = attrName;
            break;
            case 2:
                SkillCfg skillCfg = DataCenter.SkillData.GetSkillCfg(transcendCfg.SkillId[0],transcendCfg.SkillId[1]);
                if(skillCfg == null)
                {
                    RELog.LogError("SkillCfg Id is NUll:"+transcendCfg.SkillId);
                    break;
                }
                SkillLanguageCfg skillLanguage = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
                leftDescTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText46",skillLanguage.SkillName,transcendCfg.SkillId[1]);
                rightDescTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText46",skillLanguage.SkillName,transcendCfg.SkillId[1]);
            break;
            case 3:
                leftDescTxt.text =  ConfigCenter.GetGlobalString("ConfPartnerText40",transcendCfg.StarUp);
                rightDescTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText40",transcendCfg.StarUp);
            break;
            case 4:
                leftDescTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText41",transcendCfg.UnlockTalent);
                rightDescTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText41",transcendCfg.UnlockTalent);
            break;
        }
    }
}
