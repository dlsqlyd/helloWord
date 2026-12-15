using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class RoleWeaponMainObj : RoleWeaponMainObjBase
	{
        public enum TabType { Weapon, Summon }

        public WeaponMainObj WeaponObj;
        public WeaponSummonObj SummonObj;

        private TabType curTabType;

        private Color selectColor, unSelectColor;

        public override void Init()
        {
            base.Init();
            WeaponObj.SetBaseUI(baseUI);
            SummonObj.SetBaseUI(baseUI);
            WeaponObj.Init();
            SummonObj.Init();
            ColorUtility.TryParseHtmlString("#fff6d6", out selectColor);
            ColorUtility.TryParseHtmlString("#b5968b", out unSelectColor);
        }

        public override void Refresh()
        {
            base.Refresh();
            RefreshLanguage();
            WeaponObj.Refresh();
            SummonObj.Refresh();
        }

        private void OnDisable()
        {
            DataCenter.WeaponData.ClearNewWeaponRecord();
        }

        private void RefreshLanguage()
        {
            e_weaponTabBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText1);
            e_summonTabBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText19);
        }

        public void SetSubTag(int subTag)
        {
            curTabType = (TabType)subTag;
        }

        public override void RefreshContent()
        {
            OnChangeTab(curTabType);
        }

        private void ChangeTab(TabType typ)
        {
            if (curTabType == typ) return;
            OnChangeTab(typ);
        }

        private void OnChangeTab(TabType typ)
        {
            curTabType = typ;
            if (typ == TabType.Weapon)
            {
                e_weaponTabBtnTxt.color = selectColor;
                e_summonTabBtnTxt.color = unSelectColor;
                e_weaponTabLightGo.SetActive(true);
                e_summonTabLightGo.SetActive(false);
                WeaponObj.gameObject.SetActive(true);
                SummonObj.gameObject.SetActive(false);
                WeaponObj.RefreshContent();
            }
            else if (typ == TabType.Summon)
            {
                e_weaponTabBtnTxt.color = unSelectColor;
                e_summonTabBtnTxt.color = selectColor;
                e_weaponTabLightGo.SetActive(false);
                e_summonTabLightGo.SetActive(true);
                WeaponObj.gameObject.SetActive(false);
                SummonObj.gameObject.SetActive(true);
                SummonObj.RefreshContent();
            }

            DataCenter.WeaponData.IsSeenSummonTen = typ == TabType.Summon;
        }

        protected override void OnWeaponTabBtn()
        {
            ChangeTab(TabType.Weapon);
        }

        protected override void OnSummonTabBtn()
        {
            ChangeTab(TabType.Summon);
        }

        public override void InitEventListener()
        {
            WeaponObj.InitEventListener();
            SummonObj.InitEventListener();
        }

        public override void RemoveEventListener()
        {
            WeaponObj.RemoveEventListener();
            SummonObj.RemoveEventListener();
        }
    }
}
