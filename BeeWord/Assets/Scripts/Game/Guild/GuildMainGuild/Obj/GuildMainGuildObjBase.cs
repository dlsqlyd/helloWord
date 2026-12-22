#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildMainGuildObjBase : UIObject
	{
		public GameObject e_safeGo; //root/e_safe_go
		public RESlider e_expSlider; //root/e_safe_go/level_node/bg_exp/e_exp_slider
		public TextMeshProUGUI e_expValueTxt; //root/e_safe_go/level_node/bg_exp/e_exp_value_txt
		public TextMeshProUGUI e_levelTxt; //root/e_safe_go/level_node/e_level_txt
		public TextMeshProUGUI e_nameTxt; //root/e_safe_go/line_name/e_name_txt
		public UIClickEvent e_editorBtn; //root/e_safe_go/line_name/e_editor_btn
		public TextMeshProUGUI e_idTxt; //root/e_safe_go/line_id/e_id_txt
		public UIClickEvent e_copyBtn; //root/e_safe_go/line_id/e_copy_btn
		public UIState e_authorityState; //root/e_safe_go/e_authority_state
		public UIClickEvent e_applyBtn; //root/e_safe_go/e_apply_btn
		public TextMeshProUGUI e_applyTxt; //root/e_safe_go/e_apply_btn/e_apply_txt
		public UIClickEvent e_noticeBtn; //root/e_safe_go/e_notice_btn
		public TextMeshProUGUI e_noticeTxt; //root/e_safe_go/e_notice_btn/e_notice_txt
		public UIClickEvent e_exitBtn; //root/e_safe_go/e_exit_btn
		public TextMeshProUGUI e_exitTxt; //root/e_safe_go/e_exit_btn/e_exit_txt
		public UIClickEvent e_dissolveBtn; //root/e_safe_go/e_dissolve_btn
		public TextMeshProUGUI e_dissolveTxt; //root/e_safe_go/e_dissolve_btn/e_dissolve_txt
		public TextMeshProUGUI e_noticeTitleTxt; //root/e_safe_go/notice_title_node/e_notice_title_txt
		public TextMeshProUGUI e_noticeValueTxt; //root/e_safe_go/notice_go/notice_go/e_notice_value_txt
		public UIClickEvent e_logBtn; //root/e_safe_go/notice_go/e_log_btn
		public GameObject e_logMarkGo; //root/e_safe_go/notice_go/e_log_mark_go
		public RectTransform e_memberBgRtf; //root/e_safe_go/bg_member/e_member_bg_rtf
		public TextMeshProUGUI e_memberListTxt; //root/e_safe_go/bg_member/member_title_node/e_member_list_txt
		public TextMeshProUGUI e_memberNameTxt; //root/e_safe_go/bg_member/e_member_name_txt
		public TextMeshProUGUI e_memberContributeTxt; //root/e_safe_go/bg_member/e_member_contribute_txt
		public UIClickEvent e_contributeExchangeBtn; //root/e_safe_go/bg_member/e_contribute_exchange_btn
		public TextMeshProUGUI e_memberStateTxt; //root/e_safe_go/bg_member/e_member_state_txt
		public REScrollRectBase e_memberScroll; //root/e_safe_go/bg_member/e_member_scroll
		public BaseCell e_memberCell; //root/e_safe_go/bg_member/e_member_scroll/viewport/content/e_member_cell
		public UIClickEvent e_shopBtn; //root/shop_btn1/e_shop_btn
		public TextMeshProUGUI e_shopTxt; //root/shop_btn1/e_shop_btn/e_shop_txt
		public UIClickEvent e_buildBtn; //root/build_btn1/e_build_btn
		public TextMeshProUGUI e_buildTxt; //root/build_btn1/e_build_btn/e_build_txt
		public UIClickEvent e_buildGreyBtn; //root/build_btn1/e_build_grey_btn
		public TextMeshProUGUI e_buildGreyBtnTxt; //root/build_btn1/e_build_grey_btn/e_build_grey_btn_txt
		public override void Init()
		{
			e_editorBtn.AddClickListener(OnEditorBtn);
			e_copyBtn.AddClickListener(OnCopyBtn);
			e_applyBtn.AddClickListener(OnApplyBtn);
			e_noticeBtn.AddClickListener(OnNoticeBtn);
			e_exitBtn.AddClickListener(OnExitBtn);
			e_dissolveBtn.AddClickListener(OnDissolveBtn);
			e_logBtn.AddClickListener(OnLogBtn);
			e_contributeExchangeBtn.AddClickListener(OnContributeExchangeBtn);
			e_shopBtn.AddClickListener(OnShopBtn);
			e_buildBtn.AddClickListener(OnBuildBtn);
			e_buildGreyBtn.AddClickListener(OnBuildGreyBtn);
			e_memberScroll.SetOnInstantiateCellAction(OnMemberScrollInit);
			e_memberScroll.SetRefreshAction(OnMemberScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnEditorBtn()
		{
		}
		protected virtual void OnCopyBtn()
		{
		}
		protected virtual void OnApplyBtn()
		{
		}
		protected virtual void OnNoticeBtn()
		{
		}
		protected virtual void OnExitBtn()
		{
		}
		protected virtual void OnDissolveBtn()
		{
		}
		protected virtual void OnLogBtn()
		{
		}
		protected virtual void OnContributeExchangeBtn()
		{
		}
		protected virtual void OnShopBtn()
		{
		}
		protected virtual void OnBuildBtn()
		{
		}
		protected virtual void OnBuildGreyBtn()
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
	public class GuildMainGuildObjMemberCellBase : BaseCell
	{
		public UIClickEvent e_bgBtn; //root/guild_main_guild_obj/e_safe_go/bg_member/e_member_scroll/viewport/content/e_member_cell/e_bg_btn
		public CircleImage e_headCimg; //root/guild_main_guild_obj/e_safe_go/bg_member/e_member_scroll/viewport/content/e_member_cell/head_bg_img/e_head_cimg
		public TextMeshProUGUI e_nameTxt; //root/guild_main_guild_obj/e_safe_go/bg_member/e_member_scroll/viewport/content/e_member_cell/e_name_txt
		public TextMeshProUGUI e_levelTxt; //root/guild_main_guild_obj/e_safe_go/bg_member/e_member_scroll/viewport/content/e_member_cell/e_level_txt
		public TextMeshProUGUI e_contributeTxt; //root/guild_main_guild_obj/e_safe_go/bg_member/e_member_scroll/viewport/content/e_member_cell/e_contribute_txt
		public TextMeshProUGUI e_stateTxt; //root/guild_main_guild_obj/e_safe_go/bg_member/e_member_scroll/viewport/content/e_member_cell/e_state_txt
		public Image e_presidentImg; //root/guild_main_guild_obj/e_safe_go/bg_member/e_member_scroll/viewport/content/e_member_cell/e_president_img
		public Image e_vicepresidentImg; //root/guild_main_guild_obj/e_safe_go/bg_member/e_member_scroll/viewport/content/e_member_cell/e_vicepresident_img
		public TextMeshProUGUI e_titleTxt; //root/guild_main_guild_obj/e_safe_go/bg_member/e_member_scroll/viewport/content/e_member_cell/e_title_txt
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
