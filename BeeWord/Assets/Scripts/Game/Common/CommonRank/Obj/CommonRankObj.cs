#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class CommonRankObj : CommonRankObjBase
	{
        public CommonHeadRObj HeadObj;

        public override void Init()
        {
            base.Init();
            HeadObj.SetBaseUI(baseUI);
            HeadObj.Init();

        }
        public void Refresh(NormalRankInfo rankInfo)
        {
            e_rankTxt.text = rankInfo.Index.ToString();
            //string guildSimpleName = rankInfo.RoleDigest.GuildShortName;
            string playerName = rankInfo.RoleDigest.Name;
            e_usernameTxt.text = playerName;//string.IsNullOrEmpty(guildSimpleName) ? playerName : $"[{guildSimpleName}]{playerName}";
            e_atcTxt.text = GameUtils.Num2Str(rankInfo.RoleDigest.Power);
            e_scoreTxt.text = rankInfo.Score.ToString();
            e_titleTxt.text = GameUtils.GetTitleName(rankInfo.RoleDigest.Title);
            e_gradeTxt.text = rankInfo.RoleDigest.LeaderLv.ToString();
            HeadObj.Refresh(rankInfo.RoleDigest.Avatar, rankInfo.RoleDigest.RoleId, true);

            var scoreCfg = DataCenter.ArenaData.GetArenaScoreCfgByScore(rankInfo.Score);
            e_rankGradeTxt.text = ConfigCenter.ArenaScoreLanguageCfgColl.GetDataById(scoreCfg.Id).ArenaLv;
            baseUI.SetImageSprite(e_rankIconImg, GameConst.ImageArenaPath, scoreCfg.RankIcon);

        }

        public void Refresh(RankSelfInfo rankInfo)
        {
            if (rankInfo == null || rankInfo.Score <= 0)
            {
                e_rankTxt.text = "---";
                e_rankIconImg.gameObject.SetActive(false);
                e_rankGradeTxt.text = "";
            }
            else
            {
                e_rankTxt.text = rankInfo.Index + "";

                var scoreCfg = DataCenter.ArenaData.GetArenaScoreCfgByScore(rankInfo.Score);
                e_rankGradeTxt.text = ConfigCenter.ArenaScoreLanguageCfgColl.GetDataById(scoreCfg.Id).ArenaLv;
                e_rankIconImg.gameObject.SetActive(true);
                baseUI.SetImageSprite(e_rankIconImg, GameConst.ImageArenaPath, scoreCfg.RankIcon);
                e_scoreTxt.text = rankInfo.Score.ToString();
            }

            e_atcTxt.text = GameUtils.Num2Str(DataCenter.RoleData.Power);
            string playerName = DataCenter.RoleData.CurRole.Name;
            //string guildSimpleName = DataCenter.GuildDataHub.SelfGuild?.SimpleName ?? string.Empty;
            //e_usernameTxt.text = string.IsNullOrEmpty(guildSimpleName) ? playerName : $"[{guildSimpleName}]{playerName}";
            e_usernameTxt.text = playerName;
            e_titleTxt.text = GameUtils.GetTitleName(DataCenter.TitleData.CurTitle);
            HeadObj.Refresh(DataCenter.RoleData.CurRole.Logo, DataCenter.RoleData.CurRole.Id, false);
            e_gradeTxt.text = DataCenter.RoleData.RoleLv.ToString();

        }
    }
}

#endif  // [disabled]
