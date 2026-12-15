using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FunctionPreviewCell : BaseCell
{
    public Image iconImg;
    public Image rewardBtnImg;
    public UIClickEvent rewardBtn;
    public TextMeshProUGUI nameTxt;
    public TextMeshProUGUI descTxt;
    public TextMeshProUGUI doNameTxt;
    public TextMeshProUGUI doTxt;
    public GameObject maskGo;
    public GameObject getGo;
    public GameObject effectGo;
    public Animator rewardAnimator;
    private FunctionPreviewEntity entity;
    public void Init()
    {
        rewardBtn.AddClickListener(OnRewardBtn);
    }

    public void SetData(FunctionPreviewEntity entity)
    {
        this.entity = entity;
        FunctionOpenLanguageCfg languageCfg = ConfigCenter.FunctionOpenLanguageCfgColl.GetDataById(entity.Cfg.Id);
        nameTxt.text = languageCfg.Name;
        descTxt.text = languageCfg.Describe;
        //bool isGet = FunctionOpenController.Instance.IsUnlock(entity.Cfg.Id, false) && !entity.IsGetReward;
         
        baseUI.SetImageSprite(iconImg, GameConst.IconFuncPath, entity.Cfg.Icon);
        ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(entity.Cfg.PreviewReward[0].Id);
        baseUI.SetImageSprite(rewardBtnImg, GameConst.IconItemPath, itemCfg.Icon);
        if (entity.Cfg.Level != 0)
        {
            doNameTxt.text = ConfigCenter.GetGlobalString("ConfPreview_tips3");
            doTxt.text = ConfigCenter.GetGlobalString("ConfMain13", entity.Cfg.Level);
        }
        if (entity.Cfg.Stage != 0)
        {
            doNameTxt.text = ConfigCenter.GetGlobalString("ConfPreview_tips2");
            doTxt.text = GameUtils.GetChapter(entity.Cfg.Stage);
        }
        
        bool isGet = FunctionOpenController.Instance.IsUnlock(entity.Cfg.Id, false);
        doNameTxt.gameObject.CheckSetActive(!isGet);
        doTxt.gameObject.CheckSetActive(!isGet);
        maskGo.CheckSetActive(entity.IsGetReward);
        rewardBtn.gameObject.CheckSetActive(entity.IsGetReward);
        getGo.gameObject.CheckSetActive(entity.IsGetReward); 
        if (!entity.IsGetReward && isGet)
            rewardBtn.gameObject.CheckSetActive(isGet);
        bool showEffrct = !entity.IsGetReward && isGet;
        effectGo.CheckSetActive(showEffrct);
        rewardAnimator.enabled = showEffrct;
    }

    private void OnRewardBtn()
    {
        /*FunctionOpenController.Instance.SendReqFunctionReward(entity.Cfg.Id);*/
    }
}
