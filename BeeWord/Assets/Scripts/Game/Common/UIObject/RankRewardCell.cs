#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using SP.Framework;
using TMPro;
using UnityEngine.UI;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;

namespace Slot.Game
{
    public class RankRewardCell : BaseCell
    {
        public Image rankNumImg;
        public GameObject rankNumBg;
        public TextMeshProUGUI rankNumTxt;
        public UIPreRewardsObj rewardObj;
        public TextMeshProUGUI rankIconNumTxt;

        public void Init()
        {
            rewardObj.Init();
        }

        public void Refresh(ArenaRewardSeasonCfg cfg)
        {
            if (cfg.Rank.Count == 1 && cfg.Rank[0] <= 3)
            {
                var index = cfg.Rank[0];
                rankNumImg.gameObject.SetActive(true);
                rankNumTxt.gameObject.SetActive(false);
                rankNumBg?.SetActive(false);
                string spriteName = index == 1 ? "arena_1st" : index == 2 ? "arena_2nd" : "arena_3rd";
                // baseUI.SetImageSprite(rankNumImg, GameConst.ImageArenaPath, spriteName);
            }
            else
            {
                rankNumImg.gameObject.SetActive(false);
                rankNumTxt.gameObject.SetActive(true);
                rankNumBg?.SetActive(true);
                rankNumTxt.text = $"{cfg.Rank[0]} - {cfg.Rank[1]}";
            }
            rewardObj.baseUI = baseUI;
            rewardObj.RefreshRewards(cfg.Rewards);
        }

        public void Refresh(TopArenaRewardDailyCfg cfg)
        {
            rankNumBg?.SetActive(true);
            if (cfg.Rank.Count == 1 && cfg.Rank[0] <= 3)
            {
                var index = cfg.Rank[0];
                rankNumImg.gameObject.SetActive(false);
                rankNumTxt.gameObject.SetActive(true);
                 rankNumTxt.text = $"{index}";
            }
            else
            {
                rankNumImg.gameObject.SetActive(false);
                rankNumTxt.gameObject.SetActive(true);
                int startRank = cfg.Rank[0];
                int endRank = cfg.Rank[1];
                rankNumTxt.text = $"{startRank} - {endRank}";
            }
            rewardObj.baseUI = baseUI;
            rewardObj.RefreshRewards(cfg.Rewards);
        }

        public void Refresh(TopArenaRewardSeasonCfg cfg)
        {
            rankNumImg.gameObject.SetActive(true);
            rankNumBg?.SetActive(false);
            rankIconNumTxt.text = ConfigCenter.GetGlobalString(ConfigCenter.TopArenaRewardSeasonCfgColl.GetDataById(cfg.Id).RankName);
            rewardObj.baseUI = baseUI;
            rewardObj.RefreshRewards(cfg.Rewards);
            if (cfg.RankIcon == null || cfg.RankIcon == "" || cfg.RankIcon == string.Empty)
            {
                rankNumImg.gameObject.SetActive(false);
                rankNumBg?.SetActive(true);
                rankNumTxt.text = ConfigCenter.GetGlobalString(cfg.RankName); 
            }
            else
            {
                baseUI.SetImageSprite(rankNumImg, GameConst.ImageTopArena, cfg.RankIcon);
            }
        }

        public void Refresh(GuildFightRankRewardCfg cfg)
        {
            rankNumImg.gameObject.SetActive(false);

            if (cfg.Num.Count == 1 && cfg.Num[0] <= 3)
            {
                rankNumTxt.text = cfg.Num[0].ToString();
            }
            else
            {
                rankNumImg.gameObject.SetActive(false);
                rankNumTxt.gameObject.SetActive(true);
                rankNumBg?.SetActive(true);
                rankNumTxt.text = $"{cfg.Num[0]} - {cfg.Num[1]}";
            }
            rewardObj.baseUI = baseUI;
            rewardObj.RefreshRewards(cfg.Reward);
        }

        public void Refresh(ActivityTurkeyCfg cfg)
        {
            rankNumImg.gameObject.SetActive(false);
            rankNumBg?.SetActive(true);
            rankIconNumTxt.text = null;
            rankNumTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, cfg.MonsterLevel);
            rewardObj.baseUI = baseUI;
            rewardObj.RefreshRewards(cfg.RewardKill);
        }

