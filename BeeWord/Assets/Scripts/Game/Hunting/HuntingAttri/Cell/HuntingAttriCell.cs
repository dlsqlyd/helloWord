using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HuntingAttriCell : BaseCell
{
    public TextMeshProUGUI lvTxt;
    public TextMeshProUGUI AttrNameTxt;
    public TextMeshProUGUI AttrValTxt;
    public TextMeshProUGUI huntNameTxt;
    public TextMeshProUGUI huntValTxt;
    private HuntStatueCfg cfg;
    private bool isRefrsh;
    public void SetData(HuntStatueCfg cfg,int index)
    {
        this.cfg = cfg;
        int lv = cfg.StatueAttachmentLv[index];
        lvTxt.text = ConfigCenter.GetGlobalString("ConfHuntText37", lv);
        int effect = HuntingController.Instance.GetStatueEffect(cfg.StatueAttachmentLv, cfg.StatueAddEffect, lv);
        switch (cfg.StatueAddEffectId)
        {
            case 1:
                huntNameTxt.text = ConfigCenter.GetGlobalString("ConfHuntText50", effect / 10f);
                break;
            case 2:
                huntNameTxt.text = ConfigCenter.GetGlobalString("ConfHuntText51", effect / 10f);
                break;
            case 3:
                huntNameTxt.text = ConfigCenter.GetGlobalString("ConfHuntText52", effect);
                break;
            case 4:
                huntNameTxt.text = ConfigCenter.GetGlobalString("ConfHuntText53", effect);
                break;
            case 5:
                int addNum = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.hunt_effectId_5_num).Value;
                huntNameTxt.text = ConfigCenter.GetGlobalString("ConfHuntText54", effect / 10f, addNum);
                break;
            case 6:
                huntNameTxt.text = ConfigCenter.GetGlobalString("ConfHuntText55", effect / 10f);
                break;
        }
        //附加属性
        int attriVal = HuntingController.Instance.GetStatueEffect(cfg.StatueAttachmentLv, cfg.StatueAddAttri, lv);
        AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(cfg.StatueAddAttriId);
        var lang = ConfigCenter.AttributesLanguageCfgColl.GetDataById(cfg.StatueAddAttriId);
        AttrNameTxt.text = lang.AttribName + "+" + (attributesCfg.AttribType == 1 ? GameUtils.Num2Str(attriVal) : $"{attriVal / 10f}%");
        isRefrsh = true;
        ReSize();
    }

    private void ReSize()
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(AttrNameTxt.rectTransform);
        LayoutRebuilder.ForceRebuildLayoutImmediate(huntNameTxt.rectTransform);
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)huntNameTxt.transform.parent);
    }

    private void LateUpdate()
    {
        if(isRefrsh)
        {
            isRefrsh = false;
            ReSize();
        }
    }
}
