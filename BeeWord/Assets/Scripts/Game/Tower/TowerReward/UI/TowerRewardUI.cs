using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Slot.Data;

namespace Slot.Game
{
    public class TowerRewardUI : TowerRewardUIBase
    {
        public override bool FullScreen => false;
        private List<TowerFloorCfg> cfgs;
        private int passedFloor;
        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            int difficult = 1;
            passedFloor = 0;
            var passedCfg = DataCenter.TowerData.GetPassedTowerMaxFloorCfg(); // 当前已经通关的关卡
            if (passedCfg != null)
            {
                difficult = passedCfg.Chapter;
                passedFloor = passedCfg.LastFloor == 1 ? 0 : passedCfg.Floor;
            }

            var challengeCfg = DataCenter.TowerData.GetChallengeFloorCfg(); // 当前正在挑战的关卡
            if (challengeCfg != null)
            {
                difficult = challengeCfg.Chapter;
            }

            cfgs = ConfigCenter.TowerFloorCfgColl.GetDataByChapter(difficult);
            int locateIdx = GetLocateIdx(DataCenter.TowerData.CurPassedFloorCfgId);
            e_scroll.RefillCells(cfgs.Count, locateIdx);
        }

        public override void LanguageChange()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerTips8);
        }

        private int GetLocateIdx(int passedId)
        {
            int canChallengeIdx = -1;
            int passedIdx = -1;

            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                int cfgId = cfg.Id;
                if (canChallengeIdx < 0 && cfgId > passedId)
                {
                    canChallengeIdx = i;
                }

                if (passedId == cfgId)
                {
                    passedIdx = i;
                }
            }

            int idx = 0;
            if (passedIdx >= 0) idx = passedIdx;
            if (canChallengeIdx >= 0) idx = canChallengeIdx;
            return idx;
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as TowerRewardUICell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as TowerRewardUICell;
            var cfg = cfgs[idx];
            cell.Refresh(cfg, passedFloor);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
