using Slot.Config;
using Slot.Data;
using System;

public class ActivitySevenTaskEntity
{
    public int Id { get; private set; }
    public int Num { get; private set; }
    public TaskState State { get; private set; }
    public ActivityTaskType TaskType { get; private set; }
    public ActivityActiveTaskCfg Cfg { get; private set; }
    public int Sort { get; private set; }

    public ActivitySevenTaskEntity(ActivityActiveTaskCfg cfg)
    {
        Cfg = cfg;
        Id = cfg.Id;
        TaskType = (ActivityTaskType)cfg.TaskList;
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
        if (TaskType == ActivityTaskType.PassChapterTask)
        {
            return Cfg.TaskCondi;
        }

        return Cfg.TaskLoad;
    }

    // 获得当前进度(十三种类型的取值取值)
    public int GetCurTaskNums()
    {
        switch (TaskType)
        {
            case ActivityTaskType.TotalLoginTask:
                return Num;
            case ActivityTaskType.CharacterLevelTask:
                return DataCenter.RoleData.RoleLv;
            case ActivityTaskType.PassChapterTask:
                // int chapter = DataCenter.AdventureData.PassedChapter;
                // return chapter;
                return DataCenter.AdventureData.PassLevel;
            case ActivityTaskType.CostPowerTask:
                return Num;
            case ActivityTaskType.SummonSkillTimesTask:
                return Num;
            case ActivityTaskType.SkillUpgradeTimesTask:
                return Num;
            case ActivityTaskType.WorldBossChallengeTimesTask:
                return Num;
            case ActivityTaskType.SummonWeaponTimesTask:
                return Num;
            case ActivityTaskType.WeaponAllLevelTask:
                return Num;
            case ActivityTaskType.CostForgeCoinTask:
                return Num;
            case ActivityTaskType.ForgeLevelTask:
                return DataCenter.RoleData.SlotLv;
            case ActivityTaskType.GetHangUpRewardTask:
                return Num;
            case ActivityTaskType.TalentTreeLevelTask:
                return DataCenter.TalentData.TreeLevel;
            case ActivityTaskType.GuildDonateTask:
                return Num;
            case ActivityTaskType.GuildBossChallengeTask:
                return Num;
            case ActivityTaskType.ArenaChallengeTimesTask:
                return Num;
            case ActivityTaskType.TowerChallengeTimesTask:
                return Num;
            default:
                return 0;
        }
    }

    // 获取任务进度描述
    public string GetDes(string color)
    {
        var num1 = GetCurTaskNums();
        var num2 = GetFinishNum();
        if (TaskType == ActivityTaskType.PassChapterTask)
        {
            int chapterId = Cfg.TaskCondi;
            int chapter = chapterId / 100;
            int level = chapterId % 100;
            string chapterStr = $"{chapter}-{level}";
            string str = ConfigCenter.GetGlobalString(Cfg.TaskLanguage, chapterStr);
            return State == TaskState.Got || num1 >= num2
                ? $"{str}({1}/{1})"
                : $"{str}(<color={color}>{0}</color>/{1})";
        }
        else
        {
            string str = ConfigCenter.GetGlobalString(Cfg.TaskLanguage, Cfg.TaskLoad);
            return State == TaskState.Got || num1 >= num2
                ? $"{str}({num2}/{num2})"
                : $"{str}(<color={color}>{num1}</color>/{num2})";
        }
    }
    
    public string GetProgressDes(string color)
    {
        var num1 = GetCurTaskNums();
        var num2 = GetFinishNum();
        if (TaskType == ActivityTaskType.PassChapterTask)
        {
            string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon29);
            return State == TaskState.Got || num1 >= num2
                ? $"{str}({1}/{1})"
                : $"{str}(<color={color}>{0}</color>/{1})";
        }
        else
        {
            string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon29);
            return State == TaskState.Got || num1 >= num2
                ? $"{str}({num2}/{num2})"
                : $"{str}(<color={color}>{num1}</color>/{num2})";
        }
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