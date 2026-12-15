using System.Collections.Generic;
using System.Linq;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
	public class GemMainUI : GemMainUIBase
	{
        public override bool FullScreen => false;

        public GemMainObj GemMainObj;
        public GemSummonObj SummonObj;
        public UIObject AmuletObj;
        public CommonBtnObj MainTabBtn;
        public CommonBtnObj SummonTabBtn;
        public CommonBtnObj AmuletTabBtn;
        private GemUITagType curTab;

        public override void Init()
        {
            base.Init();
            MainTabBtn.Init();
            SummonTabBtn.Init();
            AmuletTabBtn.Init();
        }

        public override void Refresh()
        {
            // MainTabBtn.Refresh((int)GemUITagType.Main, GlobalLanguageId.ConfGem1, OnTabClick);
            // SummonTabBtn.Refresh((int)GemUITagType.Summon, GlobalLanguageId.ConfAmuletText1, OnTabClick);
            // AmuletTabBtn.Refresh((int)GemUITagType.Amulet, GlobalLanguageId.ConfAmuletText2, OnTabClick);

            curTab = (GemUITagType)uiParams[0];
            OnChangeTab(curTab);
        }

        private void OnTabClick(int subTab)
        {
            if ((int)curTab == subTab) return;
            OnChangeTab((GemUITagType)subTab);
        }

        private void OnChangeTab(GemUITagType tabType)
        {
            curTab = tabType;

            MainTabBtn.Select(curTab == GemUITagType.Main, GemMainObj.gameObject);
            SummonTabBtn.Select(curTab == GemUITagType.Summon, SummonObj?.gameObject);
            AmuletTabBtn.Select(curTab == GemUITagType.Amulet, AmuletObj?.gameObject);

            if (curTab == GemUITagType.Main)
            {
                GemMainObj.RefreshContent();
            }
            else if (curTab == GemUITagType.Summon)
            {
                SummonObj.RefreshContent();
            }
            else if (curTab == GemUITagType.Amulet)
            {
                AmuletObj.RefreshContent();
            }
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }
    }
}
