//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class WorldBossMainUIBase : BaseUI
	{
		public RectTransform e_bossSpineRtf; //root/center/e_boss_spine_rtf
		public RectTransform e_bossNameBgRtf; //root/center/e_boss_name_bg_rtf
		public TextMeshProUGUI e_bossNameTxt; //root/center/e_boss_name_bg_rtf/e_boss_name_txt
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_helpBtn; //root/e_safe_go/e_help_btn
		public RectTransform e_timeRtf; //root/e_safe_go/e_time_rtf
		public TextMeshProUGUI e_timeTxt; //root/e_safe_go/e_time_rtf/e_time_txt
		public TextMeshProUGUI e_todayWordTitleTxt; //root/today_word_img/e_today_word_title_txt
		public TextMeshProUGUI e_todayWordTxt; //root/today_word_img/e_today_word_txt
		public TextMeshProUGUI e_rankTxt; //root/bottom/rank_data_img/e_rank_txt
		public TextMeshProUGUI e_rankNumTxt; //root/bottom/rank_data_img/rank_num_img/e_rank_num_txt
		public TextMeshProUGUI e_damageTxt; //root/bottom/rank_data_img/e_damage_txt
		public TextMeshProUGUI e_damageNumTxt; //root/bottom/rank_data_img/damage_num_img/e_damage_num_txt
		public UIClickEvent e_rankListBtn; //root/bottom/rank_data_img/e_rank_list_btn
		public TextMeshProUGUI e_rankListBtnTxt; //root/bottom/rank_data_img/e_rank_list_btn/e_rank_list_btn_txt
		public TextMeshProUGUI e_preRewardTitleTxt; //root/bottom/pre_reward_node/pre_reward_bg_img/e_pre_reward_title_txt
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
			e_rankListBtn.AddClickListener(OnRankListBtn);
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
		protected virtual void OnRankListBtn()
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
