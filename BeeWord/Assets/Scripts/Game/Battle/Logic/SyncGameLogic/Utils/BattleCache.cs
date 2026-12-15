using System.Collections.Generic;

namespace BGame.Battle
{
    //逻辑战斗中的缓存池
    public static class BattleCache
    {
        private static JInt MAX_COUNT = 200;
        private static JInt INIT_COUNT = 100;
        //buff -----------------
        private static Queue<BuffData> buffPoll = new Queue<BuffData>(INIT_COUNT);
        public static BuffData GetBuffData()
        {
#if SERVERMODE
            return new BuffData();
#endif
            if(buffPoll.Count == 0)
                return new BuffData();
            return buffPoll.Dequeue();
        }

        public static void PushBuffData(BuffData data)
        {
#if SERVERMODE
            data.Clear();
            return;
#endif
            if(buffPoll.Count > MAX_COUNT)
            {
                data.Clear();
                return;
            }
            data.Clear();
            buffPoll.Enqueue(data);
        }

        public static void PushBuffData(MapList<int,List<BuffData>> datas)
        {
#if SERVERMODE
            datas.Clear();
            return;
#endif
            foreach(int key in datas.Keys)
            {
                List<BuffData> buffDatas = datas[key];
                foreach(BuffData buffData in buffDatas)
                    PushBuffData(buffData);
            }
            datas.Clear();
        }
        //buff end---------------------
        //Attrbute---------------------
        private static Queue<Attribute> attriPoll = new Queue<Attribute>(INIT_COUNT);
        public static Attribute GetAttribute()
        {
#if SERVERMODE
            return new Attribute();
#endif
            if(attriPoll.Count == 0)
                return new Attribute();
            var attr = attriPoll.Dequeue();
            return attr;
        }

        public static void PushAttriData(MapList<AttributeType, Attribute> buffDatas)
        {
#if SERVERMODE
            buffDatas.Clear();
            return;
#endif
            if(attriPoll.Count > MAX_COUNT)
            {
                buffDatas.Clear();
                return;
            }
            foreach(AttributeType type in buffDatas.Keys)
            {
                Attribute data = buffDatas[type];
                data.Clear();
                attriPoll.Enqueue(data);
            }
            buffDatas.Clear();
        }
        //Attrbute end---------------------
        //ListenerData -----------------------
        private static Queue<ListenerData> listenerDataPoll = new Queue<ListenerData>(INIT_COUNT);
        public static ListenerData GetListenerData()
        {
#if SERVERMODE
            return new ListenerData();
#endif
            if(listenerDataPoll.Count == 0)
                return new ListenerData();
            return listenerDataPoll.Dequeue();
        }
        public static void PushListenerData(ListenerData data)
        {
#if SERVERMODE
            data.Clear();
            return;
#endif
            if(listenerDataPoll.Count > MAX_COUNT)
            {
                data.Clear();
                return;
            }
            data.Clear();
            listenerDataPoll.Enqueue(data);
        }

        public static void PushListenerData(List<ListenerData> datas)
        {
#if SERVERMODE
            datas.Clear();
            return;
#endif
            foreach(ListenerData data in datas)
            {
                PushListenerData(data);
            }
            datas.Clear();
        }
        //ListenerData end--------------------
        //SkillData --------------------------
        private static Queue<SkillData> skillDataPoll = new Queue<SkillData>(INIT_COUNT);
        public static SkillData GetSkillData()
        {
#if SERVERMODE
            return new SkillData();
#endif
            if(skillDataPoll.Count == 0)
                return new SkillData();
            return skillDataPoll.Dequeue();
        }
        public static void PushSkillData(SkillData data)
        {
#if SERVERMODE
            data.Clear();
            return;
#endif
            if(skillDataPoll.Count > MAX_COUNT)
            {
                data.Clear();
                return;
            }
            data.Clear();
            skillDataPoll.Enqueue(data);
        }
        public static void PushSkillData(MapList<int,SkillData> datas)
        {
#if SERVERMODE
            datas.Clear();
            return;
#endif
            foreach(int key in datas.Keys)
            {
                SkillData skillData = datas[key];
                PushSkillData(skillData);
            }
            datas.Clear();
        }
        //SkillData end ----------------------
        //TriggerData ------------------------
        private static Queue<TriggerData> triggerData = new Queue<TriggerData>(INIT_COUNT);
        public static TriggerData GetTriggerData()
        {
#if SERVERMODE
            return new TriggerData();
#endif
            if(triggerData.Count == 0)
                return new TriggerData();
            return triggerData.Dequeue();
        }
        public static void PushTriggerData(TriggerData data)
        {
#if SERVERMODE
            data.Clear();
            return;
#endif
            if(triggerData.Count > MAX_COUNT)
            {
                data.Clear();
                return;
            }
            data.Clear();
            triggerData.Enqueue(data);
        }
        public static void PushTriggerData(List<TriggerData> datas)
        {
#if SERVERMODE
            datas.Clear();
            return;
#endif
            foreach(TriggerData data in datas)
            {
                PushTriggerData(data);
            }
            datas.Clear();
        }
        //TriggerData end ------------------------

        //AttackSingCommand ------------------------
        private static Queue<AttackSingCommand> attackSingCommandData = new Queue<AttackSingCommand>(INIT_COUNT);
        public static AttackSingCommand GetAttackSingCommand()
        {
#if SERVERMODE
            return new AttackSingCommand();
#endif
            if(attackSingCommandData.Count == 0)
                return new AttackSingCommand();
            return attackSingCommandData.Dequeue();
        }

