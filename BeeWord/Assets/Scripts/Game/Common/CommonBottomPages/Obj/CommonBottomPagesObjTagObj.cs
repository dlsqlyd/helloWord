#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System;

namespace Slot.Game
{
	public class CommonBottomPagesObjTagObj : CommonBottomPagesObjTagObjBase
	{
        public UIRedPointObj RedPointObj;
        private Action<BottomPageTag> Action;
        public BottomPageTag SelfTag;
        private FunctionType functionType;
        public override void Init()
        {
            base.Init();
            RedPointObj.gameObject.SetActive(false);
            functionType = FunctionType.None;
        }

        protected override void OnTagBtn()
        {
            ClickTagBtn();
        }

        public void ClickTagBtn()
        {
            if (e_selectGo.activeSelf)
                return;

            bool isUnLock = GameUtils.CheckModuleIsOpen(functionType, true);
            if (!isUnLock) return;

            Action?.Invoke(SelfTag);
        }

        public override void Refresh()
        {
        }

        public void SetTag(BottomPageTag selftag, BottomPageTag beginTag, Action<BottomPageTag> action)
        {
            Action = action;
            SelfTag = selftag;
            SetSelectImg(false);
            AddRedPoint();
        }

        public void SetSelect(bool isSelect)
        {
            e_selectGo.SetActive(isSelect);
            SetSelectImg(isSelect);
        }

        public void SetSelectImg(bool isSelect)
        {
            e_lockGo.SetActive(false);
            // string preStr = isSelect ? "_s" : "";
            switch (SelfTag)
            {
                case BottomPageTag.TagRoleEquip:
                    functionType = FunctionType.Equip;
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquipmentText1);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_equip");
                    e_lockGo.SetActive(!GameUtils.CheckModuleIsOpen(functionType, false));
                    break;
                case BottomPageTag.TagRoleTalent:
                    functionType = FunctionType.Talent;
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText1);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_talent");
                    e_lockGo.SetActive(!GameUtils.CheckModuleIsOpen(functionType, false));
                    break;
                case BottomPageTag.TagRoleWeapon:
                    functionType = FunctionType.Weapon;
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText1);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_weapon");
                    e_lockGo.SetActive(!GameUtils.CheckModuleIsOpen(functionType, false));
                    break;
                 case BottomPageTag.SkillMain:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText1);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_skill");
                    break;
                 case BottomPageTag.SkillBook:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText20);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageSkillPath, "skill_icon_illustrate");
                    break;
                 case BottomPageTag.SkillSummon:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText24);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageSkillPath, "skill_icon_summon");
                    break;
                case BottomPageTag.ShopPass:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken1);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_passcard");
                    break;
                case BottomPageTag.ShopMain:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShop2);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_shop");
                    break;
                case BottomPageTag.ShopGift:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallPackage1);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_shopgift");
                    break;
                case BottomPageTag.ShopMonthCard:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallMonthcard1);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_mouthcard");
                    break;
                case BottomPageTag.ActivitySevenLogin:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTitle3);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_7login");
                    break;
                case BottomPageTag.ActivitySevenTask:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActActive1);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_circus");
                    break;
                case BottomPageTag.ActivityNewPlayerGift:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActNovicePackage1);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_newplayer");
                    break;
                case BottomPageTag.GuildManagerApply:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild51);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageGuildPath, "guild_icon_apply");
                    break;
                case BottomPageTag.GuildManagerLog:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild50);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageGuildPath, "guild_icon_log");
                    break;
                case BottomPageTag.GuildManagerMember:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild49);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageGuildPath, "guild_icon_member2");
                    break;
                case BottomPageTag.TalentTree:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText2);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_talent");
                    break;
                case BottomPageTag.TalentPoint:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText3);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_talent2");
                    break;
                case BottomPageTag.WeaponMain:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText1);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_weapon");
                    break;
                case BottomPageTag.WeaponSummon:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText19);
                    baseUI.SetImageSprite(e_iconImg, GameConst.ImageCommonPath, "common_icon_weapon2");
                    break;
                default:
                    break;
            }
        }

        public void ForceShowRedPoint(bool showRedPoint)
        {
            RedPointObj.gameObject.SetActive(showRedPoint);
            RedPointObj.redPointimg.enabled = showRedPoint;
        }

        private void AddRedPoint()
        {
            RedPointObj.gameObject.SetActive(false);
            switch (SelfTag)
            {
                case BottomPageTag.TagRoleTalent:
                    RedPointObj.rpListenerId = Data.RPListenerId.RoleUITalentBtn;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                case BottomPageTag.TagRoleWeapon:
                    RedPointObj.rpListenerId = Data.RPListenerId.RoleUIWeaponBtn;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                case BottomPageTag.ShopGift:
                    RedPointObj.rpListenerId = Data.RPListenerId.ShopMainUIGiftBtn;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                case BottomPageTag.ShopMain:
                    RedPointObj.rpListenerId = Data.RPListenerId.ShopMainUINormalBtn;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                case BottomPageTag.ShopMonthCard:
                    RedPointObj.rpListenerId = Data.RPListenerId.ShopMonthCardTag;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                case BottomPageTag.ShopPass:
                    RedPointObj.rpListenerId = Data.RPListenerId.ShopMainPassBtn;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                case BottomPageTag.ActivitySevenLogin:
                    RedPointObj.rpListenerId = Data.RPListenerId.ActivitySevenLoginBtn;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                case BottomPageTag.ActivitySevenTask:
                    RedPointObj.rpListenerId = Data.RPListenerId.ActivitySevenTaskBtn;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                case BottomPageTag.ActivityNewPlayerGift:
                    RedPointObj.rpListenerId = Data.RPListenerId.ActivityNewPlayerGift;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                case BottomPageTag.GuildManagerApply:
                    RedPointObj.rpListenerId = Data.RPListenerId.GuildManagerUIApplyTab;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                 case BottomPageTag.SkillMain:
                     RedPointObj.rpListenerId = Data.RPListenerId.TagSkillBagBtn;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                 case BottomPageTag.SkillBook:
                    RedPointObj.rpListenerId = Data.RPListenerId.TagSkillIllBtn;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                 case BottomPageTag.SkillSummon:
                    RedPointObj.rpListenerId = Data.RPListenerId.TagSkillSummonBtn;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                case BottomPageTag.TalentTree:
                    RedPointObj.rpListenerId = Data.RPListenerId.RoleUITalentTreeSubBtn;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                case BottomPageTag.TalentPoint:
                    RedPointObj.rpListenerId = Data.RPListenerId.RoleUITalentPointSubBtn;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                case BottomPageTag.WeaponMain:
                    RedPointObj.rpListenerId = Data.RPListenerId.RoleUIWeaponMainTab;
                    RedPointObj.gameObject.SetActive(true);
                    break;
                case BottomPageTag.WeaponSummon:
                    RedPointObj.rpListenerId = Data.RPListenerId.RoleUIWeaponSummonTab;
                    RedPointObj.gameObject.SetActive(true);
                    break;
            }
        }
    }
}

#endif  // [disabled]
