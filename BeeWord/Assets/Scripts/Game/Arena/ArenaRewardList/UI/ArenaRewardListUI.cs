using System;
using DH.ComponentUI;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
    public class ArenaRewardListUI : ArenaRewardListUIBase
    {
        private int curToggle1Index = 1;
        private ArenaDataHub dataHub => DataCenter.ArenaData;
        public ArenaRewardListObj selfToggle1RewardObj;
        public ArenaRewardListObj selfToggle2RewardObj;

        public override void Init()
        {
            base.Init();
            selfToggle1RewardObj.Init();
            selfToggle1RewardObj.SetBaseUI(this);
            selfToggle2RewardObj.Init();
            selfToggle2RewardObj.SetBaseUI(this);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void LanguageChange()
        {
            base.LanguageChange();
            e_btn1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardTag1);
            e_selectedBtn1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardTag1);
            e_btn2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardTag2);
            e_selectedBtn2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardTag2);
            e_btn3Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardTag3);
            e_selectedBtn3Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardTag3);
            e_toggle1TitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardDaily);
            e_toggle2TitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardSeason);
            e_toggle3TitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardAchieve);
            e_toggle1MyRankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips12);
            e_toggle2MyRankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips12);
            e_toggle1TipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardTips1);
            e_toogle2TipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardTips2);
            e_toggle3TipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardTips3);
            
            RefreshScrollCellsLanguage(e_scroll);
            RefreshScrollCellsLanguage(e_scroll1);
            RefreshScrollCellsLanguage(e_scroll2);
        }

        private void RefreshScrollCellsLanguage(REScrollRectBase scrollRect)
        {
            if (scrollRect == null || scrollRect.transform == null)
                return;

            // 获取Scroll的Content RectTransform
            var contentTrans = scrollRect.transform.GetComponent<ScrollRect>()?.content;
            if (contentTrans == null)
                return;

            // 遍历所有子对象（Cell）
            foreach (Transform child in contentTrans)
            {
                // 尝试获取Cell组件
                if (child.TryGetComponent<ArenaRewardListUIToggle1Cell>(out var cell1))
                {
                    cell1.LanguageChange();
                }
                else if (child.TryGetComponent<ArenaRewardListUIToggle2Cell>(out var cell2))
                {
                    cell2.LanguageChange();
                }
                else if (child.TryGetComponent<ArenaRewardListUIToggle3Cell>(out var cell3))
                {
                    cell3.LanguageChange();
                }
            }
        }

        public override void Refresh()
        {
            var cfgDayRewardCount = ConfigCenter.ArenaRewardDayCfgColl.Count;
            var cfgDayRewardSeasonCount = ConfigCenter.ArenaRewardSeasonCfgColl.Count;
            var cfgDayRewardAchievementCount = ConfigCenter.ArenaRewardAchievementCfgColl.Count;
            e_scroll.RefillCells(cfgDayRewardCount);
            e_scroll1.RefillCells(cfgDayRewardSeasonCount);
            e_scroll2.RefillCells(cfgDayRewardAchievementCount);
            if (e_toggle1Rtf.gameObject.activeSelf)
            {
                e_toggle2Rtf.gameObject.SetActive(false);
                e_toggle3Rtf.gameObject.SetActive(false);
            }

            selfToggle1RewardObj.RefreshSelf(dataHub.RankSelfInfo,0);
            selfToggle2RewardObj.RefreshSelf(dataHub.RankSelfInfo,1);
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            ArenaRewardListUIToggle1Cell cell = baseCell as ArenaRewardListUIToggle1Cell;
            cell.Init();
            cell.SetParentUI(this);
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            ArenaRewardListUIToggle1Cell cell = baseCell as ArenaRewardListUIToggle1Cell;
            cell.Refresh(idx);
        }

        protected override void OnScroll1Init(BaseCell baseCell)
        {
            ArenaRewardListUIToggle2Cell cell = baseCell as ArenaRewardListUIToggle2Cell;
            cell.Init();
            cell.SetParentUI(this);
        }

        protected override void OnScroll1Refresh(int idx, BaseCell baseCell)
        {
            ArenaRewardListUIToggle2Cell cell = baseCell as ArenaRewardListUIToggle2Cell;
            cell.Refresh(idx);
        }

        protected override void OnScroll2Init(BaseCell baseCell)
        {
            ArenaRewardListUIToggle3Cell cell = baseCell as ArenaRewardListUIToggle3Cell;
            cell.Init();
            cell.SetParentUI(this);
        }

        protected override void OnScroll2Refresh(int idx, BaseCell baseCell)
        {
            ArenaRewardListUIToggle3Cell cell = baseCell as ArenaRewardListUIToggle3Cell;
            cell.Refresh(idx);
        }
    }
}