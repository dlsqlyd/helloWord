using System;
using BGame.Battle;
using Slot.Config;
using SP.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Slot.Game
{
    public class BattleSkillStatusObj : BattleSkillStatusObjBase, IPointerClickHandler
    {
        public Image skillBgImg;
        // 手动施法重试的最短逻辑时间间隔
        private const long CastTryIntervalMs = 100;

        // 当前状态格绑定的英雄实体
        private EntityBase _hero;
        // 当前英雄的实体ID
        private int _heroId;
        // 当前英雄合成配置ID
        private int _heroMergeId;
        // 当前显示的主动技能
        private SkillData _activeSkill;
        // 当前显示的主动技能配置ID
        private int _skillId;
        // 上一次写入的剩余冷却秒数
        private long _displayedCdSeconds = -1;
        // 上一次请求的技能背景 避免逐帧重复加载
        private string _skillBgSpriteName;
        // 点击后等待公共CD或受控状态结束的施法意图
        private bool _castPending;
        // 上一次提交技能指令的逻辑时间
        private long _lastCastTryTime = -CastTryIntervalMs;

        public override void Init()
        {
            base.Init();
            if (skillBgImg == null || baseUI == null)
                Debug.LogError("战斗技能状态背景初始化失败 缺少skillBgImg或BaseUI", this);
            ClearHero();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData == null || eventData.button != PointerEventData.InputButton.Left ||
                !gameObject.activeInHierarchy || _castPending)
                return;

            EntityWorld world = _hero?.World as EntityWorld;
            if (!IsSkillReady(world))
                return;

            if (!SkillUtils.HasSkillTarget(_hero, _skillId))
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3CodeText11));
                return;
            }

            // 点击只记录意图 公共CD或受控状态结束后再提交确定性输入
            _castPending = true;
            TryCastSkill(world);
        }

        public override void OnHide()
        {
            _castPending = false;
            base.OnHide();
        }

        // 顶栏按上阵站位绑定英雄 空站位传入null
        public void SetHero(EntityBase hero)
        {
            if (hero == null || hero.CampComponent == null || hero.CampComponent.IsCopy ||
                hero.HeroComponent == null ||
                !BattleUtils.IsLifeBodyEx(hero))
            {
                ClearHero();
                return;
            }

            int heroMergeId = hero.CampComponent.CfgId * 100 + hero.HeroComponent.Quality;
            if (!ReferenceEquals(_hero, hero) || _heroMergeId != heroMergeId)
            {
                HeroMergeCfg cfg = ConfigCenter.HeroMergeCfgColl?.GetDataById(heroMergeId);
                if (cfg == null || string.IsNullOrEmpty(cfg.Head) || baseUI == null)
                {
                    Debug.LogError($"战斗状态英雄头像配置无效 HeroMergeId={heroMergeId}", this);
                    ClearHero();
                    return;
                }

                _hero = hero;
                _heroId = hero.ID;
                _heroMergeId = heroMergeId;
                baseUI.SetImageSprite(e_headImg, GameConst.IconHeadPath, cfg.Head);
            }

            RefreshActiveSkill(hero.SkillComponent);
            RefreshCooldown(hero.World as EntityWorld);
        }

        // 跟随战斗逻辑时间刷新主动技能自身的冷却
        public void RefreshCooldown(EntityWorld world)
        {
            if (_hero == null)
                return;

            if (world == null || world.Sim == null || world.Sim.IsDisposed ||
                !world.TryGetEntity(_heroId, out EntityBase currentHero) ||
                !ReferenceEquals(currentHero, _hero) || !BattleUtils.IsLifeBodyEx(_hero))
            {
                ClearHero();
                return;
            }

            SkillComponent skillComponent = _hero.SkillComponent;
            if (_activeSkill == null || skillComponent == null ||
                !skillComponent.MainSkills.TryGetValue(_skillId, out SkillData currentSkill) ||
                !ReferenceEquals(currentSkill, _activeSkill))
            {
                if (_activeSkill != null)
                    ClearActiveSkill();
                return;
            }

            if (_castPending)
            {
                if (IsSkillReady(world))
                    TryCastSkill(world);
                else
                    _castPending = false;
            }

            long remaining = _activeSkill.SkillUseCD - world.CurTime;
            if (remaining < 0)
                remaining = 0;

            int skillCd = _activeSkill.SkillCD;
            e_skillProgressImg.fillAmount = skillCd > 0
                ? Mathf.Clamp01((float)remaining / skillCd)
                : 0f;

            long seconds = (remaining + 999L) / 1000L;
            RefreshSkillBackground(IsSkillReady(world));
            if (_displayedCdSeconds == seconds)
                return;

            _displayedCdSeconds = seconds;
            e_cdTxt.text = seconds > 0 ? seconds.ToString() : string.Empty;
            e_vfxGlowRtf.SetActive(seconds <= 0);
        }

        public override void Clear()
        {
            ClearHero();
            base.Clear();
        }

        private bool IsSkillReady(EntityWorld world)
        {
            if (world?.Sim == null || world.Sim.IsDisposed ||
                !ReferenceEquals(BattleDataManager.Instance.GetWorld(), world) ||
                world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue() ||
                world.Sim.SimBattleMode != BattleMode.PVELineMain ||
                _hero == null || !world.TryGetEntity(_heroId, out EntityBase currentHero) ||
                !ReferenceEquals(currentHero, _hero) || !BattleUtils.IsLifeBodyEx(_hero))
                return false;

            SkillComponent skillComponent = _hero.SkillComponent;
            return skillComponent != null && skillComponent.MainSkills != null &&
                   !skillComponent.AutoUse && _activeSkill != null &&
                   skillComponent.MainSkills.TryGetValue(_skillId, out SkillData currentSkill) &&
                   ReferenceEquals(currentSkill, _activeSkill) &&
                   _activeSkill.SkillUseCD <= world.CurTime;
        }

        private void TryCastSkill(EntityWorld world)
        {
            if (!_castPending || !IsSkillReady(world))
            {
                _castPending = false;
                return;
            }

            SkillComponent skillComponent = _hero.SkillComponent;
            StatusComponent statusComponent = _hero.StatusComponent;
            if (statusComponent == null)
            {
                Debug.LogError("战斗状态手动施法失败 英雄缺少StatusComponent", this);
                _castPending = false;
                return;
            }

            if (skillComponent.PublicCD >= world.CurTime ||
                skillComponent.StiffnessTime > world.CurTime ||
                _hero.JumpCastSkillComponent != null || SkillUtils.IsStopAttack(_hero))
                return;

            if (statusComponent.GetHandStatus(HandSpecialTag.BeSprint) ||
                statusComponent.GetHandStatus(HandSpecialTag.BeSnag))
                return;

            if (world.CurTime - _lastCastTryTime < CastTryIntervalMs)
            {
                _castPending = false;
                return;
            }

            if (!SkillUtils.HasSkillTarget(_hero, _skillId))
            {
                _castPending = false;
                return;
            }

            try
            {
                MsgCommandBehaviour behaviour = world.Sim.GetBehaviour<MsgCommandBehaviour>();
                if (behaviour == null)
                {
                    Debug.LogError("战斗状态手动施法失败 找不到MsgCommandBehaviour", this);
                    _castPending = false;
                    return;
                }

                InputData data = new InputData(INPUT_TYPE.SKILL, _heroId, world.FrameCount, behaviour.GetAutoIdx());
                data.SkillId = _skillId;
                behaviour.AddMsgCommand(data);
                _lastCastTryTime = world.CurTime;
                _castPending = false;
            }
            catch (Exception exception)
            {
                _castPending = false;
                Debug.LogException(exception, this);
            }
        }

        private void RefreshActiveSkill(SkillComponent skillComponent)
        {
            SkillData activeSkill = null;
            if (skillComponent != null)
            {
                var mainSkills = skillComponent.MainSkills;
                for (int i = 0; i < mainSkills.Keys.Count; i++)
                {
                    SkillData skill = mainSkills[mainSkills.Keys[i]];
                    if (skill != null && skill.SoltIdx == (int)HeroMergeSkillSlot.ActiveSkill)
                    {
                        activeSkill = skill;
                        break;
                    }
                }
            }

            if (activeSkill == null)
            {
                ClearActiveSkill();
                return;
            }

            int skillId = activeSkill.SkillId;
            if (_skillId != skillId || !ReferenceEquals(_activeSkill, activeSkill))
            {
                SkillCfg skillCfg = ConfigCenter.SkillCfgColl?.GetDataById(skillId);
                if (skillCfg == null || string.IsNullOrEmpty(skillCfg.SkillIcon) || baseUI == null)
                {
                    Debug.LogError($"战斗状态主动技能图标配置无效 SkillId={skillId}", this);
                    ClearActiveSkill();
                    return;
                }

                _activeSkill = activeSkill;
                _skillId = skillId;
                _displayedCdSeconds = -1;
                _castPending = false;
                _lastCastTryTime = -CastTryIntervalMs;
                baseUI.SetImageSprite(e_skillImg, GameConst.IconSkillPath, skillCfg.SkillIcon);
                SetEmptyState(false);
            }
        }

        // 统一切换空状态和技能状态 避免头像与空位显示不一致
        private void SetEmptyState(bool isEmpty)
        {
            RefreshSkillBackground(false);
            e_skillNodeRtf.gameObject.SetActive(!isEmpty);
            if (!isEmpty)
                e_skillImg.gameObject.SetActive(true);
            e_headRtf.gameObject.SetActive(!isEmpty);
            e_emptyRtf.gameObject.SetActive(isEmpty);
            if (!isEmpty)
                return;
            e_skillProgressImg.fillAmount = 0f;
            e_vfxGlowRtf.SetActive(false);
            e_cdTxt.text = string.Empty;
        }

        // 背景跟随技能可用状态 空位和冷却状态使用普通底图
        private void RefreshSkillBackground(bool isReady)
        {
            string spriteName = isReady ? "common_bottom_skill" : "common_bottom_skill_2";
            if (_skillBgSpriteName == spriteName || skillBgImg == null || baseUI == null)
                return;

            try
            {
                baseUI.SetImageSprite(skillBgImg, GameConst.ImageCommonPath, spriteName);
                _skillBgSpriteName = spriteName;
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
            }
        }

        private void ClearActiveSkill()
        {
            _activeSkill = null;
            _skillId = 0;
            _displayedCdSeconds = -1;
            _castPending = false;
            _lastCastTryTime = -CastTryIntervalMs;
            SetEmptyState(true);
        }

        private void ClearHero()
        {
            _hero = null;
            _heroId = 0;
            _heroMergeId = 0;
            ClearActiveSkill();
        }
    }
}
