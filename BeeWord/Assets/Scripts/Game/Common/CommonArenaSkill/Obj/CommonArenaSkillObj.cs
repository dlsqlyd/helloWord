#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using BGame.Battle;
using Google.Protobuf;
using Qd.Proto;
using Slot.Data;
using Slot.Config;
using DG.Tweening;
using System;
using SP.Base;

namespace Slot.Game
{
	public class CommonArenaSkillObj : CommonArenaSkillObjBase
	{
        private EntityBase heroEntity => BattleDataManager.Instance.GetWorld().HeroEntity;
        private SkillCfg skillCfg;
        private SkillData SkillData;
        private LifeComponent lifeComponent;
        private int timeSid;

        private bool energyIsEnough;

        public override void Init()
        {
            base.Init();
            var btn = GetComponent<UIClickEvent>();
        }

        public void Refresh(SkillData skillData)
        {
            SkillData = skillData;
            int skillGroupId = SkillData.SkillGroupId;
            // SkillEntity mainSkillData = DataCenter.SkillData.GetMainSkill(skillGroupId);
            // if (mainSkillData == null)
            // {
            //     Debug.LogError("==== refresh skill obj but mainskill is null.  skillGroupId = " + skillGroupId);
            //     return;
            // }
            // skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillGroupId, mainSkillData.GetSkillLv());
            // baseUI.SetImageSprite(e_skillIconImg, GameConst.IconSkillPath, skillCfg.SkillIcon);
            // e_skillLvTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13,  mainSkillData.GetSkillLv());
            e_cdCompleteEffectGo.SetActive(false);
            e_releaseEffectGo.SetActive(false);
        }

        private void Update()
        {
            if (skillCfg == null) return;

            if (lifeComponent == null)
            {
                lifeComponent = heroEntity.LifeComponent;
                return;
            }

            UpdateEnergy();
            UpdateCd();
        }

        private void UpdateCd()
        {
            e_cdCompleteEffectGo.SetActive(false);
            bool isDead = !BattleUtils.IsLifeBody(heroEntity);
            if (isDead) return;

            SkillData skillData = SkillUtils.GetMainSkillData(heroEntity, skillCfg.Id);
            var skillComp = heroEntity.SkillComponent;
            float skillCd = skillData.SkillUseCD - skillComp.World.CurTime;
            var commonCd = skillComp.PublicCD - skillComp.World.CurTime;

            DOTween.Kill(e_commonCdImg);
            bool hasCommonCd = skillCd < commonCd && commonCd > 0;
            e_commonCdImg.gameObject.SetActive(hasCommonCd && skillData != null);
            if (hasCommonCd && skillData != null)
            {

                e_commonCdImg.fillAmount = commonCd / (float)skillCfg.CommonCd;
                e_commonCdImg.DOFillAmount(0, commonCd / 1000f)
                    .OnComplete(() => e_commonCdImg.gameObject.SetActive(false));
            }

            DOTween.Kill(e_cdImg);
            e_cdImg.gameObject.SetActive(skillCd > 0);
            e_cdImg.fillAmount = skillCd / skillCfg.SkillCd[0];
            if (skillCd > 0)
            {
                e_cdTxt.gameObject.SetActive(skillCd > 1000f);
                var tw = e_cdImg.DOFillAmount(0, skillCd / 1000f);
                tw.OnComplete(() =>
                {
                    e_cdImg.gameObject.SetActive(false);
                    e_cdCompleteEffectGo.SetActive(true);
                });
                tw.SetEase(Ease.Linear);
                tw.OnUpdate(() =>
                {
                    skillCd -= Time.deltaTime * 1000;
                    if (skillCd < 1000)
                        e_cdTxt.text = Math.Round((skillCd / 1000), 1).ToString();
                    else
                        e_cdTxt.text = ((int)(skillCd / 1000)).ToString();
                });
            }
        }

        private void UpdateEnergy()
        {
        }


        public void ReleaseSkill()
        {
            e_releaseEffectGo.SetActive(false);
            if (skillCfg == null)
                return;
            // bool isUnlock = DataCenter.SkillData.IsSkillUnLock(skillCfg.Skill);
            // if (!isUnlock)
            // {
            //     //GameUtils.ShowToast(ConfigCenter.GetGlobalString("ConfTips37"));
            //     return;
            // }
            if (!BattleUtils.IsLifeBody(heroEntity))
            {
                //GameUtils.ShowToast(ConfigCenter.GetGlobalString("ConfRuinBoss50"));
                return;
            }

            if (!GameUtils.CheckCanUseSkill(skillCfg.Id))
            {
                return;
            }
            var world = BattleDataManager.Instance.GetWorld();

            if (world == null && !world.IsStart)
                return;
            e_releaseEffectGo.SetActive(true);
            heroEntity.SkillComponent.NextUseSKill = skillCfg.Id;
            AttackComponent attackComponent = heroEntity.AttackComponent;
            attackComponent.IsCanfire = false;
            attackComponent.AttackDis = -1;
            RemoveTimeCD();
            timeSid = RETime.Instance.CreateSchedule(() =>
            {
                if (attackComponent.IsCanfire)
                {
                    SkillUtils.DoAttackSkill(world.EntityList, heroEntity, skillCfg);
                    GameEvent.BattleContainer.TriggerEvent(BattleEventType.SkillRefreshAll);
                    RemoveTimeCD();
                }
            }, 0.1f, true);
        }

        private void RemoveTimeCD()
        {
            if (timeSid > 0)
            {
                RETime.Instance.UnSchedule(timeSid);
            }
        }

        private void OnClickSkill()
        {
            ReleaseSkill();
        }

        private void OnLongClick()
        {
            if (SkillData == null || transform == null)
                return;
        }


        public override void InitEventListener()
        {
            GameEvent.BattleContainer.AddListener(BattleEventType.SkillRefreshAll, OnHandleSkillRefreshAll);
        }

        public override void RemoveEventListener()
        {
            GameEvent.BattleContainer.RemoveListener(BattleEventType.SkillRefreshAll, OnHandleSkillRefreshAll);
        }

     

        private void OnHandleSkillRefreshAll()
        {
            Refresh();
        }

        public override void Clear()
        {
            RemoveTimeCD();
        }
    }
}

#endif  // [disabled]
