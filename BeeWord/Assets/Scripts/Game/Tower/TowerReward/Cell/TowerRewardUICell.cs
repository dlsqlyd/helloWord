using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System;

namespace Slot.Game
{
    public class TowerRewardUICell : TowerRewardUICellBase
    {
        public UIPreRewardsObj RewardsObj;

        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = baseUI;
            RewardsObj.Init();
        }

        public void Refresh(TowerFloorCfg cfg, int passedFloor)
        {
            int floor = cfg.Floor;
            bool passed = floor <= passedFloor;
            bool canChallenge = floor == passedFloor + 1;

            e_difficultTxt.text = GameUtils.GetTowerDifficultName(cfg.Chapter);
            e_floorTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerTips7, floor);
            e_greyBgGo.SetActive(passed);
            e_selectGo.SetActive(canChallenge);
            RewardsObj.RefreshRewards(cfg.RewardFirst, passed, false);
        }
    }
}
