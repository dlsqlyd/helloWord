using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using System;

namespace Slot.Game
{
    public class ArenaFormationObj : ArenaFormationObjBase
    {
        public List<ArenaFormationSkillObj> SkillObjs;
        public List<UIEffect> BtnEffectList;
        
        private readonly int ChooseSkillMaxNum = 6; // 技能选择最大数量

        private ArenaFormModeType formType;
        private int roleId;

        private Dictionary<int, int> activedCount;
        private List<SkillEntity> selectedSkills;

        public override void Init()
        {
            base.Init();

            for (int i = 0; i < SkillObjs.Count; i++)
            {
                var skill = SkillObjs[i];
                skill.SetBaseUI(baseUI);
                skill.Init();
                skill.InitLockBtnListener(ClickLockSlot);
            }

            activedCount = new Dictionary<int, int>();
        }

        // 刷新自己
        public void Refresh(int roleId, List<SkillEntity> skills)
        {
            this.roleId = roleId;
            RefreshRoleSpine(1);
            RefreshSkills(skills, false);
        }

        // 刷新别人
        public void Refresh(PlayerInfoEntity playerInfoEntity)
        {
            roleId = playerInfoEntity.roleId;
            RefreshSkills(playerInfoEntity.campDigestDetail.SoloForm, playerInfoEntity.campDigestDetail.Skill);
            RefreshRoleSpine(1);
        }

        public int GetActivedSkillCount(int factionTyp)
        {
            activedCount.TryGetValue(factionTyp, out int count);
            return count;
        }

        private void RefreshRoleSpine(int heroId)
        {
            GameUtils.RemoveAllChildren(e_roleSpineRtf);
            GameUtils.LoadHeroSpine(baseUI, heroId, e_roleSpineRtf, null);
        }

        private void RefreshSkills(FormCamp soloForm, SkillMgr skillMgr)
        {
            var skills = skillMgr.Skills;
            var formSkillIds = soloForm.Form[0].SkillIds;
            List<SkillEntity> skillEnties = new List<SkillEntity>();
            for (int i = 0; i < formSkillIds.Count; i++)
            {
                var skillId = formSkillIds[i];
                if (skills.TryGetValue(skillId, out var skillInfo))
                {
                    var skillEntity = new SkillEntity(skillInfo.Id, skillInfo.Lv, skillInfo.Num);
                    skillEnties.Add(skillEntity);
                }
            }
            RefreshSkills(skillEnties, true);
        }

        public void RefreshSkills(List<SkillEntity> skills, bool forceUnLock)
        {
            selectedSkills = skills;
            activedCount.Clear();
            for (int i = 0; i < SkillObjs.Count; i++)
            {
                var obj = SkillObjs[i];
                var skillEntity = i < skills.Count ? skills[i] : null; 
                obj.Refresh(i, skillEntity, forceUnLock);

                if (skillEntity == null) continue;

                int group = skillEntity.skillGrowCfg.Group;
                if (activedCount.ContainsKey(group)) activedCount[group]++;
                else activedCount.Add(group, 1);
            }

            RefreshActivedGroup();
        }

        // 检测是否还有空槽位
        public bool CheckHaveEmptySlot(bool showLockTips = false)
        {
            int lockCondition = -1;
            bool haveEmpty = false;
            for (int i = 0; i < SkillObjs.Count; i++)
            {
                var skill = SkillObjs[i];
                bool isFilled = skill.Filled;
                if (isFilled) continue;

                bool isUnLock = skill.IsUnLock;
                if (isUnLock)
                {
                    haveEmpty = true;
                }
                else 
                {
                    lockCondition = skill.LockCondition;
                }

                break;
            }

            if (showLockTips)
            {
                ShowLockSlotTips(lockCondition);
            }

            return haveEmpty;
        }

        private void ClickLockSlot()
        {
            int lockCondition = -1;
            for (int i = 0; i < SkillObjs.Count; i++)
            {
                var skill = SkillObjs[i];
                bool isUnLock = skill.IsUnLock;
                if (!isUnLock)
                {
                    lockCondition = skill.LockCondition;
                    break;
                }
            }

            ShowLockSlotTips(lockCondition);
        }

        private void ShowLockSlotTips(int lockCondition)
        {
            if (lockCondition > 0)
            {
                string str = $"{lockCondition / 100}-{lockCondition % 100}";
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips42, str));
            }
        }

        private void RefreshActivedGroup()
        {
            StopTypeEffect();
            SetSkillGroupInfo(SkillFactionType.Greed, e_type1GreyGo, e_type1NumTxt);
            SetSkillGroupInfo(SkillFactionType.Rage, e_type2GreyGo, e_type2NumTxt);
            SetSkillGroupInfo(SkillFactionType.Arrogance, e_type3GreyGo, e_type3NumTxt);
            SetSkillGroupInfo(SkillFactionType.Jealousy, e_type4GreyGo, e_type4NumTxt);
            SetSkillGroupInfo(SkillFactionType.BingeEating, e_type5GreyGo, e_type5NumTxt);
        }

        private void SetSkillGroupInfo(SkillFactionType factionTyp, GameObject greyGo, TextMeshProUGUI typeNumTxt)
        {
            activedCount.TryGetValue((int)factionTyp, out int count);
            greyGo.SetActive(count < 2);
            typeNumTxt.text = $"{count}/{ChooseSkillMaxNum}";
        }

        public void ShowTypeEffect(int group)
        {
            activedCount.TryGetValue(group, out int count);
            if (count > 0 && count % 2 == 0)
            {
                int idx = group - 1;
                var effect = BtnEffectList[idx];
                effect.PlayCustom();
            }
        }

        private void StopTypeEffect()
        {
            for (int i = 0; i < BtnEffectList.Count; i++)
            {
                var e = BtnEffectList[i];
                e.StopCustom();
            }
        }

        private void OnClickType(SkillFactionType factionType)
        {
            activedCount.TryGetValue((int)factionType, out int count);
            BattleUIController.Instance.OpenBattleRelationUI(factionType, false, selectedSkills);
        }

        protected override void OnType1Btn()
        {
            OnClickType(SkillFactionType.Greed);
        }

        protected override void OnType2Btn()
        {
            OnClickType(SkillFactionType.Rage);
        }

        protected override void OnType3Btn()
        {
            OnClickType(SkillFactionType.Arrogance);
        }

        protected override void OnType4Btn()
        {
            OnClickType(SkillFactionType.Jealousy);
        }

        protected override void OnType5Btn()
        {
            OnClickType(SkillFactionType.BingeEating);
        }
    }
}
