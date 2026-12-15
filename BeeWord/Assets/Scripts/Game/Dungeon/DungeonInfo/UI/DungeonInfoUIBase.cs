//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class DungeonInfoUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_bgImg; //root/content/bg/e_bg_img
		public UIClickEvent e_helpBtn; //root/content/e_help_btn
		public TextMeshProUGUI e_nameTxt; //root/content/e_name_txt
		public TextMeshProUGUI e_waveTitleTxt; //root/content/e_wave_title_txt
		public TextMeshProUGUI e_rewardTitleTxt; //root/content/tips/title/e_reward_title_txt
		public REScrollRectBase e_rewardScroll; //root/content/tips/reward/e_reward_scroll
		public TextMeshProUGUI e_activeUnlockTxt; //root/content/tips/e_active_unlock_txt
		public TextMeshProUGUI e_powerTxt; //root/content/tips/e_power_txt
		public UIClickEvent e_challengeBtn; //root/content/tips/challenge/challenge_btn/e_challenge_btn
		public GameObject e_challengeGreyGo; //root/content/tips/challenge/challenge_btn/e_challenge_btn/e_challenge_grey_go
		public TextMeshProUGUI e_challengeBtnTxt; //root/content/tips/challenge/challenge_btn/e_challenge_btn/e_challenge_btn_txt
		public GameObject e_itemGo; //root/content/tips/challenge/e_item_go
		public UIClickEvent e_itemBtn; //root/content/tips/challenge/e_item_go/e_item_btn
		public TextMeshProUGUI e_itemTxt; //root/content/tips/challenge/e_item_go/e_item_txt
		public UIClickEvent e_leftBtn; //root/content/e_left_btn
		public UIClickEvent e_rightBtn; //root/content/e_right_btn
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
			e_itemBtn.AddClickListener(OnItemBtn);
			e_leftBtn.AddClickListener(OnLeftBtn);
			e_rightBtn.AddClickListener(OnRightBtn);
			e_rewardScroll.SetOnInstantiateCellAction(OnRewardScrollInit);
			e_rewardScroll.SetRefreshAction(OnRewardScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnChallengeBtn()
		{
		}
		protected virtual void OnItemBtn()
		{
		}
		protected virtual void OnLeftBtn()
		{
		}
		protected virtual void OnRightBtn()
		{
		}
		protected virtual void OnRewardScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnRewardScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
