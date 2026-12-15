//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowEventPvpUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_bgImg; //root/e_bg_img
		public TextMeshProUGUI e_titleTxt; //root/top_bg/e_title_txt
		public GameObject e_spineGo; //root/e_spine_go
		// public UIClickEvent e_checkBtn; //root/e_check_btn
		public TextMeshProUGUI e_rewardTitleTxt; //root/e_reward_title_txt
		public TextMeshProUGUI e_timeTxt; //root/e_time_txt
		public UIClickEvent e_challengeBtn; //root/challenge_btn1/e_challenge_btn
		public TextMeshProUGUI e_challengeTxt; //root/challenge_btn1/e_challenge_btn/e_challenge_txt
		public TextMeshProUGUI e_powerTxt;
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			// e_checkBtn.AddClickListener(OnCheckBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnCheckBtn()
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
