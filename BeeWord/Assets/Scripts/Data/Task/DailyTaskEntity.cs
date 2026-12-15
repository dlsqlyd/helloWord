using Slot.Config;
using Slot.Data;

namespace Slot.Data
{
    public class DailyTaskEntity
    {
        public int Id { get; private set; }
        public int Num { get; private set; }
        public TaskState State { get; private set; }
        public DailyTaskType TaskType { get; private set; }
        public TaskDailyCfg Cfg { get; private set; }
        public int Sort { get; private set; }

        public DailyTaskEntity(TaskDailyCfg cfg)
        {
            Cfg = cfg;
            Id = cfg.Id;
            TaskType = (DailyTaskType)cfg.TaskList;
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
            return Cfg.TaskLoad;
        }

        // 获得当前进度(十三种类型的取值取值)
        public int GetCurTaskNums()
        {
            switch (TaskType)
            {
                case DailyTaskType.SoldEquipTimesTask:
                    return Num;
                case DailyTaskType.ArenaChallengeTimesTask:
                    return Num;
                case DailyTaskType.WorldBossChallengeTimesTask:
                    return Num;
                case DailyTaskType.GuildDonateTask:
                    return Num;
                case DailyTaskType.TowerChallengeTimesTask:
                    return Num;
                case DailyTaskType.MainChapterKillTask:
                    return Num;
                case DailyTaskType.SummonSkillTimesTask:
                    return Num;
                case DailyTaskType.SummonWeaponTimesTask:
                    return Num;
                case DailyTaskType.GetHangUpRewardTask:
                    return Num;
                case DailyTaskType.CostPowerTask:
                    return Num;
                case DailyTaskType.ShopBuyTimesTask:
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
            string str = ConfigCenter.GetGlobalString(Cfg.TaskLanguage, Cfg.TaskLoad);
            return State == TaskState.Got || num1 >= num2
                ? $"{str}({num2}/{num2})"
                : $"{str}(<color={color}>{num1}</color>/{num2})";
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
}