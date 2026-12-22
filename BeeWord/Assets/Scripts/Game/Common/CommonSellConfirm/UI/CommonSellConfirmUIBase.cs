#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonSellConfirmUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/titleBg/e_title_txt
		public TextMeshProUGUI e_tipsTxt; //root/bg/e_tips_txt
		public UIClickEvent e_confirmBtn; //root/bg/e_confirm_btn
		public TextMeshProUGUI e_confirmTxt; //root/bg/e_confirm_btn/e_confirm_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
		}
		protected virtual void OnCloseBtn()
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
