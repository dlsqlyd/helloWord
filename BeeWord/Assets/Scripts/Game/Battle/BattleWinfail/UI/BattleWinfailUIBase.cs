//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BattleWinfailUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public GameObject e_contentGo; //root/middle/e_content_go
		public TextMeshProUGUI e_rewardTitleTxt; //root/middle/e_content_go/bg/e_reward_title_txt
		public GameObject e_winGo; //root/e_win_go
		public Image e_winTitleImg; //root/e_win_go/titlebg/Image/e_win_title_img
		public RectTransform e_winSpineRtf; //root/e_win_go/titlebg/e_win_spine_rtf
		public GameObject e_failGo; //root/e_fail_go
		public Image e_failTitleImg; //root/e_fail_go/titlebg/Image/e_fail_title_img
		public TextMeshProUGUI e_levelProgressTxt; //root/e_fail_go/titlebg/e_level_progress_txt
		public RectTransform e_failSpineRtf; //root/e_fail_go/titlebg/e_fail_spine_rtf
		public TextMeshProUGUI e_failTipsTxt; //root/e_fail_go/e_fail_tips_txt
		public UIClickEvent e_func1Btn; //root/e_fail_go/e_func1_btn
		public TextMeshProUGUI e_func1BtnTxt; //root/e_fail_go/e_func1_btn/e_func1_btn_txt
		public UIClickEvent e_func2Btn; //root/e_fail_go/e_func2_btn
		public TextMeshProUGUI e_func2BtnTxt; //root/e_fail_go/e_func2_btn/e_func2_btn_txt
		public UIClickEvent e_func3Btn; //root/e_fail_go/e_func3_btn
		public TextMeshProUGUI e_func3BtnTxt; //root/e_fail_go/e_func3_btn/e_func3_btn_txt
		public TextMeshProUGUI e_tipsTxt; //root/bottom/e_tips_txt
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
