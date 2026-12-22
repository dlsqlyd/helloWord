#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using System.Collections.Generic;
using Slot.Game; 
using UnityEngine.UI;

public class UIRedPointObj : RedPointObj
{
    public Image redPointimg;
    protected override void Init()
    {
        redPointimg.enabled = false;
    }
}

#endif  // [disabled]
