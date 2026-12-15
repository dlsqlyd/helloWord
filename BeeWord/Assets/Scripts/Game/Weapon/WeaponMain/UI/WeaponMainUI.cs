using Slot.Config;
using Slot.Data;
namespace Slot.Game
{
	public class WeaponMainUI : WeaponMainUIBase
	{
        public WeaponMainObj WeaponObj;
        public WeaponSummonObj SummonObj;
        public CommonBottomPagesObj BottomPageObj;

        public override void Init()
        {
            base.Init();
            BottomPageObj.SetBaseUI(this);
            BottomPageObj.Init();
            WeaponObj.SetBaseUI(this);
            SummonObj.SetBaseUI(this);
            WeaponObj.Init();
            SummonObj.Init();
            BottomPageObj.SetBackCallback(() => { CloseUI(); });
        }

        public override void Refresh()
        {
            RefreshLanguage();
            WeaponObj.Refresh();
            SummonObj.Refresh();
            var defautTag = (BottomPageTag)uiParams[0];
            BottomPageObj.SetAllTag(new BottomPageTag[] { BottomPageTag.WeaponMain, BottomPageTag.WeaponSummon }, BottomPageTag.WeaponDefault, OnTabClick, defautTag);
        }

        private void RefreshLanguage()
        {
        }

        private void OnTabClick(BottomPageTag pageTab)
        {
            if (pageTab == BottomPageTag.WeaponMain)
            {
                WeaponObj.gameObject.SetActive(true);
                SummonObj.gameObject.SetActive(false);
                WeaponObj.RefreshContent();
            }
            else if (pageTab == BottomPageTag.WeaponSummon)
            {
                WeaponObj.gameObject.SetActive(false);
                SummonObj.gameObject.SetActive(true);
                SummonObj.RefreshContent();
            }

            DataCenter.WeaponData.IsSeenSummonTen = pageTab == BottomPageTag.WeaponSummon;
        }

        public override void OnClose()
        {
            base.OnClose();
            DataCenter.WeaponData.ClearNewWeaponRecord();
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
