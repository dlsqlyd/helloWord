using System;
using System.Collections.Generic; 
using BGame.Battle;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;

namespace Slot.Game
{
    //战斗龙魂技能的控制器
    public class BattleControllerSoulGear : BaseController<BattleControllerSoulGear>
    {
        //注意由于这个字典是复用的，所以在用之前一定要调用,RemoveAllSoulGearId确保龙魂数据移除干净
        private Dictionary<int,List<int>> soulGearSkillIds = new Dictionary<int, List<int>>();
        //注意由于这个字典是复用的，所以在用之前一定要调用,RemoveAllSoulGearId确保龙魂数据移除干净
        private List<int> soulGearSkillDatas = new List<int>();              //词条附带的被动技能

        //注意由于这个字典是复用的，所以在用之前一定要调用,RemoveAllSoulGearId确保数据移除干净
        private Dictionary<int, List<int>> gemAmuletSkillIds = new Dictionary<int, List<int>>();
        private List<int> gemAmuletSkillDatas = new List<int>();              //词条附带的被动技能

        public override void InitController()
        { 
        }

        public override void ClearController()
        {
            soulGearSkillIds.Clear();
            soulGearSkillDatas.Clear();

            gemAmuletSkillIds.Clear();
            gemAmuletSkillDatas.Clear();
        }

        public void AddSoulGearId(int id)
        {
            //规则就是id/100获得技能组id
            int skillGroupId = id / 100;
            if(!soulGearSkillIds.TryGetValue(skillGroupId,out List<int> datas))
            {
                datas = new List<int>();
                soulGearSkillIds.Add(skillGroupId, datas);
            }
            SoulGearSkillCfg soulGearSkill = ConfigCenter.SoulGearSkillCfgColl.GetDataById(id);
            if (soulGearSkill.PassiveSkills != null)
                soulGearSkillDatas.AddRange(soulGearSkill.PassiveSkills);
            datas.Add(id);
        }

        //移除所有龙魂
        public void RemoveAllSoulGearId(EntityBase entity)
        {
            soulGearSkillIds.Clear();
            soulGearSkillDatas.Clear();
        }

        // 添加宝石护符技能
        public void AddGemAmuletSkill(int id)
        {
            //规则就是id/100获得技能组id
            int skillGroupId = id / 100;
            if (!gemAmuletSkillIds.TryGetValue(skillGroupId, out List<int> datas))
            {
                datas = new List<int>();
                gemAmuletSkillIds.Add(skillGroupId, datas);
            }
            SoulGearSkillCfg soulGearSkill = ConfigCenter.SoulGearSkillCfgColl.GetDataById(id);
            if (soulGearSkill.PassiveSkills != null)
                gemAmuletSkillDatas.AddRange(soulGearSkill.PassiveSkills);
            datas.Add(id);
        }

        // 移除宝石护符技能
        public void RemoveGemAmuletSkill(EntityBase entity) 
        {
            gemAmuletSkillIds.Clear();
            gemAmuletSkillDatas.Clear();
        }

        //获取魂装的技能Id
        private bool TryGetSoulGearSkillIdFromSkillGroupId(int skillGroupId,out List<int> cfgIds)
        {
            return soulGearSkillIds.TryGetValue(skillGroupId,out cfgIds);
        }

        //获取宝石护符的技能Id
        private bool TryGetGemAmuletSkillIdFromSkillGroupId(int skillGroupId, out List<int> cfgIds)
        {
            return gemAmuletSkillIds.TryGetValue(skillGroupId, out cfgIds);
        }


        //最终同步数据
        public void SyncHeroSkill(EntityBase entity)
        {
         /*   if (FunctionOpenController.Instance.IsUnlock(FunctionType.SoulGear, false))
            {
                SyncSoulGearSkill(entity);
            }

            if (FunctionOpenController.Instance.IsUnlock(FunctionType.Gemstone, false))
            {
                SyncGemAmuletSkill(entity);
            }*/
        }

        private void SyncSoulGearSkill(EntityBase entity)
        {

        }

        private void SyncGemAmuletSkill(EntityBase entity)
        {
            
        }

        //同步魂装基础技能数据
        private void SyncSoulGearBaseSkill(EntityBase entity)
        {
            if (!BattleUtils.IsLifeBodyEx(entity))
                return;

        }

        //同步宝石护符基础技能数据
        private void SyncGemAmuletBaseSkill(EntityBase entity)
        {
            if (!BattleUtils.IsLifeBodyEx(entity))
                return;
            //能量减少直接处理
        }


        //技能基础值改变
        private void BaseValChange(MapList<int,SkillData> skills, MapList<int, List<SoulGearSkillData>> dataDic)
        {
            foreach (int skillId in skills.Keys)
            {
                SkillData skillData = skills[skillId];
                if (!dataDic.TryGetValue(skillData.SkillGroupId, out List<SoulGearSkillData> skillDatas))
                    continue;
                for (int i = 0; i < skillDatas.Count; i++)
                {
                    SoulGearSkillData soulGearSkill = skillDatas[i];
                    if (soulGearSkill.SkillCD != 0)
                        skillData.SkillCD = skillData.SkillCD + soulGearSkill.SkillCD;
                }
            }
        }

