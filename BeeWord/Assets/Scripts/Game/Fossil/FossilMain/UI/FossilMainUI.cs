using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
    public class FossilMainUI : FossilMainUIBase
    {
        // 页签类型
        public enum TabType
        {
            Fossil, // 化石主页
            Summon, // 召唤
            Book, // 图鉴
            None
        }

        public CommonBtnObj FossilTabBtn;
        public CommonBtnObj SummonTabBtn;
        public CommonBtnObj BookTabBtn;

        private TabType curTab;

        public override void Init()
        {
            base.Init();
            e_museumObj.SetBaseUI(this);
            e_summonObj.SetBaseUI(this);
            e_bookObj.SetBaseUI(this);
            e_museumObj.Init();
            e_summonObj.Init();
            e_bookObj.Init();
        }

        public override void Refresh()
        {
            base.Refresh();
            curTab = (TabType)uiParams[0];
            OnChangeTab(curTab);
            InitTabs();
        }

        private void InitTabs()
        {
            // FossilTabBtn.Refresh((int)TabType.Fossil, GlobalLanguageId.ConfFossil7, OnTabClick);
            // SummonTabBtn.Refresh((int)TabType.Summon, GlobalLanguageId.ConfFossil8, OnTabClick);
            // BookTabBtn.Refresh((int)TabType.Book, GlobalLanguageId.ConfFossil9, OnTabClick);
        }

        private void OnTabClick(int subTab)
        {
            if ((int)curTab == subTab) return;
            OnChangeTab((TabType)subTab);
        }


        private void OnChangeTab(TabType tabType)
        {
            curTab = tabType;

            FossilTabBtn.Select(curTab == TabType.Fossil);
            SummonTabBtn.Select(curTab == TabType.Summon);
            BookTabBtn.Select(curTab == TabType.Book);

            if (curTab == TabType.Fossil)
            {
                e_museumObj.RefreshContent();
            }
            else if (curTab == TabType.Summon)
            {
                e_summonObj.RefreshContent();
            }
            else if (curTab == TabType.Book)
            {
                e_bookObj.RefreshContent();
            }

            e_museumObj.gameObject.SetActive(curTab == TabType.Fossil);
            e_summonObj.gameObject.SetActive(curTab == TabType.Summon);
            e_bookObj.gameObject.SetActive(curTab == TabType.Book);
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            e_museumObj.InitEventListener();
            e_summonObj.InitEventListener();
            e_bookObj.InitEventListener();
        }

        public override void RemoveEventListener()
        {
            e_museumObj.RemoveEventListener();
            e_summonObj.RemoveEventListener();
            e_bookObj.RemoveEventListener();
        }
    }
}
