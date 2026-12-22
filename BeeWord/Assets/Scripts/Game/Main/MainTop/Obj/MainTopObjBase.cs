#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainTopObjBase : UIObject
	{
		public TextMeshProUGUI e_nameTxt; //root/head_node/e_name_txt
		public TextMeshProUGUI e_titleTxt; //root/head_node/e_title_txt
		public TextMeshProUGUI e_powerTxt; //root/head_node/power_icon/e_power_txt
		public TextMeshProUGUI e_levelTxt; //root/head_node/level_bg/e_level_txt
		public RectTransform e_topRightFunctionBtnsRtf; //root/e_top_right_function_btns_rtf
		public UIClickEvent e_titleBtn; //root/e_top_right_function_btns_rtf/e_title_btn
		public Image e_titleIconImg; //root/e_top_right_function_btns_rtf/e_title_btn/e_title_icon_img
		public TextMeshProUGUI e_titleBtnTxt; //root/e_top_right_function_btns_rtf/e_title_btn/e_title_btn_txt
		public UIClickEvent e_mailBtn; //root/e_top_right_function_btns_rtf/e_mail_btn
		public TextMeshProUGUI e_mailBtnTxt; //root/e_top_right_function_btns_rtf/e_mail_btn/e_mail_btn_txt
		public override void Init()
		{
			e_titleBtn.AddClickListener(OnTitleBtn);
			e_mailBtn.AddClickListener(OnMailBtn);
		}
		protected virtual void OnTitleBtn()
		{
		}
		protected virtual void OnMailBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
