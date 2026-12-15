using System.Collections;
using System.Collections.Generic;
using Qd.Proto;
using Slot.Config;
using UnityEngine;

public class GiftLimitEntity
{
    public int BuyNum { get;private set; }
    public int SelectReward {  get;private set; }
    public long TriggerCD { get;private set; }
    public int Index {  get; private set; }
    public PackageCfg Cfg { get; private set; }
    public GiftLimitEntity(AlterGift alterGift,int cfg)
    {
        this.BuyNum = alterGift.BuyTimes;
        this.SelectReward = alterGift.OptionalRewardIndex;
        this.TriggerCD = alterGift.TriggerCd;
        this.Index = alterGift.Index;
        this.Cfg = ConfigCenter.PackageCfgColl.GetDataById(cfg);
    }

    public void AddBuyNum(int index)
    {
        this.BuyNum += index;
    }

    public void SetSelectReward(int index)
    {
        this.SelectReward = index;
    }
}
