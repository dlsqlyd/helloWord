using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System.Collections.Generic;
using Slot.Config;

namespace Slot.Game
{
	public class TowerBattleSettlementUI : TowerBattleSettlementUIBase
	{
        public CommonRewardsObj RewardsObj;
        private List<RewardData> rewards;

        public override void Init()
        {
            base.Init();
            RewardsObj.SetBaseUI(this);
            RewardsObj.Init();
        }

        public override void Refresh()
        {
            bool isWin = (bool)uiParams[0];
            rewards = (List<RewardData>)uiParams[1];
            int floorId = (int)uiParams[2];
            RefreshLanguageChange();
            e_winGo.SetActive(true);
            e_failGo.SetActive(false);
            if (isWin)
                e_winTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText29);
            else
            {
                e_winTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText31);
            }
            RewardsObj.RefreshRewards(rewards);

            var cfg = ConfigCenter.TowerFloorCfgColl.GetDataById(floorId);
            int floor = cfg.Floor;
            int difficult = cfg.Chapter;
            var difficultCfgs = ConfigCenter.TowerFloorCfgColl.GetDataByChapter(cfg.Chapter);
            int totalFloor = difficultCfgs.Count;
            string difficultName = GameUtils.GetTowerDifficultName(difficult);
            int realFloor = isWin ? floor : floor - 1;
            e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerTips13, difficultName, realFloor, totalFloor);
        }

        public void RefreshLanguageChange()
        {
            e_winTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText29);
            e_rewardsTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText30);
            e_failTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText31);
            e_closeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText37);
            e_failTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText33);
            e_func1BtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText34);
            e_func2BtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText35);
            e_func3BtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText36);
        }

        protected override void OnCloseBtn()
        {
            BattleController.Instance.BackMainScene(() =>
            {
                GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Instance, (int)InstacneType.Tower, 0);
            });
        }

        protected override void OnFunc1Btn()
        {
        }
        protected override void OnFunc2Btn()
        {
        }
        protected override void OnFunc3Btn()
        {
        }
    }
}
