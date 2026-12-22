#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommonRes2Obj : UIObject
{   
    /// <summary>
    /// 资源id
    /// </summary>  
    public TextMeshProUGUI e_itemNumTxt; 
    public Image e_iconImg; 
    public bool ShowLimit = true;
    public UIClickEvent e_iconBtn;
    public string defaultColor = "#ff1e1e";
    public int Id;
    public bool onlyShowLimit = false;
    public override void Init()
    {   
    }

    public override void InitEventListener()
    {
        e_iconBtn.AddClickListener(OnIconBtn);
    }

    private void OnIconBtn()
    {  
        RectTransform iconRtf = (RectTransform)e_iconBtn.transform;
        CommonPopUIController.Instance.OpenIconTips(iconRtf.position,Id);
    }

    public override void RemoveEventListener()
    {
    }

    /// <summary>
    /// 设置显示
    /// </summary>
    /// <param name="isShow"></param>
    public void SetShow(bool isShow)
    {
        gameObject.SetActive(isShow);
    } 

    /// <summary>
    /// 设置只显示限制数量
    /// </summary>
    public void SetOnlyLimit(bool isShowLimit)
    {
        onlyShowLimit = isShowLimit;
    }

    public void SetShowLimit(bool showLimit)
    {
        ShowLimit = showLimit;
    }

    public void SetCost(long num, Consume consume)
    {
        if(consume.Type == (int)RewardType.Item)
        { 
            SetData(consume.Id,num, consume.Count);
        }
    }

    public void SetData(int id,long limit)
    {
        long num = DataCenter.BagData.GetItemNum(id);
        SetData(id, num,limit);
    }

    /// <summary>
    /// 类型，id,数量，限制数量
    /// </summary> 
    public void SetData(int id,long num ,long limit,bool showItemTips = true)
    { 
        this.Id = id; 
        ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(id);
        e_iconImg.raycastTarget = showItemTips;
         baseUI.SetImageSprite(e_iconImg,GameConst.IconItemPath,itemCfg.Icon);
        if(onlyShowLimit)
        {
            if(num>=limit)
                e_itemNumTxt.text = $"<color={GameConst.Green2Golor}>{GameUtils.Num2Str(limit)}</color>";
            else
                e_itemNumTxt.text = $"<color={GameConst.Red1Color}>{GameUtils.Num2Str(limit)}</color>";
        }
        else
        {
            if(num>=limit)
            {
                if(ShowLimit)
                    e_itemNumTxt.text = $"<color={GameConst.Green3Golor}>{GameUtils.Num2Str(num)}</color>/{GameUtils.Num2Str(limit)}";
                else
                    e_itemNumTxt.text = $"<color={defaultColor}>{GameUtils.Num2Str(num)}</color>";
            } 
            else
            {
                if(ShowLimit)
                    e_itemNumTxt.text = $"<color={GameConst.Red1Color}>{GameUtils.Num2Str(num)}</color>/{GameUtils.Num2Str(limit)}";
                else
                    e_itemNumTxt.text = $"<color={defaultColor}>{GameUtils.Num2Str(num)}</color>";
            }
        } 
    }   
}

#endif  // [disabled]
