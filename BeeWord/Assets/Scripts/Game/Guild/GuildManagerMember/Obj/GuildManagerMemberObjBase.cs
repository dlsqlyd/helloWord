#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildManagerMemberObjBase : UIObject
	{
		public GameObject e_flagEffectGo; //root/bg_img/flag_node/e_flag_effect_go
		public TextMeshProUGUI e_guildNameTitleTxt; //root/bg_img/guild_info_node/guild_name/e_guild_name_title_txt
		public TextMeshProUGUI e_guildNameTxt; //root/bg_img/guild_info_node/guild_name/e_guild_name_txt
		public UIClickEvent e_nameEditBtn; //root/bg_img/guild_info_node/guild_name/e_name_edit_btn
		public UIClickEvent e_exitGuildBtn; //root/bg_img/guild_info_node/guild_name/e_exit_guild_btn
		public TextMeshProUGUI e_guildIdTitleTxt; //root/bg_img/guild_info_node/guild_id/e_guild_id_title_txt
		public TextMeshProUGUI e_guildIdTxt; //root/bg_img/guild_info_node/guild_id/e_guild_id_txt
		public UIClickEvent e_copyBtn; //root/bg_img/guild_info_node/guild_id/e_copy_btn
		public Image e_expSliderImg; //root/bg_img/guild_info_node/level_node/bg_exp/e_exp_slider_img
		public TextMeshProUGUI e_expValueTxt; //root/bg_img/guild_info_node/level_node/bg_exp/e_exp_value_txt
		public TextMeshProUGUI e_levelTxt; //root/bg_img/guild_info_node/level_node/e_level_txt
		public UIClickEvent e_disbandBtn; //root/bg_img/guild_info_node/e_disband_btn
		public TextMeshProUGUI e_disbandBtnTxt; //root/bg_img/guild_info_node/e_disband_btn/e_disband_btn_txt
		public GameObject e_safeGo; //root/e_safe_go
		public TextMeshProUGUI e_noticeTitleTxt; //root/notice_node/notice_title_bg/e_notice_title_txt
		public TextMeshProUGUI e_noticeValueTxt; //root/notice_node/e_notice_value_txt
		public UIClickEvent e_noticeEditMarkBtn; //root/notice_node/e_notice_edit_mark_btn
		public UIClickEvent e_noticeEditBtn; //root/notice_node/e_notice_edit_btn
		public GameObject e_noneNoticeGo; //root/notice_node/e_none_notice_go
		public TextMeshProUGUI e_noticeNoneTxt; //root/notice_node/e_none_notice_go/e_notice_none_txt
		public TextMeshProUGUI e_memberTitleTxt; //root/member_node/member_title_bg/e_member_title_txt
		public TextMeshProUGUI e_memberNameTxt; //root/member_node/e_member_name_txt
		public TextMeshProUGUI e_memberContributeTxt; //root/member_node/e_member_contribute_txt
		public UIClickEvent e_contributeExchangeBtn; //root/member_node/e_contribute_exchange_btn
		public TextMeshProUGUI e_memberStateTxt; //root/member_node/e_member_state_txt
		public REScrollRectBase e_memberScroll; //root/member_node/e_member_scroll
		public BaseCell e_memberCell; //root/member_node/e_member_scroll/viewport/content/e_member_cell
		public override void Init()
		{
			e_nameEditBtn.AddClickListener(OnNameEditBtn);
			e_exitGuildBtn.AddClickListener(OnExitGuildBtn);
			e_copyBtn.AddClickListener(OnCopyBtn);
			e_disbandBtn.AddClickListener(OnDisbandBtn);
			e_noticeEditMarkBtn.AddClickListener(OnNoticeEditMarkBtn);
			e_noticeEditBtn.AddClickListener(OnNoticeEditBtn);
			e_contributeExchangeBtn.AddClickListener(OnContributeExchangeBtn);
			e_memberScroll.SetOnInstantiateCellAction(OnMemberScrollInit);
			e_memberScroll.SetRefreshAction(OnMemberScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnNameEditBtn()
		{
		}
		protected virtual void OnExitGuildBtn()
		{
		}
		protected virtual void OnCopyBtn()
		{
		}
		protected virtual void OnDisbandBtn()
		{
		}
		protected virtual void OnNoticeEditMarkBtn()
		{
		}
		protected virtual void OnNoticeEditBtn()
		{
		}
		protected virtual void OnContributeExchangeBtn()
		{
		}
		protected virtual void OnMemberScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnMemberScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GuildManagerMemberObjMemberCellBase : BaseCell
	{
		public TextMeshProUGUI e_levelTxt; //root/guild_manager_member_obj/member_node/e_member_scroll/viewport/content/e_member_cell/Image/e_level_txt
		public TextMeshProUGUI e_nameTxt; //root/guild_manager_member_obj/member_node/e_member_scroll/viewport/content/e_member_cell/e_name_txt
		public TextMeshProUGUI e_powerTxt; //root/guild_manager_member_obj/member_node/e_member_scroll/viewport/content/e_member_cell/power_node/e_power_txt
		public TextMeshProUGUI e_contributeTxt; //root/guild_manager_member_obj/member_node/e_member_scroll/viewport/content/e_member_cell/e_contribute_txt
		public TextMeshProUGUI e_stateTxt; //root/guild_manager_member_obj/member_node/e_member_scroll/viewport/content/e_member_cell/e_state_txt
		public Image e_presidentImg; //root/guild_manager_member_obj/member_node/e_member_scroll/viewport/content/e_member_cell/e_president_img
		public Image e_vicepresidentImg; //root/guild_manager_member_obj/member_node/e_member_scroll/viewport/content/e_member_cell/e_vicepresident_img
		public TextMeshProUGUI e_titleTxt; //root/guild_manager_member_obj/member_node/e_member_scroll/viewport/content/e_member_cell/e_title_txt
		public UIClickEvent e_bgBtn; //root/guild_manager_member_obj/member_node/e_member_scroll/viewport/content/e_member_cell/e_bg_btn
		public virtual void Init()
		{
			e_bgBtn.AddClickListener(OnBgBtn);
		}
		protected virtual void OnBgBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}

#endif  // [disabled]
