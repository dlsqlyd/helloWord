//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TowerSweepUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public TextMeshProUGUI e_contentTxt; //root/content/e_content_txt
		public UIClickEvent e_cancelBtn; //root/content/e_cancel_btn
		public TextMeshProUGUI e_cancelBtnTxt; //root/content/e_cancel_btn/e_cancel_btn_txt
		public UIClickEvent e_confirmBtn; //root/content/e_confirm_btn
		public TextMeshProUGUI e_confirmBtnTxt; //root/content/e_confirm_btn/e_confirm_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_cancelBtn.AddClickListener(OnCancelBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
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
		public override void Refresh()
		{
		}

	}
}
