//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityOptionalChooseUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public TextMeshProUGUI e_descTxt; //root/desc_bg/e_desc_txt
		public UIClickEvent e_cancelBtn; //root/btn_cancel1/e_cancel_btn
		public TextMeshProUGUI e_cancelBtnTxt; //root/btn_cancel1/e_cancel_btn/e_cancel_btn_txt
		public UIClickEvent e_confirmBtn; //root/btn_confirm1/e_confirm_btn
		public TextMeshProUGUI e_confirmBtnTxt; //root/btn_confirm1/e_confirm_btn/e_confirm_btn_txt
		public UIClickEvent e_nextBtn; //root/btn_next1/e_next_btn
		public TextMeshProUGUI e_nextBtnTxt; //root/btn_next1/e_next_btn/e_next_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_cancelBtn.AddClickListener(OnCancelBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
			e_nextBtn.AddClickListener(OnNextBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnCancelBtn()
		{
		}
		protected virtual void OnConfirmBtn()
		{
		}
		protected virtual void OnNextBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
