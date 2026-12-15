using BGame.Battle;
using UnityEngine;
using System;
using System.Collections.Generic;
using Slot.Data;
using Slot.Config;
using SP.Framework;

namespace Slot.Game
{
    public class AdventureEquipSlotObj : AdventureEquipSlotObjBase
    {
        public CommonStarHObj StarObj;
        public UIEffect WearedEquipEffect;
        /* 旧装备槽状态
        public EquipEntity EquipEntity => equipEntity;
        public bool IsUnLock => isUnLock;
        public bool InCd => inCd;
        public bool IsWeard => isWeard;
        public int Slot { get; private set; }
        */
        public List<UIEffect> releaseEffs;
        public Animator releaseAnim;
        /* 旧冒险装备槽的显示、拖拽、点击和技能表现
        private UIEffect curReleaseEff;

        private const float DragMoveTolerance = 5f;
        private EquipEntity equipEntity;
        private bool isWeard;
        private bool isUnLock;
        private bool inCd;
        private SkillData curSkillData;
        private EntityWorld curWorld;
        private EntityBase curHeroEntity;
        private Action<AdventureEquipSlotObj> dragAction;
        private Vector2 pointerDownPosition;

        public override void Init()
        {
            base.Init();
            e_btn.AddTouchEventListener(OnTouch);
        }

        public void SetDragAction(Action<AdventureEquipSlotObj> action)
        {
            dragAction = action;
        }

        public void Refresh(int slot, EquipEntity wearEquip, SkillData skillData, EntityBase heroEntity)
        {
            equipEntity = wearEquip;
            if (equipEntity != null)
            {
                int index = wearEquip.Quality - 1;
                curReleaseEff = index >= releaseEffs.Count ? releaseEffs[releaseEffs.Count - 1] : releaseEffs[index];
            }
            Slot = slot;
            isUnLock = DataCenter.EquipData.IsSlotUnLock(slot);
            e_cdImg.fillAmount = 0;
            isWeard = wearEquip != null;
            e_emptyGo.SetActive(!isWeard && isUnLock);
            e_equipGo.SetActive(isWeard && isUnLock);
            e_maskGo.SetActive(false);
            e_lockedGo.SetActive(!isUnLock);
            e_lightGo.SetActive(false);
            curHeroEntity = heroEntity;
            curSkillData = skillData;
            if (heroEntity != null)
            {
                curWorld = heroEntity.World as EntityWorld;
            }
            
            if (!isUnLock)
            {
                return;
            }

            if (isWeard)
            {
                GameUtils.SetIconQuality(baseUI, e_qualityImg, wearEquip.Quality, false);
                baseUI.SetImageSprite(e_iconImg, GameConst.IconEquipPath, wearEquip.EquipCfg.Icon);
                GameUtils.SetEquipJobImage(baseUI, e_jobImg, wearEquip.Job);
                StarObj.SetStarNum(wearEquip.StageLevel, baseUI);
            }
            Update();
        }

        public void ShowLight()
        {
            e_lightGo.SetActive(true);
        }

        public void HideLight()
        {
            e_lightGo.SetActive(false);
        }

        public void ShowMask()
        {
            e_maskGo.SetActive(true);
        }

        public void HideMask()
        {
            e_maskGo.SetActive(false);
        }

        public void SetDragSourceHidden(bool hidden)
        {
            e_equipGo.SetActive(!hidden && isWeard && isUnLock);
        }

        public void ShowWearEffect()
        {
            WearedEquipEffect.Play();
        }

        private void OnTouch(UITouchEventType eventType, float x, float y)
        {
            if (equipEntity == null) return;

            if (eventType == UITouchEventType.Down)
            {
                pointerDownPosition = new Vector2(x, y);
                return;
            }

            if (eventType != UITouchEventType.Drag) return;

            Vector2 delta = new Vector2(x, y) - pointerDownPosition;
            if (delta.sqrMagnitude <= DragMoveTolerance * DragMoveTolerance) return;

            dragAction?.Invoke(this);
        }

        public void Update()
		{
			if (!isUnLock || !isWeard)
			{
				return;
			}
			if (curSkillData == null || curHeroEntity == null || curWorld == null)
				return;

			long skillCd = curSkillData.SkillUseCD - curWorld.CurTime;
			SkillComponent skillComp = curHeroEntity.SkillComponent;
			if (!BattleUtils.IsLifeBodyEx(curHeroEntity))
				return;
			if (skillComp.World == null)
				return;
			long commonCd = skillComp.PublicCD - skillComp.World.CurTime;

			if (skillCd > commonCd)
			{
				float time = ((skillCd + 500) / 100) / 10f;
				e_cdImg.fillAmount = skillCd * 1f / curSkillData.SkillCD;
				// e_hpProgressNumTxt.text = ((int)Math.Round(skillCd / 1000f)).ToString();
			}
			else
			{
				SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(curSkillData.SkillGroupId);
				e_cdImg.fillAmount = commonCd * 1f / skillCfg.CommonCd;
				// e_hpProgressNumTxt.text = "";
			}
		}

        protected override void OnBtn()
        {
            if (!isUnLock)
            {
                int condition = DataCenter.EquipData.GetSlotUnLockCondition(Slot);
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipment23, $"{condition / 100}-{condition % 100}")); // 解锁提示
                return;
            }

            if (equipEntity == null) return;
            EquipController.Instance.OpenEquipDetailUI(equipEntity, false);
        }
        
         public override void InitEventListener()
        {
            GameEvent.BattleContainer.AddListener<int ,int>(BattleEventType.UseMainSkill, OnUseMainSkill);
           
        }

        public override void RemoveEventListener()
        {
            GameEvent.BattleContainer.RemoveListener<int, int>(BattleEventType.UseMainSkill, OnUseMainSkill);
        }

        private void OnUseMainSkill(int entityId, int skillId)
        {
            if (curSkillData == null)
                return;
            if (curSkillData.SkillId != skillId)
                return;
            releaseAnim.Rebind();
            releaseAnim.enabled = true;
            curReleaseEff.gameObject.SetActive(false);
            curReleaseEff.gameObject.SetActive(true);
        }
        */
    }
}
