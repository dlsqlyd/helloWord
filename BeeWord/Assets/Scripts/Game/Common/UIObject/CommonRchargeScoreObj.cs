#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CommonRchargeScoreObj : UIObject
{
    public GameObject e_selfGo;
    public UIClickEvent e_iconBtn;
    public Image e_iconImg;
    public TextMeshProUGUI e_countTxt;

    public override void Init()
    {
        InitIcon();
    }

    public override void InitEventListener()
    {
        e_iconBtn.AddClickListener(OnIconBtnClick);
    }

    public override void RemoveEventListener()
    {
    }

    private void OnIconBtnClick()
    {
        RectTransform iconRtf = (RectTransform)e_iconBtn.transform;
        CommonPopUIController.Instance.OpenIconTips(iconRtf.position, ItemConst.SeasonChallengeTopUpScoreId);
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="baseUI"></param>
    public void Initialize(BaseUI baseUI)
    {
        this.baseUI = baseUI;
        InitEventListener();
        InitIcon();
    }

    /// <summary>
    /// 初始化图标
    /// </summary>
    private void InitIcon()
    {
        //设置图标
        ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(ItemConst.SeasonChallengeTopUpScoreId);
        baseUI.SetImageSprite(e_iconImg, GameConst.IconItemPath, itemCfg.Icon);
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
    /// 设置数据
    /// </summary>
    /// <param name="id"></param>
    public void SetData(int id)
    {
        RechargeCfg cfg = ConfigCenter.RechargeCfgColl.GetDataById(id);
        if (cfg != null)
            e_countTxt.text = "+" + cfg.Point;
    }

    /// <summary>
    /// 设置添加的积分数量
    /// </summary>
    /// <param name="count"></param>
    public void SetCount(int count)
    {
        e_countTxt.text = "+" + count;
    }
}
#endif  // [disabled]
