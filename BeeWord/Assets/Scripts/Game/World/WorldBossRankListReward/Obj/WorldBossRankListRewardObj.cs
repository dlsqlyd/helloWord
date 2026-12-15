using System;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class WorldBossRankListRewardObj : WorldBossRankListRewardObjBase
    {
        public UIPreRewardsObj preRewardsObj;
        public CommonPlayerDataObj commonPlayerDataObj;

        public override void Init()
        {
            preRewardsObj.Init();
            preRewardsObj.baseUI = baseUI;
            commonPlayerDataObj.SetBaseUI(baseUI);
            commonPlayerDataObj.Init();
        }

        public void Refresh(int toggleIdx, int index, NormalRankInfo rankInfo = null)
        {
            e_dpsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild78);
            switch (toggleIdx)
            {
                case 1:
                    var rankList = ConfigCenter.WorldBossRankRewardCfgColl.GetDataById(index + 1).Num;
                    if (rankList.Count == 2)
                    {
                        e_rankTxt.text = rankList[0] + "-" + rankList[1];
                    }
                    else
                    {
                        e_rankTxt.text = rankList[0] + "";
                    }

                    preRewardsObj.RefreshRewards(ConfigCenter.WorldBossRankRewardCfgColl.GetDataById(index + 1).Reward,
                        center: false);
                    break;
                case 2:
                    e_rankTxt.text = Convert.ToString(index + 1);
                    commonPlayerDataObj.Refresh(rankInfo);
                    //TODO DPS rankInfo.Score
                    e_dpsNumTxt.text = GameUtils.Num2Str(rankInfo.Score);
                    break;
            }
        }

        public void RefreshSelf(int toggleIdx, RankSelfInfo rankInfo)
        {
            e_dpsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild78);
            // e_dpsNumTxt.text = GameUtils.Num2Str(DataCenter.WorldBossData.SelfRank.Score);
            e_dpsNumTxt.text = GameUtils.Num2Str(rankInfo.Score);
            commonPlayerDataObj.RefreshSelf();
            if (rankInfo == null || rankInfo.Score <= 0)
            {
                // e_rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardTips1);
                e_rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips21);
            }
            else
            {
                e_rankTxt.text = rankInfo.Index + "";
                switch (toggleIdx)
                {
                    case 1:
                        for (int i = 0; i < ConfigCenter.WorldBossRankRewardCfgColl.Count; i++)
                        {
                            var scoreIds = ConfigCenter.WorldBossRankRewardCfgColl.GetDataById(i + 1).Num;
                            if (scoreIds.Count == 1)
                            {
                                if (rankInfo.Index == scoreIds[0])
                                {
                                    preRewardsObj.RefreshRewards(
                                        ConfigCenter.WorldBossRankRewardCfgColl.GetDataById(i + 1).Reward,
                                        center: false);
                                    break;
                                }
                            }
                            else
                            {
                                if (rankInfo.Index >= scoreIds[0] && rankInfo.Index <= scoreIds[1])
                                {
                                    preRewardsObj.RefreshRewards(
                                        ConfigCenter.WorldBossRankRewardCfgColl.GetDataById(i + 1).Reward,
                                        center: false);
                                    break;
                                }
                            }
                        }

                        break;
                    case 2:
                        //TODO rankInfo.Score 
                        // e_dpsNumTxt.text = GameUtils.Num2Str(DataCenter.WorldBossData.MaxDmg);
                        // commonPlayerDataObj.RefreshSelf();
                        break;
                }
            }
        }


        public void RefreshTowerRank(NormalRankInfo rankInfo)
        {
            int rank = rankInfo.Index;
            e_rankTxt.text = rank.ToString();
            int towerFloorId = (int)rankInfo.Score;
            var passedCfg = ConfigCenter.TowerFloorCfgColl.GetDataById(towerFloorId);
            e_dpsTxt.text = GameUtils.GetTowerDifficultName(passedCfg.Chapter);
            e_dpsNumTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerTips7, passedCfg.Floor);
            commonPlayerDataObj.Refresh(rankInfo);
        }

        public void RefreshTowerSelfRank(RankSelfInfo rankInfo)
        {
            int rank = rankInfo.Index;
            e_rankTxt.text = rank > 0 ? rank.ToString() : ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips21);
            var passedCfg = DataCenter.TowerData.GetPassedTowerMaxFloorCfg();
            int chapter =  1;
            int floor =  0;
            if (passedCfg != null)
            {
                chapter = passedCfg.Chapter;
                floor = passedCfg.Floor;
            }

            e_dpsTxt.text = GameUtils.GetTowerDifficultName(chapter);
            e_dpsNumTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerTips7, floor);
            commonPlayerDataObj.RefreshSelf();
        }
    }
}