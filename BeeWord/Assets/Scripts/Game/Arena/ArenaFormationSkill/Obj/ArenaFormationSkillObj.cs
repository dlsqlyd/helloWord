using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System.Collections.Generic;
using Slot.Config;
using System;
namespace Slot.Game
{
	public class ArenaFormationSkillObj : ArenaFormationSkillObjBase
	{
        public SkillMainUISkillObj SkillObj;
        public int LockCondition => lockCondition;
        public bool IsUnLock => isUnLock;
        public bool Filled => filled;
        private SkillEntity skillEntity;
        private bool isUnLock;
        private List<int> unLockConditions;
        private int lockCondition;
        private bool filled;

        private Action lockBtnCallBack;
        public override void Init()
        {
            base.Init();
            SkillObj.SetBaseUI(baseUI);
            SkillObj.Init();
            SkillObj.e_skillClickBtn.AddClickListener(() =>
            {
                SkillController.Instance.OpenSkillInfoUI(skillEntity, null, null, true);
            });

            unLockConditions = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.SkillUnlockingCondition).ValueList;
        }

        public void InitLockBtnListener(Action callback)
        {
            lockBtnCallBack = callback;
        }

        public void Refresh(int idx, SkillEntity skill, bool forceUnLock)
        {
            skillEntity = skill;
            lockCondition = unLockConditions[idx];
            int nowAdventurePassLevel = DataCenter.AdventureData.PassLevel;
            isUnLock = nowAdventurePassLevel >= lockCondition || forceUnLock;
            e_lockBtn.gameObject.SetActive(!isUnLock);
            e_lockTxt.text = $"{lockCondition / 100}-{lockCondition % 100}";

            e_addIconGo.SetActive(isUnLock);

            filled = skill != null;
            SkillObj.gameObject.SetActive(filled);
            if (filled)
            {
                SkillObj.RefreshContent(skillEntity);
                SkillObj.ShowPreView(false);
            }
        }

        protected override void OnLockBtn()
        {
            if (isUnLock) return;
            lockBtnCallBack?.Invoke();
        }
	}
}
