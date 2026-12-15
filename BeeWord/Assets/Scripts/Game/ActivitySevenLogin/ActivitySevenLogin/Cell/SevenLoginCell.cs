using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SevenLoginCell : BaseCell
{
    public UIClickEvent getBtn;
    public TextMeshProUGUI getTxt;
    public TextMeshProUGUI haveGetTxt;
    public TextMeshProUGUI dayTxt;
    public Transform itemParent;
    public RewardCell rewardCell;
    public GameObject haveBgGo;
    public GameObject effectGo;
    private int day;
    public void Init()
    {
        // getTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask9);
        haveGetTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips12);
        getBtn.AddClickListener(OnGetBtn);
    }
    public void Refresh(int id)
    {
        day = id;
        dayTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips30, day);
        itemParent.SetShowChild(false);
        bool isGet = DataCenter.SevenLoginDataHub.IsGetReward(id);
        ActNoviceLoginCfg cfg = ConfigCenter.ActNoviceLoginCfgColl.GetDataById(id);
        for(int i=0;i<cfg.Reward.Count;i++)
        {
            var reward = cfg.Reward[i];
            RewardCell cell = null;
            if(i < itemParent.childCount)
                cell = itemParent.GetChild(i).GetComponent<RewardCell>(); 
            else
                cell = Instantiate(rewardCell, itemParent); 
            cell.SetParentUI(this.baseUI);
            cell.Refresh(reward,isSelected: isGet);
            cell.gameObject.SetActive(true);
        }
        getBtn.gameObject.SetActive(!isGet);
        haveBgGo.SetActive(isGet);
        bool canGet = DataCenter.SevenLoginDataHub.CanGetReward(id);
        effectGo.SetActive(canGet);
        GameUtils.SetGrey(getBtn.GetComponent<Image>(),!canGet);
        GameUtils.SetGreyText(getTxt, !canGet);
    }
    private void OnGetBtn()
    {
        bool isGet = DataCenter.SevenLoginDataHub.CanGetReward(day);
        if(!isGet)
        {
            ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfActivitySevenDayText1"));
            return;
        }
        bool isHave = DataCenter.SevenLoginDataHub.IsGetReward(day);
        if(isHave)
        {
            return;
        }
        ActivityController.Instance.SendActDrawLogin(day);
    }
}
