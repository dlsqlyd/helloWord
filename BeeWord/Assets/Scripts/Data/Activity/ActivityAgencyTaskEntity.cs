using Slot.Config;
using Slot.Data;

public class ActivityAgencyTaskEntity
{
    public int Id { get; private set; }
    public int Num { get; private set; }
    public TaskState State { get; private set; }
    public ActivityAgencyTaskType TaskType { get; private set; }
    public ActivityAgencyTaskCfg Cfg { get; private set; }
    public int Sort { get; private set; }

    public ActivityAgencyTaskEntity(ActivityAgencyTaskCfg cfg)
    {
        Cfg = cfg;
        Id = cfg.Id;
        TaskType = (ActivityAgencyTaskType)cfg.TaskList;
        UpdataTask(0);
    }

    // 更新为下一个任务
    public void UpdataTask(int progress)
    {
        Num = progress;

        bool isDraw = progress == -1;
        if (isDraw)
        {
            State = TaskState.Got;
        }
        else
        {
            State = GetCurTaskNums() >= GetFinishNum() ? TaskState.NoGet : TaskState.Undone;
        }
        SetSort();
    }

    // 更新任务数据
    public void UpdataTaskNums(int add)
    {
        Num += add;

        if (State != TaskState.Got)
        {
            State = GetCurTaskNums() >= GetFinishNum() ? TaskState.NoGet : TaskState.Undone;
        }

        SetSort();
    }

    //// 是否为判断类型
    //public bool IsType3()
    //{
    //    return cfg.Save == (int)MainTaskCheckType.Type3;
    //}

    // 获取达成条件
    public int GetFinishNum()
    {
        return Cfg.TaskCondi;
    }

    // 获得当前进度(十三种类型的取值取值)
    public int GetCurTaskNums()
    {
        switch (TaskType)
        {
            case ActivityAgencyTaskType.CostItem17Num:
                return Num;
            case ActivityAgencyTaskType.KillMonsterTask:
                return Num;
            case ActivityAgencyTaskType.SellEquipTask:
                return Num;
            case ActivityAgencyTaskType.EquipStrengthTimesTask:
                return Num;
            case ActivityAgencyTaskType.ArenaChallengeTimesTask:
                return Num;
            case ActivityAgencyTaskType.TowerChallengeTimesTask:
                return Num;
            case ActivityAgencyTaskType.InvasionChallengeTimesTask:
                return Num;
            case ActivityAgencyTaskType.ActShadowCostPower:
                return Num;
            case ActivityAgencyTaskType.SummonPetTimesTask:
                return Num;
            case ActivityAgencyTaskType.PetUpgradeTimesTask:
                return Num;
            case ActivityAgencyTaskType.PetUpStarTimesTask:
                return Num;
            case ActivityAgencyTaskType.SummonGlysTimesTask:
                return Num;
            case ActivityAgencyTaskType.MountUpgradeTimesTask:
                return Num;
            case ActivityAgencyTaskType.BuildGuildTimesTask:
                return Num;
            case ActivityAgencyTaskType.BuyShopTimesTask:
                return Num;
            default:
                return 0;
        }
    }

    // 获取任务进度描述
    public string GetDes()
    {
        var num1 = GetCurTaskNums();
        var num2 = GetFinishNum();
        //TODO 先全部统一成一个格式,需要颜色改变
        string str = ConfigCenter.GetGlobalString(Cfg.TaskLanguage, Cfg.TaskCondi);
        return State == TaskState.Got || num1 >= num2 ? $"{str}({num2}/{num2})" : $"{str}({num1}/{num2})";

    }

    private void SetSort()
    {
        if (State == TaskState.NoGet) Sort = 1;
        else if (State == TaskState.Undone) Sort = 2;
        else Sort = 3;
    }

    public void Clear()
    {
        Num = 0;
        State = TaskState.Undone;
        SetSort();
    }
}