        public static void PushAttackSingCommand(AttackSingCommand attackSing)
        {
#if SERVERMODE
            attackSing.Clear();
            return;
#endif
            if(attackSingCommandData.Count > MAX_COUNT)
            {
                attackSing.Clear();
                return;
            }
            attackSing.Clear();
            attackSingCommandData.Enqueue(attackSing);
        }
        //AttackSingCommand end---------------------

        //HurtCommand ------------------------
        private static Queue<HurtCommand> hurtCommandData = new Queue<HurtCommand>(INIT_COUNT);
        public static HurtCommand GetHurtCommand()
        {
#if SERVERMODE
            return new HurtCommand();
#endif
            if(hurtCommandData.Count == 0)
                return new HurtCommand();
            return hurtCommandData.Dequeue();
        }
        public static void PushHurtCommand(HurtCommand hurtCommand)
        {
#if SERVERMODE
            hurtCommand.Clear();
            return;
#endif
            if(hurtCommandData.Count > MAX_COUNT)
            {
                hurtCommand.Clear();
                return;
            }
            hurtCommand.Clear();
            hurtCommandData.Enqueue(hurtCommand);
        }
        //HurtCommand end---------------------

        //SpecialTagCommand ------------------------
        private static Queue<SpecialTagCommand> specialCommandData = new Queue<SpecialTagCommand>(INIT_COUNT);
        public static SpecialTagCommand GetSpecialTagCommand()
        {
#if SERVERMODE
            return new SpecialTagCommand();
#endif
            if(specialCommandData.Count == 0)
                return new SpecialTagCommand();
            return specialCommandData.Dequeue();
        }
        public static void PushSpecialTagCommand(SpecialTagCommand specialTag)
        {
#if SERVERMODE
            specialTag.Clear();
            return;
#endif
            if(specialCommandData.Count > MAX_COUNT)
            {
                specialTag.Clear();
                return;
            }
            specialTag.Clear();
            specialCommandData.Enqueue(specialTag);
        }
        //SpecialTagCommand end---------------------

        //HealCommand ------------------------
        private static Queue<HealCommand> healCommandData = new Queue<HealCommand>(INIT_COUNT);
        public static HealCommand GetHealCommand()
        {
#if SERVERMODE
            return new HealCommand();
#endif
            if(healCommandData.Count == 0)
                return new HealCommand();
            return healCommandData.Dequeue();
        }

        public static void PsuhHealCommand(HealCommand healCommand)
        {
#if SERVERMODE
            healCommand.Clear();
            return;
#endif
            if(healCommandData.Count > MAX_COUNT)
            {
                healCommand.Clear();
                return;
            }
            healCommand.Clear();
            healCommandData.Enqueue(healCommand);
        }
        //HealCommand end---------------------

        //AttactCommand ----------------------------
        private static Queue<AttactCommand> attackCommandData = new Queue<AttactCommand>(INIT_COUNT);
        public static AttactCommand GetAttackCommandData()
        {
#if SERVERMODE
            return new AttactCommand();
#endif
            if(attackCommandData.Count == 0)
                return new AttactCommand();
            return attackCommandData.Dequeue();
        }
        public static void PushAttactCommand(AttactCommand data)
        {
#if SERVERMODE
            data.Clear();
            return;
#endif
            if(attackCommandData.Count > MAX_COUNT)
            {
                data.Clear();
                return;
            }
            data.Clear();
            attackCommandData.Enqueue(data);
        }
        //AttactCommand end ------------------------

        //PlayEffectCommand ------------------------
        private static Queue<PlayEffectCommand> playEffectCommandData = new Queue<PlayEffectCommand>(INIT_COUNT);
        public static PlayEffectCommand GetPlayEffectCommand()
        {
#if SERVERMODE
            return new PlayEffectCommand();
#endif
            if(playEffectCommandData.Count == 0)
                return new PlayEffectCommand();
            return playEffectCommandData.Dequeue();
        }

        public static void PushPlayEffectCommand(PlayEffectCommand playEffectCommand)
        {
#if SERVERMODE
            playEffectCommand.Clear();
            return;
#endif
            if(playEffectCommandData.Count > MAX_COUNT)
            {
                playEffectCommand.Clear();
                return;
            }
            playEffectCommand.Clear();
            playEffectCommandData.Enqueue(playEffectCommand);
        }
        //PlayEffectCommand end ------------------------

        public static void PushCommand(List<CommandData> commands)
        {
#if SERVERMODE
            commands.Clear();
            return;
#endif
            foreach(CommandData command in commands)
            {
                switch(command.CommandType)
                {
                    case COMMAND_TYPE.SKILL_ATTACK:
                        PushAttactCommand(command as AttactCommand);
                        break;
                    case COMMAND_TYPE.SKILL_SING:
                        PushAttackSingCommand(command as AttackSingCommand);
                        break;
                    case COMMAND_TYPE.HURT:
                        PushHurtCommand(command as HurtCommand);
                        break;
                    case COMMAND_TYPE.SPECIAL_TAG:
                        PushSpecialTagCommand(command as SpecialTagCommand);
                        break;
                    case COMMAND_TYPE.HEAL:
                        PsuhHealCommand(command as HealCommand);
                        break;
                    case COMMAND_TYPE.PLAY_EFFECT:
                        PushPlayEffectCommand(command as PlayEffectCommand);
                        break;
                }
            }
            commands.Clear();
        }
    }
}
