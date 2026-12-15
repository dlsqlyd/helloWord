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