        //龙魂恢复HP系数实现
        public int GetRecoverHPEffect(int buffId, int effect, List<SoulGearSkillData> soulGearDatas, List<SoulGearSkillData> gemAmuletSkillDatas)
        {
            int addVal = 0;
            int addValPer = 0;
            for (int i = 0; i < soulGearDatas?.Count; i++)
            {
                SoulGearSkillData soulGear = soulGearDatas[i];
                if (soulGear.BuffRecoverHPEffect == null || !soulGear.IsHaveBuff(buffId))
                    continue;
                int type = soulGear.BuffRecoverHPEffect[0];
                if (type == 1)
                    addVal += soulGear.BuffRecoverHPEffect[1];
                else
                    addValPer += soulGear.BuffRecoverHPEffect[1];
            }

            for (int i = 0; i < gemAmuletSkillDatas?.Count; i++)
            {
                SoulGearSkillData soulGear = gemAmuletSkillDatas[i];
                if (soulGear.BuffRecoverHPEffect == null || !soulGear.IsHaveBuff(buffId))
                    continue;
                int type = soulGear.BuffRecoverHPEffect[0];
                if (type == 1)
                    addVal += soulGear.BuffRecoverHPEffect[1];
                else
                    addValPer += soulGear.BuffRecoverHPEffect[1];
            }

            effect = (int)(effect * (1f + addValPer / 1000f) + addVal);
            return effect;
        }

        //龙魂buff伤害处理
        public int GetBuffHurtEffect(int buffId, int effect, List<SoulGearSkillData> soulGearDatas, List<SoulGearSkillData> gemAmuletSkillDatas)
        {
            int addVal = 0;
            int addValPer = 0;
            for (int i = 0; i < soulGearDatas?.Count; i++)
            {
                SoulGearSkillData soulGear = soulGearDatas[i];
                if (soulGear.BuffHurtEffect == null || !soulGear.IsHaveBuff(buffId))
                    continue;
                int type = soulGear.BuffHurtEffect[0];
                if (type == 1)
                    addVal += soulGear.BuffHurtEffect[1];
                else
                    addValPer += soulGear.BuffHurtEffect[1];
            }

            for (int i = 0; i < gemAmuletSkillDatas?.Count; i++)
            {
                SoulGearSkillData soulGear = gemAmuletSkillDatas[i];
                if (soulGear.BuffHurtEffect == null || !soulGear.IsHaveBuff(buffId))
                    continue;
                int type = soulGear.BuffHurtEffect[0];
                if (type == 1)
                    addVal += soulGear.BuffHurtEffect[1];
                else
                    addValPer += soulGear.BuffHurtEffect[1];
            }

            effect = (int)(effect * (1f + addValPer / 1000f) + addVal);
            return effect;
        }

        //龙魂护盾处理
        public long GetBuffShieldVal(int buffId, long val, List<SoulGearSkillData> soulGearDatas, List<SoulGearSkillData> gemAmuletSkillDatas)
        {
            int addVal = 0;
            int addValPer = 0;
            for (int i = 0; i < soulGearDatas?.Count; i++)
            {
                SoulGearSkillData soulGear = soulGearDatas[i];
                if (soulGear.BuffShieldVal == null || !soulGear.IsHaveBuff(buffId))
                    continue;
                int type = soulGear.BuffShieldVal[0];
                if (type == 1)
                    addVal += soulGear.BuffShieldVal[1];
                else
                    addValPer += soulGear.BuffShieldVal[1];
            }

            for (int i = 0; i < gemAmuletSkillDatas?.Count; i++)
            {
                SoulGearSkillData soulGear = gemAmuletSkillDatas[i];
                if (soulGear.BuffShieldVal == null || !soulGear.IsHaveBuff(buffId))
                    continue;
                int type = soulGear.BuffShieldVal[0];
                if (type == 1)
                    addVal += soulGear.BuffShieldVal[1];
                else
                    addValPer += soulGear.BuffShieldVal[1];
            }


            val = (long)(val * (1f + addValPer / 1000f) + addVal);
            return val;
        }

        //获取buff延时处理
        public long GetBuffDuration(int buffId, long effect, List<SoulGearSkillData> soulGearDatas, List<SoulGearSkillData> gemAmuletSkillDatas)
        {
            long addVal = 0;
            long addValPer = 0;
            for (int i = 0; i < soulGearDatas?.Count; i++)
            {
                SoulGearSkillData soulGear = soulGearDatas[i];
                if (soulGear.BuffDuration == null || !soulGear.IsHaveBuff(buffId))
                    continue;
                int type = soulGear.BuffDuration[0];
                if (type == 1)
                    addVal += soulGear.BuffDuration[1];
                else
                    addValPer += soulGear.BuffDuration[1];
            }

            for (int i = 0; i < gemAmuletSkillDatas?.Count; i++)
            {
                SoulGearSkillData soulGear = gemAmuletSkillDatas[i];
                if (soulGear.BuffDuration == null || !soulGear.IsHaveBuff(buffId))
                    continue;
                int type = soulGear.BuffDuration[0];
                if (type == 1)
                    addVal += soulGear.BuffDuration[1];
                else
                    addValPer += soulGear.BuffDuration[1];
            }

            effect = (long)(effect * (1f + addValPer / 1000f) + addVal);
            return effect;
        }
    }
}
