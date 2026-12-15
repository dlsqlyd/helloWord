using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HuntingGuildDescCell : BaseCell
{
    public TextMeshProUGUI titleTxt;
    public RectTransform rewardRtf;
    public HuntingAttrObj huntingAttrObj;
    public RectTransform attrContentRtf;
    public UIClickEvent enableBtn;
    public TextMeshProUGUI enableTxt;
    public GameObject enableGo;
    public TextMeshProUGUI haveEnableTxt;
    public GameObject redGo;
    public GameObject bg1Go;
    public GameObject bg2Go;
    private HuntBookCfg bookCfg;
    private int needNum;
    public void Init()
    {
        enableBtn.AddClickListener(OnEnableBtn);
    }

    public void SetData(HuntBookCfg bookCfg)
    {
        this.bookCfg = bookCfg;
        int index = 0;
        rewardRtf.SetShowChild(false);
        for (int i = 0; i < bookCfg.BookInclude.Count; i++)
        {
            int id = bookCfg.BookInclude[i];
            RewardCell rewardCell;
            if (i < rewardRtf.childCount)
                rewardCell = rewardRtf.GetChild(i).GetComponent<RewardCell>();
            else
                rewardCell = GameObject.Instantiate(rewardRtf.GetChild(0), rewardRtf,false).GetComponent<RewardCell>();
            rewardCell.gameObject.SetActive(true);
            rewardCell.SetParentUI(this.baseUI);
            rewardCell.Refresh((int)RewardType.Hunt, id);
            bool isGet = DataCenter.HuntingData.IsGetCollect(id);
            if (isGet)
                index++;
            rewardCell.lockMaskObj.SetActive(!isGet);
        }
        needNum = index;
        bool isActivate = DataCenter.HuntingData.IsActivatedBooks(bookCfg.Id);
        enableGo.SetActive(isActivate);
        enableBtn.gameObject.SetActive(!isActivate);
        GameUtils.SetGrey(enableBtn.GetComponent<Image>(), false);
        GameUtils.SetGreyText(enableTxt, false);
        redGo.SetActive(false);
        if (isActivate)
        {
            haveEnableTxt.text = ConfigCenter.GetGlobalString("ConfHuntText24");
        }
        else
        {
            if(needNum < bookCfg.BookInclude.Count)
            {
                enableTxt.text = ConfigCenter.GetGlobalString("ConfHuntText25");
                GameUtils.SetGrey(enableBtn.GetComponent<Image>(), true);
                GameUtils.SetGreyText(enableTxt, true);
            }
            else
            {
                enableTxt.text = ConfigCenter.GetGlobalString("ConfHuntText23");
                redGo.SetActive(true);
            }
        } 
        //属性值显示
        HuntingAttrObj attrObj;
        for (int i = 0; i < bookCfg.Attributes.Count; i++)
        {
            Slot.Config.Attribute attributes = bookCfg.Attributes[i];
            if (i < attrContentRtf.childCount)
                attrObj = attrContentRtf.GetChild(i).GetComponent<HuntingAttrObj>();
            else
                attrObj = GameObject.Instantiate(huntingAttrObj, attrContentRtf,false);
            attrObj.SetBaseUI(baseUI);
            attrObj.SetData(attributes);
        } 
    }

    private void OnEnableBtn()
    {
        bool isActivate = DataCenter.HuntingData.IsActivatedBooks(bookCfg.Id);
        if(isActivate)
        {
            ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfHuntText24"));
            return;
        }
        if(needNum < bookCfg.BookInclude.Count)
        {
            ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfHuntText26"));
            return;
        }
        HuntingController.Instance.SendReqHuntActiveBook(bookCfg.Id);
    }
}
