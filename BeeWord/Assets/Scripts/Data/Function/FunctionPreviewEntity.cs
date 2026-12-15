using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using UnityEngine;

public class FunctionPreviewEntity
{
    public FunctionOpenCfg Cfg { get; private set; }
    public bool IsGetReward { get; private set; }   //是否领取过奖励
    public FunctionPreviewEntity(FunctionOpenCfg cfg,bool isGet)
    {
        this.Cfg = cfg;
        this.IsGetReward = isGet;
    }

    public void SetReward(bool val)
    {
        this.IsGetReward=val;
    }

    public bool CanGetReward()
    {
        if (!IsGetReward)
            return DataUtils.CheckModuleIsOpen(Cfg.Id);
        return false;
    }
}
