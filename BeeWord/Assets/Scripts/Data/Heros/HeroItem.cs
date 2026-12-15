using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using UnityEngine;

public class HeroItem
{ 
    public int Id;
    public int Lv;
    public long CreateAt;//获得的时间秒
    public bool ActiveAt;//图鉴激活
    public long Num;
    public HeroItem()
    {
    }
    public HeroItem(int id,int lv,long createAt,bool activeAt,int num)
    {
        this.Id = id;
        this.Lv = lv;
        this.CreateAt = createAt;
        this.ActiveAt = activeAt;
        this.Num = num;
    }

    /// <summary>
    /// 判读是否升级
    /// </summary> 
    public bool IsHeroUp()
    {
        // HeroCfg cfg = ConfigCenter.HeroCfgColl.GetDataById(this.Id);
        // if(Lv >= cfg.Fragments.Count)
        //     return false;
        // long needGold = cfg.Coin[GetLogicLv()];
        // long needItem = cfg.Fragments[GetLogicLv()];
        // long goldNum = DataCenter.BagData.GetItemNum(ItemConst.GoldId);
        // if(goldNum >= needGold)
        // {
        //     //判断本体
        //     if(this.Num-1 >= needItem)
        //         return true;
        // }
        return false;
    }

    public bool IsUp()
    {
        // HeroCfg cfg = ConfigCenter.HeroCfgColl.GetDataById(this.Id);
        // if(Lv >= cfg.Fragments.Count)
        //     return false;
        // long needGold = cfg.Coin[GetLogicLv()];
        // long needItem = cfg.Fragments[GetLogicLv()];
        // long goldNum = DataCenter.BagData.GetItemNum(ItemConst.GoldId);
        // if(goldNum >= needGold)
        // {
        //     //判断本体
        //     if(this.Num - 1 >= needItem)
        //         return true;
        //     //本体不够加上材料判断。
        //     long needNum = needItem - (this.Num - 1);
        //     int upId = GetHeroUPId(cfg.Quality);
        //     long nowNum = DataCenter.BagData.GetItemNum(upId);
        //     if(nowNum >= needNum)
        //         return true;
        // }
        return false;
    }

    public int GetHeroUPId(int qlt)
    {
        return 100 + qlt - 1;
    }

    /// <summary>
    /// 获取逻辑等级
    /// </summary> 
    public int GetLogicLv()
    {
        return this.Lv - 1;
    }
}
