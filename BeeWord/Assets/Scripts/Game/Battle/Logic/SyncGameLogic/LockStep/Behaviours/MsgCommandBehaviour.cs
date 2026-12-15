using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;

namespace BGame.Battle
{
    /// <summary>
    /// 根据服务器消息返回的指令 调度执行
    /// </summary>
    ///
    public class MsgCommandBehaviour : ISimulativeBehaviour
    {
        public Simulation Sim {set;get;}
        private List<InputData> MsgCommands = new List<InputData>();
        public List<InputData> RunedCommands = new List<InputData>();
        private int autoIdx = 0;
        
        public int GetAutoIdx()
        {
            return autoIdx++;
        }
        
        public void Start()
        {
        }

        public void Quit()
        {
        }
        

        public void AddMsgCommands(List<InputData> msgs)
        {
            JInt count = msgs.Count;
            for(int i = 0; i < count; i++) 
            {
                MsgCommands.Add(msgs[i]);
            }
        }

        public void AddMsgCommand(InputData msg)
        {
            MsgCommands.Add(msg);
        }
        
        public void AddMsgRunnedCommand(InputData msg)
        {
            RunedCommands.Add(msg);
        }

        public void Update()
        {             
            JInt count = MsgCommands.Count;
            for (int i= 0; i < count ;i++) 
            {
                InputData msg = MsgCommands[i];
                if (msg.FrameIndx <= Sim.GetEntityWorld().FrameCount)
                {
                    RunedCommands.Add(msg);
                    MsgCommands.Remove(msg);
                    DispatchMsgCommand(msg);
                    break;
                }
                // catch(System.Exception e)
                // {
                //     BattleLog.LogError(e.ToString());
                //     DH.Log.ULogClient.ReportError("Customer","战斗错误上报",$"战斗错误上报:DispatchMsgCommand Exception:{e.ToString()}");
                // }
            }

        } 

        /// <summary>
        /// 负责指令的逻辑处理
        /// </summary> 
        public void DispatchMsgCommand(InputData msg)
        {
            EntityWorld world = Sim.GetEntityWorld();
            BattleLog.Log("time:" + world.CurTime + " DispatchMsgCommand InputType:" + msg.InputType + " Idx:" + msg.Idx + " FrameIndx:" + msg.FrameIndx + " skilid: " + msg.SkillId);
            switch (msg.InputType)
            {
                case INPUT_TYPE.MOVE:
                    EntityBase entityBase = world.GetEntity(msg.EntityId);
                    JoyComponent joyComponent = entityBase.JoyComponent;
                    if (joyComponent != null)
                    {
                        joyComponent.JoyDirX = msg.JoyDirX;
                    }
                    break;
                case INPUT_TYPE.SKILL:
                    entityBase = world.GetEntity(msg.EntityId);
                    SkillComponent skillComp = entityBase.SkillComponent;
                    SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(msg.SkillId);
                    SkillUtils.DoAttackSkill(skillComp.World.EntityList, skillComp.Entity, skillCfg, true);
                    skillComp.NextUseSKill = SkillUtils.GetNextUseSkill(skillComp.Entity);
                    if(skillComp.NextUseSKill != 0)
                    {
                        AttackComponent attackComp = skillComp.Entity.AttackComponent;
                        // 技能可能被SkillReplaceMap替换成射程不同的技能 射程要按实际会释放的技能配置刷新
                        SkillCfg nextSkillCfg = SkillUtils.GetNextUseSkillCfg(skillComp.Entity);
                        if (attackComp != null && nextSkillCfg != null)
                        {
                            attackComp.AttackDis = BattleUtils.GridToWorld(nextSkillCfg.AtkDistance + attackComp.OffAtkDis);
                            attackComp.AttackRange = BattleUtils.GridToWorld(nextSkillCfg.AtkRange + attackComp.OffAtkDis);
                        }
                    }
                    break;
                case INPUT_TYPE.AUTOBATTLE: 
                    BattleDataManager.Instance.SetAutoUseSkill(world, msg.IsAuto);
                    break;
                case INPUT_TYPE.ADDSKILL:
                    entityBase = world.GetEntity(msg.EntityId);
                    ReFreshBattleSkill(entityBase, msg.selectSkills, msg.selectBooks);
                    break;
                case INPUT_TYPE.OverGame:
                    world.IsStart = false;
                    // if (!world.IsClient)
                        world.Sim.IsBattleEnd = BattleUtils.GetBoolTrueValue();
                    break;
                case INPUT_TYPE.ADDFORMATIONHERO:
                    //EntityId为站位下标 SkillId为HeroMergeId JoyDirX为星级
                    EntityBase formationHero = BattleUtils.AddFormationHero(world, msg.EntityId, msg.SkillId, msg.JoyDirX);
#if !SERVERMODE
                    // 逻辑帧创建成功后通知表现层刷新技能状态栏
                    if (world.IsClient && formationHero != null)
                    {
                        BGame.Battle.Client.ViewBornManager.Instance.RefreshAdventureFormationSlots();
                        Slot.Game.GameEvent.BattleContainer.TriggerEvent<EntityWorld, int>(Slot.Game.BattleEventType.FormationHeroAdded, world, (int)msg.EntityId);
                    }
#endif
                    break;
                default :
                    break;
            } 
        } 
        
        private void ReFreshBattleSkill(EntityBase entity, InputSkillData[] list, InputBookData[] list2)
        {
            //净化
            SkillUtils.DoCleanSelf(entity);
            //刷新局内技能 (处理升星逻辑)
            List<int> skillLvs = new List<int>();
            for (int i = 0; i < list.Length; i++)
            {
                InputSkillData info = list[i];
                SkillGrowCfg skillGrowCfg = BattleCfgManager.SkillGrowColl.GetDataById(info.GrowId);
                int starLv = info.StarLv;
                SkillCfg skillCfg2 = BattleCfgManager.SkillColl.GetDataBySkillSkillLevel(skillGrowCfg.Skill1, starLv);
                skillLvs.Add(info.GrowId);
            }
            
            SkillUtils.ReDoPackageSkill(entity, skillLvs);
#if !SERVERMODE
            if (entity.World.IsClient)
            {
                Slot.Game.GameEvent.BattleContainer.TriggerEvent(Slot.Game.BattleEventType.SkillSelectDirty);
            }
#endif
            //todo 羁绊重计算 （回收旧数据，添加新数据）
            List<int> tempList = new List<int>();
            for (int i = 0; i < list.Length; i++)
            {
                tempList.Add(list[i].GrowId);
            }

            Dictionary<int, int> dic2 = new Dictionary<int, int>();
            for (int i = 0; i < list2.Length; i++)
            {
                dic2.Add(list2[i].BookId, list2[i].BookLv);
            }
            
            long maxHp = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.Hp);
            long curHp = entity.LifeComponent.LifeHP;
            BuffUtils.AddHP(maxHp - curHp, entity);
            //技能cd 清0
            var keys = entity.SkillComponent.MainSkills.Keys;
            for (int i = 0; i < keys.Count; i++)
            {
                SkillData skillObj = entity.SkillComponent.MainSkills[keys[i]];
                skillObj.SkillUseCD = 0;
            }
            
            Simulation sim = entity.World.Sim;
            MsgCommandBehaviour behaviour = sim.GetBehaviour<MsgCommandBehaviour>();
            InputData data = new InputData(INPUT_TYPE.MOVE, entity.ID, sim.GetEntityWorld().FrameCount, behaviour.GetAutoIdx());
            data.JoyDirX = 0;
            behaviour.AddMsgCommand(data);
        }
    } 
}
