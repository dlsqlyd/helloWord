//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulRefineResultUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/titleBg/e_title_txt
		public TextMeshProUGUI e_selectTxt; //root/bg/e_select_txt
		public TextMeshProUGUI e_refineOrigeTxt; //root/bg/refine_orige_item_bg/e_refine_orige_txt
		public UIClickEvent e_refineOrigeCheckBtn; //root/bg/refine_orige_item_bg/e_refine_orige_check_btn
		public GameObject e_refineOrigeCheckGo; //root/bg/refine_orige_item_bg/e_refine_orige_check_btn/e_refine_orige_check_go
		public TextMeshProUGUI e_refineOrigeCheckTxt; //root/bg/refine_orige_item_bg/e_refine_orige_check_btn/e_refine_orige_check_txt
		public TextMeshProUGUI e_refineOrigeValTxt; //root/bg/refine_orige_item_bg/e_refine_orige_val_txt
		public Image e_refineOrigeSliderImg; //root/bg/refine_orige_item_bg/refine_orige_slider_bg/e_refine_orige_slider_img
		public TextMeshProUGUI e_refineTxt; //root/bg/refine_item_bg/e_refine_txt
		public UIClickEvent e_refineCheckBtn; //root/bg/refine_item_bg/e_refine_check_btn
		public GameObject e_refineCheckGo; //root/bg/refine_item_bg/e_refine_check_btn/e_refine_check_go
		public TextMeshProUGUI e_refineCheckTxt; //root/bg/refine_item_bg/e_refine_check_btn/e_refine_check_txt
		public TextMeshProUGUI e_refineValTxt; //root/bg/refine_item_bg/e_refine_val_txt
		public Image e_refineSliderImg; //root/bg/refine_item_bg/refine_slider_bg/e_refine_slider_img
		public UIClickEvent e_confirmBtn; //root/bg/e_confirm_btn
		public TextMeshProUGUI e_confirmTxt; //root/bg/e_confirm_btn/e_confirm_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_refineOrigeCheckBtn.AddClickListener(OnRefineOrigeCheckBtn);
			e_refineCheckBtn.AddClickListener(OnRefineCheckBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnRefineOrigeCheckBtn()
		{
		}
		protected virtual void OnRefineCheckBtn()
		{
		}
		protected virtual void OnConfirmBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
