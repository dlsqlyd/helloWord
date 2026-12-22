#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class GuildJoinUICell : GuildJoinUICellBase
	{
        public GuildFlagObj FlagObj;
        private GuildEntity guild;

        public override void Init()
        {
            base.Init();
            FlagObj.SetBaseUI(baseUI);
            FlagObj.Init();
        }

        public void Refresh(GuildEntity guild)
        {
            this.guild = guild;

            e_applyBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild18);
            e_revokeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild20);
            e_joinBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild19);

            FlagObj.Refresh(guild.Logo, false, guild.Level);
            e_nameTxt.text = guild.Name;
            e_memberTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild49)}:{guild.MemberCount}/{guild.MaxMemberCount}";
            e_strengthTxt.text = GameUtils.Num2Str(guild.Power);

            bool applied = guild.ApplyRoleIds.Contains(DataCenter.RoleData.CurRole.Id);
            e_applyBtn.gameObject.SetActive(!applied && guild.JoinType == GuildJoinType.Apply);
            e_joinBtn.gameObject.SetActive(!applied && guild.JoinType == GuildJoinType.Direct);
            e_revokeBtn.gameObject.SetActive(applied);
            e_btnsGo.SetActive(true);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_memberNodeRtf);
        }

        protected override void OnApplyBtn()
        {
            // 申请
            GuildController.Instance.SendGuildApply(guild.Id, GuildApplyType.Apply);
        }

        protected override void OnJoinBtn()
        {
            // 直接加入
            if (guild.MemberCount >= guild.MaxMemberCount)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild97));
                return;
            }

            GuildController.Instance.SendGuildJoin(guild.Id);
        }

        protected override void OnRevokeBtn()
        {
            // 撤回申请
            GuildController.Instance.SendGuildApply(guild.Id, GuildApplyType.Revoke);
        }

        protected override void OnBtn()
        {
            //GuildController.Instance.OpenGuildDetailUI(guild.Id, true);
        }
    }
}

#endif  // [disabled]
