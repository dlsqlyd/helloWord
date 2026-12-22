#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildNoticeUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public ScrollRect e_uscroll; //root/content/e_uscroll
		public TextMeshProUGUI e_tipsTxt; //root/content/e_tips_txt
		public UIClickEvent e_cancelBtn; //root/content/e_cancel_btn
		public TextMeshProUGUI e_cancelBtnTxt; //root/content/e_cancel_btn/e_cancel_btn_txt
		public UIClickEvent e_confirmBtn; //root/content/e_confirm_btn
		public TextMeshProUGUI e_confirmBtnTxt; //root/content/e_confirm_btn/e_confirm_btn_txt
		public UIClickEvent e_noneBtn; //root/content/e_none_btn
		public TextMeshProUGUI e_noneBtnTxt; //root/content/e_none_btn/e_none_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_cancelBtn.AddClickListener(OnCancelBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
			e_noneBtn.AddClickListener(OnNoneBtn);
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
		protected virtual void OnNoneBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
