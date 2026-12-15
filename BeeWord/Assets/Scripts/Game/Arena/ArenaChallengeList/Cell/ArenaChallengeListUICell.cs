using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class ArenaChallengeListUICell : ArenaChallengeListUICellBase
	{
        public CommonHeadRObj headObj;
        private RecommendRankPer rankInfo;

        public override void Init()
        {
            base.Init();
            headObj.SetBaseUI(baseUI);
            headObj.Init();
        }
        public void Refresh(RecommendRankPer rankInfo)
        {
            this.rankInfo = rankInfo;
            var campDigest = rankInfo.CampDigest;
            e_gradeTxt.text = campDigest.Leader.LeaderLv.ToString();
            var cfg = DataCenter.ArenaData.GetArenaScoreCfgByScore(rankInfo.Score);
            if (rankInfo.IsRobot)
            {
                e_usernameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRobotName);
            }
            else
            {
                //string guildSimpleName = rankInfo.RoleDigest.GuildShortName;
                string playerName = rankInfo.RoleDigest.Name;
                e_usernameTxt.text = playerName;//string.IsNullOrEmpty(guildSimpleName) ? playerName : $"[{guildSimpleName}]{playerName}";
            }

            e_atcTxt.text = GameUtils.Num2Str(campDigest.SoloForm?.Power ?? 0);
            e_rankScoreTxt.text = rankInfo.Score.ToString();
            e_rankStageTxt.text = ConfigCenter.ArenaScoreLanguageCfgColl.GetDataById(cfg.Id).ArenaLv;

            baseUI.SetImageSprite(e_rankIconImg, GameConst.ImageArenaPath, cfg.RankIcon);

            headObj.Refresh(rankInfo.RoleDigest.Avatar, rankInfo.RoleDigest.RoleId, true);
            headObj.isBot = rankInfo.IsRobot;

            e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChallenge);

            int maxFreeTimes = DataCenter.ArenaData.MaxFreeTimes;
            //没有免费次数
            if (DataCenter.ArenaData.FreeTimes >= maxFreeTimes)
            {
                long ticketNum = DataCenter.ArenaData.Ticket;
                int costNum = 1;
                bool enough = ticketNum >= costNum;
                if (enough)
                {
                    e_challengeRemainTxt.text = $"<color={GameConst.Green1Golor}>{ticketNum}</color>/{costNum}";
                }
                else
                {
                    e_challengeRemainTxt.text = $"<color={GameConst.Red1Color}>{ticketNum}</color>/{costNum}";
                }
            }
            else
            {
                //e_challengeRemainTxt.text = $"{DataCenter.ArenaDataHub.FreeTicket} /{maxFreeTimes}";
                e_challengeRemainTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFree);
            }
            var _cfg = ConfigCenter.ItemCfgColl.GetDataById(ItemConst.ArenaTicket);
            baseUI.SetImageSprite(e_costIconImg, GameConst.IconItemPath, _cfg.Icon);
        }

        protected override void OnChallengeBtn()
        {
            long ticketNum = DataCenter.ArenaData.Ticket;
            //门票不足 且 免费挑战次数不足
            if (ticketNum <= 0 && DataCenter.ArenaData.FreeTicket <= 0)
            {
                //可以购买挑战次数
                if (DataCenter.ArenaData.BuyTimes < DataCenter.ArenaData.TicketDimondsCfg.Value)
                {
                    ArenaController.Instance.OpenArenaBuyTicketUI();
                }
                else
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaChallengeTips));
            }
            else
            {
                // 打开竞技场进攻阵容界面
                var atkForm = DataCenter.ArenaData.GetArenaForm(1, ArenaFormModeType.ATK_Mode);
                FormationUIData uiData = new FormationUIData(FormationUIType.Arena, ArenaFormModeType.ATK_Mode);
                uiData.SelfFormInfo = atkForm;
                uiData.OtherRoleInfoEntity = DataCenter.PlayerInfoData.Get(rankInfo.RoleDigest.RoleId);
                ArenaController.Instance.OpenArenaFormationUI(uiData);
            }
        }
    }
}
