using Qd.Proto;
using Slot.Config;
using Slot.Data;
using System.Collections;
using System.Collections.Generic;


public class FossilEntity
{
    public int Id { get; private set; }
    public bool IsUnLock { get; private set; }
    public int Star { get; private set; }
    public int Level { get; private set; }
    public int Quality { get; private set; }
    public int Num { get; private set; }

    public int ShadowNum { get; private set; } // 碎片数量

    public int NeedShadowNum { get; private set; } // 激活需要多少碎片数量
    public FossilCfg FossilCfg { get; private set; }
    public bool IsNew { get; private set; }
    public FossilTaskType TaskType { get; private set; }
    public int TaskProgress { get; private set; }

    public int MaxStar { get; private set; }
    public int MaxLevel { get; private set; }
    public bool IsMaxStar => Star >= MaxStar;
    public bool IsMaxLevel => Level >= MaxLevel;

    public FossilEntity(FossilCfg cfg)
    {
        Id = cfg.Id;
        FossilCfg = cfg;
        Star = 1; // TODO  后续需要优化成默认0星
        Level = 1;
        TaskProgress = 0;
        IsUnLock = false;
        IsNew = false;
        MaxLevel = FossilCfg.LevelUpCost.Count;
        MaxStar = FossilCfg.ItemIdCost.Count;
        TaskType = (FossilTaskType)FossilCfg.PassiveAttTask;
    }

    public FossilEntity(FossilPer info)
    {
        SetData(info);
    }

    public void SetData(FossilPer info)
    {
        if (info == null) return;
        
        Id = info.Id;
        FossilCfg = ConfigCenter.FossilCfgColl.GetDataById(Id);
        IsNew = false;
        IsUnLock = true;
        Level = info.Lv;
        Star = info.Star;
        MaxLevel = FossilCfg.LevelUpCost.Count;
        MaxStar = FossilCfg.ItemIdCost.Count;
        TaskType = (FossilTaskType)FossilCfg.PassiveAttTask;
        info.Task.TryGetValue((int)TaskType, out int progress);

        TaskProgress = progress;
        if (TaskProgress > FossilCfg.PassiveAttTaskLimit)
            TaskProgress = FossilCfg.PassiveAttTaskLimit;
    }

    public void SetNew()
    {
        IsNew = true;
    }

    public void SetLevel(int level)
    {
        Level = level;
    }

    public void SetStar(int star)
    {
        Star = star;
    }

    public bool UpadateTask(FossilTaskType typ, int num)
    {
        bool updateData = false;
        if (typ == TaskType)
        {
            TaskProgress += num;
            if (TaskProgress > FossilCfg.PassiveAttTaskLimit)
                TaskProgress = FossilCfg.PassiveAttTaskLimit;
            updateData = true;
        }

        return updateData;
    }

    public bool IsCanCombine()
    {
        if (IsUnLock) return false;

        long ownShadowNum = DataCenter.BagData.GetItemNum(FossilCfg.ItemId);
        int needShadow = FossilCfg.ItemIdCost[0]; // 第一个是合成所需
        bool isCanCombine = ownShadowNum >= needShadow;
        return isCanCombine;
    }

    public bool IsCanUpStar()
    {
        if (IsMaxStar || !IsUnLock) return false;

        long ownShadowNum = DataCenter.BagData.GetItemNum(FossilCfg.ItemId);
        int need = GetUpStarCostShadow(Star);
        return ownShadowNum >= need;
    }

    public bool IsCanUpGrade()
    {
        if (IsMaxLevel || !IsUnLock) return false;

        long ownItemNum = DataCenter.BagData.GetItemNum(ItemConst.FossilLevelUpID);
        int need = GetUpLevelCost(Level);
        return ownItemNum >= need;
    }

    public int GetCombineCostShadow()
    {
        var costs = FossilCfg.ItemIdCost;
        return costs[0];
    }

    public int GetUpStarCostShadow(int star)
    {
        var costs = FossilCfg.ItemIdCost;
        int idx = star;
        if (idx >= costs.Count) idx = costs.Count - 1; 
        int needShadow = FossilCfg.ItemIdCost[idx];
        return needShadow;
    }

    public int GetUpLevelCost(int level)
    {
        var costs = FossilCfg.LevelUpCost;
        int idx = level - 1;
        if (idx < 0) idx = 0; // 第一个是合成所需要的消耗
        if (idx >= costs.Count) idx = costs.Count - 1;
        int needCost = FossilCfg.LevelUpCost[idx];
        return needCost;
    }

    public Dictionary<int, long> GetExtraAttr()
    {
        int attrId = FossilCfg.PassiveAtt;

        long value = 0;
        if (FossilCfg.PassiveAttTask > 0)
        {
            double baseValue = FossilCfg.PassiveAttTaskAdd * TaskProgress;
            int levelAdd = FossilCfg.PassiveAttlevelUpEnlarge[Level - 1];
            int starAdd = FossilCfg.PassiveAttRisingStarEnlarge[Star - 1];

            double r = levelAdd / 1000d + starAdd / 1000d;
            value = (long)(baseValue * (1 + r));
        }
        else
        {
            double baseValue = FossilCfg.PassiveAttTaskAdd;

            int levelAdd = FossilCfg.PassiveAttlevelUpEnlarge[Level - 1];
            int starAdd = FossilCfg.PassiveAttRisingStarEnlarge[Star - 1];

            double r = levelAdd / 1000d + starAdd / 1000d; //(levelAdd + starAdd) / 1000d;
            value = (long)(baseValue * (1 + r));
        }

        Dictionary<int, long> dic = new Dictionary<int, long>();
        dic.Add(attrId, value);
        return dic;
    }

    public string GetTaskDesc()
    {
        // switch (TaskType)
        // {
        //     case FossilTaskType.TowerChallengeTask:
        //         return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossilTask1);
        //     case FossilTaskType.ArenaChallengeTask:
        //         return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossilTask2);
        //     case FossilTaskType.GuildBossChallengeTask:
        //         return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossilTask3);
        //     case FossilTaskType.MainChapterBossChallengeTask:
        //         return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossilTask4);
        //     case FossilTaskType.ShadowChallengeTask:
        //         return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossilTask5);
        //     case FossilTaskType.InvasionChallengeTask:
        //         return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossilTask6);
        //     case FossilTaskType.GuildPVPChallengeTask:
        //         return ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossilTask7);
        // }

        return string.Empty;
    }

}