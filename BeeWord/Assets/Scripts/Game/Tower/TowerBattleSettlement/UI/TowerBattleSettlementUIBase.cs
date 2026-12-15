//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TowerBattleSettlementUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public GameObject e_winGo; //root/e_win_go
		public TextMeshProUGUI e_winTxt; //root/e_win_go/win_bg/e_win_txt
		public GameObject e_failGo; //root/e_fail_go
		public TextMeshProUGUI e_failTxt; //root/e_fail_go/fail_bg/e_fail_txt
		public TextMeshProUGUI e_failTipsTxt; //root/e_fail_go/e_fail_tips_txt
		public UIClickEvent e_func1Btn; //root/e_fail_go/e_func1_btn
		public TextMeshProUGUI e_func1BtnTxt; //root/e_fail_go/e_func1_btn/e_func1_btn_txt
		public UIClickEvent e_func2Btn; //root/e_fail_go/e_func2_btn
		public TextMeshProUGUI e_func2BtnTxt; //root/e_fail_go/e_func2_btn/e_func2_btn_txt
		public UIClickEvent e_func3Btn; //root/e_fail_go/e_func3_btn
		public TextMeshProUGUI e_func3BtnTxt; //root/e_fail_go/e_func3_btn/e_func3_btn_txt
		public TextMeshProUGUI e_tipsTxt; //root/e_tips_txt
		public GameObject e_rewardsNodeGo; //root/e_rewards_node_go
		public TextMeshProUGUI e_rewardsTitleTxt; //root/e_rewards_node_go/e_rewards_title_txt
		public TextMeshProUGUI e_closeTxt; //root/e_close_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_func1Btn.AddClickListener(OnFunc1Btn);
			e_func2Btn.AddClickListener(OnFunc2Btn);
			e_func3Btn.AddClickListener(OnFunc3Btn);
		
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnFunc1Btn()
		{
		}
		protected virtual void OnFunc2Btn()
		{
		}
		protected virtual void OnFunc3Btn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
