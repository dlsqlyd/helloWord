//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TowerMainUIBase : BaseUI
	{
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_helpBtn; //root/e_safe_go/e_help_btn
		public RectTransform e_bossSpineRtf; //root/center/e_boss_spine_rtf
		public TextMeshProUGUI e_rankTitleTxt; //root/bottom/rank_data_img/e_rank_title_txt
		public TextMeshProUGUI e_rankNumTxt; //root/bottom/rank_data_img/rank_num_img/e_rank_num_txt
		public TextMeshProUGUI e_difficultTxt; //root/bottom/rank_data_img/e_difficult_txt
		public TextMeshProUGUI e_floorNumTxt; //root/bottom/rank_data_img/floor_num_img/e_floor_num_txt
		public UIClickEvent e_rankBtn; //root/bottom/rank_data_img/e_rank_btn
		public TextMeshProUGUI e_rankBtnTxt; //root/bottom/rank_data_img/e_rank_btn/e_rank_btn_txt
		public TextMeshProUGUI e_preRewardTitleTxt; //root/bottom/pre_reward_node/pre_reward_bg_img/e_pre_reward_title_txt
		public UIClickEvent e_preViewRewardBtn; //root/bottom/pre_reward_node/e_pre_view_reward_btn
		public RectTransform e_btnsLayoutRtf; //root/bottom/e_btns_layout_rtf
		public UIClickEvent e_challengeBtn; //root/bottom/e_btns_layout_rtf/e_challenge_btn
		public TextMeshProUGUI e_challengeBtnTxt; //root/bottom/e_btns_layout_rtf/e_challenge_btn/e_challenge_btn_txt
		public UIClickEvent e_sweepBtn; //root/bottom/e_btns_layout_rtf/e_sweep_btn
		public TextMeshProUGUI e_sweepBtnTxt; //root/bottom/e_btns_layout_rtf/e_sweep_btn/e_sweep_btn_txt
		public UIClickEvent e_adBtn; //root/bottom/e_btns_layout_rtf/e_ad_btn
		public TextMeshProUGUI e_adBtnTxt; //root/bottom/e_btns_layout_rtf/e_ad_btn/e_ad_btn_txt
		public TextMeshProUGUI e_challengeRemainTxt; //root/bottom/e_btns_layout_rtf/e_challenge_remain_txt
		public UIClickEvent e_backBtn; //root/bottom/e_back_btn
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_rankBtn.AddClickListener(OnRankBtn);
			e_preViewRewardBtn.AddClickListener(OnPreViewRewardBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
			e_sweepBtn.AddClickListener(OnSweepBtn);
			e_adBtn.AddClickListener(OnAdBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnRankBtn()
		{
		}
		protected virtual void OnPreViewRewardBtn()
		{
		}
		protected virtual void OnChallengeBtn()
		{
		}
		protected virtual void OnSweepBtn()
		{
		}
		protected virtual void OnAdBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
