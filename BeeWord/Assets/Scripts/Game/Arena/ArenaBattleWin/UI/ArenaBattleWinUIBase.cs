//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ArenaBattleWinUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public GameObject e_winBgGo; //root/e_win_bg_go
		public TextMeshProUGUI e_winTxt; //root/e_win_bg_go/win_bg/e_win_txt
		public GameObject e_failBgGo; //root/e_fail_bg_go
		public TextMeshProUGUI e_winTxt1; //root/e_fail_bg_go/fail_bg/e_win_txt
		public Image e_scoreImg; //root/progress_panel/e_score_img
		public Image e_levelImg; //root/progress_panel/e_level_img
		public Image e_scoreAddImg; //root/progress_panel/e_score_add_img
		public TextMeshProUGUI e_scoreAddTxt; //root/progress_panel/e_score_add_img/e_score_add_txt
		public TextMeshProUGUI e_scoreTxt; //root/progress_panel/e_score_txt
		public TextMeshProUGUI e_levelNameTxt; //root/progress_panel/e_level_name_txt
		public GameObject e_rewardsNodeGo; //root/e_rewards_node_go
		public TextMeshProUGUI e_winSubTitleTxt; //root/e_rewards_node_go/e_win_sub_title_txt
		public TextMeshProUGUI e_closeTxt; //root/e_close_txt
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
