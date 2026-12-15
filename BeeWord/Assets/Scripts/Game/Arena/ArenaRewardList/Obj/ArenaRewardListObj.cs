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
    public class ArenaRewardListObj : ArenaRewardListObjBase
    {
        public UIPreRewardsObj preRewardsObj;
        private int thisIndex;

        public override void Init()
        {
            base.Init();
            preRewardsObj.Init();
            // preRewardsObj.baseUI = baseUI;
        }

        public override void LanguageChange()
        {
            base.LanguageChange();
            e_receivedTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips12);
            e_cantReceiveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips36);
            e_canReceiveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon3);
        }

        protected override void OnCanReceiveBtn()
        {
            ArenaController.Instance.SendDrawTaskSingleArena(thisIndex + 1);
            e_canReceiveBtn.gameObject.SetActive(false);
            e_receivedImg.gameObject.SetActive(true);
            preRewardsObj.SetShowCellEffect(false);
            preRewardsObj.RefreshRewards(
                ConfigCenter.ArenaRewardAchievementCfgColl.GetDataById(thisIndex + 1).Rewards,
                center: false, select: true);
        }

        public void Refresh(int toggleIndex, int index)
        {
            thisIndex = index;
            switch (toggleIndex)
            {
                case 0:
                    // baseUI.SetImageSprite(e_rankIconImg, GameConst.ImageArenaPath,
                    //     string.Format("arena_rank_{0}", ConfigCenter.ArenaRewardDayCfgColl.Count - index));
                    baseUI.SetImageSprite(e_rankIconImg, GameConst.ImageArenaPath,
                        string.Format("arena_rank_{0}", index + 1));
                    var scoreId = ConfigCenter.ArenaRewardDayCfgColl
                        .GetDataById(ConfigCenter.ArenaRewardDayCfgColl.Count - index).ScoreId;
                    e_rankStageTxt.text = ConfigCenter.ArenaScoreLanguageCfgColl.GetDataById(scoreId).ArenaLv;
                    preRewardsObj.RefreshRewards(
                        ConfigCenter.ArenaRewardDayCfgColl.GetDataById(ConfigCenter.ArenaRewardDayCfgColl.Count - index)
                            .Rewards, center: false);
                    break;
                case 1:
                    var rankList = ConfigCenter.ArenaRewardSeasonCfgColl.GetDataById(index + 1).Rank;
                    if (rankList.Count == 2)
                    {
                        e_rankTxt.text = rankList[0] + "-" + rankList[1];
                    }
                    else
                    {
                        e_rankTxt.text = rankList[0] + "";
                    }

                    preRewardsObj.RefreshRewards(ConfigCenter.ArenaRewardSeasonCfgColl.GetDataById(index + 1).Rewards,
                        center: false);
                    break;
                case 2:
                    baseUI.SetImageSprite(e_rankIconImg, GameConst.ImageArenaPath,
                        string.Format("arena_rank_{0}", index + 1));
                    var scoreAchieveId = ConfigCenter.ArenaRewardAchievementCfgColl.GetDataById(index + 1).ScoreId;
                    e_rankStageTxt.text = ConfigCenter.ArenaScoreLanguageCfgColl.GetDataById(scoreAchieveId).ArenaLv;

                        if (DataCenter.ArenaData.RewardTask.TryGetValue(index + 1, out var task))
                        {
                            if (task == 0)
                            {
                                preRewardsObj.SetShowCellEffect(true);
                                preRewardsObj.RefreshRewards(
                                    ConfigCenter.ArenaRewardAchievementCfgColl.GetDataById(index + 1).Rewards,
                                    center: false);
                                e_canReceiveBtn.gameObject.SetActive(true);
                                e_cantReceiveImg.gameObject.SetActive(false);
                                e_receivedImg.gameObject.SetActive(false);
                            }
                            else if (task >= 0)
                            {
                                preRewardsObj.SetShowCellEffect(false);
                                preRewardsObj.RefreshRewards(
                                    ConfigCenter.ArenaRewardAchievementCfgColl.GetDataById(index + 1).Rewards,
                                    center: false, select: true);
                                e_canReceiveBtn.gameObject.SetActive(false);
                                e_cantReceiveImg.gameObject.SetActive(false);
                                e_receivedImg.gameObject.SetActive(true);
                            }
                        }
                        else
                        {
                            preRewardsObj.SetShowCellEffect(false);
                            preRewardsObj.RefreshRewards(
                                ConfigCenter.ArenaRewardAchievementCfgColl.GetDataById(index + 1).Rewards,
                                center: false);
                            e_canReceiveBtn.gameObject.SetActive(false);
                            e_cantReceiveImg.gameObject.SetActive(true);
                            e_receivedImg.gameObject.SetActive(false);
                        }

                    break;
            }
        }

        public void RefreshSelf(RankSelfInfo rankInfo, int toggleIndex)
        {
            if (rankInfo == null || rankInfo.Score <= 0)
            {
                e_rankTxt.text = "---";
                e_rankIconImg.gameObject.SetActive(false);
                e_rankStageTxt.text = "";
            }
            else
            {
                switch (toggleIndex)
                {
                    case 0:
                        e_rankTxt.text = rankInfo.Index + "";
                        var scoreCfg = DataCenter.ArenaData.GetArenaScoreCfgByScore(rankInfo.Score);
                        e_rankStageTxt.text = ConfigCenter.ArenaScoreLanguageCfgColl.GetDataById(scoreCfg.Id).ArenaLv;
                        e_rankIconImg.gameObject.SetActive(true);
                        baseUI.SetImageSprite(e_rankIconImg, GameConst.ImageArenaPath, scoreCfg.RankIcon);

                        for (int i = 0; i < ConfigCenter.ArenaRewardDayCfgColl.Count; i++)
                        {
                            var scoreId = ConfigCenter.ArenaRewardDayCfgColl.GetDataById(i + 1).ScoreId;
                            if (scoreCfg.Id < scoreId)
                            {
                                preRewardsObj.RefreshRewards(ConfigCenter.ArenaRewardDayCfgColl.GetDataById(i).Rewards,
                                    center: false);
                                return;
                            }
                        }

                        break;
                    case 1:
                        e_rankTxt.text = rankInfo.Index + "";
                        var rewardSeasonCfg = ArenaController.Instance.CalRewardSeason(rankInfo.Index);
                        preRewardsObj.RefreshRewards(rewardSeasonCfg.Rewards, center: false);
                        break;
                }
            }
        }
    }
}