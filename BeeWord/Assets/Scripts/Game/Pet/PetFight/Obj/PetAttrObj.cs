using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PetAttrObj : UIObject
{ 
    public Image bg;
    public Image icon;
    public Image newImg;
    public TextMeshProUGUI lvTxt;
    public UIClickEvent iconBtn;
    public GameObject upGo;
    public GameObject newGo;
    public GameObject lockGo;
    private int id;
    private int lv;
    private int index = -1;
    private int petId;
    private bool isTips = true;
    public void SetData(int index, int id,int lv,int petId, BaseUI baseUI)
    {
        if(baseUI != null)
            this.baseUI = baseUI;
        this.id = id;
        this.lv = lv;
        this.index = index;
        this.petId = petId;
        newGo.SetActive(false);
        upGo.SetActive(false);
        lockGo.SetActive(false);
        if(id == 0)
        {
            SetEmptyData(baseUI);
            return;
        }
        isTips = true;
        iconBtn.AddClickListener(OnIconBtn);
        lvTxt.text = ConfigCenter.GetGlobalString("ConfMain13",lv);
        PartnerTalentCfg talentCfg = ConfigCenter.PartnerTalentCfgColl.GetDataById(id);
        baseUI.SetImageSprite(bg,GameConst.IconAttributePath,$"attribute_bg_{talentCfg.QualificationType}");
        AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(talentCfg.RandomAttributesId);
        baseUI.SetImageSprite(icon,GameConst.IconAttributePath,attributesCfg.Icon);
        icon.gameObject.SetActive(true);
        lvTxt.gameObject.SetActive(true);
    } 

    public void SetTips(bool val)
    {
        this.isTips = val;
    }

    private void OnIconBtn()
    {
        if(!isTips)
            return;
        if(id == 0)
        {
            if(index == -1)
            {
                PartnerCfg partnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(petId);
                if(partnerCfg.Qlt > 3)
                    ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText47"));
                else
                    ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText49"));
            }
            else
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText48"));
            }
            return;
        }
        PetController.Instance.OpenPetBuffAttrUI(id,lv,(RectTransform)this.transform);
    }

    private void SetEmptyData(BaseUI baseUI)
    {
        if(baseUI != null)
            this.baseUI = baseUI; 
        lvTxt.gameObject.SetActive(false);
        newGo.SetActive(false);
        upGo.SetActive(false);
        lockGo.SetActive(lv == 0);
        GameUtils.SetLanImage(baseUI,newImg,"common_img_new");
        baseUI.SetImageSprite(icon,GameConst.ImageCommonPath,$"battle_alpha");
        baseUI.SetImageSprite(bg,GameConst.IconAttributePath,$"attribute_bg_{0}");
        iconBtn.AddClickListener(OnIconBtn);
    }

    public void SetEmpty(BaseUI baseUI,int petId)
    {
        this.id = 0;
        this.lv = 0;
        this.index = -1;
        this.petId = petId;
        SetEmptyData(baseUI);
    }

    public void SetAttrChange(int val)
    {
        upGo.SetActive(val == 0);
        newGo.SetActive(val == 1); 
    }
}