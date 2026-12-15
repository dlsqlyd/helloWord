using System.Collections;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PetListItemCell : BaseCell
{
    public Image e_qualityBgImg; //root/e_qualityBg_img
    public RectTransform e_spineNodeRtf; //root/mask/e_spineNode_rtf
    public GameObject e_maskGo; //root/e_mask_go
    public UIClickEvent e_petBtn; //root/e_pet_btn
    public TextMeshProUGUI e_petLvTxt; //root/e_petLv_txt
    public TextMeshProUGUI e_canUnlockTxt; //root/e_canUnlock_txt
    public TextMeshProUGUI e_petNameTxt; //root/e_petName_txt
    public GameObject e_redPointGo; //root/e_redPoint_go
    public GameObject e_fragSliderGo; //root/e_frag_slider_go
    public RESlider e_fragSlider; //root/e_frag_slider_go/e_frag_slider
    public TextMeshProUGUI e_fragNumTxt; //root/e_frag_slider_go/e_fragNum_txt
    public GameObject e_starGo; //root/e_star_go
    public Image e_fughtImg; //root/e_fught_img
    public GameObject e_possBgGo; //root/e_poss_bg_go
    public TextMeshProUGUI e_possessTxt; //root/e_poss_bg_go/e_possess_txt
    private PetEntity _petEntity; 
    private GameObject _heroSpine; 
    private string _spineModel;
    private Vector3 spineNodeRtfPos;
    public void Init()
    {
        e_petBtn.AddClickListener(OnPetBtn);
        spineNodeRtfPos = e_spineNodeRtf.localPosition;
    }

    public void Refresh(PetEntity petEntity)
    {
        RefreshTxt();
        _petEntity = petEntity;
        var isUnlock = _petEntity.StarLv > 0;
        GameUtils.SetPartnerQuality(baseUI, e_qualityBgImg, petEntity.PartnerCfg.Qlt);
        e_maskGo.SetActive(!isUnlock);
        e_canUnlockTxt.gameObject.SetActive(_petEntity.CanUnLock());
        // e_redPointGo.SetActive(isUnlock && _petEntity.CanUpStarLv()); 
        e_petLvTxt.text = isUnlock ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, _petEntity.Lv) : string.Empty;
        GameUtils.SetTmpTextQltColor(e_petNameTxt, petEntity.PartnerCfg.Qlt);

        e_fragSliderGo.gameObject.SetActive(!isUnlock);
        e_starGo.SetActive(isUnlock);
        e_possBgGo.SetActive(isUnlock && _petEntity.BuffLv > 0);
        if (isUnlock)
        {
            PetController.Instance.SetStar(e_starGo.transform, _petEntity.StarLv, baseUI);
        }
        else
        {
            var ownFragNum = _petEntity.GetAllNum();
            e_fragNumTxt.text = $"{ownFragNum}/{_petEntity.UnLockFragNum}";
            e_fragSlider.value = 1 - (float)ownFragNum / _petEntity.UnLockFragNum;
        }
        e_possessTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText17") + "+" + petEntity.BuffLv;
        e_fughtImg.gameObject.SetActive(petEntity.IsBattle);
        RefreshSpine();
        CheckRed();
    }

    public void CheckRed()
    {
        e_redPointGo.SetActive(false);
        if (_petEntity == null)
            return;
        bool isRed = _petEntity.CanUnLock() || DataCenter.PetData.IsUpLv(_petEntity);
        if (_petEntity.IsUpStarRed())
            isRed = true;
        bool isUPPossion = DataCenter.PetData.IsUPPossion(_petEntity);
        if (isUPPossion && _petEntity.IsUnlock() && _petEntity.IsBattle)
            isRed = true;
        //洗练
        bool isRefine = DataCenter.PetData.IsRefine(_petEntity);
        if (isRefine && _petEntity.IsUnlock() && _petEntity.IsBattle)
            isRed = true;
        e_redPointGo.SetActive(isRed);
    }

    private void RefreshTxt()
    {
        // e_canUnlockTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartner5);
    }

    private void RefreshSpine()
    {
        if (_petEntity.PartnerCfg.ModelCoordinate == null)
            e_spineNodeRtf.localPosition = spineNodeRtfPos;
        else
            e_spineNodeRtf.localPosition = new Vector2(_petEntity.PartnerCfg.ModelCoordinate[0], spineNodeRtfPos.y + _petEntity.PartnerCfg.ModelCoordinate[1]);
        string model = _petEntity.PartnerCfg.Model;
        if (string.Equals(model, _spineModel))
            return;
        string path = $"prefabs/model/ui_partner/{model}.prefab";
        baseUI.LoadAssetAsync<GameObject>(path, (obj) => 
        {
            if (_heroSpine != null)
            {
                GameObject.Destroy(_heroSpine);
                _heroSpine = null;
            }
            _spineModel = model;
            if (e_spineNodeRtf == null)
            {
                ManagerCenter.ResMgr.Release(obj);
                return;
            }
            _heroSpine = GameObject.Instantiate(obj, e_spineNodeRtf,false);
            if (_heroSpine.transform is RectTransform rectTransform)
            {
                rectTransform.anchoredPosition3D = Vector2.zero;
                rectTransform.localScale = Vector3.one;
            }
        });
    } 

    protected void OnPetBtn()
    {
        if (_petEntity.CanUnLock())
        {
            PetController.Instance.SendUpStarLvPet(_petEntity.CfgId, _petEntity.StarLv + 1);
            return;
        }
        if (!_petEntity.IsUnlock())
        {
            //long fragNum = _petEntity.GetAllNum() - _petEntity.UnLockFragNum;
            //fragNum = Math.Abs(fragNum);
            //ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText42",fragNum));
            RoleInfoController.Instance.OpenActPetDetailUI(_petEntity.CfgId);
            return;
        }
        PetController.Instance.OpenPetUpgradeUI(_petEntity);
    }
}
