using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class ArenaTopRoleRankObj : ArenaTopRoleRankObjBase
	{
        private int roleId;

        public override void Init()
        {
            base.Init();
        }

        public void Refresh(NormalRankInfo rankInfo, CampDigestDetail campDigest)
        {
            int nowRoleId = rankInfo.RoleDigest.RoleId;
            bool sameRole = nowRoleId == roleId;
            roleId = nowRoleId;
            campDigest.WeaponInfo.TryGetValue(roleId, out var weaponInfo);
            //string guildSimpleName = rankInfo.RoleDigest.GuildShortName;
            string playerName = rankInfo.RoleDigest.Name;
            e_usernameTxt.text = playerName; //string.IsNullOrEmpty(guildSimpleName) ? playerName : $"[{guildSimpleName}]{playerName}";
            e_atcTxt.text = GameUtils.Num2Str(rankInfo.RoleDigest.Power);
            e_scoreTxt.text = rankInfo.Score.ToString();
            e_gradeTxt.text = rankInfo.RoleDigest.LeaderLv.ToString();
            var scoreCfg = DataCenter.ArenaData.GetArenaScoreCfgByScore(rankInfo.Score);
            e_rankGradeTxt.text = ConfigCenter.ArenaScoreLanguageCfgColl.GetDataById(scoreCfg.Id).ArenaLv;
            baseUI.SetImageSprite(e_rankIconImg, GameConst.ImageArenaPath, scoreCfg.RankIcon);

            //var head_cfg = ConfigCenter.HeadIconCfgColl.GetDataById(rankInfo.RoleDigest.Avatar);
            if (!sameRole)
            {
                int heroId = DataCenter.RoleData.GetCurHeroId();
                GameUtils.RemoveAllChildren(e_spineRtf);
                int weaponId = GameUtils.ParseWeaponId(heroId, campDigest);
                GameUtils.LoadHeroSpine(baseUI, heroId, e_spineRtf, null, weaponId);
            }
        }
    }
}
