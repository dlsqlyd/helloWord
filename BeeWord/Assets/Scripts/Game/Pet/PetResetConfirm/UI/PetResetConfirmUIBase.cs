//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetResetConfirmUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/titleBg/e_title_txt
		public TextMeshProUGUI e_tipsTxt; //root/bg/e_tips_txt
		public UIClickEvent e_confirmBtn; //root/bg/confirm_btn/e_confirm_btn
		public TextMeshProUGUI e_confirmTxt; //root/bg/confirm_btn/e_confirm_btn/e_confirm_txt
		public UIClickEvent e_cancelBtn; //root/bg/cancel_btn/e_cancel_btn
		public TextMeshProUGUI e_cancelTxt; //root/bg/cancel_btn/e_cancel_btn/e_cancel_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
			e_cancelBtn.AddClickListener(OnCancelBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnConfirmBtn()
		{
		}
		protected virtual void OnCancelBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
