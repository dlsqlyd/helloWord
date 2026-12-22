#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using Google.Protobuf.WellKnownTypes;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommonRes3Obj : UIObject
{
    /// <summary>
    /// 资源id
    /// </summary>  
    public TextMeshProUGUI e_itemNumTxt;
    public TextMeshProUGUI e_itemTimeTxt;
    public Image e_iconImg;  
    public UIClickEvent e_iconBtn; 
    public int Id;
    private int maxCount;   //最大数量
    private int loopTime;   //循环恢复时间
    private float nextTime;//下次执行时间
    private Action call;//时间到了执行一次
    private RewardType type;
    public override void Init()
    {   
        base.Init();
        e_iconBtn.AddClickListener(OnIconBtn);
        e_itemTimeTxt.gameObject.CheckSetActive(false);
    }

    public override void InitEventListener()
    { 
        DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
        DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
    }

    public override void RemoveEventListener()
    {
        DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
        DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
    }

    private void HandleItemNumChange(int itemId)
    {
        if (itemId == Id)
        {
            long num = DataCenter.BagData.GetItemNum(Id);
            e_itemTimeTxt.gameObject.CheckSetActive(num < maxCount);
            if (num < maxCount)
                HandleTimeTick();
            e_itemNumTxt.text = $"{GameUtils.Num2Str(num)}/{GameUtils.Num2Str(maxCount)}";
        }
    }

    private void HandleTimeTick()
    {
        if (this.Id == 0)
            return;
        long num = GetNum(type, Id);
        if (num >= maxCount)
        {
            e_itemTimeTxt.gameObject.CheckSetActive(false);
            return;
        } 
        float result = nextTime - Time.realtimeSinceStartup;
        e_itemTimeTxt.gameObject.CheckSetActive(true);
        e_itemTimeTxt.text = GameUtils.FormatTime(result);
        if (Time.realtimeSinceStartup > nextTime)
        {
            this.call?.Invoke();
            nextTime = Time.realtimeSinceStartup + loopTime;
            num = GetNum(type, Id); 
        }
        e_itemNumTxt.text = $"{GameUtils.Num2Str(num)}/{GameUtils.Num2Str(maxCount)}";
    }

    private void OnIconBtn()
    {  
        RectTransform iconRtf = (RectTransform)e_iconBtn.transform;
        CommonPopUIController.Instance.OpenIconTips(iconRtf.position,Id);
    }

    private long GetNum(RewardType type, int id)
    {
        long num = 0;
        switch (type)
        {
            case RewardType.Item:
                num = DataCenter.BagData.GetItemNum(id);
                break;
        }
        return num;
    }
    

    public void SetDatat(RewardType type, int id,int maxCount,int nowTime, int loopTime,Action call=null)
    {
        long num = GetNum(type,id);
        this.Id = id;
        this.type = type;
        this.maxCount = maxCount;
        this.loopTime = loopTime;
        this.call = call;
        nextTime = nowTime + Time.realtimeSinceStartup;
        ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(id);
        baseUI.SetImageSprite(e_iconImg, GameConst.IconItemPath, itemCfg.Icon);
        e_itemNumTxt.text = $"{GameUtils.Num2Str(num)}/{GameUtils.Num2Str(maxCount)}";
        e_itemTimeTxt.gameObject.CheckSetActive(num < maxCount);
        HandleTimeTick();
    }  
}

#endif  // [disabled]
