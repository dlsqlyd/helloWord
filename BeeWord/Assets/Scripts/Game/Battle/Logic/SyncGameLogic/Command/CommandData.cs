using System;
using System.Collections.Generic;

namespace BGame.Battle
{   
    //一个COMMAND_TYPE对应一个BaseStruct的子类
    public enum COMMAND_TYPE
    {
        DEFAULT = 0,
        SKILL_ATTACK,
        SKILL_SING,
        HURT,
        SPECIAL_TAG,
        HEAL, //回复血量
        PLAY_EFFECT,
    }

    public class CommandData 
    {
        public COMMAND_TYPE CommandType;
        public CommandData(COMMAND_TYPE commandType)
        {
            CommandType = commandType;
        }
    }

    /// <summary>
    /// 攻击-逻辑与ui交互指令
    /// </summary>
    public class AttactCommand : CommandData 
    {
        public AttactCommand() : base(COMMAND_TYPE.SKILL_ATTACK)
        {
        }
        public JInt SkillId;
        public JInt UseEntityId;
        public void Clear()
        {
            SkillId = 0;
            UseEntityId = 0;
        }
    }

    public class AttackSingCommand : CommandData
    {
        public AttackSingCommand() : base(COMMAND_TYPE.SKILL_SING)
        {
        }
        public bool IsBreak;
        public void Clear()
        {
            IsBreak = false;
        }
    }

    public enum HURT_TYPE
    {
        NORMAL = 0,
        CRIT, // 暴击
        MISS, //闪避
        PARRY,//格挡
        BRKL,//破击
        APPEND, 
        ABSORB, //吸收
        DOT,    //dot伤害（包含流血（6）、中毒（4）、点燃（5）、夜蚀（19））
    }
    
    /// <summary>
    /// 受击-逻辑与ui交互指令
    /// </summary>
    public class HurtCommand : CommandData 
    {
        public HurtCommand() : base(COMMAND_TYPE.HURT)
        {
        }

        public JInt AttackEntityId; //攻击方
        public JInt BeAttackedEntityId; //受击方
        public JLong Hp; //减血
        public JLong AppendHurt;//附加伤害
        public HURT_TYPE HurtType;
        public JInt SkillId;
        public JInt BuffId;
        public JInt ExtraNum;

        public void Clear()
        {
            AttackEntityId = 0;
            BeAttackedEntityId = 0;
            Hp = 0;
            AppendHurt = 0;
            HurtType = HURT_TYPE.NORMAL;
            SkillId = 0;
            BuffId = 0;
            ExtraNum = 0;
        }
    }

    public class SpecialTagCommand : CommandData 
    {
        public SpecialTagCommand() : base(COMMAND_TYPE.SPECIAL_TAG)
        {
        }
        public JInt EntityId; // 挂在谁生上
        public JLong StatusFlag; //状态类型
        public void Clear()
        {
            EntityId = 0;
            StatusFlag = 0;
        }
    }

    public class HealCommand : CommandData 
    {
        public HealCommand() : base(COMMAND_TYPE.HEAL)
        {
        }

        public JInt AttackEntityId; //攻击方
        public JLong AddHp; //增血
        public void Clear()
        {
            AttackEntityId = 0;
            AddHp = 0;
        }
    }

    /// <summary>
    /// 通用表现特效命令
    /// </summary>
    public class PlayEffectCommand : CommandData
    {
        // 特效资源名称
        public string EffectName;
        // 特效挂点名称
        public string BindPosition;
        // 延迟播放时间 毫秒
        public int DelayMilliseconds;
        // 特效持续时间 毫秒
        public int DurationMilliseconds;
        // 命令创建时的目标实体ID
        public int TargetEntityId;

        public PlayEffectCommand() : base(COMMAND_TYPE.PLAY_EFFECT)
        {
        }

        public void Clear()
        {
            EffectName = null;
            BindPosition = null;
            DelayMilliseconds = 0;
            DurationMilliseconds = 0;
            TargetEntityId = 0;
        }
    }
}
