using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;
using SP.Base;

/// <summary>
/// 子类 一定不要覆盖 OnClose/OnLoadFinish 函数
/// </summary>
namespace SP.Framework
{
    public abstract class PopUpUI : BaseUI 
    { 
        public override void OnClose() 
        {
            ManagerCenter.PopUpMgr.SetPopUpUIData(null);
            ManagerCenter.PopUpMgr.IsInOpen = false;
            RETime.Instance.CreateSchedule(() =>
            {
               ManagerCenter.PopUpMgr.OpenNextUI();
            }, 0f, false);   
        }

        public override void OnLoadFinish()
        {
            ManagerCenter.PopUpMgr.IsInOpen = true;
        }
    }
}