        /*  public void Refresh(TowerRankingRewardsCfg cfg)
          {
              if (cfg.Rank.Count == 1 && cfg.Rank[0] <= 3)
              {
                  var index = cfg.Rank[0];
                  rankNumImg.gameObject.SetActive(true);
                  rankNumTxt.gameObject.SetActive(false);
                  rankNumBg?.SetActive(false);
                  string spriteName = index == 1 ? "arena_1st" : index == 2 ? "arena_2nd" : "arena_3rd";
                  // baseUI.SetImageSprite(rankNumImg, GameConst.ImageArenaPath, spriteName);
              }
              else
              {
                  rankNumImg.gameObject.SetActive(false);
                  rankNumTxt.gameObject.SetActive(true);
                  rankNumBg?.SetActive(true);
                  rankNumTxt.text = $"{cfg.Rank[0]} - {cfg.Rank[1]}";
              }
              rewardObj.baseUI = baseUI;
              rewardObj.RefreshRewards(cfg.Rewards);
          }

          public void Refresh(ActivityBossInvasionRankCfg cfg)
          {
              if (cfg.Num.Count == 1 && cfg.Num[0] <= 3)
              {
                  var index = cfg.Num[0];
                  rankNumImg.gameObject.SetActive(true);
                  rankNumTxt.gameObject.SetActive(false);
                  rankNumBg?.SetActive(false);
                  string spriteName = index == 1 ? "common_rank_1st" : index == 2 ? "common_rank_2nd" : "common_rank_3rd";
                  baseUI.SetImageSprite(rankNumImg, GameConst.ImageCommonPath, spriteName);
              }
              else
              {
                  rankNumImg.gameObject.SetActive(false);
                  rankNumTxt.gameObject.SetActive(true);
                  rankNumBg?.SetActive(true);
                  rankNumTxt.text = $"{cfg.Num[0]} - {cfg.Num[1]}";
              }
              rewardObj.baseUI = baseUI;
              rewardObj.RefreshRewards(cfg.Reward);
          }

          public void Refresh(ActivityGameEagleEyeRankCfg cfg)
          {
              if (cfg.Num.Count == 1 && cfg.Num[0] <= 3)
              {
                  var index = cfg.Num[0];
                  rankNumImg.gameObject.SetActive(true);
                  rankNumTxt.gameObject.SetActive(false);
                  rankNumBg?.SetActive(false);
                  string spriteName = index == 1 ? "common_rank_1st" : index == 2 ? "common_rank_2nd" : "common_rank_3rd";
                  baseUI.SetImageSprite(rankNumImg, GameConst.ImageCommonPath, spriteName);
              }
              else
              {
                  rankNumImg.gameObject.SetActive(false);
                  rankNumTxt.gameObject.SetActive(true);
                  rankNumBg?.SetActive(true);
                  rankNumTxt.text = $"{cfg.Num[0]} - {cfg.Num[1]}";
              }
              rewardObj.baseUI = baseUI;
              rewardObj.RefreshRewards(cfg.Reward);
          }*/

        public void Refresh(List<int> nums, List<Reward> rewards)
        {
            if (nums.Count == 1 && nums[0] <= 3)
            {
                var index = nums[0];
                rankNumImg.gameObject.SetActive(true);
                rankNumTxt.gameObject.SetActive(false);
                rankNumBg?.SetActive(false);
                string spriteName = index == 1 ? "common_rank_1st" : index == 2 ? "common_rank_2nd" : "common_rank_3rd";
                baseUI.SetImageSprite(rankNumImg, GameConst.ImageCommonPath, spriteName);
            }
            else
            {
                rankNumImg.gameObject.SetActive(false);
                rankNumTxt.gameObject.SetActive(true);
                rankNumBg?.SetActive(true);
                rankNumTxt.text = $"{nums[0]} - {nums[1]}";
            }
            rewardObj.baseUI = baseUI;
            rewardObj.RefreshRewards(rewards);
        }
    }
}
#endif  // [disabled]
