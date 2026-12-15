//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ToparenaRecommendUIBase : BaseUI
	{
		public UIClickEvent e_bgBtn; //root/e_bg_btn
		public TextMeshProUGUI e_myPowerTxt; //root/content_bg/content/self_panel/my_power_bg/e_my_power_txt
		public TextMeshProUGUI e_powerTxt; //root/content_bg/content/self_panel/my_power_bg/power_icon/e_power_txt
		public TextMeshProUGUI e_myScoreTxt; //root/content_bg/content/self_panel/my_score_bg/e_my_score_txt
		public TextMeshProUGUI e_scoreTxt; //root/content_bg/content/self_panel/my_score_bg/score_icon/e_score_txt
		public TextMeshProUGUI e_titleTxt; //root/content_bg/content/e_title_txt
		public REScrollRectBase e_scroll; //root/content_bg/content/e_scroll
		public BaseCell e_recommendCell; //root/content_bg/content/e_scroll/viewport/content/e_recommend_cell
		public UIClickEvent e_refreshBtn; //root/content_bg/content/refresh_btn1/e_refresh_btn
		public TextMeshProUGUI e_refreshCostTxt; //root/content_bg/content/refresh_btn1/e_refresh_btn/e_refresh_cost_txt
		public TextMeshProUGUI e_refreshBtnTxt; //root/content_bg/content/refresh_btn1/e_refresh_btn/e_refresh_btn_txt
		public GameObject e_safeGo; //root/e_safe_go
		public override void Init()
		{
			e_bgBtn.AddClickListener(OnBgBtn);
			e_refreshBtn.AddClickListener(OnRefreshBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnBgBtn()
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
	public class ToparenaRecommendUIRecommendCellBase : BaseCell
	{
		public CircleImage e_headCimg; //root/toparena_recommend_ui/content_bg/content/e_scroll/viewport/content/e_recommend_cell/e_head_cimg
		public TextMeshProUGUI e_levelTxt; //root/toparena_recommend_ui/content_bg/content/e_scroll/viewport/content/e_recommend_cell/e_level_txt
		public TextMeshProUGUI e_nameTxt; //root/toparena_recommend_ui/content_bg/content/e_scroll/viewport/content/e_recommend_cell/e_name_txt
		public TextMeshProUGUI e_serverTxt; //root/toparena_recommend_ui/content_bg/content/e_scroll/viewport/content/e_recommend_cell/detail_node/e_server_txt
		public TextMeshProUGUI e_scoreTxt; //root/toparena_recommend_ui/content_bg/content/e_scroll/viewport/content/e_recommend_cell/detail_node/score_img/e_score_txt
		public TextMeshProUGUI e_powerTxt; //root/toparena_recommend_ui/content_bg/content/e_scroll/viewport/content/e_recommend_cell/power_icon/e_power_txt
		public UIClickEvent e_challengeBtn; //root/toparena_recommend_ui/content_bg/content/e_scroll/viewport/content/e_recommend_cell/e_challenge_btn
		public TextMeshProUGUI e_challengeTxt; //root/toparena_recommend_ui/content_bg/content/e_scroll/viewport/content/e_recommend_cell/e_challenge_btn/e_challenge_txt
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
