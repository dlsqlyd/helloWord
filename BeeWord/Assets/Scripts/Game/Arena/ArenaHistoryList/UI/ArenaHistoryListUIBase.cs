//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ArenaHistoryListUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public TextMeshProUGUI e_tipsTxt; //root/content/e_tips_txt
		public REScrollRectBase e_scroll; //root/content/e_scroll
		public BaseCell e_cell; //root/content/e_scroll/viewport/content/e_cell
		public GameObject e_emptyGo; //root/content/e_empty_go
		public TextMeshProUGUI e_emptyTxt; //root/content/e_empty_go/e_empty_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
		}
		protected virtual void OnCloseBtn()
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
	public class ArenaHistoryListUICellBase : BaseCell
	{
		public GameObject e_defeatMaskGo; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_defeat_mask_go
		public TextMeshProUGUI e_gradeTxt; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/grade_img/e_grade_txt
		public TextMeshProUGUI e_usernameTxt; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_username_txt
		public TextMeshProUGUI e_atcTxt; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/power_bg_img/e_atc_txt
		public Image e_rankIconImg; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_rank_icon_img
		public TextMeshProUGUI e_rankStageTxt; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_rank_stage_txt
		public Image e_rankScoreIconImg; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_rank_score_icon_img
		public TextMeshProUGUI e_rankScoreTxt; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_rank_score_txt
		public RectTransform e_rankScoreLayoutRtf; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_rank_score_layout_rtf
		public Image e_rankScoreChangeIconImg; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_rank_score_layout_rtf/e_rank_score_change_icon_img
		public TextMeshProUGUI e_rankScoreChangeTxt; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_rank_score_layout_rtf/e_rank_score_change_txt
		public RectTransform e_fightLayoutRtf; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_fight_layout_rtf
		public GameObject e_fightTypeDefGo; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_fight_layout_rtf/e_fight_type_def_go
		public GameObject e_fightTypeAtkGo; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_fight_layout_rtf/e_fight_type_atk_go
		public TextMeshProUGUI e_fightTypeTxt; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_fight_layout_rtf/e_fight_type_txt
		public TextMeshProUGUI e_fightTimeTxt; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_fight_time_txt
		public UIClickEvent e_clickBtn; //root/arena_history_list_ui/content/e_scroll/viewport/content/e_cell/e_click_btn
		public virtual void Init()
		{
			e_clickBtn.AddClickListener(OnClickBtn);
		}
		protected virtual void OnClickBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
