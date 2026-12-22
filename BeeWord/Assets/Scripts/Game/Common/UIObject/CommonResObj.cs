#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SP.Base;

public class CommonResObj : UIObject
{ 
    /// <summary>
    /// 资源id
    /// </summary>
    public int Id;
    public TextMeshProUGUI e_itemNumTxt;
    public UIClickEvent e_itemAddBtn;
    public Image e_iconImg; 
    public UIClickEvent e_iconBtn;
    public GameObject GetEff;
    public override void Init()
    {
        e_itemAddBtn.AddClickListener(AddClickBtn);
        e_iconBtn.AddClickListener(OnIconBtn);
        ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(Id);
        try
        {
            baseUI.SetImageSprite(e_iconImg, GameConst.IconItemPath, itemCfg.Icon);
        }
        catch(Exception e) 
        {
            throw e;
        }
        RefreshData();
    }
    public override void InitEventListener()
    {
        DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, OnItemNumChanged);
        GameEvent.BattleContainer.AddListener<int>(BattleEventType.PickUpItem, OnPickUpBox);
    }

    public override void RemoveEventListener()
    {
        DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, OnItemNumChanged);
        GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.PickUpItem, OnPickUpBox);
    }


    public void OnPickUpBox(int rewardId)
    {
        GetEff.SetActive(false);
        if (Id == rewardId)
        {  
            GetEff.SetActive(true);
        }
    }

    private void AddClickBtn()
    {
        switch(this.Id)
        {
            case ItemConst.GoldId: 
                // GameEvent.MainUIContainer.TriggerEvent(MainUIType.ShopSetIndex,MainShopObj.ShopType.Grocery);
                GoMain();
                break;
            case ItemConst.DiamondId: 
                // GameEvent.MainUIContainer.TriggerEvent(MainUIType.ShopSetIndex,MainShopObj.ShopType.Gift); 
                GoMain();
                break;
        } 
    }

    private void GoMain()
    {
        string topUI = ManagerCenter.UiMgr.GetTopUI().UiPath;
        if(topUI != MainController.Instance.uiPath)
            ManagerCenter.UiMgr.CloseUI(topUI);
    }

    private void OnIconBtn()
    {  
        RectTransform iconRtf = (RectTransform)e_iconBtn.transform;
        CommonPopUIController.Instance.OpenIconTips(iconRtf.position,Id);
    }

    public override void Refresh()
    {
        RefreshData();
    }

    private void OnItemNumChanged(int itemId)
    {
        if (itemId != Id) return;
        RefreshData();
    }

    public void RefreshData(int id = 0)
    {
        e_itemNumTxt.text = GameUtils.Num2Str(DataCenter.BagData.GetItemNum(Id));
    }

    public void SetData(int id)
    {
        if (id != 0)
        {
            this.Id = id;
            ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(Id);
            try
            {
                baseUI.SetImageSprite(e_iconImg, GameConst.IconItemPath, itemCfg.Icon);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        e_itemNumTxt.text = GameUtils.Num2Str(DataCenter.BagData.GetItemNum(Id));
    }

    public void SetData(int id,string txt)
    {
        if (id != 0)
        {
            this.Id = id;
            ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(Id);
            try
            {
                baseUI.SetImageSprite(e_iconImg, GameConst.IconItemPath, itemCfg.Icon);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        e_itemNumTxt.text = txt;
    }
}

#endif  // [disabled]
