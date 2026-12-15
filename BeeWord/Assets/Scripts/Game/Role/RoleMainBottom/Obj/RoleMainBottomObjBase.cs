//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class RoleMainBottomObjBase : UIObject
	{
		public RectTransform e_leftFunctionBtnsRtf; //root/e_left_function_btns_rtf
		public UIClickEvent e_titleTaskBtn; //root/e_left_function_btns_rtf/e_title_task_btn
		public TextMeshProUGUI e_titleTaskBtnTxt; //root/e_left_function_btns_rtf/e_title_task_btn/e_title_task_btn_txt
		public UIClickEvent e_taskBtn; //root/e_left_function_btns_rtf/e_task_btn
		public Image e_taskIconImg; //root/e_left_function_btns_rtf/e_task_btn/e_task_icon_img
		public TextMeshProUGUI e_taskBtnTxt; //root/e_left_function_btns_rtf/e_task_btn/e_task_btn_txt
		public RectTransform e_rightFunctionBtnsRtf; //root/e_right_function_btns_rtf
		public UIClickEvent e_firstRechargeBtn; //root/e_right_function_btns_rtf/e_first_recharge_btn
		public TextMeshProUGUI e_firstRechargeBtnTxt; //root/e_right_function_btns_rtf/e_first_recharge_btn/e_first_recharge_btn_txt
		public UIClickEvent e_activityBtn; //root/e_right_function_btns_rtf/e_activity_btn
		public TextMeshProUGUI e_activityBtnTxt; //root/e_right_function_btns_rtf/e_activity_btn/e_activity_btn_txt
		public override void Init()
		{
			e_titleTaskBtn.AddClickListener(OnTitleTaskBtn);
			e_taskBtn.AddClickListener(OnTaskBtn);
			e_firstRechargeBtn.AddClickListener(OnFirstRechargeBtn);
			e_activityBtn.AddClickListener(OnActivityBtn);
		}
		protected virtual void OnTitleTaskBtn()
		{
		}
		protected virtual void OnTaskBtn()
		{
		}
		protected virtual void OnFirstRechargeBtn()
		{
		}
		protected virtual void OnActivityBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
