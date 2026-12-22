#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using Qd.Proto;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class CommonPlayerDataObj : CommonPlayerDataObjBase
    {
        public CommonHeadRObj headRObj;

        public override void Init()
        {
            base.Init();
            headRObj.SetBaseUI(baseUI);
            headRObj.Init();
        }

        public void Refresh(NormalRankInfo rankInfo)
        {
            string playerName = rankInfo.RoleDigest.Name;
            e_usernameTxt.text =
                playerName; //string.IsNullOrEmpty(guildSimpleName) ? playerName : $"[{guildSimpleName}]{playerName}";
            e_atcTxt.text = GameUtils.Num2Str(rankInfo.RoleDigest.Power);
            e_gradeTxt.text = GameUtils.Num2Str(rankInfo.RoleDigest.LeaderLv);
            e_titleTxt.text = GameUtils.GetTitleName(rankInfo.RoleDigest.Title);
            headRObj.Refresh(rankInfo.RoleDigest.Avatar, rankInfo.RoleDigest.RoleId, true);
        }
        
        public void Refresh(GuildBossRankRoleScore rankInfo)
        {
            string playerName = rankInfo.RoleDigest.Name;
            e_usernameTxt.text =
                playerName; //string.IsNullOrEmpty(guildSimpleName) ? playerName : $"[{guildSimpleName}]{playerName}";
            e_atcTxt.text = GameUtils.Num2Str(rankInfo.RoleDigest.Power);
            e_gradeTxt.text = GameUtils.Num2Str(rankInfo.RoleDigest.LeaderLv);
            e_titleTxt.text = GameUtils.GetTitleName(rankInfo.RoleDigest.Title);
            headRObj.Refresh(rankInfo.RoleDigest.Avatar, rankInfo.RoleDigest.RoleId, true);
        }

        public void RefreshSelf()
        {
            string playerName = DataCenter.RoleData.CurRole.Name;
            e_usernameTxt.text = playerName;
            e_atcTxt.text = GameUtils.Num2Str(DataCenter.RoleData.Power);
            e_gradeTxt.text = GameUtils.Num2Str(DataCenter.RoleData.RoleLv);
            e_titleTxt.text = GameUtils.GetTitleName(DataCenter.TitleData.CurTitle);

            headRObj.Refresh(DataCenter.RoleData.CurRole.Logo,DataCenter.RoleData.CurRole.Id,canClick: false);
        }
    }
}
#endif  // [disabled]
