//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ArenaChallengeListUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public RectTransform e_titlesRtf; //root/content/e_titles_rtf
		public TextMeshProUGUI e_heroPowerTxt; //root/content/e_titles_rtf/power/e_hero_power_txt
		public TextMeshProUGUI e_firstTitleTxt; //root/content/e_titles_rtf/e_first_title_txt
		public TextMeshProUGUI e_secondTitleTxt; //root/content/e_titles_rtf/e_second_title_txt
		public TextMeshProUGUI e_heroRankScoreTxt; //root/content/e_titles_rtf/rank_score/e_hero_rank_score_txt
		public REScrollRectBase e_scroll; //root/content/e_scroll
		public BaseCell e_cell; //root/content/e_scroll/viewport/content/e_cell
		public UIClickEvent e_refreshBtn; //root/content/refresh_btn/e_refresh_btn
		public TextMeshProUGUI e_refreshBtnTxt; //root/content/refresh_btn/e_refresh_btn/e_refresh_btn_txt
		public GameObject e_refreshCostGo; //root/content/refresh_btn/e_refresh_btn/e_refresh_cost_go
		public GameObject e_safeGo; //root/e_safe_go
		public RectTransform e_resNodeRtf; //root/e_safe_go/e_res_node_rtf
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_refreshBtn.AddClickListener(OnRefreshBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnRefreshBtn()
		{
		}
		protected virtual void OnScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ArenaChallengeListUICellBase : BaseCell
	{
		public TextMeshProUGUI e_usernameTxt; //root/arena_challenge_list_ui/content/e_scroll/viewport/content/e_cell/e_username_txt
		public TextMeshProUGUI e_gradeTxt; //root/arena_challenge_list_ui/content/e_scroll/viewport/content/e_cell/grade_img/e_grade_txt
		public TextMeshProUGUI e_atcTxt; //root/arena_challenge_list_ui/content/e_scroll/viewport/content/e_cell/power_bg_img/e_atc_txt
		public Image e_rankIconImg; //root/arena_challenge_list_ui/content/e_scroll/viewport/content/e_cell/e_rank_icon_img
		public TextMeshProUGUI e_rankStageTxt; //root/arena_challenge_list_ui/content/e_scroll/viewport/content/e_cell/e_rank_stage_txt
		public Image e_rankScoreIconImg; //root/arena_challenge_list_ui/content/e_scroll/viewport/content/e_cell/e_rank_score_icon_img
		public TextMeshProUGUI e_rankScoreTxt; //root/arena_challenge_list_ui/content/e_scroll/viewport/content/e_cell/e_rank_score_txt
		public UIClickEvent e_challengeBtn; //root/arena_challenge_list_ui/content/e_scroll/viewport/content/e_cell/e_challenge_btn
		public TextMeshProUGUI e_challengeRemainTxt; //root/arena_challenge_list_ui/content/e_scroll/viewport/content/e_cell/e_challenge_btn/bg/e_challenge_remain_txt
		public Image e_costIconImg; //root/arena_challenge_list_ui/content/e_scroll/viewport/content/e_cell/e_challenge_btn/bg/e_cost_icon_img
		public TextMeshProUGUI e_challengeBtnTxt; //root/arena_challenge_list_ui/content/e_scroll/viewport/content/e_cell/e_challenge_btn/e_challenge_btn_txt
		public virtual void Init()
		{
			e_challengeBtn.AddClickListener(OnChallengeBtn);
		}
		protected virtual void OnChallengeBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
