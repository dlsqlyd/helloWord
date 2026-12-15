using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Data;
using Slot.Config;
using System;

namespace Slot.Game
{
	public class ArenaHistoryListUICell : ArenaHistoryListUICellBase
	{
        public CommonHeadRObj HeadObj;
        private PlayerBtLog curPlayer;

        public override void Init()
        {
            base.Init();
            HeadObj.SetBaseUI(baseUI);
            HeadObj.Init();
        }

        public void Refresh(BtLogSingleArena logInfo)
        {
            if (logInfo.AtkRoleId == DataCenter.RoleData.CurRole.Id)   //我是攻击方，展示防守方信息
            {
                curPlayer = logInfo.DefPlayerInfo;
                e_fightTypeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips12);
                e_fightTypeDefGo.SetActive(false);
                long changeScore = logInfo.AtkScoreCa;
                e_rankScoreChangeTxt.text = changeScore >= 0 ? $"+{changeScore}" : changeScore.ToString();
                e_defeatMaskGo.SetActive(!logInfo.IsWin);
                HeadObj.isBot = logInfo.DefIsBot;
                e_rankScoreChangeTxt.color = changeScore >= 0 ? Color.yellow : new Color(0.54f, 0.71f, 0.88f, 1);
            }
            else
            {
                curPlayer = logInfo.AtkPlayerInfo;
                HeadObj.isBot = logInfo.DefIsBot;
                e_fightTypeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips13);
                e_fightTypeAtkGo.SetActive(false);
                long changeScore = logInfo.DefScoreCa;
                e_rankScoreChangeTxt.text = changeScore >= 0 ? $"+{changeScore}" : changeScore.ToString();
                e_defeatMaskGo.SetActive(logInfo.IsWin);
                e_rankScoreChangeTxt.color = changeScore >= 0 ? Color.yellow : new Color(0.54f, 0.71f, 0.88f, 1);
            }

            HeadObj.Refresh(curPlayer.RoleDigest.Avatar, curPlayer.RoleDigest.RoleId, true);
            var cfg = DataCenter.ArenaData.GetArenaScoreCfgByScore(curPlayer.Score);

            baseUI.SetImageSprite(e_rankIconImg, GameConst.ImageArenaPath, cfg.RankIcon);

            if (logInfo.DefIsBot)
            {
                e_usernameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRobotName);
            }
            else
            {
                string playerName = curPlayer.RoleDigest.Name;
                //string guildSimpleName = curPlayer.RoleDigest.GuildShortName;
                e_usernameTxt.text = playerName;//string.IsNullOrEmpty(guildSimpleName) ? playerName : $"[{guildSimpleName}]{playerName}";
            }
            e_gradeTxt.text = curPlayer.CampDigest.Leader.LeaderLv.ToString();
            e_atcTxt.text = GameUtils.Num2Str(curPlayer.CampDigest.SoloForm.Power);
            e_rankScoreTxt.text = curPlayer.Score.ToString();
            e_rankStageTxt.text = ConfigCenter.ArenaScoreLanguageCfgColl.GetDataById(cfg.Id).ArenaLv;

            var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            long seconds = Convert.ToInt64(ts.TotalSeconds) - logInfo.LogAt;
            e_fightTimeTxt.text = GameUtils.FormatTimeNow(seconds);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_rankScoreLayoutRtf);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_fightLayoutRtf);
        }

        protected override void OnClickBtn()
        {
        }
    }
}
