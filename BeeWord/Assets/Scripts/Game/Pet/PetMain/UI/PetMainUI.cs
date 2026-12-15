using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
    public class PetMainUI : PetMainUIBase
    {
        public override bool FullScreen => false;

        public PetSummonObj petSummonObj;
        public PetListObj petListObj;
        public UIObject BookObj;
        public CommonBtnObj MainTabBtn;
        public CommonBtnObj SummonTabBtn;
        public CommonBtnObj BookTabBtn;
        private PetTagType curTab;

        public override void Init()
        {
            base.Init();
            MainTabBtn.Init();
            SummonTabBtn.Init();
            BookTabBtn.Init();
        }

        public override void Refresh()
        {
            // MainTabBtn.Refresh((int)PetTagType.Main, GlobalLanguageId.ConfPartner34, OnTabClick);
            // SummonTabBtn.Refresh((int)PetTagType.Summon, GlobalLanguageId.ConfPartner4, OnTabClick);
            // BookTabBtn.Refresh((int)PetTagType.Book, GlobalLanguageId.ConfDinoSoul_Tips5, OnTabClick);

            curTab = (PetTagType)uiParams[0];
            OnChangeTab(curTab);
        }

        private void OnTabClick(int subTab)
        {
            if ((int)curTab == subTab) return;
            OnChangeTab((PetTagType)subTab);
        }

        private void OnChangeTab(PetTagType tabType)
        {
            curTab = tabType;

            MainTabBtn.Select(curTab == PetTagType.Main, petListObj.gameObject);
            SummonTabBtn.Select(curTab == PetTagType.Summon, petSummonObj.gameObject);
            BookTabBtn.Select(curTab == PetTagType.Book, BookObj.gameObject);

            if (curTab == PetTagType.Main)
            {
                petListObj.RefreshContent();
            }
            else if (curTab == PetTagType.Summon)
            {
                petSummonObj.RefreshContent();
            }
            else if (curTab == PetTagType.Book)
            {
                BookObj.RefreshContent();
            }
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

    }
}
