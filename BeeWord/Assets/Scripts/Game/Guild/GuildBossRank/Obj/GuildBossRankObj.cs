#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class GuildBossRankObj : GuildBossRankObjBase
    {
        private GuildDataHub dataHub => DataCenter.GuildData;

        public UIPreRewardsObj preRewardsObj;

        public CommonPlayerDataObj commonPlayerDataObj;

        public override void Init()
        {
            preRewardsObj.baseUI = baseUI;
            preRewardsObj.Init();
            commonPlayerDataObj.SetBaseUI(baseUI);
            commonPlayerDataObj.Init();
        }

        public void Refresh(GuildBossRankUI.TabType tabType, int index)
        {
            e_dmgTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips5);
            switch (tabType)
            {
                case GuildBossRankUI.TabType.Reward:
                    var rankList = ConfigCenter.GuildBossRankCfgColl.GetDataById(index + 1).Num;
                    if (rankList.Count == 2)
                    {
                        e_rankTxt.text = rankList[0] + "-" + rankList[1];
                    }
                    else
                    {
                        e_rankTxt.text = rankList[0] + "";
                    }

                    preRewardsObj.gameObject.SetActive(true);
                    preRewardsObj.RefreshRewards(ConfigCenter.GuildBossRankCfgColl.GetDataById(index + 1).Reward,
                        center: false);
                    break;
                case GuildBossRankUI.TabType.GuildRank:
                    var guildData = dataHub.GuildBossGuildRankList[index];
                    e_rankTxt.text = guildData.Index.ToString();
                    var logo = guildData.GuildDigest.IconId;
                    baseUI.SetImageSprite(e_flagImg, GameConst.IconGuildFlagPath, $"guild_flag_{logo / 100}");
                    baseUI.SetImageSprite(e_patternImg, GameConst.IconGuildFlagPath, $"guild_pattern_{logo % 10}");
                    e_guildNameTxt.text = guildData.GuildDigest.Name;
                    LayoutRebuilder.ForceRebuildLayoutImmediate(e_guildNameTxt.transform.parent.GetComponent<RectTransform>());
                    //boss等级显示公会的boss等级
                    var monsterId = ConfigCenter.GuildBossCfgColl.GetDataById(guildData.GuildDigest.BossLv).MonsterId;
                    var language = ConfigCenter.MonsterLanguageCfgColl.GetDataById(monsterId);
                    e_bossGradeTxt.text = language.Name;
                    e_bossGradeNumTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13), 
                        guildData.GuildDigest.BossLv);
                    e_dmgNumTxt.text = GameUtils.Num2Str(guildData.Score);
                    preRewardsObj.gameObject.SetActive(false);
                    break;
                case GuildBossRankUI.TabType.Rank:
                    var data = dataHub.GuildBossRoleRankList[index];
                    e_rankTxt.text = data.Index.ToString();
                    commonPlayerDataObj.Refresh(data);
                    e_dmgNumTxt.text = GameUtils.Num2Str(data.Score);
                    preRewardsObj.gameObject.SetActive(false);
                    break;
            }
        }

        public void RefreshSelf(GuildBossRankUI.TabType tabType, RankSelfInfo rankInfo)
        {
            e_dmgTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips5);
            switch (tabType)
            {
                case GuildBossRankUI.TabType.Reward:
                    if (rankInfo == null || rankInfo.Score <= 0)
                    {
                        e_rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips21);
                    }
                    else
                    {
                        e_rankTxt.text = rankInfo.Index.ToString();
                        for (int i = 0; i < ConfigCenter.GuildBossRankCfgColl.Count; i++)
                        {
                            var nums = ConfigCenter.GuildBossRankCfgColl.GetDataById(i + 1).Num;
                            if (nums.Count == 1)
                            {
                                if (rankInfo.Index == nums[0])
                                {
                                    preRewardsObj.RefreshRewards(
                                        ConfigCenter.GuildBossRankCfgColl.GetDataById(i + 1).Reward, center: false);
                                }
                            }
                            else
                            {
                                if (rankInfo.Index >= nums[0] && rankInfo.Index <= nums[1])
                                {
                                    preRewardsObj.RefreshRewards(
                                        ConfigCenter.GuildBossRankCfgColl.GetDataById(i + 1).Reward, center: false);
                                }
                            }
                        }
                    }


                    break;
                case GuildBossRankUI.TabType.GuildRank:
                    if (rankInfo == null || rankInfo.Score <= 0)
                    {
                        e_rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips21);
                    }
                    else
                    {
                        e_rankTxt.text = rankInfo.Index.ToString();
                    }
                    var selfGuild = DataCenter.GuildData.SelfGuild;
                    var logo = selfGuild.Logo;
                    baseUI.SetImageSprite(e_flagImg, GameConst.IconGuildFlagPath, $"guild_flag_{logo / 100}");
                    baseUI.SetImageSprite(e_patternImg, GameConst.IconGuildFlagPath, $"guild_pattern_{logo % 10}");
                    e_guildNameTxt.text = selfGuild.Name;
                    e_dmgNumTxt.text = GameUtils.Num2Str(rankInfo.Score);
                    var monsterId = selfGuild.BossMonsterId;
                    var language = ConfigCenter.MonsterLanguageCfgColl.GetDataById(monsterId);
                    e_bossGradeNumTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, selfGuild.BossLevel);
                    e_bossGradeTxt.text = language.Name;
                    break;
                case GuildBossRankUI.TabType.Rank:
                    if (rankInfo == null || rankInfo.Score <= 0)
                    {
                        e_rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips21);
                    }
                    else
                    {
                        e_rankTxt.text = rankInfo.Index.ToString();
                    }
                    commonPlayerDataObj.RefreshSelf();
                    e_dmgNumTxt.text = GameUtils.Num2Str(rankInfo.Score);
                    break;
            }
        }
    }
}
#endif  // [disabled]
