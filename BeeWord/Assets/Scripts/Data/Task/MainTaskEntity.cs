using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Slot.Config;
using Qd.Proto;
using Google.Protobuf.Collections;
using UnityEngine;

namespace Slot.Data
{
    /*
    数据（服务器相关的）
    数据类型和枚举
    数据储存
    数据更新
    数据状态
    数据取值（13种类型的方法）
    数据判断（13种类型的方法）
    */
    public class MainTaskEntity
    {
        public int id;
        public int nums;
        public TaskState state;
        public MainTaskType type;
        public TaskMainCfg cfg;
        public int qlt; //任务有合成N品质和升级N品质多少次，存品质id

        public MainTaskEntity(TaskPer data)
        {
            UpdataTask(data);
        }

        private void SetCfg()
        {
            cfg = ConfigCenter.TaskMainCfgColl.GetDataById(id);
        }

        // 更新为下一个任务
        public void UpdataTask(TaskPer data)
        {
            id = data.Id;
            nums = data.Nums;

            SetCfg();

            type = (MainTaskType)cfg.TaskList;
            if (type == MainTaskType.CombineEquipmentByQlt || type == MainTaskType.UpgradeEquipmentByQlt)
            {
                qlt = cfg.TaskCondi;
            }
            else
            {
                qlt = 0;
            }

            if (data.IsDraw)
            {
                state = TaskState.Got;
            }
            else
            {
                state = GetCurTaskNums() >= GetFinishNum() ? TaskState.NoGet : TaskState.Undone;
            }
        }

        // 更新任务数据
        public void UpdataTaskNums(int add)
        {
            nums += add;

            if (state != TaskState.Got)
            {
                state = GetCurTaskNums() >= GetFinishNum() ? TaskState.NoGet : TaskState.Undone;
            }
        }

        // 是否为判断类型
        public bool IsType3()
        {
            return cfg.Save == (int)MainTaskCheckType.Type3;
        }

        // 获取达成条件
        public int GetFinishNum()
        {
            if (type is MainTaskType.PassChapterTask or MainTaskType.CharacterLevelTask)
            {
                return cfg.TaskCondi;
            }
            return cfg.TaskLoad;
        }

        // 获得当前进度(十三种类型的取值取值)
        public int GetCurTaskNums()
        {
            switch (type)
            {
                case MainTaskType.PassChapterTask:
                    return DataCenter.AdventureData.PassLevel;
                case MainTaskType.KillMonsterTask:
                    return nums;
                case MainTaskType.CombineEquipment:
                    return nums;
                case MainTaskType.CombineEquipmentByQlt:
                    return nums;
                case MainTaskType.UpgradeEquipment:
                    return nums;
                case MainTaskType.UpgradeEquipmentByQlt:
                    return nums;
                case MainTaskType.CharacterLevelTask:
                    return DataCenter.PlayerAdvanceData.AdvancedId;
                // case MainTaskType.CostPowerTask:
                //     return nums;
                // case MainTaskType.CostForgeCoinTask:
                //     return nums;
                // case MainTaskType.SellEquipTask:
                //     return nums;
                // case MainTaskType.SellEquipGetGoldTask:
                //     return nums;
                // case MainTaskType.SummonSkillTimesTask:
                //     return nums;
                // case MainTaskType.SkillUpgradeTimesTask:
                //     return nums;
                // case MainTaskType.SummonWeaponTimesTask:
                //     return nums;
                // case MainTaskType.ForgeLevelTask:
                //     return DataCenter.RoleData.SlotLv;
                // case MainTaskType.GetHangUpRewardTask:
                //     return nums;
                // case MainTaskType.TalentTreeUpgradeTask:
                //     return nums;
                // case MainTaskType.GuildDonateTask:
                //     return nums;
                // case MainTaskType.GuildBossChallengeTask:
                //     return nums;
                // case MainTaskType.ArenaChallengeTimesTask:
                //     return nums;
                // case MainTaskType.TowerChallengeTimesTask:
                //     return nums;
                // case MainTaskType.WorldBossChallengeTimesTask:
                //     return nums;
                default:
                    return 0;
            }
        }

        // 获取任务标题描述
        public string GetTitleDes()
        {
            return ConfigCenter.TaskMainLanguageCfgColl.GetDataById(id).TaskDec;
        }

        // 获取任务进度描述
        public string GetNumsDes(string color)
        {
            var num1 = GetCurTaskNums();
            var num2 = GetFinishNum();
            if (type == MainTaskType.PassChapterTask || type == MainTaskType.CharacterLevelTask)
            {
                if (num1 < num2)
                {
                    return $"(<color={color}>{0}</color>/{1})";
                }
                else
                {
                    return $"({1}/{1})";
                }
            }
            else
            {
                if (num1 >= num2)
                {
                    return $"({num2}/{num2})";
                }
                else
                {
                    return $"(<color={color}>{num1}</color>/{num2})";
                }
            }
        }
    }
}