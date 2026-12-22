#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using Google.Protobuf.WellKnownTypes;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommonRes1Obj : UIObject
{
    private bool isRegister;
    /// <summary>
    /// 资源id
    /// </summary>
    public int Id;
    public long LimitNum;
    public TextMeshProUGUI e_itemNumTxt;
    public Image e_iconImg;
    public Image e_iconBg;
    public bool ShowLimit = true;
    public UIClickEvent e_iconBtn;
    public bool isShowDefaultFontColor = false;
    public override void Init()
    {
        RefreshData();
    }

    public void SetData(int id, int limitNum, BaseUI baseUI = null)
    {
        if(baseUI != null)
            this.baseUI = baseUI;
        this.LimitNum = limitNum;
        SetId(id);
    }

    public override void InitEventListener()
    {
        e_iconBtn.AddClickListener(OnIconBtn);
        if (!isRegister)
        {
            DataEvent.ItemContainer.AddListener<int>((ItemEventType)(Id), RefreshData);
            isRegister = true;
        }
    }
    public override void RemoveEventListener()
    {
        if (isRegister)
        {
            DataEvent.ItemContainer.RemoveListener<int>((ItemEventType)(Id), RefreshData);
            isRegister = false;
        }
    }

    private void OnIconBtn()
    {
        RectTransform iconRtf = (RectTransform)e_iconBtn.transform;
        CommonPopUIController.Instance.OpenIconTips(iconRtf.position, Id);
    }

    public void SetId(int id)
    {
        if (Id == id)
        {
            RefreshData();
            return;
        }
        //移除旧的
        if (isRegister)
            DataEvent.ItemContainer.RemoveListener<int>((ItemEventType)(Id), RefreshData);
        Id = id;
        //注册新的
        DataEvent.ItemContainer.AddListener<int>((ItemEventType)(Id), RefreshData);
        isRegister = true;
        RefreshData();
    }

    /// <summary>
    /// 设置显示
    /// </summary>
    /// <param name="isShow"></param>
    public void SetShow(bool isShow)
    {
        gameObject.SetActive(isShow);
    }

    public override void Refresh()
    {
        RefreshData();
    }

    public void RefreshData(int id = 0)
    {
        if (e_iconImg == null)
            return;
        long num = DataCenter.BagData.GetItemNum(Id);
        ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(Id);
        baseUI.SetImageSprite(e_iconImg, GameConst.IconItemPath, itemCfg.Icon);
        if (isShowDefaultFontColor)
        {
            if (num >= LimitNum)
            {
                if (ShowLimit)
                    e_itemNumTxt.text =
                        $"{GameUtils.Num2Str(num)}/{GameUtils.Num2Str(LimitNum)}";
                else
                    e_itemNumTxt.text = GameUtils.Num2Str(num);
            }
            else
            {
                if (ShowLimit)
                    e_itemNumTxt.text =
                        $"{GameUtils.Num2Str(num)}/{GameUtils.Num2Str(LimitNum)}";
                else
                    e_itemNumTxt.text = GameUtils.Num2Str(num);
            }
        }
        else
        {
            if (num >= LimitNum)
            {
                if (ShowLimit)
                    e_itemNumTxt.text =
                        $"<color={GameConst.Green3Golor}>{GameUtils.Num2Str(num)}</color>/{GameUtils.Num2Str(LimitNum)}";
                else
                    e_itemNumTxt.text = $"<color={GameConst.Green3Golor}>{GameUtils.Num2Str(num)}</color>";
            }
            else
            {
                if (ShowLimit)
                    e_itemNumTxt.text =
                        $"<color={GameConst.Red1Color}>{GameUtils.Num2Str(num)}</color>/{GameUtils.Num2Str(LimitNum)}";
                else
                    e_itemNumTxt.text = $"<color={GameConst.Red1Color}>{GameUtils.Num2Str(num)}</color>";
            }
        }
    }

    public void ShowIconBg(bool val)
    {
        e_iconBg.gameObject.SetActive(val);
    }
}

#endif  // [disabled]
