#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using SP.Framework;
using UnityEngine;
using UnityEngine.Scripting;

public class ConfirmPopController : BaseController<ConfirmPopController>
{
    [Preserve]
    public ConfirmPopController() { }
    public const string uiPath = "prefabs/ui/tips_pop/confirm_pop_ui.prefab";
    // Start is called before the first frame update
    public void Open(string desc,Action confirmCall,Action cacenlCall)
    {
        ManagerCenter.UiMgr.OpenUI<ConfirmPopUI>(uiPath,desc,confirmCall,cacenlCall);
    }
}

#endif  // [disabled]
