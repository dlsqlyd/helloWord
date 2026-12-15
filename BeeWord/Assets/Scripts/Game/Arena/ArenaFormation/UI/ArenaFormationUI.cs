using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System;
using Slot.Data;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
    // 布阵界面数据
    public class FormationUIData
    {
        public FormationUIType FormUIType;
        public ArenaFormModeType FormModeType;
        public FormInfo SelfFormInfo; // 自己的布阵阵容
        public PlayerInfoEntity OtherRoleInfoEntity; // 其他玩家数据
        public Action CloseCallback;
        public int GuildBossDestroyedPart; // 公会boss挑战的伤害部位

        public FormationUIData(FormationUIType uiType, ArenaFormModeType formationMode)
        {
            FormUIType = uiType;
            FormModeType = formationMode;
        }
    }

    public class ArenaFormationUI : ArenaFormationUIBase
    {
        public override bool FullScreen => false;

        public ArenaLeftRoleInfoObj LeftRoleInfoObj;
        public ArenaRightRoleInfoObj RightRoleInfoObj;
        public ArenaFormationObj SelfFormationObj;
        public ArenaFormationObj OtherFormationObj;
        public WorldBossFormationObj WorldBossFormationObj;
        public GuildBossFormationObj GuildBossFormationObj;
        public AdventureFormationObj AdventureFormationObj;
        public CommonConsume2Obj ChallengeConsumeObj;
        public SpriteRenderer BgSpriteRender;

        private readonly int max_hero_skill_count = 3; // 最多选择主动技能数量
        private readonly int max_skill_count = 8; // 最多选择技能数量

        private FormationUIType formUIType;
        private ArenaFormModeType formModeType;
        private Action closeCallback;
        private List<SkillEntity> allSkills;
        private List<SkillEntity> curFactionSkills;

        private List<SkillEntity> curSelectedSkills;

        private SkillFactionType curSkillFactionType; // 当前切换到技能类型

        private FormationUIData formData;

        private int curHeroId = 1; // 当前角色

        public override void Init()
        {
            base.Init();
            SelfFormationObj.SetBaseUI(this);
            OtherFormationObj.SetBaseUI(this);
            SelfFormationObj.Init();
            OtherFormationObj.Init();
            ChallengeConsumeObj.SetBaseUI(this);
            ChallengeConsumeObj.Init();
            WorldBossFormationObj.SetBaseUI(this);
            WorldBossFormationObj.Init();
            GuildBossFormationObj.SetBaseUI(this);
            GuildBossFormationObj.Init();
            AdventureFormationObj.SetBaseUI(this);
            AdventureFormationObj.Init();
            LeftRoleInfoObj.SetBaseUI(this);
            LeftRoleInfoObj.Init();
            RightRoleInfoObj.SetBaseUI(this);
            RightRoleInfoObj.Init();

            if (curSelectedSkills == null) curSelectedSkills = new List<SkillEntity>();
            else curSelectedSkills.Clear();

            AdaptUI();
        }

        private void AdaptUI()
        {
            var scrollRect = e_skillScroll.GetComponent<ScrollRect>();
            var rectScroll = e_skillScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        public override void Refresh()
        {
            formData = (FormationUIData)uiParams[0];
            BgSpriteRender.sortingOrder = BaseCanvas.sortingOrder;
            formUIType = formData.FormUIType;
            formModeType = formData.FormModeType;
            closeCallback = formData.CloseCallback;
            curHeroId = DataCenter.RoleData.CurHeroId;

            e_fullBlockGo.SetActive(false);

            RefershLanguage();
            InitSelectedSkills();
            InitFormations();
            allSkills = DataCenter.SkillData.GetAllLearnSkill(curHeroId);
            SortSkills(allSkills);
            OnChangeSkillFactionType(SkillFactionType.All, e_skillAllBtn); // 默认选择所有的技能
        }

        private void RefershLanguage()
        {
            e_skillListTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips6);
            e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText15);
            e_skillAllTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips7);
            e_saveBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText19);
            e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChallenge);
            e_challengeCostBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChallenge);
        }

        private void InitSelectedSkills()
        {
            curSelectedSkills.Clear();
            var selfFormInfo = formData.SelfFormInfo;
            if (selfFormInfo == null) return;
            var skillIds = selfFormInfo.SkillIds;
            for (int i = 0; i < skillIds.Count; i++)
            {
                int skillId = skillIds[i];
                var skill = DataCenter.SkillData.GetSkillEntity(skillId);
                curSelectedSkills.Add(skill);
            }
        }

        private void SortSkills(List<SkillEntity> allSkills)
        {
            allSkills.Sort((a, b) =>
            {
                int aHeroId = a.skillGrowCfg.HeroId;
                int bHeroId = b.skillGrowCfg.HeroId;
                if (aHeroId != bHeroId) return bHeroId.CompareTo(aHeroId); // 主动技能在前，被动技能在后

                int aQlt = a.skillGrowCfg.Qlt;
                int bQlt = b.skillGrowCfg.Qlt;
                if (aQlt != bQlt) return bQlt.CompareTo(aQlt);

                int aGroup = a.skillGrowCfg.Group;
                int bGroup = b.skillGrowCfg.Group;
                if (aGroup != bGroup) return aGroup.CompareTo(bGroup);

                return b.SkillGrowId.CompareTo(a.SkillGrowId);
            });
        }

        private void ChangeSkillFactionType(SkillFactionType factionType, UIClickEvent btn)
        {
            if (curSkillFactionType == factionType) return;
            OnChangeSkillFactionType(factionType, btn);
        }

        private void OnChangeSkillFactionType(SkillFactionType factionType, UIClickEvent btn)
        {
            curSkillFactionType = factionType;
            curFactionSkills = allSkills.FindAll(s => factionType == SkillFactionType.All || s.skillGrowCfg.Group == (int)factionType);
            e_skillScroll.RefillCells(curFactionSkills.Count);
            RefreshTabSelectMark(btn);
            RefreshBtns();
        }

        private void RefreshTabSelectMark(UIClickEvent btn)
        {
            e_skillSelectImg.transform.SetParent(btn.transform, false);
            e_skillSelectImg.transform.localScale = Vector3.one;
            e_skillSelectImg.transform.localPosition = Vector3.zero;
        }

        private void RefreshBtns()
        {
            bool showGrey = curSelectedSkills.Count == 0;
            e_challengeBtn.gameObject.SetActive(false);
            e_saveBtn.gameObject.SetActive(false);

            if (formUIType == FormationUIType.Arena)
            {
                e_challengeBtn.gameObject.SetActive(formModeType == ArenaFormModeType.ATK_Mode);
                e_saveBtn.gameObject.SetActive(formModeType == ArenaFormModeType.DEF_Mode);

                GameUtils.SetGrey(e_saveBtn.transform, showGrey);
                GameUtils.SetGreyText(e_saveBtnTxt, showGrey);
                GameUtils.SetGrey(e_challengeBtn.transform, showGrey);
                GameUtils.SetGreyText(e_challengeBtnTxt, showGrey);

                int maxFreeTimes = DataCenter.ArenaData.MaxFreeTimes;
                long ticketNum = DataCenter.ArenaData.Ticket;

                bool haveFreeTime = DataCenter.ArenaData.FreeTimes < maxFreeTimes;
                e_challengeCostGo.SetActive(!haveFreeTime);
                e_challengeBtnTxt.gameObject.SetActive(haveFreeTime);
                if (!haveFreeTime)
                {
                    ChallengeConsumeObj.Refresh(ItemConst.ArenaTicket, 1, true, true);
                }
            }
            else if (formUIType == FormationUIType.WorldBoss)
            {
                e_challengeBtn.gameObject.SetActive(true);
                e_challengeCostGo.SetActive(false);
                e_challengeBtnTxt.gameObject.SetActive(true);
                GameUtils.SetGrey(e_challengeBtn.transform, showGrey);
                GameUtils.SetGreyText(e_challengeBtnTxt, showGrey);
            }
            else if (formUIType == FormationUIType.GuildBoss)
            {
                e_challengeBtn.gameObject.SetActive(true);
                e_challengeCostGo.SetActive(false);
                e_challengeBtnTxt.gameObject.SetActive(true);
                GameUtils.SetGrey(e_challengeBtn.transform, showGrey);
                GameUtils.SetGreyText(e_challengeBtnTxt, showGrey);
            }
            else if (formUIType == FormationUIType.Adventure)
            {
                e_challengeBtn.gameObject.SetActive(true);
                e_challengeCostGo.SetActive(false);
                e_challengeBtnTxt.gameObject.SetActive(true);
                GameUtils.SetGrey(e_challengeBtn.transform, showGrey);
                GameUtils.SetGreyText(e_challengeBtnTxt, showGrey);
            }
        }

        private void InitFormations()
        {
            SelfFormationObj.Refresh(curHeroId, curSelectedSkills);
            LeftRoleInfoObj.Refresh();
            SelfFormationObj.gameObject.SetActive(true);
            LeftRoleInfoObj.gameObject.SetActive(true);
            OtherFormationObj.gameObject.SetActive(false);
            WorldBossFormationObj.gameObject.SetActive(false);
            GuildBossFormationObj.gameObject.SetActive(false);
            AdventureFormationObj.gameObject.SetActive(false);
            RightRoleInfoObj.gameObject.SetActive(false);

            if (formUIType == FormationUIType.Arena)
            {
                GameUtils.SetChapterImage(BgSpriteRender, BGame.Battle.BattleMode.ArenaSingle);
                var otherRoleInfo = formData.OtherRoleInfoEntity;
                if (otherRoleInfo != null)
                {
                    OtherFormationObj.gameObject.SetActive(true);
                    RightRoleInfoObj.gameObject.SetActive(true);
                    OtherFormationObj.Refresh(otherRoleInfo);
                    RightRoleInfoObj.Refresh(otherRoleInfo);
                }
            }
            else if (formUIType == FormationUIType.WorldBoss)
            {
                GameUtils.SetChapterImage(BgSpriteRender, BGame.Battle.BattleMode.WorldBoss);
                WorldBossFormationObj.gameObject.SetActive(true);
                WorldBossFormationObj.Refresh();
            }
            else if (formUIType == FormationUIType.GuildBoss)
            {
                GameUtils.SetChapterImage(BgSpriteRender, BGame.Battle.BattleMode.GuildBoss);
                GuildBossFormationObj.gameObject.SetActive(true);
                GuildBossFormationObj.Refresh(formData.GuildBossDestroyedPart);
            }
            else if (formUIType == FormationUIType.Adventure)
            {
                GameUtils.SetChapterImage(BgSpriteRender, BGame.Battle.BattleMode.PVELineMain);
                AdventureFormationObj.gameObject.SetActive(true);
                AdventureFormationObj.Refresh();
            }
        }

        // 选择技能
        private void OnClickSkill(ArenaFormationUICell cell)
        {
            int idx = cell.dataIndex;
            var skill = curFactionSkills[idx];
            bool selected = curSelectedSkills.Contains(skill);
            if (selected)
            {
                curSelectedSkills.Remove(skill);
                cell.Select(false);
                SelfFormationObj.RefreshSkills(curSelectedSkills, false);
                RefreshBtns();
                return;
            }

            //// 每个类型技能最多只能使用6个，超过就不再允许继续选择了
            //int addNum = SelfFormationObj.GetActivedSkillCount(skill.skillGrowCfg.Group);
            //if (addNum >= max_skill_faction_count)
            //{
            //    GameUtils.ShowToast(ConfigCenter.GetGlobalString($"TODO:相同类型技能最多选择{max_skill_faction_count}个"));
            //    return;
            //}

            int count = curSelectedSkills.Count;
            // 最多选择8个技能
            if (count == max_skill_count)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText89));
                return;
            }

            // 判断是否还有空槽位
            bool haveEmptySlot = SelfFormationObj.CheckHaveEmptySlot(true);
            if (!haveEmptySlot)
            {
                return;
            }

            // 如果已经选了3个主动技能，点击主动技能时提示“只能选择3个主动技能”
            int heroSkillCount = 0;
            for (int i = 0; i < curSelectedSkills.Count; i++)
            {
                var s = curSelectedSkills[i];
                if (s.skillGrowCfg.HeroId > 0) heroSkillCount++;
            }

            if (skill.skillGrowCfg.HeroId > 0 && heroSkillCount == max_hero_skill_count)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips17));
                return;
            }

            curSelectedSkills.Add(skill);
            cell.Select(true);
            SelfFormationObj.RefreshSkills(curSelectedSkills, false);
            SelfFormationObj.ShowTypeEffect(skill.skillGrowCfg.Group);
            RefreshBtns();
        }

        protected override void OnSkillScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ArenaFormationUICell;
            cell.SetParentUI(this);
            cell.Init();
            cell.InitBtnClickListener(OnClickSkill);
        }

        protected override void OnSkillScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ArenaFormationUICell;
            var skill = curFactionSkills[idx];
            bool selected = curSelectedSkills.Contains(skill);
            cell.Refresh(skill, selected);
        }

        protected override void OnSkillAllBtn()
        {
            ChangeSkillFactionType(SkillFactionType.All, e_skillAllBtn);
        }

        protected override void OnSkill1Btn()
        {
            ChangeSkillFactionType(SkillFactionType.Greed, e_skill1Btn);
        }

        protected override void OnSkill2Btn()
        {
            ChangeSkillFactionType(SkillFactionType.Rage, e_skill2Btn);
        }

        protected override void OnSkill3Btn()
        {
            ChangeSkillFactionType(SkillFactionType.Arrogance, e_skill3Btn);
        }

        protected override void OnSkill4Btn()
        {
            ChangeSkillFactionType(SkillFactionType.Jealousy, e_skill4Btn);
        }

        protected override void OnSkill5Btn()
        {
            ChangeSkillFactionType(SkillFactionType.BingeEating, e_skill5Btn);
        }

        protected override void OnSaveBtn()
        {
            // 保存阵容
            int selectCount = curSelectedSkills.Count;
            if (selectCount == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips8));
                return;
            }

            int heroSkillCount = 0;
            List<int> skillIds = new List<int>();
            for (int i = 0; i < curSelectedSkills.Count; i++)
            {
                var skill = curSelectedSkills[i];
                if (skill.skillGrowCfg.HeroId > 0) heroSkillCount++;
                skillIds.Add(skill.SkillGrowId);
            }

            if (heroSkillCount < 1) // 至少选择一个主动技能
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonTips1));
                return;
            }

            // 判断是否还有空槽位
            bool haveEmptySlot = SelfFormationObj.CheckHaveEmptySlot(false);
            if (haveEmptySlot)
            {
                var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
                tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips50);
                tipsData.TipsType = CommonTipsType.NormalTip;
                CommonPopUIController.Instance.OpenSecondTips(tipsData);
                tipsData.OkCallBack = () =>
                {
                    // 保存阵容
                    ArenaController.Instance.SendReqSetDefForm(curHeroId, skillIds);
                };
                return;
            }


            //if (heroSkillCount < max_hero_skill_count) // 主动技能选择少于3个
            //{
            //    var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
            //    tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips10);
            //    tipsData.TipsType = CommonTipsType.NormalTip;
            //    CommonPopUIController.Instance.OpenSecondTips(tipsData);
            //    tipsData.OkCallBack = () =>
            //    {
            //        // 保存阵容
            //        ArenaController.Instance.SendReqSetDefForm(curHeroId, skillIds);
            //    };
            //    return;
            //}

            ArenaController.Instance.SendReqSetDefForm(curHeroId, skillIds);
        }

        protected override void OnChallengeBtn()
        {
            int chooseCount = curSelectedSkills.Count;
            if (chooseCount == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips8));
                return;
            }

            int heroSkillCount = 0;
            List<int> skillIds = new List<int>();
            FormInfo form = new FormInfo();
            form.LeaderId = curHeroId;
            for (int i = 0; i < curSelectedSkills.Count; i++)
            {
                var skill = curSelectedSkills[i];
                form.SkillIds.Add(skill.SkillGrowId);
                skillIds.Add(skill.SkillGrowId);
                if (skill.skillGrowCfg.HeroId > 0) heroSkillCount++;
            }

            if (heroSkillCount < 1) // 至少选择一个主动技能
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonTips1));
                return;
            }

            // 判断是否还有空槽位
            bool haveEmptySlot = SelfFormationObj.CheckHaveEmptySlot(false);
            if (haveEmptySlot)
            {
                var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
                tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips50);
                tipsData.TipsType = CommonTipsType.NormalTip;
                CommonPopUIController.Instance.OpenSecondTips(tipsData);
                tipsData.OkCallBack = () =>
                {
                    OnChallenge(form, skillIds);
                };
                return;
            }

            OnChallenge(form, skillIds);
        }

        private void OnChallenge(FormInfo form, List<int> skillIds)
        {
            if (formUIType == FormationUIType.Arena) // 竞技场
            {
                ArenaController.Instance.SendFightOneSingleArena(formData.OtherRoleInfoEntity.roleId, form);
            }
            else if (formUIType == FormationUIType.WorldBoss) // 世界boss
            {
                WorldBossController.Instance.SetWorldBossAtkForm(curHeroId, skillIds);
                int remainFreeTimes = DataCenter.WorldBossData.GetRemainFreeChallengeTime();
                WorldBossController.Instance.SendWorldBossChallenge(remainFreeTimes > 0 ? 1 : 2, form);
            }
            else if (formUIType == FormationUIType.GuildBoss) // 联盟boss
            {
                GuildController.Instance.SetBossAtkForm(curHeroId, skillIds);
                bool isUseAd = DataCenter.GuildData.BossFreeChallenge >= DataCenter.GuildData.GuildBossTimesFree;
                GuildController.Instance.SendGuildBossChallenge(isUseAd, form, formData.GuildBossDestroyedPart);
            }
            else if (formUIType == FormationUIType.Adventure) // 主线冒险
            {
                AdventureController.Instance.SetAtkForm(curHeroId, skillIds);

                // 进入冒险关卡, 是否需要走进门的动画？
                // GameEvent.BattleContainer.TriggerEvent(BattleEventType.OpenTransDoor);
                //e_fullBlockGo.SetActive(true);
                var atkForm = AdventureController.Instance.GetAtkForm(DataCenter.RoleData.CurHeroId);
                AdventureController.Instance.SendReqChallengeMainLevel(DataCenter.AdventureData.CurLevel, atkForm);
            }
        }

        public override void OnClose()
        {
            base.OnClose();
            closeCallback?.Invoke();
            e_fullBlockGo.SetActive(false);
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            ChallengeConsumeObj.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSetDefForm, HandleSetDefForm);
        }

        public override void RemoveEventListener()
        {
            ChallengeConsumeObj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSetDefForm, HandleSetDefForm);
        }

        private void HandleSetDefForm(IMessage message)
        {
            var data = message as RspSetDefForm;
            if (data.Status != 0) return;

            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips9));

            // 判断是否需要回到竞技场主界面
            CloseUI();
            ArenaController.Instance.OpenArenaMainUI();
        }
    }
}
