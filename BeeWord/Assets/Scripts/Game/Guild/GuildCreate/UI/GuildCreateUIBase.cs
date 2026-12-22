#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildCreateUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg_1/top_bg/e_title_txt
		public TextMeshProUGUI e_placeholderTxt; //root/bg_1/input/Text Area/e_placeholder_txt
		public TextMeshProUGUI e_consumeTxt; //root/bg_1/consume_panel/e_consume_txt
		public UIClickEvent e_cancelBtn; //root/bg_1/cacleBtn1/e_cancel_btn
		public TextMeshProUGUI e_cancelTxt; //root/bg_1/cacleBtn1/e_cancel_btn/e_cancel_txt
		public UIClickEvent e_confirmBtn; //root/bg_1/confirmBtn1/e_confirm_btn
		public TextMeshProUGUI e_confirmTxt; //root/bg_1/confirmBtn1/e_confirm_btn/e_confirm_txt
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

#endif  // [disabled]
