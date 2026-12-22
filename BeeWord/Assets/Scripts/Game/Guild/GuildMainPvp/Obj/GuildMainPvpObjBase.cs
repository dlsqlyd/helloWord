#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildMainPvpObjBase : UIObject
	{
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_helpBtn; //root/e_safe_go/e_help_btn
		public TextMeshProUGUI e_titleTxt; //root/e_safe_go/e_title_txt
		public UIClickEvent e_logBtn; //root/e_safe_go/e_log_btn
		public TextMeshProUGUI e_logBtnTxt; //root/e_safe_go/e_log_btn/e_log_btn_txt
		public TextMeshProUGUI e_timeTxt; //root/e_safe_go/time_bg_img/e_time_txt
		public GameObject e_rankGo; //root/e_safe_go/e_rank_go
		public GameObject e_noDataGo; //root/e_safe_go/e_rank_go/e_no_data_go
		public TextMeshProUGUI e_noDataTxt; //root/e_safe_go/e_rank_go/e_no_data_go/dialog_bg/e_no_data_txt
		public TextMeshProUGUI e_rankTitleTxt; //root/e_safe_go/e_rank_go/title_node/Image/e_rank_title_txt
		public RectTransform e_contentBgRtf; //root/e_safe_go/e_rank_go/e_content_bg_rtf
		public GameObject e_titleBtnGo; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_title_btn_go
		public UIState e_titleState; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_title_btn_go/e_title_state
		public UIClickEvent e_rankSingleBtn; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_title_btn_go/e_title_state/e_rank_single_btn
		public TextMeshProUGUI e_singleTitleTxt; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_title_btn_go/e_title_state/e_rank_single_btn/e_single_title_txt
		public UIClickEvent e_rankGuildBtn; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_title_btn_go/e_title_state/e_rank_guild_btn
		public TextMeshProUGUI e_guildTitleTxt; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_title_btn_go/e_title_state/e_rank_guild_btn/e_guild_title_txt
		public REScrollRectBase e_rankScroll; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_rank_scroll
		public BaseCell e_pvprankCell; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_rank_scroll/viewport/content/e_pvprank_cell
		public GameObject e_selfCellGo; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go
		public TextMeshProUGUI e_lineTxt; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go/e_line_txt
		public GameObject e_applyGo; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go/e_apply_go
		public UIState e_otherInfoState; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go/e_apply_go/e_other_info_state
		public TextMeshProUGUI e_nameTxt; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go/e_apply_go/e_other_info_state/e_name_txt
		public TextMeshProUGUI e_guildNameTxt; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go/e_apply_go/e_other_info_state/e_guild_name_txt
		public TextMeshProUGUI e_serverNameTxt; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go/e_apply_go/e_other_info_state/e_server_name_txt
		public TextMeshProUGUI e_levelTxt; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go/e_apply_go/head_bg_img/e_level_txt
		public Image e_rankNumImg; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go/e_apply_go/e_rank_num_img
		public GameObject e_rankNumGo; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go/e_apply_go/e_rank_num_go
		public TextMeshProUGUI e_rankNumTxt; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go/e_apply_go/e_rank_num_go/e_rank_num_txt
		public TextMeshProUGUI e_pointTxt; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go/e_apply_go/e_point_txt
		public TextMeshProUGUI e_scoreTxt; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go/e_apply_go/e_score_txt
		public GameObject e_notApplyGo; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go/e_not_apply_go
		public TextMeshProUGUI e_notApplyTxt; //root/e_safe_go/e_rank_go/e_content_bg_rtf/e_self_cell_go/e_not_apply_go/e_not_apply_txt
		public GameObject e_bottomGo; //root/e_bottom_go
		public UIClickEvent e_shopBtn; //root/e_bottom_go/shop_bg/e_shop_btn
		public TextMeshProUGUI e_shopTxt; //root/e_bottom_go/shop_bg/e_shop_btn/e_shop_txt
		public UIClickEvent e_rewardBtn; //root/e_bottom_go/reward_bg/e_reward_btn
		public TextMeshProUGUI e_rewardTxt; //root/e_bottom_go/reward_bg/e_reward_btn/e_reward_txt
		public TextMeshProUGUI e_matchCdTimeTxt; //root/e_bottom_go/e_match_cd_time_txt
		public UIClickEvent e_matchBtn; //root/e_bottom_go/match_btn/e_match_btn
		public Image e_iconImg; //root/e_bottom_go/match_btn/e_match_btn/e_icon_img
		public TextMeshProUGUI e_icomNumTxt; //root/e_bottom_go/match_btn/e_match_btn/e_icon_img/e_icom_num_txt
		public TextMeshProUGUI e_matchTxt; //root/e_bottom_go/match_btn/e_match_btn/e_icon_img/e_match_txt
		public TextMeshProUGUI e_matchOtherTxt; //root/e_bottom_go/match_btn/e_match_btn/e_match_other_txt
		public GameObject e_noneGo; //root/e_none_go
		public TextMeshProUGUI e_ruleTitleTxt; //root/e_none_go/rule_node/title_node/Image/e_rule_title_txt
		public TextMeshProUGUI e_introduceTxt; //root/e_none_go/rule_node/bg/e_introduce_txt
		public TextMeshProUGUI e_signupedTxt; //root/e_none_go/signup_btn/e_signuped_txt
		public UIClickEvent e_signupBtn; //root/e_none_go/signup_btn/e_signup_btn
		public TextMeshProUGUI e_signupTxt; //root/e_none_go/signup_btn/e_signup_btn/e_signup_txt
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_logBtn.AddClickListener(OnLogBtn);
			e_rankSingleBtn.AddClickListener(OnRankSingleBtn);
			e_rankGuildBtn.AddClickListener(OnRankGuildBtn);
			e_shopBtn.AddClickListener(OnShopBtn);
			e_rewardBtn.AddClickListener(OnRewardBtn);
			e_matchBtn.AddClickListener(OnMatchBtn);
			e_signupBtn.AddClickListener(OnSignupBtn);
			e_rankScroll.SetOnInstantiateCellAction(OnRankScrollInit);
			e_rankScroll.SetRefreshAction(OnRankScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnLogBtn()
		{
		}
		protected virtual void OnRankSingleBtn()
		{
		}
		protected virtual void OnRankGuildBtn()
		{
		}
		protected virtual void OnShopBtn()
		{
		}
		protected virtual void OnRewardBtn()
		{
		}
		protected virtual void OnMatchBtn()
		{
		}
		protected virtual void OnSignupBtn()
		{
		}
		protected virtual void OnRankScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnRankScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GuildMainPvpObjPvprankCellBase : BaseCell
	{
		public UIState e_otherInfoState; //root/guild_main_pvp_obj/e_safe_go/e_rank_go/e_content_bg_rtf/e_rank_scroll/viewport/content/e_pvprank_cell/e_other_info_state
		public TextMeshProUGUI e_nameTxt; //root/guild_main_pvp_obj/e_safe_go/e_rank_go/e_content_bg_rtf/e_rank_scroll/viewport/content/e_pvprank_cell/e_other_info_state/e_name_txt
		public TextMeshProUGUI e_guildNameTxt; //root/guild_main_pvp_obj/e_safe_go/e_rank_go/e_content_bg_rtf/e_rank_scroll/viewport/content/e_pvprank_cell/e_other_info_state/e_guild_name_txt
		public TextMeshProUGUI e_serverNameTxt; //root/guild_main_pvp_obj/e_safe_go/e_rank_go/e_content_bg_rtf/e_rank_scroll/viewport/content/e_pvprank_cell/e_other_info_state/e_server_name_txt
		public TextMeshProUGUI e_levelTxt; //root/guild_main_pvp_obj/e_safe_go/e_rank_go/e_content_bg_rtf/e_rank_scroll/viewport/content/e_pvprank_cell/head_bg_img/e_level_txt
		public Image e_rankNumImg; //root/guild_main_pvp_obj/e_safe_go/e_rank_go/e_content_bg_rtf/e_rank_scroll/viewport/content/e_pvprank_cell/e_rank_num_img
		public GameObject e_rankNumGo; //root/guild_main_pvp_obj/e_safe_go/e_rank_go/e_content_bg_rtf/e_rank_scroll/viewport/content/e_pvprank_cell/e_rank_num_go
		public TextMeshProUGUI e_rankNumTxt; //root/guild_main_pvp_obj/e_safe_go/e_rank_go/e_content_bg_rtf/e_rank_scroll/viewport/content/e_pvprank_cell/e_rank_num_go/e_rank_num_txt
		public TextMeshProUGUI e_pointTxt; //root/guild_main_pvp_obj/e_safe_go/e_rank_go/e_content_bg_rtf/e_rank_scroll/viewport/content/e_pvprank_cell/e_point_txt
		public TextMeshProUGUI e_scoreTxt; //root/guild_main_pvp_obj/e_safe_go/e_rank_go/e_content_bg_rtf/e_rank_scroll/viewport/content/e_pvprank_cell/e_score_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}

#endif  // [disabled]
