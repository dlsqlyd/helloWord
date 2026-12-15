using System.Collections.Generic;
using System;

namespace BGame.Battle
{
    public static class CommandUtils
    {
        public static void Clear()
        {

        }

        public static bool IsCanCreateCommand(LogicCommandComponent logicCommand)
        {
#if SERVERMODE
        if (true)
            return false;
#endif
            if (logicCommand == null)
            {
                return false;
            }
            return true;
        }


        public static void CreateAttackCommand(EntityBase entity, JInt skillId)
        {
            LogicCommandComponent logicCommand = entity.LogicCommandComponent;
            if (!IsCanCreateCommand(logicCommand))
                return;
            // BattleLog.Log($"AttackCommand {entity.ID} use skill {skillId}" );
            AttactCommand command = BattleCache.GetAttackCommandData();
            command.SkillId = skillId;
            command.UseEntityId = entity.ID;
            logicCommand.CommandList.Add(command);
        }

        public static void CreateSignalCommand(EntityBase entity,bool isBreak = false)
        {
            LogicCommandComponent logicCommand = entity.LogicCommandComponent;
            if (!IsCanCreateCommand(logicCommand))
                return;
            AttackSingCommand singCommand = BattleCache.GetAttackSingCommand();
            singCommand.IsBreak = isBreak;
            logicCommand.CommandList.Add(singCommand);
        }

        public static void CreateHurtCommand(int attackId, EntityBase beAttackedentity, HURT_TYPE hurtType, long hp, int skillId = 0, int buffId = 0, int extreaNum = 0)
        {
            LogicCommandComponent logicCommand = beAttackedentity.LogicCommandComponent;
            AttackComponent attackComponent = beAttackedentity.AttackComponent;
            if (attackComponent.BeAtkHistory.ContainsKey(attackId))
            {
                attackComponent.BeAtkHistory[attackId]++;
            }
            else
            {
                attackComponent.BeAtkHistory.Add(attackId, 1);
            }
            if (!IsCanCreateCommand(logicCommand))
                return;
            HurtCommand command = BattleCache.GetHurtCommand();
            command.AttackEntityId = attackId;
            command.BeAttackedEntityId = beAttackedentity.ID;
            command.Hp = hp;
            command.HurtType = hurtType;
            command.SkillId = skillId;
            command.BuffId = buffId;
            command.ExtraNum = extreaNum;
            logicCommand.CommandList.Add(command);
        }

        //创建治疗指令
        public static void CreateHealCommand(int attackId, EntityBase attackedentity, JLong addHP)
        {
            LogicCommandComponent logicCommand = attackedentity.LogicCommandComponent;
            if (!IsCanCreateCommand(logicCommand))
                return; 
            HealCommand command = BattleCache.GetHealCommand();
            command.AttackEntityId = attackId;
            command.AddHp = addHP;
            logicCommand.CommandList.Add(command);
        }

        public static void CreateSpecialTagCommand(EntityBase entity, long statusFlag)
        {
            LogicCommandComponent logicCommand = entity.LogicCommandComponent;
            if (!IsCanCreateCommand(logicCommand))
                return;
            // BattleLog.Log($"SpecialTagCommand {entity.ID} trigger {(int)tag} " );
            SpecialTagCommand command = BattleCache.GetSpecialTagCommand();
            command.EntityId = entity.ID;
            command.StatusFlag = statusFlag;
            logicCommand.CommandList.Add(command);
        }

        public static void CreatePlayEffectCommand(EntityBase entity, string effectName, string bindPosition, int delayMilliseconds, int durationMilliseconds)
        {
            if (entity == null || string.IsNullOrEmpty(effectName))
                return;
            LogicCommandComponent logicCommand = entity.LogicCommandComponent;
            if (!IsCanCreateCommand(logicCommand))
                return;
            PlayEffectCommand command = BattleCache.GetPlayEffectCommand();
            command.EffectName = effectName;
            command.BindPosition = string.IsNullOrEmpty(bindPosition) ? "mid" : bindPosition;
            command.DelayMilliseconds = Math.Max(delayMilliseconds, 0);
            command.DurationMilliseconds = Math.Max(durationMilliseconds, 0);
            command.TargetEntityId = entity.ID;
            logicCommand.CommandList.Add(command);
        }
    }
}
