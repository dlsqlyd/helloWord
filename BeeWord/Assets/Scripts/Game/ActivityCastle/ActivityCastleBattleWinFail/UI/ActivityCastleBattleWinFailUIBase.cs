//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityCastleBattleWinFailUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/bg/e_close_btn
		public GameObject e_winGo; //root/bg/title_img1/e_win_go
		public Image e_winTitleImg; //root/bg/title_img1/e_win_go/e_win_title_img
		public GameObject e_failGo; //root/bg/title_img1/e_fail_go
		public Image e_failTitleImg; //root/bg/title_img1/e_fail_go/e_fail_title_img
		public TextMeshProUGUI e_rewardTitleTxt; //root/bg/rewards_node/e_reward_title_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
