#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using Slot.Config;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonBottomTabsObjTagObj : CommonBottomTabsObjTagObjBase
	{
        public UIRedPointObj RedPointObj;
        private Action<BottomPageTag> Action;
        public BottomPageTag SelfTag;
        private FunctionType functionType;
        private Image bgImg;
        public override void Init()
        {
            base.Init();
            RedPointObj.gameObject.SetActive(false);
            functionType = FunctionType.None;
            bgImg = e_tagBtn.GetComponent<Image>();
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
            e_maskGo.SetActive(!isSelect);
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
                    baseUI.SetImageSprite(bgImg, GameConst.ImageCommonPath, "common_icon_equip");
                    e_lockGo.SetActive(!GameUtils.CheckModuleIsOpen(functionType, false));
                    break;
                case BottomPageTag.TagRoleTalent:
                    functionType = FunctionType.Talent;
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText1);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageCommonPath, "common_icon_talent");
                    e_lockGo.SetActive(!GameUtils.CheckModuleIsOpen(functionType, false));
                    break;
                case BottomPageTag.TagRoleWeapon:
                    functionType = FunctionType.Weapon;
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText1);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageCommonPath, "common_icon_weapon");
                    e_lockGo.SetActive(!GameUtils.CheckModuleIsOpen(functionType, false));
                    break;
                 case BottomPageTag.SkillMain:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText1);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageCommonPath, "common_icon_skill");
                    break;
                 case BottomPageTag.SkillBook:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText20);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageSkillPath, "skill_icon_illustrate");
                    break;
                 case BottomPageTag.SkillSummon:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText24);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageSkillPath, "skill_icon_summon");
                    break;
                case BottomPageTag.ShopPass:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken1);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageShopPath, "shop_page2");
                    break;
                case BottomPageTag.ShopMain:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShop2);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageShopPath, "shop_page3");
                    break;
                case BottomPageTag.ShopGift:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallPackage1);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageShopPath, "shop_page4");
                    break;
                case BottomPageTag.ShopMonthCard:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallMonthcard1);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageShopPath, "shop_page1");
                    break;
                case BottomPageTag.ActivitySevenLogin:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTitle3);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageCommonPath, "common_icon_7login");
                    break;
                case BottomPageTag.ActivitySevenTask:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActActive1);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageCommonPath, "common_icon_circus");
                    break;
                case BottomPageTag.ActivityNewPlayerGift:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActNovicePackage1);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageCommonPath, "common_icon_newplayer");
                    break;
                case BottomPageTag.GuildManagerApply:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild51);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageGuildPath, "guild_icon_apply");
                    break;
                case BottomPageTag.GuildManagerLog:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild50);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageGuildPath, "guild_icon_log");
                    break;
                case BottomPageTag.GuildManagerMember:
                    e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild49);
                    baseUI.SetImageSprite(bgImg, GameConst.ImageGuildPath, "guild_icon_member2");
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
            }
        }
	}
}

#endif  // [disabled]
