#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildNameUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public TMP_InputField e_nameInput; //root/content/e_name_input
		public TextMeshProUGUI e_placeHolderTxt; //root/content/e_name_input/Text Area/e_placeHolder_txt
		public UIClickEvent e_cancelBtn; //root/content/cancel_btn/e_cancel_btn
		public TextMeshProUGUI e_cancelBtnTxt; //root/content/cancel_btn/e_cancel_btn/e_cancel_btn_txt
		public UIClickEvent e_freeBtn; //root/content/free_btn/e_free_btn
		public TextMeshProUGUI e_freeBtnTxt; //root/content/free_btn/e_free_btn/e_free_btn_txt
		public UIClickEvent e_confirmBtn; //root/content/confirm_btn/e_confirm_btn
		public TextMeshProUGUI e_confirmBtnTxt; //root/content/confirm_btn/e_confirm_btn/e_confirm_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_cancelBtn.AddClickListener(OnCancelBtn);
			e_freeBtn.AddClickListener(OnFreeBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
			e_nameInput.onEndEdit.AddListener(OnNameInput);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnCancelBtn()
		{
		}
		protected virtual void OnFreeBtn()
		{
		}
		protected virtual void OnConfirmBtn()
		{
		}
		protected virtual void OnNameInput(string value)
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
