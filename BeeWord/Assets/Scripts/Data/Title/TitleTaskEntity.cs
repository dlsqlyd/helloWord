using System;
using System.Collections.Generic;
using Slot.Config;
using Qd.Proto;
using Google.Protobuf.Collections;

namespace Slot.Data
{
    public class TitleTaskEntity
    {
        public int Id { get; private set; }
        public int Progress { get; private set; }
        public TaskState TaskState { get; private set; }
        public TitleTaskType TaskType { get; private set; }
        public int TaskParam { get; private set; }
        public int TaskTarget { get; private set; }
        public TitleMasterTaskCfg TaskCfg { get; private set; }

        public TitleTaskEntity(int taskId, int progress, bool isDraw)
        {
            Id = taskId;
            TaskCfg = ConfigCenter.TitleMasterTaskCfgColl.GetDataById(taskId);
            TaskParam = TaskCfg.TaskCondi;
            TaskTarget = TaskCfg.TaskLoad;
            TaskType = (TitleTaskType)TaskCfg.TaskList;
            UpdataTask(progress, isDraw);
        }

        // 更新为下一个任务
        private void UpdataTask(int progress, bool isDraw)
        {
            this.Progress = progress;
            if (isDraw)
            {
                TaskState = TaskState.Got;
            }
            else
            {
                TaskState = GetTaskProgress() >= GetFinishValue() ? TaskState.NoGet : TaskState.Undone;
            }
        }

        // 更新任务数据
        public void UpdataTaskNums(int add)
        {
            Progress += add;

            if (TaskState != TaskState.Got)
            {
                TaskState = GetTaskProgress() >= GetFinishValue() ? TaskState.NoGet : TaskState.Undone;
            }
        }

        public void SetState(TaskState taskState)
        {
            TaskState = taskState;
        }

        // 获取达成条件
        public int GetFinishValue()
        {
            if (TaskType == TitleTaskType.PassChapterTask)
            {
                return TaskParam;
            }
            return TaskTarget;
        }

        // 获得当前进度
        public int GetTaskProgress()
        {
            switch (TaskType)
            {
                case TitleTaskType.CharacterLevelTask:
                    return DataCenter.RoleData.RoleLv;
                case TitleTaskType.ForgeLevelTask:
                    return DataCenter.RoleData.SlotLv;
                case TitleTaskType.AnyNumSkillLevelTask:
                    {
                        int num = 0;
                        var skills = DataCenter.SkillData.GetAllLearnSkill();
                        for (int i = 0; i < skills.Count; i++)
                        {
                            var skill = skills[i];
                            if (skill.SkillLv >= TaskParam)
                            {
                                num++;
                                if (num == TaskTarget) break;
                            }
                        }
                        return num;
                    }
                case TitleTaskType.OneSkillBookLevelTask:
                    {
                        var skillBooks = DataCenter.SkillData.GetAllSkillBooks();
                        if (skillBooks == null || skillBooks.Count == 0) return 0;
                        skillBooks.Sort((a, b) => b.GetRealBokkLevel().CompareTo(a.GetRealBokkLevel()));
                        var firstSkillBook = skillBooks[0];
                        return firstSkillBook.GetRealBokkLevel();
                    }
                case TitleTaskType.OneWeaponLevelTask:
                    return DataCenter.WeaponData.GetHighLevelWithoutHero();
                case TitleTaskType.PassChapterTask:
                    {
                        int levelId = DataCenter.AdventureData.PassLevel;
                        return levelId;
                    }
                case TitleTaskType.TalentTreeLevelTask:
                    return DataCenter.TalentData.TreeLevel;
                case TitleTaskType.WeaponTotalLevelTask:
                    return DataCenter.WeaponData.GetTotalLevelWithoutHero();
            }
            return Progress;
        }
    }
}