#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using UnityEngine;

public class GoodReviewController : BaseController<GoodReviewController>
{
    public string uiPath => "prefabs/ui/good_review/good_review_ui.prefab";
    private string Key = "good_review_ui_lv";
    public void Open()
    {
        //微信不弹出
        #if UNITY_WEBGL && Mr_MiNi && !UNITY_EDITOR
        return;
        #else
        int needLv = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.ratePop_level).Value;
        bool isTriiger = DataUtils.GetLocalPublicIntData(Key, 0) == 0;
        if(isTriiger && needLv <= DataCenter.RoleData.RoleLv)
        {
            ManagerCenter.UiMgr.OpenUI<GoodReviewUI>(uiPath);
            DataUtils.SetLocalPublicIntData(Key, 1);
        } 
        #endif
    }

    public override void InitEventListener()
    {
        DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, HandlePlayerUP);
    }

    public override void RemoveEventListener()
    {
        DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, HandlePlayerUP);
    }

    private void HandlePlayerUP(int oldLv)
    {
        Open();
    }
}

#endif  // [disabled]
