//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityCastleGuardUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_bgImg; //root/content/e_bg_img
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public RectTransform e_petOneRtf; //root/content/monster_node/e_pet_one_rtf
		public RectTransform e_petTwoRtf; //root/content/monster_node/e_pet_two_rtf
		public TextMeshProUGUI e_tipsTxt; //root/content/boss_tips_node/e_tips_txt
		public TextMeshProUGUI e_bossPowerTxt; //root/content/boss_power_node/e_boss_power_txt
		public TextMeshProUGUI e_rewardTitleTxt; //root/content/reward_node/reward_title_bg/e_reward_title_txt
		public UIClickEvent e_challengeBtn; //root/content/challenge_btn/e_challenge_btn
		public TextMeshProUGUI e_challengeBtnTxt; //root/content/challenge_btn/e_challenge_btn/e_challenge_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
		}
		protected virtual void OnCloseBtn()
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
