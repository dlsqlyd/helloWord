//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainBossChallengeUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_bgImg; //root/bg/e_bg_img
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public TextMeshProUGUI e_bossNameTxt; //root/bg/boss_name_node/e_boss_name_txt
		public GameObject e_bossGo; //root/bg/e_boss_go
		public TextMeshProUGUI e_bossSkillNameTxt; //root/bg/boss_tips_node/bg2/e_boss_skill_name_txt
		public TextMeshProUGUI e_skillDescTxt; //root/bg/boss_tips_node/e_skill_desc_txt
		public TextMeshProUGUI e_bossPowerTxt; //root/bg/boss_power_node/e_boss_power_txt
		public UIClickEvent e_rankBtn; //root/bg/e_rank_btn
		public TextMeshProUGUI e_rankBtnTxt; //root/bg/e_rank_btn/e_rank_btn_txt
		public TextMeshProUGUI e_rewardTitleTxt; //root/bg/reward_node/reward_title_bg/e_reward_title_txt
		public TextMeshProUGUI e_maxBattleTxt; //root/bg/challenge_btn/e_max_battle_txt
		public UIClickEvent e_challengeBtn; //root/bg/challenge_btn/e_challenge_btn
		public TextMeshProUGUI e_challengeBtnTxt; //root/bg/challenge_btn/e_challenge_btn/e_challenge_btn_txt
		public TextMeshProUGUI e_dropTipsTxt; //root/bg/drop_rewards_bg/e_drop_tips_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_rankBtn.AddClickListener(OnRankBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnRankBtn()
		{
		}
		protected virtual void OnChallengeBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
