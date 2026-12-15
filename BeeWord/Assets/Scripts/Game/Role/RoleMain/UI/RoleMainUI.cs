using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
    public class RoleMainUI : RoleMainUIBase
    {
        public RoleTalentMainObj TalentObj;
        public RoleWeaponMainObj WeaponObj;
        public CommonBottomPagesObj BottomPageObj;
        private BottomPageTag bottomPageTag;
        private int subTag;

        public override void Init()
        {
            base.Init();
            BottomPageObj.SetBaseUI(this);
            BottomPageObj.Init();
            TalentObj.SetBaseUI(this);
            TalentObj.Init();
            WeaponObj.SetBaseUI(this);
            WeaponObj.Init();
            BottomPageObj.SetBackCallback(() => { CloseUI(); });
        }

        public override void Refresh()
        {
            RefreshLanguage();
            TalentObj.Refresh();
            WeaponObj.Refresh();
            var defautTag = (BottomPageTag)uiParams[0];
            subTag = (int)uiParams[1];
            if (defautTag == BottomPageTag.TagRoleTalent)
            {
                bool isUnLock = GameUtils.CheckModuleIsOpen(FunctionType.Talent, false);
                if (!isUnLock) defautTag = BottomPageTag.TagRoleEquip;
            }
            else if (defautTag == BottomPageTag.TagRoleWeapon)
            {
                bool isUnLock = GameUtils.CheckModuleIsOpen(FunctionType.Weapon, false);
                if (!isUnLock) defautTag = BottomPageTag.TagRoleWeapon;
            }

            BottomPageObj.SetAllTag(new BottomPageTag[] { BottomPageTag.TagRoleEquip, BottomPageTag.TagRoleWeapon, BottomPageTag.TagRoleTalent}, BottomPageTag.TagRoleDefault, OnTabClick, defautTag);
        }

        protected void RefreshLanguage()
        {
            TalentObj.LanguageChange();
            WeaponObj.LanguageChange();
        }

        private void OnTabClick(BottomPageTag pageTab)
        {
            if (pageTab == BottomPageTag.TagRoleTalent)
            {
                bool isUnLock = GameUtils.CheckModuleIsOpen(FunctionType.Talent, true);
                if (!isUnLock) return;
            }
            else if (pageTab == BottomPageTag.TagRoleWeapon)
            {
                bool isUnLock = GameUtils.CheckModuleIsOpen(FunctionType.Weapon, true);
                if (!isUnLock) return;
            }

            bottomPageTag = pageTab;

            TalentObj.gameObject.SetActive(pageTab == BottomPageTag.TagRoleTalent);
            WeaponObj.gameObject.SetActive(pageTab == BottomPageTag.TagRoleWeapon);
            DataCenter.WeaponData.IsSeenSummonTen = false;
            if (pageTab == BottomPageTag.TagRoleEquip)
            {

            }
            else if (pageTab == BottomPageTag.TagRoleTalent)
            {
                TalentObj.RefreshContent();
            }
            else if (pageTab == BottomPageTag.TagRoleWeapon)
            {
                WeaponObj.SetSubTag(subTag);
                WeaponObj.RefreshContent();
            }

            subTag = 0;
        }

        public override void OnClose()
        {
            base.OnClose();
            DataCenter.WeaponData.IsSeenSummonTen = false;
        }

        public override void InitEventListener()
        {
            TalentObj.InitEventListener();
            WeaponObj.InitEventListener();
        }

        public override void RemoveEventListener()
        {
            TalentObj.RemoveEventListener();
            WeaponObj.RemoveEventListener();
        }
    }
}
