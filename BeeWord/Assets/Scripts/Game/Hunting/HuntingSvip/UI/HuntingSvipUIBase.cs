//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class HuntingSvipUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public TextMeshProUGUI e_descTxt; //root/bg/e_desc_txt
		public TextMeshProUGUI e_openAutoTxt; //root/bg/e_open_auto_txt
		public TextMeshProUGUI e_goTxt; //root/bg/reward_bg/bg/e_go_txt
		public TextMeshProUGUI e_dayTxt; //root/bg/day_reward_bg/bg/e_day_txt
		public UIClickEvent e_payBtn; //root/bg/e_pay_btn
		public TextMeshProUGUI e_payTxt; //root/bg/e_pay_btn/e_pay_txt
		public UIClickEvent e_dayBtn; //root/bg/e_day_btn
		public TextMeshProUGUI e_dayGetTxt; //root/bg/e_day_btn/e_day_get_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_payBtn.AddClickListener(OnPayBtn);
			e_dayBtn.AddClickListener(OnDayBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnPayBtn()
		{
		}
		protected virtual void OnDayBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
