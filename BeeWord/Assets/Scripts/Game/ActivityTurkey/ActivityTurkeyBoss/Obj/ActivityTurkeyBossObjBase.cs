//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityTurkeyBossObjBase : UIObject
	{
		public RectTransform e_spineNodeRtf; //root/boss_spine_node/e_spine_node_rtf
		public GameObject e_killedGo; //root/boss_spine_node/e_killed_go
		public TextMeshProUGUI e_killedTxt; //root/boss_spine_node/e_killed_go/e_killed_txt
		public TextMeshProUGUI e_bossNameTxt; //root/boss_name_bg/e_boss_name_txt
		public RESlider e_bossHpSlider; //root/boss_hp/e_boss_hp_slider
		public TextMeshProUGUI e_bossHpTxt; //root/boss_hp/e_boss_hp_txt
		public RectTransform e_bottomBgRtf; //root/e_bottom_bg_rtf
		public TextMeshProUGUI e_buffTitleTxt; //root/e_bottom_bg_rtf/buff_node/title/e_buff_title_txt
		public UIClickEvent e_buffBtn; //root/e_bottom_bg_rtf/buff_node/e_buff_btn
		public TextMeshProUGUI e_buffBtnTxt; //root/e_bottom_bg_rtf/buff_node/e_buff_btn/e_buff_btn_txt
		public TextMeshProUGUI e_additionEffectTxt; //root/e_bottom_bg_rtf/buff_node/e_addition_effect_txt
		public TextMeshProUGUI e_activeTimeTitleTxt; //root/e_bottom_bg_rtf/buff_node/e_active_time_title_txt
		public GameObject e_activiedEffectGo; //root/e_bottom_bg_rtf/buff_node/e_activied_effect_go
		public UIClickEvent e_detailBtn; //root/e_bottom_bg_rtf/reward_node/e_detail_btn
		public TextMeshProUGUI e_rewardTitleTxt; //root/e_bottom_bg_rtf/reward_node/title/e_reward_title_txt
		public UIClickEvent e_challengeBtn; //root/e_bottom_bg_rtf/e_challenge_btn
		public GameObject e_costGo; //root/e_bottom_bg_rtf/e_challenge_btn/e_cost_go
		public TextMeshProUGUI e_challengeCostTxt; //root/e_bottom_bg_rtf/e_challenge_btn/e_cost_go/e_challenge_cost_txt
		public TextMeshProUGUI e_challengeTxt; //root/e_bottom_bg_rtf/e_challenge_btn/e_cost_go/e_challenge_txt
		public TextMeshProUGUI e_freeChallengeTxt; //root/e_bottom_bg_rtf/e_challenge_btn/e_free_challenge_txt
		public UIClickEvent e_rankBtn; //root/e_rank_btn
		public TextMeshProUGUI e_rankBtnTxt; //root/e_rank_btn/e_rank_btn_txt
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_helpBtn; //root/e_safe_go/e_help_btn
		public TextMeshProUGUI e_titleTxt; //root/e_safe_go/e_title_txt
		public Image e_titleImg; //root/e_safe_go/e_title_img
		public GameObject e_timeGo; //root/e_safe_go/e_time_go
		public TextMeshProUGUI e_timeTxt; //root/e_safe_go/e_time_go/e_time_txt
		public override void Init()
		{
			e_buffBtn.AddClickListener(OnBuffBtn);
			e_detailBtn.AddClickListener(OnDetailBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
			e_rankBtn.AddClickListener(OnRankBtn);
			e_helpBtn.AddClickListener(OnHelpBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnBuffBtn()
		{
		}
		protected virtual void OnDetailBtn()
		{
		}
		protected virtual void OnChallengeBtn()
		{
		}
		protected virtual void OnRankBtn()
		{
		}
		protected virtual void OnHelpBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
