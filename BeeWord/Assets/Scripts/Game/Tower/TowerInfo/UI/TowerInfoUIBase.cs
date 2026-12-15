//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TowerInfoUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_bgImg; //root/bg/e_bg_img
		public UIClickEvent e_helpBtn; //root/e_help_btn
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public TextMeshProUGUI e_firstRewardTitleTxt; //root/tips/e_first_reward_title_txt
		public GameObject e_sweepRewardGo; //root/tips/e_sweep_reward_go
		public TextMeshProUGUI e_sweepRewardTitleTxt; //root/tips/e_sweep_reward_go/e_sweep_reward_title_txt
		public TextMeshProUGUI e_powerTxt; //root/tips/e_power_txt
		public GameObject e_sweepBtnsGo; //root/tips/e_sweep_btns_go
		public UIClickEvent e_challengedBtn; //root/tips/e_sweep_btns_go/challenge/e_challenged_btn
		public GameObject e_challengeGreyGo; //root/tips/e_sweep_btns_go/challenge/e_challenged_btn/e_challenge_grey_go
		public TextMeshProUGUI e_challengedBtnTxt; //root/tips/e_sweep_btns_go/challenge/e_challenged_btn/e_challenged_btn_txt
		public UIClickEvent e_sweepOneBtn; //root/tips/e_sweep_btns_go/sweep_one/e_sweep_one_btn
		public TextMeshProUGUI e_sweepOneTxt; //root/tips/e_sweep_btns_go/sweep_one/e_sweep_one_btn/e_sweep_one_txt
		public Image e_itemImg; //root/tips/e_sweep_btns_go/sweep_one/Image/img/e_item_img
		public TextMeshProUGUI e_itemTxt; //root/tips/e_sweep_btns_go/sweep_one/Image/e_item_txt
		public UIClickEvent e_sweepTenBtn; //root/tips/e_sweep_btns_go/sweep_ten/e_sweep_ten_btn
		public TextMeshProUGUI e_sweepTenTxt; //root/tips/e_sweep_btns_go/sweep_ten/e_sweep_ten_btn/e_sweep_ten_txt
		public Image e_item10Img; //root/tips/e_sweep_btns_go/sweep_ten/Image/e_item10_img
		public TextMeshProUGUI e_item10Txt; //root/tips/e_sweep_btns_go/sweep_ten/Image/e_item10_txt
		public UIClickEvent e_challengeBtn; //root/tips/challenge_btn/e_challenge_btn
		public TextMeshProUGUI e_challengeBtnTxt; //root/tips/challenge_btn/e_challenge_btn/e_challenge_btn_txt
		public UIClickEvent e_leftBtn; //root/e_left_btn
		public UIClickEvent e_rightBtn; //root/e_right_btn
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_challengedBtn.AddClickListener(OnChallengedBtn);
			e_sweepOneBtn.AddClickListener(OnSweepOneBtn);
			e_sweepTenBtn.AddClickListener(OnSweepTenBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
			e_leftBtn.AddClickListener(OnLeftBtn);
			e_rightBtn.AddClickListener(OnRightBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnChallengedBtn()
		{
		}
		protected virtual void OnSweepOneBtn()
		{
		}
		protected virtual void OnSweepTenBtn()
		{
		}
		protected virtual void OnChallengeBtn()
		{
		}
		protected virtual void OnLeftBtn()
		{
		}
		protected virtual void OnRightBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
